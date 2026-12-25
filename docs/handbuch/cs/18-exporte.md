<!-- quelle: b5110c5f89be -->
# Export, tisk a ffmpeg

## Který formát k čemu? {#exporte-formate}

| Karta | Uložit jako |
|---|---|
| {{Tab_Chat}} | Text |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, Text, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, Text, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, Text |

**Markdown** je jednoduchý text s několika znaky pro nadpisy a seznamy. Umí ho číst mnoho programů na poznámky.

## Tisk a uložení jako PDF {#exporte-drucken}

1. Klikněte na tlačítko pro tisk nebo na **PDF**.
2. V okně tisku vyberte svou tiskárnu. Pokud chcete soubor PDF, vyberte tam „Uložit jako PDF“ nebo „Tisknout do souboru“.

V Linuxu prosím tiskněte na výšku. Při tisku na šířku zůstanou stránky prázdné.

## ffmpeg pro MP3 a MP4 {#exporte-ffmpeg}

ffmpeg je bezplatný doplňkový program. Potřebujete ho jen pro soubory MP3 a MP4.

**Windows:**

1. Otevřete nabídku Start, napište „Terminal“ a stiskněte {{taste:Enter}}.
2. Zadejte `winget install Gyan.FFmpeg` a stiskněte {{taste:Enter}}.
3. Spusťte StudyScope znovu.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Pod {{pfad:☰/Menu_Settings/Menu_SettingsExport}} zjistíte pomocí {{Export_Test}}, zda všechno funguje.
