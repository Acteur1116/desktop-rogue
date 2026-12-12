@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo .NET Framework compiler missing. Use the .NET 8 SDK instead.
    exit /b 1
)
if not exist bin mkdir bin
set "FLAGS=/nologo /codepage:65001 /optimize+ /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Core.dll"
"%CSC%" %FLAGS% /target:winexe /out:bin\DesktopRogue.exe src\DesktopRogue\*.cs
if errorlevel 1 exit /b 1
if /i "%~1"=="test" (
    "%CSC%" %FLAGS% /target:exe /main:DesktopRogue.Checks /out:bin\Checks.exe src\DesktopRogue\*.cs tests\Checks.cs
    if errorlevel 1 exit /b 1
    bin\Checks.exe
    if errorlevel 1 exit /b 1
)
echo Ready: bin\DesktopRogue.exe
