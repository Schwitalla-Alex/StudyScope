<!-- quelle: 167116bc3c18 -->
# Instalarea în Linux

StudyScope funcționează pe sisteme pe 64 de biți (x86_64) cu interfață grafică. Aveți nevoie cel puțin de Ubuntu 24.04, Debian 13 sau Fedora 39. Pe sisteme mai vechi, precum Ubuntu 22.04 sau Debian 12, StudyScope nu pornește.

## Instalare {#linux-installieren}

1. Deschideți pagina de descărcare StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Descărcați `StudyScope-linux-x64.tar.gz`.
3. Deschideți un terminal în folderul cu descărcări.
4. Introduceți pe rând aceste trei linii:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Apoi se deschide expertul de instalare. Parcurgeți-l cu {{SetupStrings:Button_Next}}, apoi faceți clic pe {{SetupStrings:Button_Install}}. După aceea găsiți StudyScope în meniul de aplicații.

## Dacă lipsește ceva {#linux-pakete}

Dacă lipsește un pachet de sistem, scriptul vă indică comanda potrivită, de obicei `sudo apt install …`. Executați-o, apoi porniți din nou `bash install.sh`.

- **Pătrățele în loc de simboluri:** Instalați un font cu emoji, în Ubuntu cu `sudo apt install fonts-noto-color-emoji`.
- **Lipsesc caracterele arabe, chinezești sau japoneze:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Ce este diferit în Linux {#linux-unterschiede}

- **Citirea cu voce tare:** În Linux, vocea de sistem lipsește adesea. Folosiți vocea offline.
- **Imprimarea:** Imprimați în orientarea portret. În orientarea vedere ies pagini goale.
- **Cheile:** StudyScope vă păstrează cheile API în siguranță cu ajutorul inelului de chei al contului dvs. Dacă acesta este blocat, Linux vă cere parola atunci când este nevoie de o cheie.
