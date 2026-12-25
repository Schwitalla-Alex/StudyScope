<!-- quelle: b5110c5f89be -->
# Exportálás, nyomtatás és ffmpeg

## Melyik formátum mire való? {#exporte-formate}

| Lap | Mentés formátuma |
|---|---|
| {{Tab_Chat}} | szöveg |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, szöveg, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, szöveg, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, szöveg |

A **Markdown** egyszerű szöveg, amelyben néhány írásjel jelöli a címsorokat és a listákat. Sok jegyzetelőprogram el tudja olvasni.

## Nyomtatás és mentés PDF-be {#exporte-drucken}

1. Kattintson a nyomtatásra szolgáló gombra vagy a **PDF** gombra.
2. Válassza ki a nyomtatóját a nyomtatási ablakban. Ha PDF-fájlt szeretne, ott válassza a „Mentés PDF-ként” vagy a „Nyomtatás fájlba” lehetőséget.

Linuxon álló tájolással nyomtasson. Fekvő tájolással az oldalak üresek maradnak.

## ffmpeg MP3- és MP4-fájlokhoz {#exporte-ffmpeg}

Az ffmpeg ingyenes kiegészítő program. Csak az MP3- és az MP4-fájlokhoz van rá szükség.

**Windows:**

1. Nyissa meg a Start menüt, írja be, hogy „Terminal”, majd nyomja meg az {{taste:Enter}} billentyűt.
2. Írja be ezt: `winget install Gyan.FFmpeg`, majd nyomja meg az {{taste:Enter}} billentyűt.
3. Indítsa újra a StudyScope alkalmazást.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

A {{pfad:☰/Menu_Settings/Menu_SettingsExport}} menüpontban az {{Export_Test}} gombbal ellenőrizheti, hogy minden működik-e.
