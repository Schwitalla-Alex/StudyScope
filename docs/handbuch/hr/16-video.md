<!-- quelle: ea817cbf1a73 -->
# Video

Od prezentacije nastaje videoobjašnjenje: StudyScope prikazuje slajdove i uz njih čita odgovarajući tekst.

![Videozapis sa slajdovima i tekstom naracije](video.webp "Videozapis sa slajdovima i tekstom naracije")

## Izrada videozapisa {#video-erstellen}

1. Otvorite karticu {{Tab_Video}} i kliknite na {{Video_New}}.
2. Odaberite slajdove:
   - {{Video_ProfilePresentation}} uzima slajdove s kartice {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} izrađuje nove slajdove iz označenih dokumenata.
3. Kliknite na {{Video_Generate}}.
4. Kliknite na ▶. {{Video_FullScreen}} prikazuje videozapis preko cijelog zaslona.

Ispod slike uz svaki slajd stoji tekst naracije. Mijenjate ga dvostrukim klikom. Glas birate kao za [audio](#audio-stimmen).

## Spremanje videozapisa {#video-speichern}

| Gumb | Rezultat | Potreban ffmpeg |
|---|---|---|
| HTML | datoteka za preglednik | ne |
| MP4 | obična videodatoteka, radi svugdje | da |
| Tekst, Markdown | samo tekst naracije | ne |

**Da bi spremljeni videozapis imao zvuk,** najprije generirajte zvuk:

1. Odaberite Gemini TTS. Ako tekst nije na hrvatskom, možete odabrati i izvanmrežni glas.
2. Kliknite na {{Video_GenerateAudio}} i potvrdite.
3. Zatim spremite videozapis.

S glasom sustava videozapis možete gledati, ali ga možete spremiti samo bez zvuka.

## Dobro je znati {#video-gut-zu-wissen}

- {{taste:Space}} zaustavlja videozapis, {{taste:Left}} i {{taste:Right}} mijenjaju slajd, a {{taste:Esc}} zatvara prikaz preko cijelog zaslona.
- Ako ste promijenili prezentaciju, {{Video_RefreshSlides}} preuzima nove slajdove.
- Nakon promjene teksta StudyScope ponovno generira samo promijenjene dijelove.
