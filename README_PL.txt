NOVA TRAINER ULTRA 1.1 — GTA V LEGACY
NOVA CYBER | F7 | STORY MODE ONLY

WYMAGANIA:
- GTA V Legacy PC
- Script Hook V
- ScriptHookVDotNet 3
- Visual Studio 2022 Build Tools z .NET Framework 4.8 Targeting Pack (lokalna kompilacja)

LOKALNA KOMPILACJA:
1. Rozpakuj całe repozytorium do katalogu wewnątrz folderu GTA V Legacy.
2. Sprawdź, czy lib\ScriptHookVDotNet3.dll istnieje.
3. Uruchom BUILD_AND_INSTALL.bat.
4. Skrypt wykrywa MSBuild, kompiluje x64 Release i kopiuje DLL do GTA V\scripts\.
5. Uruchom Story Mode i naciśnij F7.

AUTOMATYCZNA KOMPILACJA:
GitHub Actions uruchamia się po push do main lub ręcznie przez Actions.
Artefakt NOVA-TRAINER-ULTRA zawiera skompilowany DLL. Pobierz ZIP artefaktu
z zakończonego pomyślnie workflow i skopiuj DLL do GTA V\scripts\.

UWAGA:
Repozytorium przechowuje ScriptHookVDotNet3.dll jako referencję do kompilacji.
Plik jest ustawiony jako Private=false, więc nie jest kopiowany do outputu.
Do uruchomienia moda potrzebujesz zgodnej instalacji ScriptHookVDotNet 3 w
głównym folderze gry. Nie używaj trainera w GTA Online.