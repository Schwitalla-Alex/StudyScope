<!-- quelle: 167116bc3c18 -->
# Namestitev v sistemu Linux

StudyScope deluje v 64-bitnih sistemih (x86_64) z grafičnim vmesnikom. Potrebujete vsaj Ubuntu 24.04, Debian 13 ali Fedora 39. V starejših sistemih, kot sta Ubuntu 22.04 ali Debian 12, se StudyScope ne zažene.

## Namestitev {#linux-installieren}

1. Odprite stran za prenos aplikacije StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Prenesite `StudyScope-linux-x64.tar.gz`.
3. V mapi s prenosi odprite terminal.
4. Drugo za drugo vnesite te tri vrstice:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Nato se odpre čarovnik. S klikom na {{SetupStrings:Button_Next}} se pomaknite skozenj in nato kliknite {{SetupStrings:Button_Install}}. StudyScope je potem na voljo v meniju aplikacij.

## Če kaj manjka {#linux-pakete}

Če manjka sistemski paket, skript navede ustrezen ukaz, večinoma `sudo apt install …`. Zaženite ga in nato še enkrat zaženite `bash install.sh`.

- **Kvadratki namesto simbolov:** Namestite pisavo z emodžiji, v sistemu Ubuntu z ukazom `sudo apt install fonts-noto-color-emoji`.
- **Manjka arabska, kitajska ali japonska pisava:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Kaj je v sistemu Linux drugače {#linux-unterschiede}

- **Branje na glas:** Sistemskega glasu v sistemu Linux pogosto ni. Uporabite glas brez povezave.
- **Tiskanje:** Tiskajte pokončno. Pri ležeči usmerjenosti se natisnejo prazne strani.
- **Ključi:** StudyScope vaše ključe API zavaruje z zbirko ključev vašega računa. Če je zaklenjena, Linux vpraša za geslo, takoj ko je potreben kakšen ključ.
