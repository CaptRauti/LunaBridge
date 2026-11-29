#include "pch.h"
#include "Undocumented.h"
#include "Tools.h"
#include "EnumNames.h"
#include "MFTools.h"
#include "FrameGenerator.h"
#include "MediaStream.h"
#include "MediaSource.h"
#include "Activator.h"
#include "VcamLog.h"

// 9d4e7a21-3c58-4f6b-b17a-2e648d05c39f
GUID CLSID_VCam = { 0x9d4e7a21,0x3c58,0x4f6b,{0xb1,0x7a,0x2e,0x64,0x8d,0x05,0xc3,0x9f} };
// 9d4e7a22-... — zweite Kamera: gleicher Code, eigener Ring.
GUID CLSID_VCam2 = { 0x9d4e7a22,0x3c58,0x4f6b,{0xb1,0x7a,0x2e,0x64,0x8d,0x05,0xc3,0x9f} };
HMODULE _hModule;

// Eine Zeile je Kamera: welcher CLSID liest welchen Shared-Memory-Ring.
// Der Ringname ist nur der Standard; er laesst sich in der Registry unter
// HKLM\Software\Classes\CLSID\{<clsid>} im Wert 'RingName' (REG_SZ) aendern.
// So liest jede Kamera ihren eigenen Ring, ohne zweiten Code.
struct VcamSource
{
	GUID clsid;
	const wchar_t* defaultRing;   // Ringname ohne Namensraum-Praefix
	const wchar_t* friendlyName;  // nur fuer Diagnose
};

static const VcamSource kSources[] =
{
	{ { 0x9d4e7a21,0x3c58,0x4f6b,{0xb1,0x7a,0x2e,0x64,0x8d,0x05,0xc3,0x9f} }, L"LunaBridgeFrames",  L"LunaBridge"   },
	{ { 0x9d4e7a22,0x3c58,0x4f6b,{0xb1,0x7a,0x2e,0x64,0x8d,0x05,0xc3,0x9f} }, L"LunaBridgeFrames2", L"LunaBridge 2" },
};

BOOL APIENTRY DllMain(HMODULE hModule, DWORD dwReason, LPVOID lpReserved)
{
	switch (dwReason)
	{
	case DLL_PROCESS_ATTACH:
		_hModule = hModule;
		WinTraceRegister();
		WINTRACE(L"DllMain DLL_PROCESS_ATTACH '%s'", GetCommandLine());
		DisableThreadLibraryCalls(hModule);

		wil::SetResultLoggingCallback([](wil::FailureInfo const& failure) noexcept
			{
				wchar_t str[2048];
				if (SUCCEEDED(wil::GetFailureLogString(str, _countof(str), failure)))
				{
					WinTrace(2, 0, str); // 2 => error
				}
			});
		break;

	case DLL_PROCESS_DETACH:
		WINTRACE(L"DllMain DLL_PROCESS_DETACH '%s'", GetCommandLine());
		WinTraceUnregister();
		break;
	}
	return TRUE;
}

// Quellen-Zeile zu einem CLSID, nullptr wenn unbekannt.
static const VcamSource* FindSource(const GUID& clsid)
{
	for (const auto& s : kSources)
	{
		if (IsEqualGUID(s.clsid, clsid))
			return &s;
	}
	return nullptr;
}

// Optionaler Override aus der Registry. Leeres Ergebnis = kein Override,
// dann gilt der Standard aus kSources.
static std::wstring ReadRingNameOverride(const GUID& clsid)
{
	std::wstring key = L"Software\\Classes\\CLSID\\" + GUID_ToStringW(clsid, false);
	wchar_t buf[128] = {};
	DWORD size = sizeof(buf);
	DWORD type = 0;
	LSTATUS st = RegGetValueW(HKEY_LOCAL_MACHINE, key.c_str(), L"RingName", RRF_RT_REG_SZ, &type, buf, &size);
	if (st != ERROR_SUCCESS || buf[0] == L'\0')
		return std::wstring();
	return std::wstring(buf);
}

struct ClassFactory : winrt::implements<ClassFactory, IClassFactory>
{
	GUID _clsid = GUID_NULL;
	std::wstring _ringBaseName;

	ClassFactory(const GUID& clsid, const std::wstring& ringBaseName) :
		_clsid(clsid),
		_ringBaseName(ringBaseName)
	{
	}

	STDMETHODIMP CreateInstance(IUnknown* outer, GUID const& riid, void** result) noexcept final
	{
		RETURN_HR_IF_NULL(E_POINTER, result);
		*result = nullptr;
		if (outer)
			RETURN_HR(CLASS_E_NOAGGREGATION);

		// Ringname und eigener CLSID gehen in die Quelle — damit liest die zweite
		// Kamera ihren eigenen Ring statt des Standardrings.
		auto vcam = winrt::make_self<Activator>(_ringBaseName.c_str(), _clsid);
		RETURN_IF_FAILED(vcam->Initialize());
		auto hr = vcam->QueryInterface(riid, result);
		if (FAILED(hr))
		{
			auto iid = GUID_ToStringW(riid);
			WINTRACE(L"ClassFactory QueryInterface failed on IID %s", iid.c_str());
		}
		return hr;
	}

	STDMETHODIMP LockServer(BOOL) noexcept final
	{
		return S_OK;
	}
};

__control_entrypoint(DllExport)
STDAPI DllCanUnloadNow()
{
	if (winrt::get_module_lock())
	{
		WINTRACE(L"DllCanUnloadNow S_FALSE");
		return S_FALSE;
	}

	winrt::clear_factory_cache();
	WINTRACE(L"DllCanUnloadNow S_OK");
	return S_OK;
}

_Check_return_
STDAPI DllGetClassObject(_In_ REFCLSID rclsid, _In_ REFIID riid, _Outptr_ LPVOID FAR* ppv)
{
	WINTRACE(L"DllGetClassObject rclsid:%s riid:%s", GUID_ToStringW(rclsid).c_str(), GUID_ToStringW(riid).c_str());
	{
		wchar_t exe[MAX_PATH] = {};
		GetModuleFileNameW(nullptr, exe, MAX_PATH);
		VcamLog("DllGetClassObject: Anfrage von '%S' (PID %lu)", exe, GetCurrentProcessId());
	}
	RETURN_HR_IF_NULL(E_POINTER, ppv);
	*ppv = nullptr;

	const VcamSource* source = FindSource(rclsid);
	if (source == nullptr)
	{
		VcamLog("DllGetClassObject: unbekannter CLSID %S", GUID_ToStringW(rclsid).c_str());
		RETURN_HR(E_NOINTERFACE);
	}

	std::wstring ring = ReadRingNameOverride(rclsid);
	if (ring.empty())
		ring = source->defaultRing;
	VcamLog("DllGetClassObject: Quelle '%S' (%S), Ring '%S'",
		source->friendlyName, GUID_ToStringW(rclsid).c_str(), ring.c_str());

	return winrt::make_self<ClassFactory>(rclsid, ring)->QueryInterface(riid, ppv);
}

using registry_key = winrt::handle_type<registry_traits>;

STDAPI DllRegisterServer()
{
	std::wstring exePath = wil::GetModuleFileNameW(_hModule).get();
	WINTRACE(L"DllRegisterServer '%s'", exePath.c_str());
	// note: a vcam *must* be registered in HKEY_LOCAL_MACHINE
	// for the frame server to be able to talk with it.
	// Beide CLSIDs registrieren: jeder liest seinen eigenen Ring.
	for (const auto& source : kSources)
	{
		auto id = GUID_ToStringW(source.clsid, false);
		std::wstring serverPath = L"Software\\Classes\\CLSID\\" + id + L"\\InprocServer32";

		registry_key key;
		RETURN_IF_WIN32_ERROR(RegWriteKey(HKEY_LOCAL_MACHINE, serverPath.c_str(), key.put()));
		RETURN_IF_WIN32_ERROR(RegWriteValue(key.get(), nullptr, exePath));
		RETURN_IF_WIN32_ERROR(RegWriteValue(key.get(), L"ThreadingModel", L"Both"));
		key.close();

		// Standard-Ring am CLSID hinterlegen: sichtbar und aenderbar, ohne dass
		// dafuer Code neu gebaut werden muss.
		std::wstring clsidKey = L"Software\\Classes\\CLSID\\" + id;
		registry_key ringKey;
		RETURN_IF_WIN32_ERROR(RegWriteKey(HKEY_LOCAL_MACHINE, clsidKey.c_str(), ringKey.put()));
		RETURN_IF_WIN32_ERROR(RegWriteValue(ringKey.get(), L"RingName", source.defaultRing));

		VcamLog("registriert: CLSID %S -> %S (Ring '%S')", id.c_str(), exePath.c_str(), source.defaultRing);
	}
	return S_OK;
}

STDAPI DllUnregisterServer()
{
	std::wstring exePath = wil::GetModuleFileNameW(_hModule).get();
	WINTRACE(L"DllUnregisterServer '%s'", exePath.c_str());

	for (const auto& source : kSources)
	{
		auto id = GUID_ToStringW(source.clsid, false);
		std::wstring path = L"Software\\Classes\\CLSID\\" + id;
		RETURN_IF_WIN32_ERROR(RegDeleteTree(HKEY_LOCAL_MACHINE, path.c_str()));
	}
	return S_OK;
}