@echo off
setlocal
cd /d "%~dp0.."
if not exist builds mkdir builds
set "EDITOR=%CD%\.tools\Unity6\Editor\Unity.exe"
if not exist "%EDITOR%" exit /b 1
"%EDITOR%" -batchmode -quit -projectPath "%CD%\Shoushan" -executeMethod Build.Windows -logFile "%CD%\builds\unity.log"
if errorlevel 1 (
  echo Build failed. See builds\unity.log
  exit /b 1
)
echo Tests and Windows build passed.
start "" "%CD%\builds\Unity\Shoushan.exe"
