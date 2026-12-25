<!-- quelle: 714219d8a502 -->
# Profiles and documents

A profile is a subject area, for example a school subject. Each profile has its own documents, its own study results and its own AI settings. That keeps everything apart.

![The sidebar with profile and documents](seitenleiste.webp "① Choose a profile, ② new profile, ③ tick a document, ④ remove from the list")

## Creating a profile {#profile-anlegen}

1. Click **+** next to the profile list (②).
2. Enter a name, for example “Biology”.
3. Click {{Sidebar_CreateAndConfigure}}.
4. The AI settings open. Choose the AI for this profile as described in the [chapter on AI](#ki-einrichten).

![Creating a new profile](profil-neu.webp "Creating a new profile")

To switch profiles, choose one from the list (①).

::: hinweis
**Deleting a profile:** The bin 🗑️ deletes the open profile. StudyScope asks first. This also deletes everything StudyScope has created in this profile: flashcards, quiz questions, reports, audio files and all other results. This cannot be undone. Your own documents stay on your disk. The profile {{Profile_DefaultName}} cannot be deleted.
:::

## Leftovers from former profiles {#profile-reste}

When you deleted a profile, older versions of StudyScope left its results on your hard drive. You can see what is still there under {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} brings the results back as a profile. You need to add your documents and set up the AI again.
- {{Common_Delete}} removes the results for good. StudyScope asks you first.

If you create a profile with a former name, StudyScope asks whether you want to keep or delete the old results.

## Adding documents {#dokumente-hinzufuegen}

1. Click {{Sidebar_AddDocument}}.
2. Choose a file and confirm.

StudyScope reads these files:

| File | Good for |
|---|---|
| `.pdf` | lecture notes, slides, books |
| `.txt` | notes and plain text |
| `.csv` | tables |

- **Word or PowerPoint:** Save the file as a PDF there and add the PDF.
- **Scanned pages:** A scan is often just a picture without readable text. Try this: can you select single words in your PDF program? If not, the file needs text recognition (OCR) first.

## Ticking and unticking documents {#dokumente-anhaken}

StudyScope only uses documents that are ticked (③). This applies to the chat and to all other tabs.

- {{Sidebar_SelectAll}} and {{Sidebar_DeselectAll}} change all of them at once.
- Use {{Sidebar_SearchPlaceholder}} to shorten a long list: type part of a file name, and you only see the matching documents.
- Double-click a name to open the file.

::: tipp
Only tick what you are studying right now. The results become more accurate, and it is faster.
:::

## Removing documents {#dokumente-entfernen}

Click ✕ next to the document (④). It only disappears from the list. The file itself stays where it is.

If you see ⚠️ in front of a crossed-out name, StudyScope could not find the file. It was moved, renamed or deleted. Remove the entry and add the file again.

An entry with 💬 is an AI answer that you [saved as a document](#chat-uebernehmen).
