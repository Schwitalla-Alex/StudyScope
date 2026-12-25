<!-- quelle: 714219d8a502 -->
# Profile i dokumenty

Profil to dziedzina, na przykład przedmiot szkolny. Każdy profil ma własne dokumenty, własne wyniki nauki i własne ustawienia AI. Dzięki temu nic się nie miesza.

![Pasek boczny z profilem i dokumentami](seitenleiste.webp "① Wybór profilu, ② nowy profil, ③ zaznaczanie dokumentu, ④ usuwanie z listy")

## Tworzenie profilu {#profile-anlegen}

1. Obok wyboru profilu kliknij **+** (②).
2. Wpisz nazwę, na przykład „Biologia”.
3. Kliknij {{Sidebar_CreateAndConfigure}}.
4. Otworzą się ustawienia AI. Wybierz AI dla tego profilu, tak jak opisuje to [rozdział o AI](#ki-einrichten).

![Tworzenie nowego profilu](profil-neu.webp "Tworzenie nowego profilu")

Aby zmienić profil, wybierz go z listy (①).

::: hinweis
**Usuwanie profilu:** Kosz 🗑️ usuwa profil, który jest właśnie otwarty. StudyScope najpierw prosi o potwierdzenie. Usuwasz w ten sposób także wszystko, co StudyScope utworzył w tym profilu: fiszki, pytania do quizów, raporty, pliki audio i wszystkie inne wyniki. Tego nie można cofnąć. Twoje własne dokumenty zostają na dysku. Profilu {{Profile_DefaultName}} nie można usunąć.
:::

## Pozostałości po dawnych profilach {#profile-reste}

Starsze wersje StudyScope po usunięciu profilu pozostawiały jego wyniki na dysku. To, co jeszcze zostało, widać w {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} przywraca wyniki jako profil. Dokumenty trzeba dodać ponownie, a AI ponownie skonfigurować.
- {{Common_Delete}} usuwa wyniki na stałe. StudyScope najpierw prosi o potwierdzenie.

Przy tworzeniu profilu o dawnej nazwie StudyScope pyta, czy zachować, czy usunąć stare wyniki.

## Dodawanie dokumentów {#dokumente-hinzufuegen}

1. Kliknij {{Sidebar_AddDocument}}.
2. Wybierz plik i potwierdź.

StudyScope odczytuje takie pliki:

| Plik | Do czego |
|---|---|
| `.pdf` | skrypty, slajdy, książki |
| `.txt` | notatki i proste teksty |
| `.csv` | tabele |

- **Word lub PowerPoint:** Zapisz tam plik jako PDF i dodaj ten PDF.
- **Zeskanowane strony:** Skan to często tylko obraz bez tekstu, który da się odczytać. Zrób próbę: czy w programie do PDF możesz zaznaczyć pojedyncze słowa? Jeśli nie, plik wymaga najpierw rozpoznania tekstu (OCR).

## Zaznaczanie i odznaczanie dokumentów {#dokumente-anhaken}

StudyScope używa tylko zaznaczonych dokumentów (③). Dotyczy to czatu i wszystkich innych kart.

- {{Sidebar_SelectAll}} i {{Sidebar_DeselectAll}} zmieniają wszystkie naraz.
- Pole {{Sidebar_SearchPlaceholder}} skraca długą listę: wpisz część nazwy pliku, a zobaczysz tylko pasujące dokumenty.
- Dwukrotne kliknięcie nazwy otwiera plik.

::: tipp
Zaznaczaj tylko to, czego się właśnie uczysz. Wyniki będą dokładniejsze i pojawią się szybciej.
:::

## Usuwanie dokumentów {#dokumente-entfernen}

Kliknij ✕ obok dokumentu (④). Zniknie on tylko z listy. Sam plik zostanie tam, gdzie jest.

Znak ⚠️ przed przekreśloną nazwą oznacza, że StudyScope nie znalazł pliku. Został on przeniesiony, usunięty albo ma nową nazwę. Usuń tę pozycję z listy i dodaj plik jeszcze raz.

Pozycja ze znakiem 💬 to odpowiedź AI [zapisana jako dokument](#chat-uebernehmen).
