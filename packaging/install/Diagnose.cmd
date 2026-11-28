@echo off
rem Zustandsbericht / status report: braucht keine Administratorrechte und aendert nichts
rem needs no administrator rights and changes nothing
setlocal EnableExtensions

rem --- Sprache / language: deutsch nur bei deutscher Windows-Anzeige ---
set "LC=en"
for /f "delims=" %%L in ('powershell.exe -NoProfile -Command "[System.Globalization.CultureInfo]::CurrentUICulture.TwoLetterISOLanguageName" 2^>nul') do set "LC=%%L"
if /i not "%LC%"=="de" set "LC=en"

if /i "%LC%"=="de" (
  set "H_HEAD===== LunaBridge: Zustand dieses PCs ====="
  set "H_SVC=--- Dienst ---"
  set "H_REG=--- Kamera-Registrierungen (HKLM) ---"
  set "H_FILES=--- Dateien ---"
  set "H_LOG=--- Dienst-Protokoll (letzte 12 Zeilen) ---"
  set "H_PAY=--- Payload-Pruefung (DryRun, nur lesend) ---"
  set "T_OK=vorhanden"
  set "T_MISS=FEHLT"
  set "T_NOLOG=keine service.log"
  set "T_SKIP=Install-LunaBridge.ps1 liegt nicht neben dieser Datei - uebersprungen."
) else (
  set "H_HEAD===== LunaBridge: status of this PC ====="
  set "H_SVC=--- service ---"
  set "H_REG=--- camera registrations (HKLM) ---"
  set "H_FILES=--- files ---"
  set "H_LOG=--- service log (last 12 lines) ---"
  set "H_PAY=--- payload check (dry run, read-only) ---"
  set "T_OK=present"
  set "T_MISS=MISSING"
  set "T_NOLOG=no service.log"
  set "T_SKIP=Install-LunaBridge.ps1 is not next to this file - skipped."
)

echo %H_HEAD%
echo.

echo %H_SVC%
sc.exe query LunaBridge | findstr /i "SERVICE_NAME STATE"
echo.

echo %H_REG%
reg.exe query "HKLM\SOFTWARE\Classes\CLSID\{7C1B5A10-9F3E-4A11-9D6B-2A1122334455}" /ve
reg.exe query "HKLM\SOFTWARE\Classes\CLSID\{9d4e7a21-3c58-4f6b-b17a-2e648d05c39f}" /ve
echo.

echo %H_FILES%
if exist "C:\ProgramData\LunaBridge\VERSION" (echo Version: & type "C:\ProgramData\LunaBridge\VERSION")
if exist "C:\ProgramData\LunaBridge\lunabridge_virtualcam.ax" (echo Filter:  %T_OK%) else (echo Filter:  %T_MISS%)
if exist "C:\ProgramData\LunaBridge\LunaBridgeMediaSource.dll" (echo MF-DLL:  %T_OK%) else (echo MF-DLL:  %T_MISS%)
if exist "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" (echo ffmpeg:  %T_OK%) else (echo ffmpeg:  %T_MISS%)
echo.

echo %H_LOG%
if exist "C:\ProgramData\LunaBridge\service.log" (powershell.exe -NoProfile -Command "Get-Content 'C:\ProgramData\LunaBridge\service.log' -Tail 12") else (echo %T_NOLOG%)
echo.

echo %H_PAY%
if exist "%~dp0Install-LunaBridge.ps1" (
  powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install-LunaBridge.ps1" -DryRun
) else (
  echo %T_SKIP%
)
echo.
pause
