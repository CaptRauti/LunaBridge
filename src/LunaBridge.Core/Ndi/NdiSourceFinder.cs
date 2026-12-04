using System.Runtime.InteropServices;

namespace LunaBridge.Core.Ndi;

/// <summary>
/// Lists the NDI sources visible on the network - the same list OBS shows in its
/// "NDI Source" dropdown. Discovery runs over mDNS and needs a few seconds before all
/// machines have answered, so <see cref="WaitForSources"/> is polled rather than called once.
///
/// Two traps that make a source invisible although the sender is running fine:
///   * <c>show_local_sources</c> off - a sender on this very machine is then not reported;
///   * the sender sits on an isolated subnet (the camera's access point) instead of the LAN.
/// </summary>
public sealed class NdiSourceFinder : IDisposable
{
    private readonly NdiApi _api;
    private IntPtr _instance;
    private bool _disposed;

    private NdiSourceFinder(NdiApi api, IntPtr instance)
    {
        _api = api;
        _instance = instance;
    }

    /// <summary>
    /// Creates a finder. Never throws: when the runtime is missing, <paramref name="finder"/>
    /// is null and <paramref name="reason"/> says why.
    /// </summary>
    public static bool TryCreate(
        out NdiSourceFinder? finder,
        out string reason,
        bool showLocalSources = true,
        IReadOnlyList<string>? searchPaths = null)
    {
        finder = null;

        if (!NdiRuntime.TryLoad(searchPaths, out var api, out reason) || api is null)
            return false;

        var settings = new NdiNative.NDIlib_find_create_t
        {
            show_local_sources = showLocalSources ? (byte)1 : (byte)0,
            p_groups = IntPtr.Zero,
            p_extra_ips = IntPtr.Zero,
        };

        var instance = api.FindCreateV2(ref settings);
        if (instance == IntPtr.Zero)
        {
            reason = "NDIlib_find_create_v2 failed";
            return false;
        }

        finder = new NdiSourceFinder(api, instance);
        reason = string.Empty;
        return true;
    }

    /// <summary>
    /// Blocks until the set of sources changes or <paramref name="timeoutMs"/> elapses.
    /// Returns true when something changed.
    /// </summary>
    public bool WaitForSources(int timeoutMs)
    {
        if (_disposed || _instance == IntPtr.Zero) return false;
        return _api.FindWaitForSources(_instance, (uint)timeoutMs) != 0;
    }

    /// <summary>Sources visible right now, e.g. <c>HYDRA (LunaBridge)</c>.</summary>
    public IReadOnlyList<string> GetSources()
    {
        if (_disposed || _instance == IntPtr.Zero) return Array.Empty<string>();

        var ptr = _api.FindGetCurrentSources(_instance, out var count);
        if (ptr == IntPtr.Zero || count == 0) return Array.Empty<string>();

        var stride = Marshal.SizeOf<NdiNative.NDIlib_source_t>();
        var names = new List<string>((int)count);
        for (uint i = 0; i < count; i++)
        {
            var entry = Marshal.PtrToStructure<NdiNative.NDIlib_source_t>(IntPtr.Add(ptr, (int)(i * (uint)stride)));
            if (entry.p_ndi_name == IntPtr.Zero) continue;
            var name = Marshal.PtrToStringUTF8(entry.p_ndi_name);
            if (!string.IsNullOrEmpty(name)) names.Add(name);
        }

        return names;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_instance != IntPtr.Zero)
        {
            try { _api.FindDestroy(_instance); } catch { /* never throw on shutdown */ }
            _instance = IntPtr.Zero;
        }
    }
}
