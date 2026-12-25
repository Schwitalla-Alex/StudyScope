<!-- quelle: 2707596f495a -->
# Aktualizace, odinstalace, přenos

## Aktualizace na novou verzi {#update-neue-version}

StudyScope se sám neaktualizuje.

1. Přes {{pfad:☰/Menu_Help/Menu_About}} zjistíte, kterou verzi máte.
2. Stáhněte novou verzi ze stránky pro stažení: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Zavřete StudyScope.
4. Spusťte nový soubor stejně jako při první instalaci. Předtím nemusíte nic odstraňovat.

Vaše profily, nastavení i pokrok v učení zůstanou zachovány.

## Odinstalace aplikace StudyScope {#update-entfernen}

- **Windows:** Otevřete nastavení systému Windows, potom „Aplikace“ a „Nainstalované aplikace“. Najděte StudyScope a vyberte „Odinstalovat“.
- **Linux:** V nabídce aplikací klikněte na StudyScope pravým tlačítkem myši a vyberte položku pro odinstalaci.

Program se zeptá, zda má odstranit i vaše data: {{SetupStrings:Uninstall_DeleteUserData}}. Bez zaškrtnutí zůstanou zachována. Pokud políčko zaškrtnete, trvale se odstraní. Vašich vlastních souborů PDF, TXT a CSV se StudyScope v žádném případě nedotkne.

## Kde jsou vaše data {#update-speicherort}

| Systém | Vaše data | Offline hlasy |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Ve Windows otevřete složku se svými daty takto: stiskněte {{taste:Win+R}}, zadejte `%APPDATA%\StudyScope` a stiskněte {{taste:Enter}}.

V této složce jsou profily, kartičky, kvízové otázky a všechny ostatní výsledky. Vaše dokumenty tam nejsou. StudyScope si jen pamatuje, kde je máte.

## Záloha nebo přenos do jiného počítače {#update-umzug}

1. Zavřete StudyScope.
2. Zkopírujte celou složku „Vaše data“ z tabulky výše, například na USB disk.
3. Nainstalujte StudyScope do nového počítače a zase ho zavřete.
4. Zkopírujte tam složku na stejné místo.
5. Zkopírujte i své dokumenty. Pokud pak budou v jiné složce, přidejte je do aplikace StudyScope znovu.
6. Používáte offline hlas? Pak si [hlasy stáhněte znovu](#audio-offline-stimme). Jsou ve vlastní složce a nepřenesou se.

::: hinweis
**Klíče API musíte zadat znovu.** Jsou vázané na váš starý uživatelský účet a v jiném počítači je nelze přečíst. Chrání vás to pro případ, že by soubory někdo zkopíroval.
:::
