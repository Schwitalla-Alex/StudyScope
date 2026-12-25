<!-- quelle: ccc9755dc9ce -->
# Hang: összefoglalók meghallgatásra

Az MI felolvasásra szánt szöveget ír a tananyagából, kívánságra két ember beszélgetéseként. A számítógépe felolvassa.

![Podcastbeszélgetés a Hang lapon](audio.webp "Podcastbeszélgetés a Hang lapon")

## Epizód létrehozása {#audio-erstellen}

1. Jelölje be az oldalsávon a dokumentumokat.
2. Nyissa meg a {{Tab_Audio}} lapot, és kattintson az {{Audio_New}} gombra.
3. Válasszon formátumot és hosszúságot:
   - {{AudioFormat_Summary}}: egy hang foglalja össze az anyagot.
   - {{AudioFormat_Podcast}}: két hang beszélget egymással.
   - {{AudioFormat_Briefing}}: a legfontosabbak röviden.
4. Kattintson a {{Audio_GenerateScript}} gombra.
5. Kattintson a ▶ gombra.

Ha egy mondat nem tetszik, kattintson rá duplán, és módosítsa.

## Melyik hang olvassa fel? {#audio-stimmen}

| Felolvasás | Költség | Internet | Hangfájl |
|---|---|---|---|
| Rendszerhang | nincs | nem kell, kivéve az „online” jelzésű hangokat | nem |
| Offline hang | nincs | csak a letöltéshez | igen |
| Google Gemini TTS | díjszabás szerint | igen, a szöveg a Google-hoz kerül | igen |

**Ajánlásunk: az offline hang.** Jól szól, nem kerül semmibe, és a szövege a számítógépen marad. A legtöbb nyelvhez elérhető, de dánhoz, horváthoz, kínaihoz és japánhoz nem.

## Az offline hang beállítása {#audio-offline-stimme}

1. Nyissa meg a {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}} menüpontot.
2. Keressen egy hangot a saját nyelvén. Magyarul ilyen például „Anna”.
3. Kattintson a {{Offline_Download}}, majd a {{Offline_DownloadNow}} gombra. A StudyScope a szükséges programot is letölti vele együtt.
4. Válassza ki az offline hangot a {{Tab_Audio}} lapon.

![Hangok letöltése](offline-stimme.webp "Hangok letöltése")

Egy hang körülbelül 63 MB tárhelyet foglal. A podcasthoz letölthet egy második hangot is, ha a nyelvéhez van ilyen. Így a két beszélő hangja különbözni fog.

## Hangfájl mentése {#audio-datei}

1. Válassza az offline hangot vagy a Gemini TTS szolgáltatást.
2. Kattintson a {{Audio_GenerateFile}} gombra, és erősítse meg a műveletet.
3. Kattintson a {{Audio_ExportWav}} vagy az {{Audio_ExportMp3}} gombra.

Az MP3-fájlhoz egy ingyenes kiegészítő program kell: [ffmpeg](#exporte-ffmpeg).

## Jó tudni {#audio-gut-zu-wissen}

- A lejátszás akkor is folytatódik, ha másik lapra vált. Az állapotsorban is leállíthatja.
- Ha módosította a szöveget, újra létre kell hoznia a hangfájlt.
