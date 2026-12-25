<!-- quelle: ab20b0921c3e -->
# Nastavenie AI

Bez AI zobrazuje StudyScope len ukážkové odpovede. Máte dve možnosti:

| | AI vo vašom počítači | AI na internete |
|---|---|---|
| Cena | zadarmo | podľa služby, často existuje bezplatná úroveň |
| Ochrana údajov | nič neopustí počítač | otázky a úryvky sa posielajú službe |
| Počítač | potrebuje veľa operačnej pamäte, najlepšie aj dobrú grafickú kartu | stačí akýkoľvek počítač |
| Internet | len na stiahnutie | vždy |

Nastavenie platí pre otvorený profil. Pre každý profil teda môžete zvoliť inú AI.

## AI vo vlastnom počítači {#ki-lokal}

S aplikáciou Ollama postupujte takto:

1. Stiahnite aplikáciu Ollama z webu [ollama.com](https://ollama.com/download) a nainštalujte ju.
2. Otvorte terminál, zadajte `ollama pull llama3.2` a stlačte {{taste:Enter}}. Tým stiahnete malý jazykový model. Môže to trvať niekoľko minút.
3. V aplikácii StudyScope otvorte {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Hore vyberte {{Settings_Provider_Ollama}}.
5. Kliknite na {{Settings_FindModels}} a vyberte model.
6. Kliknite na {{Settings_SaveConnect}}.

![Nastavenie aplikácie Ollama ako AI](ki-lokal.webp "Nastavenie aplikácie Ollama ako AI")

S aplikáciou [LM Studio](https://lmstudio.ai) je to podobné: stiahnite v nej model, spustite lokálny server a v aplikácii StudyScope vyberte {{Settings_Provider_LmStudio}}.

::: tipp
Malé modely sú rýchle, ale robia viac chýb. Ak je váš počítač dosť výkonný, vyskúšajte väčší model.
:::

## AI na internete {#ki-cloud}

Na to potrebujete kľúč API. Je to dlhé heslo, s ktorým StudyScope používa službu vo vašom mene. Získate ho u poskytovateľa:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. U poskytovateľa vytvorte kľúč a skopírujte ho.
2. Otvorte {{pfad:☰/Menu_Settings/Menu_SettingsAi}} a vyberte poskytovateľa.
3. Vložte kľúč.
4. Kliknite na {{Settings_FetchModels}} a vyberte model.
5. Kliknite na {{Settings_SaveConnect}}. StudyScope kľúč overí a dá vám vedieť, keď niečo nebude v poriadku.

![Nastavenie služby na internete](ki-cloud.webp "Nastavenie služby na internete")

::: hinweis
**Zaobchádzajte s kľúčom ako s heslom.** Kto ho pozná, môže službu používať na vaše náklady. Koľko služba stojí a čo robí s vašimi údajmi, zistíte u poskytovateľa. Nepoužívajte dôverné podklady, ak sa nemajú dostať k službe.
:::

Ďalšie služby, ako je Groq alebo OpenRouter, nastavíte cez {{Settings_Provider_Custom}}. Adresu servera a názov modelu tam zadáte sami.

## V akom jazyku AI píše {#ki-sprache}

Pod {{Settings_OutputLanguage}} vyberiete jazyk výsledkov:

- {{OutputLanguage_FollowUi}}: rovnaký jazyk ako tlačidlá a ponuky.
- {{OutputLanguage_FollowDocuments}}: jazyk vašich podkladov.
- Alebo určitý jazyk, napríklad keď sa učíte po anglicky.

Hotové výsledky si svoj jazyk zachovajú. Ak sa líši od jazyka rozhrania, uvidíte malú značku, napríklad „EN“.
