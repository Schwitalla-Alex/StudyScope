# Unter Linux installieren

StudyScope läuft auf 64-Bit-Systemen (x86_64) mit grafischer Oberfläche. Sie brauchen mindestens Ubuntu 24.04, Debian 13 oder Fedora 39. Auf älteren Systemen wie Ubuntu 22.04 oder Debian 12 startet StudyScope nicht.

## Installieren {#linux-installieren}

1. Öffnen Sie die Download-Seite von StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Laden Sie `StudyScope-linux-x64.tar.gz` herunter.
3. Öffnen Sie ein Terminal in Ihrem Download-Ordner.
4. Geben Sie diese drei Zeilen nacheinander ein:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Danach öffnet sich der Assistent. Klicken Sie sich mit {{SetupStrings:Button_Next}} hindurch und dann auf {{SetupStrings:Button_Install}}. StudyScope steht anschließend im Anwendungsmenü.

## Wenn etwas fehlt {#linux-pakete}

Fehlt ein Systempaket, nennt das Skript den passenden Befehl, meist `sudo apt install …`. Führen Sie ihn aus und starten Sie danach `bash install.sh` noch einmal.

- **Kästchen statt Symbole:** Installieren Sie eine Emoji-Schrift, unter Ubuntu mit `sudo apt install fonts-noto-color-emoji`.
- **Arabische, chinesische oder japanische Schrift fehlt:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Das ist unter Linux anders {#linux-unterschiede}

- **Vorlesen:** Die Systemstimme gibt es unter Linux oft nicht. Nehmen Sie die Offline-Stimme.
- **Drucken:** Drucken Sie im Hochformat. Im Querformat kommen leere Seiten heraus.
- **Schlüssel:** StudyScope sichert Ihre API-Schlüssel mit dem Schlüsselbund Ihres Kontos. Ist er gesperrt, fragt Linux nach Ihrem Passwort, sobald ein Schlüssel gebraucht wird.
