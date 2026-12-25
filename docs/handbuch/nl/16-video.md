<!-- quelle: ea817cbf1a73 -->
# Video

Van een presentatie maak je een uitlegvideo: StudyScope toont de dia’s en leest er een passende tekst bij voor.

![Een video met dia’s en gesproken tekst](video.webp "Een video met dia’s en gesproken tekst")

## Een video maken {#video-erstellen}

1. Open het tabblad {{Tab_Video}} en klik op {{Video_New}}.
2. Kies de dia’s:
   - {{Video_ProfilePresentation}} gebruikt de dia’s van het tabblad {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} maakt nieuwe dia’s van de aangevinkte documenten.
3. Klik op {{Video_Generate}}.
4. Klik op ▶. {{Video_FullScreen}} toont de video groot.

Onder het beeld staat bij elke dia de gesproken tekst. Dubbelklik erop om die te wijzigen. De stem kies je net als bij [Audio](#audio-stimmen).

## De video opslaan {#video-speichern}

| Knop | Resultaat | ffmpeg nodig |
|---|---|---|
| HTML | bestand voor de browser | nee |
| MP4 | gewoon videobestand, werkt overal | ja |
| Tekst, Markdown | alleen de gesproken tekst | nee |

**Wil je dat de opgeslagen video geluid heeft,** genereer dan eerst de audio:

1. Kies de offline stem of Gemini TTS.
2. Klik op {{Video_GenerateAudio}} en bevestig.
3. Sla daarna de video op.

Met de systeemstem kun je de video wel bekijken, maar alleen zonder geluid opslaan.

## Goed om te weten {#video-gut-zu-wissen}

- {{taste:Space}} pauzeert de video, met {{taste:Left}} en {{taste:Right}} ga je naar een andere dia, {{taste:Esc}} sluit het volledige scherm.
- Heb je de presentatie gewijzigd, dan neemt {{Video_RefreshSlides}} de nieuwe dia’s over.
- Na een wijziging in de tekst genereert StudyScope alleen de gewijzigde delen opnieuw.
