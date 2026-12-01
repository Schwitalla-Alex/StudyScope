## Tschechisch (cs)

Verbindliche Begriffe und Regeln für die tschechische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus Deutsch und Englisch, bei Abweichungen zählt die Bedeutung des Deutschen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede „vy“ (Vykání) wie im Microsoft-Styleguide für Tschechisch und in Windows 11/Office („Vyberte soubor“, „Klikněte na…“). Pronomen „vy/váš“ in Software klein, nur wo nötig („vaše podklady“). Wo es geht, unpersönlich formulieren („Soubor byl uložen.“, „Soubor nelze otevřít.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer („uložil jste/uložila jste“). Stattdessen Passiv/Zustand mit Bezug auf das Objekt („Soubor byl uložen“, „Uloženo“, „Zrušeno“) oder Präsens/Imperativ. Kein Schrägstrich-Gendern. |
| Fälle (Deklination) | Tschechisch hat sieben Fälle. Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) nur an Stellen, an denen der Nominativ steht: Doppelpunkt („Soubor: {name}“), Anführungszeichen mit Bezugswort („Odstranit profil „{name}“?“), Apposition. Produktnamen nicht deklinieren, bei Bedarf mit Gattungswort („v aplikaci StudyScope“, „v programu Word“, „služba Tavily“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften, Reiter und Beschriftungen („Otevřít soubor…“, „Otestovat připojení“). Groß nur Satzanfang, Eigennamen, Produktnamen. „internet“ und „web“ klein. Wochentage, Monate und Sprachnamen („čeština“, „angličtina“) klein. |
| Knöpfe und Menübefehle | Infinitiv wie in Windows/Office tschechisch: „Uložit“, „Zrušit“, „Odstranit“, „Zavřít“, „Otevřít soubor…“, „Vygenerovat kartičky“. Überschriften und Abschnittsnamen als Substantiv („Nastavení“, „Vzhled“, „Export“), laufende Vorgänge als Verbalsubstantiv („Ukládání…“, „Generování odpovědi…“). Anweisungen im Fließtext im Imperativ der Höflichkeitsform („Vyberte…“, „Klikněte…“). Fragen in Dialogen mit Infinitiv: „Odstranit profil?“, „Zapnout vyhledávání na webu?“. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben links, „tschechische Gänsefüßchen“). Verschachtelt: ‚…‘ (U+201A/U+2018). Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („StudyScope – informace“). Zahl und Einheit mit Leerzeichen („5 MB“, „3 s“); Prozent mit Leerzeichen („50 %“, wie CLDR cs und tschechische Norm ČSN 01 6910). Zahlen nur über die Kultur formatieren. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Otevřít soubor…“, „Ukládání…“). |
| Zahlen | Über die Kultur cs-CZ: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen („10 000“; vierstellig ohne Trenner wie CLDR cs). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR cs) | Kategorien `one`/`few`/`many`/`other`, alle vier angeben. `one` = 1 („1 snímek“), `few` = 2–4 („3 snímky“), `many` = Dezimalzahlen („1,5 snímku“, Genitiv Singular), `other` = 0 und ab 5 („0 snímků“, „5 snímků“). Beispiel: `{count, plural, one {# snímek} few {# snímky} many {# snímku} other {# snímků}}`. Verben und Adjektive richten sich nach der Zahl („Byla přidána 1 kartička“, „Byly přidány 3 kartičky“, „Bylo přidáno 5 kartiček“) – die ganze Phrase in jede Kategorie schreiben. |
| Abkürzungen | z. B. → „např.“, ca. → „asi“/„cca“, ggf. → „případně“, inkl. → „včetně“, usw. → „atd.“, d. h. → „tj.“, max./min. → „max.“/„min.“. Lieber ausschreiben, wo Platz ist. |
| Einheiten | wie im tschechischen Windows-Explorer: „kB“, „MB“, „GB“; Zeit „s“, „min“, „h“; Bit-Raten „kbit/s“. |
| Tastennamen | Wie im tschechischen Windows: Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, Tab bleiben englisch; „mezerník“ für die Leertaste; Pfeiltasten „šipka vlevo/vpravo/nahoru/dolů“. Tastenkombinationen „Ctrl+B“ wie im Original. |
| KI erzeugt etwas | „vygenerovat“ (Knopf „Vygenerovat kartičky“, Status „Generování…“) |
| Benutzer legt etwas an | „vytvořit“ („Vytvořit profil“) |
| Erneut durch die KI | „Vygenerovat znovu“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Apostroph kommt im Tschechischen praktisch nicht vor; falls doch, nur typografisch ’ (U+2019) – ein gerades ' vor { } # würde den Text als ICU-Literal verschlucken. |

### Tasten

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | mezerník | am Satzanfang „Mezerník“ |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „klávesa Delete“ |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | šipka vlevo/vpravo | |
| Doppelklick | double-click | poklikání | Anweisung: „Poklikejte“ |
| Mausrad | mouse wheel | kolečko myši | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Nicht deklinieren; bei Bedarf mit Gattungswort.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („soubor PDF“, „export do PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „Credit“ von Tavily („kredit“ nur im Fließtext, siehe Websuche).

### Allgemeine Oberfläche

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Nastavení | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / téma | Beschriftung der Profilauswahl |
| Themengebiet | subject area | oblast | |
| Neues Profil… | New profile… | Nový profil… | |
| Datei öffnen… | Open file… | Otevřít soubor… | |
| Hilfe | Help | Nápověda | wie Windows |
| Über StudyScope | About StudyScope | O aplikaci StudyScope | |
| StudyScope unterstützen | Support StudyScope | Podpořit StudyScope | |
| Anwendung schließen | Exit | Ukončit | |
| Reiter | tab | karta | |
| Zoom (der Oberfläche) | zoom | lupa / přiblížení | „Zoom der Oberfläche“ → „Přiblížení rozhraní“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Přiblížit / Oddálit | |
| Standardgröße | default size | výchozí velikost | Knopf „Výchozí velikost“ |
| » Mehr | » More | » Další | Überlaufmenü der Reiter |
| Seitenleiste | sidebar | boční panel | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Sbalit/rozbalit boční panel | |
| Statusleiste | status bar | stavový řádek | |
| Menü | menu | nabídka | wie Windows („nabídka Start“) |
| Fenster | window | okno | |
| Vollbild | full screen | celá obrazovka | |
| Vortragsmodus | presentation mode | režim prezentace | |
| Ansicht | view | zobrazení | |
| Abschnitt | section | oddíl | |
| Darstellung | Appearance | Vzhled | |
| Farbschema | Color scheme | Barevný motiv | |
| Hell / Dunkel / System | Light / Dark / System | Světlý / Tmavý / Systémový | bezogen auf „motiv“; „Wie System“ → „Podle systému“ |
| Zurzeit: | Currently: | Aktuálně: | |
| Sprache | Language | Jazyk | |
| Oberfläche | interface | rozhraní | |
| Profil „Standard“ (Anzeige) | Default | Výchozí | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse | AI output language | Jazyk výsledků AI | „Wie Oberfläche“ → „Podle rozhraní“, „Wie Unterlagen“ → „Podle podkladů“ |
| Übersetzungsfehler melden | Report a translation error | Nahlásit chybu v překladu | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Uložit | |
| Abbrechen | Cancel | Zrušit | |
| Schließen | Close | Zavřít | |
| Übernehmen | Apply | Použít | |
| Löschen | Delete | Odstranit | wie Windows |
| Umbenennen | Rename | Přejmenovat | |
| Bearbeiten | Edit | Upravit | |
| Hinzufügen | Add | Přidat | |
| Exportieren / Export | Export | Exportovat / Export | Knopf / Abschnitt |
| Drucken / PDF | Print / PDF | Tisk / PDF | |
| Kopieren | Copy | Kopírovat | |
| Senden | Send | Odeslat | |
| Erneut versuchen | Try again | Zkusit znovu | |
| Weiter / Zurück | Next / Back | Další / Zpět | |
| Fertig | Done | Hotovo | |
| Alle an / Alle aus | Select all / Clear all | Vše / Nic | kurz (Statusleiste der Liste); Tooltip „Vybrat vše“ / „Zrušit výběr“ |
| Aufklappen / Zuklappen | Expand / Collapse | Rozbalit / Sbalit | |
| Im Browser öffnen | Open in browser | Otevřít v prohlížeči | |
| Meldung schließen | Dismiss message | Zavřít zprávu | |
| Technische Details | Technical details | Technické podrobnosti | |

### Meldungen

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Poznámka | |
| Tipp | Tip | Tip | |
| Warnung | Warning | Upozornění | |
| Fehler | Error | Chyba | |
| Fehler beim … | Could not … | Nelze … / Nepodařilo se … | „Soubor nelze uložit: {0}“ |
| … wurde abgebrochen. | … was canceled. | … bylo zrušeno. / Zrušeno. | Form nach Bezugswort |
| … erfolgreich gespeichert | … saved | Uloženo: … | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Vlevo vyberte alespoň jeden dokument. | |
| nicht verfügbar | not available | není k dispozici | |

### KI-Anbindung

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | in tschechischer Software (Microsoft, Google) üblich; unveränderlich („model AI“, „funkce AI“) |
| KI-Modell | AI model | model AI | |
| Chat-KI | chat AI | AI chatu | |
| Anbieter | provider | poskytovatel | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Simulovaná AI (testovací režim) | |
| Lokal | local | lokálně | „Ollama (lokálně)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Vlastní (kompatibilní s OpenAI) | |
| API-Schlüssel | API key | klíč API | |
| Endpunkt / Server-Adresse | endpoint / server URL | koncový bod / adresa serveru | |
| Modelle suchen | Find models | Najít modely | lokale Dienste |
| Modelle online abrufen | Fetch models online | Načíst modely online | Cloud-Dienste |
| Speichern & Verbinden | Save & connect | Uložit a připojit | |
| Verbindung testen | Test connection | Otestovat připojení | |
| Zeitüberschreitung | timeout | vypršel časový limit | |
| Kontingent | quota | kvóta | wie in der tschechischen Google-Konsole |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope přemýšlí… | |
| Antwortet … | Answering… | Generování odpovědi… | |
| Schlüsselbund (Linux) | keyring | klíčenka | wie im tschechischen GNOME („Odemknout klíčenku“) – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokument / dokumenty | dokument / dokumenty / dokumentu / dokumentů |
| aktivierte / angehakte Dokumente | selected documents | vybrané dokumenty | |
| fehlt (Datei nicht gefunden) | missing | chybí | |
| Unterlagen | materials | podklady | „anhand meiner Unterlagen“ → „na základě mých podkladů“ |
| Textstelle(n) | passage(s) | úryvek / úryvky | úryvek / úryvky / úryvku / úryvků |
| Auszüge | excerpts | úryvky | gleiches Wort wie Textstelle |
| Quelle / Quelldokumente | source / source documents | zdroj / zdrojové dokumenty | |
| Chat & Fragen | Chat & questions | Chat a otázky | Reitername |
| Gesprächsverlauf | conversation history | historie konverzace | |
| Chat-Protokoll | chat log | záznam chatu | |
| Sie / Assistent (KI) | You / Assistant (AI) | Vy / Asistent (AI) | Rollenanzeige |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Užitečné / Neužitečné | Bewertung |

### Lernen

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Kartičky | gängiger Begriff („učební kartičky“) |
| Karteikarte(n) | flashcard(s) | kartička / kartičky | kartička / kartičky / kartičky / kartiček |
| Stapel | deck | balíček | „balíček kartiček“ |
| Lernstand | learning progress | pokrok v učení | |
| Vorderseite / Rückseite | front / back | přední strana / zadní strana | |
| Umdrehen | Flip | Otočit | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Umím / Neumím | Präsens statt Vergangenheit (wäre geschlechtsabhängig) |
| Mindmap | mind map | myšlenková mapa | Reiter „Myšlenková mapa“ |
| Ast / Hauptast | branch / main branch | větev / hlavní větev | |
| Knoten | node | uzel | |
| Thema / Unterthema | topic / subtopic | téma / podtéma | |
| Im Chat erklären lassen | Explain in chat | Vysvětlit v chatu | |
| Präsentation | presentation | prezentace | |
| Folie(n) | slide(s) | snímek / snímky | wie PowerPoint; snímek / snímky / snímku / snímků |
| Titelfolie | title slide | úvodní snímek | |
| Stichpunkt(e) | bullet point(s) | odrážka / odrážky | |
| Sprechernotizen | speaker notes | poznámky řečníka | |
| Quiz | quiz | kvíz | kvíz / kvízy / kvízu / kvízů |
| Frage / Antwort | question / answer | otázka / odpověď | |
| Fragenpool | question pool | sada otázek | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | jedna odpověď / více odpovědí | |
| Wahr / Falsch | True / False | Pravda / Nepravda | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Správně / Špatně | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | režim procvičování / režim testu | |
| Falsche wiederholen | Retry incorrect | Opakovat chybné | |
| Ergebnis / Verlauf | result / history | výsledek / historie | |

### Datentabelle und Bericht

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | datová tabulka | Reiter „Datová tabulka“ |
| Zeile / Spalte | row / column | řádek / sloupec | |
| Zelle | cell | buňka | |
| Kopfzeile | header row | řádek záhlaví | |
| Sortieren / Filter | sort / filter | seřadit / filtr | |
| Weitere Zeilen ergänzen | Add more rows | Doplnit další řádky | |
| Vorlage | template | šablona | |
| Zeitleiste | timeline | časová osa | Vorlage |
| Bericht(e) | report(s) | zpráva / zprávy | |
| Studio-Inhalte einbetten | Embed studio content | Vložit obsah studia | |
| Zusammenfassung | summary | shrnutí | |
| Begriffe / Glossar | terms / glossary | pojmy / glosář | |
| Merksatz | key takeaway | k zapamatování | Überschrift „K zapamatování“ |
| Selbsttest | self-test | otestujte se | Überschrift „Otestujte se“ |
| Eigene Vorgabe | Custom instructions | Vlastní pokyny | Vorlage |
| Ihre Vorgabe | Your instructions | Vaše pokyny | Eingabefeld |
| Quelle (Spalte) | source | Zdroj | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Podklad: … | |
| Lernübersicht | Study guide | Studijní přehled | Berichtsvorlage |
| Zusammenfassung / Briefing | Summary / briefing | Shrnutí / brífink | Berichtsvorlage |
| Eingebettet | Embedded | Vloženo | |
| Wiederholung (doppelte Zeile) | duplicate | duplicita | |

### Audio und Video

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | audio shrnutí | |
| Sprachausgabe | Text-to-speech | Převod textu na řeč | Einstellungsabschnitt und Karte, wie Windows |
| Systemstimme | system voice | systémový hlas | |
| Offline-Stimme | offline voice | offline hlas | „Nastavit offline hlas“, „Spravovat offline hlas“ |
| Stimme / Stimmen | voice / voices | hlas / hlasy | |
| Sprecher / Sprecherin | speaker / narrator | mluvčí / vypravěčka | „Sprecherin“ wird als „Vypravěčka“ angezeigt |
| Moderatorin / Experte | host / expert | moderátorka / odborník | Geschlecht wie im Original |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Shrnutí / Podcastový rozhovor / Krátký brífink | nur Anzeige |
| kurz / mittel / lang | short / medium / long | krátká / střední / dlouhá | bezogen auf „délka“ (feminin) |
| Schwerpunkt | focus | zaměření | |
| Skript | script | scénář | |
| Beitrag | episode | díl | |
| Abschnitt (Skript) | segment | úsek | |
| Audiodatei | audio file | zvukový soubor | |
| Tonspur | audio track | zvuková stopa | |
| Wiedergabe / Abspielen | playback / play | přehrávání / přehrát | |
| Tempo | speed | rychlost | |
| Erklärvideo | explainer video | vysvětlující video | |
| Videoübersicht | video overview | videopřehled | |
| Szene(n) | scene(s) | scéna / scény | scéna / scény / scény / scén |
| Sprechtext(e) | narration | mluvený text | |
| vertont | narrated | namluveno | |
| zusammensetzen (Audio) | combine | sloučit | |
| veraltet | outdated | zastaralý | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | odhad / délka / cena | |
| Einführungspreis | introductory price | zaváděcí cena | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Nastavení › Čas a jazyk › Jazyk a oblast › Možnosti jazyka | Windows 11 cs – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Čas a jazyk › Řeč › Spravovat hlasy › Přidat hlasy | bitte prüfen |
| „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | „Převod textu na řeč“ | Name der Sprachfunktion in Windows cs – bitte prüfen |
| kostenlose Stufe | free tier | bezplatná úroveň | Gemini |
| Audiodatei erzeugen | Generate audio file | Vygenerovat zvukový soubor | |
| Audio zusammensetzen | Combine audio | Sloučit zvuk | |
| pausiert | paused | pozastaveno | |

### Installationsprogramm

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | instalační program / průvodce | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | instalační složka / cílová složka | |
| Standardordner | default folder | výchozí složka | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | zástupce v nabídce Start / zástupce na ploše | |
| Eintrag im Anwendungsmenü | application menu entry | položka v nabídce aplikací | Linux |
| Benutzerdaten | user data | uživatelská data | Profile und Einstellungen |
| Neuinstallation / Update | new installation / update | nová instalace / aktualizace | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Nainstalovat / Aktualizovat / Odinstalovat | Knöpfe |
| Fertig stellen | Finish | Dokončit | letzter Schritt |
| Fertig (Schritt) | Done | Hotovo | Schrittanzeige |
| StudyScope deinstallieren | Uninstall StudyScope | Odinstalovat StudyScope | |
| Endgültig löschen | Delete permanently | Trvale odstranit | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Nastavení → Aplikace → Nainstalované aplikace | Windows 11 cs – bitte prüfen |
| Entwickler-Build | developer build | vývojové sestavení | |
| „… %“ | „…%“ | „… %“ (mit Leerzeichen) | wie CLDR cs |

### Exporte

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Obsah | |
| F: / A: | Q: / A: | O: / Odp.: | Otázka / Odpověď |
| Lösung / Lösungen | Solution / Solutions | Řešení | |
| Prüfen | Check | Zkontrolovat | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Správně! / Bohužel špatně. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (správných odpovědí je více) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Rozbalit vše / Sbalit vše | |
| Alle umdrehen | Flip all | Otočit vše | |
| Erstellt mit StudyScope | Created with StudyScope | Vytvořeno v aplikaci StudyScope | |
| erstellt am … | created … | vytvořeno … | |
| Quellen: … | Sources: … | Zdroje: … | |
| vertont mit … | narrated with … | namluveno: … | |
| mit Ton / ohne Ton | with sound / without sound | se zvukem / bez zvuku | |
| Sprechtexte je Folie | Narration per slide | Mluvený text ke snímkům | |
| Vorige / Nächste Folie | Previous / Next slide | Předchozí snímek / Další snímek | |
| Leertaste / Pos1 / Ende | Space / Home / End | Mezerník / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | „StudyScope Otázka“ | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | „Nadpis“, „Zápatí“, „Číslo snímku“ | wie im tschechischen PowerPoint |

### Websuche

| Deutsch | Englisch | Tschechisch | Hinweis |
|---|---|---|---|
| Websuche | web search | vyhledávání na webu | Abschnitt „🌐 Vyhledávání na webu“ |
| Suchdienst | search provider | vyhledávací služba | |
| Kein Suchdienst | No search provider | Žádná vyhledávací služba | |
| Auch im Internet suchen | Also search the web | Hledat i na internetu | |
| Treffer (der Suche) | result(s) | výsledek / výsledky | „Treffer je Frage“ → „Výsledků na otázku“ |
| Web-Quelle | web source | webový zdroj | |
| Suchanfrage | search query | dotaz | |
| Instanz (SearXNG) | instance | instance | „Adresa instance SearXNG“ |
| Metasuchmaschine | metasearch engine | metavyhledávač | |
| Kontingent / Monatskontingent | quota / monthly quota | kvóta / měsíční kvóta | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | limit útraty (pay-as-you-go) | |
| Credit | credit | kredit | Tavily-Einheit; „3 z 1000 kreditů“ |
| Schlüssel holen | Get a key | Získat klíč | „Získat klíč u Tavily“ |
| Suchindizes Dritter | third-party search indexes | vyhledávací indexy třetích stran | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Zapnout vyhledávání na webu? / Rozumím, zapnout | |
| Web an | Web on | Web zap. | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Podklady: / Web: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Žádné výsledky z webu | |
| Websuche nicht verfügbar | Web search unavailable | Vyhledávání na webu není k dispozici | |
| Quellen: | Sources: | Zdroje: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | přístup (ověření) | „Ověřování přístupu k Tavily…“ |
| Trotzdem speichern | Save anyway | Přesto uložit | |
| Nicht gespeichert: … | Not saved: … | Neuloženo: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | uloženo, ale neověřeno | |
| Tavily-Konto öffnen | Open Tavily account | Otevřít účet Tavily | |
| Einstellungen der Websuche | Web search settings | Nastavení vyhledávání na webu | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Otevřít nastavení | |
| Im Internet suchen nach | Search the web for | Hledat na internetu: | Suchfeld Datentabelle/Bericht |
| Suchtext | search text | hledaný text | |
| Web: Titel | Web: title | Web: název | „Web:“ in allen Sprachen gleich |
| Quellen aus dem Internet | Sources from the web | Zdroje z internetu | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | načteno … | |
| Websuche nach „…“ | Web search for “…” | Vyhledávání na webu: „…“ | |
