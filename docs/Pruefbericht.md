# Prüfbericht für 0.5.0 Beta

Die folgenden Prüfungen beziehen sich auf die Windows-Fassung von Risen 2 – Dark Waters auf Steam, Version 1.0.1210.0, Build 11478.

## Geprüftes Paket

| Datei | SHA-256 |
| --- | --- |
| `Risen2-Community-Patch-0.5.0.zip` | `A708F7B45426E3B1CC7CA229450AC3E85BB73E8A965F40EE6821EB4AE85A83FA` |
| `Risen2-Community-Patch-Setup.exe` | `6C8508F456D2125487FC7F708D9769B18162AC4EF1F0BF309F106FDCD74D6043` |
| `Risen2-Erfolgsfortschritt.asi` | `1A2E9597F47830AB05DA85B3B53EA5B781A7D510D1BA8839F69C37EC85E5DAB8` |

Das ZIP enthält 42 Dateien. Der Neubau aus den entpackten Quellen ergab ein bytegleiches Spielmodul. Beim Setup stimmen alle vier eingebetteten Ressourcen überein. Für die neu erzeugte Setup-Datei als Ganzes wurde keine identische Prüfsumme vorausgesetzt. Das ausgelieferte Setup ist nicht digital signiert.

## Ergebnisse mit 0.5.0

| Prüfung | Beobachtung |
| --- | --- |
| Normaler Start über Steam | Nach dem Update von 0.4.3 bestätigte das Setup sieben von sieben Dateien. Risen 2 erreichte das Menü. Der integrierte Zähler bestätigte die Wiederherstellung des vorhandenen Profils. |
| Spielmodul | 81 Prüfungen bestanden, darunter Zähler, Profil, Bildrate, Pistolen und Ausbildungsnachweise. Inventare und Lektionen wurden dabei simuliert. |
| Persönliche Einstellungen | 149 Prüfungen bestanden. Sie umfassen das Sichern, Ändern und Zurücksetzen der unterstützten Einstellungen. |
| Spieldaten | 27 Prüfgruppen bestanden. Alle 17.793 Originaltexte der Gespräche bleiben erhalten. Die Dialogdaten enthalten 5.532 Einträge. |
| Originalbeute | Bei Isabella bleibt die Belohnung in allen vier Varianten der Dialogdaten erhalten. Das gilt auch bei verkürzten Diebstahlszenen. Die Handelsregeln für Webster, Donovan und Fernando entsprechen den Originaldaten. Beide Varianten des Weltarchivs lassen die Ebene mit der Maracai-Truhe unberührt. |
| Installation auf separater Kopie | Neuinstallation, Update von 0.3.0 sowie 0.4.0 bis 0.4.3, Rücknahme bei gesperrten Dateien, Konflikterkennung, Reparatur und Entfernung bestanden. Die acht Kombinationen der drei optionalen Anpassungen wurden beim Update von 0.4.3 geprüft. Alle Originaldateien blieben unverändert. |

Der Starttest von 0.5.0 endete im Menü. Die Datenprüfungen bestätigen den Aufbau und die gewählten Bedingungen. Sie können den Verlauf einer langen Partie nicht abbilden.

## Ergebnisse früherer Spieltests

- **0.3.0** · Nach dem Neustart zählte das Spiel zwei weitere Ratten einzeln von 18 auf 19 und 20. Steam schaltete „Friedhof der Kuscheltiere“ frei. Die übrigen Ziele sind nicht jeweils bis zur Freischaltung getestet.
- **0.4.1** · Im Fenster zeigte Steam bei aktiviertem Limit in Caldera 60 FPS. Eine Messung über 120 Bildabstände ergab 58,91 FPS. Die Wirkung an der Türschwelle bei Largos Stiefeln und der Vollbildbetrieb mit aktivem Limit sind offen.
- **0.4.2** · Im Normalfall zeigte die angelegte Pistole 20 Kugeln. Ein tatsächlicher Munitionsausfall nach dem Laden oder der Rückkehr vom Äffchen konnte nicht nachgestellt werden.
- **0.4.3** · Auf einem vorbereiteten Teststand wurde die Lektion bei Flannigan im regulären Spielgespräch mit 1.000 Gold bezahlt. Nach dem Speichern und Neustart war „Affentrainer“ vor dem nächsten Gespräch wieder verfügbar. Es blieben 500 Gold und ein Äffchen. Die Lektion wurde kein zweites Mal angeboten. Der Praxistest mit Quinn ist offen.

## Offene Beobachtungen

Bei einem anderen Test mit 0.4.3 endete das Spiel beim Wechsel von einer vorbereiteten Kopie zum Original unerwartet. Der zweite Durchlauf gelang. Die Ursache ist offen. Die Beta enthält dafür keine nachgewiesene Lösung.

Besonders hilfreich sind reproduzierbare Berichte zu Spielstandwechseln, Crows Beute, Venturos Rückkehr und Wilsons Kanonenlieferung. Bitte nenne Spiel- und Patchversion, Insel, aktive Optionen und die Schritte zum Fehler. Veröffentliche keine Kontodaten oder vollständigen Spielstände.

[Tests selbst ausführen](../Quellcode/README.md#für-die-entwicklung) · [Liste der Spielkorrekturen](../Quellcode/Spielkorrekturen-0.4.0.md)
