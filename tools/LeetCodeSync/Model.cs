using System.Globalization;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace LeetCodeSync;

// Dir is the folder a language's files live in, Highlight the highlight.js language name.
sealed record Lang(string Name, string Ext, string Dir, string Highlight);

static class Langs
{
    public static readonly Dictionary<string, Lang> ByCode = new()
    {
        ["csharp"] = new("C#", "cs", "csharp", "csharp"),
        ["python3"] = new("Python", "py", "python", "python"),
        ["python"] = new("Python", "py", "python", "python"),
        ["pythondata"] = new("Python", "py", "python", "python"),
        ["c"] = new("C", "c", "c", "c"),
        ["cpp"] = new("C++", "cpp", "cpp", "cpp"),
        ["java"] = new("Java", "java", "java", "java"),
        ["javascript"] = new("JavaScript", "js", "javascript", "javascript"),
        ["typescript"] = new("TypeScript", "ts", "typescript", "typescript"),
        ["golang"] = new("Go", "go", "go", "go"),
        ["rust"] = new("Rust", "rs", "rust", "rust"),
        ["kotlin"] = new("Kotlin", "kt", "kotlin", "kotlin"),
        ["swift"] = new("Swift", "swift", "swift", "swift"),
        ["ruby"] = new("Ruby", "rb", "ruby", "ruby"),
        ["php"] = new("PHP", "php", "php", "php"),
        ["scala"] = new("Scala", "scala", "scala", "scala"),
        ["dart"] = new("Dart", "dart", "dart", "dart"),
        ["elixir"] = new("Elixir", "ex", "elixir", "elixir"),
        ["erlang"] = new("Erlang", "erl", "erlang", "erlang"),
        ["racket"] = new("Racket", "rkt", "racket", "scheme"),
        ["bash"] = new("Bash", "sh", "bash", "bash"),
        ["mysql"] = new("MySQL", "sql", "mysql", "sql"),
        ["mssql"] = new("MS SQL Server", "sql", "mssql", "sql"),
        ["oraclesql"] = new("Oracle SQL", "sql", "oraclesql", "sql"),
        ["postgresql"] = new("PostgreSQL", "sql", "postgresql", "sql"),
    };

    static readonly string[] Order = ["csharp", "python", "c"];

    public static Lang ByDir(string dir) =>
        ByCode.Values.FirstOrDefault(l => l.Dir == dir) ?? new(dir, dir, dir, "plaintext");

    public static int Rank(string dir) => Array.IndexOf(Order, dir) is var i and >= 0 ? i : Order.Length;

    // The language of a problem file such as "csharp/accepted.cs".
    public static Lang OfFile(string file) => ByDir(file.Split('/')[0]);
}

// A text in English and Czech; Czech falls back to English when it is missing.
sealed record Text(string En, string Cs)
{
    public static Text Of(JsonNode? node) => node switch
    {
        null => new("", ""),
        JsonValue v => new(v.GetValue<string>(), v.GetValue<string>()),
        _ => new(J.Str(node, "en") ?? "", J.Str(node, "cs") ?? J.Str(node, "en") ?? ""),
    };

    public string this[string lang] => lang == "cs" && Cs.Length > 0 ? Cs : En;
}

sealed record Accepted(string Language, string File, DateTimeOffset SubmittedAt,
    string? Runtime, string? Memory, string? RuntimeBeats, string? MemoryBeats);

// Implicit marks an accepted solution that no approach in problem.json mentions yet.
sealed record Approach(string Key, string? Time, string? Space, List<string> Files, bool Implicit = false);

// One "## Heading {#key}" section of an explanation file; Key is set for approach sections.
sealed record Section(string Title, string? Key, string Body);

sealed class Problem
{
    public int Id;
    public string Slug = "", Title = "", Difficulty = "";
    public bool PaidOnly;
    public List<string> Topics = [];
    public List<Accepted> Accepted = [];
    public List<Approach> Approaches = [];
    public string Folder = "";                   // repository-relative, e.g. problems/easy/0001-two-sum
    public Dictionary<string, List<Section>> Explanation = [];   // "en" / "cs" → sections

    public string Name => $"{Id:D4}-{Slug}";
    public string Level => Difficulty.ToLowerInvariant();

    public IEnumerable<Approach> AllApproaches
    {
        get
        {
            var listed = Approaches.SelectMany(a => a.Files).ToHashSet(StringComparer.Ordinal);
            return Approaches.Concat(Accepted
                .Where(a => !listed.Contains(a.File))
                .OrderBy(a => Langs.Rank(Langs.OfFile(a.File).Dir))
                .Select(a => new Approach("accepted-" + Langs.OfFile(a.File).Dir, null, null, [a.File], Implicit: true)));
        }
    }

    public Accepted? AcceptedFile(string file) => Accepted.FirstOrDefault(a => a.File == file);

    public IEnumerable<string> LangDirs => AllApproaches.SelectMany(a => a.Files).Select(f => f.Split('/')[0])
        .Distinct().OrderBy(Langs.Rank).ThenBy(d => d, StringComparer.Ordinal);

    public bool HasExplanation => Explanation.ContainsKey("en") || Explanation.ContainsKey("cs");

    // The approach heading from the explanation, in the given language when there is one.
    public string ApproachTitle(Approach a, string lang)
    {
        foreach (var l in new[] { lang, "en", "cs" })
            if (Explanation.TryGetValue(l, out var sections) && sections.FirstOrDefault(s => s.Key == a.Key) is { } s)
                return s.Title;
        if (a.Implicit)
            return lang == "cs" ? $"Moje přijaté řešení ({Langs.OfFile(a.Files[0]).Name})" : $"My accepted solution ({Langs.OfFile(a.Files[0]).Name})";
        return a.Key;
    }
}

sealed record Suggestion(int Id, string Slug, string Title);
sealed record Unit(string Key, Text Title, Text Summary, List<int> Problems, List<Suggestion> Next);
sealed record Course(string Id, Text Title, string LangDir, List<Unit> Units)
{
    public Lang Lang => Langs.ByDir(LangDir);
}

// Where a problem sits in a course.
sealed record Lesson(Course Course, int UnitIndex, int Position)
{
    public Unit Unit => Course.Units[UnitIndex];
}

sealed class Repo
{
    public string Root = "";
    public List<Problem> Problems = [];
    public List<Course> Courses = [];
    public Dictionary<int, List<Lesson>> Lessons = [];
    public string Academy = "";                  // base URL of the course pages, "academy" in courses/courses.json

    public Problem? Find(int id) => Problems.FirstOrDefault(p => p.Id == id);

    public static Repo Load(string root)
    {
        var repo = new Repo { Root = root, Problems = LoadProblems(root), Courses = LoadCourses(root), Academy = LoadAcademy(root) };
        foreach (var course in repo.Courses)
            for (var u = 0; u < course.Units.Count; u++)
                for (var i = 0; i < course.Units[u].Problems.Count; i++)
                {
                    var id = course.Units[u].Problems[i];
                    if (repo.Find(id) is null)
                        Console.Error.WriteLine($"warning: course \"{course.Id}\" lists problem {id}, which has no folder yet");
                    if (!repo.Lessons.TryGetValue(id, out var list)) repo.Lessons[id] = list = [];
                    list.Add(new Lesson(course, u, i));
                }
        return repo;
    }

    public static List<Problem> LoadProblems(string root)
    {
        var dir = Path.Combine(root, "problems");
        if (!Directory.Exists(dir)) return [];
        return Directory.EnumerateFiles(dir, "problem.json", SearchOption.AllDirectories)
            .Select(path => LoadProblem(root, path))
            .OrderBy(p => p.Id)
            .ToList();
    }

    static Problem LoadProblem(string root, string path)
    {
        var n = JsonNode.Parse(File.ReadAllText(path))!;
        var folder = Path.GetRelativePath(root, Path.GetDirectoryName(path)!).Replace('\\', '/');
        var p = new Problem
        {
            Id = n["id"]!.GetValue<int>(),
            Slug = J.Req(n, "slug"),
            Title = J.Req(n, "title"),
            Difficulty = J.Str(n, "difficulty") ?? "",
            PaidOnly = n["paidOnly"]?.GetValue<bool>() ?? false,
            Topics = n["topics"]?.AsArray().Select(t => t!.GetValue<string>()).ToList() ?? [],
            Accepted = n["accepted"]?.AsArray().Select(s => new Accepted(
                J.Req(s, "language"), J.Req(s, "file"),
                DateTimeOffset.Parse(J.Req(s, "submittedAt"), CultureInfo.InvariantCulture),
                J.Str(s, "runtime"), J.Str(s, "memory"), J.Str(s, "runtimeBeats"), J.Str(s, "memoryBeats"))).ToList() ?? [],
            Approaches = n["approaches"]?.AsArray().Select(a => new Approach(
                J.Req(a, "key"), J.Str(a, "time"), J.Str(a, "space"),
                a!["files"]?.AsArray().Select(f => f!.GetValue<string>()).ToList() ?? [])).ToList() ?? [],
            Folder = folder,
        };
        if (!string.Equals(Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(path)!)), p.Level, StringComparison.Ordinal))
            Console.Error.WriteLine($"warning: {folder} is {p.Difficulty} on LeetCode; move it to problems/{p.Level}/");
        foreach (var file in p.AllApproaches.SelectMany(a => a.Files))
            if (!File.Exists(Path.Combine(root, folder, file)))
                Console.Error.WriteLine($"warning: {folder}/problem.json names {file}, which does not exist");
        foreach (var lang in new[] { "en", "cs" })
        {
            var md = Path.Combine(root, folder, $"explanation.{lang}.md");
            if (File.Exists(md)) p.Explanation[lang] = Markdown.Sections(File.ReadAllText(md));
        }
        return p;
    }

    // The explanation of a problem in a course, e.g. https://akademie.hittl.cz/csharp/0001-two-sum/
    public string AcademyUrl(Course c, Problem p) => $"{Academy}{c.Id}/{Path.GetFileName(p.Folder)}/";

    static string LoadAcademy(string root)
    {
        var path = Path.Combine(root, "courses", "courses.json");
        return File.Exists(path) ? J.Str(JsonNode.Parse(File.ReadAllText(path)), "academy") ?? "" : "";
    }

    static List<Course> LoadCourses(string root)
    {
        var path = Path.Combine(root, "courses", "courses.json");
        if (!File.Exists(path)) return [];
        var json = JsonNode.Parse(File.ReadAllText(path))!;
        return json["courses"]!.AsArray().Select(c => new Course(
            J.Req(c, "id"), Text.Of(c!["title"]), J.Req(c, "language"),
            c["units"]!.AsArray().Select(u => new Unit(
                J.Req(u, "key"), Text.Of(u!["title"]), Text.Of(u["summary"]),
                u["problems"]?.AsArray().Select(x => x!.GetValue<int>()).ToList() ?? [],
                u["next"]?.AsArray().Select(x => new Suggestion(x!["id"]!.GetValue<int>(), J.Req(x, "slug"), J.Req(x, "title"))).ToList() ?? [])).ToList())).ToList();
    }

    // Text of a content file such as courses/csharp/hash-tables.en.md, or null when it does not exist.
    public string? Content(string relativePath)
    {
        var path = Path.Combine(Root, relativePath);
        return File.Exists(path) ? File.ReadAllText(path).Replace("\r\n", "\n") : null;
    }
}

static partial class Markdown
{
    [GeneratedRegex(@"^##\s+(.+?)(?:\s*\{#([a-z0-9-]+)\})?\s*$")]
    private static partial Regex Heading();

    // Splits a Markdown file at its "## " headings. Text before the first heading is dropped.
    public static List<Section> Sections(string text)
    {
        var sections = new List<Section>();
        string? title = null, key = null;
        var body = new List<string>();
        var inFence = false;
        foreach (var line in text.Replace("\r\n", "\n").Split('\n'))
        {
            if (line.TrimStart().StartsWith("```")) inFence = !inFence;
            var m = inFence ? Match.Empty : Heading().Match(line);
            if (m.Success)
            {
                if (title is not null) sections.Add(new(title, key, string.Join('\n', body).Trim()));
                title = m.Groups[1].Value;
                key = m.Groups[2].Success ? m.Groups[2].Value : null;
                body.Clear();
            }
            else if (title is not null)
            {
                body.Add(line);
            }
        }
        if (title is not null) sections.Add(new(title, key, string.Join('\n', body).Trim()));
        return sections;
    }
}
