<!-- quelle: ccc9755dc9ce -->
# Zvuk: zhrnutia na počúvanie

AI napíše z vašich podkladov text na čítanie nahlas, na želanie ako rozhovor dvoch osôb. Váš počítač ho prečíta.

![Podcastový rozhovor na karte Zvuk](audio.webp "Podcastový rozhovor na karte Zvuk")

## Vytvorenie príspevku {#audio-erstellen}

1. V bočnom paneli začiarknite dokumenty.
2. Otvorte kartu {{Tab_Audio}} a kliknite na {{Audio_New}}.
3. Vyberte formát a dĺžku:
   - {{AudioFormat_Summary}}: jeden hlas zhrnie učivo.
   - {{AudioFormat_Podcast}}: dva hlasy sa spolu rozprávajú.
   - {{AudioFormat_Briefing}}: to najdôležitejšie v skratke.
4. Kliknite na {{Audio_GenerateScript}}.
5. Kliknite na ▶.

Ak sa vám niektorá veta nepáči, dvakrát na ňu kliknite a zmeňte ju.

## Ktorý hlas číta? {#audio-stimmen}

| Hlasový výstup | Cena | Internet | Zvukový súbor |
|---|---|---|---|
| Systémový hlas | zadarmo | nie, okrem hlasov s označením „online“ | nie |
| Offline hlas | zadarmo | len na stiahnutie | áno |
| Google Gemini TTS | podľa tarify | áno, text sa posiela spoločnosti Google | áno |

**Odporúčanie: offline hlas.** Znie dobre, nič nestojí a váš text zostane v počítači. K dispozícii je pre väčšinu jazykov, ale nie pre dánčinu, chorvátčinu, čínštinu a japončinu.

## Nastavenie offline hlasu {#audio-offline-stimme}

1. Otvorte {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Nájdite hlas vo svojom jazyku. Pre slovenčinu je to napríklad „Lili“.
3. Kliknite na {{Offline_Download}} a potom na {{Offline_DownloadNow}}. Potrebný program stiahne StudyScope hneď s ním.
4. Na karte {{Tab_Audio}} vyberte offline hlas.

![Stiahnutie hlasov](offline-stimme.webp "Stiahnutie hlasov")

Jeden hlas zaberie asi 63 MB miesta na disku. Pre podcast si môžete stiahnuť aj druhý hlas, ak pre váš jazyk existuje. Obe osoby potom budú znieť odlišne.

## Uloženie zvukového súboru {#audio-datei}

1. Vyberte offline hlas alebo Gemini TTS.
2. Kliknite na {{Audio_GenerateFile}} a potvrďte.
3. Kliknite na {{Audio_ExportWav}} alebo {{Audio_ExportMp3}}.

Pre MP3 potrebujete bezplatný doplnkový program [ffmpeg](#exporte-ffmpeg).

## Dobré vedieť {#audio-gut-zu-wissen}

- Prehrávanie pokračuje, aj keď prejdete na inú kartu. Zastaviť ho môžete aj v stavovom riadku.
- Keď text zmeníte, musíte zvukový súbor vygenerovať znova.
