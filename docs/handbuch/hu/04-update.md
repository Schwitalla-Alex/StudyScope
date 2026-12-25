<!-- quelle: 2707596f495a -->
# Frissítés, eltávolítás, költözés

## Frissítés új verzióra {#update-neue-version}

A StudyScope nem frissül magától.

1. A {{pfad:☰/Menu_Help/Menu_About}} menüpontban nézze meg, melyik verziót használja.
2. Töltse le az új verziót a letöltési oldalról: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Zárja be a StudyScope alkalmazást.
4. Indítsa el az új fájlt ugyanúgy, mint az első telepítéskor. Előtte semmit sem kell eltávolítania.

A profiljai, a beállításai és a tanulási előrehaladása megmaradnak.

## A StudyScope eltávolítása {#update-entfernen}

- **Windows:** Nyissa meg a Windows beállításait, majd az „Alkalmazások” és a „Telepített alkalmazások” részt. Keresse meg a StudyScope alkalmazást, és válassza az „Eltávolítás” lehetőséget.
- **Linux:** Kattintson az alkalmazásmenüben a jobb gombbal a StudyScope ikonjára, és válassza az eltávolításra szolgáló menüpontot.

A program megkérdezi, hogy az adatait is törölje-e: {{SetupStrings:Uninstall_DeleteUserData}}. Ha nem jelöli be, az adatok megmaradnak. Ha bejelöli, végleg törlődnek. A saját PDF-, TXT- és CSV-fájljaihoz a StudyScope semmiképpen sem nyúl hozzá.

## Hol találhatók az adatai? {#update-speicherort}

| Rendszer | Az Ön adatai | Offline hangok |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Windows rendszeren így nyithatja meg az adatait tartalmazó mappát: nyomja meg a {{taste:Win+R}} billentyűkombinációt, írja be ezt: `%APPDATA%\StudyScope`, majd nyomja meg az {{taste:Enter}} billentyűt.

Ebben a mappában vannak a profilok, a tanulókártyák, a kvízkérdések és az összes többi eredmény. A dokumentumai nem itt találhatók. A StudyScope csak azt jegyzi meg, hol vannak.

## Biztonsági mentés vagy költözés másik számítógépre {#update-umzug}

1. Zárja be a StudyScope alkalmazást.
2. Másolja át a fenti táblázatban „Az Ön adatai” alatt szereplő teljes mappát, például egy pendrive-ra.
3. Telepítse a StudyScope alkalmazást az új számítógépre, majd zárja be.
4. Másolja a mappát ott ugyanarra a helyre.
5. Másolja át a dokumentumait is. Ha ezután másik mappában vannak, adja hozzá őket újra a StudyScope alkalmazáshoz.
6. Offline hangot használ? Akkor [töltse le újra a hangokat](#audio-offline-stimme). Ezek külön mappában vannak, és nem költöznek át a többi adattal.

::: hinweis
**Az API-kulcsokat újra meg kell adnia.** Ezek a régi felhasználói fiókjához vannak kötve, és másik számítógépen nem olvashatók. Ez védi Önt, ha valaki lemásolja a fájlokat.
:::
