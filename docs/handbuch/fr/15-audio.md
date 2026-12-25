<!-- quelle: ccc9755dc9ce -->
# Audio : des résumés à écouter

À partir de vos supports, l’IA écrit un texte destiné à être lu à voix haute, sous forme de conversation entre deux personnes si vous le souhaitez. Votre ordinateur vous le lit.

![Une conversation podcast dans l’onglet audio](audio.webp "Une conversation podcast dans l’onglet audio")

## Créer un épisode {#audio-erstellen}

1. Cochez les documents dans la barre latérale.
2. Ouvrez l’onglet {{Tab_Audio}} et cliquez sur {{Audio_New}}.
3. Choisissez un format et la durée :
   - {{AudioFormat_Summary}} : une voix résume le contenu.
   - {{AudioFormat_Podcast}} : deux voix discutent.
   - {{AudioFormat_Briefing}} : l’essentiel en bref.
4. Cliquez sur {{Audio_GenerateScript}}.
5. Cliquez sur ▶.

Si une phrase ne vous plaît pas, double-cliquez dessus et modifiez-la.

## Quelle voix lit le texte ? {#audio-stimmen}

| Synthèse vocale | Coût | Internet | Fichier audio |
|---|---|---|---|
| Voix système | aucun | non, sauf pour les voix avec la mention « online » | non |
| Voix hors connexion | aucun | seulement pour le téléchargement | oui |
| Google Gemini TTS | selon le tarif | oui, le texte est envoyé à Google | oui |

**Notre conseil : la voix hors connexion.** Elle est agréable à écouter, ne coûte rien et votre texte reste sur l’ordinateur. Elle existe pour la plupart des langues, mais pas pour le danois, le croate, le chinois et le japonais.

## Installer la voix hors connexion {#audio-offline-stimme}

1. Ouvrez {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Cherchez une voix dans votre langue. Pour le français, c’est par exemple « Siwis ».
3. Cliquez sur {{Offline_Download}}, puis sur {{Offline_DownloadNow}}. StudyScope télécharge en même temps le programme nécessaire.
4. Dans l’onglet {{Tab_Audio}}, choisissez la voix hors connexion.

![Télécharger des voix](offline-stimme.webp "Télécharger des voix")

Une voix occupe environ 63 Mo sur le disque. Pour le podcast, vous pouvez télécharger une deuxième voix, s’il en existe une pour votre langue. Les deux personnes ont alors des voix différentes.

## Enregistrer un fichier audio {#audio-datei}

1. Choisissez la voix hors connexion ou Gemini TTS.
2. Cliquez sur {{Audio_GenerateFile}} et confirmez.
3. Cliquez sur {{Audio_ExportWav}} ou {{Audio_ExportMp3}}.

Pour le MP3, il vous faut le programme complémentaire gratuit [ffmpeg](#exporte-ffmpeg).

## Bon à savoir {#audio-gut-zu-wissen}

- La lecture continue quand vous changez d’onglet. Vous pouvez aussi l’arrêter dans la barre d’état.
- Si vous avez modifié le texte, vous devez générer à nouveau le fichier audio.
