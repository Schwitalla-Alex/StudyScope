<!-- quelle: b5110c5f89be -->
# Exporter, imprimer et ffmpeg

## Quel format pour quoi ? {#exporte-formate}

| Onglet | Enregistrer en |
|---|---|
| {{Tab_Chat}} | texte |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, texte, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, texte, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, texte |

**Markdown** est du texte simple avec quelques signes pour les titres et les listes. De nombreuses applications de notes savent le lire.

## Imprimer et enregistrer en PDF {#exporte-drucken}

1. Cliquez sur le bouton d’impression ou sur **PDF**.
2. Dans la fenêtre d’impression, choisissez votre imprimante. Pour obtenir un fichier PDF, choisissez-y « Enregistrer au format PDF » ou « Imprimer dans un fichier ».

Sous Linux, imprimez en mode portrait. En mode paysage, les pages restent vides.

## ffmpeg pour les fichiers MP3 et MP4 {#exporte-ffmpeg}

ffmpeg est un programme complémentaire gratuit. Vous n’en avez besoin que pour les fichiers MP3 et MP4.

**Windows :**

1. Ouvrez le menu Démarrer, saisissez « Terminal » et appuyez sur {{taste:Enter}}.
2. Saisissez `winget install Gyan.FFmpeg` et appuyez sur {{taste:Enter}}.
3. Redémarrez StudyScope.

**Linux (Ubuntu, Debian) :** `sudo apt install ffmpeg`

Dans {{pfad:☰/Menu_Settings/Menu_SettingsExport}}, le bouton {{Export_Test}} vous montre si tout fonctionne.
