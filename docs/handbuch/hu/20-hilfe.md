<!-- quelle: b550db719a16 -->
# Hibaelhárítás, adatvédelem és egyebek

## Ha valami nem működik {#hilfe-probleme}

| Probléma | Megoldás |
|---|---|
| A válaszok nem illenek a kérdéshez, vagy példáknak tűnnek. | Ez áll az állapotsorban: {{Provider_FakeAi}}? Akkor [állítson be egy MI-t](#ki-einrichten). |
| Az MI semmit sem talál a dokumentumaimban. | A megfelelő dokumentum van bejelölve? [Valódi szöveget](#dokumente-hinzufuegen) tartalmaz a PDF-fájl? |
| A StudyScope nem találja az Ollama programot. | Fut az Ollama? Indítsa el, és kattintson újra a {{Settings_FindModels}} gombra. |
| A szolgáltatás elutasítja az API-kulcsot. | Másolja ki újra a szolgáltatónál, előtte és utána szóköz nélkül. |
| Költözés után eltűnt a kulcs. | Ez szándékos. [Adja meg újra.](#update-umzug) |
| Minden nagyon sokáig tart. | Jelöljön be kevesebb dokumentumot, vagy használjon kisebb modellt. |
| Az MI hiányosan válaszol. | Próbálja meg újra. Ha ez nem segít, jelöljön be kevesebb dokumentumot, vagy használjon nagyobb modellt. |
| A ▶ szürke. | Vigye fölé az egeret. Ott olvasható az ok. |
| Az MP3 vagy az MP4 nem működik. | Telepítse ezt: [ffmpeg](#exporte-ffmpeg). |
| Hiányzik egy lap. | Kattintson a {{Tabs_More}} gombra, vagy szélesítse ki az ablakot. |

## Mi történik az adataival? {#hilfe-datenschutz}

A StudyScope nem használ saját kiszolgálót és felhasználói fiókot. Minden az Ön számítógépén van. Adatok csak akkor hagyják el, ha beállítja és használja e szolgáltatások valamelyikét:

| Szolgáltatás | Mit kap meg |
|---|---|
| MI az interneten | a kérdéseit és a bejelölt dokumentumok megfelelő szövegrészeit |
| Gemini TTS | a felolvasandó szöveget |
| Webes keresés | csak azt, amit Ön kérdésként vagy keresőszövegként beír |

Az offline hang letöltésekor a program csak fájlokat tölt le, szöveget nem küld el. Ha a saját számítógépén futó MI-t és az offline hangot használja, minden Önnél marad.

## Hibák bejelentése {#hilfe-melden}

- **Hibásnak tűnik egy fordítás:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Valami nem működik:** Írja le a problémát [a GitHubon](https://github.com/Schwitalla-Alex/StudyScope/issues). Ehhez ott ingyenes fiókra van szüksége. Amit ír, azt mindenki elolvashatja. E-mailt is írhat, lásd: [Kapcsolat](#hilfe-kontakt).

Írja meg azt is, melyik verziót használja. Itt találja: {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Ne küldjön API-kulcsokat és személyes adatokat** sem a GitHubon, sem e-mailben. Erre a képernyőképeknél is ügyeljen.
:::

## Kapcsolat {#hilfe-kontakt}

- **E-mail:** `info.schwitalla@gmail.com`
- **Web:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## A StudyScope támogatása {#hilfe-unterstuetzen}

A StudyScope ingyenes és nyílt forráskódú, reklámok és előfizetés nélkül. Ha hasznosnak találja, önkéntes adománnyal támogathatja a fejlesztést: {{pfad:☰/Menu_Help/Menu_Support}}. Adomány nélkül is minden funkciót használhat.
