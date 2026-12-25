<!-- quelle: 167116bc3c18 -->
# Instalacja w systemie Linux

StudyScope działa w systemach 64-bitowych (x86_64) ze środowiskiem graficznym. Potrzebujesz co najmniej systemu Ubuntu 24.04, Debian 13 lub Fedora 39. W starszych systemach, takich jak Ubuntu 22.04 czy Debian 12, StudyScope się nie uruchomi.

## Instalacja {#linux-installieren}

1. Otwórz stronę pobierania StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Pobierz `StudyScope-linux-x64.tar.gz`.
3. Otwórz terminal w folderze z pobranymi plikami.
4. Wpisz po kolei te trzy wiersze:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Otworzy się kreator. Przejdź przez niego, klikając {{SetupStrings:Button_Next}}, a potem kliknij {{SetupStrings:Button_Install}}. Po instalacji znajdziesz StudyScope w menu aplikacji.

## Gdy czegoś brakuje {#linux-pakete}

Jeśli brakuje pakietu systemowego, skrypt poda odpowiednie polecenie, zwykle `sudo apt install …`. Wykonaj je, a potem jeszcze raz uruchom `bash install.sh`.

- **Kwadraciki zamiast symboli:** Zainstaluj czcionkę z emoji, w systemie Ubuntu poleceniem `sudo apt install fonts-noto-color-emoji`.
- **Brak pisma arabskiego, chińskiego lub japońskiego:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Co w systemie Linux działa inaczej {#linux-unterschiede}

- **Czytanie na głos:** W systemie Linux często nie ma głosu systemowego. Użyj głosu offline.
- **Drukowanie:** Drukuj w orientacji pionowej. W orientacji poziomej wychodzą puste strony.
- **Klucze:** StudyScope zabezpiecza twoje klucze API za pomocą zbioru kluczy twojego konta. Jeśli jest on zablokowany, Linux poprosi o hasło, gdy tylko klucz będzie potrzebny.
