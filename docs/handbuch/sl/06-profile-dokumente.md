<!-- quelle: 714219d8a502 -->
# Profili in dokumenti

Profil je eno področje, na primer šolski predmet. Vsak profil ima svoje dokumente, svoje učne rezultate in svoje nastavitve UI. Tako se nič ne pomeša.

![Stranska vrstica s profilom in dokumenti](seitenleiste.webp "① izbira profila, ② nov profil, ③ označevanje dokumenta, ④ odstranitev s seznama")

## Ustvarjanje profila {#profile-anlegen}

1. Ob izbiri profila kliknite **+** (②).
2. Vnesite ime, na primer „Biologija“.
3. Kliknite {{Sidebar_CreateAndConfigure}}.
4. Odprejo se nastavitve UI. Izberite UI za ta profil, kot je opisano v [poglavju o UI](#ki-einrichten).

![Ustvarjanje novega profila](profil-neu.webp "Ustvarjanje novega profila")

Ko želite preklopiti na drug profil, ga izberite na seznamu (①).

::: hinweis
**Brisanje profila:** Koš 🗑️ izbriše profil, ki je trenutno odprt. StudyScope prej vpraša za potrditev. S tem izbrišete tudi vse, kar je StudyScope ustvaril v tem profilu: učne kartice, vprašanja za kviz, poročila, zvočne datoteke in vse druge rezultate. Tega ni mogoče razveljaviti. Vaši lastni dokumenti ostanejo na disku. Profila {{Profile_DefaultName}} ni mogoče izbrisati.
:::

## Ostanki prejšnjih profilov {#profile-reste}

Starejše različice programa StudyScope so ob brisanju profila pustile njegove rezultate na trdem disku. Kaj je od tega ostalo, vidite pod {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} vrne rezultate kot profil. Dokumente je treba znova dodati, UI pa znova nastaviti.
- {{Common_Delete}} trajno odstrani rezultate. StudyScope prej vpraša za potrditev.

Če ustvarite profil s prejšnjim imenom, StudyScope vpraša, ali želite stare rezultate obdržati ali izbrisati.

## Dodajanje dokumentov {#dokumente-hinzufuegen}

1. Kliknite {{Sidebar_AddDocument}}.
2. Izberite datoteko in potrdite.

StudyScope bere te datoteke:

| Datoteka | Primerna za |
|---|---|
| `.pdf` | skripte, prosojnice, knjige |
| `.txt` | zapiske in preprosta besedila |
| `.csv` | tabele |

- **Word ali PowerPoint:** Datoteko tam shranite kot PDF in dodajte ta PDF.
- **Optično prebrane strani:** Takšna stran je pogosto samo slika brez berljivega besedila. Preverite: ali lahko v svojem programu za PDF označite posamezne besede? Če ne, datoteka najprej potrebuje prepoznavanje besedila (OCR).

## Označevanje dokumentov {#dokumente-anhaken}

StudyScope uporablja samo dokumente s kljukico (③). To velja za klepet in za vse druge zavihke.

- {{Sidebar_SelectAll}} in {{Sidebar_DeselectAll}} spremenita vse naenkrat.
- Polje {{Sidebar_SearchPlaceholder}} skrajša dolg seznam: vnesite del imena datoteke in prikazani so samo ustrezni dokumenti.
- Dvoklik imena odpre datoteko.

::: tipp
Označite samo to, kar se trenutno učite. Rezultati bodo natančnejši in vse bo šlo hitreje.
:::

## Odstranjevanje dokumentov {#dokumente-entfernen}

Ob dokumentu kliknite ✕ (④). Dokument izgine samo s seznama. Datoteka ostane, kjer je.

Če je pred prečrtanim imenom ⚠️, StudyScope datoteke ni našel. Bila je premaknjena, preimenovana ali izbrisana. Odstranite vnos in datoteko dodajte znova.

Vnos s simbolom 💬 je odgovor UI, ki je bil [shranjen kot dokument](#chat-uebernehmen).
