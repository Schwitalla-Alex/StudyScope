<!-- quelle: ccc9755dc9ce -->
# Audio: rezumate de ascultat

IA scrie din materialele dvs. un text pentru citit cu voce tare, la cerere sub formă de conversație între două persoane. Computerul îl citește cu voce tare.

![O conversație podcast în fila audio](audio.webp "O conversație podcast în fila audio")

## Generarea unui episod {#audio-erstellen}

1. Bifați documentele în bara laterală.
2. Deschideți fila {{Tab_Audio}} și faceți clic pe {{Audio_New}}.
3. Alegeți un format și durata:
   - {{AudioFormat_Summary}}: o voce rezumă materia.
   - {{AudioFormat_Podcast}}: două voci stau de vorbă.
   - {{AudioFormat_Briefing}}: esențialul pe scurt.
4. Faceți clic pe {{Audio_GenerateScript}}.
5. Faceți clic pe ▶.

Dacă nu vă place o propoziție, faceți dublu clic pe ea și modificați-o.

## Ce voce citește? {#audio-stimmen}

| Sinteză vocală | Costuri | Internet | Fișier audio |
|---|---|---|---|
| Voce de sistem | niciun cost | nu, cu excepția vocilor cu mențiunea „online” | nu |
| Voce offline | niciun cost | doar pentru descărcare | da |
| Google Gemini TTS | în funcție de tarif | da, textul ajunge la Google | da |

**Recomandare: vocea offline.** Sună bine, nu costă nimic, iar textul rămâne pe computerul dvs. Există pentru majoritatea limbilor, dar nu pentru daneză, croată, chineză și japoneză.

## Configurarea vocii offline {#audio-offline-stimme}

1. Deschideți {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Căutați o voce în limba dvs. Pentru română, aceasta este „Mihai”.
3. Faceți clic pe {{Offline_Download}}, apoi pe {{Offline_DownloadNow}}. StudyScope descarcă odată cu vocea și programul necesar.
4. În fila {{Tab_Audio}}, alegeți vocea offline.

![Descărcarea vocilor](offline-stimme.webp "Descărcarea vocilor")

O voce ocupă în jur de 63 MB. Pentru podcast puteți descărca și o a doua voce, dacă există una pentru limba dvs. Atunci cele două persoane au voci diferite.

## Salvarea unui fișier audio {#audio-datei}

1. Alegeți vocea offline sau Gemini TTS.
2. Faceți clic pe {{Audio_GenerateFile}} și confirmați.
3. Faceți clic pe {{Audio_ExportWav}} sau {{Audio_ExportMp3}}.

Pentru MP3 aveți nevoie de programul suplimentar gratuit [ffmpeg](#exporte-ffmpeg).

## Bine de știut {#audio-gut-zu-wissen}

- Redarea continuă și dacă treceți la altă filă. O puteți opri și din bara de stare.
- Dacă ați modificat textul, trebuie să generați din nou fișierul audio.
