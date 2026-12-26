using System.Text.Json;

namespace LunaBridge.Core.Diagnostics;

/// <summary>Portable diagnostic snapshot. No raw status, log, path or device identifiers.</summary>
public sealed record ConnectionReport(bool ControlConnected, VideoLink Video, long? Frames,
    long? ProgressAgeMs, int? Width, int? Height, int? NominalFps, bool? Recording,
    bool? WirelessAdapterFound, bool? SsidObserved, bool? BindingMatches)
{
    public static bool? CompareBinding(string? savedId, string? savedNetwork, string? observedId, string? observedNetwork)
    {
        if (!Guid.TryParse(savedId, out var saved) || saved == Guid.Empty ||
            !Guid.TryParse(observedId, out var actual) || actual == Guid.Empty) return null;
        if (saved != actual) return false;
        if (string.IsNullOrWhiteSpace(savedNetwork) || string.IsNullOrWhiteSpace(observedNetwork)) return null;
        return savedNetwork == observedNetwork;
    }

    // Explicit allowlist: future additions to the model must not expand the export implicitly.
    public string AnonymousJson() => JsonSerializer.Serialize(new
    {
        Schema = 1, ControlConnected, Video = Video.ToString(), Frames, ProgressAgeMs,
        Width, Height, NominalFps, Recording, WirelessAdapterFound, SsidObserved, BindingMatches
    }, new JsonSerializerOptions { WriteIndented = true });
}
