@echo off
setlocal EnableExtensions
cd /d "%~dp0"
set "ROOT=%~dp0"
set "OUT=%ROOT%bin\Release\net48\NOVA_TRAINER_ULTRA.dll"
echo [NOVA] Searching for MSBuild...
set "MSBUILD="
where vswhere >nul 2>nul
if not errorlevel 1 (
  for /f "usebackq delims=" %%I in (`vswhere -latest -products * -requires Microsoft.Component.MSBuild -property installationPath`) do (
    if exist "%%I\MSBuild\Current\Bin\MSBuild.exe" set "MSBUILD=%%I\MSBuild\Current\Bin\MSBuild.exe"
  )
)
if not defined MSBUILD (
  for /f "delims=" %%M in ('where msbuild 2^>nul') do if not defined MSBUILD set "MSBUILD=%%M"
)
if not defined MSBUILD (
  echo [NOVA] MSBuild not found. Install Visual Studio Build Tools with .NET Framework 4.8 Targeting Pack.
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
  echo [NOVA] Build output missing: %OUT%
  pause
  exit /b 1
)
echo.
echo [NOVA] BUILD SUCCESSFUL
echo DLL: "%OUT%"
echo Copy this DLL to the GTA V Legacy scripts folder.
pause
