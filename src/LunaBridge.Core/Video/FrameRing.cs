using System.IO.MemoryMappedFiles;

namespace LunaBridge.Core.Video;

/// <summary>
/// Single-writer / many-reader shared-memory ring of NV12 frames.
/// The controller service is the writer; the DirectShow filter (and any
/// diagnostic reader) open the same named mapping read-only.
///
/// Layout:
///   [0 .. 4096)   header
///   [4096 + i*frameBytes)  slot i   (i = 0 .. slots-1)
///
/// Header (little-endian, fixed offsets):
///   0  int  magic
///   4  int  formatVersion
///   8  int  width
///   12 int  height
///   16 int  stride
///   20 int  frameBytes
///   24 int  slots
///   32 long writeSeq    (incremented *after* a slot is fully written)
///   40 long timestampMs
///   48 long frameIndex
/// </summary>
public sealed class FrameRing : IDisposable
{
    public const string DefaultName = "LunaBridgeFrames";
    private const int Magic = 0x3142524C; // 'LBR1'
    private const int FormatVersion = 1;
    private const int HeaderSize = 4096;
    private const int DefaultSlots = 4;

    // header offsets
    private const int OffMagic = 0, OffVersion = 4, OffWidth = 8, OffHeight = 12,
                      OffStride = 16, OffFrameBytes = 20, OffSlots = 24,
                      OffWriteSeq = 32, OffTimestamp = 40, OffFrameIndex = 48;

    private readonly MemoryMappedFile _mmf;
    private readonly MemoryMappedViewAccessor _acc;
    private readonly bool _isWriter;
    private byte[] _scratch = Array.Empty<byte>();

    public string Name { get; }
    public int Width { get; }
    public int Height { get; }
    public int Stride { get; }
    public int FrameBytes { get; }
    public int Slots { get; }

    private FrameRing(string name, MemoryMappedFile mmf, MemoryMappedViewAccessor acc,
                      bool isWriter, int width, int height, int stride, int slots)
    {
        Name = name; _mmf = mmf; _acc = acc; _isWriter = isWriter;
        Width = width; Height = height; Stride = stride; Slots = slots;
        FrameBytes = stride * height * 3 / 2;
    }

    public static long RequiredSize(int stride, int height, int slots = DefaultSlots)
        => HeaderSize + (long)stride * height * 3 / 2 * slots;

    /// <summary>Create (and own) the ring. Only one writer at a time.</summary>
    public static FrameRing Create(string name, int width, int height, int stride, int slots = DefaultSlots)
    {
        var mmf = MemoryMappedFile.CreateOrOpen(name, RequiredSize(stride, height, slots));
        var acc = mmf.CreateViewAccessor(0, RequiredSize(stride, height, slots));
        var ring = new FrameRing(name, mmf, acc, true, width, height, stride, slots);
        acc.Write(OffMagic, Magic);
        acc.Write(OffVersion, FormatVersion);
        acc.Write(OffWidth, width);
        acc.Write(OffHeight, height);
        acc.Write(OffStride, stride);
        acc.Write(OffFrameBytes, ring.FrameBytes);
        acc.Write(OffSlots, slots);
        acc.Write(OffWriteSeq, 0L);
        acc.Write(OffTimestamp, 0L);
        acc.Write(OffFrameIndex, 0L);
        ring._scratch = new byte[ring.FrameBytes];
        return ring;
    }

    /// <summary>Open an existing ring for reading. Throws if it is absent or malformed.</summary>
    public static FrameRing Open(string name)
    {
        var mmf = MemoryMappedFile.OpenExisting(name);
        var acc = mmf.CreateViewAccessor();
        if (acc.ReadInt32(OffMagic) != Magic)
        {
            acc.Dispose(); mmf.Dispose();
            throw new InvalidDataException($"'{name}' is not a LunaBridge frame ring (bad magic).");
        }
        int width = acc.ReadInt32(OffWidth), height = acc.ReadInt32(OffHeight);
        int stride = acc.ReadInt32(OffStride), slots = acc.ReadInt32(OffSlots);
        return new FrameRing(name, mmf, acc, false, width, height, stride, slots);
    }

    /// <summary>Wait until the ring exists (writer may still be starting).</summary>
    public static FrameRing OpenWhenReady(string name, TimeSpan timeout)
    {
        var until = DateTime.UtcNow + timeout;
        Exception? last = null;
        while (DateTime.UtcNow < until)
        {
            try { return Open(name); }
            catch (Exception ex) { last = ex; Thread.Sleep(200); }
        }
        throw new TimeoutException($"frame ring '{name}' did not appear: {last?.Message}");
    }

    /// <summary>Writer: publish one NV12 frame (stride == Stride).</summary>
    public void WriteFrame(ReadOnlySpan<byte> nv12, long timestampMs)
    {
        if (!_isWriter) throw new InvalidOperationException("This handle is read-only.");
        if (nv12.Length < FrameBytes) throw new ArgumentException("frame too small", nameof(nv12));

        long seq = _acc.ReadInt64(OffWriteSeq);
        int slot = (int)(seq % Slots);
        long off = HeaderSize + (long)slot * FrameBytes;

        nv12[..FrameBytes].CopyTo(_scratch);
        _acc.WriteArray(off, _scratch, 0, FrameBytes);
        _acc.Write(OffTimestamp, timestampMs);
        _acc.Write(OffFrameIndex, seq);
        // Publish last: a reader that sees the new seq sees a complete slot.
        _acc.Write(OffWriteSeq, seq + 1);
    }

    /// <summary>Reader: copy the newest complete frame. Returns false before the first write
    /// or when a torn frame was observed on every attempt.</summary>
    public bool TryReadLatest(byte[] dest, out long timestampMs, out long seq)
    {
        if (dest.Length < FrameBytes) throw new ArgumentException("buffer too small", nameof(dest));
        timestampMs = 0; seq = 0;
        for (int attempt = 0; attempt < 16; attempt++)
        {
            long s1 = _acc.ReadInt64(OffWriteSeq);
            if (s1 == 0) return false;
            int slot = (int)((s1 - 1) % Slots);
            long off = HeaderSize + (long)slot * FrameBytes;
            long ts = _acc.ReadInt64(OffTimestamp);
            _acc.ReadArray(off, dest, 0, FrameBytes);
            long s2 = _acc.ReadInt64(OffWriteSeq);
            if (s1 == s2) { timestampMs = ts; seq = s1; return true; }
        }
        return false;
    }

    /// <summary>Reader: frame index currently published (monotonic).</summary>
    public long PublishedSeq => _acc.ReadInt64(OffWriteSeq);

    public void Dispose() { _acc.Dispose(); _mmf.Dispose(); }
}
