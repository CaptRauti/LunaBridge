namespace LunaBridge.Core.Video;

[Flags]
public enum MonitorTools { None = 0, Histogram = 1, Zebra = 2, Peaking = 4, Thirds = 8, Portrait = 16 }

/// <summary>Read camera luma, draw only into the client's packed display copy.</summary>
public static class PreviewMonitor
{
    public static void Draw(ReadOnlySpan<byte> source, int width, int height, int stride,
        Span<byte> display, MonitorTools tools)
        => Draw(source, width, height, stride, display, new StudioMonitorSettings(tools));

    public static void Draw(ReadOnlySpan<byte> source, int width, int height, int stride,
        Span<byte> display, StudioMonitorSettings settings, double focusX = .5, double focusY = .5)
    {
        var tools = settings.Tools;
        if (tools == MonitorTools.None && settings.Loupe == 0) return;
        if (width <= 0 || height <= 0 || stride < width || (long)stride * height > source.Length ||
            (long)width * height > display.Length / 4) throw new ArgumentException("Invalid preview geometry");

        Span<int> bins = stackalloc int[128];
        bins.Clear();
        bool histogram = (tools & MonitorTools.Histogram) != 0;
        bool zebra = (tools & MonitorTools.Zebra) != 0;
        bool peaking = (tools & MonitorTools.Peaking) != 0;
        int cutoff = 16 + (219 * settings.ZebraIre + 99) / 100;
        int edge = settings.Sensitivity switch { 0 => 120, 2 => 36, _ => 72 };
        (int r, int g, int b) = settings.Color switch
        {
            PeakColor.Red => (255, 0, 0), PeakColor.Blue => (0, 140, 255),
            PeakColor.Yellow => (255, 255, 0), _ => (0, 255, 130)
        };
        if (histogram || zebra || peaking)
        {
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int i = y * stride + x, luma = source[i];
                if (histogram) bins[luma >> 1]++;
                // BT.709 limited: 95 IRE is just above code 224.
                if (zebra && luma >= cutoff && ((x + y) & 15) < 6)
                    Paint(display, y * width + x, 20, 20, 20);
                else if (peaking && x > 0 && x < width - 1 && y > 0 && y < height - 1 &&
                    Math.Abs(4 * luma - source[i - 1] - source[i + 1] - source[i - stride] - source[i + stride]) >= edge)
                    Paint(display, y * width + x, (byte)r, (byte)g, (byte)b);
            }
        }
        if (settings.Loupe is 2 or 4)
            Magnify(display, width, height, settings.Loupe, focusX, focusY);
        if ((tools & MonitorTools.Thirds) != 0)
        {
            for (int k = 1; k <= 2; k++)
            {
                for (int x = 0; x < width; x++) Guide(display, height * k / 3 * width + x);
                for (int y = 0; y < height; y++) Guide(display, y * width + width * k / 3);
            }
        }
        if ((tools & MonitorTools.Portrait) != 0)
        {
            int w = Math.Clamp((int)(height * 9L / 16), 1, width);
            int h = (int)Math.Min(height, width * 16L / 9);
            int left = (width - w) / 2, top = (height - h) / 2;
            for (int y = top; y < top + h; y++)
            {
                Guide(display, y * width + left);
                Guide(display, y * width + left + w - 1);
            }
            for (int x = left; x < left + w; x++)
            {
                Guide(display, top * width + x);
                Guide(display, (top + h - 1) * width + x);
            }
        }
        if (!histogram || width < 144 || height < 80) return;
        int scale = Math.Clamp(Math.Min(width / 480, height / 240), 1, 4);
        int max = 1;
        foreach (int count in bins) max = Math.Max(max, count);
        for (int x = 0; x < 128; x++)
        {
            int bar = (int)Math.Ceiling(60 * scale * Math.Sqrt((double)bins[x] / max));
            for (int y = 0; y < 62 * scale; y++)
            for (int dx = 0; dx < scale; dx++)
            {
                int p = (height - 9 - y) * width + 8 + x * scale + dx;
                if (y < bar) Paint(display, p, 220, 247, 255);
                else if (x is 8 or 117) Paint(display, p, 120, 132, 144);
                else Paint(display, p, 18, 24, 32);
            }
        }
    }

    private static void Magnify(Span<byte> display, int width, int height, int zoom, double x, double y)
    {
        int crop = Math.Min(400, Math.Min(width, height) / 2) / zoom;
        if (crop < 2) return;
        int size = crop * zoom;
        int cx = Math.Clamp((int)(x * width), 0, width - 1);
        int cy = Math.Clamp((int)(y * height), 0, height - 1);
        int left = Math.Clamp(cx - crop / 2, 0, width - crop);
        int top = Math.Clamp(cy - crop / 2, 0, height - crop);
        int dx = Math.Clamp(cx - size / 2, 0, width - size);
        int dy = Math.Clamp(cy - size / 2, 0, height - size);
        var pixels = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, int>(display);
        var pool = System.Buffers.ArrayPool<int>.Shared;
        var tile = pool.Rent(crop * crop);
        try
        {
            for (int j = 0; j < crop; j++)
                pixels.Slice((top + j) * width + left, crop).CopyTo(tile.AsSpan(j * crop));
            for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                int p = (dy + j) * width + dx + i;
                if (i == 0 || j == 0 || i == size - 1 || j == size - 1) Guide(display, p);
                else pixels[p] = tile[j / zoom * crop + i / zoom];
            }
        }
        finally { pool.Return(tile); }
    }

    private static void Guide(Span<byte> dst, int pixel)
    {
        byte tone = dst[pixel * 4 + 1] > 145 ? (byte)55 : (byte)225;
        Paint(dst, pixel, tone, tone, tone);
    }

    private static void Paint(Span<byte> dst, int pixel, byte red, byte green, byte blue)
    {
        int i = pixel * 4;
        dst[i] = blue; dst[i + 1] = green; dst[i + 2] = red; dst[i + 3] = 255;
    }
}
