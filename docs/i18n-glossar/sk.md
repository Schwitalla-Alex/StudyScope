## Slowakisch (sk)

Verbindliche Begriffe und Regeln für die slowakische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus Deutsch (Bedeutung) und Englisch (Knappheit).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede „vy“ (Vykanie) wie im Microsoft-Styleguide für Slowakisch und in Windows 11/Office („Vyberte súbor“, „Vaše konto“). Pronomen mitten im Satz klein („vaše podklady“), nur am Satzanfang groß. Wo es geht, unpersönlich formulieren („Súbor sa uložil.“, „Súbor sa nepodarilo otvoriť.“). |
| Geschlechtsneutralität | Vergangenheit mit „vy“ steht immer im Plural („uložili ste“) und ist damit geschlechtsneutral. Sonst reflexive bzw. unpersönliche Formen („Uložilo sa …“, „Zrušené.“). Kein Gendern mit Schrägstrich. |
| Fälle (Deklination) | Slowakisch dekliniert. Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) nur dort, wo der Nominativ steht: Doppelpunkt („Súbor: {name}“), Apposition mit Gattungswort („profil „{name}““, „v aplikácii StudyScope“). Produktnamen nicht beugen. |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften, Reiter und Beschriftungen („Otvoriť súbor…“, „Otestovať pripojenie“). Großgeschrieben nur Satzanfang, Eigennamen, Produktnamen. „internet“, Wochentage, Monate, Sprachen („slovenčina“) klein. |
| Knöpfe und Menübefehle | Infinitiv wie im slowakischen Windows/Office („Uložiť“, „Zrušiť“, „Odstrániť“, „Otvoriť súbor…“, „Generovať kartičky“). Anweisungen im Fließtext im Imperativ der Höflichkeitsform („Vyberte…“, „Kliknite…“). Überschriften als Substantiv („Nastavenia“, „Vzhľad“, „Export“), laufende Vorgänge reflexiv („Ukladá sa…“, „Generuje sa odpoveď…“). Fragen in Dialogtiteln mit Infinitiv: „Odstrániť profil?“. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben). Verschachtelt ‚…‘. Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Gedankenstrich als Halbgeviertstrich mit Leerzeichen („StudyScope – informácie“). Zahl und Einheit mit geschütztem Leerzeichen („5 MB“, „3 s“). Prozent mit (geschütztem) Leerzeichen („50 %“, CLDR sk). |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Otvoriť súbor…“, „Ukladá sa…“). |
| Zahlen | Über die Kultur sk-SK: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen („1 000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR sk) | Kategorien `one`/`few`/`many`/`other`, alle vier angeben. `one` = 1 („1 snímka“), `few` = 2–4 („3 snímky“), `many` = Dezimalzahlen („1,5 snímky“, Genitiv Singular), `other` = 0 und ab 5 („5 snímok“, Genitiv Plural). Beispiel: `{count, plural, one {# snímka} few {# snímky} many {# snímky} other {# snímok}}`. Verben/Adjektive richten sich nach der Zahl („Pridala sa 1 kartička“, „Pridali sa 3 kartičky“, „Pridalo sa 5 kartičiek“) – ganze Phrase je Kategorie schreiben. |
| Abkürzungen | z. B. → „napr.“, ca. → „asi“/„cca“, ggf. → „prípadne“, inkl. → „vrátane“, usw. → „atď.“, d. h. → „t. j.“, max./min. → „max.“/„min.“. |
| Tastennamen | Wie im slowakischen Windows: Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, Tab bleiben englisch; Leertaste „medzerník“; Pfeiltasten „šípka doľava/doprava/nahor/nadol“. Kombinationen „Ctrl+B“ (Leerzeichen nur wie im Original). |
| KI erzeugt etwas | „generovať“ („Generovať kartičky“, Status „Generuje sa…“) |
| Benutzer legt etwas an | „vytvoriť“ („Vytvoriť profil“) |
| Erneut durch die KI | „Generovať znova“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Immer das typografische ’ (U+2019), nie das gerade '. |

### Tasten

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | medzerník | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | šípka doľava/doprava | |
| Doppelklick | double-click | dvojité kliknutie | Anweisung: „dvakrát kliknite“ |
| Mausrad | mouse wheel | koliesko myši | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + plus / Ctrl + mínus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Nicht beugen; mit Gattungswort: „v aplikácii StudyScope“, „v programe Word“, „služba Tavily“.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („súbor PDF“, „export do PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen, Spaltenvorschläge bleiben gespeichert deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte, „Credit“ von Tavily.

### Allgemeine Oberfläche

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Nastavenia | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / téma | |
| Themengebiet | subject area | oblasť | |
| Neues Profil… | New profile… | Nový profil… | |
| Datei öffnen… | Open file… | Otvoriť súbor… | |
| Hilfe | Help | Pomocník | wie in Windows/Office |
| Über StudyScope | About StudyScope | O aplikácii StudyScope | |
| StudyScope unterstützen | Support StudyScope | Podporiť StudyScope | |
| Anwendung schließen | Exit | Ukončiť | |
| Reiter | tab | karta | |
| Zoom (der Oberfläche) | zoom | lupa / zväčšenie | „Zväčšenie rozhrania“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Zväčšiť / Zmenšiť | |
| Standardgröße | default size | predvolená veľkosť | |
| » Mehr | » More | » Viac | |
| Seitenleiste | sidebar | bočný panel | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Zbaliť/rozbaliť bočný panel | |
| Statusleiste | status bar | stavový riadok | wie Windows |
| Menü | menu | ponuka | wie Windows |
| Fenster | window | okno | |
| Vollbild | full screen | celá obrazovka | |
| Vortragsmodus | presentation mode | režim prezentácie | |
| Ansicht | view | zobrazenie | |
| Abschnitt | section | sekcia | |
| Darstellung | Appearance | Vzhľad | |
| Farbschema | Color scheme | Farebný motív | |
| Hell / Dunkel / System | Light / Dark / System | Svetlý / Tmavý / Systémový | bezogen auf „motív“; „Wie System“ → „Podľa systému“ |
| Zurzeit: | Currently: | Aktuálne: | |
| Sprache | Language | Jazyk | |
| Oberfläche | interface | rozhranie | |
| Profil „Standard“ (Anzeige) | Default | Predvolený | nur Anzeige |
| Sprache der KI-Ergebnisse | AI output language | Jazyk výsledkov AI | „Wie Oberfläche“ → „Podľa rozhrania“, „Wie Unterlagen“ → „Podľa podkladov“ |
| Übersetzungsfehler melden | Report a translation error | Nahlásiť chybu prekladu | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Uložiť | |
| Abbrechen | Cancel | Zrušiť | |
| Schließen | Close | Zavrieť | |
| Übernehmen | Apply | Použiť | |
| Löschen | Delete | Odstrániť | |
| Umbenennen | Rename | Premenovať | |
| Bearbeiten | Edit | Upraviť | |
| Hinzufügen | Add | Pridať | |
| Exportieren / Export | Export | Exportovať / Export | |
| Drucken / PDF | Print / PDF | Tlačiť / PDF | |
| Kopieren | Copy | Kopírovať | |
| Senden | Send | Odoslať | |
| Erneut versuchen | Try again | Skúsiť znova | |
| Weiter / Zurück | Next / Back | Ďalej / Späť | |
| Fertig | Done | Hotovo | |
| Alle an / Alle aus | Select all / Clear all | Všetky / Žiadne | kurz halten (Seitenleiste) |
| Aufklappen / Zuklappen | Expand / Collapse | Rozbaliť / Zbaliť | |
| Im Browser öffnen | Open in browser | Otvoriť v prehliadači | |
| Meldung schließen | Dismiss message | Zavrieť hlásenie | |
| Technische Details | Technical details | Technické podrobnosti | |

### Meldungen

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Poznámka | |
| Tipp | Tip | Tip | |
| Warnung | Warning | Upozornenie | |
| Fehler | Error | Chyba | |
| Fehler beim … | Could not … | … sa nepodarilo | „Súbor sa nepodarilo uložiť: {0}“ |
| … wurde abgebrochen. | … was canceled. | … sa zrušilo. | |
| … erfolgreich gespeichert | … saved | Uložené: … | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Vľavo vyberte aspoň jeden dokument. | |
| nicht verfügbar | not available | nie je k dispozícii | |
| Meldung (UI) | message | hlásenie | „správa“ ist für den Bericht reserviert |

### KI-Anbindung

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | in slowakischer Software (Microsoft Copilot, Google) üblich; „UI“ wäre mit „Benutzeroberfläche“ verwechselbar; unveränderlich |
| KI-Modell | AI model | model AI | |
| Chat-KI | chat AI | AI chatu | |
| Anbieter | provider | poskytovateľ | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Simulovaná AI (testovací režim) | |
| Lokal | local | lokálne | „Ollama (lokálne)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Vlastný (kompatibilný s OpenAI) | |
| API-Schlüssel | API key | kľúč API | |
| Endpunkt / Server-Adresse | endpoint / server URL | koncový bod / adresa servera | |
| Modelle suchen | Find models | Nájsť modely | |
| Modelle online abrufen | Fetch models online | Načítať modely online | |
| Speichern & Verbinden | Save & connect | Uložiť a pripojiť | |
| Verbindung testen | Test connection | Otestovať pripojenie | |
| Zeitüberschreitung | timeout | uplynutie časového limitu | |
| Kontingent | quota | kvóta | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope premýšľa… | |
| Antwortet … | Answering… | Generuje sa odpoveď… | |
| Schlüsselbund (Linux) | keyring | zväzok kľúčov | wie im slowakischen GNOME – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokument / dokumenty | dokument / dokumenty / dokumentov |
| aktivierte / angehakte Dokumente | selected documents | vybraté dokumenty | |
| fehlt (Datei nicht gefunden) | missing | chýba | |
| Unterlagen | materials | podklady | „na základe mojich podkladov“ |
| Textstelle(n) | passage(s) | úryvok / úryvky | úryvok / úryvky / úryvkov |
| Auszüge | excerpts | úryvky | gleich wie Textstelle |
| Quelle / Quelldokumente | source / source documents | zdroj / zdrojové dokumenty | |
| Chat & Fragen | Chat & questions | Chat a otázky | |
| Gesprächsverlauf | conversation history | história konverzácie | |
| Chat-Protokoll | chat log | záznam chatu | |
| Nachricht (Chat) | message | správa | správa / správy / správ; im Chat-Kontext eindeutig, sonst „správa“ = Bericht |
| Sie / Assistent (KI) | You / Assistant (AI) | Vy / Asistent (AI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Užitočné / Neužitočné | |

### Lernen

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Kartičky | |
| Karteikarte(n) | flashcard(s) | kartička / kartičky | kartička / kartičky / kartičiek |
| Stapel | deck | balík | „balík kartičiek“ |
| Lernstand | learning progress | pokrok v učení | |
| Vorderseite / Rückseite | front / back | predná strana / zadná strana | |
| Umdrehen | Flip | Otočiť | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Viem / Neviem | Präsens, geschlechtsneutral |
| Mindmap | mind map | myšlienková mapa | Reiter „Myšlienková mapa“ |
| Ast / Hauptast | branch / main branch | vetva / hlavná vetva | |
| Knoten | node | uzol | |
| Thema / Unterthema | topic / subtopic | téma / podtéma | |
| Im Chat erklären lassen | Explain in chat | Vysvetliť v chate | |
| Präsentation | presentation | prezentácia | |
| Folie(n) | slide(s) | snímka / snímky | snímka / snímky / snímok (wie PowerPoint) |
| Titelfolie | title slide | titulná snímka | |
| Stichpunkt(e) | bullet point(s) | odrážka / odrážky | odrážka / odrážky / odrážok |
| Sprechernotizen | speaker notes | poznámky prednášajúceho | wie PowerPoint |
| Quiz | quiz | kvíz | kvíz / kvízy / kvízov |
| Frage / Antwort | question / answer | otázka / odpoveď | |
| Fragenpool | question pool | zásobník otázok | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | jedna možnosť / viac možností | |
| Wahr / Falsch | True / False | Pravda / Nepravda | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Správne / Nesprávne | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | režim učenia / režim skúšky | |
| Falsche wiederholen | Retry incorrect | Zopakovať nesprávne | |
| Ergebnis / Verlauf | result / history | výsledok / história | |

### Datentabelle und Bericht

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | tabuľka údajov | Reiter „Tabuľka údajov“ |
| Zeile / Spalte | row / column | riadok / stĺpec | |
| Zelle | cell | bunka | |
| Kopfzeile | header row | riadok hlavičky | |
| Sortieren / Filter | sort / filter | zoradiť / filter | |
| Weitere Zeilen ergänzen | Add more rows | Pridať ďalšie riadky | |
| Vorlage | template | šablóna | |
| Zeitleiste | timeline | časová os | |
| Bericht(e) | report(s) | správa / správy | správa / správy / správ |
| Studio-Inhalte einbetten | Embed studio content | Vložiť obsah štúdia | |
| Zusammenfassung | summary | zhrnutie | |
| Begriffe / Glossar | terms / glossary | pojmy / slovník pojmov | |
| Merksatz | key takeaway | na zapamätanie | Überschrift „Na zapamätanie“ |
| Selbsttest | self-test | otestujte sa | Überschrift „Otestujte sa“ |
| Eigene Vorgabe | Custom instructions | Vlastné pokyny | |
| Ihre Vorgabe | Your instructions | Vaše pokyny | |
| Quelle (Spalte) | source | Zdroj | gespeicherter Name bleibt „Quelle“ |
| Grundlage: … | Based on: … | Na základe: … | |
| Lernübersicht | Study guide | Študijný prehľad | |
| Zusammenfassung / Briefing | Summary / briefing | Zhrnutie / stručný prehľad | |
| Eingebettet | Embedded | Vložené | |
| Wiederholung (doppelte Zeile) | duplicate | duplikát | |

### Audio und Video

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | zvukové zhrnutie | |
| Sprachausgabe | Text-to-speech | Hlasový výstup | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | systémový hlas | |
| Offline-Stimme | offline voice | offline hlas | „Nastaviť offline hlas“, „Spravovať offline hlas“ |
| Stimme / Stimmen | voice / voices | hlas / hlasy | hlas / hlasy / hlasov |
| Sprecher / Sprecherin | speaker / narrator | hovoriaci / rozprávačka | Anzeige „Rozprávačka“ |
| Moderatorin / Experte | host / expert | moderátorka / expert | Anzeige „Moderátorka“ / „Expert“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Zhrnutie / Podcastový rozhovor / Krátky prehľad | nur Anzeige |
| kurz / mittel / lang | short / medium / long | krátka / stredná / dlhá | bezogen auf „dĺžka“ |
| Schwerpunkt | focus | zameranie | |
| Skript | script | scenár | |
| Beitrag | episode | príspevok | |
| Abschnitt (Skript) | segment | úsek | |
| Audiodatei | audio file | zvukový súbor | |
| Tonspur | audio track | zvuková stopa | |
| Wiedergabe / Abspielen | playback / play | prehrávanie / prehrať | |
| Tempo | speed | rýchlosť | |
| Erklärvideo | explainer video | vysvetľujúce video | |
| Videoübersicht | video overview | videoprehľad | |
| Szene(n) | scene(s) | scéna / scény | scéna / scény / scén |
| Sprechtext(e) | narration | hovorený text | |
| vertont | narrated | nahovorené | |
| zusammensetzen (Audio) | combine | spojiť | |
| veraltet | outdated | zastarané | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | odhad / trvanie / náklady | |
| Einführungspreis | introductory price | úvodná cena | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region | Settings › Time & language › Language & region | Nastavenia › Čas a jazyk › Jazyk a oblasť | Windows 11 sk – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Čas a jazyk › Reč › Spravovať hlasy › Pridať hlasy | bitte prüfen |
| „Sprachausgabe“/„Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | „Prevod textu na reč“ | Windows sk – bitte prüfen |
| kostenlose Stufe | free tier | bezplatná úroveň | Gemini |
| Audiodatei erzeugen | Generate audio file | Generovať zvukový súbor | |
| Audio zusammensetzen | Combine audio | Spojiť zvuk | |
| pausiert | paused | pozastavené | |

### Installationsprogramm

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | inštalátor / sprievodca | |
| Installationsordner / Zielordner | installation folder / destination folder | inštalačný priečinok / cieľový priečinok | |
| Standardordner | default folder | predvolený priečinok | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | odkaz v ponuke Štart / odkaz na pracovnej ploche | |
| Eintrag im Anwendungsmenü | application menu entry | položka v ponuke aplikácií | Linux |
| Benutzerdaten | user data | používateľské údaje | |
| Neuinstallation / Update | new installation / update | nová inštalácia / aktualizácia | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Inštalovať / Aktualizovať / Odinštalovať | |
| Fertig stellen | Finish | Dokončiť | |
| Fertig (Schritt) | Done | Hotovo | |
| StudyScope deinstallieren | Uninstall StudyScope | Odinštalovať StudyScope | |
| Endgültig löschen | Delete permanently | Natrvalo odstrániť | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Nastavenia → Aplikácie → Nainštalované aplikácie | Windows 11 sk – bitte prüfen |
| Entwickler-Build | developer build | vývojárska zostava | |
| „… %“ | „…%“ | „… %“ (mit Leerzeichen) | CLDR sk |

### Exporte

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Obsah | |
| F: / A: | Q: / A: | Ot.: / Odp.: | Otázka / Odpoveď |
| Lösung / Lösungen | Solution / Solutions | Riešenie / Riešenia | |
| Prüfen | Check | Skontrolovať | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Správne! / Žiaľ, nesprávne. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (správnych odpovedí je viac) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Rozbaliť všetko / Zbaliť všetko | |
| Alle umdrehen | Flip all | Otočiť všetky | |
| Erstellt mit StudyScope | Created with StudyScope | Vytvorené v aplikácii StudyScope | |
| erstellt am … | created … | vytvorené … | |
| Quellen: … | Sources: … | Zdroje: … | |
| vertont mit … | narrated with … | nahovorené: … | |
| mit Ton / ohne Ton | with sound / without sound | so zvukom / bez zvuku | |
| Sprechtexte je Folie | Narration per slide | Hovorený text k snímkam | |
| Vorige / Nächste Folie | Previous / Next slide | Predchádzajúca / Nasledujúca snímka | |
| Leertaste / Pos1 / Ende | Space / Home / End | medzerník / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | „StudyScope Otázka“ | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | „Nadpis“, „Päta“, „Číslo snímky“ | wie im slowakischen PowerPoint |

### Websuche

| Deutsch | Englisch | Slowakisch | Hinweis |
|---|---|---|---|
| Websuche | web search | vyhľadávanie na webe | Abschnitt „🌐 Vyhľadávanie na webe“ |
| Suchdienst | search provider | vyhľadávacia služba | |
| Kein Suchdienst | No search provider | Žiadna vyhľadávacia služba | |
| Auch im Internet suchen | Also search the web | Hľadať aj na internete | |
| Treffer (der Suche) | result(s) | výsledok / výsledky | výsledok / výsledky / výsledkov |
| Web-Quelle | web source | webový zdroj | |
| Suchanfrage | search query | dopyt | |
| Instanz (SearXNG) | instance | inštancia | |
| Metasuchmaschine | metasearch engine | metavyhľadávač | |
| Kontingent / Monatskontingent | quota / monthly quota | kvóta / mesačná kvóta | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | limit výdavkov (pay-as-you-go) | |
| Credit | credit | credit | nicht übersetzen, nicht beugen („Credits: 3 z 1 000“) |
| Schlüssel holen | Get a key | Získať kľúč | |
| Suchindizes Dritter | third-party search indexes | vyhľadávacie indexy tretích strán | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Zapnúť vyhľadávanie na webe? / Rozumiem, zapnúť | |
| Web an | Web on | Web zap. | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Podklady: / Web: | |
| Keine Web-Treffer | No web results | Žiadne výsledky z webu | |
| Websuche nicht verfügbar | Web search unavailable | Vyhľadávanie na webe nie je k dispozícii | |
| Quellen: | Sources: | Zdroje: | |
| Zugang (prüfen) | access (check) | prístup (overenie) | „Overuje sa prístup k službe Tavily…“ |
| Trotzdem speichern | Save anyway | Napriek tomu uložiť | |
| Nicht gespeichert: … | Not saved: … | Neuložené: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | uložené, ale neoverené | |
| Tavily-Konto öffnen | Open Tavily account | Otvoriť konto Tavily | |
| Einstellungen der Websuche | Web search settings | Nastavenia vyhľadávania na webe | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Otvoriť nastavenia | |
| Im Internet suchen nach | Search the web for | Hľadať na internete: | |
| Suchtext | search text | hľadaný text | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Pri pridávaní riadkov hľadať aj na internete | |
| Web: Titel | Web: title | Web: názov | „Web:“ unverändert |
| Quellen aus dem Internet | Sources from the web | Zdroje z internetu | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | načítané … | |
| Websuche nach „…“ | Web search for “…” | Vyhľadávanie na webe: „…“ | |
