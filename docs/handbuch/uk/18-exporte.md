<!-- quelle: b5110c5f89be -->
# Експорт, друк і ffmpeg

## Який формат для чого? {#exporte-formate}

| Вкладка | Зберегти як |
|---|---|
| {{Tab_Chat}} | текст |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, текст, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, текст, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, текст |

**Markdown** – це простий текст із кількома знаками для заголовків і списків. Його можуть читати багато програм для нотаток.

## Друк і збереження у PDF {#exporte-drucken}

1. Натисніть кнопку друку або **PDF**.
2. У вікні друку виберіть свій принтер. Щоб отримати файл PDF, виберіть там «Зберегти як PDF» або «Друкувати до файла».

У Linux друкуйте в книжковій орієнтації. В альбомній сторінки залишаються порожніми.

## ffmpeg для MP3 і MP4 {#exporte-ffmpeg}

ffmpeg – це безкоштовна додаткова програма. Вона потрібна лише для файлів MP3 і MP4.

**Windows:**

1. Відкрийте меню «Пуск», введіть «Terminal» і натисніть {{taste:Enter}}.
2. Введіть `winget install Gyan.FFmpeg` і натисніть {{taste:Enter}}.
3. Перезапустіть StudyScope.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

У {{pfad:☰/Menu_Settings/Menu_SettingsExport}} кнопка {{Export_Test}} покаже, чи все працює.
