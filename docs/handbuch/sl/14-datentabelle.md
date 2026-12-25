<!-- quelle: ffe0bd4d5d1e -->
# Podatkovna tabela

UI zbere podatke iz vaših gradiv v tabelo, na primer pojme z razlago ali dogodke z datumom. V vsaki vrstici piše, iz katerega dokumenta izvira.

![Tabela s pojmi](datentabelle.webp "Tabela s pojmi")

## Ustvarjanje tabele {#datentabelle-erstellen}

1. V stranski vrstici označite dokumente.
2. Odprite zavihek {{Tab_Tables}} in kliknite {{DataTable_New}}.
3. Izberite predlogo. Z možnostjo {{VmStrings:DtTemplate_Custom}} sami opišete, kaj naj bo v tabeli.
4. Če želite, vnesite lastne stolpce ali temo.
5. Kliknite {{DataTable_Generate}}.

## Urejanje in razvrščanje {#datentabelle-bearbeiten}

- **Sprememba celice:** Dvokliknite, vnesite besedilo in pritisnite {{taste:Enter}}. {{taste:Esc}} prekliče vnos.
- **Razvrščanje:** Kliknite naslov stolpca. Števila in datume StudyScope pravilno razvrsti.
- **Iskanje:** V polje za filtriranje napišite besedo.
- **Več vrstic:** Z gumbom {{DataTable_AddMoreRows}} UI išče naprej. {{DataTable_AddRow}} vstavi prazno vrstico.

Spremembe se shranijo takoj.

## Shranjevanje in tiskanje {#datentabelle-speichern}

| Gumb | Rezultat |
|---|---|
| Excel | delovni zvezek `.xlsx` |
| CSV | preprosta datoteka s tabelo za številne programe |
| Markdown | besedilna tabela, na primer za programe za zapiske |
| PDF | tabela, točno takšna, kot jo trenutno vidite |

## Dobro je vedeti {#datentabelle-gut-zu-wissen}

- Prazne celice so namerne. UI naj si ne izmišljuje ničesar, česar ni v gradivih.
- Tabela ima največ 500 vrstic. Ustvarite lahko poljubno število tabel.
- Števila vedno preverite v navedenem viru.
