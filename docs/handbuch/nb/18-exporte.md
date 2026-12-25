<!-- quelle: b5110c5f89be -->
# Eksportere, skrive ut og ffmpeg

## Hvilket format til hva? {#exporte-formate}

| Fane | Lagre som |
|---|---|
| {{Tab_Chat}} | Tekst |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, Tekst, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, Tekst, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, Tekst |

**Markdown** er enkel tekst med noen få tegn for overskrifter og lister. Mange notatprogrammer kan lese det.

## Skrive ut og lagre som PDF {#exporte-drucken}

1. Klikk på knappen for å skrive ut eller på **PDF**.
2. Velg skriveren din i utskriftsvinduet. Vil du ha en PDF-fil, velger du «Lagre som PDF» eller «Skriv ut til fil» der.

På Linux bør du skrive ut i stående format. I liggende format blir sidene tomme.

## ffmpeg for MP3 og MP4 {#exporte-ffmpeg}

ffmpeg er et gratis tilleggsprogram. Du trenger det bare for MP3- og MP4-filer.

**Windows:**

1. Åpne Start-menyen, skriv «Terminal» og trykk på {{taste:Enter}}.
2. Skriv `winget install Gyan.FFmpeg` og trykk på {{taste:Enter}}.
3. Start StudyScope på nytt.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Under {{pfad:☰/Menu_Settings/Menu_SettingsExport}} ser du med {{Export_Test}} om alt fungerer.
