namespace LunaBridge.Core.Protocol;

/// <summary>
/// UCD2 packet checksum. This is NOT a standard CRC-32.
///
/// Per the captured Insta360 UCD2 protocol:
///  * MSB-first table for polynomial 0x04C11DB7,
///  * accumulator initialised to 0xFFFFFFFF,
///  * each input byte is XORed into the accumulator's low byte,
///  * then FOUR table rounds are performed per input byte,
///  * the final accumulator is appended little-endian with NO final XOR.
///
/// Verified against the captured external fixture:
///   55 43 44 32 01 0c 04 10 0f 00 00 00 08 00 02 01 00 00 80 00 00 08 30 08 0f 08 0b
///   -> 7c 00 8e 7c  (little-endian 0x7C8E007C)
/// </summary>
public static class Ucd2Checksum
{
    private const uint Poly = 0x04C11DB7u;
    private static readonly uint[] Table = BuildTable();

    private static uint[] BuildTable()
    {
        var t = new uint[256];
        for (uint i = 0; i < 256; i++)
        {
            uint c = i << 24;
            for (int k = 0; k < 8; k++)
                c = (c & 0x80000000u) != 0 ? (c << 1) ^ Poly : c << 1;
            t[i] = c;
        }
        return t;
    }

    public static uint Compute(ReadOnlySpan<byte> data)
    {
        uint acc = 0xFFFFFFFFu;
        foreach (byte b in data)
        {
            acc ^= b;
            for (int round = 0; round < 4; round++)
                acc = (acc << 8) ^ Table[(acc >> 24) & 0xFF];
        }
        return acc;
    }
}
