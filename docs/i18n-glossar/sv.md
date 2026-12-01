## Schwedisch (sv)

Verbindliche Begriffe und Regeln für die schwedische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus der deutschen und der englischen Fassung (Bedeutung des Deutschen, Knappheit des Englischen).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Direkte Anrede mit „du“, klein geschrieben („Välj en fil“, „ditt konto“), wie im Microsoft-Styleguide für Schwedisch und in Windows 11/Office. Kein „Ni“ (veraltet, wirkt steif). Wo es knapper ist, unpersönlich oder im Passiv („Filen sparades.“, „Det gick inte att öppna filen.“). |
| Groß-/Kleinschreibung | Nur Satzanfang groß (*sentence case*) bei Knöpfen, Menüs, Überschriften, Reitern („Öppna fil…“, „Testa anslutning“). Sprachen, Wochentage und Monate klein („svenska“, „måndag“, „juli“). Produktnamen wie im Original. |
| Knöpfe und Menübefehle | Imperativ wie in Windows/Office: „Spara“, „Avbryt“, „Ta bort“, „Öppna fil…“, „Skapa studiekort“. Abschnittsnamen als Substantiv („Inställningar“, „Utseende“, „Export“). Laufende Vorgänge mit Partizip/Substantiv und Auslassung: „Sparar…“, „Genererar svar…“. Fragen in Dialogtiteln: „Ta bort profilen?“, „Aktivera webbsökning?“. |
| Komposita | Schwedische Zusammensetzungen zusammen schreiben („datatabell“, „ljudfil“, „offlineröst“, „systemröst“, „webbsökning“). Mit Abkürzungen, Produktnamen oder Ziffern mit Bindestrich: „AI-modell“, „API-nyckel“, „PDF-fil“, „MP3-export“, „Gemini-nyckel“. |
| Bestimmtheit und Platzhalter | Schwedisch hängt den bestimmten Artikel an („filen“, „profilen“). Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) stehen in Anführungszeichen oder hinter Doppelpunkt, nie mit angehängter Endung („Profilen ”{name}” …“, „Fil: {file}“). Genitiv-s an Platzhaltern vermeiden („för {provider}“ statt „{provider}s“). |
| Anführungszeichen | ”…” (U+201D auf beiden Seiten), schwedischer Standard und Microsoft-Styleguide. Verschachtelt ’…’ (U+2019). Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Gedankenstrich als Halbgeviertstrich mit Leerzeichen („StudyScope – om“). Zahl und Einheit mit (geschütztem) Leerzeichen („5 MB“, „3 s“); Prozent mit Leerzeichen („50 %“, CLDR sv). Zahlen nur über die Kultur formatieren. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Öppna fil…“, „Sparar…“). |
| Zahlen | Kultur sv-SE: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen („1 000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR sv) | Genau `one` und `other`. Beispiel: `{count, plural, one {# bild} other {# bilder}}`. Kein `=1` statt `one`. |
| Abkürzungen | z. B. → „t.ex.“, ca. → „ca“, ggf. → „vid behov“, inkl. → „inkl.“, usw. → „osv.“, d. h. → „dvs.“, max./min. → „max“/„min“ (als Einheit Minuten: „min“). Lieber ausschreiben, wo Platz ist. |
| Einheiten | Wie im schwedischen Explorer: „kB“, „MB“, „GB“; Zeit „s“, „min“, „h“ (ohne Punkt). |
| Tastennamen | Wie im schwedischen Windows (Microsoft-Terminologie): Ctrl, Alt, Esc, Tab, Enter, Home, End, Page Up, Page Down, Delete bleiben; „Skift“ für Umschalt, „Blanksteg“ für die Leertaste, Pfeiltasten „Vänsterpil/Högerpil/Uppil/Nedpil“. Kombinationen wie im Original: „Ctrl+B“, „Ctrl + mushjul“. |
| KI erzeugt etwas | „skapa“ für Knöpfe („Skapa tankekarta“), Status „Genererar…“, „Generera igen“ für erneutes Erzeugen |
| Benutzer legt etwas an | „skapa“ („Skapa profil“, „Ny profil…“) |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Immer das typografische ’ (U+2019), nie das gerade ' – ein gerades ' vor { } # \| würde den Text als ICU-Literal verschlucken. |

### Tasten

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Skift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Blanksteg | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | Vänsterpil/Högerpil | |
| Doppelklick | double-click | dubbelklick | Anweisung: „Dubbelklicka“ |
| Mausrad | mouse wheel | mushjul | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („PDF-fil“, „export till PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „credits“ von Tavily.

### Allgemeine Oberfläche

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Inställningar | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / ämne | |
| Themengebiet | subject area | ämnesområde | |
| Neues Profil… | New profile… | Ny profil… | |
| Datei öffnen… | Open file… | Öppna fil… | |
| Hilfe | Help | Hjälp | |
| Über StudyScope | About StudyScope | Om StudyScope | |
| StudyScope unterstützen | Support StudyScope | Stöd StudyScope | |
| Anwendung schließen | Exit | Avsluta | |
| Reiter | tab | flik | |
| Zoom (der Oberfläche) | zoom | zoom | „Zoomnivå“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Zooma in / Zooma ut | |
| Standardgröße | default size | standardstorlek | |
| » Mehr | » More | » Mer | |
| Seitenleiste | sidebar | sidofält | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Dölj/visa sidofältet | |
| Statusleiste | status bar | statusfält | |
| Menü | menu | meny | |
| Fenster | window | fönster | |
| Vollbild | full screen | helskärm | |
| Vortragsmodus | presentation mode | presentationsläge | |
| Ansicht | view | vy | |
| Abschnitt | section | avsnitt | |
| Darstellung | Appearance | Utseende | |
| Farbschema | Color scheme | Färgschema | |
| Hell / Dunkel / System | Light / Dark / System | Ljust / Mörkt / System | „Wie System“ → „Som systemet“ |
| Zurzeit: | Currently: | För närvarande: | |
| Sprache | Language | Språk | |
| Oberfläche | interface | gränssnitt | |
| Profil „Standard“ (Anzeige) | Default | Standard | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse | AI output language | Språk för AI-resultat | „Wie Oberfläche“ → „Som gränssnittet“, „Wie Unterlagen“ → „Som materialet“ |
| Übersetzungsfehler melden | Report a translation error | Rapportera översättningsfel | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Spara | |
| Abbrechen | Cancel | Avbryt | |
| Schließen | Close | Stäng | |
| Übernehmen | Apply | Verkställ | |
| Löschen | Delete | Ta bort | |
| Umbenennen | Rename | Byt namn | |
| Bearbeiten | Edit | Redigera | |
| Hinzufügen | Add | Lägg till | |
| Exportieren / Export | Export | Exportera / Export | Knopf / Abschnitt |
| Drucken / PDF | Print / PDF | Skriv ut / PDF | |
| Kopieren | Copy | Kopiera | |
| Senden | Send | Skicka | |
| Erneut versuchen | Try again | Försök igen | |
| Weiter / Zurück | Next / Back | Nästa / Tillbaka | |
| Fertig | Done | Klar | |
| Alle an / Alle aus | Select all / Clear all | Alla / Inga | kurz, Platz in der Seitenleiste |
| Aufklappen / Zuklappen | Expand / Collapse | Visa / Dölj | bei Baum: „Expandera / Komprimera“ |
| Im Browser öffnen | Open in browser | Öppna i webbläsaren | |
| Meldung schließen | Dismiss message | Stäng meddelandet | |
| Technische Details | Technical details | Tekniska detaljer | |

### Meldungen

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Obs! | |
| Tipp | Tip | Tips | |
| Warnung | Warning | Varning | |
| Fehler | Error | Fel | |
| Fehler beim … | Could not … | Det gick inte att … | |
| … wurde abgebrochen. | … was canceled. | … avbröts. | |
| … erfolgreich gespeichert | … saved | … sparades | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Markera minst ett dokument till vänster. | |
| nicht verfügbar | not available | inte tillgänglig | |

### KI-Anbindung

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | in schwedischer Software üblich („AI-modell“) |
| KI-Modell | AI model | AI-modell | |
| Chat-KI | chat AI | chatt-AI | |
| Anbieter | provider | leverantör | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Simulerad AI (testläge) | |
| Lokal | local | lokal | „Ollama (lokal)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Anpassad (OpenAI-kompatibel) | |
| API-Schlüssel | API key | API-nyckel | |
| Endpunkt / Server-Adresse | endpoint / server URL | slutpunkt / serveradress | |
| Modelle suchen | Find models | Sök modeller | |
| Modelle online abrufen | Fetch models online | Hämta modeller online | |
| Speichern & Verbinden | Save & connect | Spara och anslut | |
| Verbindung testen | Test connection | Testa anslutning | |
| Zeitüberschreitung | timeout | tidsgräns | „tidsgränsen överskreds“ |
| Kontingent | quota | kvot | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope tänker… | |
| Antwortet … | Answering… | Svarar… | |
| Schlüsselbund (Linux) | keyring | nyckelring | wie im schwedischen GNOME |

### Dokumente und Chat

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokument | Plural gleich |
| aktivierte / angehakte Dokumente | selected documents | markerade dokument | |
| fehlt (Datei nicht gefunden) | missing | saknas | |
| Unterlagen | materials | material | „mitt material“, „dina dokument“ |
| Textstelle(n) | passage(s) | textavsnitt | Plural gleich |
| Auszüge | excerpts | utdrag | |
| Quelle / Quelldokumente | source / source documents | källa / källdokument | |
| Chat & Fragen | Chat & questions | Chatt och frågor | |
| Gesprächsverlauf | conversation history | konversationshistorik | |
| Chat-Protokoll | chat log | chattlogg | |
| Sie / Assistent (KI) | You / Assistant (AI) | Du / Assistent (AI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Hjälpsamt / Inte hjälpsamt | |

### Lernen

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Studiekort | |
| Karteikarte(n) | flashcard(s) | studiekort | Plural gleich; kurz „kort“ |
| Stapel | deck | kortlek | |
| Lernstand | learning progress | inlärningsstatus | |
| Vorderseite / Rückseite | front / back | framsida / baksida | |
| Umdrehen | Flip | Vänd | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Kunde / Kunde inte | |
| Mindmap | mind map | tankekarta | |
| Ast / Hauptast | branch / main branch | gren / huvudgren | |
| Knoten | node | nod | |
| Thema / Unterthema | topic / subtopic | ämne / delämne | |
| Im Chat erklären lassen | Explain in chat | Förklara i chatten | |
| Präsentation | presentation | presentation | |
| Folie(n) | slide(s) | bild / bilder | wie PowerPoint sv |
| Titelfolie | title slide | rubrikbild | wie PowerPoint sv |
| Stichpunkt(e) | bullet point(s) | punkt / punkter | |
| Sprechernotizen | speaker notes | anteckningar | wie PowerPoint sv („Anteckningar“) |
| Quiz | quiz | quiz | Plural „quiz“ |
| Frage / Antwort | question / answer | fråga / svar | |
| Fragenpool | question pool | frågebank | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | ett svar / flera svar | |
| Wahr / Falsch | True / False | Sant / Falskt | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Rätt / Fel | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | övningsläge / provläge | |
| Falsche wiederholen | Retry incorrect | Repetera fel svar | |
| Ergebnis / Verlauf | result / history | resultat / historik | |

### Datentabelle und Bericht

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | datatabell | |
| Zeile / Spalte | row / column | rad / kolumn | |
| Zelle | cell | cell | |
| Kopfzeile | header row | rubrikrad | |
| Sortieren / Filter | sort / filter | sortera / filter | |
| Weitere Zeilen ergänzen | Add more rows | Lägg till fler rader | |
| Vorlage | template | mall | |
| Zeitleiste | timeline | tidslinje | |
| Bericht(e) | report(s) | rapport / rapporter | |
| Studio-Inhalte einbetten | Embed studio content | Bädda in studioinnehåll | |
| Zusammenfassung | summary | sammanfattning | |
| Begriffe / Glossar | terms / glossary | begrepp / ordlista | |
| Merksatz | key takeaway | att komma ihåg | Überschrift „Att komma ihåg“ |
| Selbsttest | self-test | testa dig själv | |
| Eigene Vorgabe | Custom instructions | Egna instruktioner | |
| Ihre Vorgabe | Your instructions | Dina instruktioner | |
| Quelle (Spalte) | source | Källa | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Baserat på: … | |
| Lernübersicht | Study guide | Studieguide | |
| Zusammenfassung / Briefing | Summary / briefing | Sammanfattning / genomgång | |
| Eingebettet | Embedded | Inbäddat | |
| Wiederholung (doppelte Zeile) | duplicate | dubblett | |

### Audio und Video

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | ljudsammanfattning | |
| Sprachausgabe | Text-to-speech | Talsyntes | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | systemröst | |
| Offline-Stimme | offline voice | offlineröst | „Konfigurera offlineröst“, „Hantera offlineröst“ |
| Stimme / Stimmen | voice / voices | röst / röster | |
| Sprecher / Sprecherin | speaker / narrator | talare / berättare | „Sprecherin“ → „Berättare“ |
| Moderatorin / Experte | host / expert | programledare / expert | |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Sammanfattning / Poddsamtal / Kort genomgång | nur Anzeige |
| kurz / mittel / lang | short / medium / long | kort / medel / lång | |
| Schwerpunkt | focus | fokus | |
| Skript | script | manus | |
| Beitrag | episode | avsnitt | |
| Abschnitt (Skript) | segment | segment | |
| Audiodatei | audio file | ljudfil | |
| Tonspur | audio track | ljudspår | |
| Wiedergabe / Abspielen | playback / play | uppspelning / spela upp | |
| Tempo | speed | hastighet | |
| Erklärvideo | explainer video | förklaringsvideo | |
| Videoübersicht | video overview | videoöversikt | |
| Szene(n) | scene(s) | scen / scener | |
| Sprechtext(e) | narration | berättartext | |
| vertont | narrated | med berättarröst | |
| zusammensetzen (Audio) | combine | sammanfoga | |
| veraltet | outdated | inaktuell | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | uppskattning / längd / kostnad | |
| Einführungspreis | introductory price | introduktionspris | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region | Settings › Time & language › Language & region | Inställningar › Tid och språk › Språk och region | Windows 11 sv |
| Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Tid och språk › Tal › Hantera röster › Lägg till röster | Windows 11 sv – bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | ”Text till tal” | Name der Sprachfunktion in Windows sv |
| kostenlose Stufe | free tier | kostnadsfri nivå | Gemini |
| Audiodatei erzeugen | Generate audio file | Skapa ljudfil | |
| Audio zusammensetzen | Combine audio | Sammanfoga ljud | |
| pausiert | paused | pausad | |

### Installationsprogramm

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | installationsprogram / guide | |
| Installationsordner / Zielordner | installation folder / destination folder | installationsmapp / målmapp | |
| Standardordner | default folder | standardmapp | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | genväg på Start-menyn / genväg på skrivbordet | |
| Eintrag im Anwendungsmenü | application menu entry | post i programmenyn | Linux |
| Benutzerdaten | user data | användardata | |
| Neuinstallation / Update | new installation / update | ny installation / uppdatering | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Installera / Uppdatera / Avinstallera | |
| Fertig stellen | Finish | Slutför | |
| Fertig (Schritt) | Done | Klart | |
| StudyScope deinstallieren | Uninstall StudyScope | Avinstallera StudyScope | |
| Endgültig löschen | Delete permanently | Ta bort permanent | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Inställningar → Appar → Installerade appar | Windows 11 sv |
| Entwickler-Build | developer build | utvecklarversion | |
| „… %“ | „…%“ | „… %“ | mit Leerzeichen wie CLDR sv |

### Exporte

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Innehåll | |
| F: / A: | Q: / A: | F: / S: | Fråga / Svar |
| Lösung / Lösungen | Solution / Solutions | Lösning / Lösningar | |
| Prüfen | Check | Kontrollera | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Rätt! / Tyvärr fel. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (flera svar är rätt) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Visa alla / Dölj alla | |
| Alle umdrehen | Flip all | Vänd alla | |
| Erstellt mit StudyScope | Created with StudyScope | Skapad med StudyScope | |
| erstellt am … | created … | skapad … | |
| Quellen: … | Sources: … | Källor: … | |
| vertont mit … | narrated with … | berättarröst: … | |
| mit Ton / ohne Ton | with sound / without sound | med ljud / utan ljud | |
| Sprechtexte je Folie | Narration per slide | Berättartext per bild | |
| Vorige / Nächste Folie | Previous / Next slide | Föregående / Nästa bild | |
| Leertaste / Pos1 / Ende | Space / Home / End | Blanksteg / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | ”StudyScope Fråga” | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | ”Rubrik”, ”Sidfot”, ”Bildnummer” | wie im schwedischen PowerPoint |

### Websuche

| Deutsch | Englisch | Schwedisch | Hinweis |
|---|---|---|---|
| Websuche | web search | webbsökning | Abschnitt „🌐 Webbsökning“ |
| Suchdienst | search provider | söktjänst | |
| Kein Suchdienst | No search provider | Ingen söktjänst | |
| Auch im Internet suchen | Also search the web | Sök även på webben | |
| Treffer (der Suche) | result(s) | träff / träffar | |
| Web-Quelle | web source | webbkälla | |
| Suchanfrage | search query | sökfråga | |
| Instanz (SearXNG) | instance | instans | |
| Metasuchmaschine | metasearch engine | metasökmotor | |
| Kontingent / Monatskontingent | quota / monthly quota | kvot / månadskvot | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | utgiftsgräns (pay-as-you-go) | |
| Credit | credit | credit / credits | nicht übersetzen |
| Schlüssel holen | Get a key | Skaffa nyckel | |
| Suchindizes Dritter | third-party search indexes | sökindex från tredje part | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Aktivera webbsökning? / Jag förstår, aktivera | |
| Web an | Web on | Webb på | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Material: / Webb: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Inga webbträffar | |
| Websuche nicht verfügbar | Web search unavailable | Webbsökning inte tillgänglig | |
| Quellen: | Sources: | Källor: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | åtkomst (kontrollera) | |
| Trotzdem speichern | Save anyway | Spara ändå | |
| Nicht gespeichert: … | Not saved: … | Inte sparat: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | sparat men inte kontrollerat | |
| Tavily-Konto öffnen | Open Tavily account | Öppna Tavily-kontot | |
| Einstellungen der Websuche | Web search settings | Inställningar för webbsökning | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Öppna inställningar | |
| Im Internet suchen nach | Search the web for | Sök på webben efter | |
| Suchtext | search text | söktext | |
| Web: Titel | Web: title | Web: rubrik | „Web:“ in allen Sprachen gleich (Export) |
| Quellen aus dem Internet | Sources from the web | Källor från webben | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | hämtad … | |
| Websuche nach „…“ | Web search for “…” | Webbsökning efter ”…” | |
