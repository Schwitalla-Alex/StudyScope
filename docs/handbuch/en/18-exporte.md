<!-- quelle: b5110c5f89be -->
# Exporting, printing and ffmpeg

## Which format for what? {#exporte-formate}

| Tab | Save as |
|---|---|
| {{Tab_Chat}} | Text |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, Text, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, Text, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, Text |

**Markdown** is plain text with a few characters for headings and lists. Many note-taking apps can read it.

## Printing and saving as PDF {#exporte-drucken}

1. Click the print button or **PDF**.
2. Choose your printer in the print window. For a PDF file, choose “Save as PDF” or “Print to file” there.

On Linux, please print in portrait format. In landscape format the pages stay blank.

## ffmpeg for MP3 and MP4 {#exporte-ffmpeg}

ffmpeg is a free extra program. You only need it for MP3 and MP4 files.

**Windows:**

1. Open the Start menu, type “Terminal” and press {{taste:Enter}}.
2. Type `winget install Gyan.FFmpeg` and press {{taste:Enter}}.
3. Restart StudyScope.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Under {{pfad:☰/Menu_Settings/Menu_SettingsExport}}, {{Export_Test}} shows you whether everything works.
