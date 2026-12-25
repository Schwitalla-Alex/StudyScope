<!-- quelle: b5110c5f89be -->
# Izvoz, ispis i ffmpeg

## Koji format za što? {#exporte-formate}

| Kartica | Spremanje u formatu |
|---|---|
| {{Tab_Chat}} | tekst |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, tekst, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, tekst, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, tekst |

**Markdown** je običan tekst s nekoliko znakova za naslove i popise. Mogu ga čitati mnogi programi za bilješke.

## Ispis i spremanje kao PDF {#exporte-drucken}

1. Kliknite na gumb za ispis ili na **PDF**.
2. U prozoru za ispis odaberite svoj pisač. Za datoteku PDF ondje odaberite „Spremi kao PDF“ ili „Ispiši u datoteku“.

U sustavu Linux ispisujte u uspravnom formatu. U položenom formatu stranice ostaju prazne.

## ffmpeg za MP3 i MP4 {#exporte-ffmpeg}

ffmpeg je besplatan dodatni program. Potreban vam je samo za datoteke MP3 i MP4.

**Windows:**

1. Otvorite izbornik Start, upišite „Terminal“ i pritisnite {{taste:Enter}}.
2. Unesite `winget install Gyan.FFmpeg` i pritisnite {{taste:Enter}}.
3. Ponovno pokrenite StudyScope.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Otvorite {{pfad:☰/Menu_Settings/Menu_SettingsExport}} i klikom na {{Export_Test}} provjerite radi li sve.
