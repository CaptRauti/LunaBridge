using LunaBridge.Core.Video;

namespace LunaBridge.Core.Tests;

public class LookThumbnailTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void CandidateReplacesCurrentLookOnIndependentPaddedOriginal(int strength)
    {
        byte[] source = [120,120,0,0,120,120,0,0,90,178,0,0];
        var sample = LookThumbnail.Capture(source, 2, 2, 4, false);
        var profile = new ColorProfile(Cube: StudioLook.All.First().CreateCube(), Intensity: strength);
        profile.Build().Apply(source, 2, 2, 4);
        var noir = new ColorProfile(Cube: StudioLook.All.Last().CreateCube()).ParseCube()!;
        byte[] expected = [120,120,120,120,90,178];
        new ColorCorrection(lut: noir, intensity: strength).Apply(expected, 2, 2);
        byte[] bgra = new byte[16];
        Nv12.ToBgra32(expected, 2, 2, 2, bgra);
        sample.Render(profile, profile.ParseCube()!);
        var actual = sample.Render(profile, noir);
        Assert.Equal(bgra, actual[..16]);
        Assert.Equal(bgra, actual[^16..]);
    }

    [Fact]
    public void ServiceGradeUsesSameChartAsMissingFrame()
    {
        var cube = new ColorProfile(Cube: StudioLook.All.First().CreateCube()).ParseCube()!;
        var chart = LookThumbnail.Capture([], 0, 0, 0, false);
        var active = LookThumbnail.Capture([100,100,100,100,128,128], 2, 2, 2, true);
        Assert.Equal(chart.Render(new(), cube), active.Render(new(), cube));
    }
}
