# Prüfbericht zum Community-Patch 0.5.1 (Beta)

Geprüft wurde die Windows-Fassung von Risen 2 – Dark Waters auf Steam, Version 1.0.1210.0, Build 11478.

## Download

| Datei | SHA-256 |
| --- | --- |
| [Risen2-Community-Patch-0.5.1.1.zip](https://github.com/Beluga221/Risen2-Community-Patch/releases/download/v0.5.1.1-beta/Risen2-Community-Patch-0.5.1.1.zip) | `D7FACBB17D3DE18F598DFF752B02AA79E5C20C19DCEDCE8E6C5B0893FB943417` |
| Risen2-Community-Patch-Setup.exe | `B3A3714B5AA1286D452C0021FAA32C8C45C38530C9CD4B9DB59CD89C81A6317A` |
| Risen2-Erfolgsfortschritt.asi | `1A2E9597F47830AB05DA85B3B53EA5B781A7D510D1BA8839F69C37EC85E5DAB8` |

Das [ZIP mit Setup 0.5.1.1](https://github.com/Beluga221/Risen2-Community-Patch/releases/tag/v0.5.1.1-beta) umfasst 48 Dateien. [Prüfsumme als Datei](https://github.com/Beluga221/Risen2-Community-Patch/releases/download/v0.5.1.1-beta/Risen2-Community-Patch-0.5.1.1.zip.sha256)

Das Setup trägt die Dateiversion 0.5.1.1 und ist nicht digital signiert. Bei einer vollständigen Installation von Patch 0.5.1 muss für die neue Sprachleiste keine Spieldatei aktualisiert werden. Die Versionsangabe 0.5.0 in der Statusdatei bezieht sich auf das unveränderte Spielmodul.

## Geprüfte Funktionen

| Bereich | Ergebnis |
| --- | --- |
| Spielmodul | 81 Prüfungen bestanden. Sie betreffen unter anderem Zähler, Profil, Bildrate, Pistolen und Ausbildung. Die Tests für die letzten beiden Bereiche verwenden simulierte Inventare und Lektionen. |
| Einstellungen | 165 Prüfungen für das Sichern, Ändern und Zurücksetzen bestanden. |
| Spieldaten | 29 Prüfgruppen bestanden. Alle 17.793 Texte der Originalgespräche bleiben erhalten. Die Dialogdaten enthalten 5.532 Einträge. |
| Installation | Auf einer separaten Kopie wurden Installation, Konflikterkennung, Reparatur und Entfernung geprüft. Alle Originaldateien blieben unverändert. |
| Oberfläche | 3.322 Prüfungen der gepackten EXE bestanden. Getestet wurden fünf Fenstergrößen, die acht Textsprachen, die Suche, die Auswahl der Bestandteile, das Sichern und Zurücksetzen von Einstellungen, die Konfliktanzeige und der Abbruch vor dem Entfernen. Die Tests liefen auf einer separaten Spielkopie mit einem leeren Testprofil. |
| Paketbau | Alle 48 Einträge im ZIP, beide Lizenzen und die acht eingebetteten Dateien wurden mit dem Quellcode und dem Build abgeglichen. Der lokale Test ohne Steam-Dateien bestand 2.885 Prüfungen. [Windows-Prüfungen auf GitHub](https://github.com/Beluga221/Risen2-Community-Patch/actions/workflows/windows.yml) |
| Steam-Start mit Patch 0.5.1 | [Alle acht Textsprachen](Sprachen.md) erreichten das Hauptmenü mit deutscher Sprachausgabe. Das Spielmodul bestätigte bei jedem Start das vorhandene Erfolgsprofil. |

Die neue Sprachleiste wurde mit allen acht Sprachen bei sieben Fensterbreiten geprüft. Die Sprachwahl ändert nur die laufende Oberfläche. Im Test mit einer vorhandenen Installation von Patch 0.5.1 blieben alle 16 Dateien der Testkopie einschließlich der sieben Patchdateien unverändert. Für die Änderung am Setup wurde kein neuer Spieldurchlauf gestartet.

## Beobachtungen aus den Spieltests

Die folgenden Einzeltests stammen aus der Entwicklung. Einen vollständigen Spieldurchlauf mit der veröffentlichten Beta belegen sie nicht.

- Nach einem Neustart stand der Zähler für Ambienttiere weiterhin bei 18. Zwei weitere Ratten erhöhten den Wert auf 19 und 20. Steam schaltete „Friedhof der Kuscheltiere“ frei. Für die übrigen 16 Erfolge ist die Freischaltung nicht einzeln nachgewiesen.
- Bei Flannigan wurde in einem vorbereiteten Testspielstand die reguläre Lektion für 1.000 Gold gekauft. Nach dem Neustart war „Affentrainer“ vor dem nächsten Gespräch verfügbar. Es blieben 500 Gold und ein Äffchen. Die Ausbildung wurde kein zweites Mal angeboten.
- Eine angelegte Pistole zeigte im Normalfall 20 Kugeln. Ein tatsächlicher Munitionsausfall ließ sich dabei nicht auslösen.
- Mit aktiviertem Limit zeigte Steam in Caldera im Fenstermodus 60 FPS. Eine Messung über 120 Bildabstände ergab 58,91 FPS.

## Was offen bleibt

Beim Wechsel von einem vorbereiteten Spielstand zum Original endete das Spiel einmal unerwartet. Der zweite Versuch gelang. Die Ursache ist ungeklärt.

Für die Ausbildung bei Quinn, den Lehrerwechsel, die Pistolenreparatur bei einem echten Ausfall, das FPS-Limit im Vollbild und die Türschwelle bei Largos Stiefeln fehlen noch Spieltests. Bei den späteren Quests sind besonders Crows Beute, Venturos Rückkehr und Wilsons Kanonenlieferung von Interesse.

[Alle Spielkorrekturen](../README.md#spielkorrekturen) · [Tests selbst ausführen](../Quellcode/README.md#für-die-entwicklung) · [Fehler melden](https://github.com/Beluga221/Risen2-Community-Patch/issues/new/choose)
