## Dänisch (da)

Verbindliche Begriffe und Regeln für die dänische Oberfläche (da-DK). Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus der deutschen und der englischen Fassung (Bedeutung des Deutschen, Knappheit des Englischen). Wer einen Begriff hier findet, nimmt genau diese Form – auch in Meldungen, die einen Knopf nur nennen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Direkte Anrede mit „du“, klein geschrieben („Vælg en fil“, „din konto“), wie im Microsoft-Styleguide für Dänisch und in Windows 11/Office. Kein „De“ (veraltet, steif). Wo es knapper ist, unpersönlich oder im Passiv („Filen blev gemt.“, „Filen kunne ikke åbnes.“). |
| Groß-/Kleinschreibung | Nur Satzanfang groß (*sentence case*) bei Knöpfen, Menüs, Überschriften, Reitern („Åbn fil…“, „Test forbindelse“). Sprachen, Wochentage, Monate klein („dansk“, „mandag“, „juli“). Produktnamen wie im Original. |
| Knöpfe und Menübefehle | Imperativ wie in Windows/Office: „Gem“, „Annuller“, „Slet“, „Åbn fil…“, „Opret huskekort“. Abschnittsnamen als Substantiv („Indstillinger“, „Udseende“, „Eksport“). Laufende Vorgänge: „Gemmer…“, „Genererer svar…“. Fragen in Dialogtiteln: „Slet profilen?“, „Slå websøgning til?“. Imperativ ohne Akzent außer wo nötig zur Unterscheidung („Eksportér“, „Kopiér“ wie Microsoft). |
| Komposita | Zusammenschreiben („datatabel“, „lydfil“, „offlinestemme“, „systemstemme“, „websøgning“). Mit Abkürzungen, Produktnamen oder Ziffern mit Bindestrich: „AI-model“, „API-nøgle“, „PDF-fil“, „MP3-eksport“, „Gemini-nøgle“. |
| Bestimmtheit und Platzhalter | Dänisch hängt den bestimmten Artikel an („filen“, „profilen“). Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) stehen in Anführungszeichen oder hinter Doppelpunkt, nie mit angehängter Endung („Profilen »{name}« …“, „Fil: {file}“). Genitiv-s an Platzhaltern vermeiden („for {provider}“ statt „{provider}s“). |
| Anführungszeichen | **»…«** (nach innen zeigende Guillemets, U+00BB/U+00AB), dänischer Buchstandard und von Dansk Sprognævn empfohlen. Verschachtelt ’…’ (U+2019) – nicht ›…‹, weil › in Menüpfaden steht. Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Gedankenstrich als Halbgeviertstrich mit Leerzeichen („StudyScope – om“). Zahl und Einheit mit (geschütztem) Leerzeichen („5 MB“, „3 s“); Prozent mit Leerzeichen („50 %“, CLDR da). |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Åbn fil…“, „Gemmer…“). |
| Zahlen | Kultur da-DK: Dezimalkomma, Tausenderpunkt („1.000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR da) | Genau `one` und `other`. Beispiel: `{count, plural, one {# dias} other {# dias}}`, `{count, plural, one {# fil} other {# filer}}`. Kein `=1` statt `one`. |
| Abkürzungen | z. B. → „f.eks.“, ca. → „ca.“, ggf. → „evt.“ bzw. „om nødvendigt“, inkl. → „inkl.“, usw. → „osv.“, d. h. → „dvs.“, max./min. → „maks.“/„min.“. Lieber ausschreiben, wo Platz ist. |
| Einheiten | Wie im dänischen Explorer: „kB“, „MB“, „GB“; Zeit „s“, „min“, „t“ (Stunden). |
| Tastennamen | Wie im dänischen Windows (Microsoft-Terminologie): Ctrl, Alt, Esc, Tab, Enter, Home, End, Page Up, Page Down, Delete bleiben; „Skift“ für Umschalt, „Mellemrum“ für die Leertaste, Pfeiltasten „Venstre pil/Højre pil/Pil op/Pil ned“. Kombinationen wie im Original: „Ctrl+B“, „Ctrl + musehjul“. |
| KI erzeugt etwas | „opret“/„generér“ für Knöpfe („Opret mindmap“), Status „Genererer…“, „Generér igen“ für erneutes Erzeugen |
| Benutzer legt etwas an | „opret“ („Opret profil“, „Ny profil…“) |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Immer das typografische ’ (U+2019), nie das gerade ' – ein gerades ' vor { } # \| würde den Text als ICU-Literal verschlucken. |
| Länge | Dänisch ist etwa so lang wie Deutsch, oft kürzer. Knöpfe, Reiter, Statusleiste so kurz wie möglich. |

### Tasten

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Skift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Mellemrum | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | Venstre pil/Højre pil | |
| Doppelklick | double-click | dobbeltklik | Anweisung: „Dobbeltklik“ |
| Mausrad | mouse wheel | musehjul | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („PDF-fil“, „eksport til PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „credits“ von Tavily.

### Allgemeine Oberfläche

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Indstillinger | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / emne | |
| Themengebiet | subject area | emneområde | |
| Neues Profil… | New profile… | Ny profil… | |
| Datei öffnen… | Open file… | Åbn fil… | |
| Hilfe | Help | Hjælp | |
| Über StudyScope | About StudyScope | Om StudyScope | |
| StudyScope unterstützen | Support StudyScope | Støt StudyScope | |
| Anwendung schließen | Exit | Afslut | |
| Reiter | tab | fane | |
| Zoom (der Oberfläche) | zoom | zoom | „Zoomniveau“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Zoom ind / Zoom ud | |
| Standardgröße | default size | standardstørrelse | |
| » Mehr | » More | » Mere | |
| Seitenleiste | sidebar | sidepanel | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Skjul/vis sidepanelet | |
| Statusleiste | status bar | statuslinje | |
| Menü | menu | menu | |
| Fenster | window | vindue | |
| Vollbild | full screen | fuld skærm | |
| Vortragsmodus | presentation mode | præsentationstilstand | |
| Ansicht | view | visning | |
| Abschnitt | section | sektion | |
| Darstellung | Appearance | Udseende | |
| Farbschema | Color scheme | Farvetema | |
| Hell / Dunkel / System | Light / Dark / System | Lyst / Mørkt / System | „Wie System“ → „Som systemet“ |
| Zurzeit: | Currently: | Aktuelt: | |
| Sprache | Language | Sprog | |
| Oberfläche | interface | brugerflade | |
| Profil „Standard“ (Anzeige) | Default | Standard | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse | AI output language | Sprog for AI-resultater | „Wie Oberfläche“ → „Som brugerfladen“, „Wie Unterlagen“ → „Som materialet“ |
| Übersetzungsfehler melden | Report a translation error | Rapportér oversættelsesfejl | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Gem | |
| Abbrechen | Cancel | Annuller | |
| Schließen | Close | Luk | |
| Übernehmen | Apply | Anvend | |
| Löschen | Delete | Slet | |
| Umbenennen | Rename | Omdøb | |
| Bearbeiten | Edit | Rediger | |
| Hinzufügen | Add | Tilføj | |
| Exportieren / Export | Export | Eksportér / Eksport | Knopf / Abschnitt |
| Drucken / PDF | Print / PDF | Udskriv / PDF | |
| Kopieren | Copy | Kopiér | |
| Senden | Send | Send | |
| Erneut versuchen | Try again | Prøv igen | |
| Weiter / Zurück | Next / Back | Næste / Tilbage | |
| Fertig | Done | Færdig | |
| Alle an / Alle aus | Select all / Clear all | Alle / Ingen | kurz, Platz in der Seitenleiste |
| Aufklappen / Zuklappen | Expand / Collapse | Udvid / Skjul | |
| Im Browser öffnen | Open in browser | Åbn i browseren | |
| Meldung schließen | Dismiss message | Luk meddelelsen | |
| Technische Details | Technical details | Tekniske detaljer | |

### Meldungen

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Bemærk | |
| Tipp | Tip | Tip | |
| Warnung | Warning | Advarsel | |
| Fehler | Error | Fejl | |
| Fehler beim … | Could not … | … kunne ikke … | „Filen kunne ikke gemmes.“ |
| … wurde abgebrochen. | … was canceled. | … blev annulleret. | |
| … erfolgreich gespeichert | … saved | … blev gemt | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Markér mindst ét dokument til venstre. | |
| nicht verfügbar | not available | ikke tilgængelig | |

### KI-Anbindung

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | in dänischer Software üblich („AI-model“) |
| KI-Modell | AI model | AI-model | |
| Chat-KI | chat AI | chat-AI | |
| Anbieter | provider | udbyder | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Simuleret AI (testtilstand) | |
| Lokal | local | lokal | „Ollama (lokal)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Brugerdefineret (OpenAI-kompatibel) | |
| API-Schlüssel | API key | API-nøgle | |
| Endpunkt / Server-Adresse | endpoint / server URL | slutpunkt / serveradresse | |
| Modelle suchen | Find models | Find modeller | |
| Modelle online abrufen | Fetch models online | Hent modeller online | |
| Speichern & Verbinden | Save & connect | Gem og forbind | |
| Verbindung testen | Test connection | Test forbindelse | |
| Zeitüberschreitung | timeout | timeout | „tidsgrænsen blev overskredet“ im Satz |
| Kontingent | quota | kvote | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope tænker… | |
| Antwortet … | Answering… | Svarer… | |
| Schlüsselbund (Linux) | keyring | nøglering | wie im dänischen GNOME |

### Dokumente und Chat

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokument / dokumenter | |
| aktivierte / angehakte Dokumente | selected documents | markerede dokumenter | |
| fehlt (Datei nicht gefunden) | missing | mangler | |
| Unterlagen | materials | materiale | „dit materiale“ |
| Textstelle(n) | passage(s) | tekststykke / tekststykker | |
| Auszüge | excerpts | uddrag | |
| Quelle / Quelldokumente | source / source documents | kilde / kildedokumenter | |
| Chat & Fragen | Chat & questions | Chat og spørgsmål | |
| Gesprächsverlauf | conversation history | samtalehistorik | |
| Chat-Protokoll | chat log | chatlog | |
| Sie / Assistent (KI) | You / Assistant (AI) | Du / Assistent (AI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Nyttigt / Ikke nyttigt | |

### Lernen

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Huskekort | |
| Karteikarte(n) | flashcard(s) | huskekort | Plural gleich; kurz „kort“ |
| Stapel | deck | bunke | |
| Lernstand | learning progress | læringsstatus | |
| Vorderseite / Rückseite | front / back | forside / bagside | |
| Umdrehen | Flip | Vend | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Vidste det / Vidste det ikke | |
| Mindmap | mind map | mindmap | Plural „mindmaps“ |
| Ast / Hauptast | branch / main branch | gren / hovedgren | |
| Knoten | node | node | |
| Thema / Unterthema | topic / subtopic | emne / underemne | |
| Im Chat erklären lassen | Explain in chat | Forklar i chatten | |
| Präsentation | presentation | præsentation | |
| Folie(n) | slide(s) | dias | wie PowerPoint da (Plural gleich) |
| Titelfolie | title slide | titeldias | wie PowerPoint da |
| Stichpunkt(e) | bullet point(s) | punkt / punkter | |
| Sprechernotizen | speaker notes | noter | wie PowerPoint da („Noter“) |
| Quiz | quiz | quiz | Plural „quizzer“ |
| Frage / Antwort | question / answer | spørgsmål / svar | |
| Fragenpool | question pool | spørgsmålsbank | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | ét svar / flere svar | |
| Wahr / Falsch | True / False | Sandt / Falsk | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Rigtigt / Forkert | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | øvetilstand / eksamenstilstand | |
| Falsche wiederholen | Retry incorrect | Gentag forkerte | |
| Ergebnis / Verlauf | result / history | resultat / historik | |

### Datentabelle und Bericht

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | datatabel | |
| Zeile / Spalte | row / column | række / kolonne | |
| Zelle | cell | celle | |
| Kopfzeile | header row | overskriftsrække | |
| Sortieren / Filter | sort / filter | sortér / filter | |
| Weitere Zeilen ergänzen | Add more rows | Tilføj flere rækker | |
| Vorlage | template | skabelon | |
| Zeitleiste | timeline | tidslinje | |
| Bericht(e) | report(s) | rapport / rapporter | |
| Studio-Inhalte einbetten | Embed studio content | Indlejr studieindhold | |
| Zusammenfassung | summary | resumé | |
| Begriffe / Glossar | terms / glossary | begreber / ordliste | |
| Merksatz | key takeaway | husk | Überschrift „Husk“ |
| Selbsttest | self-test | test dig selv | |
| Eigene Vorgabe | Custom instructions | Egne instruktioner | |
| Ihre Vorgabe | Your instructions | Dine instruktioner | |
| Quelle (Spalte) | source | Kilde | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Baseret på: … | |
| Lernübersicht | Study guide | Studieguide | |
| Eingebettet | Embedded | Indlejret | |
| Wiederholung (doppelte Zeile) | duplicate | dublet | |

### Audio und Video

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | lydresumé | |
| Sprachausgabe | Text-to-speech | Oplæsning | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | systemstemme | |
| Offline-Stimme | offline voice | offlinestemme | „Konfigurer offlinestemme“, „Administrer offlinestemme“ |
| Stimme / Stimmen | voice / voices | stemme / stemmer | |
| Sprecher / Sprecherin | speaker / narrator | taler / fortæller | „Sprecherin“ → „Fortæller“ |
| Moderatorin / Experte | host / expert | vært / ekspert | |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Resumé / Podcastsamtale / Kort briefing | nur Anzeige |
| kurz / mittel / lang | short / medium / long | kort / mellem / lang | |
| Schwerpunkt | focus | fokus | |
| Skript | script | manuskript | |
| Beitrag | episode | indslag | |
| Abschnitt (Skript) | segment | segment | |
| Audiodatei | audio file | lydfil | |
| Tonspur | audio track | lydspor | |
| Wiedergabe / Abspielen | playback / play | afspilning / afspil | |
| Tempo | speed | hastighed | |
| Erklärvideo | explainer video | forklaringsvideo | |
| Videoübersicht | video overview | videooversigt | |
| Szene(n) | scene(s) | scene / scener | |
| Sprechtext(e) | narration | speak | „speaktekst“ in Zusammensetzungen |
| vertont | narrated | med speak | |
| zusammensetzen (Audio) | combine | sammensæt | |
| veraltet | outdated | forældet | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | estimat / varighed / pris | |
| Einführungspreis | introductory price | introduktionspris | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region | Settings › Time & language › Language & region | Indstillinger › Tid og sprog › Sprog og område | Windows 11 da |
| Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Tid og sprog › Tale › Administrer stemmer › Tilføj stemmer | Windows 11 da – bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | »Tekst-til-tale« | Name der Sprachfunktion in Windows da |
| kostenlose Stufe | free tier | gratisniveau | Gemini |
| Audiodatei erzeugen | Generate audio file | Opret lydfil | |
| Audio zusammensetzen | Combine audio | Sammensæt lyd | |
| pausiert | paused | sat på pause | |

### Installationsprogramm

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | installationsprogram / guide | |
| Installationsordner / Zielordner | installation folder / destination folder | installationsmappe / destinationsmappe | |
| Standardordner | default folder | standardmappe | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | genvej i menuen Start / genvej på skrivebordet | |
| Eintrag im Anwendungsmenü | application menu entry | post i programmenuen | Linux |
| Benutzerdaten | user data | brugerdata | |
| Neuinstallation / Update | new installation / update | ny installation / opdatering | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Installer / Opdater / Afinstaller | |
| Fertig stellen | Finish | Udfør | |
| Fertig (Schritt) | Done | Færdig | |
| StudyScope deinstallieren | Uninstall StudyScope | Afinstaller StudyScope | |
| Endgültig löschen | Delete permanently | Slet permanent | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Indstillinger → Apps → Installerede apps | Windows 11 da |
| Entwickler-Build | developer build | udviklerversion | |
| „… %“ | „…%“ | „… %“ | mit Leerzeichen wie CLDR da |

### Exporte

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Indhold | |
| F: / A: | Q: / A: | S: / Sv: | Spørgsmål / Svar |
| Lösung / Lösungen | Solution / Solutions | Løsning / Løsninger | |
| Prüfen | Check | Tjek | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Rigtigt! / Desværre forkert. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (flere svar er rigtige) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Udvid alle / Skjul alle | |
| Alle umdrehen | Flip all | Vend alle | |
| Erstellt mit StudyScope | Created with StudyScope | Oprettet med StudyScope | |
| erstellt am … | created … | oprettet … | |
| Quellen: … | Sources: … | Kilder: … | |
| vertont mit … | narrated with … | speak: … | |
| mit Ton / ohne Ton | with sound / without sound | med lyd / uden lyd | |
| Sprechtexte je Folie | Narration per slide | Speak pr. dias | |
| Vorige / Nächste Folie | Previous / Next slide | Forrige / Næste dias | |
| Leertaste / Pos1 / Ende | Space / Home / End | Mellemrum / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | »StudyScope Spørgsmål« | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | »Titel«, »Sidefod«, »Diasnummer« | wie im dänischen PowerPoint |

### Websuche

| Deutsch | Englisch | Dänisch | Hinweis |
|---|---|---|---|
| Websuche | web search | websøgning | Abschnitt „🌐 Websøgning“ |
| Suchdienst | search provider | søgetjeneste | |
| Kein Suchdienst | No search provider | Ingen søgetjeneste | |
| Auch im Internet suchen | Also search the web | Søg også på nettet | |
| Treffer (der Suche) | result(s) | resultat / resultater | |
| Web-Quelle | web source | webkilde | |
| Suchanfrage | search query | søgeforespørgsel | |
| Instanz (SearXNG) | instance | instans | |
| Metasuchmaschine | metasearch engine | metasøgemaskine | |
| Kontingent / Monatskontingent | quota / monthly quota | kvote / månedskvote | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | forbrugsgrænse (pay-as-you-go) | |
| Credit | credit | credit / credits | nicht übersetzen |
| Schlüssel holen | Get a key | Hent nøgle | |
| Suchindizes Dritter | third-party search indexes | søgeindeks fra tredjeparter | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Slå websøgning til? / Forstået, slå til | |
| Web an | Web on | Web til | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Materiale: / Web: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Ingen webresultater | |
| Websuche nicht verfügbar | Web search unavailable | Websøgning ikke tilgængelig | |
| Quellen: | Sources: | Kilder: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | adgang (tjek) | |
| Trotzdem speichern | Save anyway | Gem alligevel | |
| Nicht gespeichert: … | Not saved: … | Ikke gemt: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | gemt, men ikke tjekket | |
| Tavily-Konto öffnen | Open Tavily account | Åbn Tavily-konto | |
| Einstellungen der Websuche | Web search settings | Indstillinger for websøgning | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Åbn indstillinger | |
| Im Internet suchen nach | Search the web for | Søg på nettet efter | |
| Suchtext | search text | søgetekst | |
| Web: Titel | Web: title | Web: titel | „Web:“ in allen Sprachen gleich (Export) |
| Quellen aus dem Internet | Sources from the web | Kilder fra nettet | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | hentet … | |
| Websuche nach „…“ | Web search for “…” | Websøgning efter »…« | |
