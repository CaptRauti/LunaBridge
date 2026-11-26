namespace LunaBridge.Core.Protocol;

/// <summary>UCD2 outer-frame types observed on the Luna Ultra TCP channel.</summary>
public enum Ucd2FrameType : byte
{
    /// <summary>Type-1: multiplexed media (video + IMU + shutter + deep-track).</summary>
    Media = 0x01,
    /// <summary>Type-4: command / response message (protobuf body).</summary>
    Message = 0x04,
    /// <summary>Type-5: heartbeat / stream greeting.</summary>
    Stream = 0x05,
}

/// <summary>
/// A single decoded UCD2 frame: outer header stripped, body extracted,
/// checksum validated. Body interpretation depends on <see cref="Type"/>.
/// </summary>
public sealed class Ucd2Frame
{
    public const int OuterHeaderLength = 12;   // magic(4)+ver(1)+hdrlen(1)+type(1)+seq(1)+msglen(4)
    public const int InnerHeaderLength = 9;    // message cmd header OR media header
    public const int ChecksumLength = 4;

    public static ReadOnlySpan<byte> Magic => "UCD2"u8;
    public const byte Version = 0x01;

    public byte Sequence { get; init; }
    public Ucd2FrameType Type { get; init; }

    /// <summary>Body bytes: outer header excluded, checksum excluded.</summary>
    public byte[] Body { get; init; } = Array.Empty<byte>();

    public int TotalLength => OuterHeaderLength + Body.Length + ChecksumLength;
}
