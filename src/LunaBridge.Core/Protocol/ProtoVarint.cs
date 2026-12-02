namespace LunaBridge.Core.Protocol;

/// <summary>
/// Minimal protobuf support: the Luna control messages observed so far use only
/// varint (wire type 0) fields. Everything we need to build and inspect them.
/// </summary>
public static class ProtoVarint
{
    public static void WriteTag(List<byte> output, int field)
        => WriteTag(output, field, 0);

    /// <summary>Tag for a field with an explicit wire type (0=varint, 2=length-delimited, 5=fixed32).</summary>
    public static void WriteTag(List<byte> output, int field, int wireType)
    {
        WriteValue(output, (ulong)((field << 3) | wireType));
    }

    /// <summary>Field with a 32-bit float value (wire type 5). .NET is little-endian on every platform we run.</summary>
    public static void WriteFloatField(List<byte> output, int field, float value)
    {
        WriteTag(output, field, 5);
        output.AddRange(BitConverter.GetBytes(value));
    }

    /// <summary>
    /// Field with a 64-bit float value (wire type 1). Needed for <c>PhotographyOptions.zoom_scale</c>
    /// (field 53): the app writes the zoom as a protobuf <c>double</c>, not as a float - the gimbal
    /// angles are fixed32, the zoom is fixed64. Getting this wrong sends a body the camera ignores.
    /// </summary>
    public static void WriteDoubleField(List<byte> output, int field, double value)
    {
        WriteTag(output, field, 1);
        output.AddRange(BitConverter.GetBytes(value));
    }

    public static bool TryReadDoubleAt(ReadOnlySpan<byte> data, ref int pos, out double value)
    {
        value = 0;
        if (pos + 8 > data.Length) return false;
        value = BitConverter.ToDouble(data.Slice(pos, 8));
        pos += 8;
        return true;
    }

    /// <summary>
    /// Field with a <b>signed</b> 32-bit value in protobuf's <c>sint32</c> form (wire type 0, zigzag):
    /// <c>PhotographyOptions.exposure_bias</c> (type 7) carries the EV in tenths of a stop and is
    /// captured as <c>+0.3 -&gt; 3 -&gt; zigzag 6</c>. Writing it as a plain varint would send 3 and mean
    /// -2; writing the negative of a value as a two's-complement varint would need 10 bytes.
    /// </summary>
    public static void WriteSignedField(List<byte> output, int field, int value)
    {
        WriteTag(output, field);
        WriteValue(output, ZigZag32(value));
    }

    /// <summary>zigzag32: 0,-1,1,-2,2 -&gt; 0,1,2,3,4 (protobuf <c>sint32</c>).</summary>
    public static ulong ZigZag32(int value) => (ulong)(uint)((value << 1) ^ (value >> 31));

    /// <summary>Undo <see cref="ZigZag32"/>.</summary>
    public static int UnZigZag32(ulong value) => (int)((uint)value >> 1) ^ -(int)(value & 1);

    /// <summary>Read a <c>sint32</c> (zigzag) value and advance past it.</summary>
    public static bool TryReadSignedAt(ReadOnlySpan<byte> data, ref int pos, out int value)
    {
        value = 0;
        if (!TryReadValue(data, ref pos, out var raw)) return false;
        value = UnZigZag32(raw);
        return true;
    }

    /// <summary>Field with a length-delimited payload (wire type 2) - a nested message or a packed list.</summary>
    public static void WriteBytesField(List<byte> output, int field, ReadOnlySpan<byte> payload)
    {
        WriteTag(output, field, 2);
        WriteValue(output, (ulong)payload.Length);
        output.AddRange(payload);
    }

    public static bool TryReadFloatAt(ReadOnlySpan<byte> data, ref int pos, out float value)
    {
        value = 0;
        if (pos + 4 > data.Length) return false;
        value = BitConverter.ToSingle(data.Slice(pos, 4));
        pos += 4;
        return true;
    }

    /// <summary>Read one tag; the caller decides what to do with the wire type.</summary>
    public static bool TryReadTag(ReadOnlySpan<byte> data, ref int pos, out int field, out int wireType)
    {
        field = 0; wireType = 0;
        if (!TryReadValue(data, ref pos, out var tag)) return false;
        field = (int)(tag >> 3);
        wireType = (int)(tag & 7);
        return true;
    }

    public static void WriteValue(List<byte> output, ulong value)
    {
        while (value >= 0x80)
        {
            output.Add((byte)(value | 0x80));
            value >>= 7;
        }
        output.Add((byte)value);
    }

    public static void WriteField(List<byte> output, int field, ulong value)
    {
        WriteTag(output, field);
        WriteValue(output, value);
    }

    public static bool TryReadValue(ReadOnlySpan<byte> data, ref int pos, out ulong value)
    {
        value = 0;
        int shift = 0;
        while (pos < data.Length)
        {
            byte b = data[pos++];
            if (shift == 63 && (b & 0x7E) != 0) return false; // overflow
            value |= (ulong)(b & 0x7F) << shift;
            if ((b & 0x80) == 0) return true;
            shift += 7;
            if (shift > 63) return false;
        }
        return false;
    }

    /// <summary>Parse a message that contains only varint fields into (field, value) pairs.</summary>
    public static List<(int Field, ulong Value)> ReadVarintFields(ReadOnlySpan<byte> data)
    {
        var result = new List<(int, ulong)>();
        int pos = 0;
        while (pos < data.Length)
        {
            if (!TryReadValue(data, ref pos, out var tag)) break;
            int field = (int)(tag >> 3);
            int wire = (int)(tag & 7);
            if (wire != 0) break; // length-delimited etc. not modelled yet
            if (!TryReadValue(data, ref pos, out var val)) break;
            result.Add((field, val));
        }
        return result;
    }

    /// <summary>First value of <paramref name="field"/>, or null.</summary>
    public static ulong? GetField(ReadOnlySpan<byte> data, int field)
    {
        foreach (var (f, v) in ReadVarintFields(data))
            if (f == field) return v;
        return null;
    }
}
