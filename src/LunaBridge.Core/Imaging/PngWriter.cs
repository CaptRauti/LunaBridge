using System.IO.Compression;

namespace LunaBridge.Core.Imaging;

/// <summary>
/// Minimal PNG writer (8-bit RGB) with no external dependencies.
/// Uses zlib "stored" deflate blocks — no compression, always valid output.
/// Enough to prove a decoded frame end to end.
/// </summary>
public static class PngWriter
{
    private static readonly byte[] Signature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    public static void WriteRgb24(string path, int width, int height, ReadOnlySpan<byte> rgb)
        => File.WriteAllBytes(path, EncodeRgb24(width, height, rgb));

    public static byte[] EncodeRgb24(int width, int height, ReadOnlySpan<byte> rgb)
    {
        int rowBytes = width * 3;
        if (rgb.Length < rowBytes * height)
            throw new ArgumentException("rgb buffer too small", nameof(rgb));

        // raw scanlines, each prefixed with filter byte 0
        var raw = new byte[(rowBytes + 1) * height];
        for (int y = 0; y < height; y++)
        {
            raw[y * (rowBytes + 1)] = 0;
            rgb.Slice(y * rowBytes, rowBytes).CopyTo(raw.AsSpan(y * (rowBytes + 1) + 1));
        }

        using var ms = new MemoryStream();
        ms.Write(Signature);
        WriteChunk(ms, "IHDR", BuildIhdr(width, height));
        WriteChunk(ms, "IDAT", ZlibStore(raw));
        WriteChunk(ms, "IEND", Array.Empty<byte>());
        return ms.ToArray();
    }

    private static byte[] BuildIhdr(int width, int height)
    {
        var b = new byte[13];
        WriteBe(b, 0, width);
        WriteBe(b, 4, height);
        b[8] = 8;   // bit depth
        b[9] = 2;   // colour type: truecolor RGB
        b[10] = 0;  // deflate
        b[11] = 0;  // adaptive filtering
        b[12] = 0;  // no interlace
        return b;
    }

    /// <summary>zlib container with uncompressed (stored) deflate blocks.</summary>
    private static byte[] ZlibStore(ReadOnlySpan<byte> data)
    {
        using var ms = new MemoryStream();
        ms.WriteByte(0x78); // CMF: deflate, 32k window
        ms.WriteByte(0x01); // FLG
        int pos = 0;
        while (pos < data.Length)
        {
            int n = Math.Min(65535, data.Length - pos);
            bool last = pos + n >= data.Length;
            ms.WriteByte((byte)(last ? 1 : 0));
            ms.WriteByte((byte)(n & 0xFF));
            ms.WriteByte((byte)(n >> 8));
            ms.WriteByte((byte)(~n & 0xFF));
            ms.WriteByte((byte)((~n >> 8) & 0xFF));
            ms.Write(data.Slice(pos, n));
            pos += n;
        }
        if (data.Length == 0) { ms.WriteByte(1); ms.WriteByte(0); ms.WriteByte(0); ms.WriteByte(0xFF); ms.WriteByte(0xFF); }
        uint adler = Adler32(data);
        ms.WriteByte((byte)(adler >> 24));
        ms.WriteByte((byte)(adler >> 16));
        ms.WriteByte((byte)(adler >> 8));
        ms.WriteByte((byte)adler);
        return ms.ToArray();
    }

    private static void WriteChunk(Stream s, string type, byte[] data)
    {
        var len = new byte[4];
        WriteBe(len, 0, data.Length);
        s.Write(len);
        var typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
        s.Write(typeBytes);
        s.Write(data);
        uint crc = Crc32(typeBytes, data);
        var cb = new byte[4];
        WriteBe(cb, 0, (int)crc);
        s.Write(cb);
    }

    private static void WriteBe(byte[] b, int off, int v)
    {
        b[off] = (byte)(v >> 24); b[off + 1] = (byte)(v >> 16);
        b[off + 2] = (byte)(v >> 8); b[off + 3] = (byte)v;
    }

    private static readonly uint[] CrcTable = BuildCrcTable();
    private static uint[] BuildCrcTable()
    {
        var t = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            t[n] = c;
        }
        return t;
    }

    private static uint Crc32(byte[] a, byte[] b)
    {
        uint c = 0xFFFFFFFF;
        foreach (var x in a) c = CrcTable[(c ^ x) & 0xFF] ^ (c >> 8);
        foreach (var x in b) c = CrcTable[(c ^ x) & 0xFF] ^ (c >> 8);
        return c ^ 0xFFFFFFFF;
    }

    private static uint Adler32(ReadOnlySpan<byte> d)
    {
        uint a = 1, b = 0;
        foreach (var x in d) { a = (a + x) % 65521; b = (b + a) % 65521; }
        return (b << 16) | a;
    }
}
