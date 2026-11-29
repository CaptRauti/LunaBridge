using System.Diagnostics;
using System.IO;
using System.Text;
using LunaBridge.Core.Ipc;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// End-to-end check of the SERVICE wiring (argument parsing, handler construction, pipe hosting) by
/// starting the real <c>lunabridge-service.exe</c> without a camera. The unit tests cover the
/// mapping; this covers the part that only exists in Program.cs and would otherwise only be proven
/// by a human clicking the GUI.
/// </summary>
public class ServiceHostTests
{
    [Fact]
    public async Task ServiceStartsWithTheControlPipeEvenWithoutACamera()
    {
        string? exe = FindServiceExe();
        if (exe is null) return; // solution not built in this working copy - nothing to host

        string ring = $"LunaBridgeTestRing{Guid.NewGuid():N}";
        // Eigener Steuerkanal: der Standardname gehoert dem Dienst, der auf dieser Maschine
        // laeuft. Ohne eigenen Namen verbindet sich der Test mit dem echten Dienst und liest
        // dessen Status - der Test prueft dann das Falsche (und faellt um, sobald eine Kamera
        // verbunden ist).
        string pipe = $"lb-test-{Guid.NewGuid():N}";
        var startInfo = new ProcessStartInfo(exe)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var arg in new[]
                 {
                     "--ip", "127.0.0.1",
                     "--ring", ring,
                     "--control-pipe", pipe,
                     "--seconds", "25",
                     "--no-rewake",
                     "--no-stall",
                     "--keepalive-ms", "2000",
                 })
        {
            startInfo.ArgumentList.Add(arg);
        }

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
            Assert.NotNull(reply);
            Assert.True(reply!.Ok, $"status failed: {reply.Error}");
            Assert.NotNull(reply.Status);
            Assert.False(reply.Status!.Connected);   // no camera was reachable on 127.0.0.1
            // geometry comes from the ring the service created, so it is known before the camera
            // reports anything
            Assert.Equal(1280, reply.Status.Width);
            Assert.Equal(720, reply.Status.Height);
            // Der Status nennt, WER antwortet: Adresse, eigener Steuerkanal und Kameraname. Genau
            // daran unterscheidet der Client zwei Kameras (beide heissen 192.168.42.1).
            Assert.Equal("127.0.0.1", reply.Status.Host);
            Assert.Equal(pipe, reply.Status.PipeName);
            Assert.False(string.IsNullOrWhiteSpace(reply.Status.VcamName));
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
