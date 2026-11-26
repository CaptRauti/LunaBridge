namespace LunaBridge.Core.Protocol;

/// <summary>
/// Minimal protobuf support: the Luna control messages observed so far use only
/// varint (wire type 0) fields. Everything we need to build and inspect them.
/// </summary>
public static class ProtoVarint
{
    public static void WriteTag(List<byte> output, int field)
    {
        WriteValue(output, (ulong)(field << 3)); // wire type 0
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
