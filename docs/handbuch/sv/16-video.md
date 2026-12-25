<!-- quelle: ea817cbf1a73 -->
# Video

En presentation blir en förklaringsvideo: StudyScope visar bilderna och läser upp en text som passar till.

![En video med bilder och berättartext](video.webp "En video med bilder och berättartext")

## Skapa en video {#video-erstellen}

1. Öppna fliken {{Tab_Video}} och klicka på {{Video_New}}.
2. Välj bilderna:
   - {{Video_ProfilePresentation}} använder bilderna från fliken {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} gör nya bilder utifrån de markerade dokumenten.
3. Klicka på {{Video_Generate}}.
4. Klicka på ▶. {{Video_FullScreen}} visar videon i stort format.

Under videon står berättartexten till varje bild. Dubbelklicka på den för att ändra den. Rösten väljer du på samma sätt som för [ljud](#audio-stimmen).

## Spara videon {#video-speichern}

| Knapp | Resultat | Kräver ffmpeg |
|---|---|---|
| HTML | fil för webbläsaren | nej |
| MP4 | vanlig videofil som fungerar överallt | ja |
| Text, Markdown | bara berättartexterna | nej |

**För att den sparade videon ska ha ljud** skapar du ljudet först:

1. Välj offlinerösten eller Gemini TTS.
2. Klicka på {{Video_GenerateAudio}} och bekräfta.
3. Spara sedan videon.

Med systemrösten kan du titta på videon, men bara spara den utan ljud.

## Bra att veta {#video-gut-zu-wissen}

- {{taste:Space}} pausar videon, {{taste:Left}} och {{taste:Right}} byter bild, {{taste:Esc}} avslutar helskärmsläget.
- Om du har ändrat presentationen hämtar {{Video_RefreshSlides}} de nya bilderna.
- När du har ändrat en text gör StudyScope bara om de ändrade delarna.
