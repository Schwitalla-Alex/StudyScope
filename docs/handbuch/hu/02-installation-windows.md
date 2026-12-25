<!-- quelle: b913b8a7e4ab -->
# Telepítés Windows rendszeren

A StudyScope Windows 10 és Windows 11 rendszeren fut. A telepítés csak az Ön felhasználói fiókjára vonatkozik. Rendszergazdai jogosultság nem szükséges.

## Letöltés és indítás {#windows-installieren}

1. Nyissa meg a StudyScope letöltési oldalát: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Töltse le azt a fájlt, amelynek a neve erre végződik: `Setup.exe`.
3. Indítsa el a fájlt dupla kattintással. Ha a Windows kék figyelmeztetést jelenít meg, olvassa el a következő szakaszt.
4. A varázslóban a {{SetupStrings:Button_Next}} gombbal léphet tovább. Az alapbeállítások a legtöbb felhasználónak megfelelnek.
5. Kattintson a {{SetupStrings:Button_Install}} gombra, a végén pedig a {{SetupStrings:Button_Finish}} gombra.

![A telepítőprogram első oldala](setup.webp "A telepítőprogram első oldala")

## A Windows figyelmeztetést jelenít meg {#windows-warnung}

Az első indításkor a Windows gyakran ezt írja ki: „A Windows megvédte a számítógépét”. Ez nem jelenti azt, hogy a fájl káros. A Windows csak nem ismeri még a programot: a StudyScope nem rendelkezik digitális aláírással, mert ahhoz többnyire fizetős tanúsítvány kell.

![A Windows figyelmeztetése két lépésben](smartscreen.webp "Először ①, majd ②")

1. Kattintson a „További információ” hivatkozásra (①).
2. Megjelenik egy új gomb. Kattintson a „Futtatás mindenképpen” gombra (②).

Az ablak színe és a pontos szöveg Önnél eltérő lehet.

::: hinweis
**Csak akkor tegye ezt, ha a fájl a hivatalos letöltési oldalról származik.** Ha máshonnan van, törölje, és töltse le újra. Soha ne kapcsolja ki a Windows védelmét. A StudyScope használatához erre nincs szükség.
:::

## A letöltés ellenőrzése (óvatosaknak) {#windows-pruefen}

Egy ellenőrzőösszeggel megállapíthatja, hogy a fájl teljes és változatlan-e.

1. Nyissa meg a fájlt tartalmazó mappát, kattintson a jobb gombbal egy üres helyre, és válassza azt a menüpontot, amely itt nyitja meg a terminált.
2. Írja be ezt: `Get-FileHash *Setup.exe`, majd nyomja meg az {{taste:Enter}} billentyűt.
3. Hasonlítsa össze a „Hash” alatti értéket a letöltési oldalon található ellenőrzőösszeggel. A kis- és nagybetűk közötti eltérés nem számít.

## Ha a telepítő hiányolja a WebView2-t {#windows-webview2}

A StudyScope működéséhez a Microsoft „WebView2 Runtime” nevű összetevője szükséges. Windows 11 rendszeren ez már megvan. Ha hiányzik, a telepítő szól. Ingyenesen letölthető [a Microsoft oldaláról](https://developer.microsoft.com/microsoft-edge/webview2/).
