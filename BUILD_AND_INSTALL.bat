@echo off
setlocal
cd /d "%~dp0"
where msbuild >nul 2>nul
if errorlevel 1 (
  echo [NOVA] MSBuild not found.
  echo Install Visual Studio 2022 Build Tools with .NET Framework 4.8 targeting pack.
  pause
  exit /b 1
)
if not exist "lib\ScriptHookVDotNet3.dll" (
  echo [NOVA] Missing lib\ScriptHookVDotNet3.dll
  pause
  exit /b 1
)
echo [NOVA] Building NOVA TRAINER ULTRA...
msbuild "NOVA_TRAINER_ULTRA.csproj" /t:Build /p:Configuration=Release
if errorlevel 1 (
  echo [NOVA] Build failed. Check the errors above.
  pause
  exit /b 1
)
set "GAME_SCRIPTS=%~dp0..\"
if not exist "%GAME_SCRIPTS%" mkdir "%GAME_SCRIPTS%"
copy /Y "bin\Release\net48\NOVA_TRAINER_ULTRA.dll" "%GAME_SCRIPTS%NOVA_TRAINER_ULTRA.dll" >nul
if errorlevel 1 (
  echo [NOVA] Could not copy DLL to GTA V scripts folder.
  pause
  exit /b 1
)
echo.
echo [NOVA] SUCCESS!
echo Installed: %GAME_SCRIPTS%NOVA_TRAINER_ULTRA.dll
echo Start GTA V Legacy Story Mode and press F7.
pause
