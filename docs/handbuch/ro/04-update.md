<!-- quelle: 2707596f495a -->
# Actualizare, eliminare, mutare

## Trecerea la o versiune nouă {#update-neue-version}

StudyScope nu se actualizează singur.

1. Vedeți în {{pfad:☰/Menu_Help/Menu_About}} ce versiune aveți.
2. Descărcați versiunea nouă de pe pagina de descărcare: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Închideți StudyScope.
4. Porniți fișierul nou la fel ca la prima instalare. Nu trebuie să eliminați nimic înainte.

Profilurile, setările și progresul dvs. la învățare se păstrează.

## Eliminarea StudyScope {#update-entfernen}

- **Windows:** Deschideți setările Windows, apoi „Aplicații” și „Aplicații instalate”. Căutați StudyScope și alegeți „Dezinstalare”.
- **Linux:** În meniul de aplicații, faceți clic dreapta pe StudyScope și alegeți opțiunea de dezinstalare.

Programul vă întreabă dacă vreți să ștergeți și datele: {{SetupStrings:Uninstall_DeleteUserData}}. Fără bifă, ele se păstrează. Cu bifă, ele sunt șterse definitiv. StudyScope nu se atinge în niciun caz de propriile dvs. fișiere PDF, TXT și CSV.

## Unde se află datele dvs. {#update-speicherort}

| Sistem | Datele dvs. | Voci offline |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

În Windows deschideți folderul cu datele dvs. astfel: apăsați {{taste:Win+R}}, scrieți `%APPDATA%\StudyScope`, apăsați {{taste:Enter}}.

În acest folder se află profilurile, cartonașele, întrebările de quiz și toate celelalte rezultate. Documentele dvs. nu sunt acolo. StudyScope reține doar unde se găsesc.

## Copie de siguranță sau mutare pe alt computer {#update-umzug}

1. Închideți StudyScope.
2. Copiați tot folderul din coloana „Datele dvs.” a tabelului de mai sus, de exemplu pe un stick USB.
3. Instalați StudyScope pe computerul nou și închideți-l din nou.
4. Copiați acolo folderul în același loc.
5. Copiați și documentele dvs. Dacă ajung în alt folder, adăugați-le din nou în StudyScope.
6. Folosiți vocea offline? Atunci [descărcați din nou vocile](#audio-offline-stimme). Ele se află într-un folder separat și nu se mută împreună cu restul.

::: hinweis
**Cheile API trebuie introduse din nou.** Ele sunt legate de vechiul dvs. cont de utilizator și nu pot fi citite pe alt computer. Asta vă protejează dacă cineva copiază fișierele.
:::
