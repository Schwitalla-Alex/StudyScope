<!-- quelle: ea817cbf1a73 -->
# Video

Una presentazione diventa un video esplicativo: StudyScope mostra le diapositive e intanto legge un testo adatto.

![Un video con diapositive e testi narrati](video.webp "Un video con diapositive e testi narrati")

## Creare un video {#video-erstellen}

1. Apri la scheda {{Tab_Video}} e fai clic su {{Video_New}}.
2. Scegli le diapositive:
   - {{Video_ProfilePresentation}} usa le diapositive della scheda {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} crea nuove diapositive dai documenti selezionati.
3. Fai clic su {{Video_Generate}}.
4. Fai clic su ▶. {{Video_FullScreen}} mostra il video in grande.

Sotto l’immagine trovi il testo narrato di ogni diapositiva. Con un doppio clic lo modifichi. La voce si sceglie come per l’[audio](#audio-stimmen).

## Salvare il video {#video-speichern}

| Pulsante | Risultato | Richiede ffmpeg |
|---|---|---|
| HTML | file per il browser | no |
| MP4 | normale file video, funziona ovunque | sì |
| Testo, Markdown | solo i testi narrati | no |

**Perché il video salvato abbia l’audio,** devi prima generarlo:

1. Scegli la voce offline o Gemini TTS.
2. Fai clic su {{Video_GenerateAudio}} e conferma.
3. Poi salva il video.

Con la voce di sistema puoi guardare il video, ma puoi salvarlo solo senza audio.

## Buono a sapersi {#video-gut-zu-wissen}

- {{taste:Space}} mette in pausa il video, {{taste:Left}} e {{taste:Right}} cambiano diapositiva, {{taste:Esc}} chiude lo schermo intero.
- Se hai modificato la presentazione, {{Video_RefreshSlides}} riprende le nuove diapositive.
- Dopo una modifica del testo StudyScope genera di nuovo solo le parti cambiate.
