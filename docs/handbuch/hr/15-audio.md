<!-- quelle: ccc9755dc9ce -->
# Audio: sažeci za slušanje

AI iz vaših materijala piše tekst za čitanje naglas, a ako želite, i kao razgovor dviju osoba. Vaše ga računalo čita naglas.

![Podcast razgovor na kartici za audio](audio.webp "Podcast razgovor na kartici za audio")

## Izrada epizode {#audio-erstellen}

1. U bočnoj traci označite dokumente.
2. Otvorite karticu {{Tab_Audio}} i kliknite na {{Audio_New}}.
3. Odaberite format i duljinu:
   - {{AudioFormat_Summary}}: jedan glas sažima gradivo.
   - {{AudioFormat_Podcast}}: dva glasa razgovaraju.
   - {{AudioFormat_Briefing}}: najvažnije ukratko.
4. Kliknite na {{Audio_GenerateScript}}.
5. Kliknite na ▶.

Ako vam se neka rečenica ne sviđa, dvaput kliknite na nju i promijenite je.

## Koji glas čita? {#audio-stimmen}

| Sinteza govora | Trošak | Internet | Audiodatoteka |
|---|---|---|---|
| Glas sustava | nema | ne, osim kod glasova s dodatkom „online“ | ne |
| Izvanmrežni glas (nije dostupan za hrvatski) | nema | samo za preuzimanje | da |
| Google Gemini TTS | ovisi o tarifi | da, tekst se šalje tvrtki Google | da |

**Preporuka za hrvatske tekstove: glas sustava.** Besplatan je i dobar kad samo želite slušati. Ako trebate audiodatoteku, odaberite Gemini TTS. I izvanmrežni je glas besplatan, a tekst pritom ostaje na računalu. Dostupan je za većinu jezika, ali ne za hrvatski, danski, kineski i japanski.

## Postavljanje izvanmrežnog glasa za druge jezike {#audio-offline-stimme}

1. Otvorite {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Potražite glas na jeziku svojih rezultata. Za engleski je to, na primjer, „Joe“.
3. Kliknite na {{Offline_Download}}, a zatim na {{Offline_DownloadNow}}. StudyScope pritom preuzima i potreban program.
4. Na kartici {{Tab_Audio}} odaberite izvanmrežni glas.

![Preuzimanje glasova](offline-stimme.webp "Preuzimanje glasova")

Jedan glas zauzima oko 63 MB prostora. Za podcast možete preuzeti i drugi glas ako postoji za taj jezik. Tada svaka osoba ima svoj glas.

## Spremanje audiodatoteke {#audio-datei}

1. Odaberite Gemini TTS. Ako tekst nije na hrvatskom, možete odabrati i izvanmrežni glas.
2. Kliknite na {{Audio_GenerateFile}} i potvrdite.
3. Kliknite na {{Audio_ExportWav}} ili {{Audio_ExportMp3}}.

Za MP3 vam je potreban besplatni dodatni program [ffmpeg](#exporte-ffmpeg).

## Dobro je znati {#audio-gut-zu-wissen}

- Reprodukcija se nastavlja i kad prijeđete na drugu karticu. Zaustaviti je možete i u traci stanja.
- Ako ste promijenili tekst, audiodatoteku morate generirati ponovno.
