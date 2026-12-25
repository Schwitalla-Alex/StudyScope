<!-- quelle: ccc9755dc9ce -->
# Lyd: resuméer, du kan lytte til

AI’en skriver en tekst til oplæsning ud fra dit materiale, hvis du vil, som en samtale mellem to personer. Din computer læser den op.

![En podcastsamtale på fanen til lyd](audio.webp "En podcastsamtale på fanen til lyd")

## Opret et indslag {#audio-erstellen}

1. Markér dokumenterne i sidepanelet.
2. Åbn fanen {{Tab_Audio}}, og klik på {{Audio_New}}.
3. Vælg et format og en længde:
   - {{AudioFormat_Summary}}: én stemme opsummerer stoffet.
   - {{AudioFormat_Podcast}}: to stemmer taler sammen.
   - {{AudioFormat_Briefing}}: det vigtigste i korte træk.
4. Klik på {{Audio_GenerateScript}}.
5. Klik på ▶.

Hvis du ikke kan lide en sætning, kan du dobbeltklikke på den og rette den.

## Hvilken stemme læser op? {#audio-stimmen}

| Oplæsning | Pris | Internet | Lydfil |
|---|---|---|---|
| Systemstemme | gratis | nej, undtagen ved stemmer med tilføjelsen »online« | nej |
| Offlinestemme (ikke til dansk) | gratis | kun til download | ja |
| Google Gemini TTS | afhænger af abonnementet | ja, teksten sendes til Google | ja |

**Anbefaling til danske tekster: systemstemmen.** Den er gratis og god, når du bare vil lytte. Skal du bruge en lydfil, så vælg Gemini TTS. Offlinestemmen er også gratis, og med den bliver din tekst på computeren. Den findes til de fleste sprog, men ikke til dansk, kroatisk, kinesisk og japansk.

## Konfigurer offlinestemmen til andre sprog {#audio-offline-stimme}

1. Åbn {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Find en stemme på samme sprog som dine resultater, for eksempel »Joe« til engelsk.
3. Klik på {{Offline_Download}} og derefter på {{Offline_DownloadNow}}. StudyScope henter samtidig det program, der skal bruges.
4. Vælg offlinestemmen på fanen {{Tab_Audio}}.

![Download stemmer](offline-stimme.webp "Download stemmer")

En stemme fylder omkring 63 MB. Til en podcast kan du downloade en stemme mere, hvis der findes en til sproget. Så lyder de to personer forskelligt.

## Gem en lydfil {#audio-datei}

1. Vælg Gemini TTS. Er teksten på et andet sprog end dansk, kan du også vælge offlinestemmen.
2. Klik på {{Audio_GenerateFile}}, og bekræft.
3. Klik på {{Audio_ExportWav}} eller {{Audio_ExportMp3}}.

Til MP3 skal du bruge det gratis ekstraprogram [ffmpeg](#exporte-ffmpeg).

## Godt at vide {#audio-gut-zu-wissen}

- Afspilningen fortsætter, når du skifter fane. Du kan også sætte den på pause i statuslinjen.
- Hvis du har rettet teksten, skal du oprette lydfilen igen.
