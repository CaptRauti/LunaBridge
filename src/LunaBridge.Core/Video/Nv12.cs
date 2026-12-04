namespace LunaBridge.Core.Video;

/// <summary>NV12 (YUV 4:2:0, semi-planar) pixel helpers.</summary>
public static class Nv12
{
    /// <summary>
    /// Convert an NV12 buffer to packed RGB24 (BT.709 limited range, matching the
    /// camera's VUI). <paramref name="stride"/> is the Y row pitch; the chroma plane
    /// starts at stride*height and is interleaved U,V with the same row pitch.
    /// </summary>
    public static void ToRgb24(ReadOnlySpan<byte> nv12, int width, int height, int stride, Span<byte> rgb)
    {
        int yPlane = stride * height;
        int cPlane = yPlane; // chroma shares the Y pitch in NV12
        int chromaStride = stride;

        for (int y = 0; y < height; y++)
        {
            int yRow = y * stride;
            int cRow = cPlane + (y / 2) * chromaStride;
            int outRow = y * width * 3;

            for (int x = 0; x < width; x++)
            {
                int Y = nv12[yRow + x];
                int uvIndex = cRow + (x / 2) * 2;
                int U = nv12[uvIndex] - 128;
                int V = nv12[uvIndex + 1] - 128;

                // BT.709 limited-range integer approximation
                int c = Y - 16; if (c < 0) c = 0;
                int r = (298 * c + 459 * V + 128) >> 8;
                int g = (298 * c - 55 * U - 136 * V + 128) >> 8;
                int b = (298 * c + 541 * U + 128) >> 8;

                int o = outRow + x * 3;
                rgb[o] = Clamp(r);
                rgb[o + 1] = Clamp(g);
                rgb[o + 2] = Clamp(b);
            }
        }
    }

    private static byte Clamp(int v) => v < 0 ? (byte)0 : v > 255 ? (byte)255 : (byte)v;

    /// <summary>
    /// Convert an NV12 buffer to packed BGRA32 (premultiplied-free, alpha 255) - the format WPF's
    /// <c>WriteableBitmap</c> takes without a second conversion. Same BT.709 limited-range maths as
    /// <see cref="ToRgb24"/>; only the byte order and the fourth channel differ.
    /// </summary>
    /// <param name="nv12">Source frame (Y plane, then interleaved U/V).</param>
    /// <param name="width">Frame width in pixels.</param>
    /// <param name="height">Frame height in pixels.</param>
    /// <param name="stride">Y row pitch; chroma shares it in NV12.</param>
    /// <param name="bgra">Destination, <c>width * height * 4</c> bytes, tightly packed (stride = width*4).</param>
    public static void ToBgra32(ReadOnlySpan<byte> nv12, int width, int height, int stride, Span<byte> bgra)
    {
        int yPlane = stride * height;
        int chromaStride = stride;

        for (int y = 0; y < height; y++)
        {
            int yRow = y * stride;
            int cRow = yPlane + (y / 2) * chromaStride;
            int outRow = y * width * 4;

            for (int x = 0; x < width; x++)
            {
                int Y = nv12[yRow + x];
                int uvIndex = cRow + (x / 2) * 2;
                int U = nv12[uvIndex] - 128;
                int V = nv12[uvIndex + 1] - 128;

                int c = Y - 16; if (c < 0) c = 0;
                int r = (298 * c + 459 * V + 128) >> 8;
                int g = (298 * c - 55 * U - 136 * V + 128) >> 8;
                int b = (298 * c + 541 * U + 128) >> 8;

                int o = outRow + x * 4;
                bgra[o] = Clamp(b);
                bgra[o + 1] = Clamp(g);
                bgra[o + 2] = Clamp(r);
                bgra[o + 3] = 255;
            }
        }
    }
}
