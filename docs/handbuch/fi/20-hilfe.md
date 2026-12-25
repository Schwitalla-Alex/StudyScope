<!-- quelle: b550db719a16 -->
# Ongelmat, tietosuoja ja muuta

## Jos jokin ei toimi {#hilfe-probleme}

| Ongelma | Ratkaisu |
|---|---|
| Vastaukset eivät sovi kysymykseen tai vaikuttavat esimerkeiltä. | Lukeeko tilarivillä {{Provider_FakeAi}}? [Ota silloin tekoäly käyttöön](#ki-einrichten). |
| Tekoäly ei löydä aineistostani mitään. | Onko oikea asiakirja valittu? Onko PDF-tiedostossa [oikeaa tekstiä](#dokumente-hinzufuegen)? |
| Ollama-ohjelmaa ei löydy. | Onko Ollama käynnissä? Käynnistä se ja napsauta uudelleen {{Settings_FindModels}}. |
| API-avain hylätään. | Kopioi se palveluntarjoajalta uudelleen ilman välilyöntejä edessä tai perässä. |
| Avain on kadonnut, kun vaihdoin tietokonetta. | Se on tarkoituksellista. [Lisää avain uudelleen.](#update-umzug) |
| Kaikki kestää hyvin kauan. | Valitse vähemmän asiakirjoja tai käytä pienempää mallia. |
| Tekoälyn vastaus jää kesken. | Yritä uudelleen. Jos se ei auta, valitse vähemmän asiakirjoja tai käytä suurempaa mallia. |
| ▶ on harmaa. | Vie hiiri sen päälle. Siinä kerrotaan syy. |
| MP3 tai MP4 ei onnistu. | Asenna [ffmpeg](#exporte-ffmpeg). |
| Välilehti puuttuu. | Napsauta {{Tabs_More}} tai levennä ikkunaa. |

## Mitä tiedoillesi tapahtuu {#hilfe-datenschutz}

StudyScope-sovelluksella ei ole omaa palvelinta eikä käyttäjätilejä. Kaikki on omalla tietokoneellasi. Tietoja lähtee sieltä vain, jos otat käyttöön jonkin näistä palveluista ja käytät sitä:

| Palvelu | Mitä se saa |
|---|---|
| Tekoäly internetissä | kysymyksesi ja sopivia tekstikohtia valituista asiakirjoista |
| Gemini TTS | tekstin, joka luetaan ääneen |
| Verkkohaku | vain sen, minkä kirjoitat itse kysymykseksi tai hakutekstiksi |

Kun lataat offline-äänen, tietokoneesi vain hakee tiedostoja eikä lähetä tekstejä. Kun käytät omalla tietokoneellasi toimivaa tekoälyä ja offline-ääntä, kaikki pysyy sinulla.

## Ilmoita virheestä {#hilfe-melden}

- **Jokin käännös kuulostaa väärältä:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Jokin ei toimi:** Kuvaile ongelma [GitHubissa](https://github.com/Schwitalla-Alex/StudyScope/issues). Tarvitset siellä maksuttoman tilin. Kaikki voivat lukea, mitä kirjoitat. Voit lähettää myös sähköpostia, katso [Yhteystiedot](#hilfe-kontakt).

Kerro mukana käyttämäsi versio. Löydät sen kohdasta {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Älä lähetä API-avaimia äläkä henkilötietoja** GitHubiin tai sähköpostilla. Muista tämä myös, kun lähetät kuvakaappauksia.
:::

## Yhteystiedot {#hilfe-kontakt}

- **Sähköposti:** `info.schwitalla@gmail.com`
- **Verkkosivu:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Tue StudyScope-sovellusta {#hilfe-unterstuetzen}

StudyScope on maksuton ja avointa lähdekoodia, eikä siinä ole mainoksia tai tilausmaksuja. Jos siitä on sinulle apua, voit halutessasi tukea kehitystyötä lahjoituksella: {{pfad:☰/Menu_Help/Menu_Support}}. Kaikki toiminnot ovat käytössäsi myös ilman lahjoitusta.
