#:property PublishAot=false
#:property Nullable=enable
#:property ImplicitUsings=enable

// LeetCode sync and docs builder for this repository (.NET 10 file-based app).
//
//   dotnet run tools/LeetCodeSync.cs -- sync [--dry-run]
//       Fetch the accepted submissions newer than the newest one in data/problems.json, write each
//       to problems/<id>-<slug>/, regenerate the README files and commit it, dated when LeetCode
//       accepted it. --dry-run only lists what would be synced. Review the commits, then git push.
//
//   dotnet run tools/LeetCodeSync.cs -- build
//       Regenerate README.md, courses/<course>/README.md and problems/*/README.md from
//       data/problems.json and courses/courses.json. Text outside the generated markers is kept.
//
// sync needs LEETCODE_SESSION (the leetcode.com session cookie) in the environment or in .env in
// the repository root. LEETCODE_CSRF_TOKEN is optional: LeetCode only checks that the cookie and the
// header carry the same value, so a random one is used when it is not set.

using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "";
var dryRun = args.Contains("--dry-run");

try
{
    var root = Git.Run(Directory.GetCurrentDirectory(), "rev-parse", "--show-toplevel").Trim();
    switch (command)
    {
        case "build":
            var changed = Docs.Build(root);
            Console.WriteLine(changed == 0 ? "README files are up to date." : $"Updated {changed} README file(s).");
            return 0;
        case "sync":
            return await Sync.Run(root, dryRun);
        default:
            Console.WriteLine("Usage: dotnet run tools/LeetCodeSync.cs -- sync [--dry-run] | build");
            return 2;
    }
}
catch (Exception e) when (e is InvalidOperationException or HttpRequestException or IOException)
{
    Console.Error.WriteLine($"error: {e.Message}");
    return 1;
}

sealed record Lang(string Name, string Ext)
{
    public string File => $"solution.{Ext}";
}

static class Langs
{
    public static readonly Dictionary<string, Lang> ByCode = new()
    {
        ["csharp"] = new("C#", "cs"), ["python3"] = new("Python", "py"), ["python"] = new("Python", "py"),
        ["pythondata"] = new("Python", "py"), ["c"] = new("C", "c"), ["cpp"] = new("C++", "cpp"),
        ["java"] = new("Java", "java"), ["javascript"] = new("JavaScript", "js"), ["typescript"] = new("TypeScript", "ts"),
        ["golang"] = new("Go", "go"), ["rust"] = new("Rust", "rs"), ["kotlin"] = new("Kotlin", "kt"),
        ["swift"] = new("Swift", "swift"), ["ruby"] = new("Ruby", "rb"), ["php"] = new("PHP", "php"),
        ["scala"] = new("Scala", "scala"), ["dart"] = new("Dart", "dart"), ["elixir"] = new("Elixir", "ex"),
        ["erlang"] = new("Erlang", "erl"), ["racket"] = new("Racket", "rkt"), ["bash"] = new("Bash", "sh"),
        ["mysql"] = new("MySQL", "sql"), ["mssql"] = new("MS SQL Server", "sql"), ["oraclesql"] = new("Oracle SQL", "sql"),
        ["postgresql"] = new("PostgreSQL", "sql"),
    };

    static readonly string[] Order = ["C#", "Python", "C"];

    public static Lang Of(string code) => ByCode.TryGetValue(code, out var lang) ? lang : new(code, code);

    public static int Rank(string name) => Array.IndexOf(Order, name) is var i and >= 0 ? i : Order.Length;
}

sealed record SolutionInfo(string Language, string File, DateTimeOffset SubmittedAt,
    string? Runtime, string? Memory, string? RuntimeBeats, string? MemoryBeats);

sealed class Problem
{
    public int Id;
    public string Slug = "", Title = "", Difficulty = "";
    public bool PaidOnly;
    public List<string> Topics = [];
    public List<SolutionInfo> Solutions = [];

    public string Dir => $"{Id:D4}-{Slug}";
    public SolutionInfo? In(string ext) => Solutions.FirstOrDefault(s => Langs.Of(s.Language).Ext == ext);
}

sealed record Suggestion(int Id, string Slug, string Title);
sealed record Unit(string Title, string Summary, List<int> Problems, List<Suggestion> Next);
sealed record Course(string Id, string Title, string Language, List<Unit> Units)
{
    public Lang Lang => Langs.Of(Language);
    public static string UnitHeading(int index, Unit unit) => $"Unit {index + 1}: {unit.Title}";
}

static class J
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string? Str(JsonNode? node, string key) => node?[key]?.GetValue<string>();
    public static string Req(JsonNode? node, string key) =>
        Str(node, key) ?? throw new InvalidOperationException($"Missing \"{key}\" in {node?.ToJsonString()}");
}

static class Manifest
{
    static string PathIn(string root) => Path.Combine(root, "data", "problems.json");

    public static List<Problem> Load(string root)
    {
        var path = PathIn(root);
        if (!File.Exists(path)) return [];
        var json = JsonNode.Parse(File.ReadAllText(path))!;
        return json["problems"]!.AsArray().Select(n => new Problem
        {
            Id = n!["id"]!.GetValue<int>(),
            Slug = J.Req(n, "slug"),
            Title = J.Req(n, "title"),
            Difficulty = J.Str(n, "difficulty") ?? "",
            PaidOnly = n["paidOnly"]?.GetValue<bool>() ?? false,
            Topics = n["topics"]?.AsArray().Select(t => t!.GetValue<string>()).ToList() ?? [],
            Solutions = n["solutions"]?.AsArray().Select(s => new SolutionInfo(
                J.Req(s, "language"), J.Req(s, "file"),
                DateTimeOffset.Parse(J.Req(s, "submittedAt"), CultureInfo.InvariantCulture),
                J.Str(s, "runtime"), J.Str(s, "memory"), J.Str(s, "runtimeBeats"), J.Str(s, "memoryBeats"))).ToList() ?? [],
        }).ToList();
    }

    public static void Save(string root, List<Problem> problems)
    {
        var list = new JsonArray();
        foreach (var p in problems.OrderBy(p => p.Id))
        {
            var solutions = new JsonArray();
            foreach (var s in p.Solutions.OrderBy(s => s.File, StringComparer.Ordinal))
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
                solutions.Add(o);
            }
            list.Add(new JsonObject
            {
                ["id"] = p.Id,
                ["slug"] = p.Slug,
                ["title"] = p.Title,
                ["difficulty"] = p.Difficulty,
                ["paidOnly"] = p.PaidOnly,
                ["topics"] = new JsonArray(p.Topics.Select(t => (JsonNode?)JsonValue.Create(t)).ToArray()),
                ["solutions"] = solutions,
            });
        }
        Files.Write(PathIn(root), new JsonObject { ["problems"] = list }.ToJsonString(J.Options) + "\n");
    }
}

static class Courses
{
    public static List<Course> Load(string root)
    {
        var path = Path.Combine(root, "courses", "courses.json");
        if (!File.Exists(path)) return [];
        var json = JsonNode.Parse(File.ReadAllText(path))!;
        return json["courses"]!.AsArray().Select(c => new Course(
            J.Req(c, "id"), J.Req(c, "title"), J.Req(c, "language"),
            c!["units"]!.AsArray().Select(u => new Unit(
                J.Req(u, "title"), J.Str(u, "summary") ?? "",
                u!["problems"]?.AsArray().Select(x => x!.GetValue<int>()).ToList() ?? [],
                u["next"]?.AsArray().Select(x => new Suggestion(x!["id"]!.GetValue<int>(), J.Req(x, "slug"), J.Req(x, "title"))).ToList() ?? [])).ToList())).ToList();
    }
}

static class Files
{
    const string Begin = "<!-- generated:start · edit data/problems.json or courses/courses.json, then run: dotnet run tools/LeetCodeSync.cs -- build -->";
    const string BeginPrefix = "<!-- generated:start";
    const string End = "<!-- generated:end -->";

    // Replaces the generated block, keeping hand-written text before and after it.
    public static int WriteGenerated(string path, string generated, string? newFilePrefix = null)
    {
        var block = $"{Begin}\n{generated.TrimEnd()}\n{End}";
        string text;
        if (File.Exists(path))
        {
            var old = File.ReadAllText(path).Replace("\r\n", "\n");
            int b = old.IndexOf(BeginPrefix, StringComparison.Ordinal), e = old.IndexOf(End, StringComparison.Ordinal);
            text = b >= 0 && e > b
                ? old[..b] + block + old[(e + End.Length)..]
                : old.TrimEnd() + "\n\n" + block + "\n";
        }
        else
        {
            text = (newFilePrefix ?? "") + block + "\n";
        }
        return Write(path, text) ? 1 : 0;
    }

    public static bool Write(string path, string text)
    {
        if (File.Exists(path) && File.ReadAllText(path).Replace("\r\n", "\n") == text) return false;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text, new UTF8Encoding(false));
        return true;
    }
}

static class Docs
{
    public static int Build(string root)
    {
        var problems = Manifest.Load(root);
        var courses = Courses.Load(root);
        var byId = problems.ToDictionary(p => p.Id);

        var membership = new Dictionary<int, List<(Course Course, int Unit)>>();
        foreach (var course in courses)
            for (var i = 0; i < course.Units.Count; i++)
                foreach (var id in course.Units[i].Problems)
                {
                    if (!byId.ContainsKey(id))
                        Console.Error.WriteLine($"warning: course \"{course.Id}\" lists problem {id}, which has no solution yet");
                    if (!membership.TryGetValue(id, out var list)) membership[id] = list = [];
                    list.Add((course, i));
                }

        var changed = 0;
        foreach (var p in problems)
            changed += Files.WriteGenerated(Path.Combine(root, "problems", p.Dir, "README.md"), ProblemPage(p, membership.GetValueOrDefault(p.Id) ?? []));
        foreach (var c in courses)
            changed += Files.WriteGenerated(Path.Combine(root, "courses", c.Id, "README.md"), CoursePage(c, byId), $"# {c.Title}\n\n");
        changed += Files.WriteGenerated(Path.Combine(root, "README.md"), Index(problems, courses, membership), "# LeetCode solutions\n\n");
        return changed;
    }

    static string ProblemPage(Problem p, List<(Course Course, int Unit)> units)
    {
        var sb = new StringBuilder();
        sb.Append($"# {p.Id}. {p.Title}\n\n");
        sb.Append($"{p.Difficulty} · {string.Join(", ", p.Topics)}{(p.PaidOnly ? " · Premium" : "")} · ");
        sb.Append($"[Problem on LeetCode]({LeetCodeUrl(p.Slug)})\n\n");
        sb.Append("| Language | Solution | Accepted |\n|---|---|---|\n");
        foreach (var s in SortedSolutions(p))
            sb.Append($"| {Langs.Of(s.Language).Name} | [{s.File}]({s.File}) | {s.SubmittedAt.UtcDateTime:yyyy-MM-dd} |\n");
        if (units.Count > 0)
            sb.Append("\nIn courses: ").Append(string.Join(" · ", units.Select(u =>
                $"[{u.Course.Title}, unit {u.Unit + 1}](../../courses/{u.Course.Id}/README.md#{Anchor(Course.UnitHeading(u.Unit, u.Course.Units[u.Unit]))})"))).Append('\n');
        return sb.ToString();
    }

    static string CoursePage(Course c, Dictionary<int, Problem> byId)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < c.Units.Count; i++)
        {
            var unit = c.Units[i];
            sb.Append($"## {Course.UnitHeading(i, unit)}\n\n");
            if (unit.Summary.Length > 0) sb.Append(unit.Summary).Append("\n\n");
            if (unit.Problems.Count == 0)
            {
                sb.Append("_No solutions yet._\n\n");
            }
            else
            {
                sb.Append("| # | Problem | Difficulty | Topics | Solution |\n|---:|---|---|---|---|\n");
                foreach (var id in unit.Problems)
                {
                    if (!byId.TryGetValue(id, out var p))
                    {
                        sb.Append($"| {id} | — | — | — | not yet |\n");
                        continue;
                    }
                    var s = p.In(c.Lang.Ext);
                    var link = s is null ? "not yet" : $"[{s.File}](../../problems/{p.Dir}/{s.File})";
                    sb.Append($"| {p.Id} | [{Esc(p.Title)}](../../problems/{p.Dir}/) | {p.Difficulty} | {string.Join(", ", p.Topics)} | {link} |\n");
                }
                sb.Append('\n');
            }
            if (unit.Next.Count > 0)
                sb.Append("Practice next: ").Append(string.Join(" · ", unit.Next.Select(n => $"[{n.Id}. {Esc(n.Title)}]({LeetCodeUrl(n.Slug)})"))).Append("\n\n");
        }
        return sb.ToString();
    }

    static string Index(List<Problem> problems, List<Course> courses, Dictionary<int, List<(Course Course, int Unit)>> membership)
    {
        var sb = new StringBuilder();
        if (courses.Count > 0)
        {
            sb.Append("## Courses\n\n| Course | Language | Units | Problems solved |\n|---|---|---:|---:|\n");
            foreach (var c in courses)
            {
                var solved = c.Units.SelectMany(u => u.Problems).Distinct()
                    .Count(id => problems.FirstOrDefault(p => p.Id == id)?.In(c.Lang.Ext) is not null);
                sb.Append($"| [{c.Title}](courses/{c.Id}/README.md) | {c.Lang.Name} | {c.Units.Count} | {solved} |\n");
            }
            sb.Append('\n');
        }

        var byDifficulty = string.Join(", ", new[] { "Easy", "Medium", "Hard" }
            .Select(d => (d, n: problems.Count(p => p.Difficulty == d))).Where(x => x.n > 0).Select(x => $"{x.n} {x.d.ToLowerInvariant()}"));
        var byLanguage = string.Join(", ", problems.SelectMany(p => p.Solutions).GroupBy(s => Langs.Of(s.Language).Name)
            .OrderBy(g => Langs.Rank(g.Key)).ThenBy(g => g.Key).Select(g => $"{g.Count()} in {g.Key}"));
        sb.Append($"## Problems\n\n{problems.Count} problems ({byDifficulty}); solutions: {byLanguage}.\n\n");
        sb.Append("| # | Problem | Difficulty | Topics | Solutions | Course unit |\n|---:|---|---|---|---|---|\n");
        foreach (var p in problems.OrderBy(p => p.Id))
        {
            var solutions = string.Join(" · ", SortedSolutions(p).Select(s => $"[{Langs.Of(s.Language).Name}](problems/{p.Dir}/{s.File})"));
            var units = string.Join(" · ", (membership.GetValueOrDefault(p.Id) ?? []).Select(u =>
                $"[{u.Course.Lang.Name} {u.Unit + 1}](courses/{u.Course.Id}/README.md#{Anchor(Course.UnitHeading(u.Unit, u.Course.Units[u.Unit]))})"));
            sb.Append($"| {p.Id} | [{Esc(p.Title)}](problems/{p.Dir}/) | {p.Difficulty} | {string.Join(", ", p.Topics)} | {solutions} | {(units.Length > 0 ? units : "—")} |\n");
        }
        return sb.ToString();
    }

    static IEnumerable<SolutionInfo> SortedSolutions(Problem p) =>
        p.Solutions.OrderBy(s => Langs.Rank(Langs.Of(s.Language).Name)).ThenBy(s => s.File, StringComparer.Ordinal);

    static string LeetCodeUrl(string slug) => $"https://leetcode.com/problems/{slug}/";
    static string Esc(string s) => s.Replace("|", "\\|");

    // GitHub heading anchors: lower case, punctuation dropped, spaces to hyphens.
    static string Anchor(string heading) => Regex.Replace(heading.ToLowerInvariant(), @"[^\p{L}\p{N} _-]", "").Replace(' ', '-');
}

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
        var csrf = env.GetValueOrDefault("LEETCODE_CSRF_TOKEN");
        if (string.IsNullOrWhiteSpace(csrf))
            csrf = RandomNumberGenerator.GetString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", 32);

        if (!dryRun && Git.Run(root, "status", "--porcelain").Trim().Length > 0)
            throw new InvalidOperationException("The working tree has uncommitted changes. Commit or stash them first, so every sync commit holds only synced files.");

        using var leetCode = new LeetCodeClient(session, csrf);
        var status = (await leetCode.Query("{ userStatus { isSignedIn username } }"))["userStatus"];
        if (status?["isSignedIn"]?.GetValue<bool>() != true)
            throw new InvalidOperationException("LeetCode did not accept LEETCODE_SESSION. Log in to leetcode.com again and copy a fresh cookie.");
        Console.WriteLine($"Signed in to LeetCode as {J.Str(status, "username")}.");

        var problems = Manifest.Load(root);
        var since = problems.SelectMany(p => p.Solutions).Select(s => s.SubmittedAt).DefaultIfEmpty(DateTimeOffset.MinValue).Max();

        // The list is newest first, so the first accepted submission per problem and language is the latest one.
        var latest = new Dictionary<(string Slug, string File), Submission>();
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
                latest.TryAdd((s.Slug, lang.File), s);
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
            var problem = problems.FirstOrDefault(p => p.Id == id);
            if (problem is null) problems.Add(problem = new Problem { Id = id });
            problem.Slug = s.Slug;
            problem.Title = J.Req(question, "title");
            problem.Difficulty = J.Str(question, "difficulty") ?? "";
            problem.PaidOnly = question["isPaidOnly"]?.GetValue<bool>() ?? false;
            problem.Topics = question["topicTags"]?.AsArray().Select(t => J.Req(t, "name")).ToList() ?? [];

            Files.Write(Path.Combine(root, "problems", problem.Dir, lang.File), code.Replace("\r\n", "\n").TrimEnd() + "\n");
            var existed = problem.Solutions.RemoveAll(x => x.File == lang.File) > 0;
            var info = new SolutionInfo(s.Lang, lang.File, s.At, s.Runtime, s.Memory,
                Percent(details?["runtimePercentile"]), Percent(details?["memoryPercentile"]));
            problem.Solutions.Add(info);
            Manifest.Save(root, problems);
            Docs.Build(root);

            Git.Run(root, ["add", "--", $"problems/{problem.Dir}", "data/problems.json", "README.md", .. Directory.Exists(Path.Combine(root, "courses")) ? new[] { "courses" } : []]);
            var date = s.At.ToString("yyyy-MM-dd'T'HH:mm:ssK", CultureInfo.InvariantCulture);
            var message = $"{(existed ? "Update" : "Add")} {lang.Name} solution: {id}. {problem.Title}\n\n" +
                          $"Accepted on LeetCode on {s.At.UtcDateTime:yyyy-MM-dd}.{Performance(info)}\n";
            Git.Run(root, new Dictionary<string, string> { ["GIT_AUTHOR_DATE"] = date, ["GIT_COMMITTER_DATE"] = date },
                ["commit", "--quiet", "-m", message]);
            Console.WriteLine($"  committed {id}. {problem.Title} ({lang.Name})");
            await Task.Delay(1000);
        }
        Console.WriteLine("Done. Check the new commits with `git log`, then publish them with `git push`.");
        return 0;
    }

    static string? Percent(JsonNode? value) =>
        value is null ? null : $"{value.GetValue<double>().ToString("0.##", CultureInfo.InvariantCulture)}%";

    static string Performance(SolutionInfo s)
    {
        if (s.Runtime is null || s.Memory is null) return "";
        var runtime = s.RuntimeBeats is null ? s.Runtime : $"{s.Runtime} (beats {s.RuntimeBeats})";
        var memory = s.MemoryBeats is null ? s.Memory : $"{s.Memory} (beats {s.MemoryBeats})";
        return $" Runtime {runtime}, memory {memory}.";
    }
}

sealed class LeetCodeClient : IDisposable
{
    readonly HttpClient http;

    public LeetCodeClient(string session, string csrf)
    {
        http = new HttpClient(new SocketsHttpHandler { UseCookies = false, AutomaticDecompression = DecompressionMethods.All })
        {
            BaseAddress = new Uri("https://leetcode.com/"),
            Timeout = TimeSpan.FromSeconds(30),
        };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("leetcode-solutions-sync/1.0");
        http.DefaultRequestHeaders.Referrer = new Uri("https://leetcode.com/");
        http.DefaultRequestHeaders.Add("Origin", "https://leetcode.com");
        http.DefaultRequestHeaders.Add("x-csrftoken", csrf);
        http.DefaultRequestHeaders.Add("Cookie", $"csrftoken={csrf}; LEETCODE_SESSION={session}");
    }

    public async Task<JsonNode> Query(string query, JsonObject? variables = null)
    {
        var body = new JsonObject { ["query"] = query, ["variables"] = variables ?? new JsonObject() }.ToJsonString();
        for (var attempt = 0; ; attempt++)
        {
            HttpResponseMessage response;
            try
            {
                response = await http.PostAsync("graphql/", new StringContent(body, Encoding.UTF8, "application/json"));
            }
            catch (HttpRequestException) when (attempt < 4)
            {
                await Backoff(attempt);
                continue;
            }
            using (response)
            {
                if ((response.StatusCode == HttpStatusCode.TooManyRequests || (int)response.StatusCode >= 500) && attempt < 4)
                {
                    await Backoff(attempt);
                    continue;
                }
                var text = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"LeetCode answered {(int)response.StatusCode} {response.StatusCode}.");
                var json = JsonNode.Parse(text) ?? throw new InvalidOperationException("LeetCode returned an empty answer.");
                if (json["errors"] is JsonArray { Count: > 0 } errors)
                    throw new InvalidOperationException($"LeetCode: {J.Str(errors[0], "message")}");
                return json["data"] ?? throw new InvalidOperationException("LeetCode returned no data.");
            }
        }
    }

    // LeetCode rate-limits its API: wait 3, 9, 27, 81 seconds.
    static Task Backoff(int attempt) => Task.Delay(TimeSpan.FromSeconds(Math.Pow(3, attempt + 1)));

    public void Dispose() => http.Dispose();
}

static class Env
{
    // Values from the environment win over .env in the repository root.
    public static Dictionary<string, string> Load(string root)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        var path = Path.Combine(root, ".env");
        if (File.Exists(path))
            foreach (var raw in File.ReadAllLines(path))
            {
                var line = raw.Trim();
                if (line.Length == 0 || line.StartsWith('#')) continue;
                var eq = line.IndexOf('=');
                if (eq <= 0) continue;
                values[line[..eq].Trim()] = line[(eq + 1)..].Trim().Trim('"', '\'');
            }
        foreach (var key in new[] { "LEETCODE_SESSION", "LEETCODE_CSRF_TOKEN" })
            if (Environment.GetEnvironmentVariable(key) is { Length: > 0 } value)
                values[key] = value;
        return values;
    }
}

static class Git
{
    public static string Run(string dir, params string[] args) => Run(dir, null, args);

    public static string Run(string dir, IDictionary<string, string>? env, string[] args)
    {
        var psi = new ProcessStartInfo("git")
        {
            WorkingDirectory = dir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
        };
        foreach (var a in args) psi.ArgumentList.Add(a);
        if (env is not null)
            foreach (var (key, value) in env) psi.Environment[key] = value;
        using var process = Process.Start(psi) ?? throw new InvalidOperationException("Could not start git.");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"git {string.Join(' ', args)} failed: {stderr.Trim()}");
        return stdout.Result;
    }
}
