# Prüfbericht zum Community-Patch 0.5.1 (Beta)

Geprüft wurde die Windows-Fassung von Risen 2 – Dark Waters auf Steam, Version 1.0.1210.0, Build 11478.

## Download

| Datei | SHA-256 |
| --- | --- |
| [Risen2-Community-Patch-0.5.1.0.zip](https://github.com/Beluga221/Risen2-Community-Patch/releases/download/v0.5.1-beta/Risen2-Community-Patch-0.5.1.0.zip) | `7FA10749283EE38E40074E2BC84BD9505A32ABBD45E0D68B11D3B0A0A3D227B6` |
| Risen2-Community-Patch-Setup.exe | `05558F1D06D34B40006E11A7143317A68AE57BD4D8068A3C090B2FCEFFD4C02E` |
| Risen2-Erfolgsfortschritt.asi | `1A2E9597F47830AB05DA85B3B53EA5B781A7D510D1BA8839F69C37EC85E5DAB8` |

Das [ZIP mit Setup 0.5.1.0](https://github.com/Beluga221/Risen2-Community-Patch/releases/tag/v0.5.1-beta) umfasst 48 Dateien. [Prüfsumme als Datei](https://github.com/Beluga221/Risen2-Community-Patch/releases/download/v0.5.1-beta/Risen2-Community-Patch-0.5.1.0.zip.sha256)

Das Setup trägt die Dateiversion 0.5.1.0 und ist nicht digital signiert. Das Spielmodul, der Loader und seine Konfiguration stimmen bytegenau mit der Beta 0.5.0 überein. Beim Update einer vollständigen Installation von 0.5.0 mit unveränderten Optionen ändert sich nur das Textarchiv. Die Versionsangabe 0.5.0 in der Statusdatei bezieht sich auf das Spielmodul.

## Geprüfte Funktionen

| Bereich | Ergebnis |
| --- | --- |
| Spielmodul | 81 Prüfungen bestanden. Sie betreffen unter anderem Zähler, Profil, Bildrate, Pistolen und Ausbildung. Die Tests für die letzten beiden Bereiche verwenden simulierte Inventare und Lektionen. |
| Einstellungen | 165 Prüfungen für das Sichern, Ändern und Zurücksetzen bestanden. |
| Spieldaten | 29 Prüfgruppen bestanden. Alle 17.793 Texte der Originalgespräche bleiben erhalten. Die Dialogdaten enthalten 5.532 Einträge. |
| Installation | Auf einer separaten Kopie wurden Installation, Konflikterkennung, Reparatur und Entfernung geprüft. Alle Originaldateien blieben unverändert. Auch das Update von früheren Patchständen und die Rücknahme bei gesperrten Dateien wurden mit dem ausgelieferten Setup geprüft. |
| Oberfläche | 3.099 Prüfungen der gepackten EXE bestanden. Getestet wurden fünf Fenstergrößen, die acht Textsprachen, die Suche, die Auswahl der Bestandteile, das Sichern und Zurücksetzen von Einstellungen, die Konfliktanzeige und der Abbruch vor dem Entfernen. Die Tests liefen auf einer separaten Spielkopie mit einem leeren Testprofil. |
| Paketbau | Die 48 Dateien im lokalen ZIP und die acht eingebetteten Dateien im Setup wurden geprüft. Der [Windows-Build auf GitHub](https://github.com/Beluga221/Risen2-Community-Patch/actions/runs/51998779975) bestand zusätzlich 2.662 Prüfungen des Setups ohne installierte Spieldaten. Der [Signaturtest](https://github.com/Beluga221/Risen2-Community-Patch/actions/runs/51998805175) bestätigte, dass der Signaturablauf ein unsigniertes Setup zurückweist. |
| Steam-Start | [Alle acht Textsprachen](Sprachen.md) erreichten das Hauptmenü mit deutscher Sprachausgabe. Das Spielmodul bestätigte bei jedem Start das vorhandene Erfolgsprofil. |

Der Download enthält das lokal gebaute und geprüfte Setup. Beim Vergleich mit dem GitHub-Build stimmten alle 47 weiteren Dateien im ZIP bytegenau überein. Das Setup selbst hat je nach Build eine andere Prüfsumme. Beide Varianten bestanden auf Spielkopien die 3.099 Prüfungen des Installers und die 29 Testgruppen für Spieldaten.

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
