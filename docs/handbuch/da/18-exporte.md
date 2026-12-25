<!-- quelle: b5110c5f89be -->
# Eksport, udskrivning og ffmpeg

## Hvilket format til hvad? {#exporte-formate}

| Fane | Gem som |
|---|---|
| {{Tab_Chat}} | Tekst |
| {{Tab_Cards}} | PDF, Markdown |
| {{Tab_Mindmap}} | PDF, Markdown |
| {{Tab_Presentation}} | PowerPoint, PDF |
| {{Tab_Tables}} | Excel, CSV, Markdown, PDF |
| {{Tab_Audio}} | WAV, MP3, Tekst, Markdown |
| {{Tab_Video}} | MP4, HTML, MP3, Tekst, Markdown |
| {{Tab_Reports}} | Word, PDF, HTML, Markdown, Tekst |

**Markdown** er enkel tekst med nogle få tegn til overskrifter og lister. Mange noteprogrammer kan læse det.

## Udskriv og gem som PDF {#exporte-drucken}

1. Klik på knappen til at udskrive eller på **PDF**.
2. Vælg din printer i udskriftsvinduet. Vil du have en PDF-fil, vælger du »Gem som PDF« eller »Udskriv til fil« dér.

På Linux skal du udskrive i stående format. I liggende format bliver siderne tomme.

## ffmpeg til MP3 og MP4 {#exporte-ffmpeg}

ffmpeg er et gratis ekstraprogram. Du skal kun bruge det til MP3- og MP4-filer.

**Windows:**

1. Åbn menuen Start, skriv »Terminal«, og tryk på {{taste:Enter}}.
2. Skriv `winget install Gyan.FFmpeg`, og tryk på {{taste:Enter}}.
3. Genstart StudyScope.

**Linux (Ubuntu, Debian):** `sudo apt install ffmpeg`

Under {{pfad:☰/Menu_Settings/Menu_SettingsExport}} kan du med {{Export_Test}} se, om alt virker.
