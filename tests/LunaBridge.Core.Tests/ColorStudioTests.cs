using LunaBridge.Core.Video;
using LunaBridge.Core.Ipc;

namespace LunaBridge.Core.Tests;

public class ColorStudioTests
{
    [Fact]
    public void CompareAndResetBlockApplyButNeverPreventDisabling()
    {
        var look = new ColorProfile(10).Build();
        var neutral = new ColorProfile().Build();
        Assert.True(ColorProfile.CanToggleOutput(false, false, false, look));
        Assert.False(ColorProfile.CanToggleOutput(false, false, true, look));
        Assert.False(ColorProfile.CanToggleOutput(false, false, false, neutral));
        Assert.False(ColorProfile.CanToggleOutput(false, false, false, null));
        Assert.False(ColorProfile.CanToggleOutput(null, false, false, look));
        Assert.False(ColorProfile.CanToggleOutput(false, true, false, look));
        Assert.False(ColorProfile.CanToggleOutput(true, true, false, null));
        Assert.True(ColorProfile.CanToggleOutput(true, false, true, null));
    }

    [Fact]
    public void NeutralProfileDoesNotLockOutput()
    {
        var output = new ColorOutput(new ColorCorrection("0.1,1,1"));
        Assert.True(output.Set(new ColorProfile()).Ok);
        Assert.False(output.Active);
    }

    [Fact]
    public void OutputGradesTheSameBaseAsPreview()
    {
        var output = new ColorOutput(new ColorCorrection("0.1,1,1"));
        Assert.True(output.Set(new(10)).Ok);
        byte[] frame = [16,16,16,16,128,128];
        output.Apply(frame,2,2);
        Assert.Equal(60, frame[0]);
    }

    [Fact]
    public void StridePreservesPaddingAndCompareBypasses()
    {
        byte[] frame = [16,16,7,7,16,16,7,7,200,40,7,7];
        var profile = new ColorProfile(100, 100, 0);
        var preview = profile.Build();
        ColorProfile.Preview(preview, true, false)?.Apply(frame, 2, 2, 4);
        ColorProfile.Preview(preview, false, true)?.Apply(frame, 2, 2, 4);
        Assert.Equal(16, frame[0]);
        ColorProfile.Preview(preview, false, false)!.Apply(frame, 2, 2, 4);
        Assert.Equal(new byte[]{235,235,7,7,235,235,7,7,128,128,7,7}, frame);
        Assert.Throws<ArgumentException>(() => preview.Apply(frame, 2, 2, 5));
    }

    [Fact]
    public async Task PipeAppliesCubeAtomicallyAndRestoresStartupFilter()
    {
        var startup = new ColorCorrection("0.1,1,1");
        var output = new ColorOutput(startup);
        using var cancel = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        var name = "color-" + Guid.NewGuid().ToString("N");
        var server = new LunaControlServer(name, r => Task.FromResult(output.Set(r.Color)));
        var run = server.RunAsync(cancel.Token);
        await using var client = new LunaControlClient(name);
        try
        {
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(3)));
            async Task<bool> Send(ColorProfile? p) => (await client.SendAsync(new LunaRequest(ColorOutput.Command, Color:p), cancel.Token))?.Ok == true;
            Assert.False(output.Active);
            Assert.True(await Send(new(Cube:"LUT_3D_SIZE 2\n" + string.Concat(Enumerable.Repeat("1 1 1\n",8)))));
            Assert.True(output.Active);
            Assert.False(await Send(new(Cube:"not a cube")));
            Assert.False(await Send(new(101)));
            byte[] frame = [16,16,16,16,128,128];
            output.Apply(frame,2,2);
            Assert.Equal(235, frame[0]);
            Assert.True(await Send(null));
            frame[0] = 16;
            output.Apply(frame,2,2);
            Assert.Equal(38, frame[0]);
            Assert.False(output.Active);
        }
        finally { cancel.Cancel(); try { await run; } catch (OperationCanceledException) { } }
    }
}
