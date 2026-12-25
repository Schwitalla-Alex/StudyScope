<!-- quelle: 714219d8a502 -->
# Profili i dokumenti

Profil je jedno područje, na primjer školski predmet. Svaki profil ima vlastite dokumente, vlastite rezultate učenja i vlastite postavke AI-ja. Tako se ništa ne pomiješa.

![Bočna traka s profilom i dokumentima](seitenleiste.webp "① odabir profila, ② novi profil, ③ označavanje dokumenta, ④ uklanjanje s popisa")

## Stvaranje profila {#profile-anlegen}

1. Pokraj odabira profila kliknite na **+** (②).
2. Unesite naziv, na primjer „Biologija“.
3. Kliknite na {{Sidebar_CreateAndConfigure}}.
4. Otvaraju se postavke AI-ja. Odaberite AI za taj profil kako je opisano u [poglavlju o AI-ju](#ki-einrichten).

![Stvaranje novog profila](profil-neu.webp "Stvaranje novog profila")

Kad želite prijeći na drugi profil, odaberite ga na popisu (①).

::: hinweis
**Brisanje profila:** Koš 🗑️ briše profil koji je upravo otvoren. StudyScope prije toga traži potvrdu. Time brišete i sve što je StudyScope izradio u tom profilu: kartice za učenje, pitanja za kviz, izvješća, audiodatoteke i sve ostale rezultate. To se ne može poništiti. Vaši vlastiti dokumenti ostaju na disku. Profil {{Profile_DefaultName}} ne može se izbrisati.
:::

## Ostaci prijašnjih profila {#profile-reste}

Starije verzije StudyScopea pri brisanju profila ostavljale su njegove rezultate na tvrdom disku. Što je od toga ostalo, vidite pod {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} vraća rezultate kao profil. Dokumente treba ponovno dodati, a UI ponovno postaviti.
- {{Common_Delete}} trajno uklanja rezultate. StudyScope prije toga traži potvrdu.

Ako izradite profil s prijašnjim nazivom, StudyScope pita želite li zadržati ili izbrisati stare rezultate.

## Dodavanje dokumenata {#dokumente-hinzufuegen}

1. Kliknite na {{Sidebar_AddDocument}}.
2. Odaberite datoteku i potvrdite.

StudyScope čita ove datoteke:

| Datoteka | Prikladno za |
|---|---|
| `.pdf` | skripte, slajdove, knjige |
| `.txt` | bilješke i jednostavne tekstove |
| `.csv` | tablice |

- **Word ili PowerPoint:** Ondje spremite datoteku kao PDF, a zatim dodajte taj PDF.
- **Skenirane stranice:** Sken je često samo slika bez čitljivog teksta. Provjerite ovako: možete li u svojem programu za PDF označiti pojedine riječi? Ako ne možete, datoteci je najprije potrebno prepoznavanje teksta (OCR).

## Označavanje dokumenata {#dokumente-anhaken}

StudyScope koristi samo dokumente s kvačicom (③). To vrijedi za razgovor i za sve ostale kartice programa.

- {{Sidebar_SelectAll}} i {{Sidebar_DeselectAll}} mijenjaju sve odjednom.
- Polje {{Sidebar_SearchPlaceholder}} skraćuje dugačak popis: unesite dio naziva datoteke i vidjet ćete samo dokumente koji odgovaraju.
- Dvostruki klik na naziv otvara datoteku.

::: tipp
Označite samo ono što upravo učite. Rezultati će biti točniji i sve će ići brže.
:::

## Uklanjanje dokumenata {#dokumente-entfernen}

Pokraj dokumenta kliknite na ✕ (④). Dokument nestaje samo s popisa. Sama datoteka ostaje gdje jest.

Ako se ispred precrtanog naziva nalazi ⚠️, StudyScope nije pronašao datoteku. Premještena je, preimenovana ili izbrisana. Uklonite stavku i ponovno dodajte datoteku.

Stavka sa simbolom 💬 odgovor je AI-ja koji ste [spremili kao dokument](#chat-uebernehmen).
