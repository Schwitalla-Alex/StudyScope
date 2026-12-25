<!-- quelle: ab20b0921c3e -->
# Sette opp KI

Uten KI viser StudyScope bare eksempelsvar. Du har to muligheter:

| | KI på datamaskinen din | KI på internett |
|---|---|---|
| Kostnad | ingen | avhenger av tjenesten, ofte finnes det et gratisnivå |
| Personvern | ingenting forlater datamaskinen | spørsmål og tekstutdrag sendes til tjenesten |
| Datamaskin | trenger mye minne og helst et godt skjermkort | alle datamaskiner er gode nok |
| Internett | bare til nedlastingen | alltid |

Innstillingen gjelder for den åpne profilen. Du kan altså velge forskjellig KI for hver profil.

## En KI på din egen datamaskin {#ki-lokal}

Slik gjør du det med Ollama:

1. Last ned Ollama fra [ollama.com](https://ollama.com/download) og installer det.
2. Åpne en terminal, skriv `ollama pull llama3.2` og trykk på {{taste:Enter}}. Da laster du ned en liten språkmodell. Det kan ta noen minutter.
3. Åpne {{pfad:☰/Menu_Settings/Menu_SettingsAi}} i StudyScope.
4. Velg {{Settings_Provider_Ollama}} øverst.
5. Klikk på {{Settings_FindModels}} og velg modellen.
6. Klikk på {{Settings_SaveConnect}}.

![Sette opp Ollama som KI](ki-lokal.webp "Sette opp Ollama som KI")

Med [LM Studio](https://lmstudio.ai) gjør du omtrent det samme: Last ned en modell der, start den lokale serveren og velg {{Settings_Provider_LmStudio}} i StudyScope.

::: tipp
Små modeller er raske, men gjør flere feil. Hvis datamaskinen din er kraftig nok, kan du prøve en større modell.
:::

## En KI på internett {#ki-cloud}

Til dette trenger du en API-nøkkel. Det er et langt passord som StudyScope bruker for å få tilgang til tjenesten på dine vegne. Du får den hos leverandøren:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Opprett en nøkkel hos leverandøren og kopier den.
2. Åpne {{pfad:☰/Menu_Settings/Menu_SettingsAi}} og velg leverandøren.
3. Lim inn nøkkelen.
4. Klikk på {{Settings_FetchModels}} og velg en modell.
5. Klikk på {{Settings_SaveConnect}}. StudyScope kontrollerer nøkkelen og sier fra hvis noe ikke stemmer.

![Sette opp en tjeneste på internett](ki-cloud.webp "Sette opp en tjeneste på internett")

::: hinweis
**Pass på nøkkelen slik du passer på et passord.** Den som har nøkkelen, kan bruke tjenesten på din regning. Hos leverandøren kan du lese hva tjenesten koster, og hva den gjør med dataene dine. Ikke bruk fortrolig materiale hvis det ikke skal sendes til tjenesten.
:::

Andre tjenester, som Groq eller OpenRouter, setter du opp med {{Settings_Provider_Custom}}. Der skriver du selv inn serveradressen og navnet på modellen.

## Hvilket språk KI-en skriver på {#ki-sprache}

Under {{Settings_OutputLanguage}} velger du språket for resultatene:

- {{OutputLanguage_FollowUi}}: samme språk som knapper og menyer.
- {{OutputLanguage_FollowDocuments}}: samme språk som materialet ditt.
- Eller et bestemt språk, for eksempel hvis du lærer engelsk.

Resultater du allerede har, beholder språket sitt. Hvis det er et annet enn språket i grensesnittet, ser du et lite merke, for eksempel «EN».
