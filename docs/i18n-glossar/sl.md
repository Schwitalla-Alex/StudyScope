## Slowenisch (sl)

Verbindliche Begriffe und Regeln für die slowenische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus Deutsch (Bedeutung) und Englisch (Knappheit).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede in der 2. Person Plural („vi“) in Sätzen und Anweisungen, wie im Microsoft-Styleguide für Slowenisch und in Windows 11/Office („Izberite datoteko.“, „Kliknite …“). Pronomen „vi/vaš“ klein, nur wo nötig. Wo es geht, unpersönlich formulieren („Datoteka je shranjena.“, „Datoteke ni mogoče odpreti.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer („ste shranili“ ist maskulin). Stattdessen Partizip/Passiv auf das Objekt bezogen („Shranjeno.“, „Profil je izbrisan.“, „Preklicano.“) oder Präsens („Znam“/„Ne znam“). Kein Gendern mit Schrägstrich. |
| Fälle (Deklination) | Slowenisch dekliniert Substantive (6 Fälle, Dual). Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) nur an Nominativ-Stellen: Doppelpunkt oder Apposition („Datoteka: {name}“, „Izbrišem profil „{name}“?“ – der Name in Anführungszeichen bleibt unverändert). Produktnamen werden nicht dekliniert, bei Bedarf mit Gattungswort: „v aplikaciji StudyScope“, „storitev Tavily“. |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften, Reiter und Beschriftungen („Odpri datoteko …“, „Preizkusi povezavo“). Großgeschrieben nur Satzanfang, Eigennamen, Produktnamen und „StudyScope“. Sprachnamen, Wochentage und Monate klein („slovenščina“, „angleščina“). „splet“, „internet“ klein. |
| Knöpfe und Menübefehle | Imperativ 2. Person Singular wie in Windows/Office („Shrani“, „Prekliči“, „Izbriši“, „Odpri datoteko …“, „Ustvari učne kartice“). Anweisungen im Fließtext dagegen 2. Person Plural („Kliknite“, „Izberite“). Überschriften als Substantiv („Nastavitve“, „Videz“, „Izvoz“), laufende Vorgänge als Verbalsubstantiv („Shranjevanje …“, „Ustvarjanje odgovora …“). Rückfragen in Dialogtiteln mit 1. Person Singular Präsens wie bei Microsoft („Želite izbrisati profil?“ bzw. kurz „Izbrišem profil?“) – hier einheitlich „Želite …?“. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben), wie im Deutschen und nach Slovenski pravopis zulässig; einheitlich mit dem deutschen Original, damit Knopfnamen in Meldungen gleich aussehen. Verschachtelt: ‚…‘. Keine geraden "…" im sichtbaren Text. (»…« wäre ebenfalls korrekt, wird aber nicht gemischt.) |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`, nicht innerhalb der Anführungszeichen. Gedankenstrich als Halbgeviertstrich mit Leerzeichen („StudyScope – vizitka“). Zahl und Einheit mit (geschütztem) Leerzeichen („5 MB“, „3 s“, „50 %“ – CLDR sl mit Leerzeichen vor %). |
| Auslassung | „…“ als ein Zeichen (U+2026). Nach slowenischer Regel mit Leerzeichen, wenn ein ganzes Wort fehlt bzw. der Satz offen bleibt („Odpri datoteko …“, „Shranjevanje …“) – wie im Microsoft-Slowenisch. Direkt am Wort nur bei abgebrochenem Wort. |
| Zahlen | Über die Kultur sl-SI: Dezimalkomma, Tausendertrenner Punkt („1.000“, „10.000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR sl) | Kategorien `one`/`two`/`few`/`other`, alle vier angeben. `one` = Endung 01 (1, 101 …): „1 prosojnica“. `two` = Endung 02 (2, 102 … – Dual): „2 prosojnici“. `few` = Endung 03–04 und alle Dezimalzahlen: „3 prosojnice“. `other` = 0, 5–100 …: „5 prosojnic“ (Genitiv Plural). Beispiel: `{count, plural, one {# prosojnica} two {# prosojnici} few {# prosojnice} other {# prosojnic}}`. Auch Verb und Adjektiv richten sich nach der Zahl („Dodana je 1 kartica“, „Dodani sta 2 kartici“, „Dodane so 3 kartice“, „Dodanih je 5 kartic“) – die ganze Phrase in jede Kategorie schreiben. |
| Abkürzungen | z. B. → „npr.“, ca. → „pribl.“, ggf. → „po potrebi“, inkl. → „vključno z“, usw. → „itd.“, d. h. → „tj.“, max./min. → „najv.“/„najm.“. Lieber ausschreiben, wo Platz ist. |
| Tastennamen | Wie im slowenischen Windows (Microsoft-Terminologie): Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, Tab bleiben englisch; Leertaste „preslednica“; Pfeiltasten „puščica levo/desno/gor/dol“. Tastenkombinationen wie im Original („Ctrl+B“, „Ctrl + kolesce miške“). |
| KI erzeugt etwas | „ustvari“ („Ustvari učne kartice“, Status „Ustvarjanje …“) |
| Benutzer legt etwas an | „ustvari“ bzw. „dodaj“ („Ustvari profil“) |
| Erneut durch die KI | „Ustvari znova“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Apostroph kommt im Slowenischen praktisch nicht vor; falls nötig, nur typografisch ’ (U+2019) – ein gerades ' vor { } # | würde den Text als ICU-Literal verschlucken. |

### Tasten

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | preslednica | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | puščica levo/desno | |
| Doppelklick | double-click | dvoklik | Anweisung: „Dvokliknite“ |
| Mausrad | mouse wheel | kolesce miške | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + plus / Ctrl + minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Nicht deklinieren; bei Bedarf mit Gattungswort („v programu Word“, „storitev Tavily“).
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („datoteka PDF“, „izvoz v PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „Credit“ von Tavily (als „krediti“ nur im Fließtext).

### Allgemeine Oberfläche

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Nastavitve | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / tema | Beschriftung der Profilauswahl |
| Themengebiet | subject area | področje | |
| Neues Profil… | New profile… | Nov profil … | |
| Datei öffnen… | Open file… | Odpri datoteko … | |
| Hilfe | Help | Pomoč | |
| Über StudyScope | About StudyScope | O aplikaciji StudyScope | wie „O programu …“ bei Microsoft |
| StudyScope unterstützen | Support StudyScope | Podprite StudyScope | |
| Anwendung schließen | Exit | Izhod | |
| Reiter | tab | zavihek | |
| Zoom (der Oberfläche) | zoom | povečava | „Zoom der Oberfläche“ → „Povečava vmesnika“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Povečaj / Pomanjšaj | |
| Standardgröße | default size | privzeta velikost | |
| » Mehr | » More | » Več | |
| Seitenleiste | sidebar | stranska vrstica | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Strni/razširi stransko vrstico | |
| Statusleiste | status bar | vrstica stanja | |
| Menü | menu | meni | |
| Fenster | window | okno | |
| Vollbild | full screen | celozaslonski način | kurz „Celozaslonsko“ |
| Vortragsmodus | presentation mode | način predstavitve | |
| Ansicht | view | pogled | |
| Abschnitt | section | razdelek | |
| Darstellung | Appearance | Videz | |
| Farbschema | Color scheme | Barvna shema | |
| Hell / Dunkel / System | Light / Dark / System | Svetla / Temna / Sistemska | bezogen auf „shema“ (feminin); „Wie System“ → „Kot sistem“ |
| Zurzeit: | Currently: | Trenutno: | |
| Sprache | Language | Jezik | |
| Oberfläche | interface | vmesnik | |
| Profil „Standard“ (Anzeige) | Default | Privzeto | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse | AI output language | Jezik rezultatov UI | „Wie Oberfläche“ → „Kot vmesnik“, „Wie Unterlagen“ → „Kot gradiva“ |
| Übersetzungsfehler melden | Report a translation error | Prijavi napako v prevodu | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Shrani | |
| Abbrechen | Cancel | Prekliči | |
| Schließen | Close | Zapri | |
| Übernehmen | Apply | Uporabi | |
| Löschen | Delete | Izbriši | |
| Umbenennen | Rename | Preimenuj | |
| Bearbeiten | Edit | Uredi | |
| Hinzufügen | Add | Dodaj | |
| Exportieren / Export | Export | Izvozi / Izvoz | Knopf / Abschnitt |
| Drucken / PDF | Print / PDF | Natisni / PDF | |
| Kopieren | Copy | Kopiraj | |
| Senden | Send | Pošlji | |
| Erneut versuchen | Try again | Poskusi znova | |
| Weiter / Zurück | Next / Back | Naprej / Nazaj | |
| Fertig | Done | Končano | |
| Alle an / Alle aus | Select all / Clear all | Vse / Nič | kurz wie im Original (Welle-1-Lehre) |
| Aufklappen / Zuklappen | Expand / Collapse | Razširi / Strni | |
| Im Browser öffnen | Open in browser | Odpri v brskalniku | |
| Meldung schließen | Dismiss message | Zapri sporočilo | |
| Technische Details | Technical details | Tehnične podrobnosti | |

### Meldungen

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Opomba | |
| Tipp | Tip | Nasvet | |
| Warnung | Warning | Opozorilo | |
| Fehler | Error | Napaka | |
| Fehler beim … | Could not … | … ni mogoče … / … ni uspelo | „Datoteke ni mogoče shraniti: {0}“ |
| … wurde abgebrochen. | … was canceled. | … je preklicano. / Preklicano. | unpersönlich |
| … erfolgreich gespeichert | … saved | Shranjeno … | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Na levi izberite vsaj en dokument. | |
| nicht verfügbar | not available | ni na voljo | |

### KI-Anbindung

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| KI | AI | UI | „umetna inteligenca“, im Slowenischen übliche Abkürzung; unveränderlich („model UI“) |
| KI-Modell | AI model | model UI | |
| Chat-KI | chat AI | UI za klepet | |
| Anbieter | provider | ponudnik | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Simulirana UI (preizkusni način) | |
| Lokal | local | lokalno | „Ollama (lokalno)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Po meri (združljivo z OpenAI) | |
| API-Schlüssel | API key | ključ API | |
| Endpunkt / Server-Adresse | endpoint / server URL | končna točka / naslov strežnika | |
| Modelle suchen | Find models | Poišči modele | |
| Modelle online abrufen | Fetch models online | Pridobi modele prek spleta | |
| Speichern & Verbinden | Save & connect | Shrani in poveži | |
| Verbindung testen | Test connection | Preizkusi povezavo | |
| Zeitüberschreitung | timeout | časovna omejitev je potekla | |
| Kontingent | quota | kvota | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope razmišlja … | |
| Antwortet … | Answering… | Odgovarjanje … | |
| Schlüsselbund (Linux) | keyring | zbirka ključev | wie im slowenischen GNOME – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokument / dokumenta / dokumenti / dokumentov | |
| aktivierte / angehakte Dokumente | selected documents | izbrani dokumenti | |
| fehlt (Datei nicht gefunden) | missing | manjka | |
| Unterlagen | materials | gradiva | „anhand meiner Unterlagen“ → „na podlagi mojih gradiv“ |
| Textstelle(n) | passage(s) | odlomek / odlomka / odlomki / odlomkov | |
| Auszüge | excerpts | izvlečki | |
| Quelle / Quelldokumente | source / source documents | vir / izvorni dokumenti | |
| Chat & Fragen | Chat & questions | Klepet in vprašanja | Reitername |
| Gesprächsverlauf | conversation history | zgodovina pogovora | |
| Chat-Protokoll | chat log | dnevnik klepeta | |
| Sie / Assistent (KI) | You / Assistant (AI) | Vi / Pomočnik (UI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Koristno / Ni koristno | |

### Lernen

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Učne kartice | |
| Karteikarte(n) | flashcard(s) | kartica / kartici / kartice / kartic | |
| Stapel | deck | komplet | „komplet kartic“ |
| Lernstand | learning progress | napredek učenja | |
| Vorderseite / Rückseite | front / back | sprednja stran / zadnja stran | |
| Umdrehen | Flip | Obrni | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Znam / Ne znam | Präsens (geschlechtsneutral) |
| Mindmap | mind map | miselni vzorec | in slowenischen Schulen üblicher Begriff |
| Ast / Hauptast | branch / main branch | veja / glavna veja | |
| Knoten | node | vozlišče | |
| Thema / Unterthema | topic / subtopic | tema / podtema | |
| Im Chat erklären lassen | Explain in chat | Razloži v klepetu | |
| Präsentation | presentation | predstavitev | wie PowerPoint sl |
| Folie(n) | slide(s) | prosojnica / prosojnici / prosojnice / prosojnic | wie PowerPoint sl |
| Titelfolie | title slide | naslovna prosojnica | |
| Stichpunkt(e) | bullet point(s) | alineja / alineje | |
| Sprechernotizen | speaker notes | opombe govornika | |
| Quiz | quiz | kviz | |
| Frage / Antwort | question / answer | vprašanje / odgovor | |
| Fragenpool | question pool | nabor vprašanj | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | en odgovor / več odgovorov | |
| Wahr / Falsch | True / False | Drži / Ne drži | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Pravilno / Napačno | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | učni način / izpitni način | |
| Falsche wiederholen | Retry incorrect | Ponovi napačne | |
| Ergebnis / Verlauf | result / history | rezultat / zgodovina | |

### Datentabelle und Bericht

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | podatkovna tabela | |
| Zeile / Spalte | row / column | vrstica / stolpec | |
| Zelle | cell | celica | |
| Kopfzeile | header row | vrstica z glavo | |
| Sortieren / Filter | sort / filter | razvrsti / filter | |
| Weitere Zeilen ergänzen | Add more rows | Dodaj vrstice | |
| Vorlage | template | predloga | |
| Zeitleiste | timeline | časovnica | |
| Bericht(e) | report(s) | poročilo / poročila | |
| Studio-Inhalte einbetten | Embed studio content | Vdelaj vsebino studia | |
| Zusammenfassung | summary | povzetek | |
| Begriffe / Glossar | terms / glossary | pojmi / glosar | |
| Merksatz | key takeaway | za zapomniti | Überschrift „Zapomnite si“ |
| Selbsttest | self-test | samopreverjanje | |
| Eigene Vorgabe | Custom instructions | Navodila po meri | |
| Ihre Vorgabe | Your instructions | Vaša navodila | |
| Quelle (Spalte) | source | Vir | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Na podlagi: … | |
| Lernübersicht | Study guide | Učni pregled | |
| Zusammenfassung / Briefing | Summary / briefing | Povzetek / kratek pregled | |
| Eingebettet | Embedded | Vdelano | |
| Wiederholung (doppelte Zeile) | duplicate | dvojnik | |

### Audio und Video

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | zvočni povzetek | |
| Sprachausgabe | Text-to-speech | Branje besedila | Einstellungsabschnitt und Karte; Windows sl: „pretvorba besedila v govor“ |
| Systemstimme | system voice | sistemski glas | |
| Offline-Stimme | offline voice | glas brez povezave | „Nastavi glas brez povezave“, „Upravljaj glas brez povezave“ |
| Stimme / Stimmen | voice / voices | glas / glasovi | |
| Sprecher / Sprecherin | speaker / narrator | govorec / pripovedovalka | Anzeige „Pripovedovalka“ |
| Moderatorin / Experte | host / expert | voditeljica / strokovnjak | Geschlecht wie im Original |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Povzetek / Pogovor za podcast / Kratek pregled | nur Anzeige |
| kurz / mittel / lang | short / medium / long | kratko / srednje / dolgo | |
| Schwerpunkt | focus | poudarek | |
| Skript | script | scenarij | |
| Beitrag | episode | prispevek | |
| Abschnitt (Skript) | segment | odsek | |
| Audiodatei | audio file | zvočna datoteka | |
| Tonspur | audio track | zvočni posnetek | |
| Wiedergabe / Abspielen | playback / play | predvajanje / predvajaj | |
| Tempo | speed | hitrost | |
| Erklärvideo | explainer video | razlagalni video | |
| Videoübersicht | video overview | video pregled | |
| Szene(n) | scene(s) | prizor / prizora / prizori / prizorov | |
| Sprechtext(e) | narration | pripoved | |
| vertont | narrated | ozvočeno | |
| zusammensetzen (Audio) | combine | združi | |
| veraltet | outdated | zastarelo | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | ocena / trajanje / stroški | |
| Einführungspreis | introductory price | uvodna cena | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Nastavitve › Čas in jezik › Jezik in regija › Jezikovne možnosti | Windows 11 sl – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Čas in jezik › Govor › Upravljanje glasov › Dodaj glasove | bitte prüfen |
| „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | „Pretvorba besedila v govor“ | bitte prüfen |
| kostenlose Stufe | free tier | brezplačna raven | Gemini |
| Audiodatei erzeugen | Generate audio file | Ustvari zvočno datoteko | |
| Audio zusammensetzen | Combine audio | Združi zvok | |
| pausiert | paused | začasno ustavljeno | |

### Installationsprogramm

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | namestitveni program / čarovnik | |
| Installationsordner / Zielordner | installation folder / destination folder | mapa namestitve / ciljna mapa | |
| Standardordner | default folder | privzeta mapa | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | bližnjica v meniju Start / bližnjica na namizju | |
| Eintrag im Anwendungsmenü | application menu entry | vnos v meniju aplikacij | Linux |
| Benutzerdaten | user data | uporabniški podatki | |
| Neuinstallation / Update | new installation / update | nova namestitev / posodobitev | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Namesti / Posodobi / Odstrani | |
| Fertig stellen | Finish | Dokončaj | |
| Fertig (Schritt) | Done | Končano | |
| StudyScope deinstallieren | Uninstall StudyScope | Odstrani StudyScope | |
| Endgültig löschen | Delete permanently | Trajno izbriši | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Nastavitve → Aplikacije → Nameščene aplikacije | Windows 11 sl – bitte prüfen |
| Entwickler-Build | developer build | razvojna različica | |
| „… %“ | „…%“ | „… %“ | CLDR sl mit Leerzeichen |

### Exporte

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Kazalo | |
| F: / A: | Q: / A: | V: / O: | vprašanje / odgovor |
| Lösung / Lösungen | Solution / Solutions | Rešitev / Rešitve | |
| Prüfen | Check | Preveri | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Pravilno! / Žal napačno. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (pravilnih je več odgovorov) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Razširi vse / Strni vse | |
| Alle umdrehen | Flip all | Obrni vse | |
| Erstellt mit StudyScope | Created with StudyScope | Ustvarjeno z aplikacijo StudyScope | |
| erstellt am … | created … | ustvarjeno … | |
| Quellen: … | Sources: … | Viri: … | |
| vertont mit … | narrated with … | ozvočeno z: … | |
| mit Ton / ohne Ton | with sound / without sound | z zvokom / brez zvoka | |
| Sprechtexte je Folie | Narration per slide | Pripoved po prosojnicah | |
| Vorige / Nächste Folie | Previous / Next slide | Prejšnja / Naslednja prosojnica | |
| Leertaste / Pos1 / Ende | Space / Home / End | preslednica / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | „StudyScope vprašanje“ | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | „Naslov“, „Noga“, „Številka prosojnice“ | wie im slowenischen PowerPoint |

### Websuche

| Deutsch | Englisch | Slowenisch | Hinweis |
|---|---|---|---|
| Websuche | web search | spletno iskanje | Abschnitt „🌐 Spletno iskanje“ |
| Suchdienst | search provider | iskalna storitev | |
| Kein Suchdienst | No search provider | Brez iskalne storitve | |
| Auch im Internet suchen | Also search the web | Išči tudi v spletu | |
| Treffer (der Suche) | result(s) | zadetek / zadetka / zadetki / zadetkov | |
| Web-Quelle | web source | spletni vir | |
| Suchanfrage | search query | iskalna poizvedba | |
| Instanz (SearXNG) | instance | instanca | |
| Metasuchmaschine | metasearch engine | metaiskalnik | |
| Kontingent / Monatskontingent | quota / monthly quota | kvota / mesečna kvota | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | omejitev porabe (pay-as-you-go) | |
| Credit | credit | kredit | „3 od 1.000 kreditov“ |
| Schlüssel holen | Get a key | Pridobi ključ | |
| Suchindizes Dritter | third-party search indexes | iskalni indeksi tretjih oseb | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Želite vklopiti spletno iskanje? / Razumem, vklopi | |
| Web an | Web on | Splet vkl. | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Gradiva: / Splet: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Ni spletnih zadetkov | |
| Websuche nicht verfügbar | Web search unavailable | Spletno iskanje ni na voljo | |
| Zugang (prüfen) | access (check) | dostop (preverjanje) | |
| Trotzdem speichern | Save anyway | Vseeno shrani | |
| Nicht gespeichert: … | Not saved: … | Ni shranjeno: … | |
| Tavily-Konto öffnen | Open Tavily account | Odpri račun Tavily | |
| Einstellungen der Websuche | Web search settings | Nastavitve spletnega iskanja | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Odpri nastavitve | |
| Im Internet suchen nach | Search the web for | Iskanje v spletu: | Suchfeld Datentabelle/Bericht |
| Quellen aus dem Internet | Sources from the web | Viri iz spleta | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | pridobljeno … | |
| Websuche nach „…“ | Web search for “…” | Spletno iskanje: „…“ | |
