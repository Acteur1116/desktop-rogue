@echo off
setlocal
cd /d "%~dp0"
if not defined UNITY_EDITOR set "UNITY_EDITOR=%ProgramFiles%\Unity 2022.3.62f3\Editor\Unity.exe"
if not exist "%UNITY_EDITOR%" set "UNITY_EDITOR=%ProgramFiles%\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe"
if not exist "%UNITY_EDITOR%" (
    echo Set UNITY_EDITOR to the full path of Unity 2022.3.62f3 Unity.exe
    exit /b 1
)
set "TASK=BuildWindows"
if /I "%~1"=="test" set "TASK=Validate"
if not exist Logs mkdir Logs
echo Running %TASK% using Unity. See Logs\%TASK%.log
start "" /wait "%UNITY_EDITOR%" -batchmode -nographics -quit -projectPath "%CD%" -buildTarget Win64 -executeMethod DesktopRogue.ProjectTools.%TASK% -logFile "%CD%\Logs\%TASK%.log"
if errorlevel 1 exit /b 1
echo %TASK% succeeded.
