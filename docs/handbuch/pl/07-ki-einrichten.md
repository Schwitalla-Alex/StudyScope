<!-- quelle: ab20b0921c3e -->
# Konfiguracja AI

Bez AI StudyScope pokazuje tylko przykładowe odpowiedzi. Masz dwie możliwości:

| | AI na twoim komputerze | AI w internecie |
|---|---|---|
| Koszt | brak | zależy od usługi, często jest poziom bezpłatny |
| Prywatność | nic nie opuszcza komputera | pytania i fragmenty dokumentów trafiają do usługi |
| Komputer | potrzebuje dużo pamięci RAM, a najlepiej też dobrej karty graficznej | wystarczy każdy komputer |
| Internet | tylko do pobierania | zawsze |

Ustawienie dotyczy otwartego profilu. Dla każdego profilu możesz więc wybrać inną AI.

## AI na własnym komputerze {#ki-lokal}

Z programem Ollama zrobisz to tak:

1. Pobierz program Ollama ze strony [ollama.com](https://ollama.com/download) i zainstaluj go.
2. Otwórz terminal, wpisz `ollama pull llama3.2` i naciśnij {{taste:Enter}}. W ten sposób pobierzesz mały model językowy. Może to potrwać kilka minut.
3. W StudyScope otwórz {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. U góry wybierz {{Settings_Provider_Ollama}}.
5. Kliknij {{Settings_FindModels}} i wybierz model.
6. Kliknij {{Settings_SaveConnect}}.

![Konfiguracja programu Ollama jako AI](ki-lokal.webp "Konfiguracja programu Ollama jako AI")

Z programem [LM Studio](https://lmstudio.ai) jest podobnie: pobierz w nim model, uruchom serwer lokalny i wybierz w StudyScope {{Settings_Provider_LmStudio}}.

::: tipp
Małe modele są szybkie, ale popełniają więcej błędów. Jeśli twój komputer jest wystarczająco mocny, wypróbuj większy model.
:::

## AI w internecie {#ki-cloud}

Do tego potrzebujesz klucza API. To długie hasło, dzięki któremu StudyScope korzysta z usługi w twoim imieniu. Klucz dostaniesz u dostawcy:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Utwórz klucz u dostawcy i skopiuj go.
2. Otwórz {{pfad:☰/Menu_Settings/Menu_SettingsAi}} i wybierz dostawcę.
3. Wklej klucz.
4. Kliknij {{Settings_FetchModels}} i wybierz model.
5. Kliknij {{Settings_SaveConnect}}. StudyScope sprawdzi klucz i powie ci, jeśli coś się nie zgadza.

![Konfiguracja usługi w internecie](ki-cloud.webp "Konfiguracja usługi w internecie")

::: hinweis
**Traktuj klucz jak hasło.** Kto go zna, może korzystać z usługi na twój koszt. Ile kosztuje usługa i co robi z twoimi danymi, przeczytasz u dostawcy. Nie używaj poufnych materiałów, jeśli nie chcesz, żeby trafiły do usługi.
:::

Inne usługi, takie jak Groq czy OpenRouter, skonfigurujesz przez {{Settings_Provider_Custom}}. Adres serwera i nazwę modelu wpisujesz tam samodzielnie.

## W jakim języku pisze AI {#ki-sprache}

W polu {{Settings_OutputLanguage}} wybierasz język wyników:

- {{OutputLanguage_FollowUi}}: ten sam język co na przyciskach i w menu.
- {{OutputLanguage_FollowDocuments}}: język twoich materiałów.
- Albo konkretny język, na przykład gdy uczysz się angielskiego.

Istniejące wyniki zachowują swój język. Jeśli jest inny niż język interfejsu, zobaczysz małe oznaczenie, na przykład „EN”.
