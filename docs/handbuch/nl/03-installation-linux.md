<!-- quelle: 167116bc3c18 -->
# Installeren op Linux

StudyScope werkt op 64-bits systemen (x86_64) met een grafische omgeving. Je hebt minstens Ubuntu 24.04, Debian 13 of Fedora 39 nodig. Op oudere systemen zoals Ubuntu 22.04 of Debian 12 start StudyScope niet.

## Installeren {#linux-installieren}

1. Open de downloadpagina van StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Download `StudyScope-linux-x64.tar.gz`.
3. Open een terminal in je downloadmap.
4. Voer deze drie regels een voor een in:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

De wizard gaat nu open. Loop er met {{SetupStrings:Button_Next}} doorheen en klik dan op {{SetupStrings:Button_Install}}. Daarna staat StudyScope in het toepassingsmenu.

## Als er iets ontbreekt {#linux-pakete}

Ontbreekt er een systeempakket, dan noemt het script de juiste opdracht, meestal `sudo apt install …`. Voer die uit en start daarna `bash install.sh` opnieuw.

- **Blokjes in plaats van symbolen:** Installeer een emoji-lettertype, op Ubuntu met `sudo apt install fonts-noto-color-emoji`.
- **Arabisch, Chinees of Japans schrift ontbreekt:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Dit is anders op Linux {#linux-unterschiede}

- **Voorlezen:** De systeemstem is er op Linux vaak niet. Gebruik dan de offline stem.
- **Printen:** Print staand. Liggend komen er lege pagina’s uit de printer.
- **Sleutels:** StudyScope beveiligt je API-sleutels met de sleutelbos van je account. Is die vergrendeld, dan vraagt Linux om je wachtwoord zodra er een sleutel nodig is.
