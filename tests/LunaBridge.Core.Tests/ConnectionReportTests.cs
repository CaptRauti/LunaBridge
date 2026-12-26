using System.Text.Json;
using LunaBridge.Core.Diagnostics;

namespace LunaBridge.Core.Tests;

public class ConnectionReportTests
{
    [Fact]
    public void MissingEvidenceIsNotAMismatch()
    {
        var id = Guid.NewGuid().ToString();
        Assert.Null(ConnectionReport.CompareBinding(id, "private", id, null));
        Assert.Null(ConnectionReport.CompareBinding(null, "private", id, "private"));
        Assert.False(ConnectionReport.CompareBinding(id, "private", id, "Private"));
        Assert.False(ConnectionReport.CompareBinding(id, null, Guid.NewGuid().ToString(), null));
        Assert.True(ConnectionReport.CompareBinding(id, "private", id.ToUpperInvariant(), "private"));
    }

    [Fact]
    public void ExportOnlyContainsKnownMetricsAndFixedState()
    {
        var report = new ConnectionReport(false, VideoLink.Offline, null, null, null, null, null, null, null, null, null);
        using var json = JsonDocument.Parse(report.AnonymousJson());
        var root = json.RootElement;
        Assert.Equal(new[] { "Schema", "ControlConnected", "Video", "Frames", "ProgressAgeMs", "Width", "Height",
            "NominalFps", "Recording", "WirelessAdapterFound", "SsidObserved", "BindingMatches" },
            root.EnumerateObject().Select(p => p.Name));
        Assert.Equal("Offline", root.GetProperty("Video").GetString());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("Frames").ValueKind);
        Assert.False(root.GetProperty("ControlConnected").GetBoolean());
    }
}
