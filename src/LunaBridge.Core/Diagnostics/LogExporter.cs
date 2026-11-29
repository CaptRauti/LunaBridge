using System.IO.Compression;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using LunaBridge.Core.Networking;
using LunaBridge.Core.Update;

namespace LunaBridge.Core.Diagnostics;

/// <summary>
/// Everything a support bundle needs, already rendered as text by the caller. The export itself only
/// writes and zips — it never talks to the UI, so it can be tested against a temp directory.
/// </summary>
/// <param name="GuiLog">The on-screen log, verbatim.</param>
/// <param name="SettingsJson">The user's settings as JSON (they are on the affected PC, and knowing
/// the configured adapter/pipe is the first thing a support case needs).</param>
/// <param name="StatusJson">Per-camera status as JSON, one object per LunaBridge service.</param>
/// <param name="AppDirectory">Directory of the running client (install or dev build).</param>
/// <param name="ServiceLogFiles">Service log files that exist on this PC (may be empty).</param>
/// <param name="ServiceNames">Windows service names to query ("LunaBridge", "LunaBridge2").</param>
public sealed record LogBundle(
    string GuiLog,
    string SettingsJson,
    string StatusJson,
    string AppDirectory,
    IReadOnlyList<string> ServiceLogFiles,
    IReadOnlyList<string> ServiceNames);

/// <summary>
/// Writes a zip a user can attach to a bug report: the GUI log, the settings, the live status of every
/// service, the network facts (adapters, WLAN state, routes) and the service logs. Nothing here is
/// clever — the value is that it is <em>one file</em> the user can find on their desktop.
/// </summary>
public static class LogExporter
{
    /// <summary>
    /// Builds the zip and returns the number of entries written. A command that is missing or fails is
    /// recorded as an entry too ("not available") — an incomplete bundle must still be a bundle.
    /// </summary>
    /// <param name="runCommand">Runner for external diagnostics commands; (fileName, arguments) → output.
    /// Injectable so a test never shells out.</param>
    public static int Export(string zipPath, LogBundle bundle, Func<string, string, string>? runCommand = null)
    {
        runCommand ??= RunCommand;
        var dir = Path.GetDirectoryName(Path.GetFullPath(zipPath));
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        // A previous bundle must never be appended to.
        if (File.Exists(zipPath)) File.Delete(zipPath);

        using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);
        int entries = 0;

        void AddText(string name, string content)
        {
            var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
            using var w = new StreamWriter(entry.Open(), new UTF8Encoding(false));
            w.Write(content);
            entries++;
        }

        void AddCommand(string name, string fileName, string arguments)
        {
            string output;
            try { output = runCommand(fileName, arguments); }
            catch (Exception ex) { output = $"({fileName} {arguments}) nicht verfügbar: {ex.Message}"; }
            AddText(name, $"$ {fileName} {arguments}\n\n{output}\n");
        }

        AddText("version.txt", VersionText(bundle));
        AddText("gui-log.txt", bundle.GuiLog);
        AddText("settings.json", bundle.SettingsJson);
        AddText("status.json", bundle.StatusJson);
        AddText("adapters.txt", AdapterText());
        AddCommand("network/ipconfig.txt", "ipconfig", "/all");
        AddCommand("network/wlan-interfaces.txt", "netsh", "wlan show interfaces");
        AddCommand("network/wlan-profiles.txt", "netsh", "wlan show profiles");
        AddCommand("network/routes.txt", "route", "print -4");

        var services = new StringBuilder();
        foreach (var name in bundle.ServiceNames)
        {
            services.AppendLine($"===== {name} =====");
            services.AppendLine(runCommand("sc.exe", $"query \"{name}\""));
            // ImagePath is where the --if-index / --pipe / --vcam-name arguments are visible.
            services.AppendLine(runCommand("reg.exe", $"query \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\{name}\" /v ImagePath"));
            services.AppendLine();
        }
        AddText("services.txt", services.ToString());

        foreach (var log in bundle.ServiceLogFiles)
        {
            try
            {
                if (!File.Exists(log)) continue;
                // Keep the original name but prefix the folder so two "service.log" files cannot collide.
                var entry = zip.CreateEntry($"service-logs/{Path.GetFileName(log)}", CompressionLevel.Optimal);
                // Ein laufender Dienst haelt sein Protokoll offen: ohne FileShare.ReadWrite schlaegt
                // das Oeffnen fehl und der Eintrag bliebe leer - genau die Datei, die der Support
                // braucht. Deshalb ausdruecklich zum Lesen freigeben.
                using var src = new FileStream(log, FileMode.Open, FileAccess.Read,
                                               FileShare.ReadWrite | FileShare.Delete);
                using var dst = entry.Open();
                src.CopyTo(dst);
                entries++;
            }
            catch { /* a log we cannot read must not abort the export */ }
        }

        return entries;
    }

    private static string VersionText(LogBundle bundle)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"LunaBridge        : {LunaVersion.Current}");
        sb.AppendLine($"VERSION-Datei     : {LunaVersion.VersionFilePath}");
        sb.AppendLine($"Programmordner    : {bundle.AppDirectory}");
        sb.AppendLine($"Betriebssystem    : {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");
        sb.AppendLine($"Laufzeit          : {RuntimeInformation.FrameworkDescription}");
        sb.AppendLine($"Benutzer / Rechner: {Environment.UserName} @ {Environment.MachineName}");
        sb.AppendLine($"Zeitpunkt         : {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}");
        return sb.ToString();
    }

    /// <summary>
    /// The adapter list <em>with</em> addresses and the interface index — the index is the number the
    /// service was pinned to, so this is what proves "Luna 2 really sits on WLAN 4".
    /// </summary>
    private static string AdapterText()
    {
        var sb = new StringBuilder();
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
                continue;
            sb.AppendLine($"{ni.Name}  [ifIndex {NetworkAdapterService.IndexOf(ni)}]");
            sb.AppendLine($"    Beschreibung : {ni.Description}");
            sb.AppendLine($"    Typ / Status : {ni.NetworkInterfaceType} / {ni.OperationalStatus}");
            try
            {
                foreach (var addr in ni.GetIPProperties().UnicastAddresses)
                    sb.AppendLine($"    Adresse      : {addr.Address}");
                var gw = ni.GetIPProperties().GatewayAddresses;
                foreach (var g in gw) sb.AppendLine($"    Gateway      : {g.Address}");
            }
            catch { sb.AppendLine("    Adresse      : (nicht lesbar)"); }
            sb.AppendLine();
        }
        return sb.ToString();
    }

    /// <summary>Runs a diagnostic command and returns stdout+stderr; never throws (callers report it).</summary>
    private static string RunCommand(string fileName, string arguments)
    {
        using var p = new System.Diagnostics.Process
        {
            StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
            },
        };
        p.Start();
        var output = p.StandardOutput.ReadToEnd();
        var error = p.StandardError.ReadToEnd();
        p.WaitForExit(10000);
        return string.IsNullOrWhiteSpace(error) ? output : output + "\n[stderr]\n" + error;
    }
}
