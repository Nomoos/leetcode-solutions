using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace LeetCodeSync;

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

static class Files
{
    public const string Begin = "<!-- generated:start · edit problem.json or courses/courses.json, then run: dotnet run --project tools/LeetCodeSync -- build -->";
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

    public static bool Write(string path, string text) => Write(path, new UTF8Encoding(false).GetBytes(text));

    public static bool Write(string path, byte[] bytes)
    {
        if (File.Exists(path))
        {
            var old = File.ReadAllBytes(path);
            if (old.AsSpan().SequenceEqual(bytes)) return false;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, bytes);
        return true;
    }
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

static class Proc
{
    public static (int ExitCode, string Output) Run(string file, string dir, IEnumerable<string> args, IDictionary<string, string>? env = null)
    {
        var psi = new ProcessStartInfo(file)
        {
            WorkingDirectory = dir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var a in args) psi.ArgumentList.Add(a);
        if (env is not null)
            foreach (var (key, value) in env) psi.Environment[key] = value;
        using var process = Process.Start(psi) ?? throw new InvalidOperationException($"Could not start {file}.");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        var output = stdout.Result + stderr;
        return (process.ExitCode, output);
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

sealed class LeetCodeClient : IDisposable
{
    readonly HttpClient http;

    // Without a session only public data (problem lists and metadata) is available.
    public LeetCodeClient(string? session = null, string? csrf = null)
    {
        if (string.IsNullOrWhiteSpace(csrf))
            csrf = RandomNumberGenerator.GetString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", 32);
        http = new HttpClient(new SocketsHttpHandler { UseCookies = false, AutomaticDecompression = DecompressionMethods.All })
        {
            BaseAddress = new Uri("https://leetcode.com/"),
            Timeout = TimeSpan.FromSeconds(30),
        };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("leetcode-solutions-sync/1.0");
        http.DefaultRequestHeaders.Referrer = new Uri("https://leetcode.com/");
        http.DefaultRequestHeaders.Add("Origin", "https://leetcode.com");
        http.DefaultRequestHeaders.Add("x-csrftoken", csrf);
        http.DefaultRequestHeaders.Add("Cookie", string.IsNullOrWhiteSpace(session)
            ? $"csrftoken={csrf}"
            : $"csrftoken={csrf}; LEETCODE_SESSION={session}");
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
