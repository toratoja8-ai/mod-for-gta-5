NOVA TRAINER ULTRA 1.1 — GTA V LEGACY
NOVA CYBER | F7 | STORY MODE ONLY

AUTOMATYCZNA KOMPILACJA:
1. Otwórz repozytorium na GitHub i przejdź do Actions.
2. Wybierz workflow "Build NOVA TRAINER ULTRA".
3. Po zakończeniu Success pobierz artefakt NOVA-TRAINER-ULTRA.
4. Rozpakuj artefakt i skopiuj NOVA_TRAINER_ULTRA.dll do GTA V Legacy\scripts\.
5. Upewnij się, że ScriptHookVDotNet 3 jest poprawnie zainstalowany w katalogu gry.
6. Uruchom Story Mode i naciśnij F7.

LOKALNA KOMPILACJA:
- Wymagany Visual Studio Build Tools z MSBuild oraz .NET Framework 4.8 Targeting Pack.
- Sprawdź, czy lib\ScriptHookVDotNet3.dll istnieje.
- Uruchom BUILD_AND_INSTALL.bat z folderu repozytorium.
- Po kompilacji skrypt poda lokalizację DLL. Skopiuj ją do GTA V Legacy\scripts\.

UWAGA:
Biblioteka w lib jest referencją kompilacyjną (Copy Local=false); nie zastępuje
instalacji ScriptHookVDotNet 3 w katalogu gry. Używaj wyłącznie w Story Mode,
nie w GTA Online.