<!-- quelle: b913b8a7e4ab -->
# Namestitev v sistemu Windows

StudyScope deluje v sistemih Windows 10 in 11. Namestitev velja samo za vaš uporabniški račun. Skrbniških pravic ne potrebujete.

## Prenos in zagon {#windows-installieren}

1. Odprite stran za prenos aplikacije StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Prenesite datoteko, katere ime se konča na `Setup.exe`.
3. Datoteko zaženite z dvoklikom. Če Windows prikaže modro opozorilo, preberite naslednji razdelek.
4. S klikom na {{SetupStrings:Button_Next}} se pomaknite skozi čarovnika. Predlagane nastavitve ustrezajo večini.
5. Kliknite {{SetupStrings:Button_Install}} in na koncu {{SetupStrings:Button_Finish}}.

![Prva stran namestitvenega programa](setup.webp "Prva stran namestitvenega programa")

## Windows prikaže opozorilo {#windows-warnung}

Ob prvem zagonu Windows pogosto prikaže opozorilo, da je zaščitil računalnik. To ne pomeni, da je datoteka škodljiva. Windows programa samo še ne pozna: StudyScope nima digitalnega podpisa, ker je zanj večinoma potrebno plačljivo potrdilo.

![Opozorilo sistema Windows v dveh korakih](smartscreen.webp "Najprej kliknite ①, nato ②")

1. Kliknite povezavo pod besedilom opozorila (①).
2. Prikaže se nov gumb, s katerim program vseeno zaženete. Kliknite ga (②).

Barva okna in natančno besedilo sta pri vas lahko drugačna.

::: hinweis
**To storite samo, če datoteka izvira z uradne strani za prenos.** Če jo imate od drugod, jo izbrišite in prenesite znova. Zaščite sistema Windows nikoli ne izklopite. Za StudyScope to ni potrebno.
:::

## Preverjanje prenosa (za previdne) {#windows-pruefen}

S kontrolno vsoto ugotovite, ali je datoteka popolna in nespremenjena.

1. Odprite mapo z datoteko, z desno tipko miške kliknite prazno mesto in izberite ukaz, ki tam odpre terminal.
2. Vnesite `Get-FileHash *Setup.exe` in pritisnite {{taste:Enter}}.
3. Vrednost pod „Hash“ primerjajte s kontrolno vsoto na strani za prenos. Velike in male črke niso pomembne.

## Če namestitveni program pogreša WebView2 {#windows-webview2}

StudyScope potrebuje „WebView2 Runtime“ podjetja Microsoft. V sistemu Windows 11 je že nameščen. Če manjka, vas namestitveni program na to opozori. Brezplačno ga dobite [na strani podjetja Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
