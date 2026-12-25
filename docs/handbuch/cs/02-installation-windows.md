<!-- quelle: b913b8a7e4ab -->
# Instalace ve Windows

StudyScope funguje ve Windows 10 a 11. Nainstaluje se jen pro váš uživatelský účet. Oprávnění správce nepotřebujete.

## Stažení a spuštění {#windows-installieren}

1. Otevřete stránku pro stažení aplikace StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Stáhněte soubor, jehož název končí na `Setup.exe`.
3. Spusťte ho poklikáním. Pokud Windows zobrazí modré upozornění, přečtěte si další část.
4. Pomocí tlačítka {{SetupStrings:Button_Next}} projděte průvodcem. Výchozí volby většině lidí vyhovují.
5. Klikněte na {{SetupStrings:Button_Install}} a nakonec na {{SetupStrings:Button_Finish}}.

![První stránka instalačního programu](setup.webp "První stránka instalačního programu")

## Windows zobrazí upozornění {#windows-warnung}

Při prvním spuštění Windows často hlásí: „Systém Windows ochránil váš počítač“. Neznamená to, že je soubor škodlivý. Windows program jen ještě nezná: StudyScope nemá digitální podpis, protože k tomu je většinou potřeba placený certifikát.

![Upozornění systému Windows ve dvou krocích](smartscreen.webp "Nejdřív klikněte na ①, potom na ②")

1. Klikněte na odkaz „Další informace“ (①).
2. Objeví se nové tlačítko. Klikněte na „Přesto spustit“ (②).

Barva okna a přesné znění se u vás mohou lišit.

::: hinweis
**Udělejte to jen tehdy, když soubor pochází z oficiální stránky pro stažení.** Pokud ho máte odjinud, odstraňte ho a stáhněte znovu. Ochranu systému Windows nikdy nevypínejte. Kvůli aplikaci StudyScope to není potřeba.
:::

## Kontrola staženého souboru (pro opatrné) {#windows-pruefen}

Pomocí kontrolního součtu zjistíte, zda je soubor úplný a nezměněný.

1. Otevřete složku se souborem, klikněte pravým tlačítkem myši na volné místo a vyberte položku, která tam otevře terminál.
2. Zadejte `Get-FileHash *Setup.exe` a stiskněte {{taste:Enter}}.
3. Porovnejte hodnotu pod nadpisem „Hash“ s kontrolním součtem na stránce pro stažení. Na velikosti písmen nezáleží.

## Když instalačnímu programu chybí WebView2 {#windows-webview2}

StudyScope potřebuje součást „WebView2 Runtime“ od společnosti Microsoft. Ve Windows 11 už je nainstalovaná. Pokud chybí, instalační program vás na to upozorní. Zdarma ji získáte [na webu společnosti Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
