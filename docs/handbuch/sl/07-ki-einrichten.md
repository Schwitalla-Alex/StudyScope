<!-- quelle: ab20b0921c3e -->
# Nastavitev UI

Brez UI StudyScope prikazuje samo vzorčne odgovore. Na voljo imate dve možnosti:

| | UI v vašem računalniku | UI v internetu |
|---|---|---|
| Stroški | brez | odvisno od storitve, pogosto je na voljo brezplačna raven |
| Varstvo podatkov | nič ne zapusti računalnika | vprašanja in odlomki se pošljejo storitvi |
| Računalnik | potrebuje veliko pomnilnika, najbolje tudi dobro grafično kartico | zadošča kateri koli računalnik |
| Internet | samo za prenos | vedno |

Nastavitev velja za odprti profil. Za vsak profil lahko torej izberete drugo UI.

## UI v lastnem računalniku {#ki-lokal}

S programom Ollama gre tako:

1. S strani [ollama.com](https://ollama.com/download) prenesite program Ollama in ga namestite.
2. Odprite terminal, vnesite `ollama pull llama3.2` in pritisnite {{taste:Enter}}. S tem prenesete majhen jezikovni model. To lahko traja nekaj minut.
3. V aplikaciji StudyScope odprite {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Na vrhu izberite {{Settings_Provider_Ollama}}.
5. Kliknite {{Settings_FindModels}} in izberite model.
6. Kliknite {{Settings_SaveConnect}}.

![Nastavitev programa Ollama](ki-lokal.webp "Nastavitev programa Ollama")

S programom [LM Studio](https://lmstudio.ai) je postopek podoben: tam prenesite model, zaženite lokalni strežnik in v aplikaciji StudyScope izberite {{Settings_Provider_LmStudio}}.

::: tipp
Majhni modeli so hitri, vendar delajo več napak. Če je vaš računalnik dovolj zmogljiv, preizkusite večji model.
:::

## UI v internetu {#ki-cloud}

Za to potrebujete ključ API. To je dolgo geslo, s katerim StudyScope uporablja storitev v vašem imenu. Dobite ga pri ponudniku:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Pri ponudniku ustvarite ključ in ga kopirajte.
2. Odprite {{pfad:☰/Menu_Settings/Menu_SettingsAi}} in izberite ponudnika.
3. Prilepite ključ.
4. Kliknite {{Settings_FetchModels}} in izberite model.
5. Kliknite {{Settings_SaveConnect}}. StudyScope preveri ključ in vam pove, če kaj ni v redu.

![Nastavitev storitve v internetu](ki-cloud.webp "Nastavitev storitve v internetu")

::: hinweis
**S ključem ravnajte kot z geslom.** Kdor ga pozna, lahko dela na vaše stroške. Koliko storitev stane in kaj počne z vašimi podatki, piše pri ponudniku. Ne uporabljajte zaupnih gradiv, če ne smejo priti do te storitve.
:::

Druge storitve, na primer Groq ali OpenRouter, nastavite z možnostjo {{Settings_Provider_Custom}}. Tam sami vnesete naslov strežnika in ime modela.

## V katerem jeziku UI piše {#ki-sprache}

Pri nastavitvi {{Settings_OutputLanguage}} izberete jezik rezultatov:

- {{OutputLanguage_FollowUi}}: isti jezik kot gumbi in meniji.
- {{OutputLanguage_FollowDocuments}}: jezik vaših gradiv.
- Ali določen jezik, na primer če se učite angleščino.

Obstoječi rezultati ohranijo svoj jezik. Če se razlikuje od jezika vmesnika, vidite majhno oznako, na primer „EN“.
