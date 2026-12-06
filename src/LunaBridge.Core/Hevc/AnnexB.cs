using System.Buffers.Binary;

namespace LunaBridge.Core.Hevc;

/// <summary>
/// Minimal HEVC Annex-B handling. Splits an elementary stream into NAL units and
/// groups them into access units, preserving the original bytes exactly (start
/// codes are kept), so a round trip through the transport reconstructs the input.
/// </summary>
public static class AnnexB
{
    private static readonly byte[] StartCode = { 0x00, 0x00, 0x01 };

    public readonly record struct NalUnit(int Offset, int Length, int StartCodeLength, byte Type)
    {
        /// <summary>Offset of the first byte after the start code (the NAL header).</summary>
        public int PayloadOffset => Offset + StartCodeLength;
    }

    public static List<NalUnit> SplitNalUnits(ReadOnlySpan<byte> data)
    {
        var nals = new List<NalUnit>();
        int i = 0;
        while (i + 3 <= data.Length)
        {
            if (data[i] == 0 && data[i + 1] == 0 && data[i + 2] == 1)
            {
                int offset = i;
                int scLen = 3;
                if (i > 0 && data[i - 1] == 0 && (i < 2 || data[i - 2] != 0))
                {
                    offset = i - 1; // absorb leading zero of a 4-byte start code
                    scLen = 4;
                }
                nals.Add(new NalUnit(offset, 0, scLen, 0));
                i += 3;
            }
            else
            {
                i++;
            }
        }

        var result = new List<NalUnit>(nals.Count);
        for (int n = 0; n < nals.Count; n++)
        {
            int start = nals[n].Offset;
            int end = (n + 1 < nals.Count) ? nals[n + 1].Offset : data.Length;
            int sc = nals[n].StartCodeLength;
            int payloadOffset = start + sc;
            byte type = payloadOffset + 1 < data.Length
                ? (byte)((data[start + sc] >> 1) & 0x3F) // HEVC: forbidden(1)+type(6)+layerid hi(1)
                : (byte)0;
            result.Add(new NalUnit(start, end - start, sc, type));
        }
        return result;
    }

    /// <summary>Group NAL units into access units. A new AU begins at each first-slice VCL NAL.</summary>
    public static List<byte[]> SplitAccessUnits(ReadOnlySpan<byte> data)
    {
        var nals = SplitNalUnits(data);
        var aus = new List<byte[]>();
        if (nals.Count == 0) return aus;

        var boundaries = new List<int> { nals[0].Offset };
        bool hasVcl = false;
        foreach (var nal in nals)
        {
            bool isVcl = nal.Type <= 31;
            bool firstSlice = false;
            if (isVcl)
            {
                int fsByte = nal.PayloadOffset + 2; // after 2-byte NAL header
                if (fsByte < data.Length)
                    firstSlice = (data[fsByte] & 0x80) != 0; // first_slice_segment_in_pic_flag
            }
            if (firstSlice && hasVcl)
                boundaries.Add(nal.Offset);
            if (isVcl) hasVcl = true;
        }
        boundaries.Add(data.Length);

        for (int k = 0; k + 1 < boundaries.Count; k++)
        {
            int start = boundaries[k];
            int end = boundaries[k + 1];
            if (end > start) aus.Add(data.Slice(start, end - start).ToArray());
        }
        return aus;
    }

    /// <summary>
    /// True when the access unit contains a random access point — an IDR (19/20), CRA (21) or BLA
    /// (16/17/18) NAL. Such a unit can start a file: everything up to and including it decodes from
    /// scratch. Used by the replay buffer to cut clips that play instead of clips that glitch.
    /// </summary>
    public static bool IsRandomAccessPoint(ReadOnlySpan<byte> accessUnit)
    {
        foreach (var nal in SplitNalUnits(accessUnit))
            if (nal.Type is >= 16 and <= 21)
                return true;
        return false;
    }

    /// <summary>Encode a u64 timestamp helper (kept here so media code is self-contained).</summary>
    public static void WriteTimestamp(Span<byte> dest, ulong value) =>
        BinaryPrimitives.WriteUInt64LittleEndian(dest, value);
}
