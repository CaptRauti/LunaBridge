@echo off
rem Zustandsbericht: braucht keine Administratorrechte und aendert nichts.
rem Prueft Payload/Hashes (falls im selben Ordner) und zeigt danach den Zustand.
setlocal EnableExtensions

echo ===== LunaBridge: Zustand dieses PCs =====
echo.

echo --- Dienst ---
sc.exe query LunaBridge | findstr /i "SERVICE_NAME STATE"
echo.

echo --- Kamera-Registrierungen (HKLM) ---
reg.exe query "HKLM\SOFTWARE\Classes\CLSID\{7C1B5A10-9F3E-4A11-9D6B-2A1122334455}" /ve
reg.exe query "HKLM\SOFTWARE\Classes\CLSID\{9d4e7a21-3c58-4f6b-b17a-2e648d05c39f}" /ve
echo.

echo --- Dateien ---
if exist "C:\ProgramData\LunaBridge\VERSION" (echo Version: & type "C:\ProgramData\LunaBridge\VERSION")
if exist "C:\ProgramData\LunaBridge\lunabridge_virtualcam.ax" (echo Filter:  vorhanden) else (echo Filter:  FEHLT)
if exist "C:\ProgramData\LunaBridge\LunaBridgeMediaSource.dll" (echo MF-DLL:  vorhanden) else (echo MF-DLL:  FEHLT)
if exist "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" (echo ffmpeg:  vorhanden) else (echo ffmpeg:  FEHLT)
echo.

echo --- Dienst-Protokoll (letzte 12 Zeilen) ---
if exist "C:\ProgramData\LunaBridge\service.log" (powershell.exe -NoProfile -Command "Get-Content 'C:\ProgramData\LunaBridge\service.log' -Tail 12") else (echo keine service.log)
echo.

echo --- Payload-Pruefung (DryRun, nur lesend) ---
if exist "%~dp0Install-LunaBridge.ps1" (
  powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install-LunaBridge.ps1" -DryRun
) else (
  echo Install-LunaBridge.ps1 liegt nicht neben dieser Datei - uebersprungen.
)
echo.
pause
