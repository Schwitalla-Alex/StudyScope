<!-- quelle: b913b8a7e4ab -->
# Instalacja w systemie Windows

StudyScope działa w systemach Windows 10 i 11. Instalacja obejmuje tylko twoje konto użytkownika. Uprawnienia administratora nie są potrzebne.

## Pobieranie i uruchamianie {#windows-installieren}

1. Otwórz stronę pobierania StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Pobierz plik, którego nazwa kończy się na `Setup.exe`.
3. Uruchom plik dwukrotnym kliknięciem. Jeśli Windows pokaże niebieskie ostrzeżenie, przeczytaj następną część.
4. Przejdź przez kreator, klikając {{SetupStrings:Button_Next}}. Domyślne ustawienia są odpowiednie dla większości osób.
5. Kliknij {{SetupStrings:Button_Install}}, a na koniec {{SetupStrings:Button_Finish}}.

![Pierwsza strona instalatora](setup.webp "Pierwsza strona instalatora")

## Windows pokazuje ostrzeżenie {#windows-warnung}

Przy pierwszym uruchomieniu Windows często wyświetla komunikat: „System Windows ochronił ten komputer”. To nie znaczy, że plik jest szkodliwy. Windows po prostu jeszcze nie zna tego programu: StudyScope nie ma podpisu cyfrowego, bo zwykle wymaga on płatnego certyfikatu.

![Ostrzeżenie systemu Windows w dwóch krokach](smartscreen.webp "Kliknij najpierw ①, a potem ②")

1. Kliknij link „Więcej informacji” (①).
2. Pojawi się nowy przycisk. Kliknij „Uruchom mimo to” (②).

Kolor okna i dokładna treść komunikatu mogą być u ciebie inne.

::: hinweis
**Zrób to tylko wtedy, gdy plik pochodzi z oficjalnej strony pobierania.** Jeśli masz plik z innego miejsca, usuń go i pobierz jeszcze raz. Nigdy nie wyłączaj ochrony systemu Windows. StudyScope tego nie wymaga.
:::

## Sprawdzanie pobranego pliku (dla ostrożnych) {#windows-pruefen}

Suma kontrolna pozwala sprawdzić, czy plik jest kompletny i niezmieniony.

1. Otwórz folder z plikiem, kliknij puste miejsce prawym przyciskiem myszy i wybierz „Otwórz w Terminalu”.
2. Wpisz `Get-FileHash *Setup.exe` i naciśnij {{taste:Enter}}.
3. Porównaj wartość pod nagłówkiem „Hash” z sumą kontrolną na stronie pobierania. Wielkość liter nie ma znaczenia.

## Gdy instalator nie znajduje WebView2 {#windows-webview2}

StudyScope potrzebuje składnika „WebView2 Runtime” firmy Microsoft. W systemie Windows 11 jest on już zainstalowany. Jeśli go brakuje, instalator o tym poinformuje. Możesz go pobrać za darmo [ze strony Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
