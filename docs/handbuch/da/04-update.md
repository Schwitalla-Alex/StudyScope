<!-- quelle: 2707596f495a -->
# Opdatering, afinstallation og flytning

## Opdater til en ny version {#update-neue-version}

StudyScope opdaterer ikke sig selv.

1. Se under {{pfad:☰/Menu_Help/Menu_About}}, hvilken version du har.
2. Download den nye version fra downloadsiden: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Luk StudyScope.
4. Start den nye fil på samme måde som ved den første installation. Du behøver ikke at fjerne noget først.

Dine profiler, indstillinger og din læringsstatus bliver bevaret.

## Fjern StudyScope {#update-entfernen}

- **Windows:** Åbn indstillingerne i Windows og derefter »Apps« og »Installerede apps«. Find StudyScope, og vælg »Fjern«.
- **Linux:** Højreklik på StudyScope i programmenuen, og vælg punktet til at afinstallere.

Programmet spørger, om dine data også skal slettes: {{SetupStrings:Uninstall_DeleteUserData}}. Uden flueben bliver de bevaret. Med flueben bliver de slettet for altid. Dine egne PDF-, TXT- og CSV-filer rører StudyScope under ingen omstændigheder.

## Her ligger dine data {#update-speicherort}

| System | Dine data | Offlinestemmer |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Sådan åbner du mappen med dine data i Windows: Tryk på {{taste:Win+R}}, skriv `%APPDATA%\StudyScope`, og tryk på {{taste:Enter}}.

I den mappe ligger profiler, huskekort, quizspørgsmål og alle andre resultater. Dine dokumenter ligger der ikke. StudyScope husker kun, hvor de er.

## Sikkerhedskopiér, eller flyt til en anden computer {#update-umzug}

1. Luk StudyScope.
2. Kopiér hele mappen »Dine data« fra tabellen ovenfor, for eksempel til et USB-stik.
3. Installer StudyScope på den nye computer, og luk det igen.
4. Kopiér mappen til samme sted på den nye computer.
5. Kopiér også dine dokumenter. Hvis de kommer til at ligge i en anden mappe, skal du tilføje dem igen i StudyScope.
6. Bruger du offlinestemmen? Så skal du [downloade stemmerne igen](#audio-offline-stimme). De ligger i deres egen mappe og flytter ikke med.

::: hinweis
**API-nøgler skal du indtaste igen.** De er knyttet til din gamle brugerkonto og kan ikke læses på en anden computer. Det beskytter dig, hvis nogen kopierer filerne.
:::
