<!-- quelle: 2707596f495a -->
# Ažuriranje, uklanjanje i preseljenje

## Ažuriranje na novu verziju {#update-neue-version}

StudyScope se ne ažurira sam.

1. Otvorite {{pfad:☰/Menu_Help/Menu_About}} i provjerite koju verziju imate.
2. Preuzmite novu verziju sa stranice za preuzimanje: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Zatvorite StudyScope.
4. Pokrenite novu datoteku kao pri prvoj instalaciji. Prije toga ne morate ništa uklanjati.

Vaši profili, postavke i napredak u učenju ostaju sačuvani.

## Uklanjanje aplikacije StudyScope {#update-entfernen}

- **Windows:** Otvorite postavke sustava Windows, zatim „Aplikacije“ i „Instalirane aplikacije“. Pronađite StudyScope i odaberite „Deinstaliraj“.
- **Linux:** U izborniku aplikacija desnom tipkom miša kliknite na StudyScope i odaberite stavku za deinstalaciju.

Program pita treba li ukloniti i vaše podatke: {{SetupStrings:Uninstall_DeleteUserData}}. Bez kvačice ostaju sačuvani. S kvačicom se trajno brišu. Vaše vlastite datoteke PDF, TXT i CSV StudyScope ni u kojem slučaju ne dira.

## Gdje se nalaze vaši podaci {#update-speicherort}

| Sustav | Vaši podaci | Izvanmrežni glasovi |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

U sustavu Windows mapu sa svojim podacima otvorite ovako: pritisnite {{taste:Win+R}}, unesite `%APPDATA%\StudyScope` i pritisnite {{taste:Enter}}.

U toj su mapi profili, kartice za učenje, pitanja za kviz i svi ostali rezultati. Vaši dokumenti nisu ondje. StudyScope pamti samo gdje se nalaze.

## Sigurnosna kopija ili preseljenje na drugo računalo {#update-umzug}

1. Zatvorite StudyScope.
2. Kopirajte cijelu mapu „Vaši podaci“ iz gornje tablice, na primjer na USB memoriju.
3. Instalirajte StudyScope na novom računalu i ponovno ga zatvorite.
4. Ondje kopirajte mapu na isto mjesto.
5. Kopirajte i svoje dokumente. Ako se nakon toga nalaze u drugoj mapi, ponovno ih dodajte u StudyScope.
6. Koristite li izvanmrežni glas? Tada [ponovno preuzmite glasove](#audio-offline-stimme). Oni su u zasebnoj mapi i ne sele se zajedno s podacima.

::: hinweis
**API ključeve morate unijeti ponovno.** Vezani su uz vaš stari korisnički račun i ne mogu se pročitati na drugom računalu. To vas štiti ako netko kopira datoteke.
:::
