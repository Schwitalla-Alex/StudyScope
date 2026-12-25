<!-- quelle: ab20b0921c3e -->
# Konfigurer AI

Uden AI viser StudyScope kun eksempelsvar. Du har to muligheder:

| | AI på din computer | AI på internettet |
|---|---|---|
| Pris | gratis | afhænger af tjenesten, der er ofte et gratisniveau |
| Databeskyttelse | intet forlader computeren | spørgsmål og tekststykker sendes til tjenesten |
| Computer | kræver meget hukommelse og helst et godt grafikkort | alle computere kan bruges |
| Internet | kun til download | altid |

Indstillingen gælder for den åbne profil. Du kan altså vælge forskellig AI til hver profil.

## En AI på din egen computer {#ki-lokal}

Sådan gør du med Ollama:

1. Download Ollama fra [ollama.com](https://ollama.com/download), og installer det.
2. Åbn en terminal, skriv `ollama pull llama3.2`, og tryk på {{taste:Enter}}. Så downloader du en lille sprogmodel. Det kan tage nogle minutter.
3. Åbn {{pfad:☰/Menu_Settings/Menu_SettingsAi}} i StudyScope.
4. Vælg {{Settings_Provider_Ollama}} øverst.
5. Klik på {{Settings_FindModels}}, og vælg modellen.
6. Klik på {{Settings_SaveConnect}}.

![Konfigurer Ollama som AI](ki-lokal.webp "Konfigurer Ollama som AI")

Med [LM Studio](https://lmstudio.ai) gør du næsten det samme: Download en model dér, start den lokale server, og vælg {{Settings_Provider_LmStudio}} i StudyScope.

::: tipp
Små modeller er hurtige, men laver flere fejl. Hvis din computer er kraftig nok, kan du prøve en større model.
:::

## En AI på internettet {#ki-cloud}

Til det skal du bruge en API-nøgle. Det er en lang adgangskode, som StudyScope bruger til at benytte tjenesten på dine vegne. Du får den hos udbyderen:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Opret en nøgle hos udbyderen, og kopiér den.
2. Åbn {{pfad:☰/Menu_Settings/Menu_SettingsAi}}, og vælg udbyderen.
3. Indsæt nøglen.
4. Klik på {{Settings_FetchModels}}, og vælg en model.
5. Klik på {{Settings_SaveConnect}}. StudyScope tjekker nøglen og siger til, hvis noget ikke stemmer.

![Konfigurer en tjeneste på internettet](ki-cloud.webp "Konfigurer en tjeneste på internettet")

::: hinweis
**Pas lige så godt på nøglen som på en adgangskode.** Den, der kender nøglen, kan bruge tjenesten for dine penge. Hos udbyderen kan du læse, hvad tjenesten koster, og hvad den gør med dine data. Brug ikke fortroligt materiale, hvis det ikke må sendes til tjenesten.
:::

Andre tjenester som Groq eller OpenRouter konfigurerer du med {{Settings_Provider_Custom}}. Dér skriver du selv serveradressen og modellens navn.

## Hvilket sprog AI’en skriver på {#ki-sprache}

Under {{Settings_OutputLanguage}} vælger du sproget for resultaterne:

- {{OutputLanguage_FollowUi}}: samme sprog som knapper og menuer.
- {{OutputLanguage_FollowDocuments}}: samme sprog som dit materiale.
- Eller et bestemt sprog, for eksempel hvis du er ved at lære engelsk.

Resultater, du allerede har, beholder deres sprog. Hvis det er et andet end sproget i brugerfladen, ser du et lille mærke, for eksempel »EN«.
