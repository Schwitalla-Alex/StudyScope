<!-- quelle: 167116bc3c18 -->
# Installation på Linux

StudyScope kører på 64-bit-systemer (x86_64) med grafisk brugerflade. Du skal mindst have Ubuntu 24.04, Debian 13 eller Fedora 39. På ældre systemer som Ubuntu 22.04 eller Debian 12 starter StudyScope ikke.

## Installer {#linux-installieren}

1. Åbn downloadsiden for StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Download `StudyScope-linux-x64.tar.gz`.
3. Åbn en terminal i mappen med dine downloads.
4. Skriv disse tre linjer, en ad gangen:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Derefter åbner guiden. Klik dig gennem den med {{SetupStrings:Button_Next}}, og klik så på {{SetupStrings:Button_Install}}. Bagefter finder du StudyScope i programmenuen.

## Hvis der mangler noget {#linux-pakete}

Hvis der mangler en systempakke, viser scriptet den rigtige kommando, som regel `sudo apt install …`. Kør den, og start derefter `bash install.sh` igen.

- **Firkanter i stedet for symboler:** Installer en emoji-skrifttype, på Ubuntu med `sudo apt install fonts-noto-color-emoji`.
- **Arabisk, kinesisk eller japansk skrift mangler:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Det er anderledes på Linux {#linux-unterschiede}

- **Oplæsning:** Systemstemmen findes ofte ikke på Linux. Brug Gemini TTS til danske tekster. Til de fleste andre sprog kan du også bruge offlinestemmen.
- **Udskrivning:** Udskriv i stående format. I liggende format bliver siderne tomme.
- **Nøgler:** StudyScope beskytter dine API-nøgler med nøgleringen på din konto. Hvis den er låst, beder Linux om din adgangskode, så snart der er brug for en nøgle.
