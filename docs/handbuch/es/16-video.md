<!-- quelle: ea817cbf1a73 -->
# Vídeo

Una presentación se convierte en un vídeo explicativo: StudyScope muestra las diapositivas y lee en voz alta un texto para cada una.

![Un vídeo con diapositivas y narración](video.webp "Un vídeo con diapositivas y narración")

## Generar un vídeo {#video-erstellen}

1. Abre la pestaña {{Tab_Video}} y haz clic en {{Video_New}}.
2. Elige las diapositivas:
   - {{Video_ProfilePresentation}} usa las diapositivas de la pestaña {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} crea diapositivas a partir de los documentos seleccionados.
3. Haz clic en {{Video_Generate}}.
4. Haz clic en ▶. {{Video_FullScreen}} muestra el vídeo en grande.

Debajo de la imagen está la narración de cada diapositiva. Para cambiarla, haz doble clic en ella. La voz se elige igual que en [Audio](#audio-stimmen).

## Guardar el vídeo {#video-speichern}

| Botón | Resultado | Necesita ffmpeg |
|---|---|---|
| HTML | archivo para el navegador | no |
| MP4 | archivo de vídeo normal, se reproduce en cualquier sitio | sí |
| Texto, Markdown | solo la narración | no |

**Para que el vídeo guardado tenga sonido,** genera antes el audio:

1. Elige la voz sin conexión o Gemini TTS.
2. Haz clic en {{Video_GenerateAudio}} y confirma.
3. Después, guarda el vídeo.

Con la voz del sistema puedes ver el vídeo, pero solo puedes guardarlo sin sonido.

## Conviene saber {#video-gut-zu-wissen}

- {{taste:Space}} detiene el vídeo, {{taste:Left}} y {{taste:Right}} cambian de diapositiva y {{taste:Esc}} sale de la pantalla completa.
- Si has cambiado la presentación, {{Video_RefreshSlides}} incorpora las diapositivas nuevas.
- Si cambias un texto, StudyScope solo vuelve a generar las partes modificadas.
