<!-- quelle: b550db719a16 -->
# Řešení potíží, ochrana údajů a další

## Když něco nefunguje {#hilfe-probleme}

| Problém | Řešení |
|---|---|
| Odpovědi nesedí nebo vypadají jako ukázky. | Je ve stavovém řádku uvedeno {{Provider_FakeAi}}? Pak [nastavte AI](#ki-einrichten). |
| AI nic nenachází v mých podkladech. | Je zaškrtnutý správný dokument? Obsahuje PDF [skutečný text](#dokumente-hinzufuegen)? |
| Aplikace Ollama nebyla nalezena. | Běží Ollama? Spusťte ji a klikněte znovu na {{Settings_FindModels}}. |
| Klíč API byl odmítnut. | Zkopírujte ho u poskytovatele znovu, bez mezer před ním a za ním. |
| Klíč po přenosu do jiného počítače zmizel. | Je to záměr. [Zadejte ho znovu.](#update-umzug) |
| Všechno trvá velmi dlouho. | Zaškrtněte méně dokumentů nebo použijte menší model. |
| AI odpovídá neúplně. | Zkuste to ještě jednou. Pokud to nepomůže, zaškrtněte méně dokumentů nebo použijte větší model. |
| ▶ je šedé. | Najeďte na něj myší. Zobrazí se důvod. |
| MP3 nebo MP4 nefunguje. | Nainstalujte [ffmpeg](#exporte-ffmpeg). |
| Chybí některá karta. | Klikněte na {{Tabs_More}} nebo okno rozšiřte. |

## Co se děje s vašimi daty {#hilfe-datenschutz}

StudyScope nemá vlastní server ani uživatelské účty. Všechno je ve vašem počítači. Data ho opustí jen tehdy, když nastavíte a používáte některou z těchto služeb:

| Služba | Co dostane |
|---|---|
| AI na internetu | vaše otázky a vhodné úryvky ze zaškrtnutých dokumentů |
| Gemini TTS | text, který se předčítá |
| Vyhledávání na webu | jen to, co sami napíšete jako otázku nebo hledaný text |

Při stahování offline hlasu se jen stahují soubory, žádné texty se neodesílají. S AI ve vlastním počítači a offline hlasem zůstane všechno u vás.

## Nahlášení chyby {#hilfe-melden}

- **Překlad zní špatně:** {{pfad:☰/Menu_Help/Menu_ReportTranslation}}.
- **Něco nefunguje:** Popište problém [na webu GitHub](https://github.com/Schwitalla-Alex/StudyScope/issues). Potřebujete tam bezplatný účet. Co napíšete, si mohou přečíst všichni. Můžete také napsat e-mail, viz [Kontakt](#hilfe-kontakt).

Připište i svou verzi. Najdete ji pod {{pfad:☰/Menu_Help/Menu_About}}.

::: hinweis
**Neposílejte žádné klíče API ani osobní údaje**, a to ani na GitHub, ani e-mailem. Dávejte na to pozor i u snímků obrazovky.
:::

## Kontakt {#hilfe-kontakt}

- **E-mail:** `info.schwitalla@gmail.com`
- **Web:** [`https://alex-schwitalla.de/`](https://alex-schwitalla.de/)
- **GitHub:** [`https://github.com/Schwitalla-Alex/`](https://github.com/Schwitalla-Alex/)

## Podpora aplikace StudyScope {#hilfe-unterstuetzen}

StudyScope je zdarma a s otevřeným zdrojovým kódem, bez reklam a bez předplatného. Pokud vám pomáhá, můžete vývoj dobrovolně podpořit darem: {{pfad:☰/Menu_Help/Menu_Support}}. Všechny funkce máte k dispozici i bez daru.
