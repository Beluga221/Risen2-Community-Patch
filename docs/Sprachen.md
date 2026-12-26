# Sprachtest des Community-Patches 0.5.1 (Beta)

Getestet wurde die Steam-Fassung 1.0.1210.0 unter Windows, Build 11478. [Steam führt acht Textsprachen](https://store.steampowered.com/app/40390/Risen_2_Dark_Waters/?l=german). Ein Klick auf eine Flagge rechts oben im Setup wechselt die Oberfläche, die Hinweise und die durchsuchbare Liste mit 41 Korrekturen und 17 Erfolgen. Sie gilt bis zum Schließen des Setups.

## Sprachleiste im Setup 0.5.1.1

Die acht Flaggen wurden bei sieben Fensterbreiten von 718 bis 1920 Pixeln geprüft. Die aktive Sprache ist golden unterstrichen. Jede Flagge hat einen Sprachnamen als Hinweis und für die Sprachausgabe von Windows. Beim Wechsel bleiben das geöffnete Kapitel, die Suche und die gewählten Einstellungen erhalten.

Die Testinstallation mit Patch 0.5.1 wurde vollständig erkannt. Nach dem Wechsel durch alle acht Sprachen stimmten die sieben Patchdateien sowie die neun weiteren Dateien der Testkopie bytegenau mit dem Ausgangszustand überein.

## Start über Steam mit Patch 0.5.1

Für jeden Durchlauf wurde die Textsprache der lokalen Installation vor dem Start geändert. Die Sprachausgabe blieb deutsch. Das Spiel startete über Steam mit denselben sieben Patchdateien. Im Hauptmenü wurde die Sprache abgelesen und das Spiel wieder geschlossen. Das Spielmodul bestätigte bei jedem aufgeführten Start das vorhandene Erfolgsprofil.

| Textsprache | Im Hauptmenü beobachtet |
| --- | --- |
| Italienisch | Continua · Nuova partita |
| Tschechisch | Pokračovat · Nová hra |
| Russisch | Продолжить · Новая игра |
| Polnisch | Kontynuuj · Nowa gra |
| Spanisch (Spanien) | Continuar · Nueva partida |
| Französisch | Continuer · Nouvelle partie |
| Englisch | Continue · New game |
| Deutsch | Fortsetzen · Neues Spiel |

Nach den acht Starts wurden die vorherige Konfiguration und das vorherige Textarchiv wiederhergestellt. Die Prüfsummen von Spielprogramm, sieben Patchdateien, beiden Konfigurationsdateien, Erfolgsprofil und elf Spielständen samt Vorschaubildern stimmten mit dem Ausgangszustand überein.

## Installation und Spieldaten

- Auf einer getrennten Kopie der Steam-Dateien wurden Installation, Prüfung, Sprachwechsel und Entfernung mit allen acht Textsprachen durchgespielt. Alle sieben erzeugten Dateien stimmten bytegenau zwischen den Sprachen überein.
- Das Textarchiv enthält nur `items.tab`. Sieben Zellen in der Beschreibung von Akandos Diamant weichen vom Original ab. Die russische Beschreibung war bereits korrekt. Alle anderen Gegenstandstexte sind unverändert.
- Die Dialogtexte und die Erfolgstabelle stammen weiter aus den Originalarchiven. Der Test vergleicht die Namen aller 17 Erfolge in allen acht Sprachspalten des Spiels mit der Liste im Setup. Die Darstellung im Steam-Client kann je nach Sprache abweichen.
- Die Fenstertests prüfen fünf Größen zwischen 718 × 410 und 1920 × 1080. Sie testen unter anderem die Erkennung der Textsprache bei abweichender Sprachausgabe, die manuelle Wahl, die Suche und den Erhalt ungespeicherter Einstellungen.
- Der Windows-Build auf GitHub prüft die Oberfläche mit Testkonfigurationen. Für den [Test mit installierten Spielarchiven](../Quellcode/README.md#installation-testen) ist eine lokale Kopie erforderlich.

## Grenzen

Die Starttests beschränken sich auf das Hauptmenü. Die Gegenstandsbeschreibung wurde im erzeugten Archiv geprüft. Es wurde kein Spielstand geladen, keine Quest gespielt und kein neuer Erfolg freigeschaltet. Die Tests umfassen weder separate Downloads aller Sprachpakete noch die Wiedergabe aller Tonspuren. Die [offenen Praxistests der Beta](Pruefbericht.md) bleiben bestehen.
