<!-- quelle: 2707596f495a -->
# Uppdatera, avinstallera och byta dator

## Uppdatera till en ny version {#update-neue-version}

StudyScope uppdaterar sig inte av sig självt.

1. Se efter vilken version du har under {{pfad:☰/Menu_Help/Menu_About}}.
2. Ladda ned den nya versionen från nedladdningssidan: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Stäng StudyScope.
4. Starta den nya filen på samma sätt som vid den första installationen. Du behöver inte ta bort något först.

Profiler, inställningar och inlärningsstatus finns kvar.

## Avinstallera StudyScope {#update-entfernen}

- **Windows:** Öppna inställningarna i Windows och sedan ”Appar” och ”Installerade appar”. Leta upp StudyScope och välj ”Avinstallera”.
- **Linux:** Högerklicka på StudyScope i programmenyn och välj alternativet för att avinstallera.

Programmet frågar om även dina data ska tas bort: {{SetupStrings:Uninstall_DeleteUserData}}. Om du inte kryssar i rutan finns de kvar. Om du kryssar i den tas de bort för gott. Dina egna PDF-, TXT- och CSV-filer rör StudyScope aldrig.

## Här finns dina data {#update-speicherort}

| System | Dina data | Offlineröster |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Så öppnar du mappen med dina data i Windows: tryck på {{taste:Win+R}}, skriv `%APPDATA%\StudyScope` och tryck på {{taste:Enter}}.

I den mappen finns profiler, studiekort, quizfrågor och alla andra resultat. Dina dokument ligger inte där. StudyScope kommer bara ihåg var de finns.

## Säkerhetskopiera eller flytta till en annan dator {#update-umzug}

1. Stäng StudyScope.
2. Kopiera hela mappen ”Dina data” från tabellen ovan, till exempel till ett USB-minne.
3. Installera StudyScope på den nya datorn och stäng det igen.
4. Kopiera mappen till samma plats där.
5. Kopiera även dina dokument. Om de hamnar i en annan mapp lägger du till dem på nytt i StudyScope.
6. Använder du offlinerösten? Då behöver du [ladda ned rösterna på nytt](#audio-offline-stimme). De ligger i en egen mapp och följer inte med i flytten.

::: hinweis
**API-nycklar måste du skriva in på nytt.** De är knutna till ditt gamla användarkonto och går inte att läsa på en annan dator. Det skyddar dig om någon kopierar filerna.
:::
