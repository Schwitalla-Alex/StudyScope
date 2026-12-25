<!-- quelle: b550db719a16 -->
# Løse problemer, personvern og mer

## Hvis noe ikke fungerer {#hilfe-probleme}

| Problem | Løsning |
|---|---|
| Svarene passer ikke eller ligner eksempler. | Står det {{Provider_FakeAi}} i statuslinjen? Da må du [sette opp en KI](#ki-einrichten). |
| KI-en finner ingenting i materialet mitt. | Er riktig dokument merket av? Inneholder PDF-filen [ekte tekst](#dokumente-hinzufuegen)? |
| Ollama blir ikke funnet. | Kjører Ollama? Start det og klikk på {{Settings_FindModels}} en gang til. |
| API-nøkkelen blir avvist. | Kopier den på nytt hos leverandøren, uten mellomrom foran eller bak. |
| Nøkkelen er borte etter flytting til en annen datamaskin. | Det er meningen. [Skriv den inn på nytt.](#update-umzug) |
| Alt tar veldig lang tid. | Merk av færre dokumenter eller bruk en mindre modell. |
| KI-en gir ufullstendige svar. | Prøv en gang til. Hvis det ikke hjelper, merker du av færre dokumenter eller bruker en større modell. |
| ▶ er grå. | Hold musepekeren over knappen. Da ser du hvorfor. |
| MP3 eller MP4 fungerer ikke. | Installer [ffmpeg](#exporte-ffmpeg). |
| En fane mangler. | Klikk på {{Tabs_More}} eller gjør vinduet bredere. |

## Hva som skjer med dataene dine {#hilfe-datenschutz}

StudyScope har ingen egen server og ingen brukerkontoer. Alt ligger på datamaskinen din. Data forlater den bare hvis du setter opp og bruker en av disse tjenestene:

| Tjeneste | Hva den får |
|---|---|
| KI på internett | spørsmålene dine og relevante tekstutdrag fra de avmerkede dokumentene |
| Gemini TTS | teksten som skal leses opp |
| Nettsøk | bare det du selv skriver som spørsmål eller søketekst |

Når du laster ned offlinestemmen, hentes det bare filer. Ingen tekster blir sendt. Med en KI på din egen datamaskin og offlinestemmen blir alt hos deg.

## Rapportere feil {#hilfe-melden}

- **En oversettelse høres feil ut:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Noe fungerer ikke:** Beskriv problemet [på GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). Da trenger du en gratis konto der. Alle kan lese det du skriver. Du kan også sende en e-post, se [Kontakt](#hilfe-kontakt).

Skriv også hvilken versjon du har. Den står under {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Ikke send API-nøkler eller personopplysninger**, verken på GitHub eller med e-post. Tenk på dette også når du sender skjermbilder.
:::

## Kontakt {#hilfe-kontakt}

- **E-post:** `info.schwitalla@gmail.com`
- **Nett:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Støtt StudyScope {#hilfe-unterstuetzen}

StudyScope er gratis og har åpen kildekode, uten reklame og uten abonnement. Hvis programmet hjelper deg, kan du frivillig støtte utviklingen med en donasjon: {{pfad:☰/Menu_Help/Menu_Support}}. Du kan bruke alle funksjonene også uten å donere.
