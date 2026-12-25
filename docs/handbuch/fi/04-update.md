<!-- quelle: 2707596f495a -->
# Päivitys, poistaminen ja siirto

## Päivitä uuteen versioon {#update-neue-version}

StudyScope ei päivity itsestään.

1. Katso kohdasta {{pfad:☰/Menu_Help/Menu_About}}, mikä versio sinulla on.
2. Lataa uusi versio lataussivulta: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Sulje StudyScope.
4. Käynnistä uusi tiedosto samalla tavalla kuin ensimmäisessä asennuksessa. Mitään ei tarvitse poistaa ensin.

Profiilisi, asetuksesi ja oppimisen tila säilyvät.

## Poista StudyScope {#update-entfernen}

- **Windows:** Avaa Windowsin asetukset ja sitten ”Sovellukset” ja ”Asennetut sovellukset”. Etsi StudyScope ja valitse ”Poista asennus”.
- **Linux:** Napsauta sovellusvalikossa StudyScope-kuvaketta hiiren kakkospainikkeella ja valitse kohta, joka poistaa sovelluksen.

Ohjelma kysyy, poistetaanko myös tietosi: {{SetupStrings:Uninstall_DeleteUserData}}. Ilman valintamerkkiä ne säilyvät. Jos lisäät valintamerkin, ne poistetaan pysyvästi. Omiin PDF-, TXT- ja CSV-tiedostoihisi StudyScope ei koske missään tapauksessa.

## Missä tietosi ovat {#update-speicherort}

| Järjestelmä | Omat tietosi | Offline-äänet |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Windowsissa avaat tietojesi kansion näin: paina {{taste:Win+R}}, kirjoita `%APPDATA%\StudyScope` ja paina {{taste:Enter}}.

Tässä kansiossa ovat profiilit, muistikortit, tietovisan kysymykset ja kaikki muut tulokset. Asiakirjasi eivät ole siellä. StudyScope muistaa vain, missä ne ovat.

## Varmuuskopioi tai siirry toiseen tietokoneeseen {#update-umzug}

1. Sulje StudyScope.
2. Kopioi yllä olevan taulukon kansio ”Omat tietosi” kokonaan, esimerkiksi USB-muistitikulle.
3. Asenna StudyScope uuteen tietokoneeseen ja sulje se taas.
4. Kopioi kansio siellä samaan paikkaan.
5. Kopioi myös asiakirjasi. Jos ne ovat sen jälkeen eri kansiossa, lisää ne StudyScope-sovellukseen uudelleen.
6. Käytätkö offline-ääntä? [Lataa äänet uudelleen](#audio-offline-stimme). Ne ovat omassa kansiossaan eivätkä siirry mukana.

::: hinweis
**API-avaimet täytyy lisätä uudelleen.** Ne on sidottu vanhaan käyttäjätiliisi, eikä niitä voi lukea toisella tietokoneella. Tämä suojaa sinua, jos joku kopioi tiedostot.
:::
