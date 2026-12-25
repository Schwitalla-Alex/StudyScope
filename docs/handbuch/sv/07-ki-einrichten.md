<!-- quelle: ab20b0921c3e -->
# Ställa in AI

Utan AI visar StudyScope bara exempelsvar. Du har två möjligheter:

| | AI på din dator | AI på internet |
|---|---|---|
| Kostnad | ingen | beror på tjänsten, ofta finns en kostnadsfri nivå |
| Dataskydd | inget lämnar datorn | frågor och textavsnitt skickas till tjänsten |
| Dator | behöver mycket minne, helst ett bra grafikkort | vilken dator som helst duger |
| Internet | bara för nedladdningen | alltid |

Inställningen gäller för den öppna profilen. Du kan alltså välja en egen AI för varje profil.

## En AI på din egen dator {#ki-lokal}

Så gör du med Ollama:

1. Ladda ned Ollama från [ollama.com](https://ollama.com/download) och installera det.
2. Öppna en terminal, skriv `ollama pull llama3.2` och tryck på {{taste:Enter}}. Då laddas en liten språkmodell ned. Det kan ta några minuter.
3. Öppna {{pfad:☰/Menu_Settings/Menu_SettingsAi}} i StudyScope.
4. Välj {{Settings_Provider_Ollama}} högst upp.
5. Klicka på {{Settings_FindModels}} och välj modellen.
6. Klicka på {{Settings_SaveConnect}}.

![Ställa in Ollama som AI](ki-lokal.webp "Ställa in Ollama som AI")

Med [LM Studio](https://lmstudio.ai) gör du på liknande sätt: ladda ned en modell där, starta den lokala servern och välj {{Settings_Provider_LmStudio}} i StudyScope.

::: tipp
Små modeller är snabba men gör fler fel. Har du en kraftfull dator kan du prova en större modell.
:::

## En AI på internet {#ki-cloud}

För det behöver du en API-nyckel. Det är ett långt lösenord som StudyScope använder för att nå tjänsten i ditt namn. Du får den hos leverantören:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Skapa en nyckel hos leverantören och kopiera den.
2. Öppna {{pfad:☰/Menu_Settings/Menu_SettingsAi}} och välj leverantören.
3. Klistra in nyckeln.
4. Klicka på {{Settings_FetchModels}} och välj en modell.
5. Klicka på {{Settings_SaveConnect}}. StudyScope kontrollerar nyckeln och säger till om något inte stämmer.

![Ställa in en tjänst på internet](ki-cloud.webp "Ställa in en tjänst på internet")

::: hinweis
**Var lika försiktig med nyckeln som med ett lösenord.** Den som har den kan använda tjänsten på din bekostnad. Vad en tjänst kostar och vad den gör med dina data står hos leverantören. Använd inte konfidentiellt material om det inte får skickas till tjänsten.
:::

Andra tjänster, som Groq eller OpenRouter, ställer du in med {{Settings_Provider_Custom}}. Där skriver du själv in serveradressen och modellens namn.

## Vilket språk AI:n skriver på {#ki-sprache}

Under {{Settings_OutputLanguage}} väljer du språk för resultaten:

- {{OutputLanguage_FollowUi}}: samma språk som i knappar och menyer.
- {{OutputLanguage_FollowDocuments}}: samma språk som i ditt material.
- Eller ett bestämt språk, till exempel om du lär dig engelska.

Resultat som redan finns behåller sitt språk. Om det skiljer sig från gränssnittets språk ser du en liten märkning, till exempel ”EN”.
