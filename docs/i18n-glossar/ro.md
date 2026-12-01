## Rumänisch (ro)

Verbindliche Begriffe für die rumänische Oberfläche. Grundlage: `docs/i18n-glossar.md` (Deutsch → Englisch). Fehlende Texte ergänzt der Build aus dem Englischen; übersetzt wird mit Blick auf Deutsch **und** Englisch.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend **höfliche 2. Person Plural** („Selectați…“, „Faceți clic…“, „documentele dvs.“). Begründung: Microsoft-Styleguide Rumänisch und Windows 11/Office ro sprechen Benutzer formell an; das vertrauliche „tu“ wirkt in Desktop-Software ungewohnt. Possessiv kurz als „dvs.“ (nicht „dumneavoastră“ ausgeschrieben, außer am Satzanfang). „Bitte wählen Sie …“ → „Selectați …“ (kein „vă rugăm“ in jeder Meldung). |
| Knöpfe und Befehle | **Substantivierter Infinitiv** wie Windows/Office ro: „Salvare“, „Anulare“, „Închidere“, „Ștergere“, „Redenumire“, „Generare cartonașe“, „Reîncercare“. Anweisungen in Meldungen im Imperativ Plural („Selectați cel puțin un document în stânga.“). |
| Groß-/Kleinschreibung | *Sentence case* für Knöpfe, Menüs, Reiter, Überschriften, Beschriftungen („Deschidere fișier…“, „Testare conexiune“). Groß nur am Satzanfang, Produktnamen, „StudyScope“. Sprachnamen, Monate, Wochentage klein („română“, „engleză“). |
| Anführungszeichen | „…” (unten 99, oben 99 – Norm der rumänischen Typografie und Microsoft-Styleguide ro); innen «…». Keine "…". |
| Sonderzeichen | ș ț mit Komma darunter (U+0219/U+021B, Ș Ț U+0218/U+021A), nie Cedille ş ţ. ă â î nach Rechtschreibnorm („România“, „înapoi“, „sunt“). |
| Leerzeichen vor Satzzeichen | Keines vor `: ; ! ?`. Prozent nach CLDR ro mit geschütztem Leerzeichen („50 %“). Zahlen/Datum über die Kultur (1.000,5 – wie Deutsch). |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt angehängt („Profil nou…“, „Se verifică…“). |
| Apostroph | Nur typografisch ’ (U+2019); im Rumänischen selten. Ein gerades ' vor { } # würde den Text als ICU-Literal verschlucken. |
| KI erzeugt / Benutzer legt an / erneut | „generare“ (Generare) / „creare“ (Creare profil) / „Regenerare“. |
| Mehrzahl (CLDR) | genau `one`, `few`, `other`. `one` = 1; `few` = 0, 2–19 und Zahlen, die auf 01–19 enden (101, 1.019); `other` = 20 und mehr mit „de“: „20 de diapozitive“. Beispiel: `{count, plural, one {# diapozitiv} few {# diapozitive} other {# de diapozitive}}`. Adjektive/Partizipien angleichen („1 document selectat“, „3 cartonașe adăugate“). |
| Abkürzungen | „de ex.“ (z. B.), „cca“ (ca.), „dacă e cazul“ (ggf.), „inclusiv“ (inkl.), „min“, „s“, „MB“, „kB“ (wie Explorer ro). Sparsam. |
| Tastennamen | Rumänische Tastaturen tragen englische Beschriftungen; Windows ro schreibt: Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, „bara de spațiu“ (kurz „Spațiu“), „săgeată stânga/dreapta“. Kombination mit „+“ und Leerzeichen: „Ctrl + B“. |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › unverändert an derselben Stelle. |
| Platzhalter | dieselben ICU-Namen, Reihenfolge darf sich ändern. |
| KI | „IA“ (inteligență artificială), feminin: „IA a generat…“. |
| Fremdwörter | Etablierte Anglizismen mit rumänischer Flexion per Bindestrich, wo nötig: „quiz“/„quizuri“/„quizul“, „chat“/„chatul“, „podcast“, „briefing“, „browser“, „credit“/„credite“. |

### Tasten

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | Windows ro |
| Alt | Alt | Alt | |
| Leertaste | Space | bara de spațiu | kurz im Player: „Spațiu“ |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | săgeată stânga/dreapta | |
| Doppelklick | double-click | dublu clic | „faceți dublu clic“ |
| Mausrad | mouse wheel | rotița mausului | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | |

### Allgemeine Oberfläche

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Setări | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / temă | Profilauswahl |
| Profil „Standard“ (Anzeige) | Default | Implicit | gespeichert bleibt „Standard“ |
| Themengebiet | subject area | domeniu | |
| Neues Profil… | New profile… | Profil nou… | |
| Datei öffnen… | Open file… | Deschidere fișier… | |
| Hilfe | Help | Ajutor | |
| Über StudyScope | About StudyScope | Despre StudyScope | |
| StudyScope unterstützen | Support StudyScope | Susțineți StudyScope | |
| Übersetzungsfehler melden | Report a translation error | Raportare eroare de traducere | |
| Anwendung schließen | Exit | Ieșire | |
| Reiter | tab | filă | |
| Zoom (der Oberfläche) | zoom | zoom | |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Mărire / Micșorare | |
| Standardgröße | default size | dimensiune implicită | |
| » Mehr | » More | » Mai mult | |
| Seitenleiste | sidebar | bară laterală | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Restrângere/extindere bară laterală | |
| Statusleiste | status bar | bară de stare | |
| Menü | menu | meniu | |
| Fenster | window | fereastră | |
| Vollbild | full screen | ecran complet | |
| Vortragsmodus | presentation mode | mod prezentare | |
| Ansicht | view | vizualizare | |
| Abschnitt | section | secțiune | |
| Darstellung | Appearance | Aspect | |
| Farbschema | Color scheme | Schemă de culori | |
| Hell / Dunkel / System | Light / Dark / System | Luminos / Întunecat / Sistem | wie Windows ro |
| Zurzeit: | Currently: | În prezent: | |
| Sprache | Language | Limbă | |
| Oberfläche | interface | interfață | |
| Sprache der KI-Ergebnisse (Ergebnissprache) | AI output language | Limba rezultatelor IA | „Ca interfața“, „Ca documentele“ |

### Knöpfe und Aktionen

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Salvare | |
| Abbrechen | Cancel | Anulare | |
| Schließen | Close | Închidere | |
| Übernehmen | Apply | Aplicare | |
| Löschen | Delete | Ștergere | |
| Umbenennen | Rename | Redenumire | |
| Bearbeiten | Edit | Editare | |
| Hinzufügen | Add | Adăugare | |
| Exportieren / Export | Export | Export | |
| Drucken / PDF | Print / PDF | Imprimare / PDF | |
| Kopieren | Copy | Copiere | |
| Senden | Send | Trimitere | |
| Erneut versuchen | Try again | Reîncercare | |
| Weiter / Zurück | Next / Back | Înainte / Înapoi | |
| Fertig | Done | Gata | |
| Alle an / Alle aus | Select all / Clear all | Toate / Niciunul | kurz (Lehre aus Welle 1) |
| Aufklappen / Zuklappen | Expand / Collapse | Extindere / Restrângere | |
| Im Browser öffnen | Open in browser | Deschidere în browser | |
| Meldung schließen | Dismiss message | Închidere mesaj | |
| Technische Details | Technical details | Detalii tehnice | |

### Meldungen

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Notă | |
| Tipp | Tip | Sfat | |
| Warnung | Warning | Avertisment | |
| Fehler | Error | Eroare | |
| Fehler beim … | Could not … | Nu s-a putut … | „Nu s-a putut salva fișierul: {0}“ |
| … wurde abgebrochen. | … was canceled. | … a fost anulat/anulată. | Genus angleichen |
| … erfolgreich gespeichert | … saved | … salvat/salvată | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Selectați cel puțin un document în stânga. | |
| nicht verfügbar | not available | indisponibil | |

### KI-Anbindung

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| KI | AI | IA | feminin |
| KI-Modell | AI model | model IA | |
| Chat-KI | chat AI | IA de chat | |
| Anbieter | provider | furnizor | |
| Fake-KI (Testmodus) | Fake AI (test mode) | IA simulată (mod de testare) | |
| Lokal | local | local | „Ollama (local)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Personalizat (compatibil OpenAI) | |
| API-Schlüssel | API key | cheie API | |
| Endpunkt / Server-Adresse | endpoint / server URL | endpoint / URL server | |
| Modelle suchen | Find models | Căutare modele | |
| Modelle online abrufen | Fetch models online | Preluare modele online | |
| Speichern & Verbinden | Save & connect | Salvare și conectare | |
| Verbindung testen | Test connection | Testare conexiune | |
| Zeitüberschreitung | timeout | timp expirat | „Timpul de așteptare a expirat“ |
| Kontingent | quota | cotă | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope se gândește… | |
| Antwortet … | Answering… | Se răspunde… | |
| Schlüsselbund | keyring | inel de chei | wie GNOME ro |
| Entsperren / gesperrt | unlock / locked | deblocare / blocat | |

### Dokumente und Chat

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | document/documente | |
| aktivierte / angehakte Dokumente | selected documents | documente selectate | |
| fehlt (Datei nicht gefunden) | missing | lipsă | |
| Unterlagen | materials | materiale | „materialele dvs.“ |
| Textstelle(n) | passage(s) | pasaj/pasaje | durchgehend „pasaj“ |
| Auszüge | excerpts | extrase | |
| Quelle / Quelldokumente | source / source documents | sursă / documente sursă | |
| Chat & Fragen | Chat & questions | Chat și întrebări | Reitername |
| Gesprächsverlauf | conversation history | istoricul conversației | |
| Chat-Protokoll | chat log | jurnal de chat | |
| Sie / Assistent (KI) | You / Assistant (AI) | Dvs. / Asistent (IA) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Util / Inutil | |

### Lernen

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Cartonașe | Reiter |
| Karteikarte(n) | flashcard(s) | cartonaș/cartonașe | |
| Stapel | deck | pachet | |
| Lernstand | learning progress | progres la învățare | |
| Vorderseite / Rückseite | front / back | față / verso | |
| Umdrehen | Flip | Întoarcere | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Știam / Nu știam | |
| Mindmap | mind map | hartă mentală | Reiter „Hartă mentală“ |
| Ast / Hauptast | branch / main branch | ramură / ramură principală | |
| Knoten | node | nod | |
| Thema / Unterthema | topic / subtopic | temă / subtemă | |
| Im Chat erklären lassen | Explain in chat | Explicare în chat | |
| Präsentation | presentation | prezentare | |
| Folie(n) | slide(s) | diapozitiv/diapozitive | wie PowerPoint ro |
| Titelfolie | title slide | diapozitiv de titlu | |
| Stichpunkt(e) | bullet point(s) | marcator/marcatori | |
| Sprechernotizen | speaker notes | note pentru vorbitor | |
| Quiz | quiz | quiz (pl. quizuri) | |
| Frage / Antwort | question / answer | întrebare / răspuns | |
| Fragenpool | question pool | bancă de întrebări | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | alegere unică / alegere multiplă | |
| Wahr / Falsch | True / False | Adevărat / Fals | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Corect / Greșit | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | mod exersare / mod examen | |
| Falsche wiederholen | Retry incorrect | Repetare greșite | |
| Ergebnis / Verlauf | result / history | rezultat / istoric | |

### Datentabelle und Bericht

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | tabel de date | Reiter „Tabel de date“ |
| Zeile / Spalte | row / column | rând / coloană | |
| Zelle | cell | celulă | |
| Kopfzeile | header row | rând de antet | |
| Sortieren / Filter | sort / filter | sortare / filtru | |
| Weitere Zeilen ergänzen | Add more rows | Adăugare rânduri | |
| Vorlage | template | șablon | |
| Zeitleiste | timeline | cronologie | wie Office ro |
| Bericht(e) | report(s) | raport/rapoarte | |
| Studio-Inhalte einbetten | Embed studio content | Încorporare conținut de studiu | |
| Zusammenfassung | summary | rezumat | |
| Begriffe / Glossar | terms / glossary | termeni / glosar | |
| Merksatz | key takeaway | idee de reținut | |
| Selbsttest | self-test | autoevaluare | |
| Eigene Vorgabe | Custom instructions | Instrucțiuni personalizate | |
| Ihre Vorgabe | Your instructions | Instrucțiunile dvs. | |
| Quelle (Spalte) | source | Sursă | gespeichert bleibt „Quelle“ |
| Grundlage: … | Based on: … | Pe baza: … | |
| Lernübersicht | Study guide | Ghid de studiu | |
| Zusammenfassung / Briefing | Summary / briefing | Rezumat / briefing | |
| Eingebettet | Embedded | Încorporat | |
| Wiederholung (doppelte Zeile) | duplicate | duplicat | |

### Audio und Video

| Deutsch | Englisch | Rumänisch | Hinweis / Anzeige gespeicherter Werte |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | rezumat audio | |
| Sprachausgabe | Text-to-speech | Sinteză vocală | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | voce de sistem | |
| Offline-Stimme | Offline voice | Voce offline | „💻 Voce offline (Piper)“ |
| Stimme / Stimmen | voice / voices | voce / voci | |
| Sprecher / Sprecherin | speaker / narrator | vorbitor / naratoare | „Sprecherin“ → Anzeige „Naratoare“ |
| Moderatorin / Experte | host / expert | prezentatoare / expert | Anzeige „Prezentatoare“ / „Expert“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Rezumat / Conversație podcast / Briefing scurt | nur Anzeige |
| kurz / mittel / lang | short / medium / long | scurtă / medie / lungă | bezogen auf „durată“ (fem.) |
| Schwerpunkt | focus | accent | |
| Skript | script | script | |
| Beitrag | episode | episod | |
| Abschnitt (Skript) | segment | segment | |
| Audiodatei | audio file | fișier audio | |
| Tonspur | audio track | pistă audio | |
| Wiedergabe / Abspielen | playback / play | redare / Redare | |
| Tempo | speed | viteză | |
| Erklärvideo | explainer video | video explicativ | |
| Videoübersicht | video overview | video de ansamblu | |
| Szene(n) | scene(s) | scenă/scene | |
| Sprechtext(e) | narration | text narat | |
| vertont | narrated | narat | |
| zusammensetzen (Audio) | combine | combinare | Knopf „Combinare audio“ |
| veraltet | outdated | neactualizat | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | estimare / durată / cost | |
| Einführungspreis | introductory price | preț introductiv | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Setări › Oră și limbă › Limbă și regiune › Opțiuni de limbă | bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Oră și limbă › Vorbire › Gestionare voci › Adăugare voci | bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | „Text în vorbire” | bitte prüfen |
| Kontingent | quota | cotă | Gemini |
| kostenlose Stufe | free tier | nivel gratuit | Gemini |
| Audiodatei erzeugen | Generate audio file | Generare fișier audio | |
| Audio zusammensetzen | Combine audio | Combinare audio | |
| pausiert | paused | în pauză | |

### Installationsprogramm

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | instalare / expert | „StudyScope Setup“ bleibt Name |
| Installationsordner / Zielordner | installation folder / destination folder | folder de instalare / folder de destinație | |
| Standardordner | default folder | folder implicit | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | comandă rapidă în meniul Start / pe desktop | |
| Eintrag im Anwendungsmenü | application menu entry | intrare în meniul de aplicații | Linux |
| Benutzerdaten | user data | date de utilizator | |
| Neuinstallation / Update | new installation / update | instalare nouă / actualizare | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Instalare / Actualizare / Dezinstalare | |
| Fertig stellen | Finish | Terminare | |
| Fertig (Schritt) | Done | Finalizat | Schrittanzeige |
| StudyScope deinstallieren | Uninstall StudyScope | Dezinstalare StudyScope | |
| Endgültig löschen | Delete permanently | Ștergere definitivă | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Setări → Aplicații → Aplicații instalate | bitte prüfen |
| Entwickler-Build | developer build | versiune de dezvoltare | |
| „… %“ | „…%“ | „… %“ (geschütztes Leerzeichen) | `Progress_Percent`, CLDR ro |

### Exporte

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Cuprins | |
| F: / A: | Q: / A: | Î: / R: | Întrebare / Răspuns |
| Lösung / Lösungen | Solution / Solutions | Soluție / Soluții | |
| Prüfen | Check | Verificare | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Corect! / Greșit. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (mai multe răspunsuri corecte) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Extindere toate / Restrângere toate | |
| Alle umdrehen | Flip all | Întoarcere toate | |
| Erstellt mit StudyScope | Created with StudyScope | Creat cu StudyScope | |
| erstellt am … | created … | creat la … | |
| Quellen: … | Sources: … | Surse: … | |
| vertont mit … | narrated with … | narat cu … | |
| mit Ton / ohne Ton | with sound / without sound | cu sunet / fără sunet | |
| Sprechtexte je Folie | Narration per slide | Text narat pe diapozitiv | |
| Vorige / Nächste Folie | Previous / Next slide | Diapozitivul anterior / următor | |
| Leertaste / Pos1 / Ende | Space / Home / End | Spațiu / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | „StudyScope Întrebare” | Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | „Titlu”, „Subsol”, „Număr diapozitiv” | PowerPoint |

### Websuche

| Deutsch | Englisch | Rumänisch | Hinweis |
|---|---|---|---|
| Websuche | web search | căutare web | „🌐 Căutare web“ |
| Suchdienst | search provider | serviciu de căutare | |
| Kein Suchdienst | No search provider | Niciun serviciu de căutare | |
| Auch im Internet suchen | Also search the web | Căutare și pe internet | |
| Treffer (der Suche) | result(s) | rezultat/rezultate | |
| Web-Quelle | web source | sursă web | |
| Suchanfrage | search query | interogare | |
| Instanz (SearXNG) | instance | instanță | |
| Metasuchmaschine | metasearch engine | metamotor de căutare | |
| Kontingent / Monatskontingent | quota / monthly quota | cotă / cotă lunară | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | limită de cheltuieli pay-as-you-go | |
| Credit | credit | credit (pl. credite) | |
| Schlüssel holen | Get a key | Obținere cheie | „Obținere cheie de la Tavily“ |
| Suchindizes Dritter | third-party search indexes | indexuri de căutare terțe | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Activați căutarea web? / Am înțeles, activare | |
| Web an | Web on | Web activ | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Materiale: / Web: | |
| Keine Web-Treffer | No web results | Niciun rezultat web | |
| Websuche nicht verfügbar | Web search unavailable | Căutare web indisponibilă | |
| Quellen: | Sources: | Surse: | |
| Zugang (prüfen) | access (check) | acces (verificare) | „Se verifică accesul la Tavily…“ |
| Trotzdem speichern | Save anyway | Salvare oricum | |
| Nicht gespeichert: … | Not saved: … | Nesalvat: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | salvat, dar neverificat | |
| Tavily-Konto öffnen | Open Tavily account | Deschidere cont Tavily | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Consumat luna aceasta, conform Tavily: 3 din 1.000 de credite | ICU-Plural |
| Einstellungen der Websuche | Web search settings | Setări căutare web | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Deschidere setări | |
| Im Internet suchen nach | Search the web for | Căutare pe internet după | Suchfeld Datentabelle |
| Suchtext | search text | text de căutare | |
| Web: Titel | Web: title | Web: titlu | „Web:“ bleibt |
| Quellen aus dem Internet | Sources from the web | Surse de pe internet | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | accesat la … | |
| Websuche nach „…“ | Web search for “…” | Căutare web după „…” | |

### Bleibt unübersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, GNOME Keyring, KWallet, Word, Excel, PowerPoint.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON.
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen, Profilname „Standard“, Spaltenname „Quelle“ – nur die Anzeige wird übersetzt.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“.
