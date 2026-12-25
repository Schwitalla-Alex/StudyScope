<!-- quelle: 714219d8a502 -->
# Profily a dokumenty

Profil je tematická oblasť, napríklad školský predmet. Každý profil má vlastné dokumenty, vlastné študijné výsledky a vlastné nastavenia AI. Nič sa tak nepomieša.

![Bočný panel s profilom a dokumentmi](seitenleiste.webp "① výber profilu, ② nový profil, ③ začiarknutie dokumentu, ④ odobratie zo zoznamu")

## Vytvorenie profilu {#profile-anlegen}

1. Vedľa výberu profilu kliknite na **+** (②).
2. Zadajte názov, napríklad „Biológia“.
3. Kliknite na {{Sidebar_CreateAndConfigure}}.
4. Otvoria sa nastavenia AI. Vyberte AI pre tento profil, ako opisuje [kapitola o AI](#ki-einrichten).

![Vytvorenie nového profilu](profil-neu.webp "Vytvorenie nového profilu")

Keď chcete prejsť na iný profil, vyberte ho v zozname (①).

::: hinweis
**Odstránenie profilu:** Kôš 🗑️ odstráni práve otvorený profil. StudyScope sa predtým opýta. Odstránite tým aj všetko, čo StudyScope v tomto profile vytvoril: kartičky, kvízové otázky, správy, zvukové súbory a všetky ostatné výsledky. Vrátiť späť sa to nedá. Vaše vlastné dokumenty zostanú na disku. Profil {{Profile_DefaultName}} sa odstrániť nedá.
:::

## Zvyšky predošlých profilov {#profile-reste}

Staršie verzie StudyScope nechávali po odstránení profilu jeho výsledky na pevnom disku. Čo z nich ešte zostalo, uvidíte v časti {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} vráti výsledky ako profil. Dokumenty treba znova pridať a AI znova nastaviť.
- {{Common_Delete}} odstráni výsledky natrvalo. StudyScope sa najprv opýta.

Ak vytvoríte profil s predošlým názvom, StudyScope sa opýta, či chcete staré výsledky ponechať alebo odstrániť.

## Pridanie dokumentov {#dokumente-hinzufuegen}

1. Kliknite na {{Sidebar_AddDocument}}.
2. Vyberte súbor a potvrďte.

StudyScope číta tieto súbory:

| Súbor | Hodí sa na |
|---|---|
| `.pdf` | skriptá, prezentácie, knihy |
| `.txt` | poznámky a jednoduché texty |
| `.csv` | tabuľky |

- **Word alebo PowerPoint:** Uložte tam súbor ako PDF a pridajte toto PDF.
- **Naskenované strany:** Sken je často len obrázok bez čitateľného textu. Vyskúšajte to: Môžete vo svojom prehliadači PDF označiť jednotlivé slová? Ak nie, súbor najprv potrebuje rozpoznanie textu (OCR).

## Začiarknutie dokumentov {#dokumente-anhaken}

StudyScope používa len začiarknuté dokumenty (③). Platí to pre chat aj pre všetky ostatné karty.

- {{Sidebar_SelectAll}} a {{Sidebar_DeselectAll}} zmenia všetky naraz.
- Pole {{Sidebar_SearchPlaceholder}} skráti dlhý zoznam: napíšte časť názvu súboru a uvidíte len zodpovedajúce dokumenty.
- Dvojitým kliknutím na názov súbor otvoríte.

::: tipp
Začiarknite len to, čo sa práve učíte. Výsledky budú presnejšie a pôjde to rýchlejšie.
:::

## Odobratie dokumentov {#dokumente-entfernen}

Vedľa dokumentu kliknite na ✕ (④). Zmizne len zo zoznamu. Samotný súbor zostane tam, kde je.

Ak je pred prečiarknutým názvom ⚠️, StudyScope súbor nenašiel. Súbor bol presunutý, premenovaný alebo odstránený. Odoberte položku a pridajte súbor znova.

Položka so symbolom 💬 je odpoveď AI [uložená ako dokument](#chat-uebernehmen).
