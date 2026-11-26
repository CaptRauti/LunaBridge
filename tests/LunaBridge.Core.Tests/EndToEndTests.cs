using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Hevc;
using LunaBridge.Core.Protocol;
using LunaBridge.Mock;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Full path: real HEVC Annex-B -> AU split -> UCD2 media frames over a socket
/// -> client reassembly -> ffprobe. Proves the transport is byte-exact and that
/// what comes out the far end is still decodable HEVC.
/// </summary>
public class EndToEndTests
{
    [Fact]
    public async Task RealHevcSurvivesTheRoundTripAndProbesAsHevc()
    {
        var source = File.ReadAllBytes(TestData.HevcPath);
        var aus = AnnexB.SplitAccessUnits(source);
        Assert.True(aus.Count >= 2);

        await using var server = new MockCameraServer(0, aus) { FrameIntervalMs = 0 };
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var run = server.RunAsync(cts.Token);

        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, server.Port, cts.Token);
        var stream = client.GetStream();
        var parser = new Ucd2StreamParser();
        var buf = new byte[64 * 1024];
        byte seq = 0;

        await ReadFrame(stream, parser, buf, cts.Token); // greeting
        foreach (var (code, id) in new (ushort, uint)[] { (LunaCommands.WakeGimbal, 1), (LunaCommands.StartLive, 2) })
        {
            var frame = Ucd2Codec.Encode(Ucd2FrameType.Message, seq++,
                LunaCommands.BuildMessageBody(code, id, ReadOnlySpan<byte>.Empty));
            await stream.WriteAsync(frame, cts.Token);
            await stream.FlushAsync(cts.Token);
            await ReadFrame(stream, parser, buf, cts.Token); // 200
        }

        var received = new List<byte>();
        int got = 0;
        while (got < aus.Count)
        {
            var f = await ReadFrame(stream, parser, buf, cts.Token);
            if (f.Type != Ucd2FrameType.Media) continue;
            Assert.True(LunaMediaPayload.TryParse(f, out var media));
            received.AddRange(media!.Data);
            got++;
        }
        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }

        Assert.Equal(source, received.ToArray()); // byte-exact

        // ffprobe (skip gracefully if not installed)
        var ffprobe = FindOnPath("ffprobe") ?? FindOnPath("ffprobe.exe");
        if (ffprobe is null) return;

        var tmp = Path.Combine(Path.GetTempPath(), $"lunabridge-e2e-{Guid.NewGuid():N}.hevc");
        await File.WriteAllBytesAsync(tmp, received.ToArray());
        try
        {
            var psi = new ProcessStartInfo(ffprobe)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            psi.ArgumentList.Add("-hide_banner");
            psi.ArgumentList.Add("-loglevel"); psi.ArgumentList.Add("error");
            psi.ArgumentList.Add("-show_entries"); psi.ArgumentList.Add("stream=codec_name,width,height");
            psi.ArgumentList.Add("-of"); psi.ArgumentList.Add("csv=p=0");
            psi.ArgumentList.Add(tmp);
            using var proc = Process.Start(psi)!;
            string output = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync();
            Assert.Equal(0, proc.ExitCode);
            Assert.Contains("hevc", output);
            Assert.Contains("1280", output);
            Assert.Contains("720", output);
        }
        finally { File.Delete(tmp); }
    }

    private static string? FindOnPath(string exe)
    {
        var paths = Environment.GetEnvironmentVariable("PATH")?.Split(Path.PathSeparator) ?? Array.Empty<string>();
        foreach (var p in paths)
        {
            try { var full = Path.Combine(p, exe); if (File.Exists(full)) return full; }
            catch { }
        }
        return null;
    }

    private static async Task<Ucd2Frame> ReadFrame(NetworkStream stream, Ucd2StreamParser parser, byte[] buf, CancellationToken ct)
    {
        while (true)
        {
            if (parser.TryRead(out var frame) && frame is not null) return frame;
            int n = await stream.ReadAsync(buf, ct);
            Assert.True(n > 0, "stream closed early");
            parser.Append(buf.AsSpan(0, n));
        }
    }
}
