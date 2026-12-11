@echo off
setlocal EnableExtensions
cd /d "%~dp0"
set "ROOT=%~dp0"
set "OUT=%ROOT%bin\Release\net48\NOVA_TRAINER_ULTRA.dll"
echo [NOVA] Checking build tools...
set "MSBUILD="
for %%M in (
  "%ProgramFiles(x86)%\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
  "%ProgramFiles%\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
  "%ProgramFiles%\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
  "%ProgramFiles%\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
) do if exist %%M set "MSBUILD=%%~M"
if not defined MSBUILD for /f "delims=" %%M in ('where msbuild 2^>nul') do if not defined MSBUILD set "MSBUILD=%%M"
if not defined MSBUILD (
  echo [NOVA] MSBuild not found. Install Visual Studio 2022 Build Tools + .NET Framework 4.8 Targeting Pack.
  pause
  exit /b 1
)
if not exist "lib\ScriptHookVDotNet3.dll" (
  echo [NOVA] Missing lib\ScriptHookVDotNet3.dll
  pause
  exit /b 1
)
echo [NOVA] Using: "%MSBUILD%"
"%MSBUILD%" "NOVA_TRAINER_ULTRA.csproj" /t:Rebuild /p:Configuration=Release /p:Platform=x64
if errorlevel 1 (
  echo [NOVA] Build failed. Read the compiler errors above.
  pause
  exit /b 1
)
if not exist "%OUT%" (
  echo [NOVA] Build succeeded but DLL was not found at %OUT%
  pause
  exit /b 1
)
set "GAME_ROOT=%~dp0.."
set "GAME_SCRIPTS=%GAME_ROOT%\scripts"
if not exist "%GAME_SCRIPTS%" mkdir "%GAME_SCRIPTS%"
copy /Y "%OUT%" "%GAME_SCRIPTS%\NOVA_TRAINER_ULTRA.dll" >nul
if errorlevel 1 (
  echo [NOVA] DLL built but copy failed. Copy it manually to GTA V\scripts\
  pause
  exit /b 1
)
echo.
echo [NOVA] BUILD SUCCESSFUL
echo Installed: "%GAME_SCRIPTS%\NOVA_TRAINER_ULTRA.dll"
echo Launch GTA V Legacy Story Mode and press F7.
pause