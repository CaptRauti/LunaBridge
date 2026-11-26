@echo off
rem Build the DirectShow base classes (vendored, Microsoft Windows-classic-samples)
rem into a static library used by the LunaBridge virtual camera filter.
setlocal
set VCVARS="C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\VC\Auxiliary\Build\vcvars64.bat"
call %VCVARS% >nul 2>&1
if errorlevel 1 ( echo [build] vcvars64 failed & exit /b 1 )

cd /d "%~dp0"
if not exist build mkdir build
cd build
if exist baseclasses.lib del baseclasses.lib

echo [build] compiling base classes ...
del /q srcs.rsp 2>nul
dir /b /s "..\..\baseclasses\*.cpp" > srcs.rsp
rem dllsetup.cpp is excluded: the filter provides its own DllRegisterServer/DllUnregisterServer
findstr /v /i /c:"dllsetup.cpp" srcs.rsp > srcs2.rsp
type srcs2.rsp

cl /nologo /c /EHsc /W3 /O2 /MT /D_WIN32_WINNT=0x0601 /DUNICODE /D_UNICODE /I "..\..\baseclasses" @srcs2.rsp 1> baseclasses.log 2>&1
if errorlevel 1 (
  echo [build] base classes FAILED - see native\LunaBridge.VirtualCam\build\baseclasses.log
  findstr /C:"error" baseclasses.log
  exit /b 1
)
lib /nologo /out:baseclasses.lib *.obj 1>> baseclasses.log 2>&1
if errorlevel 1 ( echo [build] lib failed & findstr /C:"error" baseclasses.log & exit /b 1 )
echo [build] baseclasses.lib OK
exit /b 0
