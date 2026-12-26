using LunaBridge.Core.Ipc;

namespace LunaBridge.Core.Video;

// Percentages and embedded LUT data only: never ask the service to open a user path.
public sealed record ColorProfile(int Brightness = 0, int Contrast = 100, int Saturation = 100,
    string? Cube = null, string? Name = null, int Intensity = 100, int BlueOffset = 0, int RedOffset = 0)
{
    public const int MaxCubeLength = 16 * 1024 * 1024;
    public ColorCube? ParseCube()
    {
        if (Cube is null) return null;
        if (Cube.Length > MaxCubeLength) throw new FormatException("LUT > 16 MiB");
        return ColorCube.Read(new StringReader(Cube));
    }

    public ColorCorrection Build() => Build(ParseCube());
    public ColorCorrection Build(ColorCube? parsed) => new(FormattableString.Invariant(
        $"{Brightness/100m},{Contrast/100m},{Saturation/100m}"), parsed, Intensity, BlueOffset, RedOffset);

    public static ColorCorrection? Preview(ColorCorrection correction, bool compare, bool outputActive)
        => compare || outputActive || !correction.Enabled ? null : correction;

    public static bool CanToggleOutput(bool? active, bool busy, bool compare, ColorCorrection? preview)
        => !busy && (active == true || (active == false && !compare && preview?.Enabled == true));
}

public sealed class ColorOutput(ColorCorrection startup)
{
    public const string Command = "studio-color";
    private volatile ColorCorrection? _override;
    public bool Active => _override != null;

    public void Apply(byte[] frame, int width, int height)
    {
        var grade = _override;
        if (startup.Enabled) startup.Apply(frame, width, height);
        grade?.Apply(frame, width, height);
    }

    public LunaResponse Set(ColorProfile? profile)
    {
        try
        {
            var grade = profile?.Build();
            _override = grade?.Enabled == true ? grade : null;
            return new(true);
        }
        catch (FormatException ex) { return new(false, ex.Message); }
    }
}
