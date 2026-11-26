using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Hevc;
using LunaBridge.Core.Protocol;
using LunaBridge.Mock;
using Xunit;

namespace LunaBridge.Core.Tests;

public class AnnexBTests
{
    [Fact]
    public void AccessUnitSplitRoundTripsByteExact()
    {
        var data = File.ReadAllBytes(TestData.HevcPath);
        var aus = AnnexB.SplitAccessUnits(data);

        Assert.True(aus.Count >= 2, $"expected multiple AUs, got {aus.Count}");
        var rebuilt = aus.SelectMany(a => a).ToArray();
        Assert.Equal(data, rebuilt);
    }

    [Fact]
    public void DetectsVclNalTypes()
    {
        var data = File.ReadAllBytes(TestData.HevcPath);
        var nals = AnnexB.SplitNalUnits(data);
        Assert.Contains(nals, n => n.Type <= 31); // at least one VCL (slice) NAL exists
    }
}

public class MockIntegrationTests
{
    [Fact]
    public async Task ClientReceivesAccessUnitsByteExactOverUcd2()
    {
        var aus = MockCameraServer.SyntheticAccessUnits(12);
        await using var server = new MockCameraServer(0, aus);
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var run = server.RunAsync(cts.Token);

        using var client = new System.Net.Sockets.TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, server.Port, cts.Token);
        var stream = client.GetStream();

        var parser = new Ucd2StreamParser();
        var readBuf = new byte[8192];
        byte seq = 0;

        // 1. greeting (type 05)
        var greeting = await ReadFrame(stream, parser, readBuf, cts.Token);
        Assert.Equal(Ucd2FrameType.Stream, greeting.Type);

        // 2. control handshake - three commands, each answered with 200.
        foreach (var (code, id) in new (ushort, uint)[] { (LunaCommands.GetOptions, 1), (LunaCommands.WakeGimbal, 2), (LunaCommands.StartLive, 3) })
        {
            var body = LunaCommands.BuildMessageBody(code, id, ReadOnlySpan<byte>.Empty);
            var frame = Ucd2Codec.Encode(Ucd2FrameType.Message, seq++, body);
            await stream.WriteAsync(frame, cts.Token);
            await stream.FlushAsync(cts.Token);

            var reply = await ReadFrame(stream, parser, readBuf, cts.Token);
            Assert.True(LunaMessage.TryParse(reply, out var msg));
            Assert.True(msg!.IsOk);
            Assert.Equal(id, msg.MessageId);
        }

        // 3. collect the streamed access units and prove byte-exact transport.
        var collected = new List<byte>();
        int got = 0;
        while (got < aus.Count)
        {
            var f = await ReadFrame(stream, parser, readBuf, cts.Token);
            if (f.Type != Ucd2FrameType.Media) continue;
            Assert.True(LunaMediaPayload.TryParse(f, out var media));
            Assert.Equal(LunaMediaSubtype.Video, media!.Subtype);
            collected.AddRange(media.Data);
            got++;
        }

        var expected = aus.SelectMany(a => a).ToArray();
        Assert.Equal(expected, collected.ToArray());

        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
    }

    private static async Task<Ucd2Frame> ReadFrame(NetworkStream stream, Ucd2StreamParser parser, byte[] buf, CancellationToken ct)
    {
        while (true)
        {
            if (parser.TryRead(out var frame) && frame is not null) return frame;
            int n = await stream.ReadAsync(buf, ct);
            Assert.True(n > 0, "stream closed before a full frame arrived");
            parser.Append(buf.AsSpan(0, n));
        }
    }
}
