namespace LunaBridge.Core.Diagnostics;

public enum VideoLink { Offline, Checking, Live, Stalled }

/// <summary>One instance per camera. Age measures observed progress, not camera timestamps.</summary>
public sealed class ConnectionWatch
{
    private long? _frames;
    private long _since;
    public long? ProgressAgeMs { get; private set; }

    public VideoLink Observe(bool connected, long frames, long monotonicMs)
    {
        if (!connected || _frames is null || frames < _frames)
        {
            _frames = connected ? frames : null;
            _since = monotonicMs;
            ProgressAgeMs = null;
            return connected ? VideoLink.Checking : VideoLink.Offline;
        }
        if (frames > _frames)
        {
            _frames = frames;
            _since = monotonicMs;
            ProgressAgeMs = 0;
        }
        long elapsed = monotonicMs - _since;
        if (ProgressAgeMs.HasValue) ProgressAgeMs = elapsed;
        if (elapsed >= 5000) return VideoLink.Stalled;
        return ProgressAgeMs.HasValue ? VideoLink.Live : VideoLink.Checking;
    }

    public static bool MatchesBinding(string? expectedId, string? expectedSsid, string? id, string? ssid)
        => Guid.TryParse(expectedId, out var expected) && expected != Guid.Empty
           && Guid.TryParse(id, out var actual) && actual == expected
           && !string.IsNullOrWhiteSpace(expectedSsid) && expectedSsid == ssid;
}
