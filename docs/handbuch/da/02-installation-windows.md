<!-- quelle: b913b8a7e4ab -->
# Installation på Windows

StudyScope kører på Windows 10 og 11. Installationen gælder kun for din egen brugerkonto. Du behøver ikke at være administrator.

## Download og start {#windows-installieren}

1. Åbn downloadsiden for StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Download den fil, der ender på `Setup.exe`.
3. Dobbeltklik på filen for at starte den. Hvis Windows viser en blå advarsel, skal du læse næste afsnit.
4. Klik dig gennem guiden med {{SetupStrings:Button_Next}}. De valg, der er foreslået, passer til de fleste.
5. Klik på {{SetupStrings:Button_Install}} og til sidst på {{SetupStrings:Button_Finish}}.

![Den første side i installationsprogrammet](setup.webp "Den første side i installationsprogrammet")

## Windows viser en advarsel {#windows-warnung}

Første gang, du starter filen, viser Windows ofte en advarsel om, at din computer er blevet beskyttet. Det betyder ikke, at filen er skadelig. Windows kender bare ikke programmet endnu: StudyScope har ingen digital signatur, for det kræver som regel et certifikat, der koster penge.

![Advarslen fra Windows i to trin](smartscreen.webp "Klik først på ① og derefter på ②")

1. Klik på linket under teksten i advarslen (①).
2. Nu kommer der en ny knap, som starter programmet alligevel. Klik på den (②).

Vinduets farve og den præcise tekst kan se anderledes ud hos dig.

::: hinweis
**Gør kun dette, hvis filen kommer fra den officielle downloadside.** Har du fået filen et andet sted fra, skal du slette den og downloade den igen. Slå aldrig beskyttelsen i Windows fra. Det er ikke nødvendigt for StudyScope.
:::

## Tjek din download (for de forsigtige) {#windows-pruefen}

Med en kontrolsum kan du se, om filen er komplet og uændret.

1. Åbn mappen med filen, højreklik på et tomt sted, og vælg det punkt, der åbner terminalen dér.
2. Skriv `Get-FileHash *Setup.exe`, og tryk på {{taste:Enter}}.
3. Sammenlign værdien under »Hash« med kontrolsummen på downloadsiden. Store og små bogstaver er uden betydning.

## Hvis installationsprogrammet mangler WebView2 {#windows-webview2}

StudyScope skal bruge »WebView2 Runtime« fra Microsoft. I Windows 11 er den der allerede. Hvis den mangler, siger installationsprogrammet til. Du får den gratis [hos Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
