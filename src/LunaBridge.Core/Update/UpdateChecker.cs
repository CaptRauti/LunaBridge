using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;

namespace LunaBridge.Core.Update;

/// <summary>
/// The running build's version. The release archive carries a <c>VERSION</c> file next to the
/// binaries (written by <c>packaging\build-release.ps1</c>); a dev build has none, then the assembly
/// version is used. Everything here is best-effort — an unreadable version must never be an error,
/// because the only thing it feeds is "is there something newer?".
/// </summary>
public static class LunaVersion
{
    /// <summary>Version of the running process ("0.2.0"), never null/empty.</summary>
    public static string Current { get; } = Read();

    /// <summary>Path of the VERSION file the running build looks at (for diagnostics/logs).</summary>
    public static string VersionFilePath { get; } =
        Path.Combine(AppContext.BaseDirectory, "VERSION");

    private static string Read()
    {
        try
        {
            if (File.Exists(VersionFilePath))
            {
                var text = File.ReadAllText(VersionFilePath).Trim();
                if (text.Length > 0) return text;
            }
        }
        catch { /* unreadable VERSION: fall through to the assembly version */ }

        var asm = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
        var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(info)) return info.Split('+')[0].Trim();
        return asm.GetName().Version?.ToString(3) ?? "0.0.0";
    }

    /// <summary>Strips the decoration GitHub tags carry: "v0.2.0" → "0.2.0".</summary>
    public static string Normalize(string? version)
    {
        if (string.IsNullOrWhiteSpace(version)) return "0.0.0";
        var v = version.Trim();
        if (v.StartsWith('v') || v.StartsWith('V')) v = v[1..];
        return v.Split('+')[0].Trim();
    }

    /// <summary>
    /// True when <paramref name="candidate"/> is a newer release than <paramref name="current"/>.
    /// Numeric part-by-part compare, so "2026.11.29" and "0.10.0" both work; a pre-release suffix
    /// ("0.2.0-rc1") loses against the plain version. Unparsable parts compare as text, which keeps
    /// an odd tag from throwing inside an update check.
    /// </summary>
    public static bool IsNewer(string candidate, string current)
    {
        var a = Normalize(candidate).Split('-')[0].Split('.');
        var b = Normalize(current).Split('-')[0].Split('.');
        for (int i = 0; i < Math.Max(a.Length, b.Length); i++)
        {
            var pa = i < a.Length ? a[i] : "0";
            var pb = i < b.Length ? b[i] : "0";
            int cmp = int.TryParse(pa, out var na) && int.TryParse(pb, out var nb)
                ? na.CompareTo(nb)
                : string.Compare(pa, pb, StringComparison.OrdinalIgnoreCase);
            if (cmp != 0) return cmp > 0;
        }
        // same numbers: a plain version beats a pre-release of it
        bool aPre = Normalize(candidate).Contains('-');
        bool bPre = Normalize(current).Contains('-');
        return bPre && !aPre;
    }
}

/// <summary>One release of the GitHub repository, reduced to what an updater needs.</summary>
public sealed record UpdateInfo(
    string Version,
    string TagName,
    string AssetName,
    string AssetUrl,
    string? Sha256Url,
    string ReleaseUrl,
    string? Notes)
{
    /// <summary>True when the release publishes a checksum for the archive itself. Without it the
    /// download can only be trusted on the TLS chain, so the UI has to say so before installing.</summary>
    public bool HasChecksum => !string.IsNullOrWhiteSpace(Sha256Url);
}

/// <summary>
/// Checks the GitHub releases of the project and downloads the archive. Only reads: nothing is
/// installed here (the client hands the archive to the installer, which needs one UAC prompt).
/// </summary>
public sealed class UpdateChecker
{
    public const string DefaultRepo = "CaptRauti/LunaBridge";

    private readonly string _repo;
    private readonly HttpClient _http;

    public UpdateChecker(string repo = DefaultRepo, HttpClient? http = null)
    {
        _repo = repo;
        _http = http ?? Shared;
    }

    /// <summary>One shared client: a new HttpClient per check would exhaust the sockets.</summary>
    private static readonly HttpClient Shared = CreateClient();

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        // GitHub rejects API calls without a User-Agent.
        c.DefaultRequestHeaders.UserAgent.ParseAdd("LunaBridge-Updater");
        c.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return c;
    }

    /// <summary>
    /// The newest release, or null when there is none newer than <paramref name="currentVersion"/>.
    /// Throws only on a network/parse failure — the caller decides whether that is worth a message.
    /// </summary>
    public async Task<UpdateInfo?> CheckLatestAsync(string? currentVersion = null, CancellationToken ct = default)
    {
        var current = LunaVersion.Normalize(currentVersion ?? LunaVersion.Current);
        var url = $"https://api.github.com/repos/{_repo}/releases/latest";
        using var resp = await _http.GetAsync(url, ct).ConfigureAwait(false);
        if (!resp.IsSuccessStatusCode)
            throw new HttpRequestException($"GitHub antwortet {(int)resp.StatusCode} ({resp.ReasonPhrase})");

        var json = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var tag = root.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
        var version = LunaVersion.Normalize(tag);
        if (version == "0.0.0") return null;
        if (!LunaVersion.IsNewer(version, current)) return null;

        string? assetName = null, assetUrl = null, shaUrl = null;
        if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
        {
            var candidates = new List<(string Name, string Url)>();
            foreach (var a in assets.EnumerateArray())
            {
                var name = a.TryGetProperty("name", out var n) ? n.GetString() : null;
                var dl = a.TryGetProperty("browser_download_url", out var u) ? u.GetString() : null;
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(dl)) continue;
                candidates.Add((name!, dl!));
            }

            // Prefer the exact name this version promises, then any win-x64 archive.
            var wanted = $"LunaBridge-{version}-win-x64.zip";
            var pick = candidates.FirstOrDefault(c => c.Name.Equals(wanted, StringComparison.OrdinalIgnoreCase));
            if (pick.Name is null)
                pick = candidates.FirstOrDefault(c => c.Name.EndsWith("-win-x64.zip", StringComparison.OrdinalIgnoreCase));
            assetName = pick.Name;
            assetUrl = pick.Url;

            if (assetName is not null)
            {
                var shaName = assetName + ".sha256";
                shaUrl = candidates.FirstOrDefault(c => c.Name.Equals(shaName, StringComparison.OrdinalIgnoreCase)).Url;
            }
        }

        if (assetUrl is null)
            throw new InvalidOperationException($"Release {tag} enthält kein win-x64-Archiv");

        return new UpdateInfo(
            version, tag, assetName!, assetUrl, shaUrl,
            root.TryGetProperty("html_url", out var h) ? h.GetString() ?? "" : "",
            root.TryGetProperty("body", out var b) ? b.GetString() : null);
    }

    /// <summary>
    /// Downloads <paramref name="info"/>'s archive into <paramref name="targetDir"/> and returns the
    /// path. <paramref name="progress"/> gets 0..1 while the bytes arrive (unknown total → -1).
    /// </summary>
    public async Task<string> DownloadAsync(
        UpdateInfo info, string targetDir, IProgress<double>? progress = null, CancellationToken ct = default)
    {
        Directory.CreateDirectory(targetDir);
        var target = Path.Combine(targetDir, info.AssetName);
        var part = target + ".part";

        using (var resp = await _http.GetAsync(info.AssetUrl, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
        {
            resp.EnsureSuccessStatusCode();
            var total = resp.Content.Headers.ContentLength ?? -1;
            await using var src = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            await using var dst = File.Create(part);
            var buffer = new byte[81920];
            long done = 0;
            int read;
            while ((read = await src.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
            {
                await dst.WriteAsync(buffer.AsMemory(0, read), ct).ConfigureAwait(false);
                done += read;
                progress?.Report(total > 0 ? (double)done / total : -1);
            }
        }

        // Only a complete download gets the final name: a half file must never look installable.
        if (File.Exists(target)) File.Delete(target);
        File.Move(part, target);
        return target;
    }

    /// <summary>
    /// Downloads the sibling ".sha256" asset and compares it with the archive. Returns false when the
    /// checksum is missing or does not match — the caller must not install in that case.
    /// </summary>
    public async Task<bool> VerifyAsync(string file, UpdateInfo info, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(info.Sha256Url)) return false;
        string text;
        try
        {
            text = await _http.GetStringAsync(info.Sha256Url, ct).ConfigureAwait(false);
        }
        catch { return false; }

        var expected = FirstHexToken(text);
        if (expected is null) return false;
        return string.Equals(expected, Sha256Of(file), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The first 64-hex-character token in a checksum file ("&lt;hash&gt;  name.zip").</summary>
    public static string? FirstHexToken(string text)
    {
        foreach (var token in text.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (token.Length == 64 && token.All(Uri.IsHexDigit)) return token;
        }
        return null;
    }

    /// <summary>SHA256 of a file as lowercase hex.</summary>
    public static string Sha256Of(string file)
    {
        using var sha = SHA256.Create();
        using var stream = File.OpenRead(file);
        return Convert.ToHexString(sha.ComputeHash(stream)).ToLowerInvariant();
    }

    /// <summary>
    /// Unpacks the archive into a fresh folder and returns the installer inside it (null when the
    /// archive has no <c>Install.cmd</c>/<c>Install-LunaBridge.ps1</c>). The installer is run from the
    /// unpacked copy, so it installs the payload that was just verified.
    /// </summary>
    public static string? ExtractInstaller(string zipPath, string targetDir)
    {
        if (Directory.Exists(targetDir)) Directory.Delete(targetDir, recursive: true);
        Directory.CreateDirectory(targetDir);
        ZipFile.ExtractToDirectory(zipPath, targetDir);

        foreach (var name in new[] { "Install.cmd", "Install-LunaBridge.ps1" })
        {
            var direct = Path.Combine(targetDir, name);
            if (File.Exists(direct)) return direct;
        }
        // the archive may keep everything in one top folder
        foreach (var dir in Directory.GetDirectories(targetDir))
        {
            foreach (var name in new[] { "Install.cmd", "Install-LunaBridge.ps1" })
            {
                var nested = Path.Combine(dir, name);
                if (File.Exists(nested)) return nested;
            }
        }
        return null;
    }

    /// <summary>
    /// Starts the installer elevated. Returns false when the user declined the UAC prompt (the only
    /// error we swallow — everything else is a real problem and bubbles up).
    /// </summary>
    public static bool RunInstallerElevated(string installerPath, string? arguments = null)
    {
        var psi = new ProcessStartInfo
        {
            FileName = installerPath,
            Arguments = arguments ?? string.Empty,
            WorkingDirectory = Path.GetDirectoryName(installerPath) ?? ".",
            UseShellExecute = true,
            Verb = "runas",
        };
        try
        {
            Process.Start(psi);
            return true;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return false;   // 1223 = the user said no to UAC
        }
    }
}
