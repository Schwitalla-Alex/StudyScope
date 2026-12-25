# Exportieren, drucken und ffmpeg

## Welches Format wofür? {#exporte-formate}

| Reiter | Speichern als |
|---|---|
| {{Tab_Chat}} | Text |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, Text, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, Text, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, Text |

**Markdown** ist einfacher Text mit wenigen Zeichen für Überschriften und Listen. Viele Notizprogramme können es lesen.

## Drucken und als PDF speichern {#exporte-drucken}

1. Klicken Sie auf den Knopf zum Drucken oder auf **PDF**.
2. Wählen Sie im Druckfenster Ihren Drucker. Für eine PDF-Datei wählen Sie dort „Als PDF speichern“ oder „In Datei drucken“.

Unter Linux drucken Sie bitte im Hochformat. Im Querformat bleiben die Seiten leer.

## ffmpeg für MP3 und MP4 {#exporte-ffmpeg}

ffmpeg ist ein kostenloses Zusatzprogramm. Sie brauchen es nur für MP3- und MP4-Dateien.

**Windows:**

1. Öffnen Sie das Startmenü, geben Sie „Terminal“ ein und drücken Sie {{taste:Enter}}.
2. Geben Sie `winget install Gyan.FFmpeg` ein und drücken Sie {{taste:Enter}}.
3. Starten Sie StudyScope neu.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Unter {{pfad:☰/Menu_Settings/Menu_SettingsExport}} sehen Sie mit {{Export_Test}}, ob alles klappt.
