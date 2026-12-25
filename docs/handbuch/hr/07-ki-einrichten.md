<!-- quelle: ab20b0921c3e -->
# Postavljanje AI-ja

Bez AI-ja StudyScope prikazuje samo primjere odgovora. Imate dvije mogućnosti:

| | AI na vašem računalu | AI na internetu |
|---|---|---|
| Trošak | nema | ovisi o usluzi, često postoji besplatna razina |
| Zaštita podataka | ništa ne napušta računalo | pitanja i odlomci šalju se usluzi |
| Računalo | treba mnogo radne memorije, a najbolje i dobru grafičku karticu | dovoljno je bilo koje računalo |
| Internet | samo za preuzimanje | uvijek |

Postavka vrijedi za otvoreni profil. Dakle, za svaki profil možete odabrati drugi AI.

## AI na vlastitom računalu {#ki-lokal}

S programom Ollama ide ovako:

1. Preuzmite program Ollama sa stranice [ollama.com](https://ollama.com/download) i instalirajte ga.
2. Otvorite terminal, unesite `ollama pull llama3.2` i pritisnite {{taste:Enter}}. Time preuzimate mali jezični model. To može potrajati nekoliko minuta.
3. U aplikaciji StudyScope otvorite {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Na vrhu odaberite {{Settings_Provider_Ollama}}.
5. Kliknite na {{Settings_FindModels}} i odaberite model.
6. Kliknite na {{Settings_SaveConnect}}.

![Postavljanje programa Ollama](ki-lokal.webp "Postavljanje programa Ollama")

S programom [LM Studio](https://lmstudio.ai) postupak je sličan: ondje preuzmite model, pokrenite lokalni poslužitelj i u aplikaciji StudyScope odaberite {{Settings_Provider_LmStudio}}.

::: tipp
Mali modeli su brzi, ali više griješe. Ako je vaše računalo dovoljno snažno, isprobajte veći model.
:::

## AI na internetu {#ki-cloud}

Za to vam treba API ključ. To je duga lozinka kojom StudyScope koristi uslugu u vaše ime. Dobit ćete ga od pružatelja usluge:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Kod pružatelja usluge izradite ključ i kopirajte ga.
2. Otvorite {{pfad:☰/Menu_Settings/Menu_SettingsAi}} i odaberite pružatelja usluge.
3. Zalijepite ključ.
4. Kliknite na {{Settings_FetchModels}} i odaberite model.
5. Kliknite na {{Settings_SaveConnect}}. StudyScope provjerava ključ i javlja ako nešto nije u redu.

![Postavljanje usluge na internetu](ki-cloud.webp "Postavljanje usluge na internetu")

::: hinweis
**S ključem postupajte kao s lozinkom.** Tko ga zna, može raditi na vaš trošak. Koliko usluga stoji i što radi s vašim podacima, piše na stranici pružatelja usluge. Ne koristite povjerljive materijale ako ne smiju dospjeti do te usluge.
:::

Druge usluge, kao što su Groq ili OpenRouter, postavljate pod {{Settings_Provider_Custom}}. Ondje sami unosite adresu poslužitelja i naziv modela.

## Na kojem jeziku AI piše {#ki-sprache}

Pod {{Settings_OutputLanguage}} birate jezik rezultata:

- {{OutputLanguage_FollowUi}}: isti jezik kao na gumbima i u izbornicima.
- {{OutputLanguage_FollowDocuments}}: jezik vaših materijala.
- Ili određeni jezik, na primjer ako učite engleski.

Postojeći rezultati zadržavaju svoj jezik. Ako se razlikuje od jezika sučelja, vidjet ćete malu oznaku kao što je „EN“.
