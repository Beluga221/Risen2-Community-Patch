# Windows-Setup bauen und signieren

[Windows-Setup starten](https://github.com/Beluga221/Risen2-Community-Patch/actions/workflows/windows.yml) · [Code signing policy](../../docs/Code-signing-policy.md) · [GitHub-Anbindung von SignPath](https://docs.signpath.io/trusted-build-systems/github)

Jeder Push auf einen Zweig und jeder Pull Request nach `main` durchläuft die Windows-Prüfungen. Diese Builds kommen ohne SignPath-Zugang und ohne installierte Spieldateien aus. Sie prüfen auch alle acht Sprachen der Oberfläche mit erzeugten Konfigurationsdateien. Installation, Aktualisierung und Deinstallation mit echten Spielarchiven bleiben Teil der [lokalen Abnahme](../../Quellcode/README.md#installation-testen).

## Ein Testpaket anfordern

Wähle in **Actions → Windows-Setup → Run workflow** den Zweig `main`. Lass den Haken für die Signatur aus. Nach einem erfolgreichen Push oder manuellen Lauf liegt unter **Artifacts** drei Tage lang ein ausdrücklich unsigniertes Testpaket. Die Zusammenfassung zeigt die SHA-256-Werte von EXE, Spielmodul und ZIP.

Beim manuellen Probelauf lädt ein zweiter Windows-Rechner das ZIP und das separat bereitgestellte Setup. Er prüft, ob die Dateien zusammengehören und die Freigabe an der fehlenden Signatur scheitert. Ein grüner Probelauf bestätigt diesen Schutz. Die SignPath-Umgebung wird dabei nicht verwendet.

## Nach der Aufnahme durch die SignPath Foundation

1. Sichere GitHub und SignPath mit einem zweiten Faktor. Verknüpfe in SignPath das Projekt über **Trusted Build Systems → GitHub.com** mit `https://github.com/Beluga221/Risen2-Community-Patch`. Beschränke die Freigabe auf GitHub-gehostete Runner, den Zweig `main` und den Workflow [windows.yml](../workflows/windows.yml).
2. Hinterlege [installer.xml](installer.xml) als Artefaktkonfiguration. Der ZIP-Umschlag der GitHub-Aktion enthält nur `Risen2-Community-Patch-Setup.exe`. Die Regel verlangt den Originaldateinamen, den Produktnamen **Risen 2 Community-Patch** und dieselbe vierteilige Datei- und Produktversion. Der Workflow übergibt die geprüfte Version als Parameter `version`.
3. Wähle eine Richtlinie mit dem Zertifikat der Stiftung, Authenticode-Zeitstempel und persönlicher Freigabe durch [Beluga221](https://github.com/Beluga221). Der technische Zugang darf Signaturanfragen nur einreichen. Er darf sie weder genehmigen noch die Richtlinie ändern.
4. Übernimm die von SignPath vergebenen Werte in die [GitHub-Umgebung](https://github.com/Beluga221/Risen2-Community-Patch/settings/environments) **signpath**. Nur der Zweig `main` darf diese Umgebung verwenden.

| Eintrag | Art | Wert aus SignPath |
| --- | --- | --- |
| `SIGNPATH_ORGANIZATION_ID` | Variable | ID der Organisation |
| `SIGNPATH_PROJECT_SLUG` | Variable | Kurzname des Projekts |
| `SIGNPATH_SIGNING_POLICY_SLUG` | Variable | Kurzname der Freigaberichtlinie |
| `SIGNPATH_ARTIFACT_CONFIGURATION_SLUG` | Variable | Kurzname der Konfiguration aus `installer.xml` |
| `SIGNPATH_API_TOKEN` | **Secret** | Token des technischen Einreichers |

Den Token ausschließlich als **Environment secret** speichern. Er gehört weder ins Repository noch in ein Ticket oder ein Protokoll. Kein privater Zertifikatsschlüssel wird bei GitHub gespeichert.

## Eine Ausgabe freigeben

1. Prüfe den Commit auf `main` und die Ergebnisse der lokalen Spieltests. Verwende für einen neuen Download eine freie Versionsnummer. Vergleiche bei einem Compilerwechsel den Hash des Spielmoduls mit dem [Prüfbericht](../../docs/Pruefbericht.md) und teste das Update auf einer Spielkopie.
2. Starte **Windows-Setup** auf `main` und wähle diesmal die Signaturanfrage aus. Fehlen Zugangsdaten, stoppt der Auftrag vor der Übermittlung. Andere Zweige und Pull Requests haben keinen Zugriff auf die Signatur.
3. Vergleiche in SignPath Projekt, Commit, Version und Dateinamen mit dem Actions-Lauf. Gib die Anfrage persönlich frei. Der Auftrag wartet bis zu einer Stunde. Prüfe bei einem Timeout den offenen Auftrag vor einem erneuten Versuch.
4. Nach der Freigabe kontrolliert GitHub die gültige Windows-Signatur der **SignPath Foundation**, den Zeitstempel und den unveränderten Inhalt des Programms. Nur der PE-Prüfsummenwert, der Verweis auf die Zertifikatstabelle und die angehängte Signatur dürfen sich ändern.
5. Lade das Artefakt **Signiert-…** innerhalb von 14 Tagen herunter. Es enthält die geprüfte `…-signiert.zip` und ihre neue `.sha256`. Teste die ausgepackte EXE erneut. Verwende zum Veröffentlichen die beiden inneren Dateien, gib den Signaturstatus an und verlinke die [Code signing policy](../../docs/Code-signing-policy.md) im Veröffentlichungstext.

Der Workflow hat Leserechte auf das Repository. Er ersetzt keine Downloads und veröffentlicht keine Releases.
