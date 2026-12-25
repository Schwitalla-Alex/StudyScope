<!-- quelle: ccc9755dc9ce -->
# Audio: summaries to listen to

The AI turns your documents into a text to be read aloud, if you like as a conversation between two people. Your computer reads it to you.

![A podcast conversation in the audio tab](audio.webp "A podcast conversation in the audio tab")

## Creating an audio piece {#audio-erstellen}

1. Tick the documents in the sidebar.
2. Open the {{Tab_Audio}} tab and click {{Audio_New}}.
3. Choose a format and the length:
   - {{AudioFormat_Summary}}: one voice sums up the material.
   - {{AudioFormat_Podcast}}: two voices talk to each other.
   - {{AudioFormat_Briefing}}: the essentials in brief.
4. Click {{Audio_GenerateScript}}.
5. Click ▶.

If you do not like a sentence, double-click it and change it.

## Which voice reads aloud? {#audio-stimmen}

| Speech output | Cost | Internet | Audio file |
|---|---|---|---|
| System voice | none | no, except for voices marked “online” | no |
| Offline voice | none | only for downloading | yes |
| Google Gemini TTS | depends on your plan | yes, the text goes to Google | yes |

**Recommended: the offline voice.** It sounds good, costs nothing, and your text stays on the computer. It is available for most languages, but not for Danish, Croatian, Chinese and Japanese.

## Setting up the offline voice {#audio-offline-stimme}

1. Open {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Find a voice in your language. For English, one example is “Joe”.
3. Click {{Offline_Download}} and then {{Offline_DownloadNow}}. StudyScope downloads the program it needs at the same time.
4. In the {{Tab_Audio}} tab, choose the offline voice.

![Downloading voices](offline-stimme.webp "Downloading voices")

A voice needs about 63 MB of disk space. For the podcast, you can download a second voice if there is one for your language. The two people then sound different.

## Saving an audio file {#audio-datei}

1. Choose the offline voice or Gemini TTS.
2. Click {{Audio_GenerateFile}} and confirm.
3. Click {{Audio_ExportWav}} or {{Audio_ExportMp3}}.

For MP3 you need the free extra program [ffmpeg](#exporte-ffmpeg).

## Good to know {#audio-gut-zu-wissen}

- Playback continues when you switch tabs. You can also stop it in the status bar.
- If you have changed the text, you need to create the audio file again.
