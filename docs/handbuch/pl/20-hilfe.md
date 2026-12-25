<!-- quelle: b550db719a16 -->
# Rozwiązywanie problemów, prywatność i inne

## Gdy coś nie działa {#hilfe-probleme}

| Problem | Rozwiązanie |
|---|---|
| Odpowiedzi nie pasują albo wyglądają jak przykłady. | Czy na pasku stanu widać {{Provider_FakeAi}}? Jeśli tak, [skonfiguruj AI](#ki-einrichten). |
| AI nie znajduje niczego w moich materiałach. | Czy zaznaczony jest właściwy dokument? Czy PDF zawiera [prawdziwy tekst](#dokumente-hinzufuegen)? |
| Nie znaleziono programu Ollama. | Czy Ollama działa? Uruchom ten program i jeszcze raz kliknij {{Settings_FindModels}}. |
| Klucz API jest odrzucany. | Skopiuj go od dostawcy jeszcze raz, bez spacji przed kluczem i po nim. |
| Po przenosinach nie ma klucza. | To celowe. [Wpisz go od nowa.](#update-umzug) |
| Wszystko trwa bardzo długo. | Zaznacz mniej dokumentów albo użyj mniejszego modelu. |
| Odpowiedź AI jest niepełna. | Spróbuj jeszcze raz. Jeśli to nie pomoże, zaznacz mniej dokumentów albo użyj większego modelu. |
| ▶ jest szary. | Najedź na niego myszą. Zobaczysz powód. |
| MP3 lub MP4 nie działa. | Zainstaluj [ffmpeg](#exporte-ffmpeg). |
| Brakuje karty. | Kliknij {{Tabs_More}} albo poszerz okno. |

## Co się dzieje z twoimi danymi {#hilfe-datenschutz}

StudyScope nie ma własnego serwera ani kont użytkowników. Wszystko jest na twoim komputerze. Dane opuszczają go tylko wtedy, gdy skonfigurujesz jedną z tych usług i z niej korzystasz:

| Usługa | Co otrzymuje |
|---|---|
| AI w internecie | twoje pytania i pasujące fragmenty zaznaczonych dokumentów |
| Gemini TTS | tekst, który ma zostać odczytany |
| Wyszukiwanie w sieci | tylko to, co samodzielnie wpiszesz jako pytanie lub tekst wyszukiwania |

Podczas pobierania głosu offline ściągane są tylko pliki, żadne teksty nie są wysyłane. Z AI na własnym komputerze i głosem offline wszystko zostaje u ciebie.

## Zgłaszanie błędów {#hilfe-melden}

- **Tłumaczenie brzmi źle:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Coś nie działa:** Opisz problem [w serwisie GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). Potrzebujesz tam bezpłatnego konta. To, co napiszesz, może przeczytać każdy. Możesz też wysłać e-mail, zobacz [Kontakt](#hilfe-kontakt).

Podaj też swoją wersję. Znajdziesz ją w {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Nie wysyłaj kluczy API ani danych osobowych** – ani w serwisie GitHub, ani e-mailem. Zwróć na to uwagę także przy zrzutach ekranu.
:::

## Kontakt {#hilfe-kontakt}

- **E-mail:** `info.schwitalla@gmail.com`
- **Strona internetowa:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Wsparcie StudyScope {#hilfe-unterstuetzen}

StudyScope jest bezpłatny i ma otwarty kod źródłowy, bez reklam i bez abonamentu. Jeśli ci pomaga, możesz dobrowolnie wesprzeć jego rozwój darowizną: {{pfad:☰/Menu_Help/Menu_Support}}. Bez darowizny również masz dostęp do wszystkich funkcji.
