namespace LunaBridge.Core.Video;

public enum MixerLayout { A, B, Split, Pip, ReversePip }

/// <summary>Borrowed NV12 frame. Null represents an offline source.</summary>
public readonly record struct MixerFrame(byte[] Data, int Width, int Height, int Stride);

public static class Mixer720
{
    public const int Width = 1280, Height = 720, Pixels = Width * Height, Bytes = Pixels * 3 / 2;

    public static void Render(byte[] output, MixerFrame? a, MixerFrame? b, MixerLayout layout, int insetX = 936, int insetY = 516)
    {
        if ((uint)insetX > 960 || (uint)insetY > 540 || ((insetX | insetY) & 1) != 0)
            throw new ArgumentOutOfRangeException(nameof(insetX), "Expected even NV12 coordinates inside the canvas");
        if (output.Length < Bytes || output == a?.Data || output == b?.Data)
            throw new ArgumentException("Expected a separate 720p NV12 buffer", nameof(output));
        output.AsSpan(0, Pixels).Fill(16);
        output.AsSpan(Pixels, Pixels / 2).Fill(128);
        switch (layout)
        {
            case MixerLayout.A: Draw(output, a, 0, 0, Width, Height); break;
            case MixerLayout.B: Draw(output, b, 0, 0, Width, Height); break;
            case MixerLayout.Split:
                Draw(output, a, 0, 180, 640, 360);
                Draw(output, b, 640, 180, 640, 360);
                break;
            case MixerLayout.Pip:
            case MixerLayout.ReversePip:
                if (layout == MixerLayout.ReversePip) (a, b) = (b, a);
                Draw(output, a, 0, 0, Width, Height);
                Draw(output, b, insetX, insetY, 320, 180);
                break;
            default: throw new ArgumentOutOfRangeException(nameof(layout));
        }
    }

    private static void Draw(byte[] dst, MixerFrame? source, int x, int y, int w, int h)
    {
        if (source is not MixerFrame f) return;
        if (f.Width <= 0 || f.Height <= 0 || f.Stride < f.Width || ((f.Width | f.Height) & 1) != 0 ||
            f.Data is null || (long)f.Stride * f.Height > f.Data.Length * 2L / 3)
            throw new ArgumentException("Invalid NV12 frame", nameof(source));

        // Scale chroma as interleaved pairs, never sample U and V independently.
        for (int plane = 0; plane < 2; plane++)
        {
            int step = plane + 1;
            for (int row = 0; row < h / step; row++)
            {
                int sy = (int)((long)row * f.Height / h);
                int src = (plane * f.Height + sy) * f.Stride;
                int target = plane * Pixels + (y / step + row) * Width + x;
                if (w == f.Width)
                    f.Data.AsSpan(src, w).CopyTo(dst.AsSpan(target, w));
                else for (int col = 0; col < w; col += step)
                {
                    int index = src + ((int)((long)col * f.Width / w) & -step);
                    dst[target + col] = f.Data[index];
                    if (step == 2) dst[target + col + 1] = f.Data[index + 1];
                }
            }
        }
    }
}
