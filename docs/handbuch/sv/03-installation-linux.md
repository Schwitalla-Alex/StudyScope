<!-- quelle: 167116bc3c18 -->
# Installera på Linux

StudyScope fungerar på 64-bitarssystem (x86_64) med grafiskt gränssnitt. Du behöver minst Ubuntu 24.04, Debian 13 eller Fedora 39. På äldre system som Ubuntu 22.04 eller Debian 12 startar StudyScope inte.

## Installera {#linux-installieren}

1. Öppna StudyScopes nedladdningssida: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Ladda ned `StudyScope-linux-x64.tar.gz`.
3. Öppna en terminal i mappen med dina nedladdade filer.
4. Skriv in de här tre raderna, en i taget:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Sedan öppnas guiden. Klicka dig igenom den med {{SetupStrings:Button_Next}} och klicka sedan på {{SetupStrings:Button_Install}}. Därefter finns StudyScope i programmenyn.

## Om något saknas {#linux-pakete}

Om ett systempaket saknas visar skriptet rätt kommando, oftast `sudo apt install …`. Kör det och starta sedan `bash install.sh` en gång till.

- **Rutor i stället för symboler:** Installera ett emojitypsnitt, på Ubuntu med `sudo apt install fonts-noto-color-emoji`.
- **Arabisk, kinesisk eller japansk skrift saknas:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Det här är annorlunda på Linux {#linux-unterschiede}

- **Uppläsning:** Systemrösten finns ofta inte på Linux. Använd offlinerösten.
- **Utskrift:** Skriv ut i stående format. I liggande format blir sidorna tomma.
- **Nycklar:** StudyScope skyddar dina API-nycklar med nyckelringen i ditt konto. Om den är låst frågar Linux efter ditt lösenord så snart en nyckel behövs.
