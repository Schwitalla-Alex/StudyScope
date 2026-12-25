<!-- quelle: 167116bc3c18 -->
# Asennus Linuxiin

StudyScope toimii 64-bittisissä järjestelmissä (x86_64), joissa on graafinen käyttöliittymä. Tarvitset vähintään version Ubuntu 24.04, Debian 13 tai Fedora 39. Vanhemmissa järjestelmissä, kuten Ubuntu 22.04 tai Debian 12, StudyScope ei käynnisty.

## Asenna {#linux-installieren}

1. Avaa StudyScope-sovelluksen lataussivu: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Lataa `StudyScope-linux-x64.tar.gz`.
3. Avaa pääte latauskansiossasi.
4. Kirjoita nämä kolme riviä yksi kerrallaan:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Sen jälkeen ohjattu asennus avautuu. Etene napsauttamalla {{SetupStrings:Button_Next}} ja napsauta sitten {{SetupStrings:Button_Install}}. Asennuksen jälkeen StudyScope löytyy sovellusvalikosta.

## Jos jotain puuttuu {#linux-pakete}

Jos jokin järjestelmän paketti puuttuu, komentosarja kertoo tarvittavan komennon. Yleensä se on `sudo apt install …`. Suorita komento ja käynnistä sitten `bash install.sh` uudelleen.

- **Symbolien tilalla on ruutuja:** Asenna emojifontti. Ubuntussa komento on `sudo apt install fonts-noto-color-emoji`.
- **Arabialainen, kiinalainen tai japanilainen kirjoitus ei näy:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Mikä Linuxissa on toisin {#linux-unterschiede}

- **Ääneenluku:** Järjestelmän ääntä ei Linuxissa usein ole. Käytä offline-ääntä.
- **Tulostus:** Tulosta pystysuunnassa. Vaakasuunnassa sivut tulostuvat tyhjinä.
- **Avaimet:** StudyScope suojaa API-avaimesi käyttäjätilisi avainnipulla. Jos avainnippu on lukittu, Linux kysyy salasanaasi, kun avainta tarvitaan.
