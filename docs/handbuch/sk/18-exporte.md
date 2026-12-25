<!-- quelle: b5110c5f89be -->
# Export, tlač a ffmpeg

## Ktorý formát na čo? {#exporte-formate}

| Karta | Uložiť ako |
|---|---|
| {{Tab_Chat}} | Text |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, Text, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, Text, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, Text |

**Markdown** je jednoduchý text s niekoľkými znakmi pre nadpisy a zoznamy. Dokáže ho čítať mnoho programov na poznámky.

## Tlač a uloženie ako PDF {#exporte-drucken}

1. Kliknite na tlačidlo na tlač alebo na **PDF**.
2. V okne tlače vyberte svoju tlačiareň. Ak chcete súbor PDF, vyberte tam „Uložiť ako PDF“ alebo „Tlačiť do súboru“.

V Linuxe, prosím, tlačte na výšku. Pri tlači na šírku zostanú strany prázdne.

## ffmpeg pre MP3 a MP4 {#exporte-ffmpeg}

ffmpeg je bezplatný doplnkový program. Potrebujete ho len pre súbory MP3 a MP4.

**Windows:**

1. Otvorte ponuku Štart, napíšte „Terminal“ a stlačte {{taste:Enter}}.
2. Zadajte `winget install Gyan.FFmpeg` a stlačte {{taste:Enter}}.
3. Spustite StudyScope znova.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Pod {{pfad:☰/Menu_Settings/Menu_SettingsExport}} zistíte pomocou {{Export_Test}}, či všetko funguje.
