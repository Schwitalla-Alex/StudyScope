<!-- quelle: b5110c5f89be -->
# Vienti, tulostus ja ffmpeg

## Mikä muoto mihinkin? {#exporte-formate}

| Välilehti | Tallennusmuodot |
|---|---|
| {{Tab_Chat}} | teksti |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, teksti, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, teksti, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, teksti |

**Markdown** on yksinkertaista tekstiä, jossa otsikot ja luettelot on merkitty muutamalla merkillä. Monet muistiinpano-ohjelmat osaavat lukea sitä.

## Tulosta ja tallenna PDF-muodossa {#exporte-drucken}

1. Napsauta tulostuspainiketta tai painiketta **PDF**.
2. Valitse tulostusikkunassa tulostimesi. Jos haluat PDF-tiedoston, valitse siellä ”Tallenna PDF-tiedostona” tai ”Tulosta tiedostoon”.

Linuxissa kannattaa tulostaa pystysuunnassa. Vaakasuunnassa sivut jäävät tyhjiksi.

## ffmpeg MP3- ja MP4-tiedostoihin {#exporte-ffmpeg}

ffmpeg on maksuton lisäohjelma. Tarvitset sitä vain MP3- ja MP4-tiedostoihin.

**Windows:**

1. Avaa Käynnistä-valikko, kirjoita ”Terminal” ja paina {{taste:Enter}}.
2. Kirjoita `winget install Gyan.FFmpeg` ja paina {{taste:Enter}}.
3. Käynnistä StudyScope uudelleen.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Avaa {{pfad:☰/Menu_Settings/Menu_SettingsExport}} ja napsauta {{Export_Test}}, niin näet, toimiiko kaikki.
