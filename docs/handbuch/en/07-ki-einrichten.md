<!-- quelle: ab20b0921c3e -->
# Setting up the AI

Without an AI, StudyScope only shows sample answers. You have two options:

| | AI on your computer | AI on the internet |
|---|---|---|
| Cost | none | depends on the service, often there is a free tier |
| Privacy | nothing leaves the computer | questions and text passages go to the service |
| Computer | needs a lot of memory, ideally a good graphics card | any computer will do |
| Internet | only for downloading | always |

The setting applies to the open profile. So you can choose a different AI for each profile.

## An AI on your own computer {#ki-lokal}

This is how it works with Ollama:

1. Download Ollama from [ollama.com](https://ollama.com/download) and install it.
2. Open a terminal, type `ollama pull llama3.2` and press {{taste:Enter}}. This downloads a small language model. It can take a few minutes.
3. In StudyScope, open {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Choose {{Settings_Provider_Ollama}} at the top.
5. Click {{Settings_FindModels}} and choose the model.
6. Click {{Settings_SaveConnect}}.

![Setting up Ollama as the AI](ki-lokal.webp "Setting up Ollama as the AI")

[LM Studio](https://lmstudio.ai) works in a similar way: download a model there, start the local server and choose {{Settings_Provider_LmStudio}} in StudyScope.

::: tipp
Small models are fast but make more mistakes. If your computer is powerful enough, try a larger model.
:::

## An AI on the internet {#ki-cloud}

For this you need an API key. This is a long password that lets StudyScope use the service in your name. You get it from the provider:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Create a key on the provider's website and copy it.
2. Open {{pfad:☰/Menu_Settings/Menu_SettingsAi}} and choose the provider.
3. Paste the key.
4. Click {{Settings_FetchModels}} and choose a model.
5. Click {{Settings_SaveConnect}}. StudyScope checks the key and tells you if something is wrong.

![Setting up a service on the internet](ki-cloud.webp "Setting up a service on the internet")

::: hinweis
**Treat the key like a password.** Anyone who knows it can use the service at your expense. The provider tells you what a service costs and what happens to your data. Do not use confidential documents if you do not want them to be sent to the service.
:::

You can set up other services such as Groq or OpenRouter with {{Settings_Provider_Custom}}. There you enter the server address and the model name yourself.

## Which language the AI writes in {#ki-sprache}

Under {{Settings_OutputLanguage}} you choose the language of the results:

- {{OutputLanguage_FollowUi}}: the same language as buttons and menus.
- {{OutputLanguage_FollowDocuments}}: the language of your documents.
- Or a specific language, for example if you are learning French.

Existing results keep their language. If it differs from the interface, you will see a small label such as “DE”.
