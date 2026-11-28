#include "pch.h"
#include "VcamLog.h"

#include <cstdarg>
#include <cstdio>

namespace
{
	// Eigene Datei pro Prozess: die Media Source wird in verschiedene Prozesse
	// geladen (Frame-Server als LocalService, Kamera-App als Benutzer) und eine
	// gemeinsame Datei wuerde sich gegenseitig abschneiden.
	// C:\Users\Public ist als einziger Ort von jedem Konto aus beschreibbar.
	const char* const kLogDir = "C:\\Users\\Public\\LunaBridge";

	INIT_ONCE g_once = INIT_ONCE_STATIC_INIT;
	CRITICAL_SECTION g_lock;
	FILE* g_file = nullptr;

	BOOL CALLBACK InitLog(PINIT_ONCE, PVOID, PVOID*)
	{
		InitializeCriticalSection(&g_lock);
		CreateDirectoryA(kLogDir, nullptr);

		char path[MAX_PATH] = {};
		sprintf_s(path, "%s\\lunasource_%lu.log", kLogDir, GetCurrentProcessId());
		// _SH_DENYNO: das Log bleibt auch waehrend des Schreibens lesbar.
		g_file = _fsopen(path, "w", _SH_DENYNO);
		if (!g_file)
		{
			// Notnagel: temporaeres Verzeichnis des jeweiligen Kontos
			char tmp[MAX_PATH] = {};
			if (GetTempPathA(MAX_PATH, tmp))
			{
				sprintf_s(path, "%slunasource_%lu.log", tmp, GetCurrentProcessId());
				g_file = _fsopen(path, "w", _SH_DENYNO);
			}
		}

		if (g_file)
		{
			wchar_t exe[MAX_PATH] = {};
			GetModuleFileNameW(nullptr, exe, MAX_PATH);
			SYSTEMTIME st{};
			GetLocalTime(&st);
			fprintf(g_file, "=== LunaBridgeMediaSource in '%S' (PID %lu), Start %04d-%02d-%02d %02d:%02d:%02d ===\n",
				exe, GetCurrentProcessId(), st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
			fflush(g_file);
		}
		return TRUE;
	}
}

void VcamLog(const char* format, ...)
{
	InitOnceExecuteOnce(&g_once, InitLog, nullptr, nullptr);
	if (!g_file)
		return;

	char line[1024];
	va_list args;
	va_start(args, format);
	_vsnprintf_s(line, _TRUNCATE, format, args);
	va_end(args);

	SYSTEMTIME st{};
	GetLocalTime(&st);

	EnterCriticalSection(&g_lock);
	fprintf(g_file, "%02d:%02d:%02d.%03d  %s\n", st.wHour, st.wMinute, st.wSecond, st.wMilliseconds, line);
	fflush(g_file);
	LeaveCriticalSection(&g_lock);
}
