<!-- quelle: b5110c5f89be -->
# Eksport, drukowanie i ffmpeg

## Jaki format do czego? {#exporte-formate}

| Karta | Zapisz jako |
|---|---|
| {{Tab_Chat}} | tekst |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, tekst, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, tekst, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, tekst |

**Markdown** to zwykły tekst z kilkoma znakami oznaczającymi nagłówki i listy. Odczytuje go wiele programów do notatek.

## Drukowanie i zapisywanie jako PDF {#exporte-drucken}

1. Kliknij przycisk drukowania albo **PDF**.
2. W oknie drukowania wybierz drukarkę. Aby uzyskać plik PDF, wybierz tam „Zapisz jako PDF” lub „Drukuj do pliku”.

W systemie Linux drukuj w orientacji pionowej. W orientacji poziomej strony są puste.

## ffmpeg do MP3 i MP4 {#exporte-ffmpeg}

ffmpeg to bezpłatny program dodatkowy. Potrzebujesz go tylko do plików MP3 i MP4.

**Windows:**

1. Otwórz menu Start, wpisz „Terminal” i naciśnij {{taste:Enter}}.
2. Wpisz `winget install Gyan.FFmpeg` i naciśnij {{taste:Enter}}.
3. Uruchom StudyScope ponownie.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

W sekcji {{pfad:☰/Menu_Settings/Menu_SettingsExport}} przycisk {{Export_Test}} pokaże, czy wszystko działa.
