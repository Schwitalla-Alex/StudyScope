<!-- quelle: b913b8a7e4ab -->
# Installeren op Windows

StudyScope werkt op Windows 10 en 11. De installatie geldt alleen voor jouw gebruikersaccount. Je hebt geen beheerdersrechten nodig.

## Downloaden en starten {#windows-installieren}

1. Open de downloadpagina van StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Download het bestand waarvan de naam eindigt op `Setup.exe`.
3. Dubbelklik op het bestand om het te starten. Toont Windows een blauwe waarschuwing, lees dan het volgende gedeelte.
4. Loop met {{SetupStrings:Button_Next}} door de wizard. De standaardkeuzes zijn voor de meeste mensen goed.
5. Klik op {{SetupStrings:Button_Install}} en tot slot op {{SetupStrings:Button_Finish}}.

![De eerste pagina van het installatieprogramma](setup.webp "De eerste pagina van het installatieprogramma")

## Windows toont een waarschuwing {#windows-warnung}

Bij de eerste keer starten meldt Windows vaak: “Windows heeft uw pc beschermd”. Dat betekent niet dat het bestand schadelijk is. Windows kent het programma alleen nog niet: StudyScope heeft geen digitale handtekening, want daarvoor is meestal een betaald certificaat nodig.

![De waarschuwing van Windows in twee stappen](smartscreen.webp "Klik eerst op ① en dan op ②")

1. Klik op de link “Meer informatie” (①).
2. Er verschijnt een nieuwe knop. Klik op “Toch uitvoeren” (②).

De kleur van het venster en de precieze tekst kunnen bij jou anders zijn.

::: hinweis
**Doe dit alleen als het bestand van de officiële downloadpagina komt.** Heb je het bestand ergens anders vandaan, verwijder het dan en download het opnieuw. Schakel de beveiliging van Windows nooit uit. Dat is voor StudyScope niet nodig.
:::

## De download controleren (voor wie het zeker wil weten) {#windows-pruefen}

Met een controlesom kun je nagaan of het bestand volledig en ongewijzigd is.

1. Open de map met het bestand, klik met de rechtermuisknop op een lege plek en kies “Openen in Terminal”.
2. Typ `Get-FileHash *Setup.exe` en druk op {{taste:Enter}}.
3. Vergelijk de waarde onder “Hash” met de controlesom op de downloadpagina. Hoofdletters en kleine letters maken geen verschil.

## Als het installatieprogramma WebView2 mist {#windows-webview2}

StudyScope heeft de “WebView2-runtime” van Microsoft nodig. In Windows 11 zit die al. Ontbreekt de runtime, dan meldt het installatieprogramma dat. Je kunt hem gratis downloaden [bij Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
