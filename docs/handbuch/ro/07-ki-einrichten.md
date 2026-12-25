<!-- quelle: ab20b0921c3e -->
# Configurarea IA

Fără IA, StudyScope afișează doar răspunsuri de exemplu. Aveți două posibilități:

| | IA pe computerul dvs. | IA pe internet |
|---|---|---|
| Costuri | niciun cost | în funcție de serviciu, adesea există un nivel gratuit |
| Protecția datelor | nimic nu părăsește computerul | întrebările și pasajele ajung la serviciu |
| Computer | are nevoie de multă memorie RAM, cel mai bine și de o placă grafică bună | ajunge orice computer |
| Internet | doar pentru descărcare | mereu |

Setarea este valabilă pentru profilul deschis. Puteți deci alege altă IA pentru fiecare profil.

## O IA pe propriul computer {#ki-lokal}

Cu Ollama procedați astfel:

1. Descărcați Ollama de pe [ollama.com](https://ollama.com/download) și instalați-l.
2. Deschideți un terminal, scrieți `ollama pull llama3.2` și apăsați {{taste:Enter}}. Astfel descărcați un model lingvistic mic. Poate dura câteva minute.
3. Deschideți în StudyScope {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. Alegeți sus {{Settings_Provider_Ollama}}.
5. Faceți clic pe {{Settings_FindModels}} și alegeți modelul.
6. Faceți clic pe {{Settings_SaveConnect}}.

![Configurarea Ollama ca IA](ki-lokal.webp "Configurarea Ollama ca IA")

Cu [LM Studio](https://lmstudio.ai) este asemănător: descărcați acolo un model, porniți serverul local și alegeți în StudyScope {{Settings_Provider_LmStudio}}.

::: tipp
Modelele mici sunt rapide, dar fac mai multe greșeli. Dacă aveți un computer destul de puternic, încercați un model mai mare.
:::

## O IA pe internet {#ki-cloud}

Pentru aceasta aveți nevoie de o cheie API. Este o parolă lungă, cu care StudyScope folosește serviciul în numele dvs. O obțineți de la furnizor:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Creați o cheie la furnizor și copiați-o.
2. Deschideți {{pfad:☰/Menu_Settings/Menu_SettingsAi}} și alegeți furnizorul.
3. Lipiți cheia.
4. Faceți clic pe {{Settings_FetchModels}} și alegeți un model.
5. Faceți clic pe {{Settings_SaveConnect}}. StudyScope verifică cheia și vă spune dacă ceva nu este în regulă.

![Configurarea unui serviciu de pe internet](ki-cloud.webp "Configurarea unui serviciu de pe internet")

::: hinweis
**Tratați cheia ca pe o parolă.** Cine o cunoaște poate folosi serviciul pe banii dvs. Cât costă un serviciu și ce face cu datele dvs. aflați de la furnizor. Nu folosiți materiale confidențiale dacă ele nu trebuie să ajungă la serviciu.
:::

Alte servicii, precum Groq sau OpenRouter, se configurează prin {{Settings_Provider_Custom}}. Acolo introduceți chiar dvs. adresa serverului și numele modelului.

## În ce limbă scrie IA {#ki-sprache}

La {{Settings_OutputLanguage}} alegeți limba rezultatelor:

- {{OutputLanguage_FollowUi}}: aceeași limbă ca butoanele și meniurile.
- {{OutputLanguage_FollowDocuments}}: limba materialelor dvs.
- Sau o anumită limbă, de exemplu dacă învățați engleza.

Rezultatele existente își păstrează limba. Dacă ea diferă de cea a interfeței, vedeți un mic marcaj, de exemplu „EN”.
