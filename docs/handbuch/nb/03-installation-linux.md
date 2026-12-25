<!-- quelle: 167116bc3c18 -->
# Installere på Linux

StudyScope fungerer på 64-bitssystemer (x86_64) med grafisk grensesnitt. Du trenger minst Ubuntu 24.04, Debian 13 eller Fedora 39. På eldre systemer som Ubuntu 22.04 eller Debian 12 starter ikke StudyScope.

## Installere {#linux-installieren}

1. Åpne nedlastingssiden for StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Last ned `StudyScope-linux-x64.tar.gz`.
3. Åpne en terminal i nedlastingsmappen din.
4. Skriv inn disse tre linjene, én om gangen:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Deretter åpnes veiviseren. Klikk deg gjennom den med {{SetupStrings:Button_Next}} og klikk så på {{SetupStrings:Button_Install}}. Etterpå finner du StudyScope i programmenyen.

## Hvis noe mangler {#linux-pakete}

Hvis en systempakke mangler, viser skriptet riktig kommando, som regel `sudo apt install …`. Kjør den og start deretter `bash install.sh` en gang til.

- **Firkanter i stedet for symboler:** Installer en emoji-skrift, på Ubuntu med `sudo apt install fonts-noto-color-emoji`.
- **Arabisk, kinesisk eller japansk skrift mangler:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Dette er annerledes på Linux {#linux-unterschiede}

- **Opplesing:** Systemstemmen finnes ofte ikke på Linux. Bruk offlinestemmen.
- **Utskrift:** Skriv ut i stående format. I liggende format blir sidene tomme.
- **Nøkler:** StudyScope beskytter API-nøklene dine med nøkkelringen på kontoen din. Hvis den er låst, spør Linux om passordet ditt så snart en nøkkel trengs.
