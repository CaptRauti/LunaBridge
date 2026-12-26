using LunaBridge.Core.Diagnostics;

namespace LunaBridge.Core.Tests;

public class ConnectionWatchTests
{
    [Fact]
    public void OnlyProgressProvesLiveAndFrozenCountsExpire()
    {
        var watch = new ConnectionWatch();
        Assert.Equal(VideoLink.Checking, watch.Observe(true, 400, 0));
        Assert.Null(watch.ProgressAgeMs);
        Assert.Equal(VideoLink.Live, watch.Observe(true, 401, 1000));
        Assert.Equal(VideoLink.Live, watch.Observe(true, 401, 5999));
        Assert.Equal(VideoLink.Stalled, watch.Observe(true, 401, 6000));
        Assert.Equal(5000L, watch.ProgressAgeMs);
        Assert.Equal(VideoLink.Live, watch.Observe(true, 405, 7000));
    }

    [Fact]
    public void DisconnectAndCounterResetDiscardEvidence()
    {
        var watch = new ConnectionWatch();
        watch.Observe(true, 1, 0);
        watch.Observe(true, 10, 1000);
        Assert.Equal(VideoLink.Checking, watch.Observe(true, 0, 2000));
        Assert.Equal(VideoLink.Stalled, watch.Observe(true, 0, 7000));
        Assert.Equal(VideoLink.Offline, watch.Observe(false, 20, 8000));
        Assert.Equal(VideoLink.Checking, watch.Observe(true, 21, 9000));
        Assert.Null(watch.ProgressAgeMs);
    }

    [Theory]
    [InlineData(null, "Luna", false)]
    [InlineData("11111111-1111-1111-1111-111111111111", "Luna", false)]
    [InlineData("{22222222-2222-2222-2222-222222222222}", "luna", false)]
    [InlineData("22222222-2222-2222-2222-222222222222", null, false)]
    [InlineData("{22222222-2222-2222-2222-222222222222}", "Luna", true)]
    public void BindingNeedsGuidAndExactSsid(string? id, string? ssid, bool matches)
        => Assert.Equal(matches, ConnectionWatch.MatchesBinding("22222222-2222-2222-2222-222222222222", "Luna", id, ssid));
}
