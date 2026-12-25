<!-- quelle: ccc9755dc9ce -->
# Lyd: sammendrag du kan lytte til

KI-en skriver en tekst for opplesing ut fra materialet ditt, hvis du vil som en samtale mellom to personer. Datamaskinen leser den opp.

![En podkastsamtale i lydfanen](audio.webp "En podkastsamtale i lydfanen")

## Lage et innslag {#audio-erstellen}

1. Merk av dokumentene i sidepanelet.
2. Åpne fanen {{Tab_Audio}} og klikk på {{Audio_New}}.
3. Velg format og lengde:
   - {{AudioFormat_Summary}}: én stemme oppsummerer stoffet.
   - {{AudioFormat_Podcast}}: to stemmer snakker sammen.
   - {{AudioFormat_Briefing}}: det viktigste i korte trekk.
4. Klikk på {{Audio_GenerateScript}}.
5. Klikk på ▶.

Hvis du ikke liker en setning, dobbeltklikker du på den og endrer den.

## Hvilken stemme leser opp? {#audio-stimmen}

| Talesyntese | Kostnad | Internett | Lydfil |
|---|---|---|---|
| Systemstemme | ingen | nei, unntatt for stemmer med tillegget «online» | nei |
| Offlinestemme | ingen | bare til nedlastingen | ja |
| Google Gemini TTS | avhenger av prisplanen | ja, teksten sendes til Google | ja |

**Vår anbefaling: offlinestemmen.** Den høres bra ut, koster ingenting, og teksten din blir på datamaskinen. Den finnes for de fleste språk, men ikke for dansk, kroatisk, kinesisk og japansk.

## Sette opp offlinestemmen {#audio-offline-stimme}

1. Åpne {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Finn en stemme på ditt språk. For norsk er det for eksempel «Talesyntese» (stemmen har samme navn som menypunktet).
3. Klikk på {{Offline_Download}} og deretter på {{Offline_DownloadNow}}. StudyScope laster samtidig ned programmet som trengs.
4. Velg offlinestemmen i fanen {{Tab_Audio}}.

![Laste ned stemmer](offline-stimme.webp "Laste ned stemmer")

En stemme tar omtrent 63 MB lagringsplass. Til podkasten kan du laste ned en stemme til, hvis det finnes en for språket ditt. Da høres de to personene forskjellige ut.

## Lagre en lydfil {#audio-datei}

1. Velg offlinestemmen eller Gemini TTS.
2. Klikk på {{Audio_GenerateFile}} og bekreft.
3. Klikk på {{Audio_ExportWav}} eller {{Audio_ExportMp3}}.

For MP3 trenger du det gratis tilleggsprogrammet [ffmpeg](#exporte-ffmpeg).

## Greit å vite {#audio-gut-zu-wissen}

- Avspillingen fortsetter når du bytter fane. Du kan også sette den på pause i statuslinjen.
- Hvis du har endret teksten, må du lage lydfilen på nytt.
