![Risen 2 · Dark Waters · Community-Patch](docs/Community-Patch.png)

# Risen 2 – Dark Waters · Community-Patch

**[0.5.0 Beta herunterladen](https://github.com/Beluga221/Risen2-Community-Patch/releases/tag/v0.5.0-beta)** · [Deutscher Steam-Guide](https://steamcommunity.com/sharedfiles/filedetails/?id=3863719371) · [Installation](#installation) · [Liste der Erfolge](Quellcode/README.md#welche-zähler-bleiben-nach-dem-neustart-erhalten) · [Fehler melden](https://github.com/Beluga221/Risen2-Community-Patch/issues/new/choose)

Du hast 19 Ratten erledigt und nach dem nächsten Spielstart zählt die zwanzigste wieder als erste? Der Patch sichert den Fortschritt bei Sammelerfolgen lokal für dein Steam-Konto. Er korrigiert außerdem Fehler bei Quests, Gegenständen und Lehrern. Nach der Einrichtung startest du das Spiel wie gewohnt über Steam.

**Für Windows und die Steam-Version 1.0.1210.0, Build 11478.** Das ist ein inoffizieller Community-Patch. Andere Spielversionen wurden nicht geprüft. Das Setup ist nicht digital signiert.

## Installation

1. Beende Risen 2. Behalte einen Spielstand auf einem eigenen Speicherplatz. Sichere ein vorhandenes Erfolgsprofil, falls du eine ältere Version verwendest.
2. Lade bei [GitHub Releases](https://github.com/Beluga221/Risen2-Community-Patch/releases/tag/v0.5.0-beta) unter **Assets** die Datei [`Risen2-Community-Patch-0.5.0.zip`](https://github.com/Beluga221/Risen2-Community-Patch/releases/download/v0.5.0-beta/Risen2-Community-Patch-0.5.0.zip) herunter. Die automatisch erzeugten Archive „Source code“ enthalten nur die Quellen.
3. Entpacke die ZIP-Datei in einen eigenen Ordner außerhalb des Spiels. Starte dort **Risen2-Community-Patch-Setup.exe** und kontrolliere den Spielordner.
4. Lass für das vollständige Paket beide Bestandteile ausgewählt. Klicke auf **Einrichten** und danach auf **Prüfen**. Das Setup sollte **7 von 7 Dateien** bestätigen.
5. Schließe das Setup und starte Risen 2 über Steam. Der Zähler läuft direkt im Spiel. Du brauchst weder ein Begleitprogramm noch einen weiteren Patch.

[SHA-256-Prüfsumme](https://github.com/Beluga221/Risen2-Community-Patch/releases/download/v0.5.0-beta/Risen2-Community-Patch-0.5.0.zip.sha256) · [Ausführliche Anleitung](Quellcode/README.md) · [Ergebnisse der Tests](docs/Pruefbericht.md)

## Was der Patch macht

| Bereich | Wirkung |
| --- | --- |
| Erfolge | Speichert Zähler für 16 Sammelerfolge und die drei Truhen für „Grabräuber“. Die Freischaltung bleibt beim Spiel und Steam. Bereits verlorene Fortschritte lassen sich nicht rekonstruieren. |
| Ausbildung und Ausrüstung | Stellt „Affentrainer“ bei nachweislich abgeschlossener Lektion wieder her. Prüft die Munitionszuordnung der ausgerüsteten Pistole. Beides läuft automatisch. |
| Spielwelt | Korrigiert unter anderem Websters Pistolenunterricht, Wilsons Handel, Questbedingungen und Kartenmarkierungen. Alle Dialogtexte stammen aus dem Spiel. |
| Bild und Laden | Unter **Bild & Laden …** kannst du die Bildrate auf höchstens 60 FPS begrenzen oder den Fenstermodus ausprobieren. Die Optionen sind freiwillig. |

[21 frühere Korrekturen](Quellcode/Spielkorrekturen-0.3.0.md) · [Weitere Änderungen und offene Punkte](Quellcode/Spielkorrekturen-0.4.0.md) – beide Listen enthalten Questdetails.

## Fortschritt nach einem Neustart prüfen

Öffne im Explorer `%LOCALAPPDATA%\Risen2\Erfolgsfortschritt\Status.txt`. Ratten zählen zu **Ambienttiere**. **Erhaltenes Gold** misst Einnahmen über mehrere Sitzungen, dein Geldbeutel zeigt den aktuellen Bestand. Warte nach einem gezählten Ereignis auf „Fortschritt gespeichert“. Beende das Spiel, starte es erneut und öffne die Datei noch einmal. Ein neuer Zeitstempel und „Gesicherten Stand im Spiel bestaetigt“ bestätigen die Übernahme.

Das Profil wird pro Steam-Konto lokal gespeichert. Sichere beim PC-Wechsel den Ordner `%LOCALAPPDATA%\Risen2\Erfolgsfortschritt` separat.

## Stand der Beta

Drei frühere Eingriffe in die Beute bei Isabella, das Angebot an Waffenläufen und eine Truhe in der Maracai-Bucht sind in 0.5.0 entfallen. Gegenstände, die bereits in einem Spielstand gespeichert sind, bleiben erhalten.

Ein früherer Test mit 0.4.3 endete bei einem Spielstandwechsel einmal unerwartet. Der erneute Versuch gelang. Die Ursache ist offen. Die automatische Pistolenreparatur bei einem echten Munitionsfehler, Quinn und mehrere späte Questabläufe brauchen noch Spieltests. Der [Prüfbericht](docs/Pruefbericht.md) unterscheidet die Tests der aktuellen Version von früheren Spieltests.

## Update und Entfernung

- **Update**. Öffne das neue Setup und richte beide Bestandteile zusammen ein. Version 0.5.0 erkennt 0.3.0 und 0.4.0 bis 0.4.3. Bei Konflikten mit anderen Mods zeigt das Setup den betroffenen Pfad an. Überschreibe fremde Dateien nicht auf Verdacht.
- **Entfernen**. Beende Risen 2. Falls du die persönlichen Einstellungen zurücknehmen möchtest, wähle zuerst **Bild & Laden … → Zurücksetzen**. Wähle im Hauptfenster beide Bestandteile und dann **Entfernen**. Spielstände und Erfolgsprofil bleiben erhalten.

## Quellcode und Mitwirkende

[Anleitung zum Bauen und Testen](Quellcode/README.md#für-die-entwicklung) · [Spielmodul](Quellcode/native) · [Setup](Quellcode/setup) · [Tests](Quellcode/tests)

Das Setup erzeugt die Patcharchive offline aus deiner eigenen Installation. Es enthält keine Originalarchive des Spiels. Als Referenz für die Fehlerbilder dienten unter anderem [Baltrams Unofficial Patch v0.5](https://www.moddb.com/games/risen-ii-dark-waters/downloads/risen-2-unofficial-patch-v05) und [Berichte aus der Community](Quellcode/Bekannte-offene-Bugs-Risen2-0.3.0.md).

Das Paket enthält den [Ultimate ASI Loader 10.1.4](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/tag/v10.1.4) von ThirteenAG. Die [beiliegende MIT-Lizenz](Ultimate-ASI-Loader-LICENSE.txt) gilt für den Loader.
