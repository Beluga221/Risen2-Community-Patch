# Prüfbericht zum Community-Patch 0.5.0 (Beta)

Geprüft wurde die Windows-Fassung von Risen 2 – Dark Waters auf Steam, Version 1.0.1210.0, Build 11478.

## Download

| Datei | SHA-256 |
| --- | --- |
| [Risen2-Community-Patch-0.5.0.zip](https://github.com/Beluga221/Risen2-Community-Patch/releases/download/v0.5.0-beta/Risen2-Community-Patch-0.5.0.zip) | `DA2E451C6533F37E7770E9D44C4BFF7F364071913F98F9E40DA61E1916C1FAA4` |
| Risen2-Community-Patch-Setup.exe | `6C8508F456D2125487FC7F708D9769B18162AC4EF1F0BF309F106FDCD74D6043` |
| Risen2-Erfolgsfortschritt.asi | `1A2E9597F47830AB05DA85B3B53EA5B781A7D510D1BA8839F69C37EC85E5DAB8` |

Das [ZIP mit der aktualisierten Anleitung](https://github.com/Beluga221/Risen2-Community-Patch/releases/tag/v0.5.0-beta) umfasst 37 Dateien. [Prüfsumme als Datei](https://github.com/Beluga221/Risen2-Community-Patch/releases/download/v0.5.0-beta/Risen2-Community-Patch-0.5.0.zip.sha256)

Wer die Beta bereits installiert hat, braucht sie für die neue Anleitung nicht erneut einzurichten. Das Setup ist bytegleich und nicht digital signiert. Angepasst wurden die Texte und die Auswahl der beiliegenden Dokumente im Build-Skript. Das zuerst veröffentlichte ZIP mit demselben Setup hatte die Prüfsumme `A708F7B45426E3B1CC7CA229450AC3E85BB73E8A965F40EE6821EB4AE85A83FA`.

## Geprüfte Funktionen

| Bereich | Ergebnis |
| --- | --- |
| Spielmodul | 81 Prüfungen bestanden. Sie betreffen unter anderem Zähler, Profil, Bildrate, Pistolen und Ausbildung. Die Tests für die letzten beiden Bereiche verwenden simulierte Inventare und Lektionen. |
| Einstellungen | 149 Prüfungen für das Sichern, Ändern und Zurücksetzen bestanden. |
| Spieldaten | 27 Prüfgruppen bestanden. Alle 17.793 Texte der Originalgespräche bleiben erhalten. Die Dialogdaten enthalten 5.532 Einträge. |
| Installation | Auf einer separaten Kopie wurden Installation, Konflikterkennung, Reparatur und Entfernung geprüft. Alle Originaldateien blieben unverändert. Auch das Update von früheren Patchständen und die Rücknahme bei gesperrten Dateien wurden mit dem ausgelieferten Setup geprüft. |
| Paketbau | Ein Neubau aus den entpackten Quellen ergab ein bytegleiches Spielmodul und dieselben vier eingebetteten Dateien im Setup. Die neu kompilierte Setup-Datei hat als Ganzes eine andere Prüfsumme. Im Download liegt das ursprünglich geprüfte Setup. |
| Steam-Start | Nach dem Update waren alle sieben Patchdateien vorhanden. Risen 2 erreichte das Hauptmenü. Die Erweiterung bestätigte die Wiederherstellung des vorhandenen Erfolgsprofils. |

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
