# Probleme lösen, Datenschutz und mehr

## Wenn etwas nicht klappt {#hilfe-probleme}

| Problem | Lösung |
|---|---|
| Die Antworten passen nicht oder wirken wie Beispiele. | Steht in der Statusleiste {{Provider_FakeAi}}? Dann [richten Sie eine KI ein](#ki-einrichten). |
| Die KI findet nichts in meinen Unterlagen. | Ist das richtige Dokument angehakt? Enthält das PDF [echten Text](#dokumente-hinzufuegen)? |
| Ollama wird nicht gefunden. | Läuft Ollama? Starten Sie es und klicken Sie noch einmal auf {{Settings_FindModels}}. |
| Der API-Schlüssel wird abgelehnt. | Kopieren Sie ihn beim Anbieter neu, ohne Leerzeichen davor oder dahinter. |
| Der Schlüssel ist nach einem Umzug weg. | Das ist Absicht. [Tragen Sie ihn neu ein.](#update-umzug) |
| Alles dauert sehr lange. | Haken Sie weniger Dokumente an oder nehmen Sie ein kleineres Modell. |
| Die KI antwortet unvollständig. | Versuchen Sie es noch einmal. Hilft das nicht, haken Sie weniger Dokumente an oder nehmen Sie ein größeres Modell. |
| ▶ ist grau. | Fahren Sie mit der Maus darüber. Dort steht der Grund. |
| MP3 oder MP4 geht nicht. | Installieren Sie [ffmpeg](#exporte-ffmpeg). |
| Ein Reiter fehlt. | Klicken Sie auf {{Tabs_More}} oder machen Sie das Fenster breiter. |

## Was mit Ihren Daten passiert {#hilfe-datenschutz}

StudyScope hat keinen eigenen Server und kein Benutzerkonto. Alles liegt auf Ihrem Computer. Daten verlassen ihn nur, wenn Sie einen dieser Dienste einrichten und benutzen:

| Dienst | Was er bekommt |
|---|---|
| KI im Internet | Ihre Fragen und passende Textstellen aus den angehakten Dokumenten |
| Gemini TTS | den Text, der vorgelesen wird |
| Websuche | nur, was Sie selbst als Frage oder Suchtext eingeben |

Beim Herunterladen der Offline-Stimme werden nur Dateien geholt, aber keine Texte verschickt. Mit einer KI auf dem eigenen Computer und der Offline-Stimme bleibt alles bei Ihnen.

## Fehler melden {#hilfe-melden}

- **Eine Übersetzung klingt falsch:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Etwas funktioniert nicht:** Beschreiben Sie das Problem [auf GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). Dafür brauchen Sie dort ein kostenloses Konto. Was Sie schreiben, können alle lesen. Sie können auch eine E-Mail schreiben, siehe [Kontakt](#hilfe-kontakt).

Schreiben Sie Ihre Version dazu. Sie steht unter {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Senden Sie keine API-Schlüssel und keine persönlichen Daten**, weder auf GitHub noch per E-Mail. Achten Sie auch bei Bildschirmfotos darauf.
:::

## Kontakt {#hilfe-kontakt}

- **E-Mail:** `info.schwitalla@gmail.com`
- **Web:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## StudyScope unterstützen {#hilfe-unterstuetzen}

StudyScope ist kostenlos und quelloffen, ohne Werbung und ohne Abo. Wenn es Ihnen hilft, können Sie die Entwicklung freiwillig mit einer Spende unterstützen: {{pfad:☰/Menu_Help/Menu_Support}}. Alle Funktionen stehen Ihnen auch ohne Spende offen.
