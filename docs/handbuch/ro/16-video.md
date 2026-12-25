<!-- quelle: ea817cbf1a73 -->
# Video

Dintr-o prezentare se face un video explicativ: StudyScope afișează diapozitivele și citește un text potrivit pentru ele.

![Un video cu diapozitive și text narat](video.webp "Un video cu diapozitive și text narat")

## Generarea unui video {#video-erstellen}

1. Deschideți fila {{Tab_Video}} și faceți clic pe {{Video_New}}.
2. Alegeți diapozitivele:
   - {{Video_ProfilePresentation}} folosește diapozitivele din fila {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} creează diapozitive noi din documentele bifate.
3. Faceți clic pe {{Video_Generate}}.
4. Faceți clic pe ▶. {{Video_FullScreen}} mărește videoul pe tot ecranul.

Sub imagine se află textul narat al fiecărui diapozitiv. Îl modificați cu un dublu clic. Vocea o alegeți la fel ca la [Audio](#audio-stimmen).

## Salvarea videoului {#video-speichern}

| Buton | Rezultat | Necesită ffmpeg |
|---|---|---|
| HTML | fișier pentru browser | nu |
| MP4 | fișier video obișnuit, merge peste tot | da |
| Text, Markdown | doar textul narat | nu |

**Pentru ca videoul salvat să aibă sunet,** generați mai întâi sunetul:

1. Alegeți vocea offline sau Gemini TTS.
2. Faceți clic pe {{Video_GenerateAudio}} și confirmați.
3. Apoi salvați videoul.

Cu vocea de sistem puteți urmări videoul, dar îl puteți salva doar fără sunet.

## Bine de știut {#video-gut-zu-wissen}

- {{taste:Space}} pune videoul în pauză, {{taste:Left}} și {{taste:Right}} schimbă diapozitivul, {{taste:Esc}} iese din ecranul complet.
- Dacă ați modificat prezentarea, {{Video_RefreshSlides}} preia diapozitivele noi.
- După modificarea unui text, StudyScope generează din nou doar părțile modificate.
