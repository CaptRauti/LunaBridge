@echo off
rem Build the dsdump diagnostic helper.
setlocal
set VCVARS="C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\VC\Auxiliary\Build\vcvars64.bat"
call %VCVARS% >nul 2>&1
if errorlevel 1 ( echo vcvars64 failed & exit /b 1 )
cd /d "%~dp0"
if not exist build mkdir build
cd build
cl /nologo /EHsc /W3 /MT /D_WIN32_WINNT=0x0601 /DUNICODE /D_UNICODE ^
   ..\dsdump.cpp /Fe:dsdump.exe /Fo:dsdump.obj /link strmiids.lib ole32.lib oleaut32.lib user32.lib 1> dsdump.log 2>&1
if errorlevel 1 ( echo dsdump build FAILED & findstr /C:"error" dsdump.log & exit /b 1 )
echo dsdump.exe OK
