// LunaBridgeVcamHost — starts/stops the LunaBridge Media Foundation virtual camera.
//
// Why this exists as a C++ DLL instead of C# interop: the call needs IMFVirtualCamera,
// whose vtable sits behind 30 IMFAttributes methods. Declaring that in C# means either
// 30 placeholder slots or a hand-counted _VtblGap, and a wrong count calls the wrong
// function. Here the header (thirdparty/sdkinc/mfvirtualcamera.h) defines the interface
// and the compiler does the counting.
//
// Preferred lifetime is MFVirtualCameraLifetime_System: the camera stays registered when
// the service process restarts, so running consumers (OBS) keep their DirectShow pin
// instead of freezing on the last frame. The DLL is still loaded by the service, because
// the service runs as LocalSystem and therefore also holds SeCreateGlobalPrivilege, which
// is what lets it create the Global\LunaBridgeFrames mapping the media source reads.
//
// LunaBridgeVcamDetach() (what a service stop does) only lets go of the camera and leaves
// it registered. LunaBridgeVcamStop() unregisters it (uninstall) and operates on a handle,
// so a later process must call LunaBridgeVcamStart() first — MFCreateVirtualCamera with an
// existing name returns that camera and does NOT create a duplicate.

#include <windows.h>
#include <mfapi.h>
#include <mfidl.h>
#include <mfobjects.h>
#include <objbase.h>
#include <stdarg.h>
#include <stdio.h>

#include "mfvirtualcamera.h"

#pragma comment(lib, "mfplat")
#pragma comment(lib, "mfuuid")
#pragma comment(lib, "ole32")

// mfsensorgroup.lib is not present on this machine (SDK 19041), so the entry point is
// resolved at runtime — same approach the VCamSample spike needed.
using PFN_MFCreateVirtualCamera = HRESULT(WINAPI*)(
    MFVirtualCameraType type,
    MFVirtualCameraLifetime lifetime,
    MFVirtualCameraAccess access,
    LPCWSTR friendlyName,
    LPCWSTR sourceId,
    const GUID* categories,
    ULONG categoryCount,
    IMFVirtualCamera** virtualCamera);

static IMFVirtualCamera* g_camera = nullptr;
static bool g_mfStarted = false;
static bool g_comInitialized = false;
static wchar_t g_lastError[512] = L"";

static void SetError(const wchar_t* fmt, ...)
{
    va_list args;
    va_start(args, fmt);
    _vsnwprintf_s(g_lastError, _countof(g_lastError), _TRUNCATE, fmt, args);
    va_end(args);
}

static PFN_MFCreateVirtualCamera ResolveCreateVirtualCamera()
{
    static PFN_MFCreateVirtualCamera fn = []() -> PFN_MFCreateVirtualCamera
    {
        HMODULE mod = LoadLibraryExW(L"mfsensorgroup.dll", nullptr, LOAD_LIBRARY_SEARCH_SYSTEM32);
        if (!mod)
            return nullptr;
        return reinterpret_cast<PFN_MFCreateVirtualCamera>(
            GetProcAddress(mod, "MFCreateVirtualCamera"));
    }();
    return fn;
}

/// Start the virtual camera.
/// lifetime: 0 = Session (dies with this process), 1 = System
/// access:   0 = CurrentUser, 1 = AllUsers (needs admin — the service has it)
extern "C" __declspec(dllexport) HRESULT __stdcall LunaBridgeVcamStart(
    const wchar_t* friendlyName,
    const wchar_t* sourceId,
    int lifetime,
    int access)
{
    if (g_camera != nullptr)
    {
        SetError(L"Kamera laeuft bereits");
        return S_FALSE;
    }
    if (friendlyName == nullptr || sourceId == nullptr)
    {
        SetError(L"friendlyName/sourceId fehlen");
        return E_INVALIDARG;
    }

    auto pfn = ResolveCreateVirtualCamera();
    if (pfn == nullptr)
    {
        SetError(L"mfsensorgroup.dll bzw. MFCreateVirtualCamera nicht gefunden");
        return E_NOTIMPL;
    }

    if (!g_comInitialized)
    {
        HRESULT hrCom = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
        // RPC_E_CHANGED_MODE means someone already initialised this thread differently —
        // that is fine, we just must not uninitialise it later.
        if (SUCCEEDED(hrCom))
            g_comInitialized = true;
        else if (hrCom != RPC_E_CHANGED_MODE)
        {
            SetError(L"CoInitializeEx fehlgeschlagen: 0x%08X", hrCom);
            return hrCom;
        }
    }

    if (!g_mfStarted)
    {
        HRESULT hrMf = MFStartup(MF_VERSION);
        if (FAILED(hrMf))
        {
            SetError(L"MFStartup fehlgeschlagen: 0x%08X", hrMf);
            return hrMf;
        }
        g_mfStarted = true;
    }

    HRESULT hr = pfn(
        MFVirtualCameraType_SoftwareCameraSource,
        lifetime == 1 ? MFVirtualCameraLifetime_System : MFVirtualCameraLifetime_Session,
        access == 1 ? MFVirtualCameraAccess_AllUsers : MFVirtualCameraAccess_CurrentUser,
        friendlyName,
        sourceId,
        nullptr,
        0,
        &g_camera);
    if (FAILED(hr))
    {
        SetError(L"MFCreateVirtualCamera fehlgeschlagen: 0x%08X", hr);
        g_camera = nullptr;
        return hr;
    }

    hr = g_camera->Start(nullptr);
    if (FAILED(hr))
    {
        SetError(L"IMFVirtualCamera::Start fehlgeschlagen: 0x%08X", hr);
        g_camera->Release();
        g_camera = nullptr;
        return hr;
    }

    SetError(L"");
    return S_OK;
}

/// Stop serving and let go of the camera WITHOUT unregistering it.
/// This is what a plain service stop does: with MFVirtualCameraLifetime_System the device
/// stays in the system-wide camera list, so consumers keep their pin through a service
/// restart and simply pick up the new ring. Removing it here is exactly the bug that made
/// OBS freeze on its last frame.
extern "C" __declspec(dllexport) HRESULT __stdcall LunaBridgeVcamDetach(void)
{
    if (g_camera == nullptr)
        return S_FALSE;

    g_camera->Release();
    g_camera = nullptr;
    SetError(L"");
    return S_OK;
}

/// Stop and unregister the camera (uninstall path).
/// Deliberately does NOT call Shutdown(): VCamSample's own note says that causes two
/// Shutdown calls into the media source and then Remove() no longer works.
extern "C" __declspec(dllexport) HRESULT __stdcall LunaBridgeVcamStop(void)
{
    if (g_camera == nullptr)
        return S_FALSE;

    HRESULT hr = g_camera->Remove();
    if (FAILED(hr))
        SetError(L"IMFVirtualCamera::Remove fehlgeschlagen: 0x%08X", hr);

    g_camera->Release();
    g_camera = nullptr;
    return hr;
}

extern "C" __declspec(dllexport) int __stdcall LunaBridgeVcamIsRunning(void)
{
    return g_camera != nullptr ? 1 : 0;
}

extern "C" __declspec(dllexport) const wchar_t* __stdcall LunaBridgeVcamLastError(void)
{
    return g_lastError;
}

BOOL APIENTRY DllMain(HMODULE, DWORD, LPVOID)
{
    return TRUE;
}
