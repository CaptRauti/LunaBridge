namespace LunaBridge.Core.Replay;

/// <summary>
/// One instant-replay clip: the access units to write, plus what the operator has to know about it.
/// </summary>
/// <param name="AccessUnits">The encoded access units in capture order.</param>
/// <param name="StartTimestampMs">Camera timestamp of the first unit.</param>
/// <param name="EndTimestampMs">Camera timestamp of the last unit.</param>
/// <param name="LeadingUnitsDropped">
/// How many held access units were skipped to start at a keyframe. Non-zero is normal and is what
/// makes the file play from its first frame.
/// </param>
/// <param name="StartsAtKeyFrame">
/// False when the buffer held no random access point at all: the file is still written, but its first
/// frames are undecodable. Reported instead of hidden — a clip that starts with garbage should be a
/// fact in the log, not a surprise in the editor.
/// </param>
public sealed record ReplayClip(
    IReadOnlyList<byte[]> AccessUnits,
    long StartTimestampMs,
    long EndTimestampMs,
    int LeadingUnitsDropped = 0,
    bool StartsAtKeyFrame = true)
{
    /// <summary>Nothing held — nothing to write.</summary>
    public static readonly ReplayClip Empty = new(Array.Empty<byte[]>(), 0, 0, 0, false);

    /// <summary>The clip exists (a writer should not be started for <see cref="Empty"/>).</summary>
    public bool IsEmpty => AccessUnits.Count == 0;

    /// <summary>Length in seconds, from the camera's own timestamps.</summary>
    public double Seconds => AccessUnits.Count == 0
        ? 0
        : (EndTimestampMs - StartTimestampMs) / 1000.0;

    /// <summary>Bytes of encoded video in the clip.</summary>
    public long Bytes
    {
        get
        {
            long total = 0;
            foreach (var unit in AccessUnits) total += unit.Length;
            return total;
        }
    }

    /// <summary>One line for the log and the UI, e.g. <c>28.4 s / 41.2 MB, 1204 access units</c>.</summary>
    public string Describe() =>
        $"{Seconds:0.0} s / {Bytes / 1024.0 / 1024.0:0.0} MB, {AccessUnits.Count} access units" +
        (StartsAtKeyFrame ? "" : " — WARNING: no keyframe in the buffer, the clip does not start decodable");
}
