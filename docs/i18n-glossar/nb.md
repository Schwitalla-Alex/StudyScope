## Norwegisch, Bokmål (nb)

Verbindliche Begriffe und Regeln für die norwegische Oberfläche (Bokmål, Kultur `nb`/`nb-NO`). Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus der deutschen und der englischen Fassung (Bedeutung des Deutschen, Knappheit des Englischen).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Direkte Anrede mit „du“, klein geschrieben („Velg en fil“, „kontoen din“), wie im Microsoft-Styleguide für Norwegisch (Bokmål) und in Windows 11/Office. Kein „De“ (veraltet). Wo es knapper ist, unpersönlich oder im Passiv („Filen ble lagret.“, „Kan ikke åpne filen.“). |
| Groß-/Kleinschreibung | Nur Satzanfang groß (*sentence case*) bei Knöpfen, Menüs, Überschriften, Reitern („Åpne fil…“, „Test tilkobling“). Sprachen, Wochentage und Monate klein („norsk“, „mandag“, „juli“). Produktnamen wie im Original. |
| Knöpfe und Menübefehle | Imperativ wie in Windows/Office: „Lagre“, „Avbryt“, „Slett“, „Åpne fil…“, „Lag studiekort“. Abschnittsnamen als Substantiv („Innstillinger“, „Utseende“, „Eksport“). Laufende Vorgänge mit Partizip und Auslassung: „Lagrer…“, „Genererer svar…“. Fragen in Dialogtiteln: „Slette profilen?“, „Slå på nettsøk?“. |
| Komposita | Norwegische Zusammensetzungen zusammen schreiben („datatabell“, „lydfil“, „offlinestemme“, „systemstemme“, „nettsøk“). Mit Abkürzungen, Produktnamen oder Ziffern mit Bindestrich: „KI-modell“, „API-nøkkel“, „PDF-fil“, „MP3-eksport“, „Gemini-nøkkel“. |
| Bestimmtheit und Platzhalter | Bokmål hängt den bestimmten Artikel an („filen“, „profilen“). Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) stehen in Anführungszeichen oder hinter Doppelpunkt, nie mit angehängter Endung („Profilen «{name}» …“, „Fil: {file}“). Genitiv-s an Platzhaltern vermeiden („for {provider}“ statt „{provider}s“). |
| Anführungszeichen | «…» (Guillemets, norwegischer Standard nach Språkrådet und Microsoft-Styleguide nb). Verschachtelt ‘…’ (U+2018/U+2019). Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?` und keine innerhalb der «…». Gedankenstrich als Halbgeviertstrich mit Leerzeichen („StudyScope – om“). Zahl und Einheit mit (geschütztem) Leerzeichen („5 MB“, „3 s“); Prozent mit Leerzeichen („50 %“, CLDR nb). Zahlen nur über die Kultur formatieren. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Åpne fil…“, „Lagrer…“). |
| Zahlen | Kultur nb-NO: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen („1 000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR nb) | Genau `one` und `other`. Beispiel: `{count, plural, one {# lysbilde} other {# lysbilder}}`. Kein `=1` statt `one`. |
| Abkürzungen | z. B. → „f.eks.“, ca. → „ca.“, ggf. → „ev.“ bzw. „om nødvendig“, inkl. → „inkl.“, usw. → „osv.“, d. h. → „dvs.“, max./min. → „maks.“/„min.“ (Einheit Minuten: „min“). Lieber ausschreiben, wo Platz ist. |
| Einheiten | Wie im norwegischen Explorer: „kB“, „MB“, „GB“; Zeit „s“, „min“, „t“ (Stunde). |
| Tastennamen | Wie im norwegischen Windows (Microsoft-Terminologie): Ctrl, Alt, Esc, Tab, Enter, Home, End, Page Up, Page Down, Delete bleiben; „Skift“ für Umschalt, „Mellomrom“ für die Leertaste, Pfeiltasten „Venstre pil/Høyre pil/Pil opp/Pil ned“. Kombinationen wie im Original: „Ctrl+B“, „Ctrl + musehjul“. |
| KI erzeugt etwas | „lag“ für Knöpfe („Lag tankekart“), Status „Genererer…“, „Generer på nytt“ für erneutes Erzeugen |
| Benutzer legt etwas an | „opprett“ („Opprett profil“, „Ny profil…“) |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Immer das typografische ’ (U+2019), nie das gerade ' – ein gerades ' vor { } # \| würde den Text als ICU-Literal verschlucken. |

### Tasten

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Skift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Mellomrom | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | Venstre pil/Høyre pil | |
| Doppelklick | double-click | dobbeltklikk | Anweisung: „Dobbeltklikk“ |
| Mausrad | mouse wheel | musehjul | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Pluss / Ctrl + Minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („PDF-fil“, „eksporter til PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle (Export), „credits“ von Tavily.

### Allgemeine Oberfläche

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Innstillinger | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / emne | |
| Themengebiet | subject area | fagområde | |
| Neues Profil… | New profile… | Ny profil… | |
| Datei öffnen… | Open file… | Åpne fil… | |
| Hilfe | Help | Hjelp | |
| Über StudyScope | About StudyScope | Om StudyScope | |
| StudyScope unterstützen | Support StudyScope | Støtt StudyScope | |
| Anwendung schließen | Exit | Avslutt | |
| Reiter | tab | fane | |
| Zoom (der Oberfläche) | zoom | zoom | |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Zoom inn / Zoom ut | |
| Standardgröße | default size | standardstørrelse | |
| » Mehr | » More | » Mer | |
| Seitenleiste | sidebar | sidepanel | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Skjul/vis sidepanelet | |
| Statusleiste | status bar | statuslinje | |
| Menü | menu | meny | |
| Fenster | window | vindu | |
| Vollbild | full screen | fullskjerm | |
| Vortragsmodus | presentation mode | presentasjonsmodus | |
| Ansicht | view | visning | |
| Abschnitt | section | del | |
| Darstellung | Appearance | Utseende | |
| Farbschema | Color scheme | Fargetema | |
| Hell / Dunkel / System | Light / Dark / System | Lys / Mørk / System | „Wie System“ → „Som systemet“ |
| Zurzeit: | Currently: | Nå: | |
| Sprache | Language | Språk | |
| Oberfläche | interface | grensesnitt | |
| Profil „Standard“ (Anzeige) | Default | Standard | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse | AI output language | Språk for KI-resultater | „Wie Oberfläche“ → „Som grensesnittet“, „Wie Unterlagen“ → „Som materialet“ |
| Übersetzungsfehler melden | Report a translation error | Rapporter oversettelsesfeil | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Lagre | |
| Abbrechen | Cancel | Avbryt | |
| Schließen | Close | Lukk | |
| Übernehmen | Apply | Bruk | |
| Löschen | Delete | Slett | |
| Umbenennen | Rename | Gi nytt navn | |
| Bearbeiten | Edit | Rediger | |
| Hinzufügen | Add | Legg til | |
| Exportieren / Export | Export | Eksporter / Eksport | Knopf / Abschnitt |
| Drucken / PDF | Print / PDF | Skriv ut / PDF | |
| Kopieren | Copy | Kopier | |
| Senden | Send | Send | |
| Erneut versuchen | Try again | Prøv igjen | |
| Weiter / Zurück | Next / Back | Neste / Tilbake | |
| Fertig | Done | Ferdig | |
| Alle an / Alle aus | Select all / Clear all | Alle / Ingen | kurz, Platz in der Seitenleiste |
| Aufklappen / Zuklappen | Expand / Collapse | Vis / Skjul | |
| Im Browser öffnen | Open in browser | Åpne i nettleseren | |
| Meldung schließen | Dismiss message | Lukk meldingen | |
| Technische Details | Technical details | Tekniske detaljer | |

### Meldungen

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Merk | |
| Tipp | Tip | Tips | |
| Warnung | Warning | Advarsel | |
| Fehler | Error | Feil | |
| Fehler beim … | Could not … | Kunne ikke … | |
| … wurde abgebrochen. | … was canceled. | … ble avbrutt. | |
| … erfolgreich gespeichert | … saved | … ble lagret | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Merk av minst ett dokument til venstre. | |
| nicht verfügbar | not available | ikke tilgjengelig | |

### KI-Anbindung

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| KI | AI | KI | in norwegischer Software üblich (kunstig intelligens), „KI-modell“ |
| KI-Modell | AI model | KI-modell | |
| Chat-KI | chat AI | chat-KI | |
| Anbieter | provider | leverandør | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Simulert KI (testmodus) | |
| Lokal | local | lokal | „Ollama (lokal)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Egendefinert (OpenAI-kompatibel) | |
| API-Schlüssel | API key | API-nøkkel | |
| Endpunkt / Server-Adresse | endpoint / server URL | endepunkt / serveradresse | |
| Modelle suchen | Find models | Finn modeller | |
| Modelle online abrufen | Fetch models online | Hent modeller på nett | |
| Speichern & Verbinden | Save & connect | Lagre og koble til | |
| Verbindung testen | Test connection | Test tilkobling | |
| Zeitüberschreitung | timeout | tidsavbrudd | |
| Kontingent | quota | kvote | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope tenker… | |
| Antwortet … | Answering… | Svarer… | |
| Schlüsselbund (Linux) | keyring | nøkkelring | wie im norwegischen GNOME |

### Dokumente und Chat

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokument / dokumenter | |
| aktivierte / angehakte Dokumente | selected documents | avmerkede dokumenter | |
| fehlt (Datei nicht gefunden) | missing | mangler | |
| Unterlagen | materials | materiale | „materialet ditt“, „dokumentene dine“ |
| Textstelle(n) | passage(s) | tekstutdrag | Plural gleich |
| Auszüge | excerpts | utdrag | |
| Quelle / Quelldokumente | source / source documents | kilde / kildedokumenter | |
| Chat & Fragen | Chat & questions | Chat og spørsmål | |
| Gesprächsverlauf | conversation history | samtalehistorikk | |
| Chat-Protokoll | chat log | chatlogg | |
| Sie / Assistent (KI) | You / Assistant (AI) | Du / Assistent (KI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Nyttig / Ikke nyttig | |

### Lernen

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Studiekort | |
| Karteikarte(n) | flashcard(s) | studiekort | Plural gleich; kurz „kort“ |
| Stapel | deck | kortstokk | |
| Lernstand | learning progress | læringsstatus | |
| Vorderseite / Rückseite | front / back | forside / bakside | |
| Umdrehen | Flip | Snu | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Kunne det / Kunne ikke | |
| Mindmap | mind map | tankekart | |
| Ast / Hauptast | branch / main branch | gren / hovedgren | |
| Knoten | node | node | |
| Thema / Unterthema | topic / subtopic | emne / underemne | |
| Im Chat erklären lassen | Explain in chat | Forklar i chatten | |
| Präsentation | presentation | presentasjon | |
| Folie(n) | slide(s) | lysbilde / lysbilder | wie PowerPoint nb |
| Titelfolie | title slide | tittellysbilde | wie PowerPoint nb |
| Stichpunkt(e) | bullet point(s) | punkt / punkter | |
| Sprechernotizen | speaker notes | notater | wie PowerPoint nb („Notater“) |
| Quiz | quiz | quiz | Plural „quizer“ |
| Frage / Antwort | question / answer | spørsmål / svar | |
| Fragenpool | question pool | spørsmålsbank | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | ett svar / flere svar | |
| Wahr / Falsch | True / False | Sant / Usant | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Riktig / Feil | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | øvingsmodus / prøvemodus | |
| Falsche wiederholen | Retry incorrect | Øv på feil svar | |
| Ergebnis / Verlauf | result / history | resultat / historikk | |

### Datentabelle und Bericht

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | datatabell | |
| Zeile / Spalte | row / column | rad / kolonne | |
| Zelle | cell | celle | |
| Kopfzeile | header row | overskriftsrad | |
| Sortieren / Filter | sort / filter | sorter / filter | |
| Weitere Zeilen ergänzen | Add more rows | Legg til flere rader | |
| Vorlage | template | mal | |
| Zeitleiste | timeline | tidslinje | |
| Bericht(e) | report(s) | rapport / rapporter | |
| Studio-Inhalte einbetten | Embed studio content | Bygg inn studioinnhold | |
| Zusammenfassung | summary | sammendrag | |
| Begriffe / Glossar | terms / glossary | begreper / ordliste | |
| Merksatz | key takeaway | husk | Überschrift „Husk“ |
| Selbsttest | self-test | test deg selv | |
| Eigene Vorgabe | Custom instructions | Egne instruksjoner | |
| Ihre Vorgabe | Your instructions | Dine instruksjoner | |
| Quelle (Spalte) | source | Kilde | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Basert på: … | |
| Lernübersicht | Study guide | Studieguide | |
| Zusammenfassung / Briefing | Summary / briefing | Sammendrag / orientering | |
| Eingebettet | Embedded | Innebygd | |
| Wiederholung (doppelte Zeile) | duplicate | duplikat | |

### Audio und Video

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | lydsammendrag | |
| Sprachausgabe | Text-to-speech | Talesyntese | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | systemstemme | |
| Offline-Stimme | offline voice | offlinestemme | „Konfigurer offlinestemme“, „Administrer offlinestemme“ |
| Stimme / Stimmen | voice / voices | stemme / stemmer | |
| Sprecher / Sprecherin | speaker / narrator | taler / forteller | „Sprecherin“ → „Forteller“ |
| Moderatorin / Experte | host / expert | programleder / ekspert | |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Sammendrag / Podkastsamtale / Kort orientering | nur Anzeige |
| kurz / mittel / lang | short / medium / long | kort / middels / lang | |
| Schwerpunkt | focus | fokus | |
| Skript | script | manus | |
| Beitrag | episode | innslag | |
| Abschnitt (Skript) | segment | segment | |
| Audiodatei | audio file | lydfil | |
| Tonspur | audio track | lydspor | |
| Wiedergabe / Abspielen | playback / play | avspilling / spill av | |
| Tempo | speed | hastighet | |
| Erklärvideo | explainer video | forklaringsvideo | |
| Videoübersicht | video overview | videooversikt | |
| Szene(n) | scene(s) | scene / scener | |
| Sprechtext(e) | narration | fortellertekst | |
| vertont | narrated | med fortellerstemme | |
| zusammensetzen (Audio) | combine | sette sammen | |
| veraltet | outdated | utdatert | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | anslag / varighet / kostnad | |
| Einführungspreis | introductory price | introduksjonspris | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region | Settings › Time & language › Language & region | Innstillinger › Tid og språk › Språk og område | Windows 11 nb |
| Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Tid og språk › Tale › Behandle stemmer › Legg til stemmer | Windows 11 nb – bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | «Tekst til tale» | Name der Sprachfunktion in Windows nb |
| kostenlose Stufe | free tier | gratisnivå | Gemini |
| Audiodatei erzeugen | Generate audio file | Lag lydfil | |
| Audio zusammensetzen | Combine audio | Sett sammen lyd | |
| pausiert | paused | satt på pause | |

### Installationsprogramm

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | installasjonsprogram / veiviser | |
| Installationsordner / Zielordner | installation folder / destination folder | installasjonsmappe / målmappe | |
| Standardordner | default folder | standardmappe | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | snarvei på Start-menyen / snarvei på skrivebordet | |
| Eintrag im Anwendungsmenü | application menu entry | oppføring i programmenyen | Linux |
| Benutzerdaten | user data | brukerdata | |
| Neuinstallation / Update | new installation / update | ny installasjon / oppdatering | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Installer / Oppdater / Avinstaller | |
| Fertig stellen | Finish | Fullfør | |
| Fertig (Schritt) | Done | Ferdig | |
| StudyScope deinstallieren | Uninstall StudyScope | Avinstaller StudyScope | |
| Endgültig löschen | Delete permanently | Slett permanent | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Innstillinger → Apper → Installerte apper | Windows 11 nb |
| Entwickler-Build | developer build | utviklerversjon | |
| „… %“ | „…%“ | „… %“ | mit Leerzeichen wie CLDR nb |

### Exporte

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Innhold | |
| F: / A: | Q: / A: | S: / Sv: | Spørsmål / Svar |
| Lösung / Lösungen | Solution / Solutions | Løsning / Løsninger | |
| Prüfen | Check | Kontroller | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Riktig! / Dessverre feil. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (flere svar er riktige) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Vis alle / Skjul alle | |
| Alle umdrehen | Flip all | Snu alle | |
| Erstellt mit StudyScope | Created with StudyScope | Laget med StudyScope | |
| erstellt am … | created … | opprettet … | |
| Quellen: … | Sources: … | Kilder: … | |
| vertont mit … | narrated with … | fortellerstemme: … | |
| mit Ton / ohne Ton | with sound / without sound | med lyd / uten lyd | |
| Sprechtexte je Folie | Narration per slide | Fortellertekst per lysbilde | |
| Vorige / Nächste Folie | Previous / Next slide | Forrige / Neste lysbilde | |
| Leertaste / Pos1 / Ende | Space / Home / End | Mellomrom / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | «StudyScope Spørsmål» | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | «Tittel», «Bunntekst», «Lysbildenummer» | wie im norwegischen PowerPoint |

### Websuche

| Deutsch | Englisch | Norwegisch | Hinweis |
|---|---|---|---|
| Websuche | web search | nettsøk | Abschnitt „🌐 Nettsøk“ |
| Suchdienst | search provider | søketjeneste | |
| Kein Suchdienst | No search provider | Ingen søketjeneste | |
| Auch im Internet suchen | Also search the web | Søk også på nettet | |
| Treffer (der Suche) | result(s) | treff | Plural gleich |
| Web-Quelle | web source | nettkilde | |
| Suchanfrage | search query | søk | |
| Instanz (SearXNG) | instance | instans | |
| Metasuchmaschine | metasearch engine | metasøkemotor | |
| Kontingent / Monatskontingent | quota / monthly quota | kvote / månedskvote | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | utgiftsgrense (pay-as-you-go) | |
| Credit | credit | credit / credits | nicht übersetzen |
| Schlüssel holen | Get a key | Skaff nøkkel | |
| Suchindizes Dritter | third-party search indexes | søkeindekser fra tredjeparter | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Slå på nettsøk? / Forstått, slå på | |
| Web an | Web on | Nett på | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Materiale: / Nett: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Ingen nettreff | |
| Websuche nicht verfügbar | Web search unavailable | Nettsøk er ikke tilgjengelig | |
| Quellen: | Sources: | Kilder: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | tilgang (kontroller) | |
| Trotzdem speichern | Save anyway | Lagre likevel | |
| Nicht gespeichert: … | Not saved: … | Ikke lagret: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | lagret, men ikke kontrollert | |
| Tavily-Konto öffnen | Open Tavily account | Åpne Tavily-kontoen | |
| Einstellungen der Websuche | Web search settings | Innstillinger for nettsøk | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Åpne innstillinger | |
| Im Internet suchen nach | Search the web for | Søk på nettet etter | |
| Suchtext | search text | søketekst | |
| Web: Titel | Web: title | Web: tittel | „Web:“ in allen Sprachen gleich (Export) |
| Quellen aus dem Internet | Sources from the web | Kilder fra nettet | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | hentet … | |
| Websuche nach „…“ | Web search for “…” | Nettsøk etter «…» | |
