<!-- quelle: b5110c5f89be -->
# Экспорт, печать и ffmpeg

## Какой формат для чего? {#exporte-formate}

| Вкладка | Сохранить как |
|---|---|
| {{Tab_Chat}} | текст |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, текст, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, текст, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, текст |

**Markdown** — это простой текст с несколькими знаками для заголовков и списков. Его могут читать многие программы для заметок.

## Печать и сохранение в PDF {#exporte-drucken}

1. Нажмите кнопку печати или **PDF**.
2. В окне печати выберите свой принтер. Чтобы получить файл PDF, выберите там «Сохранить как PDF» или «Печать в файл».

В Linux печатайте в книжной ориентации. В альбомной страницы остаются пустыми.

## ffmpeg для MP3 и MP4 {#exporte-ffmpeg}

ffmpeg — это бесплатная дополнительная программа. Она нужна только для файлов MP3 и MP4.

**Windows:**

1. Откройте меню «Пуск», введите «Terminal» и нажмите {{taste:Enter}}.
2. Введите `winget install Gyan.FFmpeg` и нажмите {{taste:Enter}}.
3. Перезапустите StudyScope.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

В {{pfad:☰/Menu_Settings/Menu_SettingsExport}} кнопка {{Export_Test}} покажет, все ли работает.
