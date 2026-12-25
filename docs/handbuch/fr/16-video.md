<!-- quelle: ea817cbf1a73 -->
# Vidéo

Une présentation devient une vidéo explicative : StudyScope montre les diapositives et lit en même temps un texte adapté.

![Une vidéo avec des diapositives et leurs textes de narration](video.webp "Une vidéo avec des diapositives et leurs textes de narration")

## Créer une vidéo {#video-erstellen}

1. Ouvrez l’onglet {{Tab_Video}} et cliquez sur {{Video_New}}.
2. Choisissez les diapositives :
   - {{Video_ProfilePresentation}} reprend les diapositives de l’onglet {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} crée de nouvelles diapositives à partir des documents cochés.
3. Cliquez sur {{Video_Generate}}.
4. Cliquez sur ▶. {{Video_FullScreen}} affiche la vidéo en grand.

Sous l’image, vous trouvez le texte de narration de chaque diapositive. Un double-clic vous permet de le modifier. La voix se choisit comme pour l’[audio](#audio-stimmen).

## Enregistrer la vidéo {#video-speichern}

| Bouton | Résultat | Nécessite ffmpeg |
|---|---|---|
| HTML | fichier pour le navigateur | non |
| MP4 | fichier vidéo normal, lisible partout | oui |
| Texte, Markdown | seulement les textes de narration | non |

**Pour que la vidéo enregistrée ait du son,** générez d’abord l’audio :

1. Choisissez la voix hors connexion ou Gemini TTS.
2. Cliquez sur {{Video_GenerateAudio}} et confirmez.
3. Enregistrez ensuite la vidéo.

Avec la voix système, vous pouvez regarder la vidéo, mais vous ne pouvez l’enregistrer que sans son.

## Bon à savoir {#video-gut-zu-wissen}

- {{taste:Space}} met la vidéo en pause, {{taste:Left}} et {{taste:Right}} changent de diapositive, {{taste:Esc}} quitte le plein écran.
- Si vous avez modifié la présentation, {{Video_RefreshSlides}} reprend les nouvelles diapositives.
- Après une modification du texte, StudyScope ne génère à nouveau que les parties modifiées.
