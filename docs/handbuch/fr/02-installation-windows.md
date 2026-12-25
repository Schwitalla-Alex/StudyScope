<!-- quelle: b913b8a7e4ab -->
# Installer sous Windows

StudyScope fonctionne sous Windows 10 et 11. L’installation ne concerne que votre compte utilisateur. Vous n’avez pas besoin de droits d’administrateur.

## Télécharger et lancer {#windows-installieren}

1. Ouvrez la page de téléchargement de StudyScope : [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Téléchargez le fichier dont le nom se termine par `Setup.exe`.
3. Lancez le fichier par un double-clic. Si Windows affiche un avertissement bleu, lisez la section suivante.
4. Avancez dans l’assistant avec {{SetupStrings:Button_Next}}. Les réglages proposés conviennent à la plupart des gens.
5. Cliquez sur {{SetupStrings:Button_Install}}, puis, à la fin, sur {{SetupStrings:Button_Finish}}.

![La première page du programme d’installation](setup.webp "La première page du programme d’installation")

## Windows affiche un avertissement {#windows-warnung}

Au premier lancement, Windows affiche souvent le message « Windows a protégé votre ordinateur ». Cela ne veut pas dire que le fichier est dangereux. Simplement, Windows ne connaît pas encore le programme : StudyScope n’a pas de signature numérique, car il faut en général un certificat payant pour cela.

![L’avertissement de Windows en deux étapes](smartscreen.webp "Cliquez d’abord sur ①, puis sur ②")

1. Cliquez sur le lien « Informations complémentaires » (①).
2. Un nouveau bouton apparaît. Cliquez sur « Exécuter quand même » (②).

La couleur de la fenêtre et le texte exact peuvent être différents chez vous.

::: hinweis
**Ne le faites que si le fichier vient de la page de téléchargement officielle.** Si vous l’avez obtenu ailleurs, supprimez-le et téléchargez-le à nouveau. Ne désactivez jamais la protection de Windows. StudyScope n’en a pas besoin.
:::

## Vérifier le téléchargement (pour les plus prudents) {#windows-pruefen}

Une somme de contrôle vous permet de savoir si le fichier est complet et n’a pas été modifié.

1. Ouvrez le dossier qui contient le fichier, faites un clic droit sur un espace vide et choisissez « Ouvrir dans le Terminal ».
2. Saisissez `Get-FileHash *Setup.exe` et appuyez sur {{taste:Enter}}.
3. Comparez la valeur sous « Hash » avec la somme de contrôle de la page de téléchargement. Les majuscules et les minuscules n’ont pas d’importance.

## Si l’installation ne trouve pas WebView2 {#windows-webview2}

StudyScope a besoin du composant « WebView2 Runtime » de Microsoft. Sous Windows 11, il est déjà présent. S’il manque, le programme d’installation vous le signale. Vous pouvez l’obtenir gratuitement [chez Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
