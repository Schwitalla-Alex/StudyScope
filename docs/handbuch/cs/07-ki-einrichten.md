<!-- quelle: ab20b0921c3e -->
# Nastavení AI

Bez AI zobrazuje StudyScope jen ukázkové odpovědi. Máte dvě možnosti:

| | AI ve vašem počítači | AI na internetu |
|---|---|---|
| Cena | zdarma | podle služby, často existuje bezplatná úroveň |
| Ochrana údajů | nic neopustí počítač | otázky a úryvky se posílají službě |
| Počítač | potřebuje hodně operační paměti, nejlépe i dobrou grafickou kartu | stačí jakýkoli počítač |
| Internet | jen ke stažení | vždy |

Nastavení platí pro otevřený profil. Pro každý profil tedy můžete zvolit jinou AI.

## AI ve vlastním počítači {#ki-lokal}

S aplikací Ollama postupujte takto:

1. Stáhněte aplikaci Ollama z webu [ollama.com](https://ollama.com/download) a nainstalujte ji.
2. Otevřete terminál, zadejte `ollama pull llama3.2` a stiskněte {{taste:Enter}}. Tím stáhnete malý jazykový model. Může to trvat několik minut.
3. V aplikaci StudyScope otevřete {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Nahoře vyberte {{Settings_Provider_Ollama}}.
5. Klikněte na {{Settings_FindModels}} a vyberte model.
6. Klikněte na {{Settings_SaveConnect}}.

![Nastavení aplikace Ollama jako AI](ki-lokal.webp "Nastavení aplikace Ollama jako AI")

S aplikací [LM Studio](https://lmstudio.ai) je to podobné: stáhněte v ní model, spusťte místní server a v aplikaci StudyScope vyberte {{Settings_Provider_LmStudio}}.

::: tipp
Malé modely jsou rychlé, ale dělají víc chyb. Pokud je váš počítač dost výkonný, vyzkoušejte větší model.
:::

## AI na internetu {#ki-cloud}

K tomu potřebujete klíč API. Je to dlouhé heslo, se kterým StudyScope používá službu vaším jménem. Získáte ho u poskytovatele:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. U poskytovatele vytvořte klíč a zkopírujte ho.
2. Otevřete {{pfad:☰/Menu_Settings/Menu_SettingsAi}} a vyberte poskytovatele.
3. Vložte klíč.
4. Klikněte na {{Settings_FetchModels}} a vyberte model.
5. Klikněte na {{Settings_SaveConnect}}. StudyScope klíč ověří a dá vám vědět, když něco nebude v pořádku.

![Nastavení služby na internetu](ki-cloud.webp "Nastavení služby na internetu")

::: hinweis
**Zacházejte s klíčem jako s heslem.** Kdo ho zná, může službu používat na vaše náklady. Kolik služba stojí a co dělá s vašimi daty, zjistíte u poskytovatele. Nepoužívejte důvěrné podklady, pokud se nemají dostat ke službě.
:::

Další služby, jako je Groq nebo OpenRouter, nastavíte přes {{Settings_Provider_Custom}}. Adresu serveru a název modelu tam zadáte sami.

## V jakém jazyce AI píše {#ki-sprache}

Pod {{Settings_OutputLanguage}} vyberete jazyk výsledků:

- {{OutputLanguage_FollowUi}}: stejný jazyk jako tlačítka a nabídky.
- {{OutputLanguage_FollowDocuments}}: jazyk vašich podkladů.
- Nebo určitý jazyk, například když se učíte anglicky.

Hotové výsledky si svůj jazyk zachovají. Pokud se liší od jazyka rozhraní, uvidíte malou značku, například „EN“.
