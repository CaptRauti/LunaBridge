@echo off
rem LunaBridge installieren / install LunaBridge - fordert automatisch Administratorrechte an
rem requests administrator rights automatically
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
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -Verb RunAs -FilePath '%~f0' -ArgumentList '--elevated'"
exit /b

:run
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%PS1%" %*
set "RC=%errorlevel%"
echo.
if "%RC%"=="0" (
  if /i "%LC%"=="de" echo LunaBridge ist installiert.
  if /i not "%LC%"=="de" echo LunaBridge is installed.
) else (
  if /i "%LC%"=="de" echo Mit Fehlern beendet - siehe install.log oben bzw. unter C:\ProgramData\LunaBridge.
  if /i not "%LC%"=="de" echo Finished with errors - see install.log above or at C:\ProgramData\LunaBridge.
)
pause
exit /b %RC%
