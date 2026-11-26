using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

public class Ucd2ChecksumTests
{
    // Captured external fixture - a real GetOptions request frame with its checksum.
    private const string FixtureHex =
        "55 43 44 32 01 0c 04 10 0f 00 00 00 08 00 02 01 00 00 80 00 00 08 30 08 0f 08 0b 7c 00 8e 7c";

    [Fact]
    public void ReproducesCapturedFixture()
    {
        var frame = Convert.FromHexString(FixtureHex.Replace(" ", ""));
        uint expected = BitConverter.ToUInt32(frame, frame.Length - 4); // 0x7C8E007C
        Assert.Equal(0x7C8E007Cu, expected);

        uint actual = Ucd2Checksum.Compute(frame.AsSpan(0, frame.Length - 4));
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IsNotStandardCrc32()
    {
        var data = "UCD2hello"u8.ToArray();
        Assert.NotEqual(StandardCrc32(data), Ucd2Checksum.Compute(data));
    }

    private static uint StandardCrc32(ReadOnlySpan<byte> data)
    {
        uint[] table = new uint[256];
        for (uint i = 0; i < 256; i++)
        {
            uint c = i;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            table[i] = c;
        }
        uint crc = 0xFFFFFFFFu;
        foreach (var b in data) crc = table[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }
}
