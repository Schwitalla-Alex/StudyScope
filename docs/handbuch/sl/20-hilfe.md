<!-- quelle: b550db719a16 -->
# Odpravljanje težav, varstvo podatkov in drugo

## Če kaj ne deluje {#hilfe-probleme}

| Težava | Rešitev |
|---|---|
| Odgovori niso ustrezni ali so videti kot primeri. | Ali v vrstici stanja piše {{Provider_FakeAi}}? Potem [nastavite UI](#ki-einrichten). |
| UI v mojih gradivih ne najde ničesar. | Ali je označen pravi dokument? Ali PDF vsebuje [pravo besedilo](#dokumente-hinzufuegen)? |
| Programa Ollama ni mogoče najti. | Ali je zagnan? Zaženite ga in še enkrat kliknite {{Settings_FindModels}}. |
| Ključ API je zavrnjen. | Pri ponudniku ga znova kopirajte, brez presledkov pred njim ali za njim. |
| Po selitvi ključa ni več. | To je namerno. [Vnesite ga znova.](#update-umzug) |
| Vse traja zelo dolgo. | Označite manj dokumentov ali izberite manjši model. |
| Odgovori UI niso popolni. | Poskusite še enkrat. Če to ne pomaga, označite manj dokumentov ali izberite večji model. |
| ▶ je siv. | Nad njim zadržite kazalec miške. Tam piše razlog. |
| MP3 ali MP4 ne deluje. | Namestite [ffmpeg](#exporte-ffmpeg). |
| Manjka zavihek. | Kliknite {{Tabs_More}} ali razširite okno. |

## Kaj se dogaja z vašimi podatki {#hilfe-datenschutz}

StudyScope nima lastnega strežnika niti uporabniških računov. Vse je v vašem računalniku. Podatki ga zapustijo samo, če nastavite in uporabljate katero od teh storitev:

| Storitev | Kaj prejme |
|---|---|
| UI v internetu | vaša vprašanja in ustrezne odlomke iz označenih dokumentov |
| Gemini TTS | besedilo, ki se bere na glas |
| Spletno iskanje | samo to, kar sami vnesete kot vprašanje ali iskalno besedilo |

Pri prenosu glasu brez povezave se prenesejo samo datoteke, besedila pa se nikamor ne pošljejo. Z UI v lastnem računalniku in glasom brez povezave vse ostane pri vas.

## Prijava napake {#hilfe-melden}

- **Prevod se sliši narobe:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Nekaj ne deluje:** Težavo opišite [na strani GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). Za to tam potrebujete brezplačen račun. Kar napišete, lahko berejo vsi. Pišete lahko tudi po e-pošti, glejte [Stik](#hilfe-kontakt).

Pripišite tudi svojo različico. Najdete jo v razdelku {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Ne pošiljajte ključev API in osebnih podatkov**, niti na strani GitHub niti po e-pošti. Na to pazite tudi pri posnetkih zaslona.
:::

## Stik {#hilfe-kontakt}

- **E-pošta:** `info.schwitalla@gmail.com`
- **Splet:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Podprite StudyScope {#hilfe-unterstuetzen}

StudyScope je brezplačen in ima odprto kodo, brez oglasov in brez naročnine. Če vam pomaga, lahko razvoj prostovoljno podprete z donacijo: {{pfad:☰/Menu_Help/Menu_Support}}. Vse funkcije so vam na voljo tudi brez donacije.
