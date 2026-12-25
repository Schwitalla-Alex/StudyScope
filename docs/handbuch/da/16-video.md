<!-- quelle: ea817cbf1a73 -->
# Video

En præsentation bliver til en forklaringsvideo: StudyScope viser dine dias og læser en passende tekst op til dem.

![En video med dias og speak](video.webp "En video med dias og speak")

## Opret en video {#video-erstellen}

1. Åbn fanen {{Tab_Video}}, og klik på {{Video_New}}.
2. Vælg dias:
   - {{Video_ProfilePresentation}} bruger dine dias fra fanen {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} laver nye dias ud fra de markerede dokumenter.
3. Klik på {{Video_Generate}}.
4. Klik på ▶. {{Video_FullScreen}} viser videoen i stor størrelse.

Under billedet står speakteksten til hvert dias. Dobbeltklik på den for at rette den. Stemmen vælger du på samme måde som ved [lyd](#audio-stimmen).

## Gem videoen {#video-speichern}

| Knap | Resultat | Kræver ffmpeg |
|---|---|---|
| HTML | fil til browseren | nej |
| MP4 | almindelig videofil, der kan afspilles overalt | ja |
| Tekst, Markdown | kun speakteksterne | nej |

**Hvis den gemte video skal have lyd,** skal du først oprette lyden:

1. Vælg Gemini TTS. Er teksten på et andet sprog end dansk, kan du også vælge offlinestemmen.
2. Klik på {{Video_GenerateAudio}}, og bekræft.
3. Gem derefter videoen.

Med systemstemmen kan du se videoen, men kun gemme den uden lyd.

## Godt at vide {#video-gut-zu-wissen}

- {{taste:Space}} sætter videoen på pause, {{taste:Left}} og {{taste:Right}} skifter dias, {{taste:Esc}} afslutter fuld skærm.
- Hvis du har ændret præsentationen, henter {{Video_RefreshSlides}} de nye dias.
- Når du har rettet en tekst, laver StudyScope kun de ændrede dele om.
