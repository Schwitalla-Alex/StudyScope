## Griechisch (el)

Glossar Deutsch → Englisch → Griechisch (Griechenland, el-GR) für die Oberfläche von StudyScope. Grundlage ist `docs/i18n-glossar.md`; die griechischen Texte entstehen aus den englischen `.resx`-Dateien. Verbindlich: Wer einen Begriff hier findet, nimmt genau diese Form – auch in Meldungen, die den Begriff nur erwähnen (Knopf und Meldung müssen übereinstimmen).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend die **höfliche Mehrzahl (εσείς)**: „Επιλέξτε …“, „Ελέγξτε …“, „Πληκτρολογήστε …“ – wie im griechischen Windows und im Microsoft-Styleguide für Griechisch. Direkt und knapp wie im Englischen: kein „Παρακαλώ“ in jeder Meldung; nur wenn der Benutzer etwas außerhalb der App tun muss. |
| Knöpfe, Menüs, Befehle | **Substantiv** (Verbalnomen) wie in Windows/Office auf Griechisch: „Αποθήκευση“, „Άκυρο“, „Κλείσιμο“, „Διαγραφή“, „Δοκιμή σύνδεσης“, „Δημιουργία καρτών“. Anweisungen in Meldungen dagegen im **Imperativ Mehrzahl**: „Επιλέξτε τουλάχιστον ένα έγγραφο.“ |
| Groß-/Kleinschreibung | *Sentence case*: nur das erste Wort groß. Großgeschrieben nur Produktnamen und „StudyScope“. Wörter ganz in Großbuchstaben (selten) **ohne Tonos**; ein großer Anfangsbuchstabe behält den Tonos („Άκυρο“, „Ώρα και γλώσσα“). |
| Rechtschreibung | Monotonisches System mit Tonos und Dialytika (ϊ, ΐ). Schluss-ς beachten. |
| Fragezeichen | Griechisches Fragezeichen **„;“** (als U+003B geschrieben – U+037E wird bei Unicode-Normalisierung ohnehin zu U+003B). Kein „?“ in griechischem Text. |
| Hochpunkt | „·“ (U+00B7, entspricht dem griechischen Ano teleia) für Semikolon-Funktion; in UI-Texten sparsam, meist Punkt oder Komma. |
| Anführungszeichen | **« … »** ohne Leerzeichen innen. Zitat im Zitat: “…”. Nie "…" oder „…“. |
| Auslassungszeichen | „…“ als ein Zeichen (U+2026), direkt am Wort: „Άνοιγμα αρχείου…“, „Το StudyScope σκέφτεται…“. |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › usw. unverändert an derselben Stelle. |
| Dienstname als Platzhalter | `{provider}` steht ohne Artikel am Satzanfang mit Doppelpunkt („{provider}: σφάλμα (HTTP …)“) oder in Klammern („Το αποθηκευμένο κλειδί ({provider}) …“), weil Dienstnamen verschiedenes Genus haben und `Llm_ProviderCustom` („Προσαρμοσμένη υπηρεσία ΤΝ“) selbst ein Nomen ist. |
| Genus / Platzhalter | Artikel, Kasus und Partizipien nie vom eingesetzten Wert abhängig machen: Bezugswort voranstellen oder Doppelpunkt verwenden („Το αρχείο αποθηκεύτηκε: {path}“, „Η αναφορά «{title}» αποθηκεύτηκε.“). Keine Formen wie „αποθηκευμένο/-η“. |
| Mehrzahl (CLDR) | Kategorien **one / other**: `{count, plural, one {# διαφάνεια} other {# διαφάνειες}}`. `one` gilt nur für 1; 0 ist `other` („0 διαφάνειες“). Nie `=1` statt `one`. |
| Zahlen, Datum, Uhrzeit | Nur über die Kultur (`CurrentCulture`). el-GR: Tausender mit Punkt („1.000“), Dezimalkomma, Datum „1/12/2026“. |
| Prozent | Ohne Leerzeichen: „50%“ (wie Windows und Microsoft-Styleguide Griechisch). |
| Einheiten | MB, kB, GB wie im griechischen Windows-Explorer (lateinisch). Minuten „λεπ.“, Sekunden „δευτ.“ (übliche griechische Abkürzungen); „ca.“ → „περ.“ (περίπου). |
| Abkürzungen | z. B. → **π.χ.**; ca. → **περίπου/περ.**; ggf. → **αν χρειάζεται**; inkl. → **συμπεριλαμβανομένου**; usw. → **κ.λπ.**; Nr. → **αρ.** |
| KI erzeugt etwas | **δημιουργία / δημιουργώ** („Δημιουργία καρτών“, „Δημιουργία νοητικού χάρτη“). |
| Benutzer legt etwas an | ebenfalls **δημιουργία** („Δημιουργία προφίλ“). |
| Erneut durch die KI | **Αναδημιουργία**. |
| Apostroph | Nur typografisch ’ (U+2019), z. B. „σ’ αυτό“; nie das gerade ' (würde vor { } # den Text als ICU-Literal verschlucken). |
| Länge | Griechisch ist ca. 20–35 % länger als Englisch. Knöpfe, Reiter und Statusleiste so kurz wie möglich, lieber kurzes Synonym. |

### Tasten

Griechische Tastaturen sind lateinisch beschriftet; das griechische Windows nennt die Tasten mit ihren englischen Namen (Ausnahme: Leertaste).

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Διάστημα | „πλήκτρο διαστήματος“ in Fließtext |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | αριστερό/δεξί βέλος | |
| Doppelklick | double-click | διπλό κλικ | „Διπλό κλικ για επεξεργασία“ |
| Mausrad | mouse wheel | ροδέλα του ποντικιού | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Συν / Ctrl + Πλην | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, Gemini TTS, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint, Visual C++.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON.
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen, gespeicherter Spaltenname „Quelle“, Profilname „Standard“ – nur die Anzeige wird übersetzt.
- **Kennungen:** `[W1]`, `Web:` in der Quellspalte, „Web“ als Wort („αναζήτηση στο web“, wie Microsoft Griechisch).

### Allgemeine Oberfläche

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Ρυθμίσεις | wie Windows |
| Profil | profile | προφίλ | unveränderlich |
| Profil / Thema | Profile / topic | Προφίλ / θέμα | |
| Profil „Standard“ (Anzeige) | Default | Προεπιλογή | gespeichert bleibt „Standard“ |
| Themengebiet | subject area | γνωστικό αντικείμενο | |
| Neues Profil… | New profile… | Νέο προφίλ… | |
| Datei öffnen… | Open file… | Άνοιγμα αρχείου… | |
| Hilfe | Help | Βοήθεια | |
| Über StudyScope | About StudyScope | Πληροφορίες για το StudyScope | |
| StudyScope unterstützen | Support StudyScope | Υποστήριξη του StudyScope | |
| Übersetzungsfehler melden | Report a translation error | Αναφορά σφάλματος μετάφρασης | |
| Anwendung schließen | Exit | Έξοδος | |
| Reiter | tab | καρτέλα | |
| Zoom (der Oberfläche) | zoom | ζουμ | „Ζουμ περιβάλλοντος“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Μεγέθυνση / Σμίκρυνση | |
| Standardgröße | default size | Προεπιλεγμένο μέγεθος | |
| » Mehr | » More | » Περισσότερα | |
| Seitenleiste | sidebar | πλαϊνή γραμμή | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Σύμπτυξη/ανάπτυξη πλαϊνής γραμμής | |
| Statusleiste | status bar | γραμμή κατάστασης | |
| Menü | menu | μενού | |
| Fenster | window | παράθυρο | |
| Vollbild | full screen | πλήρης οθόνη | |
| Vortragsmodus | presentation mode | λειτουργία παρουσίασης | |
| Ansicht | view | προβολή | |
| Abschnitt | section | ενότητα | |
| Darstellung | Appearance | Εμφάνιση | |
| Farbschema | Color scheme | Θέμα χρωμάτων | |
| Hell / Dunkel / System | Light / Dark / System | Ανοιχτό / Σκούρο / Όπως το σύστημα | neutral zu „θέμα“ |
| Zurzeit: | Currently: | Τρέχον: | |
| Sprache | Language | Γλώσσα | |
| Oberfläche | interface | περιβάλλον εργασίας | kurz „περιβάλλον“ |
| Sprache der KI-Ergebnisse | language of AI results | γλώσσα αποτελεσμάτων ΤΝ | „Όπως το περιβάλλον“ / „Όπως τα έγγραφα“ |

### Knöpfe und Aktionen

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Αποθήκευση | |
| Abbrechen | Cancel | Άκυρο | Abbruch eines Vorgangs: „Ακύρωση“ |
| Schließen | Close | Κλείσιμο | |
| Übernehmen | Apply | Εφαρμογή | |
| Löschen | Delete | Διαγραφή | |
| Umbenennen | Rename | Μετονομασία | |
| Bearbeiten | Edit | Επεξεργασία | |
| Hinzufügen | Add | Προσθήκη | |
| Exportieren / Export | Export | Εξαγωγή | |
| Drucken / PDF | Print / PDF | Εκτύπωση / PDF | |
| Kopieren | Copy | Αντιγραφή | |
| Senden | Send | Αποστολή | |
| Erneut versuchen | Try again | Επανάληψη | Meldung: „Δοκιμάστε ξανά.“ |
| Weiter / Zurück | Next / Back | Επόμενο / Πίσω | |
| Fertig | Done | Τέλος | |
| Alle an / Alle aus | Select all / Clear all | ✓ Όλα / ✕ Κανένα | kurz (Lehre Welle 1) |
| Aufklappen / Zuklappen | Expand / Collapse | Ανάπτυξη / Σύμπτυξη | |
| Im Browser öffnen | Open in browser | Άνοιγμα σε πρόγραμμα περιήγησης | |
| Meldung schließen | Dismiss message | Απόκρυψη μηνύματος | |
| Technische Details | Technical details | Τεχνικές λεπτομέρειες | |
| Herunterladen | Download | Λήψη | wie Windows |
| Entfernen | Remove | Κατάργηση | „Διαγραφή“ bleibt für Löschen |
| Erneut prüfen | Check again | Επανέλεγχος | |

### Meldungen

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Σημείωση | |
| Tipp | Tip | Συμβουλή | |
| Warnung | Warning | Προειδοποίηση | |
| Fehler | Error | Σφάλμα | |
| Fehler beim … | Could not … | Δεν ήταν δυνατή η … | „Δεν ήταν δυνατή η αποθήκευση του αρχείου: {0}“ |
| … wurde abgebrochen. | … was canceled. | … ακυρώθηκε. | |
| … erfolgreich gespeichert | … saved | … αποθηκεύτηκε | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Επιλέξτε τουλάχιστον ένα έγγραφο στα αριστερά. | |
| nicht verfügbar | not available | μη διαθέσιμο | |

### KI-Anbindung

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| KI | AI | ΤΝ | Τεχνητή Νοημοσύνη, wie Microsoft Griechisch; ohne Punkte |
| KI-Modell | AI model | μοντέλο ΤΝ | Abschnitt „🤖 Μοντέλο ΤΝ“ |
| Chat-KI | chat AI | ΤΝ συνομιλίας | |
| Anbieter | provider | πάροχος | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Εικονική ΤΝ (λειτουργία δοκιμής) | |
| Lokal | local | τοπικά | „Ollama (τοπικά)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Προσαρμοσμένο (συμβατό με OpenAI) | |
| API-Schlüssel | API key | κλειδί API | |
| Endpunkt / Server-Adresse | endpoint / server URL | τελικό σημείο / διεύθυνση διακομιστή | |
| Modelle suchen | Find models | Εύρεση μοντέλων | |
| Modelle online abrufen | Fetch models online | Λήψη μοντέλων online | |
| Speichern & Verbinden | Save & connect | Αποθήκευση και σύνδεση | |
| Verbindung testen | Test connection | Δοκιμή σύνδεσης | |
| Zeitüberschreitung | timeout | λήξη χρονικού ορίου | |
| Kontingent | quota | όριο χρήσης | |
| StudyScope denkt nach … | StudyScope is thinking… | Το StudyScope σκέφτεται… | |
| Antwortet … | Answering… | Απάντηση… | |
| Schlüsselbund | keyring | κλειδοθήκη | Linux Secret Service |
| entsperren / gesperrt | unlock / locked | ξεκλείδωμα / κλειδωμένη | |

### Dokumente und Chat

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | έγγραφο / έγγραφα | |
| aktivierte / angehakte Dokumente | selected documents | επιλεγμένα έγγραφα | |
| fehlt (Datei nicht gefunden) | missing | λείπει | |
| Unterlagen | materials | υλικό | Sammelbegriff, Einzahl: „βάσει του υλικού μου“; nie „έγγραφα“ (Verwechslung) |
| Textstelle(n) | passage(s) | απόσπασμα / αποσπάσματα | |
| Auszüge | excerpts | αποσπάσματα | |
| Quelle / Quelldokumente | source / source documents | πηγή / έγγραφα προέλευσης | |
| Chat & Fragen | Chat & questions | Συνομιλία | Reitername bewusst kurz |
| Gesprächsverlauf | conversation history | ιστορικό συνομιλίας | |
| Chat-Protokoll | chat log | αρχείο συνομιλίας | Knopf „Protokoll exportieren“: „Εξαγωγή συνομιλίας“ |
| Sie / Assistent (KI) | You / Assistant (AI) | Εσείς / Βοηθός (ΤΝ) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Χρήσιμο / Μη χρήσιμο | |

### Lernen

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Κάρτες μελέτης | |
| Karteikarte(n) | flashcard(s) | κάρτα / κάρτες | ausführlich „κάρτα μελέτης“ |
| Stapel | deck | τράπουλα | wie Anki auf Griechisch |
| Lernstand | learning progress | πρόοδος μελέτης | |
| Vorderseite / Rückseite | front / back | μπροστινή / πίσω όψη | |
| Umdrehen | Flip | Αναστροφή | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Το ήξερα / Δεν το ήξερα | |
| Mindmap | mind map | νοητικός χάρτης | Reiter „Νοητικός χάρτης“ |
| Ast / Hauptast | branch / main branch | κλάδος / κύριος κλάδος | |
| Knoten | node | κόμβος | |
| Thema / Unterthema | topic / subtopic | θέμα / υποθέμα | |
| Im Chat erklären lassen | Explain in chat | Εξήγηση στη συνομιλία | |
| Präsentation | presentation | παρουσίαση | |
| Folie(n) | slide(s) | διαφάνεια / διαφάνειες | wie PowerPoint |
| Titelfolie | title slide | διαφάνεια τίτλου | |
| Stichpunkt(e) | bullet point(s) | κουκκίδα / κουκκίδες | |
| Sprechernotizen | speaker notes | σημειώσεις ομιλητή | wie PowerPoint |
| Quiz | quiz | κουίζ | unveränderlich |
| Frage / Antwort | question / answer | ερώτηση / απάντηση | |
| Fragenpool | question pool | δεξαμενή ερωτήσεων | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | μία επιλογή / πολλαπλή επιλογή | |
| Wahr / Falsch | True / False | Σωστό / Λάθος | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Σωστό / Λάθος | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | λειτουργία εξάσκησης / λειτουργία εξέτασης | |
| Falsche wiederholen | Retry incorrect | Επανάληψη λαθών | |
| Ergebnis / Verlauf | result / history | αποτέλεσμα / ιστορικό | |

### Datentabelle und Bericht

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | πίνακας δεδομένων | Reiter „Πίνακας δεδομένων“ |
| Zeile / Spalte | row / column | γραμμή / στήλη | |
| Zelle | cell | κελί | |
| Kopfzeile | header row | γραμμή κεφαλίδας | |
| Sortieren / Filter | sort / filter | ταξινόμηση / φίλτρο | |
| Weitere Zeilen ergänzen | Add more rows | Προσθήκη γραμμών | |
| Vorlage | template | πρότυπο | |
| Zeitleiste | timeline | χρονολόγιο | Vorlage |
| Bericht(e) | report(s) | αναφορά / αναφορές | |
| Studio-Inhalte einbetten | Embed studio content | Ενσωμάτωση περιεχομένου studio | |
| Zusammenfassung | summary | σύνοψη | |
| Begriffe / Glossar | terms / glossary | όροι / γλωσσάριο | |
| Merksatz | key takeaway | Να θυμάστε | |
| Selbsttest | self-test | αυτοαξιολόγηση | |
| Eigene Vorgabe | Custom instructions | Προσαρμοσμένες οδηγίες | |
| Ihre Vorgabe | Your instructions | Οι οδηγίες σας | |
| Quelle (Spalte) | source | Πηγή | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Βάση: … | |
| Lernübersicht | Study guide | Οδηγός μελέτης | |
| Zusammenfassung / Briefing | Summary / briefing | Σύνοψη / ενημέρωση | |
| Eingebettet | Embedded | Ενσωματωμένο | |
| Wiederholung (doppelte Zeile) | duplicate | διπλότυπο | |

### Audio und Video

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | σύνοψη ήχου | |
| Sprachausgabe | Text-to-speech | Εκφώνηση | kurz; Windows-Funktion heißt „Κείμενο σε ομιλία“ |
| Systemstimme | system voice | φωνή συστήματος | |
| Offline-Stimme | offline voice | φωνή εκτός σύνδεσης | „💻 Φωνή εκτός σύνδεσης (Piper)“ |
| Stimme / Stimmen | voice / voices | φωνή / φωνές | |
| Sprecher / Sprecherin | speaker / narrator | ομιλητής / αφηγήτρια | „Sprecherin“ → „Αφηγήτρια“ |
| Moderatorin / Experte | host / expert | παρουσιάστρια / ειδικός | |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Σύνοψη / Συζήτηση podcast / Σύντομη ενημέρωση | nur Anzeige |
| kurz / mittel / lang | short / medium / long | σύντομο / μεσαίο / μεγάλο | |
| Schwerpunkt | focus | εστίαση | |
| Skript | script | σενάριο | |
| Beitrag | episode | επεισόδιο | |
| Abschnitt (Skript) | segment | τμήμα | |
| Audiodatei | audio file | αρχείο ήχου | |
| Tonspur | audio track | κομμάτι ήχου | |
| Wiedergabe / Abspielen | playback / play | αναπαραγωγή | |
| Tempo | speed | ταχύτητα | |
| Erklärvideo | explainer video | επεξηγηματικό βίντεο | |
| Videoübersicht | video overview | επισκόπηση βίντεο | |
| Szene(n) | scene(s) | σκηνή / σκηνές | |
| Sprechtext(e) | narration | κείμενο αφήγησης | kurz „αφήγηση“ |
| vertont | narrated | με αφήγηση | |
| zusammensetzen (Audio) | combine | συνένωση | |
| veraltet | outdated | παρωχημένο | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | εκτίμηση / διάρκεια / κόστος | |
| Einführungspreis | introductory price | εισαγωγική τιμή | |
| Sprachausgabe (Option) | text-to-speech option | επιλογή εκφώνησης | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Ρυθμίσεις › Ώρα και γλώσσα › Γλώσσα και περιοχή › Επιλογές γλώσσας | Windows 11 el; bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Ώρα και γλώσσα › Ομιλία › Διαχείριση φωνών › Προσθήκη φωνών | bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | «Κείμενο σε ομιλία» | Funktion des Sprachpakets |
| kostenlose Stufe | free tier | δωρεάν βαθμίδα | Gemini |
| Audiodatei erzeugen | Generate audio file | Δημιουργία αρχείου ήχου | |
| Audio zusammensetzen | Combine audio | Συνένωση ήχου | |
| pausiert | paused | σε παύση | |
| Visual-C++-Laufzeit | Visual C++ runtime | χρόνος εκτέλεσης Visual C++ | |
| Probe | Test | Δοκιμή | |

### Installationsprogramm

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | εγκατάσταση / οδηγός | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | φάκελος εγκατάστασης / φάκελος προορισμού | |
| Standardordner | default folder | προεπιλεγμένος φάκελος | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | συντόμευση στο μενού «Έναρξη» / στην επιφάνεια εργασίας | wie Windows el |
| Eintrag im Anwendungsmenü | application menu entry | καταχώρηση στο μενού εφαρμογών | Linux |
| Benutzerdaten | user data | δεδομένα χρήστη | |
| Neuinstallation / Update | new installation / update | νέα εγκατάσταση / ενημέρωση | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Εγκατάσταση / Ενημέρωση / Κατάργηση εγκατάστασης | Windows-Wortlaut |
| Fertig stellen | Finish | Τέλος | |
| StudyScope deinstallieren | Uninstall StudyScope | Κατάργηση εγκατάστασης του StudyScope | |
| Endgültig löschen | Delete permanently | Οριστική διαγραφή | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Ρυθμίσεις → Εφαρμογές → Εγκατεστημένες εφαρμογές | Windows 11 el |
| Entwickler-Build | developer build | έκδοση προγραμματιστή | |
| Fortschritt „… %“ | „…%“ | „…%“ | ohne Leerzeichen |

### Exporte

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Περιεχόμενα | |
| F: / A: | Q: / A: | Ε: / Α: | Ερώτηση / Απάντηση |
| Lösung / Lösungen | Solution / Solutions | Λύση / Λύσεις | |
| Prüfen | Check | Έλεγχος | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Σωστό! / Λάθος. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (περισσότερες από μία σωστές απαντήσεις) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Ανάπτυξη όλων / Σύμπτυξη όλων | |
| Alle umdrehen | Flip all | Αναστροφή όλων | |
| Erstellt mit StudyScope | Created with StudyScope | Δημιουργήθηκε με το StudyScope | |
| erstellt am … | created … | δημιουργήθηκε στις … | |
| Quellen: … | Sources: … | Πηγές: … | |
| vertont mit … | narrated with … | αφήγηση με … | |
| mit Ton / ohne Ton | with sound / without sound | με ήχο / χωρίς ήχο | |
| Sprechtexte je Folie | Narration per slide | Αφήγηση ανά διαφάνεια | |
| Vorige / Nächste Folie | Previous / Next slide | Προηγούμενη / Επόμενη διαφάνεια | |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | «Τίτλος», «Υποσέλιδο», «Αριθμός διαφάνειας» | wie PowerPoint el |

### Websuche

| Deutsch | Englisch | Griechisch | Hinweis |
|---|---|---|---|
| Websuche | web search | αναζήτηση στο web | Abschnitt „🌐 Αναζήτηση στο web“ |
| Suchdienst | search provider | υπηρεσία αναζήτησης | |
| Kein Suchdienst | No search provider | Χωρίς υπηρεσία αναζήτησης | |
| Auch im Internet suchen | Also search the web | Αναζήτηση και στο web | |
| Treffer | result(s) | αποτέλεσμα / αποτελέσματα | |
| Web-Quelle | web source | πηγή web | |
| Suchanfrage | search query | ερώτημα αναζήτησης | |
| Instanz (SearXNG) | instance | παρουσία | |
| Metasuchmaschine | metasearch engine | μηχανή μεταναζήτησης | |
| Kontingent / Monatskontingent | quota / monthly quota | όριο χρήσης / μηνιαίο όριο | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | όριο δαπανών (pay-as-you-go) | |
| Credit | credit | μονάδα (credit) | „3 από 1.000 credits“ |
| Schlüssel holen | Get a key | Λήψη κλειδιού | |
| Suchindizes Dritter | third-party search indexes | ευρετήρια αναζήτησης τρίτων | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Ενεργοποίηση αναζήτησης στο web; / Κατανοητό, ενεργοποίηση | |
| Web an | Web on | Web ενεργό | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Υλικό: / Web: | |
| Keine Web-Treffer | No web results | Κανένα αποτέλεσμα web | |
| Websuche nicht verfügbar | Web search unavailable | Η αναζήτηση στο web δεν είναι διαθέσιμη | |
| Trotzdem speichern | Save anyway | Αποθήκευση παρ’ όλα αυτά | |
| Nicht gespeichert: … | Not saved: … | Δεν αποθηκεύτηκε: … | |
| Tavily-Konto öffnen | Open Tavily account | Άνοιγμα λογαριασμού Tavily | |
| Einstellungen der Websuche | Web search settings | Ρυθμίσεις αναζήτησης στο web | |
| Im Internet suchen nach | Search the web for | Αναζήτηση στο web για | |
| Suchtext | search text | κείμενο αναζήτησης | |
| Quellen aus dem Internet | Sources from the web | Πηγές από το web | |
| abgerufen am … | retrieved on … | ανακτήθηκε στις … | |
