<!-- quelle: ccc9755dc9ce -->
# Ääni: kuunneltavat koosteet

Tekoäly kirjoittaa aineistostasi tekstin ääneen luettavaksi, halutessasi kahden ihmisen keskusteluna. Tietokoneesi lukee sen sinulle.

![Podcast-keskustelu Ääni-välilehdellä](audio.webp "Podcast-keskustelu Ääni-välilehdellä")

## Luo jakso {#audio-erstellen}

1. Valitse asiakirjat sivupalkissa.
2. Avaa välilehti {{Tab_Audio}} ja napsauta {{Audio_New}}.
3. Valitse muoto ja pituus:
   - {{AudioFormat_Summary}}: yksi ääni kertoo asiat tiiviisti.
   - {{AudioFormat_Podcast}}: kaksi ääntä keskustelee.
   - {{AudioFormat_Briefing}}: tärkein lyhyesti.
4. Napsauta {{Audio_GenerateScript}}.
5. Napsauta ▶.

Jos jokin lause ei miellytä sinua, kaksoisnapsauta sitä ja muuta sitä.

## Mikä ääni lukee? {#audio-stimmen}

| Ääneenluku | Kustannukset | Internet | Äänitiedosto |
|---|---|---|---|
| Järjestelmän ääni | ei mitään | ei, paitsi jos äänen nimessä on lisäys ”online” | ei |
| Offline-ääni | ei mitään | vain lataamiseen | kyllä |
| Google Gemini TTS | hinnaston mukaan | kyllä, teksti lähetetään Googlelle | kyllä |

**Suositus: offline-ääni.** Se kuulostaa hyvältä eikä maksa mitään, ja tekstisi pysyy tietokoneellasi. Offline-ääni on saatavana useimmille kielille, mutta ei tanskalle, kroaatille, kiinalle eikä japanille.

## Ota offline-ääni käyttöön {#audio-offline-stimme}

1. Avaa {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Etsi ääni omalle kielellesi. Suomeksi se on esimerkiksi ”Harri”.
3. Napsauta {{Offline_Download}} ja sitten {{Offline_DownloadNow}}. StudyScope lataa samalla ohjelman, jota ääni tarvitsee.
4. Valitse offline-ääni välilehdellä {{Tab_Audio}}.

![Äänten lataaminen](offline-stimme.webp "Äänten lataaminen")

Yksi ääni vie noin 63 Mt levytilaa. Podcastia varten voit ladata toisen äänen, jos kielellesi on sellainen. Silloin puhujat kuulostavat erilaisilta.

## Tallenna äänitiedosto {#audio-datei}

1. Valitse offline-ääni tai Gemini TTS.
2. Napsauta {{Audio_GenerateFile}} ja vahvista.
3. Napsauta {{Audio_ExportWav}} tai {{Audio_ExportMp3}}.

MP3-tiedostoon tarvitset maksuttoman lisäohjelman, jonka nimi on [ffmpeg](#exporte-ffmpeg).

## Hyvä tietää {#audio-gut-zu-wissen}

- Toisto jatkuu, vaikka vaihdat välilehteä. Voit pysäyttää sen myös tilariviltä.
- Jos olet muuttanut tekstiä, äänitiedosto täytyy luoda uudelleen.
