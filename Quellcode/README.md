# Risen 2 – Dark Waters · Community-Patch 0.5.0 (Beta)

**Inoffizielle Beta für Windows und die Steam-Ausgabe 1.0.1210.0, Build 11478.** Der Patch erhält den Fortschritt bei Sammelerfolgen und korrigiert Dialoge, Quests und Gegenstände. Nach der einmaligen Einrichtung startest du Risen 2 wie gewohnt über Steam.

## Neu in 0.5.0

Drei Eingriffe aus der Testreihe 0.4.x sind entfallen. Bei Isabella bleibt die ursprüngliche Beute erhalten. Webster, Donovan und Fernando erhalten keine zusätzlichen Waffenläufe. Die Truhe in der Maracai-Bucht behält ihren ursprünglichen Inhalt. Coopers im Gespräch zugesagte Belohnung bleibt bestehen. Damit bleiben auch die Fragen nach doppelten Gegenständen und den Bezugsquellen der Läufe offen.

**Für ein Update von 0.3.0 oder 0.4.0 bis 0.4.3** beide Bestandteile auswählen und auf **Einrichten** klicken. Die vorhandenen Zähler und erkannten Spieloptionen bleiben erhalten. Bereits eingesammelte Gegenstände und gespeicherte Händlerbestände können im Spielstand erhalten bleiben.

**Vor dem ersten Start** einen eigenen Speicherplatz behalten und das lokale Erfolgsprofil sichern. Das Setup ist nicht digital signiert. Bei einem früheren Test mit 0.4.3 endete das Spiel einmal unerwartet beim Wechsel von einer vorbereiteten Testkopie zum Original. Die Ursache ist offen. Der erneute Versuch gelang. Auch für die automatische Pistolenreparatur bei einem echten Munitionsfehler und mehrere späte Quests steht der Praxistest aus.

[Installation](#einrichten) · [Zähler und Erfolge](#welche-zähler-bleiben-nach-dem-neustart-erhalten) · [Spielkorrekturen und offene Punkte](Spielkorrekturen-0.4.0.md) · [Fehler melden](https://github.com/Beluga221/Risen2-Community-Patch/issues)

## Änderungen aus 0.4.3

**„Affentrainer“ bleibt nach dem Laden erhalten.** Sobald du wieder den Helden steuerst, prüft der Patch, ob im geladenen Spielstand der Unterricht bei Flannigan oder Quinn als abgeschlossen vermerkt ist. Fehlt trotz dieses Nachweises die Fähigkeit, stellt er sie automatisch her. Das gilt auch für ältere Spielstände mit dem ursprünglichen Lektionsvermerk.

Du brauchst kein Gespräch mit Patty. Die Korrektur kostet kein Gold, vergibt kein Äffchen und fügt dem Spiel keine Meldung hinzu. Ohne eindeutigen Nachweis wird die Fähigkeit weder hinzugefügt noch entfernt. Ob dein Held „Affentrainer“ beherrscht, hängt vom geladenen Spielstand ab. Der gemeinsame Zähler für „Allroundtalent“ erfasst die bezahlte Lektion, gibt die Fähigkeit aber nicht an andere Spielstände weiter.

**Beim Update beide Bestandteile einrichten.** Unter **Erfolgsfortschritt und automatische Korrekturen** laufen die Prüfungen für „Affentrainer“ und Pistolen. Die **Spielkorrekturen** schützen vor doppelter Bezahlung und berücksichtigen die Ausbildung beim Händlerangebot. Sie entfernen auch das Reparaturmenü aus 0.4.0 und 0.4.1. Die [Liste der 29 Meldungen](Spielkorrekturen-0.4.0.md) beschreibt den Umfang und die Grenzen jeder Korrektur.

## Änderungen aus 0.4.2

**Die Pistolenreparatur läuft automatisch.** Wenn du den Helden steuerst und seine ausgerüstete Pistole trotz passender Munition als unbrauchbar gilt, prüft der Patch die Zuordnung erneut. Bleibt der Fehler bestehen und sind die Hände frei, versucht er einmal, dieselbe Waffe wieder am Gürtel zu befestigen. Er prüft anschließend, ob die Waffe wieder einsatzbereit ist und die Munitionsmenge noch stimmt.

Du brauchst dafür kein Gespräch mit Patty. Eine Pistole im Gepäck oder auf einer Schnelltaste allein löst keine Reparatur aus. Der Patch wählt keine andere Waffe, erzeugt keine Munition und ändert deine Schnellzugriffe nicht. Während du das Äffchen steuerst, pausiert die Prüfung.

**Im Spiel gibt es kein Patch-Menü mehr.** Die Reparaturoptionen bei Patty entfallen. Die Gespräche verwenden nur Texte aus dem Originalspiel. Garcias Logbuch lässt sich im bestehenden Gespräch ansprechen. Die Kanonenlieferung bleibt bei Wilson.

## Optionales 60-FPS-Limit

Die optionale Begrenzung steuert jetzt direkt im Spiel, wann Direct3D 9 das nächste Bild ausgibt. Die Bildwiederholrate des Monitors und die Spielgeschwindigkeit bleiben unverändert. Bei hoher Last und in Videos können weniger als 60 Bilder pro Sekunde erscheinen.

1. Beende Risen 2 und öffne das Setup **0.5.0**. Das Limit gehört zum Bestandteil **Erfolgsfortschritt und automatische Korrekturen**. Richte diesen zuerst ein.
2. Öffne **Bild & Laden …**, setze das Häkchen bei **Bildrate auf höchstens 60 Bilder pro Sekunde begrenzen** und wähle **Übernehmen**. Der Fenstermodus ist dafür optional. Ein vorhandener niedrigerer Wert zwischen 1 und 60 bleibt erhalten. Wer das Häkchen schon in 0.4.0 gesetzt hatte, kann es nach dem Update gesetzt lassen.
3. Starte das Spiel wie gewohnt in Steam. Zum Abschalten beende es und entferne nur das Häkchen für 60 FPS. **Zurücksetzen** nimmt alle Optionen dieses Dialogs zurück.

Zur Kontrolle eignet sich die FPS-Anzeige von Steam. Bei aktiviertem Limit enthält die unten beschriebene Statusdatei zusätzlich eine Stichprobe über 120 Bildabstände. Die erste Messung kann aus dem Intro stammen. Die Datei wird beim Speichern von Zählerfortschritt aktualisiert.

### Tests mit 0.4.3

**Bezahlter Unterricht bei Flannigan auf Takarigua.** Für diesen Steam-Test startete der Held in einer separaten Kopie mit Gerissenheit 6 und 1.500 Gold vor Flannigan. Die Vorbereitung ließ die Fähigkeit und die Unterrichtsdaten beider Lehrer unverändert. Der Held bezahlte im normalen Gespräch 1.000 Gold und erhielt ein Äffchen. Nach dem Speichern auf einem neuen Platz folgte ein vollständiger Neustart von Risen 2. Der vom Spiel geschriebene Stand wurde unverändert geladen.

| Zeitpunkt | Gold | Äffchen im Inventar | „Affentrainer“ im Charaktermenü |
|---|---:|---:|---|
| Vor dem Unterricht | 1.500 | 0 | Dunkler Kreis, 1.000 Gold Lernkosten |
| Nach dem Unterricht | 500 | 1 | Goldener Kreis, bereits erlernt |
| Nach dem Neustart, vor jedem weiteren Gespräch | 500 | 1 | Goldener Kreis, „Du hast diese Fähigkeit bereits erlernt.“ |

Beim Unterricht war kein Eingriff nötig. Nach dem Neustart stellte der Patch die Fähigkeit genau einmal wieder her. Der lokale Fortschritt für „Allroundtalent“ blieb beim Laden unverändert. Flannigan bot die Lektion anschließend nicht mehr an. Er hatte zwei Äffchen zum Verkauf.

Die Testkopie stammte aus Caldera. Der neue Speicherplatz zeigte im Lademenü weiterhin „Caldera“ an, lud den Helden aber wie im Vorschaubild vor Flannigans Haus auf Takarigua. Die Ausbildung bei Quinn, ein Wechsel zwischen den Lehrern, eine weitere Inselreise und der Einsatz des Äffchens wurden in diesem Spieltest nicht geprüft.

**Vergleich mit einem älteren Spielstand.**

Im Spieltest in Caldera unterschieden sich die Spieldaten des Originals und der Testkopie außerhalb des Dateikopfs nur in einem Byte. In der Kopie war Flannigans Lektion als abgeschlossen markiert. Der Fähigkeitswert selbst blieb beim Erstellen der Kopie unverändert.

| Geladener Stand | „Affentrainer“ unter Gerissenheit | Anzeige rechts unten |
|---|---|---|
| Original ohne Unterricht | Dunkler Kreis, vierter Eintrag | Gerissenheit 6, 1.000 Gold |
| Testkopie mit Lektionsvermerk | Goldener Kreis, erster Eintrag | „Du hast diese Fähigkeit bereits erlernt.“ |
| Zurück zum Original | Dunkler Kreis, vierter Eintrag | Gerissenheit 6, 1.000 Gold |

Beim ersten Wechsel zum Original endete das Spiel unerwartet. Die Ursache ist ungeklärt. Nach dem Neustart gelang die gesamte Abfolge in derselben Sitzung. Der Patch stellte die Fähigkeit genau einmal in der Kopie wieder her. Gold und Ruhm blieben bei allen drei Kontrollen unverändert bei 500 und 470.

Nach den Tests wurden die Teststände entfernt und das lokale Erfolgsprofil samt Sicherung auf den Stand vor der Testlektion zurückgesetzt. Alle elf ursprünglichen Spielstände mit Vorschaubildern, das lokale Erfolgsprofil samt Sicherung, die Grafikoptionen und die Tastenbelegung stimmten anschließend bytegenau mit den Originalen überein.

Die 81 Prüfungen der Spielerweiterung, 149 Prüfungen der Einstellungen und 27 Prüfgruppen der Spieldaten waren erfolgreich. Dazu gehörten beide Lehrer, fehlende und widersprüchliche Lektionsdaten, bereits vorhandene Fähigkeiten und der Wechsel zwischen Spielständen. Der Installationstest umfasste auch Updates von 0.3.0, 0.4.0, 0.4.1 und 0.4.2, die Rücknahme bei gesperrten Dateien und das Entfernen des Patches.

### Tests mit 0.4.2

Im Steam-Test in der Festung von Caldera blieb die Pistole nach dem Laden wie im Spielstand abgelegt. Beim zweiten Start wurde sie im Inventar für die linke Hand angelegt. Die Anzeige blieb bei **20 Kugeln**. Die Prüfung erkannte die passende Munition und griff nicht ein. Es fiel kein Schuss. Der Fehler selbst trat in diesem Spielstand nicht auf.

Im Fenster mit 1280 × 720 Pixeln und aktiviertem Limit zeigte Steam 59 bis 60 FPS. Zwei Messungen im Spiel ergaben 58,49 und 59,96 FPS über jeweils 120 Bildabstände. Nach dem Beenden und Zurücksetzen der Testeinstellungen waren die Grafikoptionen, die Tastenbelegung, alle elf Spielstände mit Vorschaubildern und das Erfolgsprofil samt Sicherung bytegleich mit dem Stand vor dem Test.

Die Kontrolle der installierten Dialogdaten ergab 5.532 Einträge. Die 19 zusätzlichen Einträge für Pattys frühere Reparaturen und die alternative Kanonenabgabe sind entfallen. Alle 17.793 Texte der Originalgespräche bleiben erhalten. Die einzige Änderung an Texten betrifft die Beschreibung von Akandos Diamant auf Deutsch, Englisch und Französisch.

Die 63 Prüfungen der Spielerweiterung, 149 Prüfungen der Einstellungen und 26 Prüfgruppen der Spieldaten waren erfolgreich. Der Installationstest umfasste auch Updates von 0.3.0, 0.4.0 und 0.4.1, die Rücknahme bei gesperrten Dateien und das Entfernen des Patches.

### Frühere Tests mit 0.4.0 und 0.4.1

Im Fenster mit 1280 × 720 Pixeln zeigte Steam bei Version 0.4.0 trotz aktiviertem Limit im Hauptmenü über 2.300 FPS und am Strand 120 bis 184 FPS. Nach dem Update auf **0.4.1** zeigte Steam im Hauptmenü sowie bei drei Stichproben in der Festung von Caldera jeweils **60 FPS**. Die interne Messung während des Spielens ergab 58,91 FPS über 120 Bildabstände. Die Spielstände lagen an verschiedenen Orten. Ein Test im Vollbild und die Wirkung an einzelnen Türschwellen stehen noch aus.

In 0.4.1 ließ sich das damalige Reparaturmenü bei Patty öffnen und verlassen. Dieser Test prüfte nur die Navigation. In 0.4.2 entfällt das Menü.

Beim Installationstest von 0.4.1 funktionierten Updates von 0.3.0 und 0.4.0 einschließlich der Rücknahme bei gesperrten Dateien. Alle 44 Prüfungen der Spielerweiterung, 149 Prüfungen der Einstellungen und 26 Gruppen von Spieldatenprüfungen waren erfolgreich.

## Weitere Spielkorrekturen und Optionen

Die Spieldaten und die automatischen Prüfungen decken unterschiedliche Situationen ab. Für einzelne Quests steht der Praxistest noch aus.

- Die **Spielkorrekturen** betreffen unter anderem Websters Pistolenunterricht, Wilsons Handel, den Schutz von Akandos Diamant, die Verteilung von Crows Beute und Pattys Auskunft über die Kanonen.
- **Venturo** lässt sich nach Basils Tod auf den Rückweg ansprechen, falls die automatische Szene ausbleibt und er dem Helden noch folgt.
- **Optional** sind der Geländeausgleich beim Schleichen, kürzere Taschendiebstahlszenen und längere hohe Detailstufen für Pflanzen. Die drei Häkchen sind bei der Erstinstallation aus.
- **Bild & Laden …** enthält umkehrbare Einstellungen für Speicherbedarf, Start mit schwarzem Bild und Kameraruckeln. Bei blockierten Türschwellen kannst du hier auch die Bildrate auf 60 begrenzen. Die beiden Bildratenoptionen schließen sich gegenseitig aus.

## Einrichten

1. Beende Risen 2. Falls du früher einen separaten Zähler verwendet hast, schließe ihn ebenfalls.
2. Entpacke die ZIP-Datei in einen eigenen Ordner außerhalb des Spiels. Öffne dort **Risen2-Community-Patch-Setup.exe**.
3. Kontrolliere den erkannten Spielordner. Über **Auswählen …** kannst du den Ordner `Risen 2` mit dem Unterordner `system` selbst angeben.
4. Lass für das vollständige Paket die Häkchen bei **Erfolgsfortschritt und automatische Korrekturen** und **Spielkorrekturen** gesetzt. Wähle bei Bedarf einzelne optionale Anpassungen. Klicke auf **Einrichten** und anschließend auf **Prüfen**. Bei einer vollständigen Installation bestätigt das Setup sieben von sieben Dateien.
5. Schließe das Setup und starte Risen 2 über Steam. Du kannst einen vorhandenen Spielstand laden. Behalte einen früheren Spielstand in einem eigenen Speicherplatz, bis du mit den Änderungen zufrieden bist.

Das Setup arbeitet offline und erzeugt vier Patcharchive aus deiner eigenen Installation. Der Erfolgszähler läuft im Spiel. Du brauchst keinen weiteren Patch, keinen separaten Zähler, keine Startoption und keinen Hintergrunddienst. Die ursprüngliche Spiel-EXE, die Steam-API und deine Speicherstände bleiben beim Einrichten unverändert.

Gespeicherte Questentscheidungen und bereits geladene Weltobjekte können ihren bisherigen Zustand behalten. Besonders Kartenmarkierungen, bereits geöffnete Truhen und schon beendete Gespräche lassen sich am zuverlässigsten mit einem früheren Spielstand prüfen.

## Affentrainer prüfen

Lade einen Spielstand nach dem Unterricht und warte, bis du wieder den Helden steuerst. Öffne **Charakter → Fähigkeiten → Gerissenheit → Affentrainer**. Bei erlernter Fähigkeit leuchtet der Kreis links gold. Wähle den Eintrag aus, um die Bestätigung rechts unten zu lesen. In einem Spielstand vor dem Unterricht muss der Kreis dunkel bleiben.

Die Zeile **Affentrainer** in `%LOCALAPPDATA%\Risen2\Erfolgsfortschritt\Status.txt` nennt den zuletzt geprüften Zustand. Die Anzahl der Wiederherstellungen gilt für die gesamte laufende Sitzung. Sie kann nach dem Wechsel auf einen Spielstand ohne Ausbildung weiterhin größer als null sein.

## Die automatische Pistolenreparatur prüfen

Die Zeile **Pistole** in `%LOCALAPPDATA%\Risen2\Erfolgsfortschritt\Status.txt` zeigt den letzten Prüfstand und die Anzahl bestätigter Reparaturen seit dem Spielstart. Im Spiel erscheint dazu keine Meldung.

Zum Testen die Pistole im Inventar ausrüsten, passende Kugeln oder Schrot bereithalten und einen eigenen Spielstand anlegen. Nach dem Laden die Waffen wegstecken und die Munitionsanzeige prüfen. Dieselbe Kontrolle ist nach der Rückkehr vom Äffchen möglich. Wenn die Zuordnung weiterhin fehlschlägt, kannst du die Waffe im normalen Inventar ablegen und wieder anlegen.

Die Prüfung für 13 Waffen und beide Munitionsarten wurde mit simulierten Inventaren getestet. Ob sie einen tatsächlich auftretenden Fehler nach dem Laden oder nach dem Einsatz des Äffchens behebt, ist noch offen.

## Den Zähler nach einem Neustart kontrollieren

Öffne im Windows-Explorer `%LOCALAPPDATA%\Risen2\Erfolgsfortschritt\Status.txt`. Ratten zählen zum Eintrag **Ambienttiere**. Andere kleine Tiere können ebenfalls zählen. „Erhaltenes Gold“ erfasst die Einnahmen über mehrere Sitzungen hinweg. Der aktuelle Inhalt des Geldbeutels kann davon abweichen.

1. Warte nach einem gezählten Ereignis kurz, bis in der Datei „Fortschritt gespeichert“ und der neue Wert stehen. Öffne die Datei erneut, wenn der Editor noch die alte Fassung anzeigt.
2. Beende Risen 2 vollständig und starte es erneut über Steam.
3. Prüfe den Zeitstempel und die neue Prozessnummer neben „PID“. Sobald „Gesicherten Stand im Spiel bestaetigt“ erscheint, hat die Mod die Werte in der neuen Sitzung geprüft. Die Datei bleibt nach dem Beenden liegen. Eine alte Uhrzeit allein belegt daher keinen erfolgreichen Neustart.

Das lokale Profil liegt unter `%LOCALAPPDATA%\Risen2\Erfolgsfortschritt\<Steam-Kontonummer>\`. Die Datei `Fortschritt.dat` enthält den letzten gesicherten Stand, `Fortschritt.dat.bak` die vorherige Fassung. Ein Start ohne Zuwachs lässt die Sicherung bestehen. Sichere bei einem PC-Wechsel beide Dateien. Die Mod überträgt das Profil nicht selbst über Steam Cloud.

Die Mod führt die Zähler pro Steam-Konto über Spielstände und Durchgänge hinweg fort. Sie erfasst unter anderem Ambienttiere, Monster, Gold, Quests, Schlösser, Schätze, Schiffsreisen und Trinkduelle. Sie vergibt keine Steam-Erfolge selbst. Bereits verlorene Einzelsitzungen kann sie nicht nachträglich addieren.

## Welche Zähler bleiben nach dem Neustart erhalten?

Der Patch sichert den Fortschritt für die 16 im [Steam-Community-Leitfaden](https://steamcommunity.com/sharedfiles/filedetails/?id=179681304) aufgeführten Sammelerfolge mit Neustartproblemen. Zusätzlich merkt er sich die drei Truhen für den DLC-Erfolg „Grabräuber“. Die folgende Liste zeigt die Ziele für die Steam-Version.

| Zähler | Ziel | Steam-Erfolg |
|---|---:|---|
| Getötete Monster | 10 | Einsteiger |
| Getötete Monster | 500 | Viehtreiber |
| Getötete Monster | 2.000 | Großwildjäger |
| Getötete Riesenkrabben | 10 | Krabbenfänger |
| Getötete Meeresmonster | 50 | Hochseefischer |
| Getötete Ambienttiere, etwa Ratten | 20 | Friedhof der Kuscheltiere |
| Erhaltenes Gold | 1.000 | Sparfuchs |
| Erhaltenes Gold | 100.000 | Goldesel |
| Erhaltenes Gold | 300.000 | Krösus |
| Abgeschlossene Quests | 250 | Der Fleißige |
| Geknackte Schlösser | 100 | Kleptomane |
| Gehobene Schätze | 50 | Buddler |
| Schiffsreisen | 20 | Seefahrer |
| Einsätze des Äffchens | 20 | Affentanz |
| Gewonnene Trinkduelle | 10 | Trunkenbold |
| Erlernte Fähigkeiten | Jede einmal | Allroundtalent |
| Tödliche Truhen auf der Schatzinsel | Jede der drei einmal | Grabräuber |

Für die drei Monsterziele verwendet das Spiel einen gemeinsamen Zähler, ebenso für die drei Goldziele. Bei „Allroundtalent“ speichert der Patch beide Felder für bereits erlernte Fähigkeiten. Bei „Grabräuber“ sichert er die Markierungen für Ramsay, Stubbings und Wallace einzeln. Diese fünf Felder stehen im Erfolgsprofil und fehlen in der Kurzansicht der Statusdatei.

Der Patch erhält die vom Spiel erfassten Werte. Die eigentliche Freischaltung prüft Risen 2. Beim Erfolg „Friedhof der Kuscheltiere“ wurde die gesamte Kette bis zur Steam-Freischaltung im Spiel nachgewiesen. Die übrigen Einträge beschreiben den Umfang der Speicherung.

## Übernommene Spielkorrekturen aus 0.3.0

Die folgenden **21 Spielkorrekturen** sind in 0.5.0 weiterhin enthalten. Die Liste enthält Hinweise zum Verlauf einzelner Quests.

### Lehrer und Fähigkeiten

1. **Booze** prüft für „Mut antrinken“ die richtige Lernvoraussetzung.
2. **Webster** prüft für „Kritischer Treffer“ die richtige Lernvoraussetzung.
3. **Alvarez** bietet auch nach dem Fund aller vier Artefakte noch Unterricht als Schwertmeister an.
4. **Severin** bleibt als Lehrer verfügbar, wenn du ihm geraten hast, seinen Männern das Kämpfen beizubringen.
5. **Affentrainer** lässt sich bei Flannigan und Quinn nur einmal erlernen und bezahlen. Beide Lehrer berücksichtigen dieselbe Ausbildung.

### Gegenstände und Handel

6. Der **Speer des Kriegers** lässt sich weder verkaufen noch werfen. So bleibt der Questgegenstand erhalten.
7. Der **Blutopferdolch** lässt sich in Slaynes Szene nicht mehr doppelt erbeuten.
8. **Blut der Ahnen** erhältst du von Osamu auch dann, wenn du Garcia mithilfe des Deserteurs enttarnt hast.
9. **Äffchen bei Händlern** bleiben nach der Ausbildung bei Flannigan und Quinn im Angebot, unabhängig davon, welcher der beiden dich unterrichtet hat.
10. **Narrensaft** hat ein eigenes Symbol, lässt sich verkaufen und wird im Inventar passend einsortiert.
11. Die Beschreibung für **„Weißer Diamant“** stellt auf Deutsch, Englisch und Französisch klar, dass der Held den Stein von Akando gestohlen hat.
12. Der **Früchtekorb** wird bei der Übergabe an Slick aus dem Inventar entfernt. Yuzuki bietet ihn danach nicht erneut an.

### Quests und Belohnungen

13. **„Der Bericht des Spähers“** wird abgebrochen, wenn du dich für Chani entscheidest und den Auftrag dadurch nicht mehr erfüllen kannst.
14. **„Durchsuche Garcias Besitz“** lässt sich nach dem Fund des Logbuchs über Pattys ursprüngliches Gespräch abschließen, auch wenn du die Insel der Toten schon erledigt hast.
15. **„Fleisch für den Koch“** bleibt nicht länger offen, wenn Osorio die Beschaffung des Fleisches selbst übernimmt.
16. **„Klingen für Cooper“** bringt dir den im Gespräch versprochenen „Schwertgriff Königsschwert“.
17. **Osorios Teilbelohnung** erhältst du auch, wenn du ohne vorheriges Gespräch mit Thompkins zurückkehrst. Der zugehörige Dialog zahlt einmalig 150 Gold aus.

### Handlung und Begleiter

18. **Severin in Caldera** kündigt nach deiner Rückkehr die bereits aufgebrochene Expedition von Corrientes nicht mehr an.
19. Auf die **Insel der Toten** kannst du auch per Schnellreise keine regulären Crewmitglieder mehr mitnehmen. Stahlbarts Geist bleibt als Begleiter verfügbar.

### Weitere Korrekturen

20. Bei **„Largos Kopftuch“** kannst du Riley auch dann erneut herausfordern, wenn du zuerst nachgegeben oder das Duell verloren hast.
21. **Fliegende Papageien** lassen sich nicht mehr zum Goldverdienen einsammeln. Der Patch entfernt außerdem den Telekinese-Aufruf, der beim Heranholen zum Absturz führen konnte.

### Stand der Prüfung

Die 21 Änderungen aus Version 0.3.0 wurden damals anhand der erzeugten Spieldaten geprüft. Risen 2 hatte die damaligen drei Archive geladen und einen bestehenden Spielstand geöffnet. Der Praxistest aller 21 Situationen steht noch aus.

## Prüfen, reparieren und entfernen

- **Prüfen** kontrolliert die ausgewählten Bestandteile. **Einrichten** ergänzt fehlende Dateien und aktualisiert erkannte eigene Patcharchive. Bei fremden oder veränderten Dateien bricht das Setup ab und zeigt den betroffenen Pfad an.
- **Spieloptionen ändern** kannst du durch Setzen oder Entfernen der optionalen Häkchen und erneutes **Einrichten** bei ausgewählten Spielkorrekturen. Das Setup erkennt deine bisherige Auswahl beim Öffnen.
- **Bild & Laden …** speichert deine persönlichen Einstellungen. Das 60-FPS-Limit und die Korrekturen für Pistolen und „Affentrainer“ laufen in derselben Erweiterung wie der Erfolgszähler. Über **Zurücksetzen** kannst du die gespeicherten Werte wiederherstellen. Verwende diese Schaltfläche auch vor einer vollständigen Deinstallation, wenn du diese Einstellungen rückgängig machen möchtest.
- **Entfernen** löscht die ausgewählten, anhand ihrer Prüfsummen erkannten Patchdateien. Beende das Spiel vorher. Um nur die Spielkorrekturen zu entfernen, lasse ausschließlich deren Häkchen gesetzt. Das Erfolgsprofil und die Spielstände bleiben erhalten.
- **Andere Mods** können dieselben Dateinamen oder denselben Loader verwenden. Das Setup erkennt Kollisionen mit den geprüften Archiven und Erweiterungen, kann aber keine vollständige Kompatibilität garantieren. Installiere keine zweite Fassung derselben Spielkorrekturen parallel.
- **Beschädigtes Profil**. Falls der Status die Wiederherstellung verweigert, beende das Spiel und sichere den Profilordner separat. Bewahre die fehlerhafte Datei unter einem anderen Namen auf. Lege bei intakter Sicherung eine Kopie von `Fortschritt.dat.bak` als `Fortschritt.dat` an. Dabei gehen Änderungen seit dieser Sicherung verloren.

### Dateien im Spielordner

| Pfad | Inhalt |
|---|---|
| `system\version.dll` | [Ultimate ASI Loader 10.1.4](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/tag/v10.1.4) von ThirteenAG, 32 Bit. Die MIT-Lizenz liegt bei. |
| `system\version.ini` | Einstellungen des Loaders |
| `system\scripts\Risen2-Erfolgsfortschritt.asi` | Integrierter Erfolgszähler, automatische Korrekturen für Pistolen und „Affentrainer“ und optionales 60-FPS-Limit, Version 0.5.0 |
| `data\common\templates.p01` | Gegenstandsvorlagen und gegebenenfalls zusätzliche Pflanzenvorlagen |
| `data\common\projects.p01` | Änderungen an Fundorten, Interaktionen und Markierungen, optional an Pflanzen |
| `data\compiled\library.p01` | Dialoge, Lernbedingungen, Questlogik und optionaler Geländeausgleich |
| `data\compiled\strings.p00` | Korrigierte Beschreibung des weißen Diamanten in drei Sprachen |

Als Referenz für die Fehlerbilder diente [Baltrams Unofficial Patch 0.5](https://www.moddb.com/games/risen-ii-dark-waters/downloads/risen-2-unofficial-patch-v05). Die Umsetzung im Community-Patch hat eigene Regeln und erzeugt ihre Daten lokal. Das Setup enthält keine Dateien dieses Fremdpatches und lädt ihn nicht herunter.

## Frühere Tests mit 0.4.0

**Steam-Praxistest am 26. Dezember 2026.** Nach dem Update von 0.3.0 stimmten sieben von sieben Patchdateien. Der Risen-2-Prozess öffnete alle vier Patcharchive und den integrierten Zähler. Das Hauptmenü erschien und der vorhandene Schnellspielstand in Caldera ließ sich laden. Der neue Prozess bestätigte 20 Ambienttiere, 500 erhaltenes Gold und zwei Quests. Nach dem Beenden waren alle acht Spielstände, ihre Vorschaubilder, Erfolgsprofil, Sicherung und Benutzereinstellungen bytegleich.

Der damals geprüfte Spielstand lag vor der Rettung am Strand. Die späteren Quests wurden in diesem Durchlauf nicht erreicht. Bei 0.4.0 ließ das Spiel höhere Bildraten als den eingetragenen Wert zu. Das direkte 60-FPS-Limit kam mit 0.4.1 hinzu.

Der Installationstest von 0.4.0 deckte die Neuinstallation, das Update von 0.3.0, die Rücknahme bei einer gesperrten Datei, den Schutz fremder Moddateien, alle acht Kombinationen der drei optionalen Anpassungen, Reparatur und Entfernung ab. Dazu gehörten 25 Zählertests, 104 Prüfungen der persönlichen Einstellungen und 26 Gruppen von Datenprüfungen. Die damals geprüfte alternative Kanonenabgabe bei Patty wurde in 0.4.2 entfernt.

## Früherer Spieltest des Erfolgszählers mit 0.3.0

Im Praxistest unter Windows wurde ein bestehender Spielstand geladen. Nach einer weiteren Ratte stieg der Zähler von 17 auf 18. Nach vollständigem Beenden und einem neuen Steam-Start standen im Spiel und im Profil jeweils **18 von 20 Ambienttieren, 500 Gold und zwei Quests**. Die acht vorhandenen Spielstände blieben bytegleich. Der Spielprozess öffnete alle drei Archive und lud den integrierten Zähler.

**Steam-Test bestanden.** Nach dem Neustart zählten zwei weitere Ratten einzeln von 18 auf 19 und dann auf 20. Beim zweiten Schritt schaltete Steam **„Friedhof der Kuscheltiere“** frei. Der Freischaltzeitpunkt stimmte auf die Sekunde mit dem gespeicherten Zählerstand von 20 überein. Das Spiel und das Erfolgsprofil enthielten beide 20, die Sicherung enthielt 19. Der integrierte Zähler lief ohne Begleitprogramm.

Damit ist die Freischaltung für diesen Erfolg nach einem Neustart im Spiel bestätigt. Andere Erfolge sind damit noch nicht einzeln geprüft. Die Daten für die 21 Spielkorrekturen wurden auf die vorgesehenen Änderungen kontrolliert. Ein vollständiger Durchlauf aller betroffenen Spielsituationen steht noch aus.

## Für die Entwicklung

Die Quellen liegen im ZIP und auf GitHub unter `Quellcode`. Öffne PowerShell in diesem Ordner. Zum Bauen brauchst du Visual Studio C++ Build Tools, ein Windows SDK mit x86-Bibliotheken und den .NET-Framework-C#-Compiler. Mit `.\Build.ps1` prüfst du den Zähler, die Pistolenreparatur mit simulierten Inventaren, die Affentrainer-Korrektur mit simulierten Lektionsdaten, die Bildratenbegrenzung und die persönlichen Einstellungen und baust die Spielmod. `.\Build.ps1 -Package` erzeugt das Setup und das ZIP. Die Loader-Datei wird beim Bauen per SHA-256 geprüft.

Mit `.\Test-Installation.ps1 -Spielordner 'D:\SteamLibrary\steamapps\common\Risen 2'` prüfst du nach dem Paketbau Installation, Konflikterkennung, Reparatur und Entfernung. Passe den Beispielpfad an. Der Test legt im Build-Ordner eine temporäre Kopie der benötigten Originaldateien an. Dein echtes Spielverzeichnis dient dabei nur als Quelle.

Mit `-Python 'C:\Pfad\python.exe'` wird zusätzlich der unabhängige Leser für die Spieldaten ausgeführt. Er benötigt Python 3.9 oder neuer und verwendet nur die Standardbibliothek. Für die Tests der Updates und der Rücknahme nach einem Schreibfehler kannst du über `-Vorversion` die Pfade zu den bisherigen, vertrauenswürdigen Setups von 0.3.0, 0.4.0, 0.4.1, 0.4.2 und 0.4.3 als Liste angeben.
