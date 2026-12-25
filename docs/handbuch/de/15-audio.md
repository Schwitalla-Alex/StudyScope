# Audio: Zusammenfassungen zum Anhören

Die KI schreibt aus Ihren Unterlagen einen Text zum Vorlesen, auf Wunsch als Gespräch zwischen zwei Personen. Ihr Computer liest ihn vor.

![Ein Podcast-Gespräch im Audio-Reiter](audio.webp "Ein Podcast-Gespräch im Audio-Reiter")

## Einen Beitrag erstellen {#audio-erstellen}

1. Haken Sie in der Seitenleiste die Dokumente an.
2. Öffnen Sie den Reiter {{Tab_Audio}} und klicken Sie auf {{Audio_New}}.
3. Wählen Sie ein Format und die Länge:
   - {{AudioFormat_Summary}}: eine Stimme fasst den Stoff zusammen.
   - {{AudioFormat_Podcast}}: zwei Stimmen unterhalten sich.
   - {{AudioFormat_Briefing}}: das Wichtigste in Kürze.
4. Klicken Sie auf {{Audio_GenerateScript}}.
5. Klicken Sie auf ▶.

Gefällt Ihnen ein Satz nicht, doppelklicken Sie darauf und ändern Sie ihn.

## Welche Stimme liest vor? {#audio-stimmen}

| Sprachausgabe | Kosten | Internet | Tondatei |
|---|---|---|---|
| Systemstimme | keine | nein, außer bei Stimmen mit dem Zusatz „online“ | nein |
| Offline-Stimme | keine | nur zum Herunterladen | ja |
| Google Gemini TTS | je nach Tarif | ja, der Text geht an Google | ja |

**Empfehlung: die Offline-Stimme.** Sie klingt gut, kostet nichts, und Ihr Text bleibt auf dem Computer. Es gibt sie für die meisten Sprachen, aber nicht für Dänisch, Kroatisch, Chinesisch und Japanisch.

## Die Offline-Stimme einrichten {#audio-offline-stimme}

1. Öffnen Sie {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Suchen Sie eine Stimme in Ihrer Sprache. Für Deutsch ist das zum Beispiel „Thorsten“.
3. Klicken Sie auf {{Offline_Download}} und dann auf {{Offline_DownloadNow}}. Das Programm dafür lädt StudyScope gleich mit.
4. Wählen Sie im Reiter {{Tab_Audio}} die Offline-Stimme aus.

![Stimmen herunterladen](offline-stimme.webp "Stimmen herunterladen")

Eine Stimme braucht rund 63 MB Speicherplatz. Für den Podcast können Sie eine zweite Stimme dazuladen, falls es für Ihre Sprache eine gibt. Dann klingen beide Personen verschieden.

## Eine Tondatei speichern {#audio-datei}

1. Wählen Sie die Offline-Stimme oder Gemini TTS.
2. Klicken Sie auf {{Audio_GenerateFile}} und bestätigen Sie.
3. Klicken Sie auf {{Audio_ExportWav}} oder {{Audio_ExportMp3}}.

Für MP3 brauchen Sie das kostenlose Zusatzprogramm [ffmpeg](#exporte-ffmpeg).

## Gut zu wissen {#audio-gut-zu-wissen}

- Die Wiedergabe läuft weiter, wenn Sie den Reiter wechseln. Anhalten können Sie sie auch in der Statusleiste.
- Haben Sie den Text geändert, müssen Sie die Tondatei neu erzeugen.
