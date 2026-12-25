<!-- quelle: ea817cbf1a73 -->
# Video

En presentasjon blir til en forklaringsvideo: StudyScope viser lysbildene og leser opp en tekst som passer til.

![En video med lysbilder og fortellertekst](video.webp "En video med lysbilder og fortellertekst")

## Lage en video {#video-erstellen}

1. Åpne fanen {{Tab_Video}} og klikk på {{Video_New}}.
2. Velg lysbildene:
   - {{Video_ProfilePresentation}} bruker lysbildene fra fanen {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} lager nye lysbilder ut fra de avmerkede dokumentene.
3. Klikk på {{Video_Generate}}.
4. Klikk på ▶. {{Video_FullScreen}} viser videoen i stort format.

Under bildet står fortellerteksten til hvert lysbilde. Dobbeltklikk på den for å endre den. Stemmen velger du på samme måte som for [lyd](#audio-stimmen).

## Lagre videoen {#video-speichern}

| Knapp | Resultat | Krever ffmpeg |
|---|---|---|
| HTML | fil for nettleseren | nei |
| MP4 | vanlig videofil som kan spilles av overalt | ja |
| Tekst, Markdown | bare fortellertekstene | nei |

**For at den lagrede videoen skal ha lyd,** må du lage lyden først:

1. Velg offlinestemmen eller Gemini TTS.
2. Klikk på {{Video_GenerateAudio}} og bekreft.
3. Lagre deretter videoen.

Med systemstemmen kan du se videoen, men bare lagre den uten lyd.

## Greit å vite {#video-gut-zu-wissen}

- {{taste:Space}} setter videoen på pause, {{taste:Left}} og {{taste:Right}} bytter lysbilde, {{taste:Esc}} avslutter fullskjerm.
- Hvis du har endret presentasjonen, henter {{Video_RefreshSlides}} de nye lysbildene.
- Når du har endret en tekst, lager StudyScope bare de endrede delene på nytt.
