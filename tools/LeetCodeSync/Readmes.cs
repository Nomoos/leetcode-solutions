using System.Text;
using System.Text.RegularExpressions;

namespace LeetCodeSync;

// The README files GitHub shows: plain Markdown in English. Explanations live in the courses on the academy site.
static class Readmes
{
    static readonly string[] Levels = ["Easy", "Medium", "Hard"];

    public static int Build(Repo repo)
    {
        var changed = 0;
        foreach (var p in repo.Problems)
            changed += Files.WriteGenerated(Path.Combine(repo.Root, p.Folder, "README.md"), ProblemPage(repo, p));
        foreach (var c in repo.Courses)
            changed += Files.WriteGenerated(Path.Combine(repo.Root, "courses", c.Id, "README.md"), CoursePage(repo, c), $"# {c.Title.En}\n\n");
        changed += Files.WriteGenerated(Path.Combine(repo.Root, "README.md"), Index(repo), "# LeetCode solutions\n\n");
        return changed;
    }

    static string ProblemPage(Repo repo, Problem p)
    {
        var sb = new StringBuilder();
        sb.Append($"# {p.Id}. {p.Title}\n\n");
        sb.Append($"{p.Difficulty} · {string.Join(", ", p.Topics)}{(p.PaidOnly ? " · Premium" : "")} · [Problem on LeetCode]({LeetCodeUrl(p.Slug)})\n\n");
        if (AcademyLinks(repo, p, false) is { Length: > 0 } links)
            sb.Append($"Explanation and detailed analysis for course participants (sign-in required): {links}\n\n");

        sb.Append("| Approach | Time | Space | Code |\n|---|---|---|---|\n");
        foreach (var a in p.AllApproaches)
        {
            var code = string.Join(" · ", a.Files.Select(f =>
                $"[{Langs.OfFile(f).Name}]({f})" + (p.AcceptedFile(f) is { } acc ? $" (accepted {acc.SubmittedAt.UtcDateTime:yyyy-MM-dd})" : "")));
            sb.Append($"| {Esc(p.ApproachTitle(a, "en"))} | {a.Time ?? "—"} | {a.Space ?? "—"} | {code} |\n");
        }

        var tests = p.LangDirs.Select(d => (Dir: d, File: TestFile(repo, p, d))).Where(t => t.File is not null).ToList();
        if (tests.Count > 0)
            sb.Append("\nTests: ").Append(string.Join(" · ", tests.Select(t => $"[{Langs.ByDir(t.Dir).Name}]({t.File})"))).Append('\n');

        if (repo.Lessons.GetValueOrDefault(p.Id) is { Count: > 0 } lessons)
            sb.Append("\nIn courses: ").Append(string.Join(" · ", lessons.Select(l =>
                $"[{l.Course.Title.En}, unit {l.UnitIndex + 1}](../../../courses/{l.Course.Id}/README.md#{Anchor(UnitHeading(l.UnitIndex, l.Unit))})"))).Append('\n');
        return sb.ToString();
    }

    public static string? TestFile(Repo repo, Problem p, string dir)
    {
        var file = $"{dir}/tests.{Langs.ByDir(dir).Ext}";
        return File.Exists(Path.Combine(repo.Root, p.Folder, file)) ? file : null;
    }

    static string CoursePage(Repo repo, Course c)
    {
        var sb = new StringBuilder();
        if (repo.Academy.Length > 0)
            sb.Append($"Lessons, explanations and detailed analysis for course participants (sign-in required): {repo.Academy}{c.Id}/\n\n");
        for (var i = 0; i < c.Units.Count; i++)
        {
            var unit = c.Units[i];
            sb.Append($"## {UnitHeading(i, unit)}\n\n");
            if (unit.Summary.En.Length > 0) sb.Append(unit.Summary.En).Append("\n\n");
            if (unit.Problems.Count == 0)
            {
                sb.Append("_No solutions yet._\n\n");
            }
            else
            {
                sb.Append("| # | Problem | Difficulty | Topics | Solution |\n|---:|---|---|---|---|\n");
                foreach (var id in unit.Problems)
                {
                    if (repo.Find(id) is not { } p)
                    {
                        sb.Append($"| {id} | — | — | — | not yet |\n");
                        continue;
                    }
                    var file = p.Accepted.FirstOrDefault(a => Langs.OfFile(a.File).Dir == c.LangDir)?.File;
                    var link = file is null ? "not yet" : $"[{Path.GetFileName(file)}](../../{p.Folder}/{file})";
                    sb.Append($"| {p.Id} | [{Esc(p.Title)}](../../{p.Folder}/) | {p.Difficulty} | {string.Join(", ", p.Topics)} | {link} |\n");
                }
                sb.Append('\n');
            }
            if (unit.Next.Count > 0)
                sb.Append("Practice next: ").Append(string.Join(" · ", unit.Next.Select(n => $"[{n.Id}. {Esc(n.Title)}]({LeetCodeUrl(n.Slug)})"))).Append("\n\n");
        }
        return sb.ToString();
    }

    static string Index(Repo repo)
    {
        var problems = repo.Problems;
        var sb = new StringBuilder();
        if (repo.Courses.Count > 0)
        {
            sb.Append("## Courses\n\n| Course | Language | Units | Problems solved |\n|---|---|---:|---:|\n");
            foreach (var c in repo.Courses)
            {
                var solved = c.Units.SelectMany(u => u.Problems).Distinct()
                    .Count(id => repo.Find(id)?.Accepted.Any(a => Langs.OfFile(a.File).Dir == c.LangDir) == true);
                sb.Append($"| [{c.Title.En}](courses/{c.Id}/README.md) | {c.Lang.Name} | {c.Units.Count} | {solved} |\n");
            }
            sb.Append('\n');
        }

        var dirs = problems.SelectMany(p => p.LangDirs).Distinct().OrderBy(Langs.Rank).ToList();
        sb.Append("## Problems\n\nSolved problems by difficulty and language:\n\n");
        sb.Append("| | ").Append(string.Join(" | ", dirs.Select(d => Langs.ByDir(d).Name))).Append(" | Problems |\n");
        sb.Append("|---|").Append(string.Concat(dirs.Select(_ => "---:|"))).Append("---:|\n");
        foreach (var level in Levels.Append("Total"))
        {
            var rows = level == "Total" ? problems : problems.Where(p => p.Difficulty == level).ToList();
            sb.Append($"| {level} | ").Append(string.Join(" | ", dirs.Select(d => rows.Count(p => p.LangDirs.Contains(d)))))
              .Append($" | {rows.Count} |\n");
        }

        foreach (var level in Levels)
        {
            var rows = problems.Where(p => p.Difficulty == level).ToList();
            if (rows.Count == 0) continue;
            sb.Append($"\n### {level}\n\n| # | Problem | Topics | Solutions | Explanation | Course unit |\n|---:|---|---|---|---|---|\n");
            foreach (var p in rows)
            {
                var solutions = string.Join(" · ", p.LangDirs.Select(d =>
                {
                    var n = p.AllApproaches.Count(a => a.Files.Any(f => f.StartsWith(d + "/", StringComparison.Ordinal)));
                    return $"[{Langs.ByDir(d).Name}]({p.Folder}/{d}/)" + (n > 1 ? $" ({n})" : "");
                }));
                var explained = AcademyLinks(repo, p, true) is { Length: > 0 } links ? links : "—";
                var units = string.Join(" · ", (repo.Lessons.GetValueOrDefault(p.Id) ?? []).Select(l =>
                    $"[{l.Course.Lang.Name} {l.UnitIndex + 1}](courses/{l.Course.Id}/README.md#{Anchor(UnitHeading(l.UnitIndex, l.Unit))})"));
                sb.Append($"| {p.Id} | [{Esc(p.Title)}]({p.Folder}/) | {string.Join(", ", p.Topics)} | {solutions} | {explained} | {(units.Length > 0 ? units : "—")} |\n");
            }
        }
        return sb.ToString();
    }

    // Links to the problem's explanation in each course that teaches it; empty when there is none.
    static string AcademyLinks(Repo repo, Problem p, bool languageOnly) =>
        repo.Academy.Length == 0 ? "" : string.Join(" · ", (repo.Lessons.GetValueOrDefault(p.Id) ?? []).Select(l => l.Course).Distinct()
            .Select(c => $"[{(languageOnly ? c.Lang.Name : c.Title.En)}]({repo.AcademyUrl(c, p)})"));

    public static string UnitHeading(int index, Unit unit) => $"Unit {index + 1}: {unit.Title.En}";
    public static string LeetCodeUrl(string slug) => $"https://leetcode.com/problems/{slug}/";
    static string Esc(string s) => s.Replace("|", "\\|");

    // GitHub heading anchors: lower case, punctuation dropped, spaces to hyphens.
    static string Anchor(string heading) => Regex.Replace(heading.ToLowerInvariant(), @"[^\p{L}\p{N} _-]", "").Replace(' ', '-');
}
