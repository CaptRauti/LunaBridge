using System.Numerics;

namespace LunaBridge.Core.Video;

public sealed record StudioLook(string Name, float Saturation, float Contrast, float Lift, Vector3 Shadows, Vector3 Lights)
{
    public static IReadOnlyList<StudioLook> All { get; } = Array.AsReadOnly<StudioLook>([
        new("Studio Natural", 1.03f, .12f, .018f, default, default),
        new("Warm Portrait", .93f, .05f, .035f, new(.018f,0,-.015f), new(.048f,.009f,-.044f)),
        new("Product Pop", 1.19f, .24f, 0, default, default),
        new("Teal Amber", .88f, .28f, 0, new(-.10f,.037f,.075f), new(.12f,.018f,-.10f)),
        new("Soft Light", .90f, -.14f, .065f, default, default),
        new("Noir", 0, .5f, -.015f, default, default)
    ]);

    public string CreateCube()
    {
        using var writer = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
        writer.WriteLine($"TITLE \"{Name}\"\nLUT_3D_SIZE 17");
        for (int b = 0; b <= 16; b++)
        for (int g = 0; g <= 16; g++)
        for (int r = 0; r <= 16; r++)
        {
            var rgb = new Vector3(r, g, b) / 16;
            float y = Vector3.Dot(rgb, new(.2126f, .7152f, .0722f));
            var adjustment = new Vector3(Lift + Contrast * (y - .5f)) + Vector3.Lerp(Shadows, Lights, y);
            var result = Vector3.Lerp(new Vector3(y), rgb, Saturation) + 4 * y * (1 - y) * adjustment;
            var v = Vector3.Clamp(result, Vector3.Zero, Vector3.One);
            writer.WriteLine("{0:F6} {1:F6} {2:F6}", v.X, v.Y, v.Z);
        }
        return writer.ToString();
    }
}
