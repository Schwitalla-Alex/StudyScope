<!-- quelle: 714219d8a502 -->
# Profils et documents

Un profil correspond à un domaine, par exemple une matière scolaire. Chaque profil a ses propres documents, ses propres résultats et ses propres réglages d’IA. Ainsi, rien ne se mélange.

![La barre latérale avec le profil et les documents](seitenleiste.webp "① Choisir un profil, ② nouveau profil, ③ cocher un document, ④ retirer de la liste")

## Créer un profil {#profile-anlegen}

1. Cliquez sur **+** à côté de la liste des profils (②).
2. Saisissez un nom, par exemple « Biologie ».
3. Cliquez sur {{Sidebar_CreateAndConfigure}}.
4. Les paramètres de l’IA s’ouvrent. Choisissez l’IA de ce profil comme indiqué dans le [chapitre sur l’IA](#ki-einrichten).

![Créer un nouveau profil](profil-neu.webp "Créer un nouveau profil")

Pour changer de profil, choisissez-le dans la liste (①).

::: hinweis
**Supprimer un profil :** la corbeille 🗑️ supprime le profil ouvert. StudyScope vous demande d’abord confirmation. Vous supprimez aussi tout ce que StudyScope a créé dans ce profil : fiches, questions de quiz, rapports, fichiers audio et tous les autres résultats. Il est impossible de revenir en arrière. Vos propres documents restent sur le disque. Le profil {{Profile_DefaultName}} ne peut pas être supprimé.
:::

## Restes d’anciens profils {#profile-reste}

Quand vous supprimiez un profil, les anciennes versions de StudyScope laissaient ses résultats sur le disque dur. Vous voyez ce qu’il en reste dans {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} récupère les résultats sous forme de profil. Vous devez ajouter à nouveau vos documents et reconfigurer l’IA.
- {{Common_Delete}} supprime définitivement les résultats. StudyScope demande d’abord confirmation.

Si vous créez un profil avec un ancien nom, StudyScope vous demande si vous voulez reprendre ou supprimer les anciens résultats.

## Ajouter des documents {#dokumente-hinzufuegen}

1. Cliquez sur {{Sidebar_AddDocument}}.
2. Choisissez un fichier et confirmez.

StudyScope lit les fichiers suivants :

| Fichier | Convient pour |
|---|---|
| `.pdf` | polycopiés, diapositives, livres |
| `.txt` | notes et textes simples |
| `.csv` | tableaux |

- **Word ou PowerPoint :** enregistrez-y le fichier au format PDF, puis ajoutez ce PDF.
- **Pages numérisées :** une page numérisée n’est souvent qu’une image, sans texte lisible. Faites le test : pouvez-vous sélectionner des mots dans votre lecteur PDF ? Si ce n’est pas le cas, le fichier doit d’abord passer par une reconnaissance de texte (OCR).

## Cocher et décocher des documents {#dokumente-anhaken}

StudyScope n’utilise que les documents cochés (③). Cela vaut pour le chat et pour tous les autres onglets.

- {{Sidebar_SelectAll}} et {{Sidebar_DeselectAll}} cochent ou décochent tous les documents d’un coup.
- {{Sidebar_SearchPlaceholder}} raccourcit une longue liste : tapez une partie du nom du fichier, seuls les documents correspondants restent affichés.
- Un double-clic sur le nom ouvre le fichier.

::: tipp
Ne cochez que ce que vous êtes en train d’apprendre. Les résultats seront plus précis et arriveront plus vite.
:::

## Retirer des documents {#dokumente-entfernen}

Cliquez sur ✕ à côté du document (④). Il disparaît seulement de la liste. Le fichier lui-même reste où il est.

Si ⚠️ apparaît devant un nom barré, StudyScope n’a pas trouvé le fichier. Il a été déplacé, renommé ou supprimé. Retirez-le de la liste, puis ajoutez-le à nouveau.

Une ligne marquée 💬 est une réponse de l’IA que vous avez [enregistrée comme document](#chat-uebernehmen).
