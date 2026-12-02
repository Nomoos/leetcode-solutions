// LeetCode sync, tests and README builder for this repository.
//
//   dotnet run --project tools/LeetCodeSync -- sync [--dry-run]
//       Fetch the accepted submissions newer than the newest one in problems/*/*/problem.json, save each
//       as problems/<difficulty>/<id>-<slug>/<language>/accepted.<ext>, rebuild and commit it, dated when
//       LeetCode accepted it. --dry-run only lists what would be synced. Review the commits, then git push.
//
//   dotnet run --project tools/LeetCodeSync -- bench [problem id]
//       Time every C# solution with csharp/bench.cs and save the results in benchmarks/results/.
//
//   dotnet run --project tools/LeetCodeSync -- build
//       Regenerate the README files.
//
//   dotnet run --project tools/LeetCodeSync -- verify [problem id]
//       Run every solution against the tests next to it (csharp/tests.cs, python/tests.py).
//
// sync needs LEETCODE_SESSION (the leetcode.com session cookie) in the environment or in .env in the
// repository root. LEETCODE_CSRF_TOKEN is optional: LeetCode only checks that the cookie and the header
// carry the same value, so a random one is used when it is not set.

using LeetCodeSync;

var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "";
var dryRun = args.Contains("--dry-run");

try
{
    var root = Git.Run(Directory.GetCurrentDirectory(), "rev-parse", "--show-toplevel").Trim();
    switch (command)
    {
        case "build":
            var changed = Build.Run(root);
            Console.WriteLine(changed == 0 ? "Everything is up to date." : $"Updated {changed} file(s).");
            return 0;
        case "sync":
            return await Sync.Run(root, dryRun);
        case "verify":
            return Verify.Run(root, ProblemFilter());
        case "bench":
            return Verify.Bench(root, ProblemFilter());
        default:
            Console.WriteLine("Usage: dotnet run --project tools/LeetCodeSync -- sync [--dry-run] | build | verify [id] | bench [id]");
            return 2;
    }
}
catch (Exception e) when (e is InvalidOperationException or HttpRequestException or IOException or FormatException)
{
    Console.Error.WriteLine($"error: {e.Message}");
    return 1;
}

int? ProblemFilter() => args.Skip(1).FirstOrDefault(a => !a.StartsWith("--")) is { } id ? int.Parse(id) : null;

namespace LeetCodeSync
{
    static class Build
    {
        public static int Run(string root)
        {
            var repo = Repo.Load(root);
            return Readmes.Build(repo);
        }
    }
}
