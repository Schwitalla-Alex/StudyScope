<!-- quelle: ab20b0921c3e -->
# De AI instellen

Zonder AI toont StudyScope alleen voorbeeldantwoorden. Je hebt twee mogelijkheden:

| | AI op je computer | AI op internet |
|---|---|---|
| Kosten | geen | verschilt per dienst, vaak is er een gratis laag |
| Privacy | niets verlaat je computer | vragen en tekstpassages gaan naar de dienst |
| Computer | heeft veel werkgeheugen nodig en liefst een goede grafische kaart | elke computer is goed genoeg |
| Internet | alleen om te downloaden | altijd |

De instelling geldt voor het geopende profiel. Je kunt dus voor elk profiel een andere AI kiezen.

## Een AI op je eigen computer {#ki-lokal}

Zo gaat het met Ollama:

1. Download Ollama van [ollama.com](https://ollama.com/download) en installeer het.
2. Open een terminal, typ `ollama pull llama3.2` en druk op {{taste:Enter}}. Zo download je een klein taalmodel. Dat kan een paar minuten duren.
3. Open in StudyScope {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Kies bovenaan {{Settings_Provider_Ollama}}.
5. Klik op {{Settings_FindModels}} en kies het model.
6. Klik op {{Settings_SaveConnect}}.

![Ollama instellen als AI](ki-lokal.webp "Ollama instellen als AI")

Met [LM Studio](https://lmstudio.ai) gaat het net zo: download daar een model, start de lokale server en kies in StudyScope {{Settings_Provider_LmStudio}}.

::: tipp
Kleine modellen zijn snel, maar maken meer fouten. Is je computer krachtig genoeg, probeer dan een groter model.
:::

## Een AI op internet {#ki-cloud}

Hiervoor heb je een API-sleutel nodig. Dat is een lang wachtwoord waarmee StudyScope de dienst namens jou gebruikt. Je krijgt hem bij de provider:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Maak bij de provider een sleutel aan en kopieer die.
2. Open {{pfad:☰/Menu_Settings/Menu_SettingsAi}} en kies de provider.
3. Plak de sleutel in het veld.
4. Klik op {{Settings_FetchModels}} en kies een model.
5. Klik op {{Settings_SaveConnect}}. StudyScope controleert de sleutel en meldt het als er iets niet klopt.

![Een dienst op internet instellen](ki-cloud.webp "Een dienst op internet instellen")

::: hinweis
**Behandel de sleutel als een wachtwoord.** Wie hem kent, kan de dienst op jouw kosten gebruiken. Wat een dienst kost en wat die met je gegevens doet, lees je bij de provider. Gebruik geen vertrouwelijk materiaal als je niet wilt dat het bij de dienst terechtkomt.
:::

Andere diensten, zoals Groq of OpenRouter, stel je in via {{Settings_Provider_Custom}}. Daar vul je het serveradres en de modelnaam zelf in.

## In welke taal de AI schrijft {#ki-sprache}

Bij {{Settings_OutputLanguage}} kies je de taal van de resultaten:

- {{OutputLanguage_FollowUi}}: dezelfde taal als knoppen en menu’s.
- {{OutputLanguage_FollowDocuments}}: de taal van je studiemateriaal.
- Of een bepaalde taal, bijvoorbeeld als je Engels leert.

Bestaande resultaten houden hun taal. Wijkt die af van de taal van de interface, dan zie je een klein label zoals “EN”.
