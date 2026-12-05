using System.Runtime.InteropServices;

namespace LunaBridge.Core.Ndi;

/// <summary>
/// One NDI video source fed with NV12 frames.
///
/// The sender is deliberately dumb: it takes a frame, copies it into a pinned buffer
/// and hands that to NDI. It does not decide when to send - the caller (the service's
/// NDI worker) does that, and it must respect <see cref="HasReceivers"/>: as long as
/// nobody is connected, sending is pure waste.
///
/// Lifetime rules that come from the NDI C API and are easy to get wrong:
///   * the frame memory must stay valid and unmoved until the *next* send call, so the
///     buffer is pinned (a <c>fixed</c> block around a single call would not do);
///   * <c>NDIlib_send_destroy</c> must run before <c>NDIlib_destroy</c>;
///   * a failed create returns a null handle, it does not throw.
/// </summary>
public sealed class NdiSender : IDisposable
{
    private readonly NdiApi _api;
    private readonly object _gate = new();

    private IntPtr _instance;
    private GCHandle _pinned;
    private GCHandle? _retired;
    private int _pinnedBytes;
    private int _width;
    private int _height;
    private int _stride;
    private bool _disposed;

    private NdiSender(NdiApi api, IntPtr instance, string requestedName)
    {
        _api = api;
        _instance = instance;
        RequestedName = requestedName;
        SourceName = ReadBackName() ?? requestedName;
    }

    /// <summary>Name we asked for (after sanitising).</summary>
    public string RequestedName { get; }

    /// <summary>
    /// Name NDI actually publishes. Differs from <see cref="RequestedName"/> when
    /// another source on the network already uses that name - NDI then appends a
    /// suffix, which is exactly why the name is read back instead of assumed.
    /// </summary>
    public string SourceName { get; }

    /// <summary>Connected receivers right now (0 = nobody is watching).</summary>
    public int ReceiverCount
    {
        get
        {
            lock (_gate)
            {
                if (_disposed || _instance == IntPtr.Zero) return 0;
                return _api.SendNoConnections(_instance, 0);
            }
        }
    }

    /// <summary>True when at least one receiver is connected.</summary>
    public bool HasReceivers => ReceiverCount > 0;

    /// <summary>
    /// Who is taking this picture right now, or null when nobody can say — the loaded runtime does
    /// not offer the call, or the sender is already gone.
    /// </summary>
    /// <remarks>
    /// Null is not the same as <see cref="NdiTally.Off"/>: "off" is a real answer from a runtime
    /// that was asked, null means nobody was asked. The GUI draws no frame for null and a green one
    /// for "off".
    /// Timeout 0 because this is read from the status line several times per second: the answer is
    /// either ready or not interesting, and the video loop must never wait for a receiver.
    /// </remarks>
    public NdiTally? Tally
    {
        get
        {
            lock (_gate)
            {
                if (_disposed || _instance == IntPtr.Zero) return null;
                if (_api.SendGetTally is not { } getTally) return null;

                var tally = default(NdiNative.NDIlib_tally_t);
                if (getTally(_instance, ref tally, 0) == 0) return null;

                // Program wins over preview: a source that is on air is on air, even if some
                // receiver also happens to hold it in its preview pane.
                if (tally.on_program) return NdiTally.Program;
                if (tally.on_preview) return NdiTally.Preview;
                return NdiTally.Off;
            }
        }
    }

    /// <summary>
    /// Creates a sender. Never throws: when the runtime is missing or the name is
    /// unusable, <paramref name="sender"/> is null and <paramref name="reason"/>
    /// explains why (English, ready for the log).
    /// </summary>
    /// <param name="sourceName">Desired NDI source name.</param>
    /// <param name="sender">The sender, or null.</param>
    /// <param name="reason">Empty on success, otherwise the cause.</param>
    /// <param name="searchPaths">Runtime search path override (tests only).</param>
    public static bool TryCreate(
        string sourceName,
        out NdiSender? sender,
        out string reason,
        IReadOnlyList<string>? searchPaths = null)
    {
        sender = null;

        var name = SanitizeName(sourceName);
        if (name.Length == 0)
        {
            reason = "NDI source name is empty";
            return false;
        }

        if (!NdiRuntime.TryLoad(searchPaths, out var api, out reason) || api is null)
            return false;

        var createSettings = new NdiNative.NDIlib_send_create_t
        {
            p_ndi_name = Marshal.StringToCoTaskMemUTF8(name),
            p_groups = IntPtr.Zero,
            clock_video = 0,   // the frame ring paces us, NDI must not
            clock_audio = 0,   // video only
        };

        IntPtr instance;
        try
        {
            instance = api.SendCreate(ref createSettings);
        }
        finally
        {
            Marshal.FreeCoTaskMem(createSettings.p_ndi_name);
        }

        if (instance == IntPtr.Zero)
        {
            reason = $"NDIlib_send_create failed for '{name}'";
            return false;
        }

        sender = new NdiSender(api, instance, name);
        reason = string.Empty;
        return true;
    }

    /// <summary>
    /// Sends one NV12 frame. <paramref name="stride"/> is the ring's row pitch in bytes
    /// and is passed through as <c>line_stride_in_bytes</c> - no conversion, no repack.
    /// </summary>
    public void Send(byte[] nv12, int width, int height, int stride, int fpsN, int fpsD)
    {
        if (nv12 is null) throw new ArgumentNullException(nameof(nv12));
        if (width <= 0 || height <= 0 || stride <= 0) return;
        if (fpsN <= 0 || fpsD <= 0) { fpsN = 30000; fpsD = 1001; }

        // NV12: a full-size Y plane plus a half-size interleaved UV plane.
        var needed = stride * height * 3 / 2;
        if (needed <= 0 || needed > nv12.Length) return;

        lock (_gate)
        {
            if (_disposed || _instance == IntPtr.Zero) return;

            EnsureBuffer(needed, width, height, stride);
            Marshal.Copy(nv12, 0, _pinned.AddrOfPinnedObject(), needed);

            var frame = new NdiNative.NDIlib_video_frame_v2_t
            {
                xres = width,
                yres = height,
                FourCC = NdiNative.FourCcNv12,
                frame_rate_N = fpsN,
                frame_rate_D = fpsD,
                picture_aspect_ratio = 0f,               // square pixels
                frame_format_type = NdiNative.FrameFormatProgressive,
                timecode = NdiNative.TimecodeSynthesize,
                p_data = _pinned.AddrOfPinnedObject(),
                line_stride_in_bytes = stride,
                p_metadata = IntPtr.Zero,
                timestamp = 0,
            };

            _api.SendVideoV2(_instance, ref frame);

            // The call above synchronised the previous frame, so a buffer that was
            // replaced because the geometry changed is free now.
            if (_retired is { } old)
            {
                old.Free();
                _retired = null;
            }
        }
    }

    private void EnsureBuffer(int bytes, int width, int height, int stride)
    {
        if (_pinned.IsAllocated && _pinnedBytes == bytes
            && _width == width && _height == height && _stride == stride)
            return;

        var fresh = GCHandle.Alloc(new byte[bytes], GCHandleType.Pinned);
        if (_pinned.IsAllocated) _retired = _pinned;
        _pinned = fresh;
        _pinnedBytes = bytes;
        _width = width;
        _height = height;
        _stride = stride;
    }

    private string? ReadBackName()
    {
        try
        {
            var ptr = _api.SendGetSourceName(_instance);
            if (ptr == IntPtr.Zero) return null;
            var source = Marshal.PtrToStructure<NdiNative.NDIlib_source_t>(ptr);
            return source.p_ndi_name == IntPtr.Zero ? null : Marshal.PtrToStringUTF8(source.p_ndi_name);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// NDI names travel through mDNS-ish discovery and must not contain characters
    /// that break it. Anything outside the printable ASCII range becomes a space,
    /// runs of spaces collapse, and the result is capped at 253 characters.
    /// </summary>
    public static string SanitizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return string.Empty;

        var builder = new System.Text.StringBuilder(name.Length);
        foreach (var ch in name.Trim())
        {
            var ok = ch >= 32 && ch <= 126 && ch != '\\' && ch != '/' && ch != ':' && ch != '*' &&
                     ch != '?' && ch != '"' && ch != '<' && ch != '>' && ch != '|';
            builder.Append(ok ? ch : ' ');
        }

        var collapsed = System.Text.RegularExpressions.Regex.Replace(builder.ToString(), " {2,}", " ").Trim();
        return collapsed.Length > 253 ? collapsed[..253].TrimEnd() : collapsed;
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true;

            if (_instance != IntPtr.Zero)
            {
                try { _api.SendDestroy(_instance); } catch { /* never throw on shutdown */ }
                _instance = IntPtr.Zero;
            }

            if (_pinned.IsAllocated) _pinned.Free();
            if (_retired is { } old) old.Free();
            _retired = null;
            _pinnedBytes = 0;
        }
    }
}
