<!-- quelle: ccc9755dc9ce -->
# Audio: shrnutí k poslechu

AI napíše z vašich podkladů text k předčítání, na přání jako rozhovor dvou osob. Váš počítač ho přečte nahlas.

![Podcastový rozhovor na kartě Audio](audio.webp "Podcastový rozhovor na kartě Audio")

## Vytvoření dílu {#audio-erstellen}

1. V bočním panelu zaškrtněte dokumenty.
2. Otevřete kartu {{Tab_Audio}} a klikněte na {{Audio_New}}.
3. Vyberte formát a délku:
   - {{AudioFormat_Summary}}: jeden hlas shrne látku.
   - {{AudioFormat_Podcast}}: dva hlasy si spolu povídají.
   - {{AudioFormat_Briefing}}: to nejdůležitější ve zkratce.
4. Klikněte na {{Audio_GenerateScript}}.
5. Klikněte na ▶.

Pokud se vám některá věta nelíbí, poklikejte na ni a změňte ji.

## Který hlas předčítá? {#audio-stimmen}

| Převod textu na řeč | Cena | Internet | Zvukový soubor |
|---|---|---|---|
| Systémový hlas | zdarma | ne, kromě hlasů s označením „online“ | ne |
| Offline hlas | zdarma | jen ke stažení | ano |
| Google Gemini TTS | podle tarifu | ano, text se posílá společnosti Google | ano |

**Doporučení: offline hlas.** Zní dobře, nic nestojí a váš text zůstane v počítači. K dispozici je pro většinu jazyků, ale ne pro dánštinu, chorvatštinu, čínštinu a japonštinu.

## Nastavení offline hlasu {#audio-offline-stimme}

1. Otevřete {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Najděte hlas ve svém jazyce. Pro češtinu je to například „Jirka“.
3. Klikněte na {{Offline_Download}} a potom na {{Offline_DownloadNow}}. Potřebný program stáhne StudyScope rovnou s ním.
4. Na kartě {{Tab_Audio}} vyberte offline hlas.

![Stažení hlasů](offline-stimme.webp "Stažení hlasů")

Jeden hlas zabere asi 63 MB místa na disku. Pro podcast si můžete stáhnout i druhý hlas, pokud pro váš jazyk existuje. Obě osoby pak budou znít odlišně.

## Uložení zvukového souboru {#audio-datei}

1. Vyberte offline hlas nebo Gemini TTS.
2. Klikněte na {{Audio_GenerateFile}} a potvrďte.
3. Klikněte na {{Audio_ExportWav}} nebo {{Audio_ExportMp3}}.

Pro MP3 potřebujete bezplatný doplňkový program [ffmpeg](#exporte-ffmpeg).

## Dobré vědět {#audio-gut-zu-wissen}

- Přehrávání pokračuje, i když přejdete na jinou kartu. Zastavit ho můžete i ve stavovém řádku.
- Když text změníte, musíte zvukový soubor vygenerovat znovu.
