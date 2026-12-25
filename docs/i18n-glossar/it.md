## Italienisch (it)

Verbindliche Begriffe für die italienische Oberfläche. Grundlage: `docs/i18n-glossar.md` (Deutsch → Englisch). Die `.it.resx` beginnen als Kopie der englischen Dateien; übersetzt wird mit Blick auf Deutsch **und** Englisch.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend **„tu“** (informell, direkt). Begründung: Microsoft (Windows 10/11, Office: „Ti diamo il benvenuto“, „Puoi …“), Apple und Google sprechen italienische Benutzer mit „tu“ an; das formelle „Lei“ wirkt in heutiger Software altmodisch. „Bitte wählen Sie …“ → „Seleziona …“ (kein „per favore“ in jeder Meldung). Pronomen klein („ti“, „tuoi“), nie großgeschrieben. |
| Groß-/Kleinschreibung | *Sentence case* für Knöpfe, Menüs, Reiter, Überschriften, Beschriftungen („Apri file…“, „Verifica connessione“). Groß nur am Satzanfang, Produktnamen, „StudyScope“. Wochentage/Monate/Sprachnamen klein („italiano“, „inglese“). |
| Anführungszeichen | “…” (virgolette alte doppie, wie Microsoft-Styleguide Italienisch für Software); innen ‘…’. Keine « » (nur in Verlagstypografie üblich). |
| Leerzeichen vor Satzzeichen | Keines vor `: ; ! ?` und vor „%“ („50%“, CLDR it: `#,##0%`). Leerzeichen nach Satzzeichen wie im Deutschen. Zahlen/Datum über die Kultur (1.000,5 – wie Deutsch). |
| Auslassung | „…“ als ein Zeichen (U+2026); bei Knöpfen direkt angehängt ohne Leerzeichen („Nuovo profilo…“); „Risposta in corso…“. |
| Apostroph | Immer das typografische ’ (U+2019), nie das gerade ' – auch nicht verdoppelt; ein gerades ' vor { } # | würde den Text als ICU-Literal verschlucken (Prüfung im Übersetzungswerkzeug). Großes È als „È“, nie „E'“. |
| Knöpfe und Befehle | **Imperativ 2. Person Singular** (wie Windows/Office it): „Salva“, „Annulla“, „Chiudi“, „Elimina“, „Genera flashcard“, „Riprova“. Nicht Infinitiv („Salvare“). Anweisungen in Meldungen ebenfalls im Imperativ („Seleziona almeno un documento a sinistra.“). |
| KI erzeugt / Benutzer legt an / erneut | „generare“ (Genera) / „creare“ (Crea profilo) / „Rigenera“. |
| Mehrzahl (CLDR) | `one`, `many`, `other`. `one` nur für genau 1; `many` für große runde Zahlen (1 000 000 „di“-Form: „1 milione di diapositive“) – Form wie `other` schreiben; `other` Pflicht. Beispiel: `{count, plural, one {# diapositiva} many {# diapositive} other {# diapositive}}`. Achtung Genus: Adjektive/Partizipien angleichen („1 documento selezionato“, „3 flashcard aggiunte“ – flashcard ist feminin und unveränderlich). |
| Abkürzungen | „ad es.“ (z. B.), „ca.“ (ca.), „se necessario“ (ggf., ausgeschrieben), „incl.“ bzw. besser „compreso/inclusi“, „min“, „s“. Sparsam verwenden. |
| Tastennamen | Wie auf italienischen Tastaturen / in Windows italienisch: Ctrl, Maiusc, Alt, Barra spaziatrice, Invio, Esc, Canc, Home, Fine, PgSu, PgGiù, Freccia sinistra/destra. Kombination mit „+“ und Leerzeichen: „Ctrl + B“. |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » unverändert an derselben Stelle. |
| Platzhalter | dieselben ICU-Namen, Reihenfolge darf sich ändern. |
| KI | „IA“ (intelligenza artificiale), nicht „AI“. |
| Fremdwörter | Etablierte Anglizismen sind ok und kurz (chat, quiz, podcast, report, flashcard, timeline, build); unveränderlich im Plural („i report“, „le flashcard“). |

### Tasten

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Maiusc | Windows it |
| Alt | Alt | Alt | |
| Leertaste | Space | Barra spaziatrice | kurz im Player: „Spazio“ |
| Eingabetaste / Enter | Enter | Invio | |
| Esc | Esc | Esc | |
| Entf | Del | Canc | |
| Pos1 / Ende | Home / End | Home / Fine | |
| Bild auf / Bild ab | Page Up / Page Down | PgSu / PgGiù | |
| Pfeil links/rechts | Left/Right arrow | Freccia sinistra/destra | |
| Doppelklick | double-click | doppio clic | „fai doppio clic“ |
| Mausrad | mouse wheel | rotellina del mouse | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Più / Ctrl + Meno | |

### Allgemeine Oberfläche

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Impostazioni | |
| Profil | profile | profilo | |
| Profil / Thema | Profile / topic | Profilo / argomento | Profilauswahl |
| Profil „Standard“ (Anzeige) | Default | Predefinito | gespeichert bleibt „Standard“ |
| Themengebiet | subject area | area tematica | |
| Neues Profil… | New profile… | Nuovo profilo… | |
| Datei öffnen… | Open file… | Apri file… | |
| Hilfe | Help | Guida | wie Windows/Office it |
| Über StudyScope | About StudyScope | Informazioni su StudyScope | |
| StudyScope unterstützen | Support StudyScope | Sostieni StudyScope | |
| Übersetzungsfehler melden | Report a translation error | Segnala errore di traduzione | |
| Anwendung schließen | Exit | Esci | |
| Reiter | tab | scheda | |
| Zoom (der Oberfläche) | zoom | zoom | „Zoom interfaccia“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Aumenta zoom / Riduci zoom | |
| Standardgröße | default size | dimensione predefinita | |
| » Mehr | » More | » Altro | |
| Seitenleiste | sidebar | barra laterale | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Comprimi/espandi barra laterale | |
| Statusleiste | status bar | barra di stato | |
| Menü | menu | menu | ohne Akzent |
| Fenster | window | finestra | |
| Vollbild | full screen | schermo intero | |
| Vortragsmodus | presentation mode | modalità presentazione | |
| Ansicht | view | visualizzazione | |
| Abschnitt | section | sezione | |
| Darstellung | Appearance | Aspetto | |
| Farbschema | Color scheme | Combinazione colori | wie Windows it |
| Hell / Dunkel / System | Light / Dark / System | Chiaro / Scuro / Sistema | |
| Zurzeit: | Currently: | Attuale: | |
| Sprache | Language | Lingua | |
| Oberfläche | interface | interfaccia | |
| Sprache der KI-Ergebnisse (Ergebnissprache) | AI output language | Lingua dei risultati IA | „Come l’interfaccia“, „Come i documenti“ |

### Knöpfe und Aktionen

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Salva | |
| Abbrechen | Cancel | Annulla | |
| Schließen | Close | Chiudi | |
| Übernehmen | Apply | Applica | |
| Löschen | Delete | Elimina | |
| Umbenennen | Rename | Rinomina | |
| Bearbeiten | Edit | Modifica | |
| Hinzufügen | Add | Aggiungi | |
| Exportieren / Export | Export | Esporta / esportazione | |
| Drucken / PDF | Print / PDF | Stampa / PDF | |
| Kopieren | Copy | Copia | |
| Senden | Send | Invia | |
| Erneut versuchen | Try again | Riprova | |
| Weiter / Zurück | Next / Back | Avanti / Indietro | |
| Fertig | Done | Fatto | |
| Alle an / Alle aus | Select all / Clear all | Seleziona tutto / Deseleziona tutto | |
| Aufklappen / Zuklappen | Expand / Collapse | Espandi / Comprimi | |
| Im Browser öffnen | Open in browser | Apri nel browser | |
| Meldung schließen | Dismiss message | Chiudi messaggio | |
| Technische Details | Technical details | Dettagli tecnici | |

### Meldungen

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Nota | |
| Tipp | Tip | Suggerimento | |
| Warnung | Warning | Avviso | |
| Fehler | Error | Errore | |
| Fehler beim … | Could not … | Impossibile … | „Impossibile salvare il file: {0}“ |
| … wurde abgebrochen. | … was canceled. | … annullato/annullata. | Genus angleichen |
| … erfolgreich gespeichert | … saved | … salvato/salvata | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Seleziona almeno un documento a sinistra. | |
| nicht verfügbar | not available | non disponibile | |

### KI-Anbindung

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| KI | AI | IA | |
| KI-Modell | AI model | modello IA | |
| Chat-KI | chat AI | IA della chat | |
| Anbieter | provider | provider | wie Microsoft it; alternativ „fornitore“ nicht verwenden |
| Fake-KI (Testmodus) | Fake AI (test mode) | IA fittizia (modalità test) | |
| Lokal | local | locale | „Ollama (locale)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Personalizzato (compatibile con OpenAI) | |
| API-Schlüssel | API key | chiave API | |
| Endpunkt / Server-Adresse | endpoint / server URL | endpoint / URL del server | |
| Modelle suchen | Find models | Cerca modelli | |
| Modelle online abrufen | Fetch models online | Recupera modelli online | |
| Speichern & Verbinden | Save & connect | Salva e connetti | |
| Verbindung testen | Test connection | Verifica connessione | |
| Zeitüberschreitung | timeout | timeout | „Timeout della richiesta“ |
| Kontingent | quota | quota | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope sta pensando… | |
| Antwortet … | Answering… | Risposta in corso… | |
| Schlüsselbund | keyring | portachiavi | Linux (GNOME it); „portachiavi del tuo account Linux“ |
| Entsperren / gesperrt | unlock / locked | sbloccare / bloccato | |

### Dokumente und Chat

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | documento/documenti | |
| aktivierte / angehakte Dokumente | selected documents | documenti selezionati | |
| Dokumente durchsuchen… (Suchfeld der Seitenleiste) | Search documents… | Filtra i documenti… | filtert die Liste nach dem Dateinamen; nicht „Cerca nei documenti“ (klingt nach Suche im Inhalt) |
| fehlt (Datei nicht gefunden) | missing | mancante | |
| Unterlagen | materials | materiali | „in base ai miei materiali“, „i tuoi materiali“ |
| Textstelle(n) | passage(s) | brano/brani | durchgehend „brano“ |
| Auszüge | excerpts | estratti | |
| Quelle / Quelldokumente | source / source documents | fonte / documenti di origine | |
| Chat & Fragen | Chat & questions | Chat e domande | Reitername |
| Gesprächsverlauf | conversation history | cronologia della conversazione | |
| Chat-Protokoll | chat log | registro della chat | |
| Sie / Assistent (KI) | You / Assistant (AI) | Tu / Assistente (IA) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Utile / Non utile | |

### Lernen

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Flashcard | Reiter; feminin, unveränderlich |
| Karteikarte(n) | flashcard(s) | flashcard | „la flashcard“, „5 flashcard“ |
| Stapel | deck | mazzo | |
| Lernstand | learning progress | progressi di studio | |
| Vorderseite / Rückseite | front / back | fronte / retro | |
| Umdrehen | Flip | Gira | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | La sapevo / Non la sapevo | bezieht sich auf „la risposta“ |
| Mindmap | mind map | mappa mentale | Reiter „Mappa mentale“ |
| Ast / Hauptast | branch / main branch | ramo / ramo principale | |
| Knoten | node | nodo | |
| Thema / Unterthema | topic / subtopic | argomento / sottoargomento | |
| Im Chat erklären lassen | Explain in chat | Spiega nella chat | |
| Präsentation | presentation | presentazione | |
| Folie(n) | slide(s) | diapositiva/diapositive | wie PowerPoint it |
| Titelfolie | title slide | diapositiva del titolo | |
| Stichpunkt(e) | bullet point(s) | punto elenco / punti elenco | |
| Sprechernotizen | speaker notes | note del relatore | wie PowerPoint it |
| Quiz | quiz | quiz | unveränderlich |
| Frage / Antwort | question / answer | domanda / risposta | |
| Fragenpool | question pool | banca di domande | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | scelta singola / scelta multipla | |
| Wahr / Falsch | True / False | Vero / Falso | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Corretto / Errato | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | modalità esercizio / modalità esame | |
| Falsche wiederholen | Retry incorrect | Ripeti errate | |
| Ergebnis / Verlauf | result / history | risultato / cronologia | |

### Datentabelle und Bericht

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | tabella dati | Reiter „Tabella dati“ |
| Zeile / Spalte | row / column | riga / colonna | |
| Zelle | cell | cella | |
| Kopfzeile | header row | riga di intestazione | |
| Sortieren / Filter | sort / filter | ordina / filtro | |
| Weitere Zeilen ergänzen | Add more rows | Aggiungi altre righe | |
| Vorlage | template | modello | |
| Zeitleiste | timeline | sequenza temporale | Vorlage (wie Office it) |
| Bericht(e) | report(s) | report | maskulin, unveränderlich („il report“, „i report“) |
| Studio-Inhalte einbetten | Embed studio content | Incorpora contenuti di studio | |
| Zusammenfassung | summary | riepilogo | |
| Begriffe / Glossar | terms / glossary | termini / glossario | |
| Merksatz | key takeaway | concetto chiave | |
| Selbsttest | self-test | autoverifica | |
| Eigene Vorgabe | Custom instructions | Istruzioni personalizzate | |
| Ihre Vorgabe | Your instructions | Le tue istruzioni | |
| Quelle (Spalte) | source | Fonte | gespeichert bleibt „Quelle“ |
| Grundlage: … | Based on: … | In base a: … | |
| Lernübersicht | Study guide | Guida allo studio | |
| Zusammenfassung / Briefing | Summary / briefing | Riepilogo / briefing | |
| Eingebettet | Embedded | Incorporato | |
| Wiederholung (doppelte Zeile) | duplicate | duplicato | |

### Audio und Video

| Deutsch | Englisch | Italienisch | Hinweis / Anzeige gespeicherter Werte |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | riepilogo audio | |
| Sprachausgabe | Text-to-speech | Sintesi vocale | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | voce di sistema | |
| Offline-Stimme | Offline voice | Voce offline | „💻 Voce offline (Piper)“ |
| Stimme / Stimmen | voice / voices | voce / voci | |
| Sprecher / Sprecherin | speaker / narrator | speaker / narratrice | „Sprecherin“ → Anzeige „Narratrice“ |
| Moderatorin / Experte | host / expert | conduttrice / esperto | Anzeige „Conduttrice“ / „Esperto“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Riepilogo / Conversazione podcast / Briefing breve | nur Anzeige |
| kurz / mittel / lang | short / medium / long | breve / media / lunga | bezogen auf „durata“ (fem.) |
| Schwerpunkt | focus | focus | |
| Skript | script | script | |
| Beitrag | episode | episodio | |
| Abschnitt (Skript) | segment | segmento | |
| Audiodatei | audio file | file audio | |
| Tonspur | audio track | traccia audio | |
| Wiedergabe / Abspielen | playback / play | riproduzione / riproduci | |
| Tempo | speed | velocità | |
| Erklärvideo | explainer video | video esplicativo | |
| Videoübersicht | video overview | panoramica video | |
| Szene(n) | scene(s) | scena/scene | |
| Sprechtext(e) | narration | testo narrato | |
| vertont | narrated | narrato | |
| zusammensetzen (Audio) | combine | unire | Knopf „Unisci audio“ |
| veraltet | outdated | non aggiornato | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | stima / durata / costo | |
| Einführungspreis | introductory price | prezzo introduttivo | |
| Sprachausgabe (Option) | text-to-speech option | opzione di sintesi vocale | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Impostazioni › Data/ora e lingua › Lingua e area geografica › Opzioni lingua | bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Data/ora e lingua › Voce › Gestisci voci › Aggiungi voci | bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | “Sintesi vocale” | bitte prüfen |
| Kontingent | quota | quota | Gemini |
| kostenlose Stufe | free tier | livello gratuito | Gemini |
| Zeitüberschreitung | timeout | timeout | |
| Audiodatei erzeugen | Generate audio file | Genera file audio | |
| Audio zusammensetzen | Combine audio | Unisci audio | |
| Vollbild | full screen | schermo intero | |
| pausiert | paused | in pausa | |

### Installationsprogramm

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | installazione / procedura guidata | „StudyScope Setup“ bleibt Name |
| Installationsordner / Zielordner | installation folder / destination folder | cartella di installazione / cartella di destinazione | |
| Standardordner | default folder | cartella predefinita | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | collegamento nel menu Start / sul desktop | |
| Eintrag im Anwendungsmenü | application menu entry | voce nel menu delle applicazioni | Linux |
| Benutzerdaten | user data | dati utente | |
| Neuinstallation / Update | new installation / update | nuova installazione / aggiornamento | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Installa / Aggiorna / Disinstalla | |
| Fertig stellen | Finish | Fine | |
| Fertig (Schritt) | Done | Completato | Schrittanzeige |
| StudyScope deinstallieren | Uninstall StudyScope | Disinstalla StudyScope | |
| Endgültig löschen | Delete permanently | Elimina definitivamente | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Impostazioni → App → App installate | bitte prüfen |
| Entwickler-Build | developer build | build di sviluppo | |
| „… %“ | „…%“ | „…%“ (ohne Leerzeichen) | `Progress_Percent` |

### Exporte

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Sommario | |
| F: / A: | Q: / A: | D: / R: | Domanda / Risposta |
| Lösung / Lösungen | Solution / Solutions | Soluzione / Soluzioni | |
| Prüfen | Check | Verifica | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Corretto! / Errato. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (più risposte corrette) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Espandi tutto / Comprimi tutto | |
| Alle umdrehen | Flip all | Gira tutte | |
| Erstellt mit StudyScope | Created with StudyScope | Creato con StudyScope | |
| erstellt am … | created … | creato il … | |
| Quellen: … | Sources: … | Fonti: … | |
| vertont mit … | narrated with … | narrato con … | |
| mit Ton / ohne Ton | with sound / without sound | con audio / senza audio | |
| Sprechtexte je Folie | Narration per slide | Testo narrato per diapositiva | |
| Vorige / Nächste Folie | Previous / Next slide | Diapositiva precedente / successiva | |
| Leertaste / Pos1 / Ende | Space / Home / End | Spazio / Home / Fine | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | “StudyScope Domanda” | Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | “Titolo”, “Piè di pagina”, “Numero diapositiva” | PowerPoint |

### Websuche

| Deutsch | Englisch | Italienisch | Hinweis |
|---|---|---|---|
| Websuche | web search | ricerca web | „🌐 Ricerca web“ |
| Suchdienst | search provider | servizio di ricerca | |
| Kein Suchdienst | No search provider | Nessun servizio di ricerca | |
| Auch im Internet suchen | Also search the web | Cerca anche sul web | |
| Treffer (der Suche) | result(s) | risultato/risultati | „Risultati per domanda“ |
| Web-Quelle | web source | fonte web | |
| Suchanfrage | search query | query di ricerca | |
| Instanz (SearXNG) | instance | istanza | |
| Metasuchmaschine | metasearch engine | metamotore di ricerca | |
| Kontingent / Monatskontingent | quota / monthly quota | quota / quota mensile | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | limite di spesa pay-as-you-go | |
| Credit | credit | credit | nicht übersetzen, unveränderlich |
| Schlüssel holen | Get a key | Ottieni una chiave | „Ottieni una chiave da Tavily“ |
| Suchindizes Dritter | third-party search indexes | indici di ricerca di terze parti | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Attivare la ricerca web? / Ho capito, attiva | |
| Web an | Web on | Web attivo | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Materiali: / Web: | |
| Keine Web-Treffer | No web results | Nessun risultato web | |
| Websuche nicht verfügbar | Web search unavailable | Ricerca web non disponibile | |
| Quellen: | Sources: | Fonti: | |
| Zugang (prüfen) | access (check) | accesso (verifica) | „Verifica dell’accesso a Tavily…“ |
| Trotzdem speichern | Save anyway | Salva comunque | |
| Nicht gespeichert: … | Not saved: … | Non salvato: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | salvato, ma non verificato | |
| Tavily-Konto öffnen | Open Tavily account | Apri account Tavily | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Utilizzati questo mese secondo Tavily: 3 di 1.000 credit | ICU-Plural |
| Einstellungen der Websuche | Web search settings | Impostazioni ricerca web | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Apri impostazioni | |
| Im Internet suchen nach | Search the web for | Cerca sul web | Suchfeld Datentabelle |
| Suchtext | search text | testo di ricerca | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Cerca anche sul web quando aggiungi righe | |
| Web: Titel | Web: title | Web: titolo | „Web:“ bleibt |
| Quellen aus dem Internet | Sources from the web | Fonti dal web | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | consultato il … | |
| Websuche nach „…“ | Web search for “…” | Ricerca web per “…” | |
| … Quellen aus dem Internet zitiert | … web sources cited | … fonti web citate | |
| … stützt sich auf das Internet | … is based on the web | … si basa sul web | |

### Bleibt unübersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, GNOME Keyring, KWallet, Word, Excel, PowerPoint.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON.
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen, Profilname „Standard“, Spaltenname „Quelle“ – nur die Anzeige wird übersetzt.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“, „Credit“.
