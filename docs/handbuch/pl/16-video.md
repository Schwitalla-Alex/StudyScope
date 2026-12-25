<!-- quelle: ea817cbf1a73 -->
# Wideo

Z prezentacji powstaje film objaśniający: StudyScope pokazuje slajdy i czyta do nich pasujący tekst.

![Wideo ze slajdami i tekstem lektora](video.webp "Wideo ze slajdami i tekstem lektora")

## Tworzenie wideo {#video-erstellen}

1. Otwórz kartę {{Tab_Video}} i kliknij {{Video_New}}.
2. Wybierz slajdy:
   - {{Video_ProfilePresentation}} bierze slajdy z karty {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} tworzy nowe slajdy z zaznaczonych dokumentów.
3. Kliknij {{Video_Generate}}.
4. Kliknij ▶. {{Video_FullScreen}} powiększa wideo na cały ekran.

Pod obrazem jest tekst lektora do każdego slajdu. Aby go zmienić, kliknij go dwukrotnie. Głos wybierasz tak samo jak na karcie [Audio](#audio-stimmen).

## Zapisywanie wideo {#video-speichern}

| Przycisk | Wynik | Wymaga ffmpeg |
|---|---|---|
| HTML | plik do przeglądarki | nie |
| MP4 | zwykły plik wideo, działa wszędzie | tak |
| Tekst, Markdown | tylko tekst lektora | nie |

**Aby zapisane wideo miało dźwięk,** najpierw wygeneruj audio:

1. Wybierz głos offline lub Gemini TTS.
2. Kliknij {{Video_GenerateAudio}} i potwierdź.
3. Potem zapisz wideo.

Z głosem systemowym możesz obejrzeć wideo, ale zapiszesz je tylko bez dźwięku.

## Warto wiedzieć {#video-gut-zu-wissen}

- {{taste:Space}} wstrzymuje wideo, {{taste:Left}} i {{taste:Right}} zmieniają slajd, {{taste:Esc}} zamyka pełny ekran.
- Jeśli prezentacja się zmieniła, {{Video_RefreshSlides}} wczytuje nowe slajdy.
- Po zmianie tekstu StudyScope generuje od nowa tylko zmienione części.
