using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace LeetCodeSync;

// verify: runs every solution against the tests in its language folder (csharp/tests.cs, python/tests.py,
// javascript/tests.js). bench: times every C# solution with csharp/bench.cs and saves the results.
// C# solutions are compiled into one temporary project, each wrapped in its own namespace so that all the
// "Solution" classes can coexist. Every run gets its own folder, so several runs can work in parallel.
static partial class Verify
{
    sealed record Case(Problem Problem, string Dir, string Solution, string Snippet);

    public static int Run(string root, int? only)
    {
        var cases = Collect(root, only, "tests", reportMissing: true);
        var failures = 0;
        var csharp = cases.Where(c => c.Dir == "csharp").ToList();
        if (csharp.Count > 0) failures += CSharp(root, csharp, bench: false).Failures;
        foreach (var dir in new[] { "python", "javascript" })
        {
            var group = cases.Where(c => c.Dir == dir).ToList();
            if (group.Count > 0) failures += Script(root, group, dir);
        }
        foreach (var c in cases.Where(c => c.Dir is not ("csharp" or "python" or "javascript")))
            Console.WriteLine($"skipped   {c.Problem.Folder}/{c.Solution} (no test runner for {Langs.ByDir(c.Dir).Name})");

        Console.WriteLine(failures == 0 ? "All tests passed." : $"{failures} failed.");
        return failures == 0 ? 0 : 1;
    }

    public static int Bench(string root, int? only)
    {
        var cases = Collect(root, only, "bench", reportMissing: false).Where(c => c.Dir == "csharp").ToList();
        if (cases.Count == 0)
        {
            Console.WriteLine("No csharp/bench.cs found.");
            return 0;
        }
        var (failures, output) = CSharp(root, cases, bench: true);
        var lines = output.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.StartsWith("BENCH ")).Select(l => JsonNode.Parse(l[6..])!).ToList();
        var environment = Environment(root);
        foreach (var group in cases.GroupBy(c => c.Problem))
        {
            var results = new JsonArray(lines.Where(l => group.Any(c => $"{c.Problem.Folder}/{c.Solution}" == J.Str(l, "path")))
                .Select(l => { var o = l.DeepClone().AsObject(); o["file"] = J.Str(l, "path")![(group.Key.Folder.Length + 1)..]; o.Remove("path"); return (JsonNode?)o; }).ToArray());
            var report = new JsonObject
            {
                ["problem"] = group.Key.Id,
                ["measured"] = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["environment"] = environment.DeepClone(),
                ["method"] = "Release build. For each input size: one warm-up call, then 15 samples of a batch sized to take about 20 ms; time per call = sample time / batch size. Allocated bytes are per call. A size is skipped when one call takes over a second.",
                ["results"] = results,
            };
            var path = Path.Combine(root, "benchmarks", "results", $"{group.Key.Name}.json");
            Files.Write(path, report.ToJsonString(J.Options) + "\n");
            Console.WriteLine($"saved     benchmarks/results/{group.Key.Name}.json ({results.Count} measurements)");
        }
        return failures == 0 ? 0 : 1;
    }

    static List<Case> Collect(string root, int? only, string snippetName, bool reportMissing)
    {
        var problems = Repo.LoadProblems(root).Where(p => only is null || p.Id == only).ToList();
        if (problems.Count == 0)
            throw new InvalidOperationException(only is null ? "No problems found." : $"Problem {only} not found.");
        var cases = new List<Case>();
        foreach (var p in problems)
            foreach (var dir in Directory.EnumerateDirectories(Path.Combine(root, p.Folder)).Select(Path.GetFileName).OfType<string>().OrderBy(Langs.Rank))
            {
                var lang = Langs.ByDir(dir);
                var snippet = $"{dir}/{snippetName}.{lang.Ext}";
                var solutions = Directory.EnumerateFiles(Path.Combine(root, p.Folder, dir), $"*.{lang.Ext}")
                    .Select(f => $"{dir}/{Path.GetFileName(f)}")
                    .Where(f => f != $"{dir}/tests.{lang.Ext}" && f != $"{dir}/bench.{lang.Ext}")
                    .OrderBy(f => f, StringComparer.Ordinal).ToList();
                if (!File.Exists(Path.Combine(root, p.Folder, snippet)))
                {
                    if (reportMissing) foreach (var s in solutions) Console.WriteLine($"no tests  {p.Folder}/{s}");
                    continue;
                }
                cases.AddRange(solutions.Select(s => new Case(p, dir, s, snippet)));
            }
        return cases;
    }

    [GeneratedRegex(@"^[ \t]*using[ \t]+(?:static[ \t]+)?[\w.]+(?:[ \t]*=[ \t]*[\w.<>, ]+)?[ \t]*;[ \t]*\r?$", RegexOptions.Multiline)]
    private static partial Regex UsingLine();

    static (int Failures, string Output) CSharp(string root, List<Case> cases, bool bench)
    {
        var work = Path.Combine(Path.GetTempPath(), "leetcode-verify", $"{(bench ? "bench" : "verify")}-{System.Environment.ProcessId}");
        if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        Directory.CreateDirectory(work);

        var usings = new SortedSet<string>(StringComparer.Ordinal) { "using System.Text;", "using System.Numerics;" };
        string Strip(string code)
        {
            foreach (Match m in UsingLine().Matches(code)) usings.Add(m.Value.Trim());
            return UsingLine().Replace(code, "");   // keeps the empty line, so line numbers still match
        }

        var program = new StringBuilder("var cases = new (string Name, System.Action Run)[]\n{\n");
        for (var i = 0; i < cases.Count; i++)
        {
            var c = cases[i];
            var ns = $"Case{i:D3}";
            var solutionPath = Path.GetFullPath(Path.Combine(root, c.Problem.Folder, c.Solution));
            var snippetPath = Path.GetFullPath(Path.Combine(root, c.Problem.Folder, c.Snippet));
            // #line points compiler errors and stack traces at the real files.
            File.WriteAllText(Path.Combine(work, $"{ns}.cs"),
                $"namespace {ns}\n{{\n#line 1 \"{solutionPath}\"\n{Strip(File.ReadAllText(solutionPath))}\n#line default\n" +
                $"static class Snippet\n{{\npublic static void Run()\n{{\n#line 1 \"{snippetPath}\"\n{Strip(File.ReadAllText(snippetPath))}\n#line default\n}}\n}}\n}}\n");
            program.Append($"    (\"{c.Problem.Folder}/{c.Solution}\", {ns}.Snippet.Run),\n");
        }
        program.Append(bench
            ? """
              };
              foreach (var (name, run) in cases)
              {
                  Bench.Start(name);
                  try { run(); }
                  catch (Exception e) { Console.WriteLine($"FAIL      {name}: {e.Message}"); }
              }
              return 0;

              """
            : """
              };
              var failed = 0;
              foreach (var (name, run) in cases)
              {
                  try { run(); Console.WriteLine($"pass      {name}"); }
                  catch (Exception e) { failed++; Console.WriteLine($"FAIL      {name}: {(e is CheckFailed ? e.Message : e.ToString())}"); }
              }
              return failed;

              """);
        File.WriteAllText(Path.Combine(work, "Program.cs"), program.ToString());
        File.WriteAllText(Path.Combine(work, "GlobalUsings.cs"), string.Join('\n', usings.Select(u => "global " + u)) + "\n");
        File.Copy(Path.Combine(root, "tools", "LeetCodeSync", "verify", "Helpers.cs"), Path.Combine(work, "Helpers.cs"), overwrite: true);
        File.Copy(Path.Combine(root, "tools", "LeetCodeSync", "nuget.config"), Path.Combine(work, "nuget.config"), overwrite: true);
        File.WriteAllText(Path.Combine(work, "Verify.csproj"), """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>disable</Nullable>
                <LangVersion>latest</LangVersion>
                <InvariantGlobalization>true</InvariantGlobalization>
                <TieredPGO>true</TieredPGO>
                <NoWarn>$(NoWarn);CS0108;CS0162;CS0168;CS0169;CS0219;CS0414;CS0649;CS1998;CS8618;CS8981</NoWarn>
              </PropertyGroup>
            </Project>

            """);

        Console.WriteLine($"Building {cases.Count} C# solution(s)...");
        var (_, output) = Proc.Run("dotnet", work, ["run", "--nologo", "-v", "q", "-c", "Release"]);
        try { Directory.Delete(work, recursive: true); } catch (IOException) { /* still locked; the temp folder is cleaned later */ }
        var lines = output.Split('\n').Select(l => l.TrimEnd('\r')).ToList();
        var results = lines.Where(l => l.StartsWith("pass") || l.StartsWith("FAIL") || l.StartsWith("BENCH")).ToList();
        if (results.Count == 0)
        {
            Console.WriteLine("The C# project did not build:");
            foreach (var line in lines.Where(l => l.Contains(": error ")).Distinct().Take(30))
                Console.WriteLine("  " + line.Trim());
            return (cases.Count, output);
        }
        foreach (var line in results)
            Console.WriteLine(line.StartsWith("BENCH") ? "measured  " + Summary(line) : line);
        return (results.Count(l => l.StartsWith("FAIL")), output);
    }

    static string Summary(string line)
    {
        var n = JsonNode.Parse(line[6..])!;
        var skipped = J.Str(n, "skipped");
        return $"{J.Str(n, "path")}  n={n["n"]}  " + (skipped ?? $"median {Units.Time(n["medianNs"]!.GetValue<double>())}");
    }

    static int Script(string root, List<Case> cases, string dir)
    {
        var (exe, runner, flags) = dir == "python"
            ? (System.Environment.GetEnvironmentVariable("PYTHON") is { Length: > 0 } p ? p : "python", "run.py", new[] { "-I", "-X", "utf8" })
            : ("node", "run.mjs", Array.Empty<string>());
        var failures = 0;
        foreach (var group in cases.GroupBy(c => (c.Problem.Folder, c.Snippet)))
        {
            var args = new List<string>(flags) { Path.Combine(root, "tools", "LeetCodeSync", "verify", runner), $"{group.Key.Folder}/{group.Key.Snippet}" };
            args.AddRange(group.Select(c => $"{c.Problem.Folder}/{c.Solution}"));
            var (exit, output) = Proc.Run(exe, root, args);
            Console.Write(output.Replace("\r\n", "\n"));
            if (exit != 0) failures += Math.Max(1, output.Split('\n').Count(l => l.StartsWith("FAIL")));
        }
        return failures;
    }

    static JsonObject Environment(string root)
    {
        string cpu = System.Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "";
        if (OperatingSystem.IsWindows())
        {
            var (exit, output) = Proc.Run("reg", root, ["query", @"HKLM\HARDWARE\DESCRIPTION\System\CentralProcessor\0", "/v", "ProcessorNameString"]);
            var m = Regex.Match(output, @"REG_SZ\s+(.+)");
            if (exit == 0 && m.Success) cpu = m.Groups[1].Value.Trim();
        }
        else if (File.Exists("/proc/cpuinfo"))
        {
            cpu = File.ReadLines("/proc/cpuinfo").FirstOrDefault(l => l.StartsWith("model name"))?.Split(':', 2)[1].Trim() ?? cpu;
        }
        var (_, sdk) = Proc.Run("dotnet", root, ["--version"]);
        return new JsonObject
        {
            ["cpu"] = cpu,
            ["logicalCores"] = System.Environment.ProcessorCount,
            ["os"] = RuntimeInformation.OSDescription,
            ["runtime"] = $".NET SDK {sdk.Trim()}",
            ["configuration"] = "Release",
        };
    }
}

static class Units
{
    public static string Time(double ns) => ns switch
    {
        < 1_000 => $"{ns:0} ns",
        < 1_000_000 => $"{ns / 1_000:0.#} µs",
        < 1_000_000_000 => $"{ns / 1_000_000:0.#} ms",
        _ => $"{ns / 1_000_000_000:0.##} s",
    };

    public static string Bytes(double b) => b switch
    {
        < 1024 => $"{b:0} B",
        < 1024 * 1024 => $"{b / 1024:0.#} KiB",
        _ => $"{b / 1024 / 1024:0.#} MiB",
    };
}
