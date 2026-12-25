<!-- quelle: ccc9755dc9ce -->
# Zvok: povzetki za poslušanje

UI iz vaših gradiv napiše besedilo za branje na glas, po želji kot pogovor med dvema osebama. Vaš računalnik ga prebere.

![Pogovor za podcast na zavihku za zvok](audio.webp "Pogovor za podcast na zavihku za zvok")

## Ustvarjanje prispevka {#audio-erstellen}

1. V stranski vrstici označite dokumente.
2. Odprite zavihek {{Tab_Audio}} in kliknite {{Audio_New}}.
3. Izberite obliko in dolžino:
   - {{AudioFormat_Summary}}: en glas povzame snov.
   - {{AudioFormat_Podcast}}: dva glasova se pogovarjata.
   - {{AudioFormat_Briefing}}: najpomembnejše na kratko.
4. Kliknite {{Audio_GenerateScript}}.
5. Kliknite ▶.

Če vam kakšen stavek ni všeč, ga dvokliknite in spremenite.

## Kateri glas bere? {#audio-stimmen}

| Branje besedila | Stroški | Internet | Zvočna datoteka |
|---|---|---|---|
| Sistemski glas | brez | ne, razen pri glasovih z dodatkom „online“ | ne |
| Glas brez povezave | brez | samo za prenos | da |
| Google Gemini TTS | odvisno od paketa | da, besedilo se pošlje podjetju Google | da |

**Priporočilo: glas brez povezave.** Zveni dobro, nič ne stane, vaše besedilo pa ostane v računalniku. Na voljo je za večino jezikov, ne pa za danščino, hrvaščino, kitajščino in japonščino.

## Nastavitev glasu brez povezave {#audio-offline-stimme}

1. Odprite {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Poiščite glas v svojem jeziku. Za slovenščino je to na primer „Artur“.
3. Kliknite {{Offline_Download}} in nato {{Offline_DownloadNow}}. StudyScope hkrati prenese tudi potrebni program.
4. Na zavihku {{Tab_Audio}} izberite glas brez povezave.

![Prenos glasov](offline-stimme.webp "Prenos glasov")

En glas zasede približno 63 MB prostora. Za podcast lahko prenesete še drugi glas, če je za vaš jezik na voljo. Potem osebi zvenita različno.

## Shranjevanje zvočne datoteke {#audio-datei}

1. Izberite glas brez povezave ali Gemini TTS.
2. Kliknite {{Audio_GenerateFile}} in potrdite.
3. Kliknite {{Audio_ExportWav}} ali {{Audio_ExportMp3}}.

Za MP3 potrebujete brezplačni dodatni program [ffmpeg](#exporte-ffmpeg).

## Dobro je vedeti {#audio-gut-zu-wissen}

- Predvajanje se nadaljuje, tudi ko odprete drug zavihek. Ustavite ga lahko tudi v vrstici stanja.
- Če spremenite besedilo, morate zvočno datoteko ustvariti znova.
