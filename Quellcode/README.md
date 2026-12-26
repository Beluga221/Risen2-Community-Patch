# Risen 2 Community-Patch · Quellcode

Die [Anleitung mit allen Spielkorrekturen](https://github.com/Beluga221/Risen2-Community-Patch#installation) enthält den Download, die Liste der Steam-Erfolge und Hinweise zur Deinstallation. Im ZIP liegen die beiden Textdateien `Liesmich.txt` und `Spielkorrekturen.txt` direkt neben dem Setup.

## Für die Entwicklung

Für den Build werden Visual Studio C++ Build Tools, ein Windows SDK mit x86-Bibliotheken und der C#-Compiler des .NET Frameworks benötigt. Führe die Befehle in PowerShell im Ordner `Quellcode` aus.

```powershell
.\Build.ps1
.\Build.ps1 -Package
```

Der erste Aufruf kompiliert das Spielmodul und prüft Zähler, Profil, Bildrate, Einstellungen und die automatischen Korrekturen. Die Tests für Pistolen und Unterricht verwenden simulierte Inventare und Lektionsdaten. Der zweite Aufruf erzeugt zusätzlich das Setup und die ZIP-Datei samt Prüfsumme. Der Build prüft den mitgelieferten Loader und seine Lizenz.

## Installation testen

Passe den Beispielpfad an deine Installation an. Das Skript arbeitet mit einer separaten Kopie der benötigten Spieldateien.

```powershell
.\Test-Installation.ps1 -Spielordner 'D:\SteamLibrary\steamapps\common\Risen 2'
```

- Mit `-Python 'C:\Pfad\python.exe'` prüft das Skript zusätzlich die Spieldaten. Der Leser benötigt Python 3.9 oder neuer und verwendet nur die Standardbibliothek.
- Mit `-Vorversion` kannst du eine Liste vertrauenswürdiger früherer Setup-Dateien für Update- und Rücknahmetests angeben.

[Prüfergebnisse und Grenzen der Beta](https://github.com/Beluga221/Risen2-Community-Patch/blob/main/docs/Pruefbericht.md) · [Fehler melden](https://github.com/Beluga221/Risen2-Community-Patch/issues/new/choose)
