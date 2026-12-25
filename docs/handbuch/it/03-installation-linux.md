<!-- quelle: 167116bc3c18 -->
# Installare su Linux

StudyScope funziona su sistemi a 64 bit (x86_64) con interfaccia grafica. Ti serve almeno Ubuntu 24.04, Debian 13 o Fedora 39. Su sistemi più vecchi, come Ubuntu 22.04 o Debian 12, StudyScope non si avvia.

## Installare {#linux-installieren}

1. Apri la pagina di download di StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Scarica `StudyScope-linux-x64.tar.gz`.
3. Apri un terminale nella cartella dei download.
4. Scrivi queste tre righe una dopo l’altra:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Si apre la procedura guidata. Prosegui con {{SetupStrings:Button_Next}} e poi fai clic su {{SetupStrings:Button_Install}}. Al termine trovi StudyScope nel menu delle applicazioni.

## Se manca qualcosa {#linux-pakete}

Se manca un pacchetto di sistema, lo script indica il comando giusto, di solito `sudo apt install …`. Eseguilo e poi avvia di nuovo `bash install.sh`.

- **Quadratini al posto dei simboli:** installa un font per le emoji, su Ubuntu con `sudo apt install fonts-noto-color-emoji`.
- **I caratteri arabi, cinesi o giapponesi non si vedono:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Che cosa cambia su Linux {#linux-unterschiede}

- **Lettura ad alta voce:** su Linux la voce di sistema spesso non c’è. Usa la voce offline.
- **Stampa:** stampa in verticale. In orizzontale escono pagine vuote.
- **Chiavi:** StudyScope protegge le tue chiavi API con il portachiavi del tuo account. Se è bloccato, Linux ti chiede la password appena serve una chiave.
