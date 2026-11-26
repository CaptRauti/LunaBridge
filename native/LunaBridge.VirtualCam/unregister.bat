@echo off
rem Unregister the LunaBridge virtual camera (requires elevation).
regsvr32 /s /u "%~dp0build\lunabridge_virtualcam.ax"
echo regsvr32 exit=%errorlevel%
