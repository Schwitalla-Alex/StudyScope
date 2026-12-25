<!-- quelle: ccc9755dc9ce -->
# Áudio: resumos para ouvir

A IA escreve, a partir dos seus materiais, um texto para ler em voz alta; se quiser, como conversa entre duas pessoas. O seu computador lê-o.

![Uma conversa em podcast no separador de áudio](audio.webp "Uma conversa em podcast no separador de áudio")

## Criar um episódio {#audio-erstellen}

1. Selecione os documentos na barra lateral.
2. Abra o separador {{Tab_Audio}} e clique em {{Audio_New}}.
3. Escolha um formato e a duração:
   - {{AudioFormat_Summary}}: uma voz resume a matéria.
   - {{AudioFormat_Podcast}}: duas vozes conversam.
   - {{AudioFormat_Briefing}}: o mais importante em poucas palavras.
4. Clique em {{Audio_GenerateScript}}.
5. Clique em ▶.

Se não gostar de uma frase, faça duplo clique nela e altere-a.

## Que voz lê o texto? {#audio-stimmen}

| Síntese de voz | Custo | Internet | Ficheiro de áudio |
|---|---|---|---|
| Voz do sistema | nenhum | não, exceto nas vozes com a indicação «online» | não |
| Voz offline | nenhum | só para a transferência | sim |
| Google Gemini TTS | consoante o tarifário | sim, o texto é enviado para a Google | sim |

**Recomendação: a voz offline.** Soa bem, não custa nada e o seu texto fica no computador. Está disponível para a maioria dos idiomas, mas não para dinamarquês, croata, chinês e japonês.

## Configurar a voz offline {#audio-offline-stimme}

1. Abra {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Procure uma voz no seu idioma. Para português existe, por exemplo, a voz «Tugão».
3. Clique em {{Offline_Download}} e depois em {{Offline_DownloadNow}}. O StudyScope transfere ao mesmo tempo o programa necessário.
4. No separador {{Tab_Audio}}, escolha a voz offline.

![Transferir vozes](offline-stimme.webp "Transferir vozes")

Uma voz ocupa cerca de 63 MB. Para o podcast pode transferir uma segunda voz, se existir uma para o seu idioma. Assim, as duas pessoas têm vozes diferentes.

## Guardar um ficheiro de áudio {#audio-datei}

1. Escolha a voz offline ou o Gemini TTS.
2. Clique em {{Audio_GenerateFile}} e confirme.
3. Clique em {{Audio_ExportWav}} ou em {{Audio_ExportMp3}}.

Para MP3 precisa do programa adicional gratuito [ffmpeg](#exporte-ffmpeg).

## Convém saber {#audio-gut-zu-wissen}

- A reprodução continua quando muda de separador. Também a pode parar na barra de estado.
- Se alterou o texto, tem de gerar de novo o ficheiro de áudio.
