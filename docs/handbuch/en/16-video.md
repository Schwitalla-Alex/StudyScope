<!-- quelle: ea817cbf1a73 -->
# Video

A presentation becomes an explainer video: StudyScope shows the slides and reads out a matching text.

![A video with slides and narration](video.webp "A video with slides and narration")

## Creating a video {#video-erstellen}

1. Open the {{Tab_Video}} tab and click {{Video_New}}.
2. Choose the slides:
   - {{Video_ProfilePresentation}} uses the slides from the {{Tab_Presentation}} tab.
   - {{Video_NewSlidesAi}} makes new slides from the ticked documents.
3. Click {{Video_Generate}}.
4. Click ▶. {{Video_FullScreen}} shows the video in full size.

Below the picture you will find the narration for each slide. Double-click it to change it. You choose the voice in the same way as for [audio](#audio-stimmen).

## Saving the video {#video-speichern}

| Button | Result | Needs ffmpeg |
|---|---|---|
| HTML | file for the browser | no |
| MP4 | normal video file, plays everywhere | yes |
| Text, Markdown | only the narration | no |

**To give the saved video sound,** create the audio first:

1. Choose the offline voice or Gemini TTS.
2. Click {{Video_GenerateAudio}} and confirm.
3. Then save the video.

With the system voice you can watch the video, but only save it without sound.

## Good to know {#video-gut-zu-wissen}

- {{taste:Space}} pauses the video, {{taste:Left}} and {{taste:Right}} change the slide, {{taste:Esc}} ends full screen.
- If you have changed the presentation, {{Video_RefreshSlides}} takes over the new slides.
- After a change to the text, StudyScope only creates the changed parts again.
