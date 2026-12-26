namespace LunaBridge.Core.Video;

// Keep a small, independent NV12 original; use the same grading path as the output.
public sealed class LookThumbnail
{
    public const int Width = 112, Height = 62;
    private const int Plane = Width * Height;
    private readonly byte[] _original = new byte[Plane * 3 / 2];

    private LookThumbnail() { }

    public static LookThumbnail Capture(ReadOnlySpan<byte> frame, int width, int height, int stride, bool serviceActive)
    {
        var sample = new LookThumbnail();
        var pixels = sample._original;
        bool chart = serviceActive || frame.IsEmpty;
        for (int y = 0; y < Height; y++)
        for (int x = 0; x < Width; x++)
        {
            int sx = x * width / Width, sy = y * height / Height;
            pixels[y * Width + x] = chart ? (byte)(220 - 180 * y / Height) : frame[sy * stride + sx];
            if (((x | y) & 1) != 0) continue;
            int uv = Plane + y / 2 * Width + x;
            if (chart)
            {
                double angle = 2 * Math.PI * x / Width;
                pixels[uv] = (byte)(128 + 60 * Math.Cos(angle));
                pixels[uv + 1] = (byte)(128 + 60 * Math.Sin(angle));
            }
            else
            {
                int src = (height + sy / 2) * stride + (sx & ~1);
                pixels[uv] = frame[src];
                pixels[uv + 1] = frame[src + 1];
            }
        }
        return sample;
    }

    public byte[] Render(ColorProfile profile, ColorCube candidate)
    {
        var frame = (byte[])_original.Clone();
        profile.Build(candidate).Apply(frame, Width, Height);
        var pixels = new byte[Plane * 4];
        Nv12.ToBgra32(frame, Width, Height, Width, pixels);
        return pixels;
    }
}
