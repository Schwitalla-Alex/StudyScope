<!-- quelle: b913b8a7e4ab -->
# Installere på Windows

StudyScope fungerer på Windows 10 og 11. Installasjonen gjelder bare for din egen brukerkonto. Du trenger ikke å være administrator.

## Laste ned og starte {#windows-installieren}

1. Åpne nedlastingssiden for StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Last ned filen som slutter på `Setup.exe`.
3. Dobbeltklikk på filen for å starte den. Les neste avsnitt hvis Windows viser en blå advarsel.
4. Klikk deg gjennom veiviseren med {{SetupStrings:Button_Next}}. De foreslåtte valgene passer for de fleste.
5. Klikk på {{SetupStrings:Button_Install}} og til slutt på {{SetupStrings:Button_Finish}}.

![Den første siden i installasjonsprogrammet](setup.webp "Den første siden i installasjonsprogrammet")

## Windows viser en advarsel {#windows-warnung}

Første gang du starter filen, viser Windows ofte en advarsel om at datamaskinen er blitt beskyttet. Det betyr ikke at filen er skadelig. Windows kjenner bare ikke programmet ennå: StudyScope har ingen digital signatur, for det krever som regel et sertifikat som koster penger.

![Advarselen fra Windows i to trinn](smartscreen.webp "Klikk først på ① og deretter på ②")

1. Klikk på koblingen under teksten i advarselen (①).
2. Da kommer det fram en ny knapp som starter programmet likevel. Klikk på den (②).

Fargen på vinduet og den nøyaktige teksten kan se annerledes ut hos deg.

::: hinweis
**Gjør dette bare hvis filen kommer fra den offisielle nedlastingssiden.** Har du fått filen fra et annet sted, bør du slette den og laste den ned på nytt. Slå aldri av beskyttelsen i Windows. Det er ikke nødvendig for StudyScope.
:::

## Kontrollere nedlastingen (for de forsiktige) {#windows-pruefen}

Med en kontrollsum ser du om filen er fullstendig og uendret.

1. Åpne mappen med filen, høyreklikk på et tomt område og velg det alternativet som åpner terminalen der.
2. Skriv `Get-FileHash *Setup.exe` og trykk på {{taste:Enter}}.
3. Sammenlign verdien under «Hash» med kontrollsummen på nedlastingssiden. Store og små bokstaver spiller ingen rolle.

## Hvis installasjonsprogrammet mangler WebView2 {#windows-webview2}

StudyScope trenger «WebView2 Runtime» fra Microsoft. I Windows 11 er den allerede på plass. Hvis den mangler, sier installasjonsprogrammet fra. Du får den gratis [hos Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
