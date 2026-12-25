<!-- quelle: 167116bc3c18 -->
# Instalacija u sustavu Linux

StudyScope radi na 64-bitnim sustavima (x86_64) s grafičkim sučeljem. Potreban vam je barem Ubuntu 24.04, Debian 13 ili Fedora 39. Na starijim sustavima, kao što su Ubuntu 22.04 ili Debian 12, StudyScope se ne pokreće.

## Instalacija {#linux-installieren}

1. Otvorite stranicu za preuzimanje aplikacije StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Preuzmite `StudyScope-linux-x64.tar.gz`.
3. Otvorite terminal u mapi s preuzimanjima.
4. Unesite ova tri retka jedan za drugim:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Zatim se otvara čarobnjak. Prođite kroz njega klikom na {{SetupStrings:Button_Next}}, a zatim kliknite na {{SetupStrings:Button_Install}}. Nakon toga StudyScope ćete pronaći u izborniku aplikacija.

## Ako nešto nedostaje {#linux-pakete}

Ako nedostaje neki paket sustava, skripta će navesti odgovarajuću naredbu, najčešće `sudo apt install …`. Izvršite je i zatim ponovno pokrenite `bash install.sh`.

- **Kvadratići umjesto simbola:** Instalirajte font s emojijima, u sustavu Ubuntu naredbom `sudo apt install fonts-noto-color-emoji`.
- **Nedostaje arapsko, kinesko ili japansko pismo:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Što je drukčije u sustavu Linux {#linux-unterschiede}

- **Čitanje naglas:** Glas sustava ondje često nije dostupan. Za hrvatske tekstove koristite Gemini TTS. Za većinu drugih jezika možete koristiti i izvanmrežni glas.
- **Ispis:** Ispisujte u uspravnom formatu. U položenom formatu izlaze prazne stranice.
- **Ključevi:** StudyScope štiti vaše API ključeve pomoću privjeska ključeva vašeg računa. Ako je zaključan, Linux će zatražiti lozinku čim neki ključ bude potreban.
