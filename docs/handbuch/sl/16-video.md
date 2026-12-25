<!-- quelle: ea817cbf1a73 -->
# Video

Iz predstavitve nastane razlagalni video: StudyScope prikazuje prosojnice in ob njih bere ustrezno besedilo.

![Video s prosojnicami in pripovedjo](video.webp "Video s prosojnicami in pripovedjo")

## Ustvarjanje videa {#video-erstellen}

1. Odprite zavihek {{Tab_Video}} in kliknite {{Video_New}}.
2. Izberite prosojnice:
   - {{Video_ProfilePresentation}} uporabi prosojnice z zavihka {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} pripravi nove prosojnice iz označenih dokumentov.
3. Kliknite {{Video_Generate}}.
4. Kliknite ▶. {{Video_FullScreen}} prikaže video čez celoten zaslon.

Pod sliko je pri vsaki prosojnici besedilo pripovedi. Spremenite ga z dvoklikom. Glas izberete tako kot pri [zvoku](#audio-stimmen).

## Shranjevanje videa {#video-speichern}

| Gumb | Rezultat | Potrebuje ffmpeg |
|---|---|---|
| HTML | datoteka za brskalnik | ne |
| MP4 | običajna video datoteka, deluje povsod | da |
| Besedilo, Markdown | samo besedilo pripovedi | ne |

**Da bo shranjeni video imel zvok,** najprej ustvarite zvok:

1. Izberite glas brez povezave ali Gemini TTS.
2. Kliknite {{Video_GenerateAudio}} in potrdite.
3. Nato shranite video.

S sistemskim glasom si video lahko ogledate, shranite pa ga lahko samo brez zvoka.

## Dobro je vedeti {#video-gut-zu-wissen}

- {{taste:Space}} ustavi video, {{taste:Left}} in {{taste:Right}} zamenjata prosojnico, {{taste:Esc}} konča celozaslonski prikaz.
- Če spremenite predstavitev, {{Video_RefreshSlides}} prevzame nove prosojnice.
- Po spremembi besedila StudyScope znova ustvari samo spremenjene dele.
