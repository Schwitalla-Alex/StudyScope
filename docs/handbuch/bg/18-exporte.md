<!-- quelle: b5110c5f89be -->
# Експортиране, печат и ffmpeg

## Кой формат за какво е? {#exporte-formate}

| Раздел | Записване като |
|---|---|
| {{Tab_Chat}} | текст |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, текст, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, текст, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, текст |

**Markdown** е прост текст с няколко знака за заглавия и списъци. Много програми за бележки могат да го четат.

## Печат и записване като PDF {#exporte-drucken}

1. Щракнете върху бутона за печат или върху **PDF**.
2. В прозореца за печат изберете принтера си. За PDF файл изберете там „Записване като PDF“ или „Печат във файл“.

Под Linux печатайте с вертикална ориентация. При хоризонтална страниците остават празни.

## ffmpeg за MP3 и MP4 {#exporte-ffmpeg}

ffmpeg е безплатна допълнителна програма. Трябва ви само за MP3 и MP4 файлове.

**Windows:**

1. Отворете менюто „Старт“, въведете „Terminal“ и натиснете {{taste:Enter}}.
2. Въведете `winget install Gyan.FFmpeg` и натиснете {{taste:Enter}}.
3. Стартирайте StudyScope отново.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

В {{pfad:☰/Menu_Settings/Menu_SettingsExport}} с {{Export_Test}} ще видите дали всичко работи.
