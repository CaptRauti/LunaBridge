@echo off
rem Build lunabridge_virtualcam.ax (DirectShow virtual camera source filter).
setlocal
set VCVARS="C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\VC\Auxiliary\Build\vcvars64.bat"
call %VCVARS% >nul 2>&1
if errorlevel 1 ( echo [build] vcvars64 failed & exit /b 1 )

cd /d "%~dp0"

if not exist build\baseclasses.lib (
  call build_baseclasses.bat || exit /b 1
)

if not exist build mkdir build
cd build

set OUT=%~1
if "%OUT%"=="" set OUT=lunabridge_virtualcam.ax
call :freetarget "%OUT%"
if errorlevel 1 ( echo [build] no free output name & exit /b 1 )
set OUT=%FREE%

echo [build] compiling filter ...
cl /nologo /c /EHsc /W3 /O2 /MT /D_WIN32_WINNT=0x0601 /DUNICODE /D_UNICODE ^
   /I "..\..\baseclasses" ..\LunaBridgeVirtualCam.cpp 1> cam.log 2>&1
if errorlevel 1 (
  echo [build] compile FAILED
  findstr /C:"error" cam.log
  exit /b 1
)

echo [build] linking ...
link /nologo /DLL /OUT:%OUT% /DEF:..\LunaBridgeVirtualCam.def ^
   LunaBridgeVirtualCam.obj baseclasses.lib strmiids.lib ole32.lib oleaut32.lib uuid.lib ^
   winmm.lib advapi32.lib user32.lib gdi32.lib 1>> cam.log 2>&1
if errorlevel 1 (
  echo [build] link FAILED
  findstr /C:"error" cam.log
  exit /b 1
)

echo [build] OUT=%CD%\%OUT%
exit /b 0

rem ---------------------------------------------------------------------------
rem :freetarget <name> - return a name we can actually write. A browser that has
rem enumerated the video devices keeps the .ax loaded, which locks the old file;
rem in that case rotate to lunabridge_virtualcam_rN.ax.
:freetarget
set FREE=%~1
if not exist "%FREE%" exit /b 0
del "%FREE%" >nul 2>&1
if not exist "%FREE%" exit /b 0
set /a N=2
:ft_loop
set CAND=lunabridge_virtualcam_r%N%.ax
if not exist "%CAND%" ( set FREE=%CAND% & exit /b 0 )
del "%CAND%" >nul 2>&1
if not exist "%CAND%" ( set FREE=%CAND% & exit /b 0 )
set /a N+=1
if %N% LEQ 30 goto ft_loop
exit /b 1
