using LunaBridge.Core.Video;

namespace LunaBridge.Core.Tests;

public class PreviewMonitorTests
{
    [Theory]
    [InlineData(224, 0)]
    [InlineData(225, 20)]
    public void ZebraUsesLimitedRangeAndStripes(int y, int expected)
    {
        var dst = new byte[64];
        PreviewMonitor.Draw(Enumerable.Repeat((byte)y, 16).ToArray(), 16, 1, 16, dst, MonitorTools.Zebra);
        Assert.Equal(expected, dst[0]);
        Assert.Equal(0, dst[32]);
    }

    [Fact]
    public void PeakingFindsEdgeButNotFlatAreas()
    {
        byte[] src = [30,30,30,200,200, 30,30,30,200,200, 30,30,30,200,200];
        var dst = new byte[60];
        PreviewMonitor.Draw(src, 5, 3, 5, dst, MonitorTools.Peaking);
        Assert.Equal(0, dst[6 * 4 + 1]);
        Assert.Equal(255, dst[7 * 4 + 1]);
    }

    [Fact]
    public void HistogramIgnoresStridePadding()
    {
        var src = new byte[160 * 80];
        for (int y = 0; y < 80; y++) src.AsSpan(y * 160, 144).Fill(100);
        var dst = new byte[144 * 80 * 4];
        PreviewMonitor.Draw(src, 144, 80, 160, dst, MonitorTools.Histogram);
        Assert.Equal(255, dst[(71 * 144 + 58) * 4]);
        Assert.Equal(32, dst[(71 * 144 + 8) * 4]);
    }

    [Theory]
    [InlineData(1280,720)]
    [InlineData(1920,1080)]
    [InlineData(720,1280)]
    public void OnlyPreviewChanges(int w, int h)
    {
        var src = new byte[w * h * 3 / 2];
        var dst = new byte[w * h * 4];
        PreviewMonitor.Draw(src, w, h, w, dst, MonitorTools.None);
        Assert.True(dst.AsSpan().IndexOfAnyExcept((byte)0) < 0);
        PreviewMonitor.Draw(src, w, h, w, dst, MonitorTools.Thirds | MonitorTools.Portrait | MonitorTools.Histogram);
        Assert.NotEqual(0, dst[(h / 3 * w + 1) * 4]);
        Assert.NotEqual(0, dst[(h / 2 * w + (w - h * 9 / 16) / 2) * 4]);
        Assert.True(src.AsSpan().IndexOfAnyExcept((byte)0) < 0);
    }
}
