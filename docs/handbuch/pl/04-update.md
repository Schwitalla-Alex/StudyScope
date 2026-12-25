<!-- quelle: 2707596f495a -->
# Aktualizacja, odinstalowanie, przenosiny

## Aktualizacja do nowej wersji {#update-neue-version}

StudyScope nie aktualizuje się samodzielnie.

1. Otwórz {{pfad:☰/Menu_Help/Menu_About}} i sprawdź, którą wersję masz.
2. Pobierz nową wersję ze strony pobierania: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Zamknij StudyScope.
4. Uruchom nowy plik tak jak przy pierwszej instalacji. Nie musisz wcześniej niczego usuwać.

Twoje profile, ustawienia i postępy nauki zostaną zachowane.

## Odinstalowanie StudyScope {#update-entfernen}

- **Windows:** Otwórz ustawienia systemu Windows, a potem „Aplikacje” i „Zainstalowane aplikacje”. Znajdź StudyScope i wybierz „Odinstaluj”.
- **Linux:** W menu aplikacji kliknij StudyScope prawym przyciskiem myszy i wybierz polecenie odinstalowania.

Program zapyta, czy usunąć także twoje dane: {{SetupStrings:Uninstall_DeleteUserData}}. Bez zaznaczenia tej opcji dane zostaną zachowane. Po jej zaznaczeniu zostaną trwale usunięte. Twoich własnych plików PDF, TXT i CSV StudyScope nigdy nie rusza.

## Gdzie są twoje dane {#update-speicherort}

| System | Twoje dane | Głosy offline |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

W systemie Windows folder z danymi otworzysz tak: naciśnij {{taste:Win+R}}, wpisz `%APPDATA%\StudyScope` i naciśnij {{taste:Enter}}.

W tym folderze są profile, fiszki, pytania do quizów i wszystkie inne wyniki. Nie ma tam twoich dokumentów. StudyScope zapamiętuje tylko, gdzie się znajdują.

## Kopia zapasowa lub przenosiny na inny komputer {#update-umzug}

1. Zamknij StudyScope.
2. Skopiuj cały folder „Twoje dane” z tabeli powyżej, na przykład na pendrive.
3. Zainstaluj StudyScope na nowym komputerze i zamknij program.
4. Skopiuj tam folder w to samo miejsce.
5. Skopiuj też swoje dokumenty. Jeśli będą teraz w innym folderze, dodaj je w StudyScope od nowa.
6. Korzystasz z głosu offline? [Pobierz głosy jeszcze raz](#audio-offline-stimme). Są w osobnym folderze i nie przenoszą się razem z danymi.

::: hinweis
**Klucze API trzeba wpisać od nowa.** Są powiązane z twoim starym kontem użytkownika i na innym komputerze nie da się ich odczytać. To cię chroni, gdyby ktoś skopiował pliki.
:::
