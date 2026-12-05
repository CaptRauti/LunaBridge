using System.Diagnostics;
using System.IO;
using System.Text;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Networking;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Adapterbindung ueber die Interface-GUID (<c>--if-guid</c>). Der Grund fuer den Schalter: die
/// <c>ifIndex</c> ist nicht stabil — derselbe Adapter bekam nach einem Reboot eine andere Nummer
/// (gemessen 2026-12-02: 39 → 19), und der Dienst meldete danach "kein Adapter mit ifIndex 39" bei
/// frames=0, obwohl der Adapter vorhanden war. Diese Tests halten beide Enden fest: die Aufloesung
/// (Core) und das Verhalten des echten Dienstes, wenn die GUID nicht (mehr) aufloest.
/// </summary>
public class NetworkAdapterIdTests
{
    [Fact]
    public void EmptyOrUnknownIdsResolveToZero()
    {
        Assert.Equal(0, NetworkAdapterService.IndexOfId(null));
        Assert.Equal(0, NetworkAdapterService.IndexOfId(""));
        Assert.Equal(0, NetworkAdapterService.IndexOfId("   "));
        Assert.Equal(0, NetworkAdapterService.IndexOfId("nicht-mal-eine-guid"));
        // syntaktisch gueltige, aber nicht vorhandene GUID
        Assert.Equal(0, NetworkAdapterService.IndexOfId("{00000000-0000-0000-0000-000000000000}"));
        Assert.Null(NetworkAdapterService.IdOfIndex(0));
        Assert.Null(NetworkAdapterService.IdOfIndex(-1));
    }

    [Fact]
    public void IdAndIndexResolveIntoEachOtherForEveryLiveAdapter()
    {
        var adapters = NetworkAdapterService.ListAdapters().Where(a => a.Index > 0).ToList();
        if (adapters.Count == 0) return;   // Rechner ohne Netzwerkkarte: nichts aufzuloesen

        foreach (var adapter in adapters)
        {
            Assert.Equal(adapter.Index, NetworkAdapterService.IndexOfId(adapter.Id));
            Assert.Equal(Normalize(adapter.Id), NetworkAdapterService.IdOfIndex(adapter.Index));
            // Schreibweise egal: binPath/Installer duerfen mit oder ohne Klammern schreiben
            Assert.Equal(adapter.Index, NetworkAdapterService.IndexOfId($"{{{adapter.Id.ToUpperInvariant()}}}"));
        }
    }

    [Fact]
    public async Task UnknownGuidWithADeadOrNonWifiIfIndexStaysUnbound()
    {
        string? exe = FindServiceExe();
        if (exe is null) return;

        // 4242 gibt es nicht; 1 ist auf jedem Windows der Loopback. Beides sind keine WLAN-Adapter,
        // und ein Pin dorthin ist garantiert falsch: gemessen 2026-12-05 starb der Link mit
        // "Ein ungültiges Argument" (WSAEINVAL), weil --if-index 19 auf ethernet_32768 zeigte.
        // Ein Rueckfall auf einen Index ohne Adapter wird deshalb abgelehnt, solange die GUID noch
        // aufgeloest werden kann - der naechste Versuch findet den Adapter.
        foreach (var fallback in new[] { "4242", "1" })
        {
            var (output, status) = await RunServiceAsync(exe, new[]
            {
                "--ip", "127.0.0.1",
                "--ring", $"LunaBridgeTestRing{Guid.NewGuid():N}",
                "--control-pipe", $"lb-test-{Guid.NewGuid():N}",
                "--seconds", "20",
                "--no-rewake", "--no-stall", "--no-wlan",
                "--if-guid", "{00000000-0000-0000-0000-000000000000}",
                "--if-index", fallback,
            });

            Assert.Contains($"falling back to --if-index {fallback}", output);
            Assert.Contains("is not a Wi-Fi adapter either", output);
            Assert.Null(status?.NetworkInterfaceIndex);
        }
    }

    [Fact]
    public async Task LiveGuidWinsOverAStaleIfIndex()
    {
        string? exe = FindServiceExe();
        if (exe is null) return;

        var adapter = NetworkAdapterService.ListAdapters().FirstOrDefault(a => a.Index > 0 && a.IsWireless)
                      ?? NetworkAdapterService.ListAdapters().FirstOrDefault(a => a.Index > 0);
        if (adapter is null) return;   // keine Netzwerkkarte: nichts aufzuloesen

        var (output, status) = await RunServiceAsync(exe, new[]
        {
            "--ip", "127.0.0.1",
            "--ring", $"LunaBridgeTestRing{Guid.NewGuid():N}",
            "--control-pipe", $"lb-test-{Guid.NewGuid():N}",
            "--seconds", "20",
            "--no-rewake", "--no-stall", "--no-wlan",
            // absichtlich veraltete Nummer, wie sie ein binPath nach einem Reboot traegt
            "--if-index", "4242",
            "--if-guid", adapter.Id,
        });

        Assert.Contains($"-> ifIndex {adapter.Index}", output);
        Assert.Equal(adapter.Index, status?.NetworkInterfaceIndex);
    }

    private static string Normalize(string id) => id.Trim().Trim('{', '}');

    private static async Task<(string Output, LunaStatus? Status)> RunServiceAsync(string exe, string[] args)
    {
        string pipe = args[Array.IndexOf(args, "--control-pipe") + 1];
        var startInfo = new ProcessStartInfo(exe)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var arg in args) startInfo.ArgumentList.Add(arg);

        using var service = Process.Start(startInfo);
        Assert.NotNull(service);
        var output = new StringBuilder();
        service!.OutputDataReceived += (_, a) => { if (a.Data is not null) lock (output) output.AppendLine(a.Data); };
        service.ErrorDataReceived += (_, a) => { if (a.Data is not null) lock (output) output.AppendLine("! " + a.Data); };
        service.BeginOutputReadLine();
        service.BeginErrorReadLine();

        try
        {
            await using var client = new LunaControlClient(pipe);
            bool connected = false;
            var deadline = Stopwatch.StartNew();
            while (!connected && deadline.Elapsed < TimeSpan.FromSeconds(15))
            {
                if (service.HasExited) break;
                connected = await client.ConnectAsync(TimeSpan.FromSeconds(1));
                if (!connected) await Task.Delay(300);
            }

            Assert.True(connected,
                $"service never answered on the control pipe. Output:{Environment.NewLine}{output}");
            var reply = await client.StatusAsync();
            Assert.True(reply?.Ok, $"status failed: {reply?.Error}");
            return (output.ToString(), reply!.Status);
        }
        finally
        {
            if (!service.HasExited) service.Kill(entireProcessTree: true);
            service.WaitForExit(5000);
        }
    }

    private static string? FindServiceExe()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir?.Parent is not null; dir = dir.Parent)
        {
            foreach (var candidate in new[]
                     {
                         Path.Combine(dir.FullName, "src", "LunaBridge.Service", "bin"),
                         Path.Combine(dir.FullName, "LunaBridge.Service", "bin"),
                     })
            {
                if (!Directory.Exists(candidate)) continue;
                var exe = Directory.EnumerateFiles(candidate, "lunabridge-service.exe", SearchOption.AllDirectories)
                                   .OrderByDescending(File.GetLastWriteTimeUtc)
                                   .FirstOrDefault();
                if (exe is not null) return exe;
            }
        }

        return null;
    }
}
