using System.Text.Json;

namespace LunaBridge.Core.Video;

public readonly record struct StudioSample(double Y, double Cb, double Cr)
{
    // Whole-frame mean for matching, or a clipped 9x9 patch for the dropper.
    public static StudioSample Measure(byte[] frame, int w, int h, int stride, (int X, int Y)? point = null)
    {
        Validate(frame, w, h, stride);
        int left = 0, top = 0, right = w, bottom = h;
        if (point is var (x, y))
        {
            if ((uint)x >= w || (uint)y >= h) throw new ArgumentOutOfRangeException(nameof(point));
            left = Math.Max(0, x-4); right = Math.Min(w, x+5);
            top = Math.Max(0, y-4); bottom = Math.Min(h, y+5);
        }
        long luma = 0, cb = 0, cr = 0;
        for (int j = top; j < bottom; j++)
        for (int i = left; i < right; i++)
        {
            int uv = (h + j/2)*stride + (i & ~1);
            luma += frame[j*stride+i]; cb += frame[uv]; cr += frame[uv+1];
        }
        double count = (right-left)*(bottom-top);
        return new(luma/count, cb/count, cr/count);
    }

    internal static void Validate(byte[] frame, int w, int h, int stride)
    {
        if (w <= 0 || h <= 0 || stride < w || ((w | h) & 1) != 0 || (long)stride*h > frame.Length*2L/3)
            throw new ArgumentException("Invalid NV12 frame");
    }

    private static int Offset(double delta) => (int)Math.Clamp(Math.Round(delta), -112, 112);
    public ColorProfile Balance(ColorProfile profile) => profile with
        { BlueOffset = Offset(128-Cb), RedOffset = Offset(128-Cr) };
    public ColorProfile Match(StudioSample reference) => new(
        Brightness: (int)Math.Clamp(Math.Round((reference.Y-Y)*100/219), -100, 100),
        BlueOffset: Offset(reference.Cb-Cb), RedOffset: Offset(reference.Cr-Cr));
}

public enum StudioScope { Off, Rgb, Waveform, Vectorscope }

public static class StudioScopes
{
    // 256 square BGR32 raster; input is graded, before any preview overlays.
    public static int[] Render(StudioScope mode, byte[] frame, int w, int h, int stride)
    {
        StudioSample.Validate(frame,w,h,stride);
        var pixels = new int[256*256];
        var bins = new int[768];
        int step = Math.Max(1, w/480);
        for (int y = 0; y < h; y += step)
        for (int x = 0; x < w; x += step)
        {
            int uv = (h+y/2)*stride + (x & ~1);
            int cb = frame[uv], cr = frame[uv+1], luma = frame[y*stride+x];
            if (mode == StudioScope.Rgb)
            {
                double level = (luma-16)/219d, u = (cb-128)/224d, v = (cr-128)/224d;
                static int Bin(double value) => (int)Math.Clamp(Math.Round(value*255),0,255);
                bins[Bin(level+1.8556*u)]++;
                bins[256+Bin(level-.187324*u-.468124*v)]++;
                bins[512+Bin(level+1.5748*v)]++;
            }
            else
            {
                int index = mode == StudioScope.Waveform ? (255-luma)*256 + x*256/w : (255-cr)*256 + cb;
                pixels[index] = Math.Min(255, (pixels[index]&255)+55)*0x010101;
            }
        }
        if (mode == StudioScope.Rgb)
        {
            double scale = 255/Math.Log(1+bins.Max());
            for (int i = 0; i < bins.Length; i++)
            for (int row = 0, n = (int)Math.Round(scale*Math.Log(1+bins[i])); row < n; row++)
                pixels[(255-row)*256+i%256] |= 255 << (8*(i/256));
        }
        if (mode == StudioScope.Vectorscope)
            for (int i = 0; i < 256; i++) { pixels[127*256+i] |= 0x203040; pixels[i*256+128] |= 0x203040; }
        if (mode == StudioScope.Waveform)
            foreach (int level in new[] {16, 71, 126, 180, 235})
                for (int x = 0; x < 256; x++) pixels[(255-level)*256+x] |= 0x203040;
        return pixels;
    }
}

public sealed record StudioLookFile(int Version, ColorProfile Profile)
{
    public static (ColorProfile Profile, ColorCube? Cube) Read(Stream input)
    {
        if (input.Length > 6L*ColorProfile.MaxCubeLength+4096) throw new InvalidDataException("Look too large");
        var look = JsonSerializer.Deserialize<StudioLookFile>(input);
        if (look is not { Version: 1, Profile: { } profile } || profile.Name?.Length > 512)
            throw new InvalidDataException("Invalid LunaBridge look");
        var cube = profile.ParseCube();
        _ = profile.Build(cube);
        return (profile, cube);
    }
}
