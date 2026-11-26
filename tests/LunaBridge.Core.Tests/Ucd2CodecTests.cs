using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

public class Ucd2CodecTests
{
    [Fact]
    public void MessageFrameRoundTrips()
    {
        var proto = LunaCommands.LiveStartBody();
        var body = LunaCommands.BuildMessageBody(LunaCommands.StartLive, 77, proto);
        var bytes = Ucd2Codec.Encode(Ucd2FrameType.Message, 0x10, body);

        Assert.Equal(Ucd2Codec.ReadStatus.Ok, Ucd2Codec.TryRead(bytes, out var frame, out int consumed));
        Assert.NotNull(frame);
        Assert.Equal(bytes.Length, consumed);
        Assert.Equal(Ucd2FrameType.Message, frame!.Type);
        Assert.Equal(0x10, frame.Sequence);
        Assert.True(LunaMessage.TryParse(frame, out var msg));
        Assert.Equal(LunaCommands.StartLive, msg!.Code);
        Assert.Equal(77u, msg.MessageId);
        Assert.True(msg.IsRequest);
        Assert.Equal(proto, msg.Payload);
    }

    [Fact]
    public void CorruptedChecksumIsRejected()
    {
        var bytes = Ucd2Codec.Encode(Ucd2FrameType.Message, 1, new byte[] { 1, 2, 3 });
        bytes[^1] ^= 0xFF;
        Assert.Equal(Ucd2Codec.ReadStatus.Invalid, Ucd2Codec.TryRead(bytes, out _, out _));
    }

    [Fact]
    public void ParserReassemblesChunkedFramesAndResyncs()
    {
        var f1 = Ucd2Codec.Encode(Ucd2FrameType.Message, 1, new byte[] { 0xAA, 0xBB });
        var f2 = Ucd2Codec.Encode(Ucd2FrameType.Media, 2, LunaMediaPayload.BuildBody(0x20, 40, new byte[] { 9, 8, 7 }));
        var all = new byte[] { 0xDE, 0xAD }.Concat(f1).Concat(f2).ToArray(); // leading garbage

        var parser = new Ucd2StreamParser();
        var frames = new List<Ucd2Frame>();
        // Feed one byte at a time to prove chunk-boundary handling.
        foreach (var b in all)
        {
            parser.Append(new[] { b });
            while (parser.TryRead(out var fr) && fr is not null) frames.Add(fr);
        }

        Assert.Equal(2, frames.Count);
        Assert.Equal(Ucd2FrameType.Message, frames[0].Type);
        Assert.Equal(Ucd2FrameType.Media, frames[1].Type);
        Assert.True(LunaMediaPayload.TryParse(frames[1], out var media));
        Assert.Equal(0x20, media!.Subtype);
        Assert.Equal(40ul, media.TimestampMs);
        Assert.Equal(new byte[] { 9, 8, 7 }, media.Data);
    }
}
