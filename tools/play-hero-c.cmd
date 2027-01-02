@echo off
setlocal
cd /d "%~dp0.."
if not exist "builds\Unity\Shoushan.exe" (
    echo Build the Windows player with tools\build-unity.cmd first.
    pause
    exit /b 1
)
if not exist "art\hero-v2\c\east.png" (
    echo Missing art\hero-v2\c\east.png
    pause
    exit /b 1
)
start "" "builds\Unity\Shoushan.exe" -heroC -logFile "%CD%\builds\hero-play.log"
