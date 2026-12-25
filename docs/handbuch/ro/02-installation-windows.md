<!-- quelle: b913b8a7e4ab -->
# Instalarea în Windows

StudyScope funcționează în Windows 10 și 11. Instalarea este valabilă doar pentru contul dvs. de utilizator. Nu aveți nevoie de drepturi de administrator.

## Descărcare și pornire {#windows-installieren}

1. Deschideți pagina de descărcare StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Descărcați fișierul al cărui nume se termină în `Setup.exe`.
3. Porniți fișierul cu un dublu clic. Dacă Windows afișează un avertisment albastru, citiți secțiunea următoare.
4. Parcurgeți expertul de instalare cu {{SetupStrings:Button_Next}}. Opțiunile propuse sunt potrivite pentru majoritatea utilizatorilor.
5. Faceți clic pe {{SetupStrings:Button_Install}} și, la final, pe {{SetupStrings:Button_Finish}}.

![Prima pagină a programului de instalare](setup.webp "Prima pagină a programului de instalare")

## Windows afișează un avertisment {#windows-warnung}

La prima pornire, Windows afișează adesea un avertisment că a protejat computerul. Asta nu înseamnă că fișierul este dăunător. Windows doar nu cunoaște încă programul: StudyScope nu are semnătură digitală, pentru că de obicei aceasta necesită un certificat plătit.

![Avertismentul Windows în doi pași](smartscreen.webp "Faceți clic întâi pe ①, apoi pe ②")

1. Faceți clic pe linkul de sub textul avertismentului (①).
2. Apare un buton nou, cu care porniți totuși programul. Faceți clic pe el (②).

Culoarea ferestrei și textul exact pot fi diferite la dvs.

::: hinweis
**Faceți acest lucru doar dacă fișierul provine de pe pagina oficială de descărcare.** Dacă aveți fișierul din altă parte, ștergeți-l și descărcați-l din nou. Nu dezactivați niciodată protecția Windows. Pentru StudyScope nu este nevoie.
:::

## Verificarea descărcării (pentru cei precauți) {#windows-pruefen}

Cu o sumă de control aflați dacă fișierul este complet și nemodificat.

1. Deschideți folderul cu fișierul, faceți clic dreapta pe un loc liber și alegeți opțiunea care deschide acolo terminalul.
2. Scrieți `Get-FileHash *Setup.exe` și apăsați {{taste:Enter}}.
3. Comparați valoarea de sub „Hash” cu suma de control de pe pagina de descărcare. Nu contează dacă literele sunt mari sau mici.

## Dacă instalarea nu găsește WebView2 {#windows-webview2}

StudyScope are nevoie de „WebView2 Runtime” de la Microsoft. În Windows 11 există deja. Dacă lipsește, programul de instalare vă anunță. Îl obțineți gratuit [de la Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
