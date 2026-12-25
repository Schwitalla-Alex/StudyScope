<!-- quelle: b913b8a7e4ab -->
# Asennus Windowsiin

StudyScope toimii Windows 10:ssä ja Windows 11:ssä. Se asennetaan vain omalle käyttäjätilillesi. Järjestelmänvalvojan oikeuksia ei tarvita.

## Lataa ja käynnistä {#windows-installieren}

1. Avaa StudyScope-sovelluksen lataussivu: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Lataa tiedosto, jonka nimen lopussa on `Setup.exe`.
3. Käynnistä tiedosto kaksoisnapsauttamalla. Jos Windows näyttää sinisen varoituksen, lue seuraava kohta.
4. Etene ohjatussa asennuksessa napsauttamalla {{SetupStrings:Button_Next}}. Valmiit asetukset sopivat useimmille.
5. Napsauta {{SetupStrings:Button_Install}} ja lopuksi {{SetupStrings:Button_Finish}}.

![Asennusohjelman ensimmäinen sivu](setup.webp "Asennusohjelman ensimmäinen sivu")

## Windows näyttää varoituksen {#windows-warnung}

Ensimmäisellä käynnistyskerralla Windows näyttää usein varoituksen, jonka mukaan se on suojannut tietokoneesi. Se ei tarkoita, että tiedosto olisi haitallinen. Windows ei vain tunne ohjelmaa vielä: StudyScope-sovelluksella ei ole digitaalista allekirjoitusta, koska siihen tarvitaan yleensä maksullinen varmenne.

![Windowsin varoitus kahdessa vaiheessa](smartscreen.webp "Napsauta ensin kohtaa ①, sitten kohtaa ②")

1. Napsauta varoitustekstin alla olevaa linkkiä (①).
2. Näkyviin tulee uusi painike, jolla ohjelman voi käynnistää varoituksesta huolimatta. Napsauta sitä (②).

Ikkunan väri ja tarkka sanamuoto voivat olla sinulla erilaiset.

::: hinweis
**Tee näin vain, jos tiedosto on peräisin viralliselta lataussivulta.** Jos olet saanut tiedoston muualta, poista se ja lataa se uudelleen. Älä koskaan poista Windowsin suojausta käytöstä. StudyScope ei vaadi sitä.
:::

## Tarkista lataus (varovaisille) {#windows-pruefen}

Tarkistussumman avulla näet, onko tiedosto kokonainen ja muuttumaton.

1. Avaa kansio, jossa tiedosto on, napsauta tyhjää kohtaa hiiren kakkospainikkeella ja valitse kohta, joka avaa päätteen tähän kansioon.
2. Kirjoita `Get-FileHash *Setup.exe` ja paina {{taste:Enter}}.
3. Vertaa kohdan ”Hash” arvoa lataussivulla olevaan tarkistussummaan. Isoilla ja pienillä kirjaimilla ei ole väliä.

## Jos asennus ilmoittaa, että WebView2 puuttuu {#windows-webview2}

StudyScope tarvitsee Microsoftin ”WebView2 Runtime” -ohjelman. Windows 11:ssä se on jo valmiina. Jos se puuttuu, asennus kertoo siitä. Saat sen maksutta [Microsoftilta](https://developer.microsoft.com/microsoft-edge/webview2/).
