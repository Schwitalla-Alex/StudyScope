<!-- quelle: 714219d8a502 -->
# Profily a dokumenty

Profil je tematická oblast, například školní předmět. Každý profil má vlastní dokumenty, vlastní studijní výsledky a vlastní nastavení AI. Nic se tak nepomíchá.

![Boční panel s profilem a dokumenty](seitenleiste.webp "① výběr profilu, ② nový profil, ③ zaškrtnutí dokumentu, ④ odebrání ze seznamu")

## Vytvoření profilu {#profile-anlegen}

1. Vedle výběru profilu klikněte na **+** (②).
2. Zadejte název, například „Biologie“.
3. Klikněte na {{Sidebar_CreateAndConfigure}}.
4. Otevře se nastavení AI. Vyberte AI pro tento profil, jak popisuje [kapitola o AI](#ki-einrichten).

![Vytvoření nového profilu](profil-neu.webp "Vytvoření nového profilu")

Když chcete přejít na jiný profil, vyberte ho v seznamu (①).

::: hinweis
**Odstranění profilu:** Koš 🗑️ odstraní právě otevřený profil. StudyScope se předtím zeptá. Odstraníte tím i všechno, co StudyScope v tomto profilu vytvořil: kartičky, kvízové otázky, zprávy, zvukové soubory a všechny ostatní výsledky. Vrátit zpět to nejde. Vaše vlastní dokumenty zůstanou na disku. Profil {{Profile_DefaultName}} odstranit nelze.
:::

## Zbytky dřívějších profilů {#profile-reste}

Starší verze StudyScope nechávaly po smazání profilu jeho výsledky na pevném disku. Co z nich ještě zbylo, uvidíte v části {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}}.

- {{Cleanup_Restore}} vrátí výsledky jako profil. Dokumenty je třeba znovu přidat a AI znovu nastavit.
- {{Common_Delete}} odstraní výsledky natrvalo. StudyScope se nejprve zeptá.

Pokud vytvoříte profil s dřívějším názvem, StudyScope se zeptá, zda chcete staré výsledky ponechat, nebo smazat.

## Přidání dokumentů {#dokumente-hinzufuegen}

1. Klikněte na {{Sidebar_AddDocument}}.
2. Vyberte soubor a potvrďte.

StudyScope čte tyto soubory:

| Soubor | Hodí se pro |
|---|---|
| `.pdf` | skripta, prezentace, knihy |
| `.txt` | poznámky a jednoduché texty |
| `.csv` | tabulky |

- **Word nebo PowerPoint:** Uložte tam soubor jako PDF a přidejte toto PDF.
- **Naskenované stránky:** Sken je často jen obrázek bez čitelného textu. Vyzkoušejte to: Můžete ve svém prohlížeči PDF označit jednotlivá slova? Pokud ne, soubor nejdřív potřebuje rozpoznání textu (OCR).

## Zaškrtnutí dokumentů {#dokumente-anhaken}

StudyScope používá jen zaškrtnuté dokumenty (③). Platí to pro chat i pro všechny ostatní karty.

- {{Sidebar_SelectAll}} a {{Sidebar_DeselectAll}} změní všechny najednou.
- Pole {{Sidebar_SearchPlaceholder}} zkrátí dlouhý seznam: napište část názvu souboru a uvidíte jen odpovídající dokumenty.
- Poklikáním na název soubor otevřete.

::: tipp
Zaškrtněte jen to, co se právě učíte. Výsledky budou přesnější a půjde to rychleji.
:::

## Odebrání dokumentů {#dokumente-entfernen}

Vedle dokumentu klikněte na ✕ (④). Zmizí jen ze seznamu. Samotný soubor zůstane tam, kde je.

Pokud je před přeškrtnutým názvem ⚠️, StudyScope soubor nenašel. Soubor byl přesunut, přejmenován nebo odstraněn. Odeberte položku a přidejte soubor znovu.

Položka se symbolem 💬 je odpověď AI [uložená jako dokument](#chat-uebernehmen).
