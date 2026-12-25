# Unter Windows installieren

StudyScope läuft unter Windows 10 und 11. Die Installation gilt nur für Ihr Benutzerkonto. Administratorrechte brauchen Sie nicht.

## Herunterladen und starten {#windows-installieren}

1. Öffnen Sie die Download-Seite von StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Laden Sie die Datei mit der Endung `Setup.exe` herunter.
3. Starten Sie die Datei mit einem Doppelklick. Zeigt Windows eine blaue Warnung, lesen Sie den nächsten Abschnitt.
4. Klicken Sie sich mit {{SetupStrings:Button_Next}} durch den Assistenten. Die Vorgaben passen für die meisten.
5. Klicken Sie auf {{SetupStrings:Button_Install}} und zum Schluss auf {{SetupStrings:Button_Finish}}.

![Die erste Seite des Installationsprogramms](setup.webp "Die erste Seite des Installationsprogramms")

## Windows zeigt eine Warnung {#windows-warnung}

Beim ersten Start meldet Windows oft: „Der Computer wurde durch Windows geschützt“. Das heißt nicht, dass die Datei schädlich ist. Windows kennt das Programm nur noch nicht: StudyScope hat keine digitale Unterschrift, denn dafür wird meist ein kostenpflichtiges Zertifikat gebraucht.

![Die Warnung von Windows in zwei Schritten](smartscreen.webp "Zuerst ①, dann ② anklicken")

1. Klicken Sie auf den Link „Weitere Informationen“ (①).
2. Es erscheint ein neuer Knopf. Klicken Sie auf „Trotzdem ausführen“ (②).

Die Farbe des Fensters kann bei Ihnen anders sein.

::: hinweis
**Tun Sie das nur, wenn die Datei von der offiziellen Download-Seite stammt.** Haben Sie die Datei von woanders, löschen Sie sie und laden Sie sie neu herunter. Schalten Sie den Schutz von Windows nie ab. Das ist für StudyScope nicht nötig.
:::

## Download prüfen (für Vorsichtige) {#windows-pruefen}

Mit einer Prüfsumme stellen Sie fest, ob die Datei vollständig und unverändert ist.

1. Öffnen Sie den Ordner mit der Datei, klicken Sie mit der rechten Maustaste auf eine freie Stelle und wählen Sie „In Terminal öffnen“.
2. Geben Sie `Get-FileHash *Setup.exe` ein und drücken Sie {{taste:Enter}}.
3. Vergleichen Sie den Wert unter „Hash“ mit der Prüfsumme auf der Download-Seite. Groß- und Kleinschreibung spielt keine Rolle.

## Wenn das Setup WebView2 vermisst {#windows-webview2}

StudyScope braucht die „WebView2-Runtime“ von Microsoft. Unter Windows 11 ist sie schon da. Fehlt sie, sagt das Setup Bescheid. Sie bekommen sie kostenlos [bei Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
