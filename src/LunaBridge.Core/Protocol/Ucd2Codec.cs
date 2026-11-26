using System.Buffers.Binary;

namespace LunaBridge.Core.Protocol;

/// <summary>
/// Encodes and decodes UCD2 frames over a byte stream.
///
/// Frame layout (all multi-byte integers little-endian):
///   [0..3]   ASCII "UCD2"
///   [4]      version 0x01
///   [5]      header length 0x0C (12)
///   [6]      type (see <see cref="Ucd2FrameType"/>)
///   [7]      frame sequence (u8, wraps mod 256)
///   [8..11]  message byte length (u32) - excludes outer header and checksum
///   [12..]   body (messageLength bytes)
///   [end-4]  checksum (u32 LE)
/// Total length = 12 + messageLength + 4.
/// </summary>
public static class Ucd2Codec
{
    /// <summary>Largest body we will trust before re-syncing. Guards against corrupt lengths.</summary>
    public const int MaxBodyLength = 8 * 1024 * 1024;

    public static byte[] Encode(Ucd2FrameType type, byte sequence, ReadOnlySpan<byte> body)
    {
        int msgLen = body.Length;
        var buf = new byte[Ucd2Frame.OuterHeaderLength + msgLen + Ucd2Frame.ChecksumLength];
        var span = buf.AsSpan();

        Ucd2Frame.Magic.CopyTo(span);
        span[4] = Ucd2Frame.Version;
        span[5] = Ucd2Frame.OuterHeaderLength;
        span[6] = (byte)type;
        span[7] = sequence;
        BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(8, 4), (uint)msgLen);
        body.CopyTo(span.Slice(Ucd2Frame.OuterHeaderLength));
        uint crc = Ucd2Checksum.Compute(span.Slice(0, Ucd2Frame.OuterHeaderLength + msgLen));
        BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(Ucd2Frame.OuterHeaderLength + msgLen, 4), crc);
        return buf;
    }

    public enum ReadStatus { Ok, NeedMoreData, Invalid }

    /// <summary>Try to decode exactly one frame from the front of <paramref name="buffer"/>.</summary>
    public static ReadStatus TryRead(ReadOnlySpan<byte> buffer, out Ucd2Frame? frame, out int consumed)
    {
        frame = null;
        consumed = 0;
        if (buffer.Length < Ucd2Frame.OuterHeaderLength) return ReadStatus.NeedMoreData;

        if (!buffer.Slice(0, 4).SequenceEqual(Ucd2Frame.Magic))
            return ReadStatus.Invalid;
        if (buffer[5] != Ucd2Frame.OuterHeaderLength)
            return ReadStatus.Invalid;

        uint msgLen = BinaryPrimitives.ReadUInt32LittleEndian(buffer.Slice(8, 4));
        if (msgLen > MaxBodyLength) return ReadStatus.Invalid;

        long total = (long)Ucd2Frame.OuterHeaderLength + msgLen + Ucd2Frame.ChecksumLength;
        if (buffer.Length < total) return ReadStatus.NeedMoreData;

        uint expected = BinaryPrimitives.ReadUInt32LittleEndian(
            buffer.Slice(Ucd2Frame.OuterHeaderLength + (int)msgLen, 4));
        uint actual = Ucd2Checksum.Compute(buffer.Slice(0, Ucd2Frame.OuterHeaderLength + (int)msgLen));
        if (expected != actual) return ReadStatus.Invalid;

        frame = new Ucd2Frame
        {
            Sequence = buffer[7],
            Type = (Ucd2FrameType)buffer[6],
            Body = buffer.Slice(Ucd2Frame.OuterHeaderLength, (int)msgLen).ToArray(),
        };
        consumed = (int)total;
        return ReadStatus.Ok;
    }
}
