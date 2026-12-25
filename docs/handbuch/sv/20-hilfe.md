<!-- quelle: b550db719a16 -->
# Lösa problem, dataskydd och mer

## När något inte fungerar {#hilfe-probleme}

| Problem | Lösning |
|---|---|
| Svaren passar inte eller verkar vara exempel. | Står det {{Provider_FakeAi}} i statusfältet? Då behöver du [ställa in en AI](#ki-einrichten). |
| AI:n hittar inget i mitt material. | Är rätt dokument markerat? Innehåller PDF-filen [riktig text](#dokumente-hinzufuegen)? |
| Ollama hittas inte. | Är Ollama igång? Starta det och klicka på {{Settings_FindModels}} en gång till. |
| API-nyckeln godkänns inte. | Kopiera den på nytt hos leverantören, utan mellanslag före eller efter. |
| Nyckeln är borta efter flytt till en annan dator. | Det är avsiktligt. [Skriv in den på nytt.](#update-umzug) |
| Allt tar väldigt lång tid. | Markera färre dokument eller använd en mindre modell. |
| AI:ns svar är ofullständiga. | Försök en gång till. Om det inte hjälper markerar du färre dokument eller använder en större modell. |
| ▶ är grå. | Håll muspekaren över knappen. Då ser du orsaken. |
| MP3 eller MP4 fungerar inte. | Installera [ffmpeg](#exporte-ffmpeg). |
| En flik saknas. | Klicka på {{Tabs_More}} eller gör fönstret bredare. |

## Vad som händer med dina data {#hilfe-datenschutz}

StudyScope har ingen egen server och inga användarkonton. Allt ligger på din dator. Data lämnar den bara om du ställer in och använder någon av de här tjänsterna:

| Tjänst | Vad den får |
|---|---|
| AI på internet | dina frågor och passande textavsnitt ur de markerade dokumenten |
| Gemini TTS | texten som ska läsas upp |
| Webbsökning | bara det du själv skriver som fråga eller söktext |

När du laddar ned offlinerösten hämtas bara filer, inga texter skickas. Med en AI på din egen dator och offlinerösten stannar allt hos dig.

## Rapportera fel {#hilfe-melden}

- **En översättning låter fel:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Något fungerar inte:** Beskriv problemet [på GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). För det behöver du ett kostnadsfritt konto där. Det du skriver kan läsas av alla. Du kan också skicka e-post, se [Kontakt](#hilfe-kontakt).

Skriv också vilken version du har. Den står under {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Skicka inga API-nycklar och inga personuppgifter**, varken på GitHub eller via e-post. Tänk på det även när du skickar skärmbilder.
:::

## Kontakt {#hilfe-kontakt}

- **E-post:** `info.schwitalla@gmail.com`
- **Webb:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Stöd StudyScope {#hilfe-unterstuetzen}

StudyScope är gratis och har öppen källkod, utan reklam och utan prenumeration. Om du har nytta av programmet kan du frivilligt stödja utvecklingen med en donation: {{pfad:☰/Menu_Help/Menu_Support}}. Du kan använda alla funktioner även utan donation.
