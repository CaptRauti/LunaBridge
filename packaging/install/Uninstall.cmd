@echo off
rem LunaBridge entfernen - fordert automatisch Administratorrechte an.
rem Mit "Uninstall.cmd purge" werden auch Logs und Einstellungen geloescht.
setlocal EnableExtensions
set "PS1=%~dp0Install-LunaBridge.ps1"

if /i "%~1"=="--elevated" goto :run

net session >nul 2>&1
if %errorlevel% equ 0 goto :run

echo Administratorrechte werden angefordert - bitte die UAC-Abfrage bestaetigen ...
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -Verb RunAs -FilePath '%~f0' -ArgumentList '--elevated %1'"
exit /b

:run
set "EXTRA="
if /i "%~1"=="purge" set "EXTRA=-Purge"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%PS1%" -Uninstall %EXTRA%
echo.
echo Der Dienst, die Kamera-Registrierungen und die Verknuepfungen sind entfernt.
pause
