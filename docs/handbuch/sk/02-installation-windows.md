<!-- quelle: b913b8a7e4ab -->
# Inštalácia vo Windowse

StudyScope funguje vo Windowse 10 a 11. Nainštaluje sa len pre vaše používateľské konto. Oprávnenia správcu nepotrebujete.

## Stiahnutie a spustenie {#windows-installieren}

1. Otvorte stránku na stiahnutie aplikácie StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Stiahnite súbor, ktorého názov sa končí na `Setup.exe`.
3. Spustite ho dvojitým kliknutím. Ak Windows zobrazí modré upozornenie, prečítajte si ďalšiu časť.
4. Pomocou tlačidla {{SetupStrings:Button_Next}} prejdite sprievodcom. Predvolené možnosti väčšine ľudí vyhovujú.
5. Kliknite na {{SetupStrings:Button_Install}} a nakoniec na {{SetupStrings:Button_Finish}}.

![Prvá strana inštalátora](setup.webp "Prvá strana inštalátora")

## Windows zobrazí upozornenie {#windows-warnung}

Pri prvom spustení Windows často zobrazí upozornenie, že ochránil váš počítač. Neznamená to, že je súbor škodlivý. Windows program len ešte nepozná: StudyScope nemá digitálny podpis, pretože naň zvyčajne treba platený certifikát.

![Upozornenie systému Windows v dvoch krokoch](smartscreen.webp "Najprv kliknite na ①, potom na ②")

1. Kliknite na odkaz pod textom upozornenia (①).
2. Objaví sa nové tlačidlo, ktorým program napriek tomu spustíte. Kliknite naň (②).

Farba okna a presné znenie sa u vás môžu líšiť.

::: hinweis
**Urobte to len vtedy, keď súbor pochádza z oficiálnej stránky na stiahnutie.** Ak ho máte odinakiaľ, odstráňte ho a stiahnite znova. Ochranu systému Windows nikdy nevypínajte. Pre StudyScope to nie je potrebné.
:::

## Kontrola stiahnutého súboru (pre opatrných) {#windows-pruefen}

Pomocou kontrolného súčtu zistíte, či je súbor úplný a nezmenený.

1. Otvorte priečinok so súborom, kliknite pravým tlačidlom myši na voľné miesto a vyberte položku, ktorá tam otvorí terminál.
2. Zadajte `Get-FileHash *Setup.exe` a stlačte {{taste:Enter}}.
3. Porovnajte hodnotu pod nadpisom „Hash“ s kontrolným súčtom na stránke na stiahnutie. Na veľkosti písmen nezáleží.

## Keď inštalátoru chýba WebView2 {#windows-webview2}

StudyScope potrebuje súčasť „WebView2 Runtime“ od spoločnosti Microsoft. Vo Windowse 11 už je nainštalovaná. Ak chýba, inštalátor vás na to upozorní. Zadarmo ju získate [na webe spoločnosti Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
