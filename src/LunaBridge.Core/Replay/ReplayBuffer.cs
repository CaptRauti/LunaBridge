namespace LunaBridge.Core.Replay;

/// <summary>
/// Ring of the most recent HEVC access units, held in memory, so a clip of the last N seconds can be
/// written to disk <i>after</i> it happened (the "instant replay" of Block C, point 8).
/// </summary>
/// <remarks>
/// The buffer stores what the camera actually sends — the encoded access units — not decoded frames.
/// That is what makes it cheap enough to run permanently: keeping 30 s of 1080p HEVC costs a few
/// dozen megabytes, whereas the same span as raw NV12 would be ~3 GB. It also means a saved clip is
/// byte-identical to the camera's own stream and needs no re-encode (<see cref="ReplayClipWriter"/>
/// only remuxes).
/// <para>
/// Two limits apply at once, and the tighter one wins: a <b>time window</b> (what the operator asked
/// for) and a <b>byte ceiling</b> (a hard stop against unbounded memory if the bitrate spikes or the
/// camera stops timestamping). Both are enforced on every <see cref="Add"/>.
/// </para>
/// <para>
/// <see cref="Take"/> starts the clip at a <b>random access point</b> (IDR/CRA/BLA NAL), because a
/// file that begins mid-GOP shows garbage until the next keyframe. If no keyframe is inside the
/// window the oldest keyframe still held is used — a longer clip that plays, rather than a short one
/// that does not.
/// </para>
/// <para>Thread-safe: the service feeds from the camera's receive loop while the control pipe asks
/// for a clip on another thread.</para>
/// </remarks>
public sealed class ReplayBuffer
{
    /// <summary>One stored access unit. <paramref name="keyFrame"/> is decided once, at <see cref="Add"/>.</summary>
    private readonly record struct Entry(byte[] Data, long TimestampMs, bool KeyFrame);

    private readonly object _gate = new();
    private readonly List<Entry> _entries = new();
    private readonly TimeSpan _window;
    private readonly long _maxBytes;

    private long _bytes;

    /// <summary>A ring holding the last <paramref name="window"/> seconds, but never more than
    /// <paramref name="maxBytes"/> bytes of access units. <paramref name="maxBytes"/> must be positive;
    /// pass <see cref="DefaultMaxBytes"/> when the operator has no opinion.</summary>
    public ReplayBuffer(TimeSpan window, long maxBytes = DefaultMaxBytes)
    {
        if (window <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(window), window, "the replay window must be positive");
        if (maxBytes <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxBytes), maxBytes, "the byte ceiling must be positive");

        _window = window;
        _maxBytes = maxBytes;
    }

    /// <summary>512 MB — about 3 minutes of the camera's ~22 Mbit/s stream, and much more than the
    /// 30 s window ever needs. The ceiling exists so a stalled timestamp or a bitrate spike cannot
    /// grow the process without bound.</summary>
    public const long DefaultMaxBytes = 512L * 1024 * 1024;

    /// <summary>The window this buffer was built for.</summary>
    public TimeSpan Window => _window;

    /// <summary>The byte ceiling this buffer was built for.</summary>
    public long MaxBytes => _maxBytes;

    /// <summary>Access units currently held.</summary>
    public int Count { get { lock (_gate) return _entries.Count; } }

    /// <summary>Bytes of access units currently held.</summary>
    public long Bytes { get { lock (_gate) return _bytes; } }

    /// <summary>Access units ever added — what a caller logs to prove the buffer is really being fed.</summary>
    public long AddedCount { get { lock (_gate) return _addedCount; } }

    private long _addedCount;

    /// <summary>Time covered by what is held (newest timestamp minus oldest), 0 while empty.</summary>
    public TimeSpan Span
    {
        get
        {
            lock (_gate)
                return _entries.Count < 2
                    ? TimeSpan.Zero
                    : TimeSpan.FromMilliseconds(_entries[^1].TimestampMs - _entries[0].TimestampMs);
        }
    }

    /// <summary>True while nothing is held (nothing added yet, or the last clip was taken and cleared).</summary>
    public bool IsEmpty { get { lock (_gate) return _entries.Count == 0; } }

    /// <summary>
    /// Store one access unit. <paramref name="timestampMs"/> is the camera's own timestamp (the same
    /// value the frame ring publishes), so the window is real time and not "however long the process
    /// happened to be scheduled".
    /// </summary>
    /// <remarks>The array is taken over as-is — the camera already handed out a fresh buffer per
    /// access unit, so copying it would double the cost for nothing.</remarks>
    public void Add(byte[] accessUnit, long timestampMs)
    {
        ArgumentNullException.ThrowIfNull(accessUnit);
        if (accessUnit.Length == 0) return;

        bool keyFrame = Hevc.AnnexB.IsRandomAccessPoint(accessUnit);

        lock (_gate)
        {
            _entries.Add(new Entry(accessUnit, timestampMs, keyFrame));
            _bytes += accessUnit.Length;
            _addedCount++;
            Trim();
        }
    }

    /// <summary>
    /// The clip for the last <paramref name="seconds"/> (default: the whole window), as a copy of the
    /// held access units starting at a keyframe. The buffer itself is left untouched — saving a clip
    /// must not destroy the buffer, or a second replay right after the first would come out empty.
    /// </summary>
    public ReplayClip Take(int? seconds = null)
    {
        var wanted = seconds is { } s ? TimeSpan.FromSeconds(s) : _window;

        lock (_gate)
        {
            if (_entries.Count == 0)
                return ReplayClip.Empty;

            long newest = _entries[^1].TimestampMs;
            long from = wanted >= _window ? long.MinValue : newest - (long)wanted.TotalMilliseconds;

            // Aeltester Keyframe innerhalb des Fensters. Der Clip soll die letzten N Sekunden
            // zeigen, also beginnt er so frueh wie moeglich. Erst wenn im Fenster gar kein
            // Keyframe liegt, faellt er auf den aeltesten gehaltenen Keyframe zurueck — ein
            // laengerer Clip, der spielt, statt eines kuerzeren, der bis zum naechsten
            // Keyframe nur Muell zeigt.
            int start = -1;
            for (int i = 0; i < _entries.Count; i++)
            {
                if (!_entries[i].KeyFrame) continue;
                if (start < 0) start = i;                                  // aeltester gehaltener Keyframe
                if (_entries[i].TimestampMs >= from) { start = i; break; }  // aeltester im Fenster
            }

            bool startsAtKeyFrame = true;
            if (start < 0)
            {
                // Kein Keyframe im Puffer (die Kamera sendet normalerweise alle ~1 s einen). Der Clip
                // wird trotzdem geschrieben und ehrlich als "nicht dekodierbar ab Anfang" markiert.
                start = 0;
                startsAtKeyFrame = false;
            }

            var units = new List<byte[]>(_entries.Count - start);
            for (int i = start; i < _entries.Count; i++) units.Add(_entries[i].Data);

            return new ReplayClip(units, _entries[start].TimestampMs, newest,
                                  start, startsAtKeyFrame);
        }
    }

    /// <summary>Throw everything away (the operator cleared the buffer, or a new camera session started).</summary>
    public void Clear()
    {
        lock (_gate)
        {
            _entries.Clear();
            _bytes = 0;
        }
    }

    /// <summary>
    /// Drop from the front until both limits hold. A unit is never dropped while it is the newest one:
    /// with a byte ceiling smaller than a single access unit the buffer would otherwise swing between
    /// "one unit" and "empty" and lose the frame it was just given.
    /// </summary>
    private void Trim()
    {
        while (_entries.Count > 1)
        {
            bool tooLong = _entries[^1].TimestampMs - _entries[0].TimestampMs > _window.TotalMilliseconds;
            bool tooBig = _bytes > _maxBytes;
            if (!tooLong && !tooBig) break;

            _bytes -= _entries[0].Data.Length;
            _entries.RemoveAt(0);
        }
    }
}
