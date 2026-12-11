NOVA TRAINER ULTRA 1.1 — GTA V LEGACY
NOVA CYBER | MENU KEY: F7 | STORY MODE ONLY

OIV INSTALL LOCATION:
GTA V\scripts\NOVA_TRAINER_ULTRA_BUILD\

This OIV package installs:
- trainer C# source
- project file
- the ScriptHookVDotNet3.dll you supplied, stored only as a local build reference
- BUILD_AND_INSTALL.bat

IMPORTANT:
This package does not yet contain a compiled NOVA_TRAINER_ULTRA.dll.
The current execution environment has no MSBuild/.NET compiler, so a genuine
Windows plugin DLL cannot be compiled here. The supplied API assembly is not
the trainer itself.

TO BUILD ON YOUR PC:
1. Install Visual Studio 2022 Build Tools with ".NET desktop build tools"
   and the .NET Framework 4.8 Developer/Targeting Pack.
2. In OpenIV, install this OIV to the GTA V Legacy game folder.
3. Open GTA V\scripts\NOVA_TRAINER_ULTRA_BUILD\
4. Run BUILD_AND_INSTALL.bat.
5. It builds and copies NOVA_TRAINER_ULTRA.dll into GTA V\scripts\
6. Launch Story Mode and press F7.

Prerequisites in GTA V root: Script Hook V and ScriptHookVDotNet 3 already installed.
Do not use in GTA Online.
