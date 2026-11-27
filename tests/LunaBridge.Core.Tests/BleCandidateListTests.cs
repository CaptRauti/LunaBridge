using LunaBridge.Core.Pairing;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The scan has to cope with the Luna family sharing the BE80 service: the nearest
/// device wins, and a family member that proved not to be the camera is dropped
/// instead of being picked again on the next attempt.
/// </summary>
public sealed class BleCandidateListTests
{
    private const ulong Camera = 0x62D7D947D84E;
    private const ulong Screen = 0x51C6C836C73D;

    [Fact]
    public void StrongestCandidateWins()
    {
        var list = new BleCandidateList();
        list.Add(Screen, "88VF3G", -70);
        list.Add(Camera, "9SVKRS", -45);
        list.Add(0x112233445566, "Luna-Other", -60);

        var best = list.Strongest();

        Assert.NotNull(best);
        Assert.Equal(Camera, best.Value.Address);
        Assert.Equal("9SVKRS", best.Value.Name);
    }

    [Fact]
    public void SkippedCandidateIsNotPickedAgain()
    {
        var list = new BleCandidateList();
        list.Add(Screen, "88VF3G", -45);
        list.Add(Camera, "9SVKRS", -60);

        Assert.Equal(Screen, list.Strongest()!.Value.Address);

        list.Skip(Screen);

        Assert.Equal(Camera, list.Strongest()!.Value.Address);
        Assert.Equal(1, list.SkippedCount);
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void StrongestReturnsNullWhenEveryCandidateWasSkipped()
    {
        var list = new BleCandidateList();
        list.Add(Screen, "88VF3G", -45);
        list.Add(Camera, "9SVKRS", -60);

        list.Skip(Screen);
        list.Skip(Camera);

        Assert.Null(list.Strongest());
    }

    [Fact]
    public void SkippingANameAlsoDropsTheSameDeviceUnderANewAddress()
    {
        // A rotating Bluetooth address brings the device back under a new
        // address; the name is the stable identifier.
        var list = new BleCandidateList();
        list.Add(Screen, "88VF3G", -45);
        list.Skip(Screen);
        list.SkipName("88VF3G");

        list.Add(0x0BADF00D, "88VF3G", -40);

        Assert.Null(list.Strongest());
        Assert.Equal(2, list.Count);
        Assert.Equal(["88VF3G"], list.Names);
    }

    [Fact]
    public void NamesAreDistinctAndIgnoreNamelessSightings()
    {
        var list = new BleCandidateList();
        list.Add(Screen, "88VF3G", -45);
        list.Add(0x0BADF00D, "88VF3G", -50);
        list.Add(Camera, string.Empty, -60);
        list.Add(Camera, "9SVKRS", -55);

        Assert.Equal(["88VF3G", "9SVKRS"], list.Names);
    }

    [Fact]
    public void RepeatedSightingsKeepTheStrongestSignalAndTheName()
    {
        var list = new BleCandidateList();

        Assert.True(list.Add(Camera, string.Empty, -80));

        // A second advertisement carries the name and a better signal.
        Assert.False(list.Add(Camera, "9SVKRS", -45));

        // A weaker sighting must not make the device look farther away.
        Assert.False(list.Add(Camera, string.Empty, -70));

        var best = list.Strongest();
        Assert.NotNull(best);
        Assert.Equal(-45, best.Value.Rssi);
        Assert.Equal("9SVKRS", best.Value.Name);
        Assert.Equal(1, list.Count);
    }
}
