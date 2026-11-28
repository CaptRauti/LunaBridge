@echo off
rem LunaBridge installieren - fordert automatisch Administratorrechte an.
setlocal EnableExtensions
set "PS1=%~dp0Install-LunaBridge.ps1"

if /i "%~1"=="--elevated" goto :run

net session >nul 2>&1
if %errorlevel% equ 0 goto :run

echo Administratorrechte werden angefordert - bitte die UAC-Abfrage bestaetigen ...
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -Verb RunAs -FilePath '%~f0' -ArgumentList '--elevated'"
exit /b

:run
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%PS1%" %*
set "RC=%errorlevel%"
echo.
if "%RC%"=="0" (echo LunaBridge ist installiert.) else (echo Mit Fehlern beendet - siehe install.log oben bzw. unter C:\ProgramData\LunaBridge.)
pause
exit /b %RC%
