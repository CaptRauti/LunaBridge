using System.Buffers.Binary;
using System.Text;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Core.Pairing;

/// <summary>UUIDs and limits of the Luna BLE GATT bridge (service BE80).</summary>
/// <remarks>
/// Ported from diamondfsd/luna-ai-cut (MIT), <c>lunaBleCodec.ts</c>. The camera
/// speaks the same UCD2 framing over BLE that it uses on TCP port 6666; the BLE
/// variant adds an encrypted message type (0x2b) and a narrower write limit.
/// </remarks>
public static class LunaBle
{
    public const string ServiceUuid = "0000be80-0000-1000-8000-00805f9b34fb";
    public const string WriteUuid = "0000be81-0000-1000-8000-00805f9b34fb";
    public const string NotifyUuid = "0000be82-0000-1000-8000-00805f9b34fb";

    /// <summary>Maximum bytes per ATT write; longer frames must be chunked.</summary>
    public const int WriteMaxLength = 206;
}

/// <summary>Command codes that only exist on the BLE side.</summary>
public static class LunaBleCommand
{
    public const ushort GetOptions = 8;               // == LunaCommands.GetOptions
    public const ushort CheckAuthorization = 39;      // == LunaCommands.AuthCheck
    public const ushort RequestAuthorization = 86;
    public const ushort EncryptCapabilityQuery = 240;
    public const ushort EncryptKeyExchange = 241;

    /// <summary>Notification carrying the user's decision on the camera display.</summary>
    public const ushort AuthorizationResult = 8209;
    public const ushort AuthorizationCheckResult = 8228;
}

/// <summary>Option ids used with <see cref="LunaBleCommand.GetOptions"/>.</summary>
public static class LunaBleOption
{
    public const int WifiInfo = 36;
    public const int WifiChannelList = 37;
    public const int WifiStatus = 43;
}

/// <summary>Values in the authorization exchange.</summary>
public static class LunaBleAuthorization
{
    public const int AndroidInitiator = 2;
    public const int WifiPassword = 1;
    public const int Success = 0;
    public const int Rejected = 1;
    public const int Timeout = 2;
    public const int Busy = 3;
}

public sealed record LunaWifiCredentials(string Ssid, string Password);

/// <summary>A decoded BLE message frame (direct, or decrypted content).</summary>
public sealed record LunaBleMessage(ushort WireCode, ushort Code, uint MessageId, byte[] Content, bool Encrypted);

/// <summary>The pieces of an encrypted BLE frame (type 0x2b).</summary>
public sealed record LunaEncryptedFrame(byte Sequence, byte Scheme, byte[] Nonce, byte[] AuthTag, byte[] Ciphertext, byte[] Aad);

/// <summary>Raised when a frame is structurally invalid or fails its checksum.</summary>
public sealed class LunaBleProtocolException(string message) : Exception(message);

/// <summary>
/// Minimal protobuf wire codec. Deliberately self-contained: the reference
/// implementation handles wire types 0/1/2/5 and the camera is tolerant about
/// field order, so we mirror it instead of pulling in a schema library.
/// </summary>
public static class LunaProto
{
    public readonly record struct WireValue(int WireType, ulong Number, byte[]? Bytes);

    public static byte[] Varint(ulong value)
    {
        var bytes = new List<byte>(10);
        while (value > 0x7f)
        {
            bytes.Add((byte)((value & 0x7f) | 0x80));
            value >>= 7;
        }
        bytes.Add((byte)value);
        return bytes.ToArray();
    }

    private static void WriteTag(List<byte> output, int field, int wireType)
    {
        if (field <= 0) throw new LunaBleProtocolException($"invalid protobuf field number {field}");
        output.AddRange(Varint((ulong)((field << 3) | wireType)));
    }

    public static void WriteVarintField(List<byte> output, int field, int value)
    {
        if (value < 0) throw new LunaBleProtocolException($"varint field {field} must not be negative");
        WriteTag(output, field, 0);
        output.AddRange(Varint((ulong)value));
    }

    /// <summary>
    /// Wie oben, aber fuer 64-Bit-Werte. Speichergroessen der Kamera (Felder in
    /// <c>StorageState</c>) liegen regelmaessig ueber <see cref="int.MaxValue"/>: 128 GB passen
    /// nicht in ein <c>int</c>.
    /// </summary>
    public static void WriteVarintField(List<byte> output, int field, long value)
    {
        if (value < 0) throw new LunaBleProtocolException($"varint field {field} must not be negative");
        WriteTag(output, field, 0);
        output.AddRange(Varint((ulong)value));
    }

    public static void WriteBytesField(List<byte> output, int field, ReadOnlySpan<byte> value)
    {
        WriteTag(output, field, 2);
        output.AddRange(Varint((ulong)value.Length));
        output.AddRange(value.ToArray());
    }

    public static void WriteStringField(List<byte> output, int field, string value) =>
        WriteBytesField(output, field, Encoding.UTF8.GetBytes(value));

    public static Dictionary<int, List<WireValue>> Parse(ReadOnlySpan<byte> data)
    {
        var fields = new Dictionary<int, List<WireValue>>();
        var offset = 0;
        while (offset < data.Length)
        {
            var (tag, next) = ReadVarint(data, offset);
            offset = next;
            var fieldNumber = (int)(tag >> 3);
            var wireType = (int)(tag & 7);
            if (fieldNumber <= 0)
                throw new LunaBleProtocolException($"invalid protobuf field number 0 (data: {Convert.ToHexString(data).ToLowerInvariant()})");

            WireValue value;
            switch (wireType)
            {
                case 0:
                {
                    var (number, afterNumber) = ReadVarint(data, offset);
                    value = new WireValue(wireType, number, null);
                    offset = afterNumber;
                    break;
                }
                case 1:
                    if (offset + 8 > data.Length) throw new LunaBleProtocolException("truncated fixed64 field");
                    value = new WireValue(wireType, 0, data.Slice(offset, 8).ToArray());
                    offset += 8;
                    break;
                case 2:
                {
                    var (length, afterLength) = ReadVarint(data, offset);
                    offset = afterLength;
                    if (offset + (int)length > data.Length) throw new LunaBleProtocolException("invalid field length");
                    value = new WireValue(wireType, 0, data.Slice(offset, (int)length).ToArray());
                    offset += (int)length;
                    break;
                }
                case 5:
                    if (offset + 4 > data.Length) throw new LunaBleProtocolException("truncated fixed32 field");
                    value = new WireValue(wireType, 0, data.Slice(offset, 4).ToArray());
                    offset += 4;
                    break;
                default:
                    throw new LunaBleProtocolException($"unsupported protobuf wire type {wireType}");
            }

            if (!fields.TryGetValue(fieldNumber, out var list)) fields[fieldNumber] = list = new List<WireValue>();
            list.Add(value);
        }
        return fields;
    }

    private static (ulong Value, int Next) ReadVarint(ReadOnlySpan<byte> data, int offset)
    {
        ulong value = 0;
        var shift = 0;
        var cursor = offset;
        while (cursor < data.Length && shift <= 63)
        {
            var b = data[cursor++];
            value += (ulong)(b & 0x7f) << shift;
            if ((b & 0x80) == 0) return (value, cursor);
            shift += 7;
        }
        throw new LunaBleProtocolException("invalid protobuf varint");
    }

    public static long NumberField(Dictionary<int, List<WireValue>> fields, int field, long fallback = 0) =>
        fields.TryGetValue(field, out var list) && list[0].WireType == 0 ? (long)list[0].Number : fallback;

    public static byte[]? BytesField(Dictionary<int, List<WireValue>> fields, int field) =>
        fields.TryGetValue(field, out var list) ? list[0].Bytes : null;

    public static string? StringField(Dictionary<int, List<WireValue>> fields, int field)
    {
        var bytes = BytesField(fields, field);
        return bytes is null ? null : Encoding.UTF8.GetString(bytes);
    }
}

/// <summary>Frame builders and response parsers for the BLE channel.</summary>
public static class LunaBleCodec
{
    private static ReadOnlySpan<byte> InnerType => [0x02]; // content type = protobuf

    /// <summary>GetOptions body: one varint field 1 per requested option id.</summary>
    public static byte[] BuildGetOptionsRequest(IEnumerable<int> optionTypes)
    {
        var body = new List<byte>();
        foreach (var optionType in optionTypes) LunaProto.WriteVarintField(body, 1, optionType);
        return body.ToArray();
    }

    /// <summary>cmd 39: {1: caller id, 2: 2 = Android-style initiator}.</summary>
    public static byte[] BuildCheckAuthorizationRequest(string authorizationId)
    {
        var body = new List<byte>();
        LunaProto.WriteStringField(body, 1, authorizationId);
        LunaProto.WriteVarintField(body, 2, LunaBleAuthorization.AndroidInitiator);
        return body.ToArray();
    }

    /// <summary>cmd 86: {1: 1 = Wi-Fi password access}.</summary>
    public static byte[] BuildRequestAuthorizationRequest()
    {
        var body = new List<byte>();
        LunaProto.WriteVarintField(body, 1, LunaBleAuthorization.WifiPassword);
        return body.ToArray();
    }

    /// <summary>cmd 241: {1: 3 (scheme), 2: 65-byte uncompressed P-256 public key}.</summary>
    public static byte[] BuildKeyExchangeRequest(ReadOnlySpan<byte> publicKey)
    {
        if (publicKey.Length != 65 || publicKey[0] != 0x04)
            throw new LunaBleProtocolException("public key must be 65 bytes, uncompressed (0x04 prefix)");
        var body = new List<byte>();
        LunaProto.WriteVarintField(body, 1, 3);
        LunaProto.WriteBytesField(body, 2, publicKey);
        return body.ToArray();
    }

    /// <summary>
    /// Type-4 message frame for a protobuf payload: the 9-byte inner message header
    /// (code + message id) is added here, exactly like the reference
    /// <c>buildDirectMessagePacket</c>. Pass the raw protobuf, not a header.
    /// </summary>
    public static byte[] BuildDirectMessageFrame(ushort code, ReadOnlySpan<byte> protobuf, uint messageId, byte sequence) =>
        Ucd2Codec.Encode(Ucd2FrameType.Message, sequence,
            LunaCommands.BuildMessageBody(code, messageId, protobuf));

    /// <summary>The 12-byte AAD of an encrypted frame: plain header with hdrlen 0x2b and the ciphertext length.</summary>
    public static byte[] EncryptedAad(byte sequence, int ciphertextLength)
    {
        var header = new byte[Ucd2Frame.OuterHeaderLength];
        Ucd2Frame.Magic.CopyTo(header);
        header[4] = Ucd2Frame.Version;
        header[5] = 0x2b;
        header[6] = (byte)Ucd2FrameType.Message;
        header[7] = sequence;
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(8, 4), (uint)ciphertextLength);
        return header;
    }

    /// <summary>Encrypted frame: AAD header + [0x40, 29, scheme 3, nonce, tag] + ciphertext + checksum.</summary>
    public static byte[] BuildEncryptedMessageFrame(ReadOnlySpan<byte> ciphertext, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> authTag, byte sequence)
    {
        if (nonce.Length != 12 || authTag.Length != 16)
            throw new LunaBleProtocolException("AES-GCM parameters must be a 12-byte nonce and a 16-byte tag");

        var aad = EncryptedAad(sequence, ciphertext.Length);
        var frame = new byte[aad.Length + 2 + 29 + ciphertext.Length + Ucd2Frame.ChecksumLength];
        aad.AsSpan().CopyTo(frame);
        frame[12] = 0x40;  // encryption option
        frame[13] = 29;    // option payload length
        frame[14] = 3;     // scheme
        nonce.CopyTo(frame.AsSpan(15, 12));
        authTag.CopyTo(frame.AsSpan(27, 16));
        ciphertext.CopyTo(frame.AsSpan(43));
        var checksum = Ucd2Checksum.Compute(frame.AsSpan(0, frame.Length - Ucd2Frame.ChecksumLength));
        BinaryPrimitives.WriteUInt32LittleEndian(frame.AsSpan(frame.Length - 4), checksum);
        return frame;
    }

    /// <summary>Parses a type-4 direct message frame, or null if this is not one.</summary>
    public static LunaBleMessage? TryParseDirectFrame(ReadOnlySpan<byte> frame)
    {
        if (frame.Length < 25) return null;
        if (!frame[..4].SequenceEqual(Ucd2Frame.Magic)) return null;
        if (frame[4] != Ucd2Frame.Version || frame[5] != 0x0c || frame[6] != (byte)Ucd2FrameType.Message) return null;

        var messageLength = (int)BinaryPrimitives.ReadUInt32LittleEndian(frame.Slice(8, 4));
        if (messageLength < Ucd2Frame.InnerHeaderLength || 12 + messageLength + 4 != frame.Length)
            throw new LunaBleProtocolException("invalid BLE message length");
        VerifyChecksum(frame);
        return ParseMessageContent(frame.Slice(12, messageLength), encrypted: false);
    }

    /// <summary>Parses an encrypted type-0x2b frame, or null if it carries no scheme-3 option.</summary>
    public static LunaEncryptedFrame? TryParseEncryptedFrame(ReadOnlySpan<byte> frame)
    {
        if (frame.Length < 47) return null;
        if (!frame[..4].SequenceEqual(Ucd2Frame.Magic)) return null;
        if (frame[4] != Ucd2Frame.Version || frame[6] != (byte)Ucd2FrameType.Message) return null;

        var headerLength = frame[5];
        var ciphertextLength = (int)BinaryPrimitives.ReadUInt32LittleEndian(frame.Slice(8, 4));
        if (headerLength <= 12 || headerLength + ciphertextLength + 4 != frame.Length)
            throw new LunaBleProtocolException("invalid encrypted BLE frame length");
        VerifyChecksum(frame);

        byte[]? option = null;
        var offset = 12;
        while (offset < headerLength)
        {
            if (offset + 2 > headerLength) throw new LunaBleProtocolException("truncated option header");
            var type = frame[offset];
            var length = frame[offset + 1];
            offset += 2;
            if (offset + length > headerLength) throw new LunaBleProtocolException("invalid option length");
            option ??= type == 0x40 ? frame.Slice(offset, length).ToArray() : null;
            offset += length;
        }

        if (option is null || option.Length < 29 || option[0] != 3) return null;
        return new LunaEncryptedFrame(
            frame[7],
            option[0],
            option[1..13],
            option[13..29],
            frame.Slice(headerLength, ciphertextLength).ToArray(),
            frame[..12].ToArray());
    }

    /// <summary>Splits a decrypted message content (or a direct body) into its fields.</summary>
    public static LunaBleMessage ParseMessageContent(ReadOnlySpan<byte> content, bool encrypted)
    {
        if (content.Length < Ucd2Frame.InnerHeaderLength) throw new LunaBleProtocolException("truncated BLE message content");
        var wireCode = BinaryPrimitives.ReadUInt16LittleEndian(content[..2]);
        var flags = BinaryPrimitives.ReadUInt32LittleEndian(content.Slice(3, 4));
        return new LunaBleMessage(
            wireCode,
            wireCode,
            flags & LunaCommands.MessageIdMask,
            content[Ucd2Frame.InnerHeaderLength..].ToArray(),
            encrypted);
    }

    /// <summary>Encryption schemes offered by the camera; field 1 may be repeated varints or a packed blob.</summary>
    public static List<int> ParseEncryptCapabilityResponse(ReadOnlySpan<byte> data)
    {
        var schemes = new List<int>();
        if (!LunaProto.Parse(data).TryGetValue(1, out var values)) return schemes;
        foreach (var value in values)
        {
            if (value.WireType == 0)
            {
                schemes.Add((int)value.Number);
                continue;
            }
            var packed = value.Bytes ?? [];
            var offset = 0;
            while (offset < packed.Length)
            {
                var (scheme, next) = ReadVarintAt(packed, offset);
                schemes.Add((int)scheme);
                offset = next;
            }
        }
        return schemes;
    }

    public static (int ErrorCode, byte[]? PublicKey) ParseKeyExchangeResponse(ReadOnlySpan<byte> data)
    {
        var fields = LunaProto.Parse(data);
        return ((int)LunaProto.NumberField(fields, 1), LunaProto.BytesField(fields, 2));
    }

    /// <summary>Status of the cmd 39 answer: 0 = authorized, 1 = needs a cmd 86 request, -1 = malformed.</summary>
    public static int ParseCheckAuthorizationStatus(ReadOnlySpan<byte> data) =>
        (int)LunaProto.NumberField(LunaProto.Parse(data), 1, -1);

    /// <summary>The camera's approval notification: {1: result, 2: operation}.</summary>
    public static (int Result, int Operation) ParseAuthorizationNotification(ReadOnlySpan<byte> data)
    {
        var fields = LunaProto.Parse(data);
        return ((int)LunaProto.NumberField(fields, 1, -1), (int)LunaProto.NumberField(fields, 2, -1));
    }

    /// <summary>GetOptions response -> {2: options blob, blob field 36 -> {1: ssid, 2: password}}.</summary>
    public static LunaWifiCredentials? ParseWifiInfo(ReadOnlySpan<byte> data)
    {
        var optionsBlob = LunaProto.BytesField(LunaProto.Parse(data), 2);
        if (optionsBlob is null) return null;
        var wifiBlob = LunaProto.BytesField(LunaProto.Parse(optionsBlob), LunaBleOption.WifiInfo);
        if (wifiBlob is null) return null;

        var wifi = LunaProto.Parse(wifiBlob);
        var ssid = LunaProto.StringField(wifi, 1) ?? string.Empty;
        var password = LunaProto.StringField(wifi, 2) ?? string.Empty;
        return ssid.Length == 0 ? null : new LunaWifiCredentials(ssid, password);
    }

    private static void VerifyChecksum(ReadOnlySpan<byte> frame)
    {
        var expected = BinaryPrimitives.ReadUInt32LittleEndian(frame[^4..]);
        var actual = Ucd2Checksum.Compute(frame[..^4]);
        if (expected != actual) throw new LunaBleProtocolException("BLE frame checksum mismatch");
    }

    private static (ulong Value, int Next) ReadVarintAt(ReadOnlySpan<byte> data, int offset)
    {
        ulong value = 0;
        var shift = 0;
        var cursor = offset;
        while (cursor < data.Length && shift <= 63)
        {
            var b = data[cursor++];
            value += (ulong)(b & 0x7f) << shift;
            if ((b & 0x80) == 0) return (value, cursor);
            shift += 7;
        }
        throw new LunaBleProtocolException("invalid packed varint");
    }
}
