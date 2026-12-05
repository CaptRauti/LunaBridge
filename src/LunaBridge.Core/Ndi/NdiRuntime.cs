using System.Runtime.InteropServices;

namespace LunaBridge.Core.Ndi;

/// <summary>
/// Locates and loads the NDI runtime at run time.
///
/// The NDI SDK may not be shipped with this project (licence), so nothing is
/// referenced at build time and no DLL is copied next to the binaries. Instead the
/// runtime is searched in the places the NDI installer uses, and the whole feature
/// degrades to "not available" when it is missing - the service keeps running.
///
/// The individual entry points are bound one by one rather than through the
/// versioned <c>NDIlib_v5_load</c>/<c>NDIlib_v6_load</c> struct: those loader symbols
/// differ between runtime versions (<c>NDIlib_v6_load</c> exists only in NDI 6), while
/// the send functions are exported under the same names by NDI 5 and NDI 6 - verified
/// against both installed runtimes. One code path therefore works with either.
/// </summary>
public static class NdiRuntime
{
    private static readonly object Gate = new();
    private static NdiApi? _api;
    private static bool _probed;
    private static string _unavailableReason = "not probed yet";

    /// <summary>True once a runtime was found, loaded and initialised.</summary>
    public static bool IsAvailable
    {
        get
        {
            EnsureProbed();
            lock (Gate) return _api is not null;
        }
    }

    /// <summary>Why NDI is unavailable - empty while <see cref="IsAvailable"/> is true.</summary>
    public static string UnavailableReason
    {
        get
        {
            EnsureProbed();
            lock (Gate) return _unavailableReason;
        }
    }

    /// <summary>
    /// Places the runtime is looked for, in order. Environment variables win over the
    /// installer defaults; the folder of our own executable is last so a local copy
    /// (for a machine without the NDI installer) still works.
    /// </summary>
    public static IReadOnlyList<string> CandidatePaths()
    {
        var list = new List<string>();

        void AddEnv(string name)
        {
            var dir = Environment.GetEnvironmentVariable(name);
            if (!string.IsNullOrWhiteSpace(dir)) list.Add(Path.Combine(dir.Trim(), NdiNative.LibraryName));
        }

        // The NDI installer sets these; they are frequently absent even when installed,
        // which is why the hard-coded defaults below are not optional.
        AddEnv("NDI_RUNTIME_DIR_V6");
        AddEnv("NDI_RUNTIME_DIR_V5");
        AddEnv("NDI_RUNTIME_DIR_V4");

        foreach (var root in new[]
                 {
                     Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                     Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                 })
        {
            if (string.IsNullOrEmpty(root)) continue;
            list.Add(Path.Combine(root, "NDI", "NDI 6 Runtime", "v6", NdiNative.LibraryName));
            list.Add(Path.Combine(root, "NDI", "NDI 5 Runtime", "v5", NdiNative.LibraryName));
            list.Add(Path.Combine(root, "NewTek NDI 4 Runtime", "v4", NdiNative.LibraryName));
            list.Add(Path.Combine(root, "NDI", "NDI 4 Runtime", "v4", NdiNative.LibraryName));
        }

        list.Add(Path.Combine(AppContext.BaseDirectory, NdiNative.LibraryName));

        // Bare file name last: lets the OS search (PATH, application directory) - useful
        // when the runtime sits somewhere the installer defaults do not cover.
        list.Add(NdiNative.LibraryName);

        return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>First candidate that actually exists on disk, or null.</summary>
    public static string? ResolveLibraryPath()
        => CandidatePaths().FirstOrDefault(File.Exists);

    /// <summary>
    /// Loads the runtime and binds the send entry points. <paramref name="searchPaths"/>
    /// defaults to <see cref="CandidatePaths"/> and exists so tests can run the
    /// "runtime missing" path deterministically.
    /// </summary>
    internal static bool TryLoad(IReadOnlyList<string>? searchPaths, out NdiApi? api, out string reason)
    {
        // An explicit list means "use exactly these paths": it must neither be answered
        // from the cache nor overwrite it, otherwise a test that simulates a missing
        // runtime would poison the real probe (and vice versa).
        var useCache = searchPaths is null;

        lock (Gate)
        {
            if (useCache && _api is not null)
            {
                api = _api;
                reason = string.Empty;
                return true;
            }

            var paths = searchPaths ?? CandidatePaths();
            IntPtr handle = IntPtr.Zero;
            string? tried = null;

            foreach (var path in paths)
            {
                if (string.IsNullOrWhiteSpace(path)) continue;

                // A bare file name goes to the OS loader (PATH, application directory);
                // a path must exist on disk first, otherwise TryLoad would only report
                // a confusing "module not found".
                var isBare = !Path.IsPathRooted(path)
                             && !path.Contains(Path.DirectorySeparatorChar)
                             && !path.Contains(Path.AltDirectorySeparatorChar);
                if (!isBare && !File.Exists(path)) continue;

                tried = path;
                if (NativeLibrary.TryLoad(path, out handle)) break;
                handle = IntPtr.Zero;
            }

            if (handle == IntPtr.Zero)
            {
                api = null;
                reason = tried is null
                    ? $"{NdiNative.LibraryName} not found (install the free NDI runtime from ndi.video)"
                    : $"{NdiNative.LibraryName} could not be loaded from '{tried}'";
                if (useCache)
                {
                    _unavailableReason = reason;
                    _probed = true;
                }
                return false;
            }

            try
            {
                var loaded = NdiApi.Bind(handle);
                if (!loaded.Initialize())
                {
                    loaded.Dispose();
                    api = null;
                    reason = "NDIlib_initialize failed";
                    if (useCache)
                    {
                        _unavailableReason = reason;
                        _probed = true;
                    }
                    return false;
                }

                if (useCache)
                {
                    _api = loaded;
                    _unavailableReason = string.Empty;
                    _probed = true;
                }
                api = loaded;
                reason = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                NativeLibrary.Free(handle);
                api = null;
                reason = $"NDI runtime is not usable: {ex.Message}";
                _unavailableReason = reason;
                _probed = true;
                return false;
            }
        }
    }

    /// <summary>
    /// Releases the runtime. Called once when the process shuts down; senders must be
    /// disposed before this, otherwise NDI tears them down underneath us.
    /// </summary>
    public static void Shutdown()
    {
        lock (Gate)
        {
            _api?.Dispose();
            _api = null;
            _probed = true;
            _unavailableReason = "shut down";
        }
    }

    private static void EnsureProbed()
    {
        lock (Gate)
        {
            if (_probed) return;
        }

        TryLoad(null, out _, out _);
    }
}

/// <summary>
/// The loaded library plus its bound entry points. One instance per process; the
/// delegates are held in fields on purpose so the GC cannot collect the stubs.
/// </summary>
internal sealed class NdiApi : IDisposable
{
    private IntPtr _handle;
    private bool _initialized;
    private bool _disposed;

    private NdiNative.DestroyFn _destroy = null!;

    public NdiNative.SendCreateFn SendCreate { get; private set; } = null!;
    public NdiNative.SendDestroyFn SendDestroy { get; private set; } = null!;
    public NdiNative.SendVideoV2Fn SendVideoV2 { get; private set; } = null!;
    public NdiNative.SendNoConnectionsFn SendNoConnections { get; private set; } = null!;
    public NdiNative.SendGetSourceNameFn SendGetSourceName { get; private set; } = null!;

    /// <summary>
    /// <c>NDIlib_send_get_tally</c>, or null when the loaded runtime does not offer it. Bound
    /// optionally on purpose: a runtime without the call should cost the tally display, not the
    /// whole NDI output.
    /// </summary>
    public NdiNative.SendGetTallyFn? SendGetTally { get; private set; }

    public NdiNative.FindCreateV2Fn FindCreateV2 { get; private set; } = null!;
    public NdiNative.FindDestroyFn FindDestroy { get; private set; } = null!;
    public NdiNative.FindWaitForSourcesFn FindWaitForSources { get; private set; } = null!;
    public NdiNative.FindGetCurrentSourcesFn FindGetCurrentSources { get; private set; } = null!;

    private NdiApi(IntPtr handle) => _handle = handle;

    public static NdiApi Bind(IntPtr handle)
    {
        var api = new NdiApi(handle);
        try
        {
            var initialize = Export<NdiNative.InitializeFn>(handle, "NDIlib_initialize");
            api._destroy = Export<NdiNative.DestroyFn>(handle, "NDIlib_destroy");
            api.SendCreate = Export<NdiNative.SendCreateFn>(handle, "NDIlib_send_create");
            api.SendDestroy = Export<NdiNative.SendDestroyFn>(handle, "NDIlib_send_destroy");
            api.SendVideoV2 = Export<NdiNative.SendVideoV2Fn>(handle, "NDIlib_send_send_video_v2");
            api.SendNoConnections = Export<NdiNative.SendNoConnectionsFn>(handle, "NDIlib_send_get_no_connections");
            api.SendGetSourceName = Export<NdiNative.SendGetSourceNameFn>(handle, "NDIlib_send_get_source_name");
            // Tally is the one export bound on trust-but-verify: it is part of the send API in NDI 5
            // and 6, but a missing call must not take the whole output down - the GUI then simply
            // shows no tally instead of no picture.
            api.SendGetTally = TryExport<NdiNative.SendGetTallyFn>(handle, "NDIlib_send_get_tally");
            // Discovery (the same list OBS shows). Present in NDI 5 and 6 - verified against the
            // export tables of both installed runtimes.
            api.FindCreateV2 = Export<NdiNative.FindCreateV2Fn>(handle, "NDIlib_find_create_v2");
            api.FindDestroy = Export<NdiNative.FindDestroyFn>(handle, "NDIlib_find_destroy");
            api.FindWaitForSources = Export<NdiNative.FindWaitForSourcesFn>(handle, "NDIlib_find_wait_for_sources");
            api.FindGetCurrentSources = Export<NdiNative.FindGetCurrentSourcesFn>(handle, "NDIlib_find_get_current_sources");
            api._initialize = initialize;
            return api;
        }
        catch
        {
            api.Dispose();
            throw;
        }
    }

    private NdiNative.InitializeFn _initialize = null!;

    public bool Initialize()
    {
        if (_initialized) return true;
        _initialized = _initialize() != 0;
        return _initialized;
    }

    private static T Export<T>(IntPtr handle, string name) where T : Delegate
    {
        var ptr = NativeLibrary.GetExport(handle, name);
        return Marshal.GetDelegateForFunctionPointer<T>(ptr);
    }

    /// <summary>Like <see cref="Export{T}"/>, but null when the runtime does not export the call.</summary>
    private static T? TryExport<T>(IntPtr handle, string name) where T : Delegate
    {
        try
        {
            return Export<T>(handle, name);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_initialized && _destroy is not null)
        {
            try { _destroy(); } catch { /* shutdown must not throw */ }
            _initialized = false;
        }

        if (_handle != IntPtr.Zero)
        {
            NativeLibrary.Free(_handle);
            _handle = IntPtr.Zero;
        }
    }
}
