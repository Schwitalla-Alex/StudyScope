<!-- quelle: ea817cbf1a73 -->
# Video

Esityksestä syntyy selitysvideo: StudyScope näyttää diat ja lukee niihin sopivan tekstin ääneen.

![Video, jossa on dioja ja puhetekstejä](video.webp "Video, jossa on dioja ja puhetekstejä")

## Luo video {#video-erstellen}

1. Avaa välilehti {{Tab_Video}} ja napsauta {{Video_New}}.
2. Valitse diat:
   - {{Video_ProfilePresentation}} käyttää dioja, jotka ovat välilehdellä {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} tekee uudet diat valituista asiakirjoista.
3. Napsauta {{Video_Generate}}.
4. Napsauta ▶. {{Video_FullScreen}} näyttää videon suurena.

Kuvan alla on jokaisen dian puheteksti. Kaksoisnapsauta sitä, kun haluat muuttaa sitä. Äänen valitset samalla tavalla kuin luvussa [Ääni](#audio-stimmen).

## Tallenna video {#video-speichern}

| Painike | Tulos | Tarvitsee ffmpeg-ohjelman |
|---|---|---|
| HTML | tiedosto selaimeen | ei |
| MP4 | tavallinen videotiedosto, toimii kaikkialla | kyllä |
| Teksti, Markdown | vain puhetekstit | ei |

**Jotta tallennetussa videossa on ääni,** luo ääni ensin:

1. Valitse offline-ääni tai Gemini TTS.
2. Napsauta {{Video_GenerateAudio}} ja vahvista.
3. Tallenna sitten video.

Järjestelmän äänellä voit katsoa videon, mutta tallentaa sen vain ilman ääntä.

## Hyvä tietää {#video-gut-zu-wissen}

- {{taste:Space}} pysäyttää videon, {{taste:Left}} ja {{taste:Right}} vaihtavat diaa, {{taste:Esc}} lopettaa koko näytön tilan.
- Jos olet muuttanut esitystä, {{Video_RefreshSlides}} tuo uudet diat videoon.
- Kun muutat tekstiä, StudyScope luo uudelleen vain muuttuneet osat.
