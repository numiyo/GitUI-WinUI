@echo off
chcp 65001 >nul
cd /d "%~dp0"
set DOTNET=%USERPROFILE%\.dotnet8\dotnet.exe
if not exist "%DOTNET%" set DOTNET=dotnet
"%DOTNET%" build GitUIWinUI\GitUIWinUI.csproj -c Debug -p:Platform=x64 -v:minimal
if errorlevel 1 (
  echo [ERROR] build failed
  pause
  exit /b 1
)
start "" "GitUIWinUI\bin\x64\Debug\net8.0-windows10.0.26100\win-x64\GitUIWinUI.exe"