using LunaBridge.Core.Ndi;
using LunaBridge.Core.Video;

namespace LunaBridge.Service;

/// <summary>
/// Publishes the frame ring as an NDI source, next to the virtual camera.
///
/// This is a second, independent consumer of the same ring - it never writes to it and
/// never touches the DirectShow/Media Foundation path. When the NDI runtime is missing
/// the worker logs one line and ends; the service keeps running as if NDI did not exist.
///
/// Load is gated on receivers: while nobody is connected, no frame is copied and none is
/// sent, so an idle service costs nothing. The source name is derived from the instance
/// (see the caller), which is what keeps two cameras on one machine apart.
/// </summary>
internal sealed class NdiOutputWorker : IDisposable
{
    /// <summary>How often the ring is polled while a receiver is connected.</summary>
    private const int ActivePollMs = 5;

    /// <summary>How often the ring is polled while nobody is connected.</summary>
    private const int IdlePollMs = 500;

    private readonly FrameRing _ring;
    private readonly string _requestedName;
    private readonly CancellationToken _token;

    private NdiSender? _sender;
    private byte[] _buffer = Array.Empty<byte>();
    private long _lastSeq = -1;
    private long _lastFrameMs;
    private int _fpsN = 30000;
    private int _fpsD = 1001;
    private int _lastReceiverCount = -1;
    private bool _disposed;

    private NdiOutputWorker(FrameRing ring, string requestedName, CancellationToken token)
    {
        _ring = ring;
        _requestedName = requestedName;
        _token = token;
    }

    /// <summary>NDI source name as published, or the requested name while unavailable.</summary>
    public string SourceName => _sender?.SourceName ?? NdiSender.SanitizeName(_requestedName);

    /// <summary>True when a sender exists.</summary>
    public bool IsRunning => _sender is not null;

    /// <summary>Connected receivers, 0 when not running.</summary>
    public int ReceiverCount => _sender?.ReceiverCount ?? 0;

    /// <summary>Why NDI is unavailable; empty while it runs.</summary>
    public string UnavailableReason { get; private set; } = string.Empty;

    /// <summary>
    /// Short state for the client: <c>active (1 receiver)</c>, <c>active (waiting for
    /// receivers)</c> or <c>runtime not found</c>. English on purpose - it travels over
    /// the control channel and is shown in the GUI.
    /// </summary>
    public string Status
    {
        get
        {
            if (_sender is null) return UnavailableReason.Length > 0 ? "runtime not found" : "off";
            var receivers = _sender.ReceiverCount;
            return receivers > 0
                ? $"active ({receivers} receiver{(receivers == 1 ? string.Empty : "s")})"
                : "active (waiting for receivers)";
        }
    }

    /// <summary>
    /// NDI tally as one word for the status line (<c>off</c>, <c>preview</c> or <c>program</c>), or
    /// null when the runtime cannot answer — no sender, or a runtime without the call. Read on
    /// demand instead of being polled into a field: the call does not block, and a stale tally is
    /// worse than a fresh one.
    /// </summary>
    public string? TallyText => _sender?.Tally is { } tally ? NdiTallyText.Describe(tally) : null;

    /// <summary>
    /// Creates the sender and returns the worker, or null when NDI cannot be used -
    /// in which case the reason has already been logged.
    /// </summary>
    public static NdiOutputWorker? Start(FrameRing ring, string sourceName, CancellationToken token)
    {
        var worker = new NdiOutputWorker(ring, sourceName, token);

        if (!NdiSender.TryCreate(sourceName, out var sender, out var reason) || sender is null)
        {
            worker.UnavailableReason = reason;
            Console.WriteLine($"[ndi ] output disabled ({reason})");
            return null;
        }

        worker._sender = sender;
        Console.WriteLine($"[ndi ] source '{sender.SourceName}' ready ({ring.Width}x{ring.Height}, NV12)");
        return worker;
    }

    /// <summary>Runs until cancelled. Never throws; the service must not die with NDI.</summary>
    public async Task RunAsync()
    {
        try
        {
            while (!_token.IsCancellationRequested)
            {
                var receivers = _sender?.ReceiverCount ?? 0;
                if (receivers != _lastReceiverCount)
                {
                    Console.WriteLine(receivers > 0
                        ? $"[ndi ] {receivers} receiver{(receivers == 1 ? string.Empty : "s")} connected"
                        : "[ndi ] no receivers, idle");
                    _lastReceiverCount = receivers;
                }

                if (receivers == 0)
                {
                    await Task.Delay(IdlePollMs, _token).ConfigureAwait(false);
                    continue;
                }

                if (!PumpOneFrame()) await Task.Delay(ActivePollMs, _token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // normal shutdown
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ndi ] worker stopped: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("[ndi ] stopped");
        }
    }

    /// <summary>
    /// Sends the newest frame when the ring moved on. Returns true when a frame was sent,
    /// so the caller can keep up with the camera without a fixed delay.
    /// </summary>
    private bool PumpOneFrame()
    {
        var sender = _sender;
        if (sender is null) return false;

        var seq = _ring.PublishedSeq;
        if (seq == _lastSeq) return false;

        // Nach einem Wechsel der Bildqualitaet schreibt der neu gestartete Dienst nur eine neue
        // Groesse in den vorhandenen Ring. Ohne diesen Auffrischer sendet NDI die neuen Bilder mit
        // der alten Geometrie (schraeg verzogen) - und beim Vergroessern passt der Puffer nicht
        // mehr, weil die Groesse hier unten erst nach dem Auffrischen gelesen wird.
        _ring.RefreshGeometry();

        var needed = _ring.FrameBytes;
        if (needed <= 0) return false;
        if (_buffer.Length < needed) _buffer = new byte[needed];

        if (!_ring.TryReadLatest(_buffer, out var timestampMs, out var readSeq)) return false;
        _lastSeq = readSeq;

        UpdateFrameRate(timestampMs);
        sender.Send(_buffer, _ring.Width, _ring.Height, _ring.Stride, _fpsN, _fpsD);
        return true;
    }

    /// <summary>
    /// The ring header carries no frame rate, so it is measured from the frame timestamps
    /// and smoothed - a raw delta would make the NDI receiver's clock jitter.
    /// </summary>
    private void UpdateFrameRate(long timestampMs)
    {
        if (_lastFrameMs > 0 && timestampMs > _lastFrameMs)
        {
            var delta = timestampMs - _lastFrameMs;
            if (delta is > 0 and < 1000)
            {
                var fps = 1000.0 / delta;
                var previous = _fpsN / (double)_fpsD;
                var smoothed = previous * 0.9 + fps * 0.1;
                var clamped = Math.Clamp(smoothed, 1.0, 240.0);
                _fpsN = (int)Math.Round(clamped * 1000);
                _fpsD = 1000;
            }
        }

        _lastFrameMs = timestampMs;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _sender?.Dispose();
        _sender = null;
    }
}
