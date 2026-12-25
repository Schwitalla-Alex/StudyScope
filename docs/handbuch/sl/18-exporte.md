<!-- quelle: b5110c5f89be -->
# Izvoz, tiskanje in ffmpeg

## Katera oblika za kaj? {#exporte-formate}

| Zavihek | Shranite lahko kot |
|---|---|
| {{Tab_Chat}} | besedilo |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, besedilo, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, besedilo, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, besedilo |

**Markdown** je preprosto besedilo z nekaj znaki za naslove in sezname. Berejo ga lahko številni programi za zapiske.

## Tiskanje in shranjevanje kot PDF {#exporte-drucken}

1. Kliknite gumb za tiskanje ali **PDF**.
2. V oknu za tiskanje izberite svoj tiskalnik. Za datoteko PDF tam izberite „Shrani kot PDF“ ali „Natisni v datoteko“.

V sistemu Linux tiskajte pokončno. Pri ležeči usmerjenosti strani ostanejo prazne.

## ffmpeg za MP3 in MP4 {#exporte-ffmpeg}

ffmpeg je brezplačen dodatni program. Potrebujete ga samo za datoteke MP3 in MP4.

**Windows:**

1. Odprite meni Start, vnesite „Terminal“ in pritisnite {{taste:Enter}}.
2. Vnesite `winget install Gyan.FFmpeg` in pritisnite {{taste:Enter}}.
3. Znova zaženite StudyScope.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Odprite {{pfad:☰/Menu_Settings/Menu_SettingsExport}} in s klikom na {{Export_Test}} preverite, ali vse deluje.
