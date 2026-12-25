<!-- quelle: ab20b0921c3e -->
# Tekoälyn käyttöönotto

Ilman tekoälyä StudyScope näyttää vain esimerkkivastauksia. Sinulla on kaksi vaihtoehtoa:

| | Tekoäly omalla tietokoneella | Tekoäly internetissä |
|---|---|---|
| Kustannukset | ei mitään | palvelun mukaan, usein tarjolla on maksuton taso |
| Tietosuoja | mitään ei lähde tietokoneelta | kysymykset ja tekstikohdat lähetetään palveluun |
| Tietokone | tarvitsee paljon muistia ja mieluiten hyvän näytönohjaimen | mikä tahansa tietokone riittää |
| Internet | vain lataamiseen | aina |

Asetus koskee avoinna olevaa profiilia. Voit siis valita jokaiselle profiilille eri tekoälyn.

## Tekoäly omalla tietokoneella {#ki-lokal}

Näin otat käyttöön Ollama-ohjelman:

1. Lataa Ollama osoitteesta [ollama.com](https://ollama.com/download) ja asenna se.
2. Avaa pääte, kirjoita `ollama pull llama3.2` ja paina {{taste:Enter}}. Näin lataat pienen kielimallin. Siihen voi mennä muutama minuutti.
3. Avaa StudyScope-sovelluksessa {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Valitse ylhäältä {{Settings_Provider_Ollama}}.
5. Napsauta {{Settings_FindModels}} ja valitse malli.
6. Napsauta {{Settings_SaveConnect}}.

![Ollama-ohjelman käyttöönotto](ki-lokal.webp "Ollama-ohjelman käyttöönotto")

[LM Studio](https://lmstudio.ai) toimii samaan tapaan: lataa siellä malli, käynnistä paikallinen palvelin ja valitse StudyScope-sovelluksessa {{Settings_Provider_LmStudio}}.

::: tipp
Pienet mallit ovat nopeita, mutta tekevät enemmän virheitä. Jos tietokoneesi on riittävän tehokas, kokeile suurempaa mallia.
:::

## Tekoäly internetissä {#ki-cloud}

Tähän tarvitset API-avaimen. Se on pitkä salasana, jolla StudyScope käyttää palvelua sinun nimissäsi. Saat sen palveluntarjoajalta:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Luo palveluntarjoajan sivulla avain ja kopioi se.
2. Avaa {{pfad:☰/Menu_Settings/Menu_SettingsAi}} ja valitse palveluntarjoaja.
3. Liitä avain kenttään.
4. Napsauta {{Settings_FetchModels}} ja valitse malli.
5. Napsauta {{Settings_SaveConnect}}. StudyScope tarkistaa avaimen ja kertoo, jos jokin on vialla.

![Internetpalvelun käyttöönotto](ki-cloud.webp "Internetpalvelun käyttöönotto")

::: hinweis
**Käsittele avainta kuin salasanaa.** Kuka tahansa, joka tietää sen, voi käyttää palvelua sinun laskuusi. Palveluntarjoaja kertoo, mitä palvelu maksaa ja mitä se tekee tiedoillasi. Älä käytä luottamuksellista aineistoa, jos et halua lähettää sitä palveluun.
:::

Muut palvelut, kuten Groq tai OpenRouter, otat käyttöön valitsemalla {{Settings_Provider_Custom}}. Siellä kirjoitat itse palvelimen osoitteen ja mallin nimen.

## Millä kielellä tekoäly kirjoittaa {#ki-sprache}

Kohdassa {{Settings_OutputLanguage}} valitset, millä kielellä saat tulokset:

- {{OutputLanguage_FollowUi}}: sama kieli kuin painikkeissa ja valikoissa.
- {{OutputLanguage_FollowDocuments}}: aineistosi kieli.
- Voit valita myös tietyn kielen, esimerkiksi jos opiskelet englantia.

Aiemmat tulokset säilyttävät kielensä. Jos se on eri kuin käyttöliittymän kieli, näet pienen merkin, esimerkiksi ”EN”.
