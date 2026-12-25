<!-- quelle: b5110c5f89be -->
# Exportera, skriva ut och ffmpeg

## Vilket format till vad? {#exporte-formate}

| Flik | Spara som |
|---|---|
| {{Tab_Chat}} | Text |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, Text, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, Text, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, Text |

**Markdown** är enkel text med några få tecken för rubriker och listor. Många anteckningsappar kan läsa det.

## Skriva ut och spara som PDF {#exporte-drucken}

1. Klicka på knappen för att skriva ut eller på **PDF**.
2. Välj din skrivare i utskriftsfönstret. Vill du ha en PDF-fil väljer du ”Spara som PDF” eller ”Skriv ut till fil” där.

På Linux ska du skriva ut i stående format. I liggande format blir sidorna tomma.

## ffmpeg för MP3 och MP4 {#exporte-ffmpeg}

ffmpeg är ett kostnadsfritt tilläggsprogram. Du behöver det bara för MP3- och MP4-filer.

**Windows:**

1. Öppna Start-menyn, skriv ”Terminal” och tryck på {{taste:Enter}}.
2. Skriv `winget install Gyan.FFmpeg` och tryck på {{taste:Enter}}.
3. Starta om StudyScope.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Under {{pfad:☰/Menu_Settings/Menu_SettingsExport}} ser du med {{Export_Test}} om allt fungerar.
