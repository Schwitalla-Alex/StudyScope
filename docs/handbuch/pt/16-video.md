<!-- quelle: ea817cbf1a73 -->
# Vídeo

Uma apresentação transforma-se num vídeo explicativo: o StudyScope mostra os diapositivos e lê em voz alta um texto para cada um.

![Um vídeo com diapositivos e narração](video.webp "Um vídeo com diapositivos e narração")

## Gerar um vídeo {#video-erstellen}

1. Abra o separador {{Tab_Video}} e clique em {{Video_New}}.
2. Escolha os diapositivos:
   - {{Video_ProfilePresentation}} usa os diapositivos do separador {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} cria diapositivos a partir dos documentos selecionados.
3. Clique em {{Video_Generate}}.
4. Clique em ▶. {{Video_FullScreen}} mostra o vídeo em grande.

Por baixo da imagem está a narração de cada diapositivo. Para a alterar, faça duplo clique nela. A voz escolhe-se como em [Áudio](#audio-stimmen).

## Guardar o vídeo {#video-speichern}

| Botão | Resultado | Precisa do ffmpeg |
|---|---|---|
| HTML | ficheiro para o browser | não |
| MP4 | ficheiro de vídeo normal, funciona em todo o lado | sim |
| Texto, Markdown | só a narração | não |

**Para que o vídeo guardado tenha som,** gere primeiro o áudio:

1. Escolha a voz offline ou o Gemini TTS.
2. Clique em {{Video_GenerateAudio}} e confirme.
3. Depois, guarde o vídeo.

Com a voz do sistema pode ver o vídeo, mas só o pode guardar sem som.

## Convém saber {#video-gut-zu-wissen}

- {{taste:Space}} põe o vídeo em pausa, {{taste:Left}} e {{taste:Right}} mudam de diapositivo e {{taste:Esc}} sai do ecrã inteiro.
- Se alterou a apresentação, {{Video_RefreshSlides}} passa os novos diapositivos para o vídeo.
- Depois de alterar um texto, o StudyScope só gera de novo as partes alteradas.
