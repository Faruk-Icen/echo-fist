@echo off
setlocal
set "editor=%LOCALAPPDATA%\Unity\Hub\Editor\6000.3.31f1\Editor\Unity.exe"
if not exist "%editor%" set "editor=%ProgramFiles%\Unity\Hub\Editor\6000.3.31f1\Editor\Unity.exe"
if not exist "%editor%" (
  echo Install Unity 6000.3.31f1 with Android Build Support in Unity Hub.
  pause
  exit /b 1
)
start "" "%editor%" -projectPath "%~dp0EchoFist" -buildTarget Android
