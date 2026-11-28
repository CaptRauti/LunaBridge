@echo off
rem LunaBridge entfernen / uninstall LunaBridge - fordert automatisch Administratorrechte an
rem requests administrator rights automatically
rem Mit "Uninstall.cmd purge" werden auch Logs und Einstellungen geloescht.
rem With "Uninstall.cmd purge" logs and settings are removed as well.
setlocal EnableExtensions
set "PS1=%~dp0Install-LunaBridge.ps1"

rem --- Sprache / language: deutsch nur bei deutscher Windows-Anzeige ---
set "LC=en"
for /f "delims=" %%L in ('powershell.exe -NoProfile -Command "[System.Globalization.CultureInfo]::CurrentUICulture.TwoLetterISOLanguageName" 2^>nul') do set "LC=%%L"
if /i not "%LC%"=="de" set "LC=en"

if /i "%~1"=="--elevated" goto :run

net session >nul 2>&1
if %errorlevel% equ 0 goto :run

if /i "%LC%"=="de" echo Administratorrechte werden angefordert - bitte die UAC-Abfrage bestaetigen ...
if /i not "%LC%"=="de" echo Requesting administrator rights - please confirm the UAC prompt ...
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -Verb RunAs -FilePath '%~f0' -ArgumentList '--elevated %1'"
exit /b

:run
set "EXTRA="
if /i "%~1"=="purge" set "EXTRA=-Purge"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%PS1%" -Uninstall %EXTRA%
echo.
if /i "%LC%"=="de" echo Der Dienst, die Kamera-Registrierungen und die Verknuepfungen sind entfernt.
if /i not "%LC%"=="de" echo Service, camera registrations and shortcuts have been removed.
pause
