@echo off
rem LunaBridge - zweite Kamera einrichten / set up the second camera
rem Eigener Dienst auf einem zweiten WLAN-Adapter (Kamera 2 = "LunaBridge 2").
setlocal EnableExtensions
set "PS1=%~dp0install-lunabridge2.ps1"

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
if /i "%LC%"=="de" echo Der zweite WLAN-Adapter muss bereits mit dem WLAN der zweiten Kamera verbunden sein.
if /i "%LC%"=="de" echo Den Adapter-Index zeigt der LunaBridge-Client (Zeile "WLAN-Adapter") oder: netsh interface ipv4 show interfaces
if /i not "%LC%"=="de" echo The second Wi-Fi adapter must already be joined to the second camera's network.
if /i not "%LC%"=="de" echo The adapter index is shown by the LunaBridge client ("Wi-Fi adapter" row) or: netsh interface ipv4 show interfaces
set "IFIDX="
set /p "IFIDX=Adapter-Index / adapter index (Enter = 46): "
if not defined IFIDX set "IFIDX=46"

rem SSID der zweiten Kamera: damit der Dienst sie beim Start selbst verbindet. Leer = ableiten.
set "WSSID="
if /i "%LC%"=="de" set /p "WSSID=SSID der zweiten Kamera (Enter = automatisch aus den gespeicherten Profilen): "
if /i not "%LC%"=="de" set /p "WSSID=Second camera SSID (Enter = derive from saved profiles): "

if defined WSSID (
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%PS1%" -IfIndex %IFIDX% -WlanSsid "%WSSID%"
) else (
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%PS1%" -IfIndex %IFIDX%
)
set "RC=%errorlevel%"
echo.
if /i "%LC%"=="de" echo Fertig. Die zweite Kamera erscheint als "LunaBridge 2 Virtual Camera".
if /i not "%LC%"=="de" echo Done. The second camera shows up as "LunaBridge 2 Virtual Camera".
pause
exit /b %RC%
