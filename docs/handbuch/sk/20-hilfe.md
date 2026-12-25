<!-- quelle: b550db719a16 -->
# Riešenie problémov, ochrana údajov a ďalšie

## Keď niečo nefunguje {#hilfe-probleme}

| Problém | Riešenie |
|---|---|
| Odpovede nesedia alebo vyzerajú ako ukážky. | Je v stavovom riadku uvedené {{Provider_FakeAi}}? Potom [nastavte AI](#ki-einrichten). |
| AI nič nenachádza v mojich podkladoch. | Je začiarknutý správny dokument? Obsahuje PDF [skutočný text](#dokumente-hinzufuegen)? |
| Aplikácia Ollama sa nenašla. | Je Ollama spustená? Spustite ju a kliknite znova na {{Settings_FindModels}}. |
| Kľúč API bol odmietnutý. | Skopírujte ho u poskytovateľa znova, bez medzier pred ním a za ním. |
| Kľúč po prenose do iného počítača zmizol. | Je to zámer. [Zadajte ho znova.](#update-umzug) |
| Všetko trvá veľmi dlho. | Začiarknite menej dokumentov alebo použite menší model. |
| AI odpovedá neúplne. | Skúste to ešte raz. Ak to nepomôže, začiarknite menej dokumentov alebo použite väčší model. |
| ▶ je sivé. | Ukážte naň myšou. Zobrazí sa dôvod. |
| MP3 alebo MP4 nefunguje. | Nainštalujte [ffmpeg](#exporte-ffmpeg). |
| Chýba niektorá karta. | Kliknite na {{Tabs_More}} alebo okno rozšírte. |

## Čo sa deje s vašimi údajmi {#hilfe-datenschutz}

StudyScope nemá vlastný server ani používateľské kontá. Všetko je vo vašom počítači. Údaje ho opustia len vtedy, keď nastavíte a používate niektorú z týchto služieb:

| Služba | Čo dostane |
|---|---|
| AI na internete | vaše otázky a vhodné úryvky zo začiarknutých dokumentov |
| Gemini TTS | text, ktorý sa číta nahlas |
| Vyhľadávanie na webe | len to, čo sami napíšete ako otázku alebo hľadaný text |

Pri sťahovaní offline hlasu sa len sťahujú súbory, žiadne texty sa neodosielajú. S AI vo vlastnom počítači a offline hlasom zostane všetko u vás.

## Nahlásenie chyby {#hilfe-melden}

- **Preklad znie nesprávne:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Niečo nefunguje:** Opíšte problém [na webe GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). Potrebujete tam bezplatné konto. Čo napíšete, si môžu prečítať všetci. Môžete napísať aj e-mail, pozrite [Kontakt](#hilfe-kontakt).

Pripíšte aj svoju verziu. Nájdete ju pod {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Neposielajte žiadne kľúče API ani osobné údaje**, a to ani na GitHub, ani e-mailom. Dávajte na to pozor aj pri snímkach obrazovky.
:::

## Kontakt {#hilfe-kontakt}

- **E-mail:** `info.schwitalla@gmail.com`
- **Web:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Podpora aplikácie StudyScope {#hilfe-unterstuetzen}

StudyScope je zadarmo a s otvoreným zdrojovým kódom, bez reklám a bez predplatného. Ak vám pomáha, môžete vývoj dobrovoľne podporiť darom: {{pfad:☰/Menu_Help/Menu_Support}}. Všetky funkcie máte k dispozícii aj bez daru.
