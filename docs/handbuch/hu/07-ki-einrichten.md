<!-- quelle: ab20b0921c3e -->
# Az MI beállítása

MI nélkül a StudyScope csak példaválaszokat mutat. Két lehetősége van:

| | MI a saját számítógépén | MI az interneten |
|---|---|---|
| Költség | nincs | szolgáltatásonként eltérő, gyakran van ingyenes csomag |
| Adatvédelem | semmi sem hagyja el a számítógépet | a kérdések és a szövegrészek a szolgáltatáshoz kerülnek |
| Számítógép | sok memória kell hozzá, és lehetőleg jó videokártya | bármilyen számítógép megfelel |
| Internet | csak a letöltéshez | mindig |

A beállítás a megnyitott profilra érvényes. Így minden profilhoz másik MI-t választhat.

## MI a saját számítógépen {#ki-lokal}

Így állíthatja be az Ollama programot:

1. Töltse le az Ollama programot innen: [ollama.com](https://ollama.com/download), majd telepítse.
2. Nyisson meg egy terminált, írja be ezt: `ollama pull llama3.2`, majd nyomja meg az {{taste:Enter}} billentyűt. Ezzel egy kis nyelvi modellt tölt le. Ez néhány percig is eltarthat.
3. Nyissa meg a StudyScope alkalmazásban a {{pfad:☰/Menu_Settings/Menu_SettingsAi}} menüpontot.
4. Felül válassza ezt: {{Settings_Provider_Ollama}}.
5. Kattintson a {{Settings_FindModels}} gombra, és válassza ki a modellt.
6. Kattintson a {{Settings_SaveConnect}} gombra.

![Az Ollama beállítása](ki-lokal.webp "Az Ollama beállítása")

Az [LM Studio](https://lmstudio.ai) hasonlóan működik: töltsön le benne egy modellt, indítsa el a helyi kiszolgálót, és a StudyScope alkalmazásban válassza ezt: {{Settings_Provider_LmStudio}}.

::: tipp
A kis modellek gyorsak, de többet hibáznak. Ha elég erős a számítógépe, próbáljon ki egy nagyobb modellt.
:::

## MI az interneten {#ki-cloud}

Ehhez API-kulcs kell. Ez egy hosszú jelszó, amellyel a StudyScope az Ön nevében használja a szolgáltatást. A szolgáltatótól kaphatja meg:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Hozzon létre egy kulcsot a szolgáltatónál, és másolja ki.
2. Nyissa meg a {{pfad:☰/Menu_Settings/Menu_SettingsAi}} menüpontot, és válassza ki a szolgáltatót.
3. Illessze be a kulcsot.
4. Kattintson a {{Settings_FetchModels}} gombra, és válasszon egy modellt.
5. Kattintson a {{Settings_SaveConnect}} gombra. A StudyScope ellenőrzi a kulcsot, és szól, ha valami nincs rendben.

![Internetes szolgáltatás beállítása](ki-cloud.webp "Internetes szolgáltatás beállítása")

::: hinweis
**Bánjon úgy a kulccsal, mint egy jelszóval.** Aki ismeri, az Ön költségére használhatja a szolgáltatást. Arról, hogy mennyibe kerül egy szolgáltatás, és mit tesz az adataival, a szolgáltató tájékoztat. Ne használjon bizalmas dokumentumokat, ha azok nem kerülhetnek a szolgáltatáshoz.
:::

Más szolgáltatásokat, például a Groq vagy az OpenRouter szolgáltatást, itt állíthat be: {{Settings_Provider_Custom}}. Ott Önnek kell megadnia a kiszolgáló címét és a modell nevét.

## Milyen nyelven ír az MI? {#ki-sprache}

Az eredmények nyelvét itt választhatja ki: {{Settings_OutputLanguage}}

- {{OutputLanguage_FollowUi}}: ugyanaz a nyelv, mint a gomboké és a menüké.
- {{OutputLanguage_FollowDocuments}}: a tananyagának nyelve.
- Vagy egy meghatározott nyelv, például ha angolul tanul.

A meglévő eredmények megtartják a nyelvüket. Ha ez eltér a felület nyelvétől, egy kis jelölés látható, például „EN”.
