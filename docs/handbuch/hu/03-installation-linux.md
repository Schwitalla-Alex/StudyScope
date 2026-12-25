<!-- quelle: 167116bc3c18 -->
# Telepítés Linux rendszeren

A StudyScope 64 bites (x86_64), grafikus felületű rendszereken fut. Legalább Ubuntu 24.04, Debian 13 vagy Fedora 39 szükséges. Régebbi rendszereken, például Ubuntu 22.04 vagy Debian 12 alatt a StudyScope nem indul el.

## Telepítés {#linux-installieren}

1. Nyissa meg a StudyScope letöltési oldalát: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Töltse le ezt a fájlt: `StudyScope-linux-x64.tar.gz`.
3. Nyisson meg egy terminált a letöltési mappában.
4. Írja be egymás után ezt a három sort:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

Ezután megnyílik a varázsló. Haladjon végig rajta a {{SetupStrings:Button_Next}} gombbal, majd kattintson a {{SetupStrings:Button_Install}} gombra. A StudyScope ezután megtalálható az alkalmazásmenüben.

## Ha valami hiányzik {#linux-pakete}

Ha hiányzik egy rendszercsomag, a szkript kiírja a megfelelő parancsot, amely többnyire ez: `sudo apt install …`. Futtassa a parancsot, majd indítsa el újra ezt: `bash install.sh`.

- **Szimbólumok helyett négyzetek látszanak:** Telepítsen egy emoji-betűkészletet. Ubuntu rendszeren a parancs: `sudo apt install fonts-noto-color-emoji`.
- **Hiányzik az arab, a kínai vagy a japán írás:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## Ami Linuxon más {#linux-unterschiede}

- **Felolvasás:** Linuxon gyakran nincs rendszerhang. Használja az offline hangot.
- **Nyomtatás:** Álló tájolással nyomtasson. Fekvő tájolással üres oldalak jönnek ki.
- **Kulcsok:** A StudyScope a fiókja kulcstartójával védi az API-kulcsait. Ha a kulcstartó zárolva van, a Linux a jelszavát kéri, amint szükség van egy kulcsra.
