using System.Runtime.InteropServices;

namespace LunaBridge.Service;

/// <summary>
/// Hosts the Media Foundation virtual camera from inside the service process.
///
/// Why in the service: <c>MFVirtualCameraLifetime_Session</c> ties the camera's life to the
/// process that created it. The service runs continuously as LocalSystem, so the camera exists
/// without a separate helper EXE — and LocalSystem also holds <c>SeCreateGlobalPrivilege</c>,
/// which is what lets the service create the <c>Global\LunaBridgeFrames</c> mapping the media
/// source reads.
///
/// The actual COM work lives in <c>LunaBridgeVcamHost.dll</c> (native/LunaBridge.VcamHost):
/// calling <c>IMFVirtualCamera</c> from C# would mean hand-counting 30 IMFAttributes vtable
/// slots, and a wrong count calls the wrong function.
///
/// The media source itself (<c>LunaBridgeMediaSource.dll</c>) is a separate COM in-proc server
/// that the Frame Server loads; it must be registered in HKLM and live in a directory the
/// Frame Server (NT AUTHORITY\LocalService) can read — see scripts/install-lunabridge.ps1.
/// </summary>
internal sealed class VirtualCameraHost : IDisposable
{
    /// <summary>Shown to consumers as "LunaBridge (Windows virtuelle Kamera)".</summary>
    public const string DefaultFriendlyName = "LunaBridge";

    /// <summary>CLSID of LunaBridgeMediaSource.dll — must match CLSID_VCam in dllmain.cpp.</summary>
    public const string DefaultSourceClsid = "{9d4e7a21-3c58-4f6b-b17a-2e648d05c39f}";

    private const string DllName = "LunaBridgeVcamHost.dll";
    private const int SOk = 0;
    private const int SFalse = 1;

    [DllImport(DllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
    private static extern int LunaBridgeVcamStart(string friendlyName, string sourceId, int lifetime, int access);

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int LunaBridgeVcamStop();

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int LunaBridgeVcamDetach();

    [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
    private static extern int LunaBridgeVcamIsRunning();

    [DllImport(DllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
    private static extern IntPtr LunaBridgeVcamLastError();

    private bool _started;

    public string FriendlyName { get; }
    public string SourceClsid { get; }

    /// <summary>0 = Session (dies with this process), 1 = System.</summary>
    public int Lifetime { get; }

    /// <summary>0 = CurrentUser, 1 = AllUsers (needs admin — the service has it).</summary>
    public int Access { get; }

    public VirtualCameraHost(string friendlyName, string sourceClsid, int lifetime, int access)
    {
        FriendlyName = friendlyName;
        SourceClsid = sourceClsid;
        Lifetime = lifetime;
        Access = access;
    }

    /// <summary>
    /// Start the virtual camera. Never throws: a missing registration, a missing DLL or a
    /// denied access is reported as a message so the service keeps streaming into the ring
    /// (the DirectShow filter still serves OBS/ffmpeg) instead of dying.
    /// </summary>
    public bool TryStart(out string message)
    {
        try
        {
            int hr = LunaBridgeVcamStart(FriendlyName, SourceClsid, Lifetime, Access);
            if (hr == SOk || hr == SFalse)
            {
                _started = true;
                message = $"virtuelle Kamera '{FriendlyName}' laeuft " +
                          $"(lifetime={(Lifetime == 1 ? "System" : "Session")}, " +
                          $"access={(Access == 1 ? "AllUsers" : "CurrentUser")}, source={SourceClsid})";
                return true;
            }

            message = $"virtuelle Kamera konnte nicht starten: 0x{hr:X8} — {LastError()}";
            return false;
        }
        catch (DllNotFoundException)
        {
            message = $"'{DllName}' nicht gefunden — native Artefakte nicht deployt?";
            return false;
        }
        catch (Exception ex)
        {
            message = $"virtuelle Kamera: unerwarteter Fehler — {ex.Message}";
            return false;
        }
    }

    private static string LastError()
    {
        try
        {
            var p = LunaBridgeVcamLastError();
            return p == IntPtr.Zero ? "(kein Detail)" : Marshal.PtrToStringUni(p) ?? "(kein Detail)";
        }
        catch { return "(kein Detail)"; }
    }

    public void Dispose()
    {
        if (!_started) return;
        _started = false;
        try
        {
            int hr = LunaBridgeVcamDetach();
            Console.WriteLine(hr == SOk
                ? $"[vcam] Kamera abgetrennt (Geraet bleibt registriert: lifetime=" +
                  $"{(Lifetime == 1 ? "System" : "Session")})"
                : $"[vcam] Abtrennen lieferte 0x{hr:X8}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[vcam] Abtrennen fehlgeschlagen: {ex.Message}");
        }
    }

    /// <summary>
    /// Unregister the camera for good — uninstall only. A service stop must NOT call this:
    /// the device is supposed to survive a restart (see Dispose).
    /// </summary>
    public bool RemoveDevice(out string message)
    {
        try
        {
            int hr = LunaBridgeVcamStop();
            message = hr == SOk
                ? "virtuelle Kamera aus der systemweiten Registrierung entfernt"
                : $"Entfernen lieferte 0x{hr:X8}";
            return hr == SOk;
        }
        catch (Exception ex)
        {
            message = $"Entfernen fehlgeschlagen: {ex.Message}";
            return false;
        }
    }
}
