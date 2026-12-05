using System.Text.Json;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Ndi;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The NDI status travels as JSON over the control pipe. The GUI shows the download button when
/// <c>NdiRuntimeMissing</c> is true, so the flag has to survive serialisation - and has to stay
/// false when an older service does not send it at all (otherwise the button would appear for
/// every user of an older service).
/// </summary>
public class NdiStatusFieldTests
{
    [Fact]
    public void RuntimeMissingFlag_SurvivesRoundTrip()
    {
        var status = new LunaStatus(true, 1280, 720, 30, 900, 0, null,
            Ndi: "runtime not found", NdiRuntimeMissing: true);

        var json = JsonSerializer.Serialize(status, LunaControlJson.Options);
        var back = JsonSerializer.Deserialize<LunaStatus>(json, LunaControlJson.Options)!;

        Assert.Equal("runtime not found", back.Ndi);
        Assert.True(back.NdiRuntimeMissing);
    }

    [Fact]
    public void NdiRunning_DoesNotAskForADownload()
    {
        var status = new LunaStatus(true, 1280, 720, 30, 900, 0, null,
            Ndi: "active (waiting for receivers)");

        var json = JsonSerializer.Serialize(status, LunaControlJson.Options);
        var back = JsonSerializer.Deserialize<LunaStatus>(json, LunaControlJson.Options)!;

        Assert.False(back.NdiRuntimeMissing);
    }

    [Fact]
    public void OlderServiceWithoutTheField_ReportsFalse()
    {
        // Exactly what a service built before the download button sends: no NdiRuntimeMissing key.
        const string json = """
        {"Connected":true,"Width":1280,"Height":720,"Fps":30,"Frames":900,"PendingReplies":0,
         "Angle":null,"RingName":"LunaBridgeFrames","Ndi":"runtime not found","Version":"1.0.0"}
        """;

        var status = JsonSerializer.Deserialize<LunaStatus>(json, LunaControlJson.Options)!;

        Assert.Equal("runtime not found", status.Ndi);
        Assert.False(status.NdiRuntimeMissing);
    }

    [Fact]
    public void Tally_SurvivesRoundTrip()
    {
        var status = new LunaStatus(true, 1280, 720, 30, 900, 0, null, NdiTally: "program");

        var json = JsonSerializer.Serialize(status, LunaControlJson.Options);
        var back = JsonSerializer.Deserialize<LunaStatus>(json, LunaControlJson.Options)!;

        Assert.Equal("program", back.NdiTally);
    }

    [Fact]
    public void OlderServiceWithoutTally_LeavesItUnknown()
    {
        // Der Unterschied, auf den es ankommt: ein alter Dienst sagt nichts ueber Tally. Die GUI
        // darf daraus keinen gruenen "niemand greift ab"-Rahmen machen, sondern gar keinen.
        const string json = """
        {"Connected":true,"Width":1280,"Height":720,"Fps":30,"Frames":900,"PendingReplies":0,
         "Angle":null,"Ndi":"active (1 receiver)","Version":"1.0.0"}
        """;

        var status = JsonSerializer.Deserialize<LunaStatus>(json, LunaControlJson.Options)!;

        Assert.Null(status.NdiTally);
        Assert.False(NdiTallyText.TryParse(status.NdiTally, out _));
    }

    [Theory]
    [InlineData("off", NdiTally.Off)]
    [InlineData("preview", NdiTally.Preview)]
    [InlineData("program", NdiTally.Program)]
    [InlineData("Program", NdiTally.Program)]
    [InlineData(" program ", NdiTally.Program)]
    public void TallyWordsAreReadBackTolerantly(string text, NdiTally expected)
    {
        Assert.True(NdiTallyText.TryParse(text, out var tally));
        Assert.Equal(expected, tally);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("on-air")]
    [InlineData("PGM")]
    public void AnUnknownTallyWordIsRefusedInsteadOfGuessed(string? text)
    {
        Assert.False(NdiTallyText.TryParse(text, out var tally));
        Assert.Equal(NdiTally.Off, tally);
    }

    [Fact]
    public void EveryTallyValueHasItsOwnWord()
    {
        // Die Worte sind der Vertrag zwischen Dienst, GUI und /api/status: doppelt vergeben hiesse,
        // zwei verschiedene Lagen gleich anzuzeigen.
        var words = new[] { NdiTally.Off, NdiTally.Preview, NdiTally.Program }
            .Select(NdiTallyText.Describe)
            .ToList();

        Assert.Equal(new[] { "off", "preview", "program" }, words);
        Assert.Equal(words.Count, words.Distinct().Count());
    }
}
