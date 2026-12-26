using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

public class Mixer720Tests
{
    private static readonly MixerFrame A = new([50,51,0,0,52,53,0,0,80,170,0,0], 2, 2, 4);
    private static readonly MixerFrame B = new([90,90,90,90,130,110], 2, 2, 2);
    private readonly byte[] dst = new byte[Mixer720.Bytes];

    [Theory]
    [InlineData(MixerLayout.A, 50, 53)]
    [InlineData(MixerLayout.B, 90, 90)]
    [InlineData(MixerLayout.Pip, 50, 90)]
    [InlineData(MixerLayout.ReversePip, 90, 53)]
    public void CutsAndInset(MixerLayout layout, int corner, int inset)
    {
        Mixer720.Render(dst, A, B, layout);
        Assert.Equal(corner, dst[0]);
        Assert.Equal(inset, dst[695 * 1280 + 1255]);
        Assert.Equal(corner == 50 ? 53 : 90, dst[Mixer720.Pixels - 1]);
    }

    [Fact]
    public void SplitPreservesUvPairsAndBlackBars()
    {
        Mixer720.Render(dst, A, B, MixerLayout.Split);
        Assert.Equal(16, dst[0]);
        Assert.Equal(128, dst[Mixer720.Pixels]);
        int edge = Mixer720.Pixels + 90 * 1280 + 640;
        Assert.Equal(new byte[] {80,170,130,110}, dst[(edge-2)..(edge+2)]);
        Assert.Equal(53, dst[539 * 1280 + 639]);
        Assert.Equal(90, dst[539 * 1280 + 640]);
    }

    [Fact]
    public void MissingSourceClearsPreviousFrameAndMissingInsetDisappears()
    {
        Mixer720.Render(dst, A, null, MixerLayout.Pip);
        Assert.Equal(53, dst[695 * 1280 + 1255]);
        Mixer720.Render(dst, null, B, MixerLayout.A);
        Assert.Equal(16, dst[695 * 1280 + 1255]);
        Assert.Equal(128, dst[^1]);
    }

    [Fact]
    public void RejectsTruncatedFrame() => Assert.Throws<ArgumentException>(() =>
        Mixer720.Render(dst, A with { Data = new byte[11] }, B, MixerLayout.Split));
}
