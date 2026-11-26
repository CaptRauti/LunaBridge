using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

public class ProtoVarintTests
{
    [Fact]
    public void LiveStartBodyMatchesCapture()
    {
        var expected = new byte[] { 0x10, 0x01, 0x20, 0x80, 0xf7, 0x02, 0x38, 0x2b, 0x50, 0x0e, 0x60, 0x01 };
        Assert.Equal(expected, LunaCommands.LiveStartBody());
    }

    [Fact]
    public void LiveStartFieldsDecodeAsDocumented()
    {
        var fields = ProtoVarint.ReadVarintFields(LunaCommands.LiveStartBody());
        Assert.Equal(1ul, ProtoVarint.GetField(LunaCommands.LiveStartBody(), 2));   // enableVideo
        Assert.Equal(48000ul, ProtoVarint.GetField(LunaCommands.LiveStartBody(), 4)); // audioSampleRate
        Assert.Equal(43ul, ProtoVarint.GetField(LunaCommands.LiveStartBody(), 7));   // resolution
        Assert.Equal(14ul, ProtoVarint.GetField(LunaCommands.LiveStartBody(), 10));  // resolution1
        Assert.Equal(1ul, ProtoVarint.GetField(LunaCommands.LiveStartBody(), 12));   // enableRotate
        Assert.Equal(5, fields.Count);
    }

    [Fact]
    public void BuildsWakeGimbalBody()
    {
        var body = new List<byte>();
        ProtoVarint.WriteField(body, 1, 5);
        Assert.Equal(new byte[] { 0x08, 0x05 }, body.ToArray());
    }
}
