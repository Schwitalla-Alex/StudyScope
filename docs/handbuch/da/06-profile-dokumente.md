<!-- quelle: 714219d8a502 -->
# Profiler og dokumenter

En profil er et emneområde, for eksempel et skolefag. Hver profil har sine egne dokumenter, sine egne læringsresultater og sine egne AI-indstillinger. Så bliver intet blandet sammen.

![Sidepanelet med profil og dokumenter](seitenleiste.webp "① Vælg profil, ② ny profil, ③ markér dokument, ④ fjern fra listen")

## Opret en profil {#profile-anlegen}

1. Klik på **+** ved siden af profilvalget (②).
2. Skriv et navn, for eksempel »Biologi«.
3. Klik på {{Sidebar_CreateAndConfigure}}.
4. Indstillingerne for AI åbner. Vælg AI til denne profil, som beskrevet i [kapitlet om AI](#ki-einrichten).

![Opret en ny profil](profil-neu.webp "Opret en ny profil")

Du skifter profil ved at vælge den på listen (①).

::: hinweis
**Slet en profil:** Papirkurven 🗑️ sletter den profil, der er åben lige nu. StudyScope spørger først. Så sletter du også alt det, StudyScope har oprettet i profilen: huskekort, quizspørgsmål, rapporter, lydfiler og alle andre resultater. Det kan ikke fortrydes. Dine egne dokumenter bliver liggende på computeren. Profilen {{Profile_DefaultName}} kan ikke slettes.
:::

## Rester fra tidligere profiler {#profile-reste}

Når en profil blev slettet, lod ældre versioner af StudyScope resultaterne ligge på harddisken. Du kan se, hvad der er tilbage, under {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} henter resultaterne tilbage som en profil. Du skal tilføje dokumenterne og konfigurere AI’en igen.
- {{Common_Delete}} fjerner resultaterne endeligt. StudyScope spørger først.

Hvis du opretter en profil med et tidligere navn, spørger StudyScope, om du vil beholde eller slette de gamle resultater.

## Tilføj dokumenter {#dokumente-hinzufuegen}

1. Klik på {{Sidebar_AddDocument}}.
2. Vælg en fil, og bekræft.

StudyScope kan læse disse filer:

| Fil | Velegnet til |
|---|---|
| `.pdf` | kompendier, dias, bøger |
| `.txt` | noter og enkle tekster |
| `.csv` | tabeller |

- **Word eller PowerPoint:** Gem filen som PDF i det program, og tilføj PDF-filen.
- **Scannede sider:** En scanning er ofte kun et billede uden læsbar tekst. Prøv selv: Kan du markere enkelte ord i dit PDF-program? Hvis ikke, skal filen først gennem tekstgenkendelse (OCR).

## Markér dokumenter, eller fjern markeringen {#dokumente-anhaken}

StudyScope bruger kun dokumenter med flueben (③). Det gælder både chatten og alle andre faner.

- {{Sidebar_SelectAll}} og {{Sidebar_DeselectAll}} ændrer alle på én gang.
- Med {{Sidebar_SearchPlaceholder}} gør du en lang liste kortere: Skriv en del af filnavnet, så ser du kun de dokumenter, der passer.
- Dobbeltklik på navnet for at åbne filen.

::: tipp
Markér kun det, du er i gang med at lære. Så bliver resultaterne mere præcise, og det går hurtigere.
:::

## Fjern dokumenter {#dokumente-entfernen}

Klik på ✕ ved siden af dokumentet (④). Det forsvinder kun fra listen. Selve filen bliver, hvor den er.

Hvis der står ⚠️ foran et navn, der er streget over, har StudyScope ikke fundet filen. Den er blevet flyttet, omdøbt eller slettet. Fjern punktet fra listen, og tilføj filen igen.

Et punkt med 💬 er et svar fra AI’en, som du har [gemt som dokument](#chat-uebernehmen).
