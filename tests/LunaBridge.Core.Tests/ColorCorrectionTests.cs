using System.Numerics;
using LunaBridge.Core.Video;

namespace LunaBridge.Core.Tests;

public class ColorCorrectionTests
{
    private const string Identity = "TITLE \"Identity\"\nLUT_3D_SIZE 2 # red first\n" +
        "0 0 0\n1 0 0\n0 1 0\n1 1 0\n0 0 1\n1 0 1\n0 1 1\n1 1 1\n";
    private static ColorCube Read(string text) => ColorCube.Read(new StringReader(text));

    [Fact]
    public void DefaultIsByteExactEvenOutsideLegalRange()
    {
        byte[] frame = [0, 255, 16, 235, 0, 255];
        var expected = frame.ToArray();
        var correction = new ColorCorrection();
        Assert.False(correction.Enabled);
        correction.Apply(frame, 2, 2);
        Assert.Equal(expected, frame);
    }

    [Fact]
    public void ContrastBrightnessAndSaturationAffectAllRows()
    {
        byte[] frame = [16, 235, 16, 235, 16, 235, 16, 235, 200, 80, 16, 240];
        new ColorCorrection("0.1,0.5,0").Apply(frame, 2, 4);
        Assert.Equal(new byte[] {93,202,93,202,93,202,93,202,128,128,128,128}, frame);
    }

    [Fact]
    public void DomainInterpolationAndBoundaryClamping()
    {
        var lut = Read("DOMAIN_MIN -1 0 0\nDOMAIN_MAX 1 2 4\n" + Identity);
        Assert.Equal(new Vector3(.5f,.25f,.75f), lut.Sample(new(0,.5f,3)));
        Assert.Equal(new Vector3(1,0,1), lut.Sample(new(2,-1,4)));
    }

    [Fact]
    public void RedHighlightIsAveragedAcrossChromaBlock()
    {
        byte[] frame = [16,16,16,235,128,128];
        var lut = Read(Identity.Replace("1 1 1", "1 0 0"));
        new ColorCorrection(lut: lut).Apply(frame, 2, 2);
        Assert.Equal(new byte[] {16,16,16,63,122,156}, frame);
    }

    [Theory]
    [InlineData("NaN,1,1")]
    [InlineData("0,1")]
    [InlineData("0,2.1,1")]
    [InlineData("0,1,-1")]
    public void RejectsBadSettings(string text) => Assert.Throws<FormatException>(() => new ColorCorrection(text));

    [Theory]
    [InlineData("LUT_1D_SIZE 2\n")]
    [InlineData("LUT_3D_SIZE 66\n")]
    [InlineData("DOMAIN_MAX 1 0 1\n")]
    public void RejectsBadHeader(string header) => Assert.Throws<FormatException>(() => Read(header + Identity));

    [Fact]
    public void RequiresExactlyFiniteTriples()
    {
        Assert.Throws<FormatException>(() => Read(Identity + "0 0 0"));
        Assert.Throws<FormatException>(() => Read(Identity.Replace("1 1 1", "")));
        Assert.Throws<FormatException>(() => Read(Identity.Replace("1 1 1", "NaN 1 1")));
    }
}
