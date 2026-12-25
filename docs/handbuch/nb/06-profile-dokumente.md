<!-- quelle: 714219d8a502 -->
# Profiler og dokumenter

En profil er et fagområde, for eksempel et skolefag. Hver profil har egne dokumenter, egne læringsresultater og egne KI-innstillinger. Slik blandes ingenting sammen.

![Sidepanelet med profil og dokumenter](seitenleiste.webp "① Velg profil, ② ny profil, ③ merk av dokument, ④ fjern fra listen")

## Opprette en profil {#profile-anlegen}

1. Klikk på **+** ved siden av profilvalget (②).
2. Skriv inn et navn, for eksempel «Biologi».
3. Klikk på {{Sidebar_CreateAndConfigure}}.
4. KI-innstillingene åpnes. Velg KI for denne profilen, slik det er beskrevet i [kapitlet om KI](#ki-einrichten).

![Opprette en ny profil](profil-neu.webp "Opprette en ny profil")

Du bytter profil ved å velge den i listen (①).

::: hinweis
**Slette en profil:** Papirkurven 🗑️ sletter profilen som er åpen akkurat nå. StudyScope spør først. Da sletter du også alt StudyScope har laget i denne profilen: studiekort, quizspørsmål, rapporter, lydfiler og alle andre resultater. Det kan ikke angres. Dine egne dokumenter blir liggende på datamaskinen. Profilen {{Profile_DefaultName}} kan ikke slettes.
:::

## Rester etter tidligere profiler {#profile-reste}

Når en profil ble slettet, lot eldre versjoner av StudyScope resultatene bli liggende på harddisken. Du ser hva som er igjen, under {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} henter resultatene tilbake som en profil. Du må legge til dokumentene og sette opp KI-en på nytt.
- {{Common_Delete}} fjerner resultatene for godt. StudyScope spør først.

Hvis du oppretter en profil med et tidligere navn, spør StudyScope om du vil beholde eller slette de gamle resultatene.

## Legge til dokumenter {#dokumente-hinzufuegen}

1. Klikk på {{Sidebar_AddDocument}}.
2. Velg en fil og bekreft.

StudyScope kan lese disse filene:

| Fil | Egner seg til |
|---|---|
| `.pdf` | kompendier, lysbilder, bøker |
| `.txt` | notater og enkle tekster |
| `.csv` | tabeller |

- **Word eller PowerPoint:** Lagre filen som PDF i det programmet og legg til PDF-filen.
- **Skannede sider:** En skanning er ofte bare et bilde uten lesbar tekst. Ta en test: Kan du markere enkeltord i PDF-programmet ditt? Hvis ikke, trenger filen tekstgjenkjenning (OCR) først.

## Merke av dokumenter og fjerne avmerkingen {#dokumente-anhaken}

StudyScope bruker bare dokumenter som er merket av (③). Det gjelder både chatten og alle andre faner.

- {{Sidebar_SelectAll}} og {{Sidebar_DeselectAll}} endrer alle på én gang.
- Med {{Sidebar_SearchPlaceholder}} gjør du en lang liste kortere: Skriv en del av filnavnet, så ser du bare dokumentene som passer.
- Dobbeltklikk på navnet for å åpne filen.

::: tipp
Merk bare av det du holder på å lære nå. Da blir resultatene mer nøyaktige, og det går raskere.
:::

## Fjerne dokumenter {#dokumente-entfernen}

Klikk på ✕ ved siden av dokumentet (④). Det forsvinner bare fra listen. Selve filen blir liggende der den er.

Hvis det står ⚠️ foran et navn som er strøket over, har ikke StudyScope funnet filen. Den er flyttet eller slettet, eller den har fått nytt navn. Fjern oppføringen og legg til filen på nytt.

En oppføring med 💬 er et svar fra KI-en som du har [lagret som dokument](#chat-uebernehmen).
