<!-- quelle: 2707596f495a -->
# Mettre à jour, désinstaller, changer d’ordinateur

## Passer à une nouvelle version {#update-neue-version}

StudyScope ne se met pas à jour tout seul.

1. Regardez dans {{pfad:☰/Menu_Help/Menu_About}} quelle version vous avez.
2. Téléchargez la nouvelle version sur la page de téléchargement : [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Fermez StudyScope.
4. Lancez le nouveau fichier comme pour la première installation. Vous n’avez rien à désinstaller avant.

Vos profils, vos paramètres et votre progression sont conservés.

## Désinstaller StudyScope {#update-entfernen}

- **Windows :** ouvrez les paramètres de Windows, puis « Applications » et « Applications installées ». Cherchez StudyScope et choisissez « Désinstaller ».
- **Linux :** dans le menu des applications, faites un clic droit sur StudyScope et choisissez l’entrée qui permet de le désinstaller.

Le programme vous demande si vos données doivent aussi être effacées : {{SetupStrings:Uninstall_DeleteUserData}}. Si vous ne cochez pas la case, elles sont conservées. Si vous la cochez, elles sont supprimées définitivement. Dans tous les cas, StudyScope ne touche pas à vos propres fichiers PDF, TXT et CSV.

## Où se trouvent vos données {#update-speicherort}

| Système | Vos données | Voix hors connexion |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Sous Windows, voici comment ouvrir le dossier de vos données : appuyez sur {{taste:Win+R}}, saisissez `%APPDATA%\StudyScope`, puis appuyez sur {{taste:Enter}}.

Ce dossier contient vos profils, vos fiches, vos questions de quiz et tous les autres résultats. Vos documents ne s’y trouvent pas. StudyScope retient seulement où ils sont.

## Sauvegarder ou passer à un autre ordinateur {#update-umzug}

1. Fermez StudyScope.
2. Copiez tout le dossier « Vos données » indiqué dans le tableau ci-dessus, par exemple sur une clé USB.
3. Installez StudyScope sur le nouvel ordinateur, puis refermez-le.
4. Copiez-y le dossier au même endroit.
5. Copiez aussi vos documents. S’ils se trouvent ensuite dans un autre dossier, ajoutez-les à nouveau dans StudyScope.
6. Vous utilisez la voix hors connexion ? Alors [téléchargez à nouveau les voix](#audio-offline-stimme). Elles se trouvent dans un dossier à part et ne sont pas copiées avec le reste.

::: hinweis
**Vous devez saisir à nouveau vos clés API.** Elles sont liées à votre ancien compte utilisateur et ne peuvent pas être lues sur un autre ordinateur. Cela vous protège si quelqu’un copie les fichiers.
:::
