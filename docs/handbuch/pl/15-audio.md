<!-- quelle: ccc9755dc9ce -->
# Audio: podsumowania do słuchania

Na podstawie twoich materiałów AI pisze tekst do czytania na głos, a jeśli chcesz – rozmowę dwóch osób. Twój komputer czyta to na głos.

![Rozmowa podcastowa na karcie Audio](audio.webp "Rozmowa podcastowa na karcie Audio")

## Tworzenie odcinka {#audio-erstellen}

1. Na pasku bocznym zaznacz dokumenty.
2. Otwórz kartę {{Tab_Audio}} i kliknij {{Audio_New}}.
3. Wybierz format i długość:
   - {{AudioFormat_Summary}}: jeden głos podsumowuje materiał.
   - {{AudioFormat_Podcast}}: dwa głosy rozmawiają ze sobą.
   - {{AudioFormat_Briefing}}: to, co najważniejsze, w skrócie.
4. Kliknij {{Audio_GenerateScript}}.
5. Kliknij ▶.

Jeśli jakieś zdanie ci się nie podoba, kliknij je dwukrotnie i zmień.

## Który głos czyta? {#audio-stimmen}

| Synteza mowy | Koszt | Internet | Plik audio |
|---|---|---|---|
| Głos systemowy | brak | nie, z wyjątkiem głosów z dopiskiem „online” | nie |
| Głos offline | brak | tylko do pobierania | tak |
| Google Gemini TTS | zależy od taryfy | tak, tekst trafia do Google | tak |

**Polecamy głos offline.** Brzmi dobrze, nic nie kosztuje, a tekst zostaje na twoim komputerze. Jest dostępny dla większości języków, ale nie dla duńskiego, chorwackiego, chińskiego i japońskiego.

## Konfiguracja głosu offline {#audio-offline-stimme}

1. Otwórz {{pfad:☰/Menu_Settings/Menu_SettingsSpeech}}.
2. Znajdź głos w swoim języku. Dla polskiego jest to na przykład „Gosia”.
3. Kliknij {{Offline_Download}}, a potem {{Offline_DownloadNow}}. StudyScope od razu pobierze też potrzebny program.
4. Na karcie {{Tab_Audio}} wybierz głos offline.

![Pobieranie głosów](offline-stimme.webp "Pobieranie głosów")

Jeden głos zajmuje około 63 MB. Do podcastu możesz pobrać drugi głos, jeśli jest dostępny dla twojego języka. Wtedy każda z dwóch osób brzmi inaczej.

## Zapisywanie pliku audio {#audio-datei}

1. Wybierz głos offline lub Gemini TTS.
2. Kliknij {{Audio_GenerateFile}} i potwierdź.
3. Kliknij {{Audio_ExportWav}} lub {{Audio_ExportMp3}}.

Do MP3 potrzebujesz bezpłatnego programu dodatkowego [ffmpeg](#exporte-ffmpeg).

## Warto wiedzieć {#audio-gut-zu-wissen}

- Odtwarzanie trwa dalej, gdy przejdziesz na inną kartę. Zatrzymasz je także na pasku stanu.
- Po zmianie tekstu trzeba wygenerować plik audio od nowa.
