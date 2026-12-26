namespace LunaBridge.Core.Diagnostics;

// Limited-range NV12, neutral chroma. No font or desktop dependency in session 0.
public sealed class OutageSlate
{
    public byte[] Frame { get; }
    private long _lastLive;
    public OutageSlate(int width, int height, long nowMs)
    {
        if (width <= 0 || height <= 0 || (width | height) % 2 != 0)
            throw new ArgumentException("NV12 requires positive even dimensions");
        _lastLive = nowMs;
        int size = checked(width * height);
        Frame = new byte[checked(size + size / 2)];
        Frame.AsSpan(size).Fill(128);
        int radius = Math.Min(width, height) / 6;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int dx = Math.Abs(x - width / 2), dy = Math.Abs(y - height / 2);
            bool cross = Math.Max(dx, dy) <= radius && Math.Abs(dx - dy) <= radius / 8;
            Frame[y * width + x] = cross ? (byte)220 : (byte)42;
        }
    }

    // Called under the same lock as ring publication. Synthetic frames never reset this clock.
    public void Live(long nowMs) => _lastLive = nowMs;
    public bool Due(long nowMs) => nowMs - _lastLive >= 3000;
}
