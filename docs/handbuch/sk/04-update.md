<!-- quelle: 2707596f495a -->
# Aktualizácia, odinštalovanie, prenos

## Aktualizácia na novú verziu {#update-neue-version}

StudyScope sa sám neaktualizuje.

1. Cez {{pfad:☰/Menu_Help/Menu_About}} zistíte, ktorú verziu máte.
2. Stiahnite novú verziu zo stránky na stiahnutie: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Zavrite StudyScope.
4. Spustite nový súbor rovnako ako pri prvej inštalácii. Predtým nemusíte nič odstraňovať.

Vaše profily, nastavenia aj pokrok v učení zostanú zachované.

## Odinštalovanie aplikácie StudyScope {#update-entfernen}

- **Windows:** Otvorte nastavenia systému Windows, potom „Aplikácie“ a „Nainštalované aplikácie“. Nájdite StudyScope a vyberte „Odinštalovať“.
- **Linux:** V ponuke aplikácií kliknite na StudyScope pravým tlačidlom myši a vyberte položku na odinštalovanie.

Program sa opýta, či má odstrániť aj vaše údaje: {{SetupStrings:Uninstall_DeleteUserData}}. Bez začiarknutia zostanú zachované. Ak políčko začiarknete, natrvalo sa odstránia. Vašich vlastných súborov PDF, TXT a CSV sa StudyScope v žiadnom prípade nedotkne.

## Kde sú vaše údaje {#update-speicherort}

| Systém | Vaše údaje | Offline hlasy |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Vo Windowse otvoríte priečinok so svojimi údajmi takto: stlačte {{taste:Win+R}}, zadajte `%APPDATA%\StudyScope` a stlačte {{taste:Enter}}.

V tomto priečinku sú profily, kartičky, kvízové otázky a všetky ostatné výsledky. Vaše dokumenty tam nie sú. StudyScope si len pamätá, kde ich máte.

## Záloha alebo prenos do iného počítača {#update-umzug}

1. Zavrite StudyScope.
2. Skopírujte celý priečinok „Vaše údaje“ z tabuľky vyššie, napríklad na USB kľúč.
3. Nainštalujte StudyScope do nového počítača a zasa ho zavrite.
4. Skopírujte tam priečinok na to isté miesto.
5. Skopírujte aj svoje dokumenty. Ak potom budú v inom priečinku, pridajte ich do aplikácie StudyScope znova.
6. Používate offline hlas? Potom si [hlasy stiahnite znova](#audio-offline-stimme). Sú vo vlastnom priečinku a neprenesú sa.

::: hinweis
**Kľúče API musíte zadať znova.** Sú viazané na vaše staré používateľské konto a v inom počítači sa nedajú prečítať. Chráni vás to pre prípad, že by súbory niekto skopíroval.
:::
