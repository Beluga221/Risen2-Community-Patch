# Risen 2 – Bekannte Bugs außerhalb des Community-Patches 0.3.0

**PC · Steam · deutsche Fassung 1.0.1210.0 · Build 11478**  
Historischer Stand vor 0.4.0. Der [aktuelle Überblick](Spielkorrekturen-0.4.0.md) zeigt den Stand für 0.5.0. Beide Listen enthalten Hinweise zum Ausgang einiger Quests.

## Was aus dem Unofficial Patch v0.5 erledigt ist

**21 von 21 Punkten sind als eigene Korrekturen eingebaut.** Der Abgleich mit der [deutschen Änderungsliste von v0.5](https://www.multimediaxis.de/threads/138905-Risen-2-Mod-Unofficial-Patch) und der [Veröffentlichung auf ModDB](https://www.moddb.com/games/risen-ii-dark-waters/downloads/risen-2-unofficial-patch-v05) ergibt fünf Korrekturen bei Lehrern, sieben bei Gegenständen und Handel, fünf bei Quests und Belohnungen, zwei bei der Spiellogik und zwei weitere Korrekturen. Die Prüfung der installierten Spieldaten hat alle 21 Regeln gefunden. Der Praxistest aller 21 Situationen steht aus. Die [einzelnen Korrekturen](Spielkorrekturen-0.3.0.md) sind separat aufgeführt.

Die folgenden Fälle wurden öffentlich gemeldet. Version 0.3.0 enthielt dafür noch keine gezielte Korrektur. Einige treten nur unter bestimmten Umständen auf. Ich habe sie für diese Recherche nicht im laufenden Spiel nachgestellt.

## Öffentliche Meldungen mit Hinweisen in den deutschen Spieldaten

Die Daten bestätigen jeweils den beschriebenen Eintrag oder die Abweichung. Wie sie sich bei einem konkreten Spielstand auswirkt, kann davon abhängen, in welcher Reihenfolge man Quests erledigt.

| Nr. | Problem im Spiel | Was der Abgleich ergibt |
|---|---|---|
| 01 | **Webster lehrt die falsche Pistolenstufe.** | Die Lektion prüft „Pistole II“, vergibt aber „Pistole III“. Der bisherige Webster-Fix betrifft „Kritischer Treffer“. [Modfix 1.0, Punkt 1][mf] |
| 02 | **Wilson handelt nach der Pistolenrückgabe nur einmal.** | Als einziger von 29 Handelsdialogen ist sein Angebot nicht als wiederholbar markiert. [Komplettlösung bei Neoseeker](https://www.neoseeker.com/risen-2/faqs/260973-dw.html) und [Modfix 1.0, Punkt 18][mf] |
| 03 | **Akandos weißer Diamant kann verkauft werden.** | Der Stein hat einen Verkaufspreis und ihm fehlt der Schutz anderer Questgegenstände. Nahele verlangt ihn für das Schädelzepter. Ob ein Rückkauf immer möglich ist, ist offen. 0.3.0 korrigiert nur die Beschreibung. [Questablauf bei Gamepressure](https://www.gamepressure.com/risen2/steelbeards-ghost/ze3bc6) und [Modfix 1.0, Punkt 7][mf] |
| 04 | **Ein Piratendolch wird beim Aufheben zum Krummdolch.** | Der Piratendolch verweist im Gegenstandseintrag auf den schwächeren Krummdolch. [Modfix 1.0, Punkt 23][mf] |
| 05 | **Bei Isabella kann man zweimal dasselbe Häutungsmesser bekommen.** | Sowohl die Annahme der Trophäenquest als auch der Taschendiebstahl vergeben dasselbe Werkzeug. Welche alternative Beute vorgesehen war, ist ungeklärt. [Trophäenquest bei Gamepressure](https://www.gamepressure.com/risen2/trophies/z1391d) und [Modfix 1.01, Punkt 2][mf] |
| 06 | **Valdez widerspricht sich bei der Karte von Maracai.** | Auf Nachfrage verneint er den Besitz. Im Gespräch zur Gargoyle-Jagd aus dem Lufttempel-DLC kann er die Karte trotzdem übergeben. [Modfix 1.0, Punkt 2][mf] |
| 07 | **Alister fehlt als Schnapsbrenner auf der Karte.** | Sein Unterricht ist eingetragen, die zugehörige Lehrermarkierung fehlt. [Modfix 1.03, Punkt 13][mf] |
| 08 | **Schusswaffenhändler haben falsche Kartenmarkierungen.** | Webster, Donovan, Fernando und Thompkins verwenden dieselbe Händlerkategorie wie die Klingenschmiede. [Modfix 1.03 und 1.04][mf] |
| 09 | **Königsschwert und Seelenrufer haben dasselbe falsche Symbol.** | Beide verwenden das Inventarbild des Admirals. Die Korrektur von Coopers Belohnung ändert diese Symbole nicht. [Modfix 1.0, Punkt 4][mf] |
| 10 | **Yaguls goldene Masken sehen wie Götzenfiguren aus.** | Alle vier Masken verwenden das Modell des goldenen Titanenidols. [Modfix 1.0, Punkt 5][mf] |
| 11 | **Flaschenpost klingt wie ein Getränk.** | Fünf Flaschenpost-Varianten verwenden die Tonkategorie für Tränke. [Modfix 1.0, Punkt 15][mf] |
| 12 | **Sophias Rotwein hat keinen passenden Gegenstandston.** | Gegenüber gewöhnlichem Wein fehlt der Toneintrag. [Modfix 1.0, Punkt 30][mf] |

## Meldungen aus der Steam-Community

Hier beschreiben Spieler das Verhalten. Die Berichte belegen weder eine einheitliche Ursache noch, wie häufig der Fehler in der aktuellen Installation auftritt.

| Nr. | Problem im Spiel | Gemeldeter Auslöser und Quelle |
|---|---|---|
| 13 | **Crows Leiche verschwindet am Erdtempel.** | Nach dem Kampf fehlen dadurch unter anderem der Kristallkopf und damit laut Bericht der Zugang zum Tempelinneren. [Spielerbericht zum Erdtempel](https://steamcommunity.com/app/40390/discussions/0/46476145527733953/) |
| 14 | **Venturo bleibt in der Gruppe.** | Wer den Frontalangriff wählt, sich lange vom Turm entfernt und Basil erst später tötet, kann das Folgegespräch für den Rückweg nach Puerto Isabella verpassen. [Bericht mit Vergleich beider Abläufe](https://steamcommunity.com/app/40390/discussions/0/3451465617998478098/) |
| 15 | **Slaynes Abreise hängt trotz abgehakter Kanonenlieferung.** | Im gemeldeten Fall blieb ein Gespräch mit Wilson nötig. Er war nur durch ein Fenster erreichbar. [Auflösung des Spielers im selben Thread](https://steamcommunity.com/app/40390/discussions/0/7091547146191870244/) |
| 16 | **Eine Pistole hat plötzlich keine Munition mehr, obwohl Kugeln im Inventar sind.** | Nach dem Laden eines Spielstands oder nach der Rückkehr vom Äffchen half teils erneutes Ausrüsten. [Berichte zu Munition und Waffenwechsel](https://steamcommunity.com/app/40390/discussions/0/1693785035806526340/) |
| 17 | **Beim Schleichen blockieren einzelne Türschwellen.** | Genannt wird das Haus mit Largos Stiefeln auf Tacarigua. Der Fix für Largos Kopftuch betrifft das Duell mit Riley. [Erster Bericht](https://steamcommunity.com/app/40390/discussions/0/1693785035806526340/) und [weiterer Bericht](https://steamcommunity.com/app/40390/discussions/0/3458219850124510475/) |
| 18 | **Abstürze beim Schnellladen oder beim Inselwechsel.** | Mehrere Spieler berichten von Abbrüchen nach längerer Spielzeit oder beim Laden. Eine einheitliche Ursache ist ungeklärt. [F9 und Inselwechsel](https://steamcommunity.com/app/40390/discussions/0/4039229127172935909/) und [Speichern und Laden](https://steamcommunity.com/app/40390/discussions/0/3074251201332848997/) |
| 19 | **Das Spiel friert nach einem Taschendiebstahl ein.** | Unter anderem bei Carter gemeldet. Bei einem Betroffenen half die Steam-Dateiprüfung. Das kann auch auf beschädigte lokale Dateien hindeuten. [Berichte zu Carter und weiteren Figuren](https://steamcommunity.com/app/40390/discussions/0/558754259356648881/) |
| 20 | **Schwarzes Bild mit hörbarem Intro und Menü.** | Für die PC-Version auf bestimmten Systemen gemeldet. Eine allgemeine Lösung ist aus dem Bericht nicht ableitbar. [Deutschsprachiger Fehlerbericht](https://steamcommunity.com/app/40390/discussions/0/594032928485295692/) |
| 21 | **Die Kamera ruckelt beim Bewegen mit dem Controller.** | Manche Spieler beobachten das bei einer Begrenzung auf 60 Bilder pro Sekunde auf einem 144-Hz-Bildschirm. [Berichte zur Kamerabewegung](https://steamcommunity.com/app/40390/discussions/0/3810656323966227084/) |
| 22 | **Bäume und Büsche verändern beim Näherkommen sichtbar ihre Größe.** | Der Wechsel zwischen Detailstufen ist auffällig. Das separate AntiWarp-Projekt behandelt das Problem. [Beschreibung im Steam-Forum](https://steamcommunity.com/app/40390/discussions/0/864975249518039958/) |

## Weitere dokumentierte Fälle mit offenem Prüfbedarf

| Nr. | Problem im Spiel | Einordnung |
|---|---|---|
| 23 | **„Affentrainer“ fehlt nach dem Lernen im Charaktermenü.** | Die [deutsche v0.5-Liste][up] weist ausdrücklich auf diesen Restfehler hin. 0.3.0 verhindert die doppelte Bezahlung und regelt den Verkauf von Äffchen. Die Anzeige selbst wurde nicht geändert. |
| 24 | **Wilsons eigene Pistole lässt sich trotz Munition nicht abfeuern.** | Bei dieser Waffe fehlt die Munitionszuordnung. Sie ist zugleich ein Questgegenstand. Ob sie außerhalb der Quest verwendbar sein soll, bleibt offen. [Steam-Diskussion zur Pistole](https://steamcommunity.com/app/40390/discussions/0/528398719808935549/) und [Modfix 1.0, Punkt 12][mf] |
| 25 | **Ein entfernter Schalter in der Maracai-Bucht lässt sich ohne die Knochenhand des Diebes bedienen.** | Betroffen ist die Abkürzung ins versteckte Tal. Der Zugang muss am Schalter geprüft werden. [Modfix 1.05, Punkt 2][mf] |
| 26 | **Gefallene Protektoren in der Maracai-Bucht lassen sich teilweise nicht plündern.** | Laut Meldung bleiben die Leichen anschließend liegen. [Modfix 1.0, Punkt 9][mf] |
| 27 | **Pattys Dialog passt nicht zu ihrem Aufenthaltsort.** | Beim ersten Treffen mit Stahlbart sollen Zeilen vertauscht sein, wenn Patty wartet oder in Osorios Küche arbeitet. Für die deutsche Sprachausgabe noch zu prüfen. [Modfix 1.01, Punkt 7][mf] |
| 28 | **Flinten- und Büchsenläufe fehlen als reguläre Beute.** | Betroffen sind die Baupläne für Schiffsflinte, Sturmflinte, Feuerprügel und Doppelbüchse. Bei der Suche in den 470 Weltdatensätzen tauchten diese beiden Lauftypen nur in Test- und Präsentationsbereichen auf. Andere Bezugswege wie Händler sind damit nicht ausgeschlossen. [Modfix 1.0, Punkt 10][mf] |
| 29 | **Zwei Fundstellen für den Griff des Königsschwerts.** | Der zusätzliche Fundort in einer Truhe der Maracai-Bucht ist noch vorhanden, während Cooper seit 0.3.0 ebenfalls den Griff vergibt. Ob beide im selben Durchlauf erhältlich sind, sollte geprüft werden. [Spielerberichte zum Fundort](https://steamcommunity.com/app/40390/discussions/0/648816742925701864/) und [Modfix 1.0, Punkt 3][mf] |

## Was ich zuerst prüfen würde

1. **Fortschritt sichern.** Den weißen Diamanten vor der Abgabe bei Nahele beim Händler prüfen. Nach dem Kampf am Erdtempel prüfen, ob Crows Beute erreichbar bleibt.
2. **Unterricht und Handel.** Bei Webster die tatsächlich erlernte Stufe kontrollieren. Bei Wilson nach der Pistolenrückgabe zweimal handeln und den Test nach einem Neustart wiederholen.
3. **Stabilität.** Schnellladen und Inselwechsel getrennt testen, damit ein Absturz einem konkreten Ablauf zugeordnet werden kann.

## Abgrenzung und Quellen

Der [russische Steam-Modfix][mf] dient als Quelle für gemeldete Fehler. Seine Liste enthält zusätzlich Übersetzungsänderungen, neue Inhalte und Änderungen der Spielbalance. Solche Wünsche zählen hier nicht als Fehler. Die Versionsangaben bei „Modfix“ beziehen sich auf dieses eigenständige Projekt.

Das [offizielle Steam-Update vom 9. Mai 2012](https://store.steampowered.com/oldnews/7933?l=english) nennt unter anderem Regen in Innenräumen, Abstürze beim Klettern und Probleme mit 7.1-Ton als behoben. Diese alten Meldungen sind hier nicht erneut aufgeführt. Die Liste ist eine Auswahl öffentlich belegter Fälle und keine Statistik zur Häufigkeit.

[mf]: https://steamcommunity.com/sharedfiles/filedetails/?id=2188997154
[up]: https://www.multimediaxis.de/threads/138905-Risen-2-Mod-Unofficial-Patch
