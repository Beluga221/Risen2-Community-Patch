# Risen 2 Community-Patch · Quellcode

Die [Anleitung mit allen Spielkorrekturen](https://github.com/Beluga221/Risen2-Community-Patch#installation) enthält den Download, die Liste der Steam-Erfolge und Hinweise zur Deinstallation. Im ZIP liegen die beiden Textdateien `Liesmich.txt` und `Spielkorrekturen.txt` direkt neben dem Setup.

## Für die Entwicklung

Der [Windows-Build](https://github.com/Beluga221/Risen2-Community-Patch/actions/workflows/windows.yml) prüft den Patch auf GitHub ohne installierte Spieldateien. Die [Code signing policy](https://github.com/Beluga221/Risen2-Community-Patch/blob/main/docs/Code-signing-policy.md) beschreibt den Status der veröffentlichten Pakete. Die [Einrichtung für SignPath](https://github.com/Beluga221/Risen2-Community-Patch/blob/main/.github/signpath/README.md) enthält den Ablauf für die Freigabe.

Der eigene Code steht unter der [MIT-Lizenz](../LICENSE). Für den ASI-Loader gilt die [beigelegte Lizenz von ThirteenAG](../Ultimate-ASI-Loader-LICENSE.txt).

Für den Build werden Visual Studio C++ Build Tools, ein Windows SDK mit x86-Bibliotheken und .NET Framework 4.7.2 oder neuer mit WPF und C#-Compiler benötigt. Führe die Befehle in PowerShell im Ordner `Quellcode` aus.

```powershell
.\Build.ps1
.\Build.ps1 -Package
```

Der erste Aufruf kompiliert das Spielmodul und prüft Zähler, Profil, Bildrate, Einstellungen und die automatischen Korrekturen. Die Tests für Pistolen und Unterricht verwenden simulierte Inventare und Lektionsdaten. Der zweite Aufruf erzeugt zusätzlich das Setup und die ZIP-Datei samt Prüfsumme. Der Build prüft den mitgelieferten Loader und seine Lizenz.

Die Entwicklungsversion des Setups trägt die Dateiversion 0.5.1.1. Die Anzeige im Fenster bezieht sich auf den Community-Patch 0.5.1. Der Paketbau erzeugt `Risen2-Community-Patch-0.5.1.1.zip`. Die öffentlichen Downloads liegen unter [Releases](https://github.com/Beluga221/Risen2-Community-Patch/releases).

Das Setup erkennt zwei geprüfte Ausgaben des Spielmoduls aus identischen 0.5.0-Quellen. Der bisherige Download und der GitHub-Build verwenden unterschiedliche Windows-SDKs. Bei der Prüfung einer vorhandenen Installation bleibt die jeweilige Datei erhalten. Eine unbekannte Prüfsumme blockiert weiterhin die Änderung.

Die Oberfläche liegt in `setup/Patcher.xaml`. Beim Erstellen zeichnet `setup/Harbour.cs` das Küstenmotiv und das Programmsymbol. Das Setup enthält die Oberfläche, die Grafiken und die vollständige Liste aus `Spielkorrekturen.txt`. Die Suche berücksichtigt die Übersetzungen der aktiven Sprache.

## Sprachen

Das Setup liest `Game/Language/@SubtitleLanguage` zuerst aus `ConfigUser.xml` und dann aus `data/ini/ConfigDefault.xml`. Fehlt eine bekannte Textsprache, gilt die Sprache der Windows-Oberfläche. Bei einer anderen Windows-Sprache startet das Setup auf Englisch. Die Auswahl im Fenster gilt bis zum Schließen. Sie schreibt weder in die Spielkonfiguration noch in Steam.

Die acht Flaggen in der Titelleiste sind Vektorgrafiken in `setup/Patcher.xaml`. Die Bezeichnungen wie `Flag.de` entsprechen den Sprachkürzeln in `setup/Localization.cs`. Jede Flagge zeigt den Namen der Sprache als Hinweis an. Der Name ist auch für die Sprachausgabe verfügbar.

`setup/Languages.tsv` enthält die Beschriftungen, Hinweise und die Liste der Korrekturen in acht Sprachen. Die erste Zeile legt die Spaltenfolge fest. Bei Einträgen mit `N.` muss der deutsche Text mit dem entsprechenden Absatz aus `Spielkorrekturen.txt` übereinstimmen. Zeilenumbrüche innerhalb eines Absatzes werden dabei zu Leerzeichen. Die Tests im Paketbau prüfen die Übersetzungen, Platzhalter und die Suche in allen Sprachen mit einem eigenen Testprofil.

Das Setup erzeugt das gemeinsame Textarchiv aus der lokalen Installation. In `items.tab` ändert es genau sieben Beschreibungen von Akandos Diamant. Der russische Eintrag bleibt erhalten. Bei einem vollständigen Update von 0.5.0 mit unveränderten Optionen wechselt nur `data/compiled/strings.p00`. Die Versionsangabe 0.5.0 in `Status.txt` bezeichnet das unveränderte Spielmodul.

## Installation testen

Passe den Beispielpfad an deine Installation an. Das Skript arbeitet mit einer separaten Kopie der benötigten Spieldateien.

```powershell
.\Test-Installation.ps1 -Spielordner 'D:\SteamLibrary\steamapps\common\Risen 2'
```

- Mit `-Python 'C:\Pfad\python.exe'` prüft das Skript zusätzlich die Spieldaten. Der Leser benötigt Python 3.9 oder neuer und verwendet nur die Standardbibliothek.
- Mit `-Vorversion` kannst du eine Liste vertrauenswürdiger früherer Setup-Dateien für Update- und Rücknahmetests angeben.
- Mit `-Oberflaeche` testet das Skript die Fenster der fertig gebauten EXE in fünf Größen. Es verwendet eine eigene Spielkopie und ein leeres Testprofil. Geprüft werden unter anderem die Bestandteile, die Volltextsuche, die Einstellungen, das Abbrechen, das Entfernen und der Schutz fremder Moddateien.

[Sprachtest 0.5.1](https://github.com/Beluga221/Risen2-Community-Patch/blob/main/docs/Sprachen.md) · [Prüfergebnisse und Grenzen der Beta](https://github.com/Beluga221/Risen2-Community-Patch/blob/main/docs/Pruefbericht.md) · [Fehler melden](https://github.com/Beluga221/Risen2-Community-Patch/issues/new/choose)
