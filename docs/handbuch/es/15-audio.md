<!-- quelle: ccc9755dc9ce -->
# Audio: resúmenes para escuchar

La IA escribe un texto para leer en voz alta a partir de tus materiales; si quieres, como conversación entre dos personas. Tu ordenador lo lee.

![Una conversación de pódcast en la pestaña de audio](audio.webp "Una conversación de pódcast en la pestaña de audio")

## Crear un episodio {#audio-erstellen}

1. Selecciona los documentos en la barra lateral.
2. Abre la pestaña {{Tab_Audio}} y haz clic en {{Audio_New}}.
3. Elige un formato y la duración:
   - {{AudioFormat_Summary}}: una voz resume la materia.
   - {{AudioFormat_Podcast}}: dos voces conversan.
   - {{AudioFormat_Briefing}}: lo más importante en pocas palabras.
4. Haz clic en {{Audio_GenerateScript}}.
5. Haz clic en ▶.

Si una frase no te gusta, haz doble clic en ella y cámbiala.

## ¿Qué voz lee el texto? {#audio-stimmen}

| Opción de texto a voz | Coste | Internet | Archivo de audio |
|---|---|---|---|
| Voz del sistema | ninguno | no, salvo en las voces con la indicación «en línea» | no |
| Voz sin conexión | ninguno | solo para la descarga | sí |
| Google Gemini TTS | según la tarifa | sí, el texto se envía a Google | sí |

**Recomendación: la voz sin conexión.** Suena bien, no cuesta nada y tu texto se queda en el ordenador. Está disponible para la mayoría de los idiomas, pero no para el danés, el croata, el chino y el japonés.

## Configurar la voz sin conexión {#audio-offline-stimme}

1. Abre {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Busca una voz en tu idioma. Para el español está, por ejemplo, «Davefx».
3. Haz clic en {{Offline_Download}} y después en {{Offline_DownloadNow}}. StudyScope descarga a la vez el programa necesario.
4. En la pestaña {{Tab_Audio}}, elige la voz sin conexión.

![Descargar voces](offline-stimme.webp "Descargar voces")

Una voz ocupa unos 63 MB. Para el pódcast puedes descargar una segunda voz, si la hay en tu idioma. Así, cada persona suena distinta.

## Guardar un archivo de audio {#audio-datei}

1. Elige la voz sin conexión o Gemini TTS.
2. Haz clic en {{Audio_GenerateFile}} y confirma.
3. Haz clic en {{Audio_ExportWav}} o en {{Audio_ExportMp3}}.

Para MP3 necesitas el programa adicional gratuito [ffmpeg](#exporte-ffmpeg).

## Conviene saber {#audio-gut-zu-wissen}

- La reproducción continúa aunque cambies de pestaña. También puedes pararla en la barra de estado.
- Si has cambiado el texto, tienes que volver a generar el archivo de audio.
