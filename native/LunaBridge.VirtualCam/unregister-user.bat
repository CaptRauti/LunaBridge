@echo off
rem Remove the per-user registration created by register-user.bat.
set CLSID={7C1B5A10-9F3E-4A11-9D6B-2A1122334455}
set CAT={860BB310-5D01-11d0-BD3B-00A0C911CE86}
reg delete "HKCU\Software\Classes\CLSID\%CAT%\Instance\%CLSID%" /f 2>nul
reg delete "HKCU\Software\Classes\CLSID\%CLSID%" /f 2>nul
echo [unregister-user] done
