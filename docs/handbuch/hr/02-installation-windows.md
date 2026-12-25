<!-- quelle: b913b8a7e4ab -->
# Instalacija u sustavu Windows

StudyScope radi u sustavima Windows 10 i 11. Instalacija vrijedi samo za vaš korisnički račun. Administratorska prava nisu potrebna.

## Preuzimanje i pokretanje {#windows-installieren}

1. Otvorite stranicu za preuzimanje aplikacije StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Preuzmite datoteku čiji naziv završava na `Setup.exe`.
3. Pokrenite datoteku dvostrukim klikom. Ako Windows prikaže plavo upozorenje, pročitajte sljedeći odjeljak.
4. Klikom na {{SetupStrings:Button_Next}} prođite kroz čarobnjaka. Ponuđene postavke odgovaraju većini korisnika.
5. Kliknite na {{SetupStrings:Button_Install}} i na kraju na {{SetupStrings:Button_Finish}}.

![Prva stranica instalacijskog programa](setup.webp "Prva stranica instalacijskog programa")

## Windows prikazuje upozorenje {#windows-warnung}

Pri prvom pokretanju Windows često prikaže upozorenje da je zaštitio računalo. To ne znači da je datoteka štetna. Windows samo još ne poznaje program: StudyScope nema digitalni potpis jer je za njega obično potreban certifikat koji se plaća.

![Upozorenje sustava Windows u dva koraka](smartscreen.webp "Najprije kliknite ①, a zatim ②")

1. Kliknite na poveznicu ispod teksta upozorenja (①).
2. Pojavit će se novi gumb kojim ipak možete pokrenuti program. Kliknite na njega (②).

Boja prozora i točan tekst kod vas mogu biti drukčiji.

::: hinweis
**Učinite to samo ako datoteka potječe sa službene stranice za preuzimanje.** Ako ste je dobili s nekog drugog mjesta, izbrišite je i preuzmite ponovno. Nikad ne isključujte zaštitu sustava Windows. Za StudyScope to nije potrebno.
:::

## Provjera preuzete datoteke (za oprezne) {#windows-pruefen}

Pomoću kontrolnog zbroja možete provjeriti je li datoteka potpuna i nepromijenjena.

1. Otvorite mapu s datotekom, desnom tipkom miša kliknite na prazno mjesto i odaberite stavku koja ondje otvara terminal.
2. Unesite `Get-FileHash *Setup.exe` i pritisnite {{taste:Enter}}.
3. Usporedite vrijednost ispod „Hash“ s kontrolnim zbrojem na stranici za preuzimanje. Velika i mala slova nisu važna.

## Ako instalacijski program ne pronađe WebView2 {#windows-webview2}

StudyScope treba „WebView2 Runtime“ tvrtke Microsoft. U sustavu Windows 11 već je instaliran. Ako nedostaje, instalacijski program će vas o tome obavijestiti. Besplatno ga možete preuzeti [na stranici tvrtke Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
