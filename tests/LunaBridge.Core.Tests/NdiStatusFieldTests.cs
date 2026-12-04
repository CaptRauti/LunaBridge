using System.Text.Json;
using LunaBridge.Core.Ipc;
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
}
