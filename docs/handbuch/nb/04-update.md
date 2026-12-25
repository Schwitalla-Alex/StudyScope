<!-- quelle: 2707596f495a -->
# Oppdatere, avinstallere og flytte

## Oppdatere til en ny versjon {#update-neue-version}

StudyScope oppdaterer ikke seg selv.

1. Se under {{pfad:☰/Menu_Help/Menu_About}} hvilken versjon du har.
2. Last ned den nye versjonen fra nedlastingssiden: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Lukk StudyScope.
4. Start den nye filen på samme måte som ved den første installasjonen. Du trenger ikke å fjerne noe først.

Profilene, innstillingene og læringsstatusen din blir beholdt.

## Fjerne StudyScope {#update-entfernen}

- **Windows:** Åpne innstillingene i Windows og deretter «Apper» og «Installerte apper». Finn StudyScope og velg «Avinstaller».
- **Linux:** Høyreklikk på StudyScope i programmenyen og velg alternativet for å avinstallere.

Programmet spør om dataene dine også skal slettes: {{SetupStrings:Uninstall_DeleteUserData}}. Hvis du ikke setter haken, blir de beholdt. Hvis du setter den, blir de slettet for godt. Dine egne PDF-, TXT- og CSV-filer rører StudyScope aldri.

## Her ligger dataene dine {#update-speicherort}

| System | Dine data | Offlinestemmer |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Slik åpner du mappen med dataene dine i Windows: Trykk på {{taste:Win+R}}, skriv `%APPDATA%\StudyScope` og trykk på {{taste:Enter}}.

I denne mappen ligger profiler, studiekort, quizspørsmål og alle andre resultater. Dokumentene dine ligger ikke der. StudyScope husker bare hvor de er.

## Sikkerhetskopiere eller flytte til en annen datamaskin {#update-umzug}

1. Lukk StudyScope.
2. Kopier hele mappen «Dine data» fra tabellen ovenfor, for eksempel til en minnepinne.
3. Installer StudyScope på den nye datamaskinen og lukk det igjen.
4. Kopier mappen til samme sted der.
5. Kopier også dokumentene dine. Hvis de havner i en annen mappe, legger du dem til på nytt i StudyScope.
6. Bruker du offlinestemmen? Da må du [laste ned stemmene på nytt](#audio-offline-stimme). De ligger i en egen mappe og blir ikke med på flyttingen.

::: hinweis
**API-nøkler må du skrive inn på nytt.** De er knyttet til den gamle brukerkontoen din og kan ikke leses på en annen datamaskin. Det beskytter deg hvis noen kopierer filene.
:::
