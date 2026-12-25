# Aktualisieren, entfernen, umziehen

## Auf eine neue Version aktualisieren {#update-neue-version}

StudyScope aktualisiert sich nicht von selbst.

1. Sehen Sie über {{pfad:☰/Menu_Help/Menu_About}} nach, welche Version Sie haben.
2. Laden Sie die neue Version von der Download-Seite herunter: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Schließen Sie StudyScope.
4. Starten Sie die neue Datei wie bei der ersten Installation. Sie müssen vorher nichts entfernen.

Ihre Profile, Einstellungen und Lernstände bleiben erhalten.

## StudyScope entfernen {#update-entfernen}

- **Windows:** Öffnen Sie die Windows-Einstellungen, dann „Apps“ und „Installierte Apps“. Suchen Sie StudyScope und wählen Sie „Deinstallieren“.
- **Linux:** Klicken Sie im Anwendungsmenü mit der rechten Maustaste auf StudyScope und wählen Sie den Eintrag zum Deinstallieren.

Das Programm fragt, ob auch Ihre Daten weg sollen: {{SetupStrings:Uninstall_DeleteUserData}}. Ohne Häkchen bleiben sie erhalten. Mit Häkchen sind sie endgültig gelöscht. Ihre eigenen PDF-, TXT- und CSV-Dateien rührt StudyScope in keinem Fall an.

## Wo Ihre Daten liegen {#update-speicherort}

| System | Ihre Daten | Offline-Stimmen |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Unter Windows öffnen Sie den Ordner mit Ihren Daten so: {{taste:Win+R}} drücken, `%APPDATA%\StudyScope` eingeben, {{taste:Enter}} drücken.

In diesem Ordner stehen Profile, Karteikarten, Quizfragen und alle anderen Ergebnisse. Ihre Dokumente liegen dort nicht. StudyScope merkt sich nur, wo sie sind.

## Sichern oder auf einen anderen Computer umziehen {#update-umzug}

1. Schließen Sie StudyScope.
2. Kopieren Sie den ganzen Ordner „Ihre Daten“ aus der Tabelle oben, zum Beispiel auf einen USB-Stick.
3. Installieren Sie StudyScope auf dem neuen Computer und schließen Sie es wieder.
4. Kopieren Sie den Ordner dort an dieselbe Stelle.
5. Kopieren Sie auch Ihre Dokumente. Liegen sie danach in einem anderen Ordner, fügen Sie sie in StudyScope neu hinzu.
6. Benutzen Sie die Offline-Stimme? Dann [laden Sie die Stimmen neu herunter](#audio-offline-stimme). Sie liegen in einem eigenen Ordner und ziehen nicht mit um.

::: hinweis
**API-Schlüssel müssen Sie neu eintragen.** Sie sind an Ihr altes Benutzerkonto gebunden und lassen sich auf einem anderen Computer nicht lesen. Das schützt Sie, falls jemand die Dateien kopiert.
:::
