# Die KI einrichten

Ohne KI zeigt StudyScope nur Beispielantworten. Sie haben zwei Möglichkeiten:

| | KI auf Ihrem Computer | KI im Internet |
|---|---|---|
| Kosten | keine | je nach Dienst, oft gibt es eine kostenlose Stufe |
| Datenschutz | nichts verlässt den Computer | Fragen und Textstellen gehen an den Dienst |
| Computer | braucht viel Arbeitsspeicher, am besten eine gute Grafikkarte | jeder Computer reicht |
| Internet | nur zum Herunterladen | immer |

Die Einstellung gilt für das offene Profil. Sie können also für jedes Profil eine andere KI wählen.

## Eine KI auf dem eigenen Computer {#ki-lokal}

So geht es mit Ollama:

1. Laden Sie Ollama von [ollama.com](https://ollama.com/download) herunter und installieren Sie es.
2. Öffnen Sie ein Terminal, geben Sie `ollama pull llama3.2` ein und drücken Sie {{taste:Enter}}. Damit laden Sie ein kleines Sprachmodell. Das kann einige Minuten dauern.
3. Öffnen Sie in StudyScope {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Wählen Sie oben {{Settings_Provider_Ollama}}.
5. Klicken Sie auf {{Settings_FindModels}} und wählen Sie das Modell aus.
6. Klicken Sie auf {{Settings_SaveConnect}}.

![Ollama als KI einrichten](ki-lokal.webp "Ollama als KI einrichten")

Mit [LM Studio](https://lmstudio.ai) geht es ähnlich: Laden Sie dort ein Modell, starten Sie den lokalen Server und wählen Sie in StudyScope {{Settings_Provider_LmStudio}}.

::: tipp
Kleine Modelle sind schnell, machen aber mehr Fehler. Ist Ihr Computer stark genug, probieren Sie ein größeres Modell aus.
:::

## Eine KI im Internet {#ki-cloud}

Dafür brauchen Sie einen API-Schlüssel. Das ist ein langes Passwort, mit dem StudyScope den Dienst in Ihrem Namen nutzt. Sie bekommen ihn beim Anbieter:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Erstellen Sie beim Anbieter einen Schlüssel und kopieren Sie ihn.
2. Öffnen Sie {{pfad:☰/Menu_Settings/Menu_SettingsAi}} und wählen Sie den Anbieter.
3. Fügen Sie den Schlüssel ein.
4. Klicken Sie auf {{Settings_FetchModels}} und wählen Sie ein Modell.
5. Klicken Sie auf {{Settings_SaveConnect}}. StudyScope prüft den Schlüssel und sagt Ihnen, wenn etwas nicht stimmt.

![Einen Dienst im Internet einrichten](ki-cloud.webp "Einen Dienst im Internet einrichten")

::: hinweis
**Behandeln Sie den Schlüssel wie ein Passwort.** Wer ihn kennt, kann auf Ihre Kosten arbeiten. Was ein Dienst kostet und was er mit Ihren Daten macht, steht beim Anbieter. Verwenden Sie keine vertraulichen Unterlagen, wenn diese nicht an den Dienst gehen sollen.
:::

Andere Dienste wie Groq oder OpenRouter richten Sie über {{Settings_Provider_Custom}} ein. Dort tragen Sie die Server-Adresse und den Modellnamen selbst ein.

## In welcher Sprache die KI schreibt {#ki-sprache}

Unter {{Settings_OutputLanguage}} wählen Sie die Sprache der Ergebnisse:

- {{OutputLanguage_FollowUi}}: dieselbe Sprache wie Knöpfe und Menüs.
- {{OutputLanguage_FollowDocuments}}: die Sprache Ihrer Unterlagen.
- Oder eine bestimmte Sprache, zum Beispiel wenn Sie Englisch lernen.

Vorhandene Ergebnisse behalten ihre Sprache. Weicht sie von der Oberfläche ab, sehen Sie ein kleines Kennzeichen wie „EN“.
