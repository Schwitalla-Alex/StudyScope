<!-- quelle: 2707596f495a -->
# Posodobitev, odstranitev in selitev

## Posodobitev na novo različico {#update-neue-version}

StudyScope se ne posodablja sam.

1. Odprite {{pfad:☰/Menu_Help/Menu_About}} in preverite, katero različico imate.
2. Novo različico prenesite s strani za prenos: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Zaprite StudyScope.
4. Zaženite novo datoteko tako kot pri prvi namestitvi. Prej vam ni treba ničesar odstraniti.

Vaši profili, nastavitve in napredek učenja se ohranijo.

## Odstranitev aplikacije StudyScope {#update-entfernen}

- **Windows:** Odprite nastavitve sistema Windows, nato „Aplikacije“ in „Nameščene aplikacije“. Poiščite StudyScope in izberite „Odstrani“.
- **Linux:** V meniju aplikacij z desno tipko miške kliknite StudyScope in izberite ukaz za odstranitev.

Program vpraša, ali naj odstrani tudi vaše podatke: {{SetupStrings:Uninstall_DeleteUserData}}. Brez kljukice se ohranijo. S kljukico so trajno izbrisani. Vaših lastnih datotek PDF, TXT in CSV se StudyScope v nobenem primeru ne dotakne.

## Kje so vaši podatki {#update-speicherort}

| Sistem | Vaši podatki | Glasovi brez povezave |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

V sistemu Windows mapo s svojimi podatki odprete tako: pritisnite {{taste:Win+R}}, vnesite `%APPDATA%\StudyScope` in pritisnite {{taste:Enter}}.

V tej mapi so profili, učne kartice, vprašanja za kviz in vsi drugi rezultati. Vaših dokumentov tam ni. StudyScope si zapomni samo, kje so.

## Varnostna kopija ali selitev v drug računalnik {#update-umzug}

1. Zaprite StudyScope.
2. Kopirajte celotno mapo „Vaši podatki“ iz zgornje tabele, na primer na ključek USB.
3. V novem računalniku namestite StudyScope in ga spet zaprite.
4. Mapo tam kopirajte na isto mesto.
5. Kopirajte tudi svoje dokumente. Če so potem v drugi mapi, jih v aplikacijo StudyScope dodajte znova.
6. Ali uporabljate glas brez povezave? Potem [glasove znova prenesite](#audio-offline-stimme). Shranjeni so v posebni mapi in se ne preselijo skupaj s podatki.

::: hinweis
**Ključe API morate vnesti znova.** Vezani so na vaš stari uporabniški račun in jih v drugem računalniku ni mogoče prebrati. To vas varuje, če kdo kopira datoteke.
:::
