@echo off
rem Per-user COM registration for the LunaBridge virtual camera (no elevation).
rem COM merges HKCU\Software\Classes into HKCR, so the DirectShow device
rem enumerator sees the filter without a machine-wide regsvr32.
setlocal
set AX=%~1
if "%AX%"=="" set AX=%~dp0build\lunabridge_virtualcam.ax
for %%I in ("%AX%") do set AX=%%~fI
if not exist "%AX%" ( echo [register-user] missing %AX% & exit /b 1 )
set CLSID={7C1B5A10-9F3E-4A11-9D6B-2A1122334455}
set CAT={860BB310-5D01-11d0-BD3B-00A0C911CE86}

reg add "HKCU\Software\Classes\CLSID\%CLSID%" /ve /d "LunaBridge Virtual Camera" /f
reg add "HKCU\Software\Classes\CLSID\%CLSID%\InprocServer32" /ve /d "%AX%" /f
reg add "HKCU\Software\Classes\CLSID\%CLSID%\InprocServer32" /v ThreadingModel /d "Both" /f
reg add "HKCU\Software\Classes\CLSID\%CAT%\Instance\%CLSID%" /v CLSID /d "%CLSID%" /f
reg add "HKCU\Software\Classes\CLSID\%CAT%\Instance\%CLSID%" /v FriendlyName /d "LunaBridge Virtual Camera" /f
reg add "HKCU\Software\Classes\CLSID\%CAT%\Instance\%CLSID%" /v Merit /t REG_DWORD /d 0x00200000 /f
echo [register-user] %AX%
