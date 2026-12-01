## Kroatisch (hr)

Verbindliche Begriffe und Regeln für die kroatische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus Deutsch und Englisch (Bedeutung nach dem Deutschen, Knappheit nach dem Englischen).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Wie im Microsoft-Styleguide für Kroatisch und in Windows 11/Office: Meldungen und Anweisungen in der 2. Person Plural als höfliche Anrede („Odaberite datoteku.“, „Unesite ključ.“), Pronomen klein („vaši materijali“, „vaš ključ“) – Großschreibung „Vi/Vaš“ nur in Briefen üblich, in Software nicht. Pronomen nur wo nötig. |
| Knöpfe und Menübefehle | Kurzform wie in Windows/Office (Imperativ 2. Person Singular, wirkt als Befehl): „Spremi“, „Odustani“, „Zatvori“, „Izbriši“, „Preimenuj“, „Otvori datoteku…“, „Generiraj kartice“. Überschriften und Abschnittsnamen als Substantiv („Postavke“, „Izgled“, „Izvoz“); laufende Vorgänge als Verbalsubstantiv („Spremanje…“, „Generiranje odgovora…“). Fragen in Dialogtiteln: „Izbrisati profil?“ (Infinitiv). |
| Geschlechtsneutralität | Vergangenheitsformen mit Bezug auf den Benutzer vermeiden („spremili ste“ ist neutral im Plural und erlaubt, aber kürzer unpersönlich): „Spremljeno.“, „Otkazano.“, „Izbrisano.“, „Datoteka je spremljena.“ Kein Gendern mit Schrägstrich. |
| Fälle (Deklination) | Kroatisch dekliniert. Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) in Nominativ-Stellung setzen: nach Doppelpunkt („Datoteka: {name}“), in Anführungszeichen mit Gattungswort („profil „{name}““) oder als Apposition. Produktnamen nicht deklinieren, bei Bedarf mit Gattungswort („u aplikaciji StudyScope“, „usluga Tavily“, „u programu Word“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften, Reiter, Beschriftungen („Otvori datoteku…“, „Testiraj vezu“). Groß nur Satzanfang, Eigennamen, Produktnamen, „StudyScope“. „internet“ und „web“ klein. Wochentage und Monate klein. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben) nach Hrvatski pravopis; verschachtelt ‚…‘. Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („StudyScope – informacije“). Zahl und Einheit mit Leerzeichen („5 MB“, „3 s“). Prozent mit Leerzeichen („50 %“, CLDR hr); Zahlen nur über die Kultur formatieren. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Otvori datoteku…“, „Spremanje…“). |
| Zahlen | Über die Kultur hr-HR: Dezimalkomma, Tausendertrenner Punkt („1.000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR hr) | Genau `one`/`few`/`other`. `one` = Endziffer 1 außer 11 (1, 21, 31 … – „21 slajd“); `few` = Endziffer 2–4 außer 12–14 („2 slajda“, „23 slajda“); `other` = Rest inkl. 0, 5–20, 11–14 („5 slajdova“, „12 slajdova“). Kein `=1` statt `one`. Verben und Adjektive richten sich nach der Zahl („Dodana je # kartica“, „Dodane su # kartice“, „Dodano je # kartica“) – die ganze Phrase in jede Kategorie schreiben. |
| Abkürzungen | z. B. → „npr.“, ca. → „oko“/„pribl.“, ggf. → „po potrebi“, inkl. → „uklj.“/„uključujući“, usw. → „itd.“, d. h. → „tj.“, max./min. → „maks.“/„min.“. |
| Tastennamen | Wie im kroatischen Windows: Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, Tab bleiben englisch; Leertaste „razmaknica“; Pfeiltasten „strelica lijevo/desno/gore/dolje“. Kombinationen wie im Original („Ctrl+B“, „Ctrl + Plus“). |
| KI erzeugt etwas | „generiraj“ („Generiraj kartice“, Status „Generiranje…“) |
| Benutzer legt etwas an | „stvori“ („Stvori profil“) – wie Windows hr „Stvori“ |
| Erneut durch die KI | „Ponovno generiraj“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Immer das typografische ’ (U+2019), nie das gerade '. |

### Tasten

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | razmaknica | im Player „Razmaknica“ |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | strelica lijevo/desno | |
| Doppelklick | double-click | dvostruki klik | Anweisung: „Dvaput kliknite“ |
| Mausrad | mouse wheel | kotačić miša | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Nicht deklinieren; mit Gattungswort.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („datoteka PDF“, „izvoz u PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „Credit“ von Tavily (im Text „krediti“ nur, wo kein Name gemeint ist – siehe Websuche).

### Allgemeine Oberfläche

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Postavke | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / tema | |
| Themengebiet | subject area | područje | |
| Neues Profil… | New profile… | Novi profil… | |
| Datei öffnen… | Open file… | Otvori datoteku… | |
| Hilfe | Help | Pomoć | |
| Über StudyScope | About StudyScope | O aplikaciji StudyScope | |
| StudyScope unterstützen | Support StudyScope | Podržite StudyScope | Aufforderung |
| Anwendung schließen | Exit | Izlaz | |
| Reiter | tab | kartica | wie Windows hr; Achtung: Karteikarte = „kartica za učenje“ |
| Zoom (der Oberfläche) | zoom | zumiranje | „Zumiranje sučelja“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Povećaj / Smanji | |
| Standardgröße | default size | zadana veličina | |
| » Mehr | » More | » Više | |
| Seitenleiste | sidebar | bočna traka | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Sažmi/proširi bočnu traku | |
| Statusleiste | status bar | traka stanja | |
| Menü | menu | izbornik | wie Windows hr |
| Fenster | window | prozor | |
| Vollbild | full screen | cijeli zaslon | |
| Vortragsmodus | presentation mode | način prezentacije | |
| Ansicht | view | prikaz | |
| Abschnitt | section | odjeljak | |
| Darstellung | Appearance | Izgled | |
| Farbschema | Color scheme | Shema boja | |
| Hell / Dunkel / System | Light / Dark / System | Svijetla / Tamna / Sustav | bezogen auf „shema“; „Wie System“ → „Kao sustav“ |
| Zurzeit: | Currently: | Trenutačno: | |
| Sprache | Language | Jezik | |
| Oberfläche | interface | sučelje | |
| Profil „Standard“ (Anzeige) | Default | Zadano | nur Anzeige |
| Sprache der KI-Ergebnisse | AI output language | Jezik AI rezultata | „Kao sučelje“, „Kao materijali“ |
| Übersetzungsfehler melden | Report a translation error | Prijavi pogrešku u prijevodu | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Kroatisch |
|---|---|---|
| Speichern | Save | Spremi |
| Abbrechen | Cancel | Odustani |
| Schließen | Close | Zatvori |
| Übernehmen | Apply | Primijeni |
| Löschen | Delete | Izbriši |
| Umbenennen | Rename | Preimenuj |
| Bearbeiten | Edit | Uredi |
| Hinzufügen | Add | Dodaj |
| Exportieren / Export | Export | Izvezi / Izvoz |
| Drucken / PDF | Print / PDF | Ispis / PDF |
| Kopieren | Copy | Kopiraj |
| Senden | Send | Pošalji |
| Erneut versuchen | Try again | Pokušaj ponovno |
| Weiter / Zurück | Next / Back | Dalje / Natrag |
| Fertig | Done | Gotovo |
| Alle an / Alle aus | Select all / Clear all | Sve / Ništa |
| Aufklappen / Zuklappen | Expand / Collapse | Proširi / Sažmi |
| Im Browser öffnen | Open in browser | Otvori u pregledniku |
| Meldung schließen | Dismiss message | Odbaci poruku |
| Technische Details | Technical details | Tehnički detalji |

### Meldungen

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Napomena | |
| Tipp | Tip | Savjet | |
| Warnung | Warning | Upozorenje | |
| Fehler | Error | Pogreška | wie Windows hr |
| Fehler beim … | Could not … | Nije moguće … | „Nije moguće spremiti datoteku: {0}“ |
| … wurde abgebrochen. | … was canceled. | … je otkazano. / Otkazano. | |
| … erfolgreich gespeichert | … saved | Spremljeno: … | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Lijevo odaberite barem jedan dokument. | |
| nicht verfügbar | not available | nije dostupno | Form nach Bezugswort |

### KI-Anbindung

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | in kroatischer Software und Presse üblich, kürzer und eindeutiger als „UI“ (kollidiert mit „user interface“); unveränderlich („AI model“) |
| KI-Modell | AI model | AI model | |
| Chat-KI | chat AI | AI za razgovor | |
| Anbieter | provider | pružatelj usluge | kurz „pružatelj“ |
| Fake-KI (Testmodus) | Fake AI (test mode) | Simulirani AI (testni način) | |
| Lokal | local | lokalno | „Ollama (lokalno)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Prilagođeno (kompatibilno s OpenAI) | |
| API-Schlüssel | API key | API ključ | |
| Endpunkt / Server-Adresse | endpoint / server URL | krajnja točka / adresa poslužitelja | |
| Modelle suchen | Find models | Pronađi modele | |
| Modelle online abrufen | Fetch models online | Dohvati modele s mreže | |
| Speichern & Verbinden | Save & connect | Spremi i poveži | |
| Verbindung testen | Test connection | Testiraj vezu | |
| Zeitüberschreitung | timeout | isteklo vrijeme | |
| Kontingent | quota | kvota | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope razmišlja… | |
| Antwortet … | Answering… | Generiranje odgovora… | |
| Schlüsselbund (Linux) | keyring | privjesak ključeva | wie im kroatischen GNOME – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokument / dokumenti | Plural: dokument / dokumenta / dokumenata |
| aktivierte / angehakte Dokumente | selected documents | odabrani dokumenti | |
| fehlt (Datei nicht gefunden) | missing | nedostaje | |
| Unterlagen | materials | materijali | „na temelju mojih materijala“ |
| Textstelle(n) | passage(s) | odlomak / odlomci | Plural: odlomak / odlomka / odlomaka |
| Auszüge | excerpts | isječci | |
| Quelle / Quelldokumente | source / source documents | izvor / izvorni dokumenti | |
| Chat & Fragen | Chat & questions | Razgovor i pitanja | Reitername |
| Chat | chat | razgovor | |
| Gesprächsverlauf | conversation history | povijest razgovora | |
| Chat-Protokoll | chat log | zapisnik razgovora | |
| Sie / Assistent (KI) | You / Assistant (AI) | Vi / Asistent (AI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Korisno / Nije korisno | |

### Lernen

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Kartice za učenje | |
| Karteikarte(n) | flashcard(s) | kartica / kartice | Plural: kartica / kartice / kartica |
| Stapel | deck | špil | „špil kartica“ |
| Lernstand | learning progress | napredak u učenju | |
| Vorderseite / Rückseite | front / back | prednja strana / stražnja strana | |
| Umdrehen | Flip | Okreni | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Znam / Ne znam | Präsens, geschlechtsneutral |
| Mindmap | mind map | mentalna mapa | Reiter „Mentalna mapa“ |
| Ast / Hauptast | branch / main branch | grana / glavna grana | |
| Knoten | node | čvor | |
| Thema / Unterthema | topic / subtopic | tema / podtema | |
| Im Chat erklären lassen | Explain in chat | Objasni u razgovoru | |
| Präsentation | presentation | prezentacija | |
| Folie(n) | slide(s) | slajd / slajdovi | Plural: slajd / slajda / slajdova |
| Titelfolie | title slide | naslovni slajd | |
| Stichpunkt(e) | bullet point(s) | natuknica / natuknice | |
| Sprechernotizen | speaker notes | bilješke govornika | |
| Quiz | quiz | kviz | Plural: kviz / kviza / kvizova |
| Frage / Antwort | question / answer | pitanje / odgovor | |
| Fragenpool | question pool | skup pitanja | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | jedan odgovor / više odgovora | |
| Wahr / Falsch | True / False | Točno / Netočno | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Točno / Netočno | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | način vježbe / način ispita | |
| Falsche wiederholen | Retry incorrect | Ponovi netočne | |
| Ergebnis / Verlauf | result / history | rezultat / povijest | |

### Datentabelle und Bericht

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | podatkovna tablica | Reiter „Podatkovna tablica“ |
| Zeile / Spalte | row / column | redak / stupac | wie Excel hr |
| Zelle | cell | ćelija | |
| Kopfzeile | header row | redak zaglavlja | |
| Sortieren / Filter | sort / filter | sortiraj / filtar | |
| Weitere Zeilen ergänzen | Add more rows | Dodaj još redaka | |
| Vorlage | template | predložak | |
| Zeitleiste | timeline | vremenska crta | |
| Bericht(e) | report(s) | izvješće / izvješća | Plural: izvješće / izvješća / izvješća |
| Studio-Inhalte einbetten | Embed studio content | Ugradi sadržaj studija | |
| Zusammenfassung | summary | sažetak | |
| Begriffe / Glossar | terms / glossary | pojmovi / pojmovnik | |
| Merksatz | key takeaway | zapamtite | Überschrift „Zapamtite“ |
| Selbsttest | self-test | samoprovjera | |
| Eigene Vorgabe | Custom instructions | Vlastite upute | |
| Ihre Vorgabe | Your instructions | Vaše upute | |
| Quelle (Spalte) | source | Izvor | gespeichert bleibt „Quelle“ |
| Grundlage: … | Based on: … | Na temelju: … | |
| Lernübersicht | Study guide | Vodič za učenje | |
| Zusammenfassung / Briefing | Summary / briefing | Sažetak / pregled | |
| Eingebettet | Embedded | Ugrađeno | |
| Wiederholung (doppelte Zeile) | duplicate | duplikat | |

### Audio und Video

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | audiosažetak | |
| Sprachausgabe | Text-to-speech | Sinteza govora | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | glas sustava | |
| Offline-Stimme | offline voice | izvanmrežni glas | „Postavi izvanmrežni glas“, „Upravljaj izvanmrežnim glasom“ |
| Stimme / Stimmen | voice / voices | glas / glasovi | |
| Sprecher / Sprecherin | speaker / narrator | govornik / pripovjedačica | „Sprecherin“ → „Pripovjedačica“ |
| Moderatorin / Experte | host / expert | voditeljica / stručnjak | Geschlecht wie im Original |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Sažetak / Podcast razgovor / Kratki pregled | nur Anzeige |
| kurz / mittel / lang | short / medium / long | kratko / srednje / dugo | |
| Schwerpunkt | focus | fokus | |
| Skript | script | scenarij | |
| Beitrag | episode | epizoda | |
| Abschnitt (Skript) | segment | segment | |
| Audiodatei | audio file | audiodatoteka | |
| Tonspur | audio track | zvučni zapis | |
| Wiedergabe / Abspielen | playback / play | reprodukcija / reproduciraj | |
| Tempo | speed | brzina | |
| Erklärvideo | explainer video | videoobjašnjenje | |
| Videoübersicht | video overview | videopregled | |
| Szene(n) | scene(s) | scena / scene | Plural: scena / scene / scena |
| Sprechtext(e) | narration | tekst naracije | |
| vertont | narrated | s naracijom | |
| zusammensetzen (Audio) | combine | spoji | |
| veraltet | outdated | zastarjelo | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | procjena / trajanje / trošak | |
| Einführungspreis | introductory price | uvodna cijena | |
| Sprachausgabe (Option) | text-to-speech option | opcija sinteze govora | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Postavke › Vrijeme i jezik › Jezik i regija › Mogućnosti jezika | Windows 11 hr – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Vrijeme i jezik › Govor › Upravljanje glasovima › Dodaj glasove | bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | „Pretvaranje teksta u govor“ | bitte prüfen |
| kostenlose Stufe | free tier | besplatna razina | Gemini |
| Audiodatei erzeugen | Generate audio file | Generiraj audiodatoteku | |
| Audio zusammensetzen | Combine audio | Spoji zvuk | |
| pausiert | paused | pauzirano | |

### Installationsprogramm

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | instalacijski program / čarobnjak | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | instalacijska mapa / odredišna mapa | „mapa“ wie Windows hr |
| Standardordner | default folder | zadana mapa | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | prečac na izborniku Start / prečac na radnoj površini | |
| Eintrag im Anwendungsmenü | application menu entry | stavka u izborniku aplikacija | Linux |
| Benutzerdaten | user data | korisnički podaci | |
| Neuinstallation / Update | new installation / update | nova instalacija / ažuriranje | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Instaliraj / Ažuriraj / Deinstaliraj | |
| Fertig stellen | Finish | Završi | |
| Fertig (Schritt) | Done | Gotovo | |
| StudyScope deinstallieren | Uninstall StudyScope | Deinstaliraj StudyScope | |
| Endgültig löschen | Delete permanently | Trajno izbriši | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Postavke → Aplikacije → Instalirane aplikacije | Windows 11 hr – bitte prüfen |
| Entwickler-Build | developer build | razvojna verzija | |
| „… %“ | „…%“ | „… %“ (mit Leerzeichen) | CLDR hr |

### Exporte

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Sadržaj | |
| F: / A: | Q: / A: | P: / O: | Pitanje / Odgovor |
| Lösung / Lösungen | Solution / Solutions | Rješenje / Rješenja | |
| Prüfen | Check | Provjeri | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Točno! / Nažalost, netočno. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (točno je više odgovora) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Proširi sve / Sažmi sve | |
| Alle umdrehen | Flip all | Okreni sve | |
| Erstellt mit StudyScope | Created with StudyScope | Izrađeno u aplikaciji StudyScope | |
| erstellt am … | created … | izrađeno … | |
| Quellen: … | Sources: … | Izvori: … | |
| vertont mit … | narrated with … | naracija: … | |
| mit Ton / ohne Ton | with sound / without sound | sa zvukom / bez zvuka | |
| Sprechtexte je Folie | Narration per slide | Tekst naracije po slajdu | |
| Vorige / Nächste Folie | Previous / Next slide | Prethodni slajd / Sljedeći slajd | |
| Leertaste / Pos1 / Ende | Space / Home / End | Razmaknica / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | „StudyScope pitanje“ | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | „Naslov“, „Podnožje“, „Broj slajda“ | wie PowerPoint hr |

### Websuche

| Deutsch | Englisch | Kroatisch | Hinweis |
|---|---|---|---|
| Websuche | web search | pretraživanje weba | Abschnitt „🌐 Pretraživanje weba“ |
| Suchdienst | search provider | tražilica | „usluga pretraživanja“ wo nötig |
| Kein Suchdienst | No search provider | Bez tražilice | |
| Auch im Internet suchen | Also search the web | Traži i na internetu | |
| Treffer (der Suche) | result(s) | rezultat / rezultati | Plural: rezultat / rezultata / rezultata |
| Web-Quelle | web source | web-izvor | |
| Suchanfrage | search query | upit | |
| Instanz (SearXNG) | instance | instanca | |
| Metasuchmaschine | metasearch engine | metatražilica | |
| Kontingent / Monatskontingent | quota / monthly quota | kvota / mjesečna kvota | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | ograničenje potrošnje (pay-as-you-go) | |
| Credit | credit | kredit | Abrechnungseinheit; Plural kredit / kredita / kredita |
| Schlüssel holen | Get a key | Nabavi ključ | „Nabavi ključ od Tavilyja“ vermeiden → „Nabavi ključ (Tavily)“ |
| Suchindizes Dritter | third-party search indexes | indeksi pretraživanja trećih strana | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Uključiti pretraživanje weba? / Razumijem, uključi | |
| Web an | Web on | Web uklj. | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Materijali: / Web: | |
| Keine Web-Treffer | No web results | Nema rezultata s weba | |
| Websuche nicht verfügbar | Web search unavailable | Pretraživanje weba nije dostupno | |
| Quellen: | Sources: | Izvori: | |
| Zugang (prüfen) | access (check) | pristup (provjera) | „Provjera pristupa usluzi Tavily…“ |
| Trotzdem speichern | Save anyway | Ipak spremi | |
| Nicht gespeichert: … | Not saved: … | Nije spremljeno: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | spremljeno, ali nije provjereno | |
| Tavily-Konto öffnen | Open Tavily account | Otvori račun Tavily | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Potrošeno ovaj mjesec prema usluzi Tavily: 3 od 1.000 kredita | |
| Einstellungen der Websuche | Web search settings | Postavke pretraživanja weba | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Otvori postavke | |
| Im Internet suchen nach | Search the web for | Na internetu traži | |
| Suchtext | search text | tekst za pretraživanje | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Pri dodavanju redaka traži i na internetu | |
| Web: Titel | Web: title | Web: naslov | „Web:“ unverändert |
| Quellen aus dem Internet | Sources from the web | Izvori s interneta | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | dohvaćeno … | |
| Websuche nach „…“ | Web search for “…” | Pretraživanje weba: „…“ | |
