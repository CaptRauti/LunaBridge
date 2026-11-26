@echo off
rem Register the LunaBridge virtual camera (requires elevation).
regsvr32 /s "%~dp0build\lunabridge_virtualcam.ax"
echo regsvr32 exit=%errorlevel%
