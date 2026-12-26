using LunaBridge.Core.Video;
using System.Text.Json;

namespace LunaBridge.Core.Tests;

public class StudioLooksTests
{
    [Fact]
    public void SixDistinctLooksAndNeutralBypass()
    {
        var results = new HashSet<string>();
        foreach (var look in StudioLook.All)
        {
            var profile = new ColorProfile(Cube: look.CreateCube());
            byte[] frame = [100,140,120,160,91,178];
            var zero = (profile with { Intensity = 0 }).Build();
            Assert.False(zero.Enabled);
            profile.Build().Apply(frame, 2, 2);
            results.Add(Convert.ToHexString(frame));
        }
        Assert.Equal(6, results.Count);
    }

    [Fact]
    public void HalfNoirPreservesHalfTheChroma()
    {
        var profile = new ColorProfile(Cube: StudioLook.All.Last().CreateCube(), Intensity: 50);
        byte[] frame = [100,140,120,160,90,178];
        profile.Build().Apply(frame, 2, 2);
        Assert.Equal(109, frame[4]);
        Assert.Equal(153, frame[5]);
        Assert.Equal(100, JsonSerializer.Deserialize<ColorProfile>("{}")!.Intensity);
        Assert.Throws<FormatException>(() => (profile with { Intensity = 101 }).Build());
    }
}
