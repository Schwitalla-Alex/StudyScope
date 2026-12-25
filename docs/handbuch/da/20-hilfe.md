<!-- quelle: b550db719a16 -->
# Problemløsning, databeskyttelse og mere

## Hvis noget ikke virker {#hilfe-probleme}

| Problem | Løsning |
|---|---|
| Svarene passer ikke eller ligner eksempler. | Står der {{Provider_FakeAi}} i statuslinjen? Så skal du [konfigurere en AI](#ki-einrichten). |
| AI’en finder ikke noget i mit materiale. | Er det rigtige dokument markeret? Indeholder PDF-filen [rigtig tekst](#dokumente-hinzufuegen)? |
| Ollama bliver ikke fundet. | Kører Ollama? Start det, og klik på {{Settings_FindModels}} igen. |
| API-nøglen bliver afvist. | Kopiér den igen hos udbyderen, uden mellemrum før eller efter. |
| Nøglen er væk efter flytning til en anden computer. | Det er med vilje. [Indtast den igen.](#update-umzug) |
| Alting tager meget lang tid. | Markér færre dokumenter, eller brug en mindre model. |
| AI’ens svar er ufuldstændige. | Prøv igen. Hvis det ikke hjælper, så markér færre dokumenter, eller brug en større model. |
| ▶ er grå. | Hold musen over knappen. Så kan du se hvorfor. |
| MP3 eller MP4 virker ikke. | Installer [ffmpeg](#exporte-ffmpeg). |
| Der mangler en fane. | Klik på {{Tabs_More}}, eller gør vinduet bredere. |

## Hvad der sker med dine data {#hilfe-datenschutz}

StudyScope har ingen egen server og ingen brugerkonti. Alt ligger på din computer. Data forlader den kun, hvis du konfigurerer og bruger en af disse tjenester:

| Tjeneste | Hvad den får |
|---|---|
| AI på internettet | dine spørgsmål og relevante tekststykker fra de markerede dokumenter |
| Gemini TTS | den tekst, der skal læses op |
| Websøgning | kun det, du selv skriver som spørgsmål eller søgetekst |

Når du downloader offlinestemmen, bliver der kun hentet filer. Der bliver ikke sendt nogen tekster. Med en AI på din egen computer og en systemstemme uden tilføjelsen »online« bliver alt hos dig. Det samme gælder offlinestemmen, hvis du bruger den til andre sprog.

## Rapportér fejl {#hilfe-melden}

- **En oversættelse lyder forkert:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Noget virker ikke:** Beskriv problemet [på GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). Det kræver en gratis konto dér. Alle kan læse det, du skriver. Du kan også sende en e-mail, se [Kontakt](#hilfe-kontakt).

Skriv også, hvilken version du har. Den står under {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Send ingen API-nøgler og ingen personlige oplysninger**, hverken på GitHub eller via e-mail. Vær også opmærksom på det, når du sender skærmbilleder.
:::

## Kontakt {#hilfe-kontakt}

- **E-mail:** `info.schwitalla@gmail.com`
- **Web:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Støt StudyScope {#hilfe-unterstuetzen}

StudyScope er gratis og open source, uden reklamer og uden abonnement. Hvis programmet hjælper dig, kan du frivilligt støtte udviklingen med en donation: {{pfad:☰/Menu_Help/Menu_Support}}. Du kan også bruge alle funktioner uden at donere.
