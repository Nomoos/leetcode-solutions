using System.Globalization;
using System.Text.Json.Nodes;

namespace LeetCodeSync;

sealed record Submission(string Id, string Lang, DateTimeOffset At, string Status, string Title, string Slug, string? Runtime, string? Memory);

static class Sync
{
    const string SubmissionsQuery = """
        query ($offset: Int!, $limit: Int!) {
          submissionList(offset: $offset, limit: $limit) {
            hasNext
            submissions { id lang timestamp statusDisplay runtime memory title titleSlug }
          }
        }
        """;

    const string DetailsQuery = """
        query ($id: Int!) {
          submissionDetails(submissionId: $id) { code runtimePercentile memoryPercentile }
        }
        """;

    const string QuestionQuery = """
        query ($slug: String!) {
          question(titleSlug: $slug) { questionFrontendId title difficulty isPaidOnly topicTags { name } }
        }
        """;

    public static async Task<int> Run(string root, bool dryRun)
    {
        var env = Env.Load(root);
        var session = env.GetValueOrDefault("LEETCODE_SESSION");
        if (string.IsNullOrWhiteSpace(session))
            throw new InvalidOperationException("LEETCODE_SESSION is not set. Copy .env.example to .env and fill it in, or set it in the environment.");

        if (!dryRun && Git.Run(root, "status", "--porcelain").Trim().Length > 0)
            throw new InvalidOperationException("The working tree has uncommitted changes. Commit or stash them first, so every sync commit holds only synced files.");

        using var leetCode = new LeetCodeClient(session, env.GetValueOrDefault("LEETCODE_CSRF_TOKEN"));
        var status = (await leetCode.Query("{ userStatus { isSignedIn username } }"))["userStatus"];
        if (status?["isSignedIn"]?.GetValue<bool>() != true)
            throw new InvalidOperationException("LeetCode did not accept LEETCODE_SESSION. Log in to leetcode.com again and copy a fresh cookie.");
        Console.WriteLine($"Signed in to LeetCode as {J.Str(status, "username")}.");

        var problems = Repo.LoadProblems(root);
        var since = problems.SelectMany(p => p.Accepted).Select(s => s.SubmittedAt).DefaultIfEmpty(DateTimeOffset.MinValue).Max();

        // The list is newest first, so the first accepted submission per problem and language is the latest one.
        var latest = new Dictionary<(string Slug, string Dir), Submission>();
        var unknownLanguages = new SortedSet<string>(StringComparer.Ordinal);
        for (var offset = 0; ; offset += 20)
        {
            var page = (await leetCode.Query(SubmissionsQuery, new JsonObject { ["offset"] = offset, ["limit"] = 20 }))["submissionList"]
                ?? throw new InvalidOperationException("LeetCode returned no submission list.");
            var reachedSynced = false;
            foreach (var n in page["submissions"]?.AsArray() ?? [])
            {
                var s = new Submission(J.Req(n, "id"), J.Req(n, "lang"),
                    DateTimeOffset.FromUnixTimeSeconds(long.Parse(J.Req(n, "timestamp"), CultureInfo.InvariantCulture)),
                    J.Str(n, "statusDisplay") ?? "", J.Req(n, "title"), J.Req(n, "titleSlug"), J.Str(n, "runtime"), J.Str(n, "memory"));
                if (s.At <= since) { reachedSynced = true; break; }
                if (s.Status != "Accepted") continue;
                if (!Langs.ByCode.TryGetValue(s.Lang, out var lang)) { unknownLanguages.Add(s.Lang); continue; }
                latest.TryAdd((s.Slug, lang.Dir), s);
            }
            if (reachedSynced || page["hasNext"]?.GetValue<bool>() != true) break;
            await Task.Delay(1000);
        }

        var todo = latest.Values.OrderBy(s => s.At).ToList();
        var sinceText = since == DateTimeOffset.MinValue ? "the beginning" : $"{since.UtcDateTime:yyyy-MM-dd HH:mm} UTC";
        Console.WriteLine(todo.Count == 0 ? $"Nothing new since {sinceText}." : $"{todo.Count} new accepted solution(s) since {sinceText}:");
        foreach (var s in todo)
            Console.WriteLine($"  {s.At.UtcDateTime:yyyy-MM-dd}  {Langs.ByCode[s.Lang].Name,-10} {s.Title}");
        if (unknownLanguages.Count > 0)
            Console.WriteLine($"Skipped languages with no file extension mapping: {string.Join(", ", unknownLanguages)}");
        if (dryRun || todo.Count == 0) return 0;

        foreach (var s in todo)
        {
            var lang = Langs.ByCode[s.Lang];
            var details = (await leetCode.Query(DetailsQuery, new JsonObject { ["id"] = int.Parse(s.Id, CultureInfo.InvariantCulture) }))["submissionDetails"];
            var question = (await leetCode.Query(QuestionQuery, new JsonObject { ["slug"] = s.Slug }))["question"];
            var code = J.Str(details, "code");
            if (code is null || question is null)
            {
                Console.WriteLine($"  skipped {s.Title}: LeetCode did not return the code or the problem (Premium?)");
                continue;
            }

            var id = int.Parse(J.Req(question, "questionFrontendId"), CultureInfo.InvariantCulture);
            var difficulty = J.Str(question, "difficulty") ?? "Unknown";
            // A problem keeps its folder even if LeetCode later changes its difficulty (build warns about it).
            var folder = problems.FirstOrDefault(p => p.Id == id)?.Folder
                ?? $"problems/{difficulty.ToLowerInvariant()}/{id:D4}-{s.Slug}";
            var dir = Path.Combine(root, folder);
            var file = $"{lang.Dir}/accepted.{lang.Ext}";
            Files.Write(Path.Combine(dir, file), code.Replace("\r\n", "\n").TrimEnd() + "\n");

            var info = new Accepted(s.Lang, file, s.At, s.Runtime, s.Memory,
                Percent(details?["runtimePercentile"]), Percent(details?["memoryPercentile"]));
            var existed = ProblemFile.Update(Path.Combine(dir, "problem.json"), id, s.Slug, question, info);
            problems = Repo.LoadProblems(root);
            Build.Run(root);

            Git.Run(root, ["add", "--", folder, "README.md", "courses", "docs"]);
            var date = s.At.ToString("yyyy-MM-dd'T'HH:mm:ssK", CultureInfo.InvariantCulture);
            var message = $"{(existed ? "Update" : "Add")} {lang.Name} solution: {id}. {J.Req(question, "title")}\n\n" +
                          $"Accepted on LeetCode on {s.At.UtcDateTime:yyyy-MM-dd}.{Performance(info)}\n";
            Git.Run(root, new Dictionary<string, string> { ["GIT_AUTHOR_DATE"] = date, ["GIT_COMMITTER_DATE"] = date },
                ["commit", "--quiet", "-m", message]);
            Console.WriteLine($"  committed {id}. {J.Req(question, "title")} ({lang.Name})");
            await Task.Delay(1000);
        }
        Console.WriteLine("Done. Check the new commits with `git log`, then publish them with `git push`.");
        return 0;
    }

    static string? Percent(JsonNode? value) =>
        value is null ? null : $"{value.GetValue<double>().ToString("0.##", CultureInfo.InvariantCulture)}%";

    public static string Performance(Accepted s)
    {
        if (s.Runtime is null || s.Memory is null) return "";
        var runtime = s.RuntimeBeats is null ? s.Runtime : $"{s.Runtime} (beats {s.RuntimeBeats})";
        var memory = s.MemoryBeats is null ? s.Memory : $"{s.Memory} (beats {s.MemoryBeats})";
        return $" Runtime {runtime}, memory {memory}.";
    }
}

static class ProblemFile
{
    // Writes LeetCode's metadata and one accepted solution into problem.json. Hand-written parts, such
    // as "approaches", are kept. Returns true when the file already had an accepted solution in that file.
    public static bool Update(string path, int id, string slug, JsonNode question, Accepted info)
    {
        var old = File.Exists(path) ? JsonNode.Parse(File.ReadAllText(path))!.AsObject() : new JsonObject();
        var json = new JsonObject
        {
            ["id"] = id,
            ["slug"] = slug,
            ["title"] = J.Req(question, "title"),
            ["difficulty"] = J.Str(question, "difficulty") ?? "",
            ["paidOnly"] = question["isPaidOnly"]?.GetValue<bool>() ?? false,
            ["topics"] = new JsonArray(question["topicTags"]?.AsArray().Select(t => (JsonNode?)JsonValue.Create(J.Req(t, "name"))).ToArray() ?? []),
        };

        var accepted = new JsonArray();
        var existed = false;
        foreach (var a in old["accepted"]?.AsArray() ?? [])
        {
            if (J.Str(a, "file") == info.File) { existed = true; continue; }
            accepted.Add(a!.DeepClone());
        }
        accepted.Add(ToJson(info));
        json["accepted"] = new JsonArray(accepted.OrderBy(a => J.Str(a, "file"), StringComparer.Ordinal).Select(a => a!.DeepClone()).ToArray());

        foreach (var (key, value) in old)
            if (!json.ContainsKey(key) && key != "accepted")
                json[key] = value?.DeepClone();
        Files.Write(path, json.ToJsonString(J.Options) + "\n");
        return existed;
    }

    public static JsonObject ToJson(Accepted s)
    {
        var o = new JsonObject
        {
            ["language"] = s.Language,
            ["file"] = s.File,
            ["submittedAt"] = s.SubmittedAt.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
        };
        if (s.Runtime is not null) o["runtime"] = s.Runtime;
        if (s.Memory is not null) o["memory"] = s.Memory;
        if (s.RuntimeBeats is not null) o["runtimeBeats"] = s.RuntimeBeats;
        if (s.MemoryBeats is not null) o["memoryBeats"] = s.MemoryBeats;
        return o;
    }
}
