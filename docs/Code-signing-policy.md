# Code signing policy

Die [veröffentlichten Pakete](https://github.com/Beluga221/Risen2-Community-Patch/releases) mit Setup 0.5.0.0, 0.5.0.1, 0.5.1.0 und 0.5.1.1 sind **unsigniert**. Für künftige Windows-Setups bereiten wir die Signierung über die SignPath Foundation vor. Die Aufnahme steht noch aus.

## Was du beim Download prüfen kannst

Die Downloadseite jeder Ausgabe nennt den Signaturstatus und die SHA-256-Prüfsumme der ZIP-Datei. Eine Prüfsumme hilft beim Vergleichen der Dateien. Den Herausgeber einer signierten EXE prüfst du nach dem Entpacken über **Eigenschaften → Digitale Signaturen → Details**. Windows muss die Signatur als gültig melden.

Für eine mit diesem Verfahren signierte Ausgabe lautet der Herausgeber **SignPath Foundation**. Der folgende Hinweis gilt ausschließlich für solche Ausgaben.

> Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org/)

## Freigabe und Verantwortung

| Aufgabe | Verantwortlich |
| --- | --- |
| Entwicklung und Übernahme von Änderungen | [Beluga221](https://github.com/Beluga221) |
| Prüfung externer Beiträge | [Beluga221](https://github.com/Beluga221) |
| Freigabe jeder Signaturanfrage und Veröffentlichung | [Beluga221](https://github.com/Beluga221) |

[GitHub Actions](https://github.com/Beluga221/Risen2-Community-Patch/actions/workflows/windows.yml) erstellt das Setup aus dem öffentlichen Quellcode und testet es auf einem Windows-Rechner von GitHub. Eine Signaturanfrage ist ein gesonderter, manueller Schritt auf `main`. Jede Signatur erfordert eine persönliche Freigabe in SignPath. Der Ablauf prüft Herausgeber, Zeitstempel und Übereinstimmung mit dem getesteten Programm, bevor er ein signiertes Paket zur Veröffentlichung bereitstellt.

Die Signatur betrifft ausschließlich `Risen2-Community-Patch-Setup.exe`. Das Spielmodul ist darin eingebettet. Der [Ultimate ASI Loader von ThirteenAG](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/tag/v10.1.4) liegt unverändert mit seiner [eigenen Lizenz](../Ultimate-ASI-Loader-LICENSE.txt) bei. Das Projekt signiert keine Dateien anderer Entwickler oder des Spiels.

## Datenschutz

Das Setup und das Modul für den Erfolgsfortschritt enthalten keine Telemetrie. Sie senden keine Spielstände, Zählerstände oder Kontokennungen an die Projektbetreuung, GitHub oder SignPath. SignPath wird nur beim Erstellen einer Ausgabe angesprochen. Spieler brauchen dafür kein Konto.

- Das Setup sucht die lokale Steam-Installation und prüft die für den Patch benötigten Spieldateien. Änderungen an den Grafikeinstellungen und ihre Sicherung liegen unter `%LOCALAPPDATA%\Risen2\Config`.
- Das Spielmodul liest die Nummer des aktiven Steam-Kontos, um die Fortschritte verschiedener Konten zu trennen. Profil, Sicherung und Status liegen lokal unter `%LOCALAPPDATA%\Risen2\Erfolgsfortschritt`. Sie bleiben bei der Deinstallation erhalten.
- Der mitgelieferte ASI-Loader lädt das Modul im Spiel. Steam verarbeitet Erfolge nach den [Datenschutzbestimmungen von Valve](https://store.steampowered.com/privacy_agreement/). Für Downloads und freiwillige Fehlerberichte auf GitHub gilt die [Datenschutzerklärung von GitHub](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).

Eine [Fehlermeldung auf GitHub](https://github.com/Beluga221/Risen2-Community-Patch/issues/new/choose) ist öffentlich. Entferne persönliche Pfade und Kontokennungen vor dem Anhängen von Bildern oder Protokollen.

[Signaturregeln und technische Einrichtung](../.github/signpath/README.md) · [Bedingungen der SignPath Foundation](https://signpath.org/terms)
