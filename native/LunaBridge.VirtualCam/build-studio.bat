@echo off
setlocal
cd /d "%~dp0" || exit /b 1
if not exist build\baseclasses.lib (call build_baseclasses.bat || exit /b 1)
cd /d "%~dp0" || exit /b 1
call "C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\VC\Auxiliary\Build\vcvars64.bat" >nul || exit /b 1
if not exist build\studio mkdir build\studio
cd build\studio || exit /b 1
set FLAGS=/nologo /EHsc /W3 /O2 /MT /D_WIN32_WINNT=0x0601 /DUNICODE /D_UNICODE /I..\..\..\baseclasses
set LIBS=..\baseclasses.lib strmiids.lib ole32.lib oleaut32.lib uuid.lib winmm.lib advapi32.lib user32.lib gdi32.lib
for %%i in (PROGRAM BACKGROUND) do (
  cl %FLAGS% /DLB_%%i /LD /Fo%%i.obj ..\..\LunaBridgeVirtualCam.cpp /link /OUT:lunabridge_%%i.ax /DEF:..\..\LunaBridgeVirtualCam.def %LIBS% || exit /b 1
)
if /i not "%~1"=="test" exit /b 0
rem Also link the default variant in isolation, never via build.bat's target rotation.
cl %FLAGS% /LD /FoDefaultCheck.obj ..\..\LunaBridgeVirtualCam.cpp /link /OUT:DefaultCheck.ax /DEF:..\..\LunaBridgeVirtualCam.def %LIBS% || exit /b 1
cl %FLAGS% ..\..\StudioTest.cpp /link %LIBS% || exit /b 1
StudioTest.exe
exit /b %errorlevel%
