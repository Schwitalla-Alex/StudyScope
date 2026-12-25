<!-- quelle: ccc9755dc9ce -->
# Ljud: sammanfattningar att lyssna på

AI:n skriver en text för uppläsning utifrån ditt material, om du vill som ett samtal mellan två personer. Datorn läser upp den.

![Ett poddsamtal på ljudfliken](audio.webp "Ett poddsamtal på ljudfliken")

## Skapa ett avsnitt {#audio-erstellen}

1. Markera dokumenten i sidofältet.
2. Öppna fliken {{Tab_Audio}} och klicka på {{Audio_New}}.
3. Välj format och längd:
   - {{AudioFormat_Summary}}: en röst sammanfattar innehållet.
   - {{AudioFormat_Podcast}}: två röster pratar med varandra.
   - {{AudioFormat_Briefing}}: det viktigaste i korthet.
4. Klicka på {{Audio_GenerateScript}}.
5. Klicka på ▶.

Om du inte gillar en mening dubbelklickar du på den och ändrar den.

## Vilken röst läser upp? {#audio-stimmen}

| Talsyntes | Kostnad | Internet | Ljudfil |
|---|---|---|---|
| Systemröst | ingen | nej, utom för röster med tillägget ”online” | nej |
| Offlineröst | ingen | bara för nedladdningen | ja |
| Google Gemini TTS | beror på prisplanen | ja, texten skickas till Google | ja |

**Vår rekommendation: offlinerösten.** Den låter bra, kostar inget, och din text stannar på datorn. Den finns för de flesta språk, men inte för danska, kroatiska, kinesiska och japanska.

## Ställa in offlinerösten {#audio-offline-stimme}

1. Öppna {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Leta upp en röst på ditt språk. För svenska är det till exempel ”Nst”.
3. Klicka på {{Offline_Download}} och sedan på {{Offline_DownloadNow}}. StudyScope laddar samtidigt ned programmet som behövs.
4. Välj offlinerösten på fliken {{Tab_Audio}}.

![Ladda ned röster](offline-stimme.webp "Ladda ned röster")

En röst tar ungefär 63 MB lagringsutrymme. För podden kan du ladda ned en röst till, om det finns en för ditt språk. Då låter de två personerna olika.

## Spara en ljudfil {#audio-datei}

1. Välj offlinerösten eller Gemini TTS.
2. Klicka på {{Audio_GenerateFile}} och bekräfta.
3. Klicka på {{Audio_ExportWav}} eller {{Audio_ExportMp3}}.

För MP3 behöver du det kostnadsfria tilläggsprogrammet [ffmpeg](#exporte-ffmpeg).

## Bra att veta {#audio-gut-zu-wissen}

- Uppspelningen fortsätter när du byter flik. Du kan också pausa den i statusfältet.
- Om du har ändrat texten måste du skapa ljudfilen på nytt.
