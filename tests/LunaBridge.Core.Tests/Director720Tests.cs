using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

public class Director720Tests
{
    private static readonly MixerFrame A = new([40,40,40,40,80,170], 2,2,2);
    private static readonly MixerFrame B = new([90,90,90,90,130,110], 2,2,2);
    private readonly Director720 mix = new();

    [Fact]
    public void FadeLocksTargetAndSwapsBuses()
    {
        Assert.True(mix.Command("fade 1000", 50));
        Assert.False(mix.Command("preview Split", 100));
        mix.Render(A, B, 550);
        Assert.Equal(65, mix.Live[0]); Assert.Equal(90, mix.Next[0]);
        Assert.Equal(105, mix.Live[^2]); Assert.Equal(140, mix.Live[^1]);
        mix.Render(A, B, 1050);
        Assert.False(mix.Fading); Assert.Equal(90, mix.Live[0]); Assert.Equal(40, mix.Next[0]);
    }

    [Fact]
    public void PositionIsStagedAndChromaAligned()
    {
        Assert.True(mix.Command("preview Pip", 0));
        Assert.True(mix.Command("position 0 0", 0));
        Assert.False(mix.Command("position 1 4", 0)); Assert.False(mix.Command("position 960 542", 0));
        mix.Render(A, B, 0);
        Assert.Equal(40, mix.Live[0]); Assert.Equal(90, mix.Next[0]);
        mix.Command("cut", 1); mix.Render(A, B, 1);
        Assert.Equal(90, mix.Live[319]); Assert.Equal(40, mix.Live[320]);
        Assert.Equal(130, mix.Live[Mixer720.Pixels]);
    }

    [Fact]
    public void FailoverAndRecoveryPreserveSelection()
    {
        mix.Render(null, B, 0); Assert.Equal(90, mix.Live[0]);
        mix.Render(null, null, 1); Assert.Equal(16, mix.Live[0]);
        mix.Render(A, B, 2); Assert.Equal(40, mix.Live[0]);
        mix.Command("auto off", 3); mix.Render(null, B, 3); Assert.Equal(16, mix.Live[0]);
    }

    [Fact]
    public void OfflineInputDoesNotHidePreviewOrLeakIntoProtectedFade()
    {
        mix.Command("preview Split", 0);
        mix.Command("fade 1000", 0);
        mix.Render(null, B, 500);
        Assert.Equal(16, mix.Next[0]);
        Assert.Equal(90, mix.Next[180 * 1280 + 640]);
        Assert.Equal(90, mix.Live[0]);
        mix.Render(null, B, 1000);
        Assert.Equal(MixerLayout.B, mix.EffectiveProgram);
        Assert.Equal(16, mix.Next[0]);
        mix.Command("preview Pip", 1001);
        mix.Command("position 24 24", 1001);
        mix.Render(null, B, 1002);
        Assert.Equal(90, mix.Next[24 * 1280 + 24]);
        Assert.Equal(16, mix.Next[516 * 1280 + 936]);
        mix.Render(A, B, 1003);
        Assert.Equal(MixerLayout.Split, mix.EffectiveProgram);
    }

    [Fact]
    public async Task ProgramRingWorksWithoutNdi()
    {
        string name = @"Local\DirectorTest" + Guid.NewGuid().ToString("N");
        using var a = FrameRing.Create(name + "A", 2,2,2);
        using var b = FrameRing.Create(name + "B", 2,2,2);
        a.WriteFrame(A.Data, 1); b.WriteFrame(B.Data, 1);
        var host = new DirectorHost(MixerLayout.A, name + "A", name + "B", false, name);
        using var stop = new CancellationTokenSource(5000);
        var data = new byte[Mixer720.Bytes];
        int count = 0;
        host.Frame += (_, _, _) =>
        {
            using var reader = FrameRing.Open(name);
            Assert.True(reader.TryReadLatest(data, out _, out _));
            Assert.Equal(++count == 1 ? 40 : 90, data[0]);
            if (count == 1) host.Execute("cut"); else stop.Cancel();
        };
        await Task.Run(() => host.Run(stop.Token));
        Assert.Equal(2, count);
    }
}
