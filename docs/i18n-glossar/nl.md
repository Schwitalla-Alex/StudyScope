## Niederländisch (nl)

Gilt für alle `*.nl.resx` (neutrale Sprachkennung `nl`, Zielvarietät Niederlande). Ausgangstext für die Übersetzung ist die **englische** `.resx`; bei Zweifeln entscheidet die deutsche Bedeutung. Begriffe richten sich nach dem Microsoft-Styleguide für Niederländisch und nach Windows 11/Office auf Niederländisch.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend informell **„je/jij/jouw“** (nie „u/uw“). Begründung: Der Microsoft-Styleguide für Niederländisch schreibt seit Jahren „je“ vor, ebenso Apple, Google und gängige Lernplattformen; Lernende sind die Zielgruppe. „je“ als Normalform, „jij“ nur bei Betonung. Kein „alstublieft“/„alsjeblieft“ in jeder Meldung: „Selecteer …“ statt „Selecteer alsjeblieft …“. |
| Groß-/Kleinschreibung | *Zinshoofdletter* (wie englisches Sentence case): nur das erste Wort und Eigennamen groß – „Bestand openen…“, „Verbinding testen“, „Nieuw profiel…“. Nie englisches Title Case übernehmen. Nach einem Doppelpunkt klein weiter (außer bei vollständigem Satz mit Eigennamen). |
| Anführungszeichen | Typografische doppelte “…” (wie Microsoft nl); verschachtelt ‘…’. Keine „…“ (deutsch) und keine »…«. Achtung PowerShell-Skripte: dort '…' verwenden (CLAUDE.md). |
| Leerzeichen vor Satzzeichen | Keins – weder vor `:` `;` `!` `?` noch innerhalb der Anführungszeichen (anders als Französisch). |
| Prozent | „45%“ ohne Leerzeichen (wie Englisch, `Progress_Percent`). |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort: „Bestand openen…“, „StudyScope denkt na…“. |
| Knöpfe und Menüs | **Infinitiv** (Microsoft-Konvention nl): „Opslaan“, „Annuleren“, „Verwijderen“, „Flashcards genereren“. In Anweisungstexten und Meldungen Imperativ in Je-Form: „Selecteer ten minste één document.“, „Klik opnieuw op …“. |
| KI erzeugt / Benutzer legt an / erneut | „genereren“ (KI) – „maken“ bzw. „aanmaken“ (Benutzer: „Profiel aanmaken“) – „Opnieuw genereren“ (Regenerate). |
| Einzahl/Mehrzahl (CLDR) | Kategorien **one / other** (genau diese zwei, kein `many`). `one` gilt nur für 1: `{count, plural, one {# dia} other {# dia's}}`. „=0“ ist zusätzlich erlaubt. |
| Mehrzahlformen | Apostroph bei Wörtern auf langen Vokal: dia’s, quota’s, foto’s, menu’s; Fremdwörter mit -s: flashcards, podcasts, credits. Immer das typografische ’ (U+2019), nie das gerade ' – auch nicht verdoppelt; ein gerades ' vor { } # | würde den Text als ICU-Literal verschlucken (Prüfung im Übersetzungswerkzeug). |
| Zusammensetzungen | Zusammenschreiben bzw. mit Bindestrich, nicht getrennt wie im Englischen: „gegevenstabel“, „AI-model“, „API-sleutel“, „mp3-bestand“ (Dateiformat klein vor Bindestrich nach Taalunie, in Großbuchstaben als Name: „MP3 exporteren“ – im Zweifel Großbuchstaben wie im Original). |
| Abkürzungen | bijv. (z. B.), ca. (ca.), evt. (ggf.), incl. (inkl.), o.a. vermeiden; lieber ausschreiben, wo Platz ist. |
| Zahlen, Datum, Uhrzeit | über die Kultur (nl-NL: Dezimalkomma, Tausenderpunkt), nie im Text festgeschrieben. |
| Tastennamen | wie in Windows auf Niederländisch (Tastaturen in den Niederlanden sind meist US-International, Beschriftung englisch): **Ctrl**, **Shift**, **Alt**, **spatiebalk**, **Enter**, **Esc**, **Delete**, **Home** / **End**, **Page Up** / **Page Down**, **pijl-links** / **pijl-rechts**. Kombination mit „+“: „Ctrl + B“. |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle. |
| Platzhalter | dieselben Namen wie im Original (`{count}`, `{name}`), Reihenfolge darf sich ändern; `{ } #` in Text mit Platzhaltern in `'…'`. |
| Länge | Niederländisch läuft ca. 20–30 % länger als Englisch: in Knöpfen und Reitern die kürzeste gängige Form wählen (z. B. „Quiz“, „Video“, „Audio“). |

### Tasten

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | spatiebalk | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | Windows nl schreibt „Delete“ (Taste oft „Del“) |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | pijl-links/pijl-rechts | |
| Doppelklick | double-click | dubbelklikken (Verb) / dubbelklik | |
| Mausrad | mouse wheel | muiswiel | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + plus / Ctrl + min | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Hugging Face, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON.
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** bleiben deutsch in Dateien und Prompts; übersetzt wird nur die Anzeige (siehe Spalte „Niederländisch“).
- **Quellmarken:** „[W1]“, „Web:“ in allen Sprachen gleich.
- **Credit** (Tavily): als „credit(s)“ stehen lassen.

### Allgemeine Oberfläche

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Instellingen | |
| Profil | profile | profiel | |
| Profil / Thema | Profile / topic | Profiel / onderwerp | Beschriftung der Profilauswahl |
| Themengebiet | subject area | vakgebied | |
| Neues Profil… | New profile… | Nieuw profiel… | |
| Profil „Standard“ (Anzeige) | Default | Standaard | gespeichert bleibt „Standard“; nur Anzeige |
| Datei öffnen… | Open file… | Bestand openen… | |
| Hilfe | Help | Help | Microsoft nl: „Help“ |
| Über StudyScope | About StudyScope | Over StudyScope | |
| StudyScope unterstützen | Support StudyScope | StudyScope steunen | |
| Übersetzungsfehler melden | Report a translation error | Vertaalfout melden | |
| Anwendung schließen | Exit | Afsluiten | |
| Reiter | tab | tabblad | kurz auch „tab“ vermeiden |
| Zoom (der Oberfläche) | zoom | zoom | „Zoom der Oberfläche“ → „Interfacezoom“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Inzoomen / Uitzoomen | |
| Standardgröße | default size | standaardgrootte | |
| » Mehr | » More | » Meer | |
| Seitenleiste | sidebar | zijbalk | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Zijbalk samenvouwen/uitvouwen | |
| Statusleiste | status bar | statusbalk | |
| Menü | menu | menu | Mehrzahl „menu's“ |
| Fenster | window | venster | |
| Vollbild | full screen | volledig scherm | |
| Vortragsmodus | presentation mode | presentatiemodus | |
| Ansicht | view | weergave | |
| Abschnitt | section | sectie | |
| Darstellung | Appearance | Weergave | Einstellungsabschnitt |
| Farbschema | Color scheme | Kleurenschema | |
| Hell / Dunkel / System | Light / Dark / System | Licht / Donker / Systeem | |
| Zurzeit: | Currently: | Huidig: | |
| Sprache | Language | Taal | |
| Oberfläche | interface | interface | „Sprache der Oberfläche“ → „Interfacetaal“ |

### Knöpfe und Aktionen

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Opslaan | |
| Abbrechen | Cancel | Annuleren | |
| Schließen | Close | Sluiten | |
| Übernehmen | Apply | Toepassen | |
| Löschen | Delete | Verwijderen | |
| Umbenennen | Rename | Naam wijzigen | |
| Bearbeiten | Edit | Bewerken | |
| Hinzufügen | Add | Toevoegen | |
| Exportieren / Export | Export | Exporteren / Export | |
| Drucken / PDF | Print / PDF | Afdrukken / PDF | |
| Kopieren | Copy | Kopiëren | |
| Senden | Send | Verzenden | |
| Erneut versuchen | Try again | Opnieuw proberen | |
| Weiter / Zurück | Next / Back | Volgende / Vorige | Wiedergabe „Weiter“ (Resume) = „Hervatten“ |
| Fertig | Done | Gereed | |
| Alle an / Alle aus | Select all / Clear all | Alles selecteren / Alles wissen | |
| Aufklappen / Zuklappen | Expand / Collapse | Uitvouwen / Samenvouwen | |
| Im Browser öffnen | Open in browser | Openen in browser | |
| Meldung schließen | Dismiss message | Melding sluiten | |
| Technische Details | Technical details | Technische details | |

### Meldungen

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Opmerking | |
| Tipp | Tip | Tip | |
| Warnung | Warning | Waarschuwing | |
| Fehler | Error | Fout | |
| Fehler beim … | Could not … | Kan … niet … | „Kan het bestand niet opslaan: {0}“ |
| … wurde abgebrochen. | … was canceled. | … is geannuleerd. | |
| … erfolgreich gespeichert | … saved | … opgeslagen | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Selecteer links ten minste één document. | |
| nicht verfügbar | not available | niet beschikbaar | |

### KI-Anbindung

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | in nl-Software üblich, nicht „KI“ |
| KI-Modell | AI model | AI-model | |
| Chat-KI | chat AI | chat-AI | |
| Anbieter | provider | provider | Microsoft nl: „provider“ |
| Fake-KI (Testmodus) | Fake AI (test mode) | Nep-AI (testmodus) | nur Anzeige |
| Lokal | local | lokaal | „Ollama (lokaal)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Aangepast (OpenAI-compatibel) | |
| API-Schlüssel | API key | API-sleutel | |
| Endpunkt / Server-Adresse | endpoint / server URL | eindpunt / serveradres | |
| Modelle suchen | Find models | Modellen zoeken | |
| Modelle online abrufen | Fetch models online | Modellen online ophalen | |
| Speichern & Verbinden | Save & connect | Opslaan en verbinden | |
| Verbindung testen | Test connection | Verbinding testen | |
| Zeitüberschreitung | timeout | time-out | |
| Kontingent | quota | quotum | Mehrzahl „quota“ |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope denkt na… | |
| Antwortet … | Answering… | Antwoorden… | |
| Sprache der KI-Ergebnisse (Ergebnissprache) | Language of AI results | Taal van AI-resultaten | „Wie Oberfläche“ → „Zelfde als interface“, „Wie Unterlagen“ → „Zelfde als studiemateriaal“ |
| Schlüsselbund | keyring | sleutelbos | wie GNOME nl („Sleutelbos ontgrendelen“) |
| entsperren | unlock | ontgrendelen | |

### Dokumente und Chat

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | document(en) | |
| aktivierte / angehakte Dokumente | selected documents | geselecteerde documenten | |
| fehlt (Datei nicht gefunden) | missing | ontbreekt | |
| Unterlagen | materials | studiemateriaal | „anhand meiner Unterlagen“ → „op basis van mijn studiemateriaal“; kurz „materiaal“ |
| Textstelle(n) | passage(s) | tekstpassage(s) | |
| Auszüge | excerpts | fragmenten | |
| Quelle / Quelldokumente | source / source documents | bron / brondocumenten | |
| Chat & Fragen | Chat & questions | Chat en vragen | Reitername |
| Gesprächsverlauf | conversation history | gespreksgeschiedenis | |
| Chat-Protokoll | chat log | chatlogboek | |
| Sie / Assistent (KI) | You / Assistant (AI) | Jij / Assistent (AI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Nuttig / Niet nuttig | |

### Lernen

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Flashcards | in nl-Lernsoftware gängig (Quizlet, Anki-Umfeld); nicht „systeemkaarten“ |
| Karteikarte(n) | flashcard(s) | flashcard(s) | de flashcard |
| Stapel | deck | stapel | |
| Lernstand | learning progress | leervoortgang | |
| Vorderseite / Rückseite | front / back | voorkant / achterkant | |
| Umdrehen | Flip | Omdraaien | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Wist ik / Wist ik niet | „Gekend“ klingt belgisch |
| Mindmap | mind map | mindmap | ein Wort, Reiter „Mindmap“ |
| Ast / Hauptast | branch / main branch | tak / hoofdtak | |
| Knoten | node | knooppunt | |
| Thema / Unterthema | topic / subtopic | onderwerp / subonderwerp | |
| Im Chat erklären lassen | Explain in chat | Uitleggen in chat | |
| Präsentation | presentation | presentatie | |
| Folie(n) | slide(s) | dia('s) | wie PowerPoint nl |
| Titelfolie | title slide | titeldia | |
| Stichpunkt(e) | bullet point(s) | opsommingsteken(s) / punt(en) | im Fließtext „punt“, in Einstellungen „opsommingsteken“ |
| Sprechernotizen | speaker notes | notities | PowerPoint nl „Notities“; ausführlich „sprekersnotities“ |
| Quiz | quiz | quiz | Mehrzahl „quizzen“ |
| Frage / Antwort | question / answer | vraag / antwoord | |
| Fragenpool | question pool | vragenpool | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | enkele keuze / meerkeuze | |
| Wahr / Falsch | True / False | Waar / Onwaar | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Goed / Fout | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | oefenmodus / examenmodus | |
| Falsche wiederholen | Retry incorrect | Foute vragen herhalen | |
| Ergebnis / Verlauf | result / history | resultaat / geschiedenis | |

### Datentabelle und Bericht

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | gegevenstabel | Reiter „Gegevenstabel“ |
| Zeile / Spalte | row / column | rij / kolom | |
| Zelle | cell | cel | |
| Kopfzeile | header row | koprij | |
| Sortieren / Filter | sort / filter | sorteren / filter | |
| Weitere Zeilen ergänzen | Add more rows | Meer rijen toevoegen | |
| Vorlage | template | sjabloon | |
| Zeitleiste | timeline | tijdlijn | |
| Bericht(e) | report(s) | rapport(en) | |
| Studio-Inhalte einbetten | Embed studio content | Studio-inhoud insluiten | |
| Zusammenfassung | summary | samenvatting | |
| Begriffe / Glossar | terms / glossary | begrippen / woordenlijst | |
| Merksatz | key takeaway | kernpunt | |
| Selbsttest | self-test | zelftest | |
| Eigene Vorgabe | Custom instructions | Eigen instructies | |
| Ihre Vorgabe | Your instructions | Jouw instructies | |
| Quelle (Spalte) | source | Bron | gespeicherter Name bleibt „Quelle“ |
| Grundlage: … | Based on: … | Gebaseerd op: … | |
| Lernübersicht | Study guide | Studiegids | |
| Zusammenfassung / Briefing | Summary / briefing | Samenvatting / briefing | |
| Eingebettet | Embedded | Ingesloten | |
| Wiederholung (doppelte Zeile) | duplicate | duplicaat | |

### Audio und Video

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | audiosamenvatting | |
| Sprachausgabe | Text-to-speech | Tekst-naar-spraak | wie Windows nl |
| Systemstimme | system voice | systeemstem | |
| Offline-Stimme | offline voice | offline stem | „Offline stem instellen“, „Offline stem beheren“ |
| Stimme / Stimmen | voice / voices | stem / stemmen | |
| Sprecher / Sprecherin | speaker / narrator | spreker / verteller | Anzeige „Verteller“ |
| Moderatorin / Experte | host / expert | presentator / expert | Anzeige „Presentator“ / „Expert“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Samenvatting / Podcastgesprek / Korte briefing | nur Anzeige |
| kurz / mittel / lang | short / medium / long | kort / gemiddeld / lang | |
| Schwerpunkt | focus | focus | |
| Skript | script | script | |
| Beitrag | episode | aflevering | |
| Abschnitt (Skript) | segment | segment | |
| Audiodatei | audio file | audiobestand | |
| Tonspur | audio track | audiospoor | |
| Wiedergabe / Abspielen | playback / play | afspelen / afspelen | |
| Tempo | speed | snelheid | |
| Erklärvideo | explainer video | uitlegvideo | |
| Videoübersicht | video overview | video-overzicht | |
| Szene(n) | scene(s) | scène(s) | |
| Sprechtext(e) | narration | gesproken tekst | |
| vertont | narrated | ingesproken | |
| zusammensetzen (Audio) | combine | samenvoegen | |
| veraltet | outdated | verouderd | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | schatting / duur / kosten | |
| Einführungspreis | introductory price | introductieprijs | |
| Sprachausgabe (Option) | text-to-speech option | spraakoptie | „De gekozen spraakoptie …“ |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Instellingen › Tijd en taal › Taal en regio › Taalopties | Windows 11 nl, bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Tijd en taal › Spraak › Stemmen beheren › Stemmen toevoegen | bitte prüfen |
| „Sprachausgabe“ bzw. „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | “Tekst-naar-spraak” | Funktion im Taalpakket, bitte prüfen |
| Kontingent | quota | quotum | Gemini |
| kostenlose Stufe | free tier | gratis laag | Gemini nl: „gratis niveau“ möglich; bleib bei „gratis laag“ |
| Zeitüberschreitung | timeout | time-out | |
| Audiodatei erzeugen | Generate audio file | Audiobestand genereren | |
| Audio zusammensetzen | Combine audio | Audio samenvoegen | |
| Vollbild | full screen | volledig scherm | |
| pausiert | paused | gepauzeerd | |
| Visual-C++-Laufzeit | Visual C++ runtime | Visual C++-runtime | |

### Installationsprogramm

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | installatie / wizard | „StudyScope Setup“ bleibt Name |
| Installationsordner / Zielordner | installation folder / destination folder | installatiemap / doelmap | |
| Standardordner | default folder | standaardmap | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | snelkoppeling in menu Start / op het bureaublad | |
| Eintrag im Anwendungsmenü | application menu entry | item in toepassingsmenu | Linux |
| Benutzerdaten | user data | gebruikersgegevens | |
| Neuinstallation / Update | new installation / update | nieuwe installatie / update | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Installeren / Bijwerken / Verwijderen | Windows nl: „Verwijderen“ für Deinstallieren |
| Fertig stellen | Finish | Voltooien | |
| Fertig (Schritt) | Done | Gereed | |
| StudyScope deinstallieren | Uninstall StudyScope | StudyScope verwijderen | |
| Endgültig löschen | Delete permanently | Definitief verwijderen | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Instellingen → Apps → Geïnstalleerde apps | Windows 11 nl |
| Entwickler-Build | developer build | ontwikkelaarsbuild | |
| „… %“ | „…%“ | „…%“ | ohne Leerzeichen |

### Exporte

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Inhoud | |
| F: / A: | Q: / A: | V: / A: | Vraag / Antwoord |
| Lösung / Lösungen | Solution / Solutions | Oplossing / Oplossingen | |
| Prüfen | Check | Controleren | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Goed! / Helaas fout. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (meerdere antwoorden zijn goed) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Alles uitvouwen / Alles samenvouwen | |
| Alle umdrehen | Flip all | Alles omdraaien | |
| Erstellt mit StudyScope | Created with StudyScope | Gemaakt met StudyScope | |
| erstellt am … | created … | gemaakt op … | |
| Quellen: … | Sources: … | Bronnen: … | |
| vertont mit … | narrated with … | ingesproken met … | |
| mit Ton / ohne Ton | with sound / without sound | met geluid / zonder geluid | |
| Sprechtexte je Folie | Narration per slide | Gesproken tekst per dia | |
| Vorige / Nächste Folie | Previous / Next slide | Vorige / Volgende dia | |
| Leertaste / Pos1 / Ende | Space / Home / End | Spatiebalk / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | “StudyScope Vraag” | Word-Stijl |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | “Titel”, “Voettekst”, “Dianummer” | wie PowerPoint nl |

### Websuche

| Deutsch | Englisch | Niederländisch | Hinweis |
|---|---|---|---|
| Websuche | web search | zoeken op het web | Abschnitt „🌐 Zoeken op het web“; kurz „webzoekopdracht“ vermeiden |
| Suchdienst | search provider | zoekdienst | |
| Kein Suchdienst | No search provider | Geen zoekdienst | |
| Auch im Internet suchen | Also search the web | Ook op het web zoeken | |
| Treffer (der Suche) | result(s) | resultaat/resultaten | „Resultaten per vraag“ |
| Web-Quelle | web source | webbron | |
| Suchanfrage | search query | zoekopdracht | |
| Instanz (SearXNG) | instance | instantie | |
| Metasuchmaschine | metasearch engine | metazoekmachine | |
| Kontingent / Monatskontingent | quota / monthly quota | quotum / maandquotum | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | bestedingslimiet (pay-as-you-go) | |
| Credit | credit | credit | |
| Schlüssel holen | Get a key | Sleutel aanvragen | „Sleutel aanvragen bij Tavily“ |
| Suchindizes Dritter | third-party search indexes | zoekindexen van derden | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Zoeken op het web inschakelen? / Begrepen, inschakelen | |
| Web an | Web on | Web aan | |
| Unterlagen: / Web: | Materials: / Web: | Materiaal: / Web: | |
| Keine Web-Treffer | No web results | Geen webresultaten | |
| Websuche nicht verfügbar | Web search unavailable | Zoeken op het web niet beschikbaar | |
| Quellen: | Sources: | Bronnen: | |
| Zugang (prüfen) | access (check) | toegang (controleren) | „Toegang tot Tavily controleren…“ |
| Trotzdem speichern | Save anyway | Toch opslaan | |
| Nicht gespeichert: … | Not saved: … | Niet opgeslagen: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | opgeslagen, maar niet gecontroleerd | |
| Tavily-Konto öffnen | Open Tavily account | Tavily-account openen | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Deze maand verbruikt volgens Tavily: 3 van 1.000 credits | Plural über ICU |
| Einstellungen der Websuche | Web search settings | Instellingen voor zoeken op het web | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Instellingen openen | |
| Im Internet suchen nach | Search the web for | Op het web zoeken naar | |
| Suchtext | search text | zoektekst | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Bij toevoegen ook op het web zoeken | |
| Web: Titel | Web: title | Web: titel | |
| Quellen aus dem Internet | Sources from the web | Bronnen van het web | |
| [W1] | [W1] | [W1] | |
| abgerufen am … | retrieved on … | opgehaald op … | |
| Websuche nach „…“ | Web search for “…” | Zoeken op het web naar “…” | |
| … Quellen aus dem Internet zitiert | … web sources cited | … webbronnen geciteerd | |
| … stützt sich auf das Internet | … is based on the web | … is gebaseerd op het web | |

### Windows-Menüpfade (Windows 11, Niederländisch)

| Deutsch | Niederländisch | Hinweis |
|---|---|---|
| Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Instellingen › Tijd en taal › Taal en regio › Taalopties | nach bestem Wissen, bitte prüfen |
| Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Tijd en taal › Spraak › Stemmen beheren › Stemmen toevoegen | bitte prüfen |
| Einstellungen → Apps → Installierte Apps | Instellingen → Apps → Geïnstalleerde apps | |
| Visual-C++-Laufzeit installieren | Visual C++ Redistributable installeren | Produktname von Microsoft bleibt englisch |
