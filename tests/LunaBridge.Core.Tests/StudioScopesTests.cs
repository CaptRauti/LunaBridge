using System.Text.Json;
using LunaBridge.Core.Video;

namespace LunaBridge.Core.Tests;

public class StudioScopesTests
{
    private static byte[] Frame() => [100,100,0,0,100,100,0,0,140,110,0,0];

    [Fact]
    public void PatchNeutralizesPaddedFrameThroughService()
    {
        var data = Frame();
        var profile = StudioSample.Measure(data,2,2,4,(1,1)).Balance(new());
        var service = new ColorOutput(new());
        Assert.True(service.Set(profile).Ok);
        byte[] packed = [100,100,100,100,140,110];
        service.Apply(packed,2,2);
        Assert.Equal(new byte[] {100,100,100,100,128,128}, packed);
        Assert.False(service.Set(new ColorProfile(BlueOffset: 113)).Ok);
    }

    [Fact]
    public void MatchShiftsLumaAndBothChromaComponents()
    {
        var data = Frame();
        var target = new StudioSample(122,130,135);
        StudioSample.Measure(data,2,2,4).Match(target).Build().Apply(data,2,2,4);
        Assert.Equal(target, StudioSample.Measure(data,2,2,4));
        Assert.Equal(0,data[10]);
    }

    [Fact]
    public void ScopesIgnorePaddingAndNeverChangeVideo()
    {
        var data = Frame();
        var wave = StudioScopes.Render(StudioScope.Waveform,data,2,2,4);
        Assert.NotEqual(0,wave[155*256+128]);
        Assert.Equal(0,wave[255*256]);
        var vector = StudioScopes.Render(StudioScope.Vectorscope,data,2,2,4);
        Assert.NotEqual(0,vector[145*256+140]);
        Assert.Equal(Frame(),data);
        var rgb = StudioScopes.Render(StudioScope.Rgb,[16,235,16,235,128,128],2,2,2);
        Assert.Equal(0xffffff,rgb[255*256]);
        Assert.Equal(0xffffff,rgb[^1]);
        Assert.Equal(0,rgb[^2]);
    }

    [Fact]
    public void PortableLookRoundTripsAndInvalidValuesAreRejected()
    {
        var profile = new ColorProfile(7,120,90,StudioLook.All.First().CreateCube(),"Custom",65,12,-7);
        MemoryStream FileFor(ColorProfile p) => new(JsonSerializer.SerializeToUtf8Bytes(new StudioLookFile(1,p)));
        var result = StudioLookFile.Read(FileFor(profile));
        Assert.Equal(profile,result.Profile);
        Assert.NotNull(result.Cube);
        Assert.Throws<FormatException>(() => StudioLookFile.Read(FileFor(profile with { Contrast = -1 })));
        Assert.Throws<InvalidDataException>(() => StudioLookFile.Read(new MemoryStream("{}"u8.ToArray())));
    }
}
