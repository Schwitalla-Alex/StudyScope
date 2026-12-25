# Profile und Dokumente

Ein Profil ist ein Themengebiet, zum Beispiel ein Schulfach. Jedes Profil hat eigene Dokumente, eigene Lernergebnisse und eigene KI-Einstellungen. So kommt nichts durcheinander.

![Die Seitenleiste mit Profil und Dokumenten](seitenleiste.webp "① Profil wählen, ② neues Profil, ③ Dokument anhaken, ④ aus der Liste entfernen")

## Ein Profil anlegen {#profile-anlegen}

1. Klicken Sie neben der Profilauswahl auf **+** (②).
2. Geben Sie einen Namen ein, zum Beispiel „Biologie“.
3. Klicken Sie auf {{Sidebar_CreateAndConfigure}}.
4. Es öffnen sich die Einstellungen der KI. Wählen Sie die KI für dieses Profil, wie im [Kapitel zur KI](#ki-einrichten) beschrieben.

![Ein neues Profil anlegen](profil-neu.webp "Ein neues Profil anlegen")

Zum Wechseln wählen Sie das Profil in der Liste (①).

::: hinweis
**Profil löschen:** Der Papierkorb 🗑️ löscht das gerade offene Profil. StudyScope fragt vorher nach. Damit löschen Sie auch alles, was StudyScope in diesem Profil erstellt hat: Karteikarten, Quizfragen, Berichte, Tondateien und alle anderen Ergebnisse. Rückgängig machen lässt sich das nicht. Ihre eigenen Dokumente bleiben auf der Festplatte erhalten. Das Profil {{Profile_DefaultName}} lässt sich nicht löschen.
:::

## Reste früherer Profile {#profile-reste}

Ältere Versionen von StudyScope ließen beim Löschen eines Profils die Ergebnisse auf der Festplatte liegen. Was davon noch da ist, sehen Sie unter {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} holt die Ergebnisse als Profil zurück. Ihre Dokumente fügen Sie neu hinzu, und die KI stellen Sie neu ein.
- {{Common_Delete}} entfernt die Ergebnisse endgültig. StudyScope fragt vorher nach.

Legen Sie ein Profil mit einem früheren Namen an, fragt StudyScope, ob Sie die alten Ergebnisse übernehmen oder löschen möchten.

## Dokumente hinzufügen {#dokumente-hinzufuegen}

1. Klicken Sie auf {{Sidebar_AddDocument}}.
2. Wählen Sie eine Datei und bestätigen Sie.

StudyScope liest diese Dateien:

| Datei | Geeignet für |
|---|---|
| `.pdf` | Skripte, Folien, Bücher |
| `.txt` | Notizen und einfache Texte |
| `.csv` | Tabellen |

- **Word oder PowerPoint:** Speichern Sie die Datei dort als PDF und fügen Sie das PDF hinzu.
- **Eingescannte Seiten:** Ein Scan ist oft nur ein Bild ohne lesbaren Text. Machen Sie die Probe: Können Sie in Ihrem PDF-Programm einzelne Wörter markieren? Wenn nicht, braucht die Datei zuerst eine Texterkennung (OCR).

## Dokumente an- und abhaken {#dokumente-anhaken}

StudyScope verwendet nur Dokumente mit Häkchen (③). Das gilt für den Chat und für alle anderen Reiter.

- {{Sidebar_SelectAll}} und {{Sidebar_DeselectAll}} ändern alle auf einmal.
- Mit {{Sidebar_SearchPlaceholder}} kürzen Sie eine lange Liste: Geben Sie einen Teil des Dateinamens ein, dann sehen Sie nur die passenden Dokumente.
- Ein Doppelklick auf den Namen öffnet die Datei.

::: tipp
Haken Sie nur an, was Sie gerade lernen. Die Ergebnisse werden genauer, und es geht schneller.
:::

## Dokumente entfernen {#dokumente-entfernen}

Klicken Sie neben dem Dokument auf ✕ (④). Es verschwindet nur aus der Liste. Die Datei selbst bleibt, wo sie ist.

Steht ⚠️ vor einem durchgestrichenen Namen, hat StudyScope die Datei nicht gefunden. Sie wurde verschoben, umbenannt oder gelöscht. Entfernen Sie den Eintrag und fügen Sie die Datei neu hinzu.

Ein Eintrag mit 💬 ist eine Antwort der KI, die Sie [als Dokument übernommen](#chat-uebernehmen) haben.
