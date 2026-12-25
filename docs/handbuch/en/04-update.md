<!-- quelle: 2707596f495a -->
# Updating, removing, moving

## Updating to a new version {#update-neue-version}

StudyScope does not update itself.

1. Open {{pfad:☰/Menu_Help/Menu_About}} to see which version you have.
2. Download the new version from the download page: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Close StudyScope.
4. Start the new file just as you did the first time. You do not have to remove anything beforehand.

Your profiles, settings and learning progress are kept.

## Removing StudyScope {#update-entfernen}

- **Windows:** Open the Windows settings, then “Apps” and “Installed apps”. Find StudyScope and choose “Uninstall”.
- **Linux:** Right-click StudyScope in the application menu and choose the entry for uninstalling.

The program asks whether your data should go too: {{SetupStrings:Uninstall_DeleteUserData}}. If you leave the box unticked, your data is kept. If you tick it, the data is deleted for good. StudyScope never touches your own PDF, TXT and CSV files.

## Where your data is stored {#update-speicherort}

| System | Your data | Offline voices |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

To open the folder with your data on Windows, press {{taste:Win+R}}, type `%APPDATA%\StudyScope` and press {{taste:Enter}}.

This folder holds your profiles, flashcards, quiz questions and all other results. Your documents are not in it. StudyScope only remembers where they are.

## Backing up or moving to another computer {#update-umzug}

1. Close StudyScope.
2. Copy the whole “Your data” folder from the table above, for example to a USB stick.
3. Install StudyScope on the new computer and close it again.
4. Copy the folder to the same place there.
5. Copy your documents as well. If they end up in a different folder, add them to StudyScope again.
6. Do you use the offline voice? Then [download the voices again](#audio-offline-stimme). They are in a separate folder and do not move with your data.

::: hinweis
**You have to enter your API keys again.** They are tied to your old user account and cannot be read on another computer. This protects you if someone copies the files.
:::
