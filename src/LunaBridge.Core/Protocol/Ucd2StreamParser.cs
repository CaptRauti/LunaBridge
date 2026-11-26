namespace LunaBridge.Core.Protocol;

/// <summary>
/// Accumulates TCP chunks and yields complete, checksum-validated UCD2 frames.
/// Re-synchronises by scanning for the "UCD2" magic whenever a frame header or
/// checksum is invalid (the camera multiplexes media and replies on one socket,
/// so a single dropped byte must not poison the stream).
/// </summary>
public sealed class Ucd2StreamParser
{
    private byte[] _buf;
    private int _len;

    public Ucd2StreamParser(int initialCapacity = 1 << 16)
    {
        _buf = new byte[Math.Max(initialCapacity, 4096)];
    }

    /// <summary>Number of bytes currently buffered but not yet decoded.</summary>
    public int Buffered => _len;

    public void Append(ReadOnlySpan<byte> data)
    {
        EnsureCapacity(_len + data.Length);
        data.CopyTo(_buf.AsSpan(_len));
        _len += data.Length;
    }

    public bool TryRead(out Ucd2Frame? frame)
    {
        frame = null;
        while (true)
        {
            if (_len == 0) return false;

            // Re-sync: find the magic at or after the front of the buffer.
            int magicAt = IndexOfMagic();
            if (magicAt < 0)
            {
                // Keep the last 3 bytes: a start code may straddle the boundary.
                int keep = Math.Min(_len, 3);
                TrimFront(_len - keep);
                return false;
            }
            if (magicAt > 0) TrimFront(magicAt);

            var status = Ucd2Codec.TryRead(_buf.AsSpan(0, _len), out frame, out int consumed);
            switch (status)
            {
                case Ucd2Codec.ReadStatus.NeedMoreData:
                    return false;
                case Ucd2Codec.ReadStatus.Ok:
                    TrimFront(consumed);
                    return true;
                default:
                    // Bad header/checksum: skip one byte and scan again.
                    TrimFront(1);
                    frame = null;
                    continue;
            }
        }
    }

    private int IndexOfMagic()
    {
        var span = _buf.AsSpan(0, _len);
        int limit = _len - 4;
        for (int i = 0; i <= limit; i++)
        {
            if (span[i] == (byte)'U' && span[i + 1] == (byte)'C' &&
                span[i + 2] == (byte)'D' && span[i + 3] == (byte)'2')
                return i;
        }
        return -1;
    }

    private void TrimFront(int count)
    {
        if (count <= 0) return;
        _len -= count;
        if (_len > 0) Buffer.BlockCopy(_buf, count, _buf, 0, _len);
    }

    private void EnsureCapacity(int needed)
    {
        if (needed <= _buf.Length) return;
        int cap = _buf.Length;
        while (cap < needed) cap *= 2;
        Array.Resize(ref _buf, cap);
    }
}
