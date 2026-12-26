using System.Globalization;
using System.Numerics;

namespace LunaBridge.Core.Video;

/// <summary>In-place BT.709 limited-range processing of packed NV12, after scale/pad.</summary>
public sealed class ColorCorrection
{
    private readonly float _brightness, _contrast, _saturation;
    private readonly ColorCube? _lut;
    private readonly float _mix;
    private readonly int _blue, _red;
    public bool Enabled => _brightness != 0 || _contrast != 1 || _saturation != 1 || _lut != null || _blue != 0 || _red != 0;

    public ColorCorrection(string settings = "0,1,1", ColorCube? lut = null, int intensity = 100, int blueOffset = 0, int redOffset = 0)
    {
        if (blueOffset is < -112 or > 112 || redOffset is < -112 or > 112)
            throw new FormatException("Chroma offset: -112..112");
        (_blue, _red) = (blueOffset, redOffset);
        var parts = settings.Split(',');
        const string usage = "--color expects brightness,contrast,saturation (-1..1,0..2,0..2; decimal point)";
        if (parts.Length != 3) throw new FormatException(usage);
        float Parse(int i, float min, float max) => float.TryParse(parts[i], NumberStyles.Float,
            CultureInfo.InvariantCulture, out var value) && value >= min && value <= max
            ? value : throw new FormatException(usage);
        _brightness = Parse(0, -1, 1);
        _contrast = Parse(1, 0, 2);
        _saturation = Parse(2, 0, 2);
        if (intensity is < 0 or > 100) throw new FormatException("LUT intensity: 0..100");
        _mix = intensity / 100f;
        _lut = intensity == 0 ? null : lut;
    }

    public void Apply(byte[] frame, int width, int height)
        => Apply(frame, width, height, width);

    public void Apply(byte[] frame, int width, int height, int stride)
    {
        if (!Enabled) return;
        if (width <= 0 || height <= 0 || stride < width || ((width | height) & 1) != 0 || (long)stride * height > frame.Length * 2L / 3)
            throw new ArgumentException("Expected even-sized NV12 frame");
        int plane = stride * height;
        // Each worker owns two luma rows and their shared chroma row.
        Parallel.For(0, height / 2, row =>
        {
            int uv = plane + row * stride;
            for (int x = 0; x < width; x += 2, uv += 2)
            {
                int i = row * 2 * stride + x;
                float u = (frame[uv] - 128 + _blue) * (_saturation / 224);
                float v = (frame[uv + 1] - 128 + _red) * (_saturation / 224);
                if (_lut == null)
                {
                    frame[i] = Luma(frame[i]);
                    frame[i+1] = Luma(frame[i+1]);
                    frame[i+stride] = Luma(frame[i+stride]);
                    frame[i+stride+1] = Luma(frame[i+stride+1]);
                }
                else
                {
                    var chroma = new Vector3(1.5748f*v, -0.187324f*u - 0.468124f*v, 1.8556f*u);
                    var sum = Pixel(frame, i, chroma) + Pixel(frame, i+1, chroma)
                        + Pixel(frame, i+stride, chroma) + Pixel(frame, i+stride+1, chroma);
                    u = sum.X * .25f;
                    v = sum.Y * .25f;
                }
                frame[uv] = Encode(128 + 224*u, 240);
                frame[uv+1] = Encode(128 + 224*v, 240);
            }
        });
    }

    private static byte Encode(float value, int max) => (byte)Math.Clamp(MathF.Round(value), 16, max);
    private float Adjust(byte y) => ((y - 16) / 219f - .5f) * _contrast + .5f + _brightness;
    private byte Luma(byte y) => Encode(16 + 219 * Adjust(y), 235);

    private Vector2 Pixel(byte[] frame, int i, Vector3 chroma)
    {
        var input = new Vector3(Adjust(frame[i])) + chroma;
        var rgb = Vector3.Clamp(_lut!.Sample(input), Vector3.Zero, Vector3.One);
        if (_mix < 1) rgb = Vector3.Lerp(input, rgb, _mix);
        float y = Vector3.Dot(rgb, new Vector3(.2126f, .7152f, .0722f));
        frame[i] = Encode(16 + 219*y, 235);
        return new((rgb.Z - y) / 1.8556f, (rgb.X - y) / 1.5748f);
    }
}
