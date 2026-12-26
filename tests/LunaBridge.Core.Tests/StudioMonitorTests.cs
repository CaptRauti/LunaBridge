using LunaBridge.Core.Video;

namespace LunaBridge.Core.Tests;

public class StudioMonitorTests
{
    [Fact]
    public void CameraProfilesAreIndependentAndFailClosed()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var a = Path.Combine(dir.FullName, "a.json");
            var b = Path.Combine(dir.FullName, "b.json");
            var profile = new StudioMonitorSettings(MonitorTools.Peaking, 80, PeakColor.Red, 2, 4);
            profile.Save(a);
            Assert.Equal(profile, StudioMonitorSettings.Load(a));
            Assert.Equal(MonitorTools.None, StudioMonitorSettings.Load(b).Tools);
            File.WriteAllText(b, "{\"Loupe\":-1}");
            Assert.Equal(new StudioMonitorSettings(), StudioMonitorSettings.Load(b));
            File.WriteAllText(b, "{");
            Assert.Equal(new StudioMonitorSettings(), StudioMonitorSettings.Load(b));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void AdjustableZebraAndPeaking()
    {
        byte[] source = [150,150,150,150,150,200,150,150,150];
        var dst = new byte[36];
        var settings = new StudioMonitorSettings(MonitorTools.Peaking, 80, PeakColor.Red);
        PreviewMonitor.Draw(source,3,3,3,dst,settings);
        Assert.Equal(0, dst[18]);
        source[4] = 150;
        PreviewMonitor.Draw(source,3,3,3,dst,settings with { Sensitivity = 2 });
        Assert.Equal(255, dst[18]);
        Assert.Equal(0, dst[17]);
        PreviewMonitor.Draw(source,3,3,3,dst,settings with { Tools = MonitorTools.Zebra });
        Assert.Equal(20, dst[20]);
    }

    [Theory]
    [InlineData(0,0)]
    [InlineData(1,1)]
    public void LoupeClampsAtEdgesAndDoesNotTouchSource(double x, double y)
    {
        var src = new byte[100*100];
        var dst = Enumerable.Range(0,10000).SelectMany(i => BitConverter.GetBytes(i)).ToArray();
        var before = dst.ToArray();
        PreviewMonitor.Draw(src,100,100,100,dst,new StudioMonitorSettings(Loupe: 4),x,y);
        Assert.NotEqual(before,dst);
        Assert.True(src.All(v => v == 0));
        int start = x == 0 ? 101 : 5353;
        int expected = x == 0 ? 0 : 8888;
        Assert.Equal(expected, BitConverter.ToInt32(dst,start*4));
        Assert.Equal(expected, BitConverter.ToInt32(dst,start*4+4));
    }
}
