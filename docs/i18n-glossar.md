# Glossar Deutsch → Englisch

Verbindliche Begriffe und Regeln für die Übersetzung der Oberfläche. Die deutschen Texte sind das Original (neutrale `.resx`), die englischen stehen in `*.en.resx`. Weitere Sprachen haben je ein eigenes Glossar nach demselben Muster unter [`docs/i18n-glossar/`](i18n-glossar/) (fr, es, it, pt = Portugal, nl, pl); unsichere Stellen der maschinellen Übersetzung sammelt eine Review-CSV (`docs/i18n-review-*.csv`, wie alle CSV-Dateien nicht im Repository). Sie beginnt als Kopie der englischen `.resx`; was (noch) fehlt, ergänzt der Build aus dem Englischen (CLAUDE.md „Englisch als Rückfall“).

## Grundregeln

| Thema | Deutsch | Englisch |
|---|---|---|
| Anrede | durchgehend „Sie“ | „you“, direkt und freundlich; „Bitte wählen Sie …“ wird zu „Select …“ (kein „please“ in jeder Meldung) |
| Groß-/Kleinschreibung | normale deutsche Rechtschreibung | *Sentence case* für Knöpfe, Menüs, Überschriften und Beschriftungen („Open file…“, „Test connection“); großgeschrieben nur Produktnamen und „StudyScope“ |
| Anführungszeichen | „…“ | “…” |
| Auslassung | „…“ (ein Zeichen) | „…“ (ein Zeichen) |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. | unverändert an derselben Stelle |
| Abkürzungen | z. B., ca., ggf., inkl. | e.g., approx., if needed, incl. |
| Zahlen, Datum, Uhrzeit | über die Kultur (`CurrentCulture`), nie im Text festgeschrieben | ebenso |
| Platzhalter | benannt im ICU-Format: `{count}`, `{name}` | dieselben Namen, Reihenfolge darf sich ändern |
| Einzahl/Mehrzahl | ICU-Plural nach CLDR: `{count, plural, one {# Folie} other {# Folien}}` | `{count, plural, one {# slide} other {# slides}}`; jede Sprache nennt ihre eigenen Kategorien (zero/one/two/few/many/other), `other` ist immer Pflicht |
| Apostroph und Klammern | `{`, `}` und `#` (im Plural) in Text mit Platzhaltern in `'…'` setzen, `''` ergibt ein Apostroph | ebenso; „Didn't“ in einem Text mit Platzhaltern als „Didn''t“ schreiben |
| KI erzeugt etwas | „erstellen“, „erzeugen“ | „generate“ („Generate flashcards“) |
| Benutzer legt etwas an | „anlegen“, „erstellen“ | „create“ („Create profile“) |
| Erneut durch die KI | „Neu erstellen“ | „Regenerate“ |

## Tasten

| Deutsch | Englisch |
|---|---|
| Strg | Ctrl |
| Umschalt | Shift |
| Alt | Alt |
| Leertaste | Space |
| Eingabetaste / Enter | Enter |
| Esc | Esc |
| Entf | Del |
| Pos1 / Ende | Home / End |
| Bild auf / Bild ab | Page Up / Page Down |
| Pfeil links/rechts | Left/Right arrow |
| Doppelklick | double-click |
| Mausrad | mouse wheel |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus |

## Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON.
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen („Sprecherin“, „Moderatorin“, „Experte“), Formatnamen in Prompts („Podcast-Gespräch“), Spaltenvorschläge der Vorlagen. Diese bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige (Spalte „Anzeige“ unten).

## Allgemeine Oberfläche

| Deutsch | Englisch | Hinweis |
|---|---|---|
| Einstellungen | Settings | |
| Profil | profile | |
| Profil / Thema | Profile / topic | Beschriftung der Profilauswahl |
| Themengebiet | subject area | |
| Neues Profil… | New profile… | |
| Datei öffnen… | Open file… | |
| Hilfe | Help | |
| Über StudyScope | About StudyScope | |
| StudyScope unterstützen | Support StudyScope | |
| Anwendung schließen | Exit | |
| Reiter | tab | |
| Zoom (der Oberfläche) | zoom | „Zoom der Oberfläche“ → „Interface zoom“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Knöpfe des Zooms |
| Standardgröße | default size | Zoom 100 % |
| » Mehr | » More | Überlaufmenü der Reiter |
| Seitenleiste | sidebar | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | |
| Dokumente filtern… (Feld der Seitenleiste) | Filter documents… | kürzt die Liste nach dem Dateinamen; in keiner Sprache „durchsuchen“, das klingt nach Suche im Inhalt |
| Statusleiste | status bar | |
| Menü | menu | |
| Fenster | window | |
| Vollbild | full screen | |
| Vortragsmodus | presentation mode | |
| Ansicht | view | |
| Abschnitt | section | |
| Darstellung | Appearance | |
| Farbschema | Color scheme | |
| Hell / Dunkel / System | Light / Dark / System | |
| Zurzeit: | Currently: | |
| Sprache | Language | |
| Oberfläche | interface | |

## Knöpfe und Aktionen

| Deutsch | Englisch |
|---|---|
| Speichern | Save |
| Abbrechen | Cancel |
| Schließen | Close |
| Übernehmen | Apply |
| Löschen | Delete |
| Umbenennen | Rename |
| Bearbeiten | Edit |
| Hinzufügen | Add |
| Exportieren / Export | Export |
| Drucken / PDF | Print / PDF |
| Kopieren | Copy |
| Senden | Send |
| Erneut versuchen | Try again |
| Weiter / Zurück | Next / Back |
| Fertig | Done |
| Alle an / Alle aus | Select all / Clear all |
| Aufklappen / Zuklappen | Expand / Collapse |
| Im Browser öffnen | Open in browser |
| Meldung schließen | Dismiss message |
| Technische Details | Technical details |

## Meldungen

| Deutsch | Englisch |
|---|---|
| Hinweis | Note |
| Tipp | Tip |
| Warnung | Warning |
| Fehler | Error |
| Fehler beim … | Could not … („Could not save the file: {0}“) |
| … wurde abgebrochen. | … was canceled. (amerikanische Schreibweise) |
| … erfolgreich gespeichert | … saved |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. |
| nicht verfügbar | not available |

## KI-Anbindung

| Deutsch | Englisch | Hinweis |
|---|---|---|
| KI | AI | |
| KI-Modell | AI model | |
| Chat-KI | chat AI | |
| Anbieter | provider | |
| Fake-KI (Testmodus) | Fake AI (test mode) | |
| Lokal | local | „Ollama (local)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | |
| API-Schlüssel | API key | |
| Endpunkt / Server-Adresse | endpoint / server URL | |
| Modelle suchen | Find models | lokale Dienste |
| Modelle online abrufen | Fetch models online | Cloud-Dienste |
| Speichern & Verbinden | Save & connect | |
| Verbindung testen | Test connection | |
| Zeitüberschreitung | timeout | |
| Kontingent | quota | |
| StudyScope denkt nach … | StudyScope is thinking… | |
| Antwortet … | Answering… | |

## Dokumente und Chat

| Deutsch | Englisch | Hinweis |
|---|---|---|
| Dokument(e) | document(s) | |
| aktivierte / angehakte Dokumente | selected documents | |
| fehlt (Datei nicht gefunden) | missing | |
| Unterlagen | materials | „anhand meiner Unterlagen“ → „based on my materials“ |
| Textstelle(n) | passage(s) | |
| Auszüge | excerpts | |
| Quelle / Quelldokumente | source / source documents | |
| Chat & Fragen | Chat & questions | Reitername |
| Gesprächsverlauf | conversation history | |
| Chat-Protokoll | chat log | |
| Sie / Assistent (KI) | You / Assistant (AI) | Rollenanzeige |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Bewertung |

## Lernen

| Deutsch | Englisch | Hinweis |
|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | |
| Karteikarte(n) | flashcard(s) | |
| Stapel | deck | |
| Lernstand | learning progress | |
| Vorderseite / Rückseite | front / back | |
| Umdrehen | Flip | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | |
| Mindmap | mind map | zwei Wörter, Reiter „Mind map“ |
| Ast / Hauptast | branch / main branch | |
| Knoten | node | |
| Thema / Unterthema | topic / subtopic | |
| Im Chat erklären lassen | Explain in chat | |
| Präsentation | presentation | |
| Folie(n) | slide(s) | |
| Titelfolie | title slide | |
| Stichpunkt(e) | bullet point(s) | |
| Sprechernotizen | speaker notes | |
| Quiz | quiz | |
| Frage / Antwort | question / answer | |
| Fragenpool | question pool | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | |
| Wahr / Falsch | True / False | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | |
| Falsche wiederholen | Retry incorrect | |
| Ergebnis / Verlauf | result / history | |

## Datentabelle und Bericht

| Deutsch | Englisch | Hinweis |
|---|---|---|
| Datentabelle | data table | Reiter „Data table“ |
| Zeile / Spalte | row / column | |
| Zelle | cell | |
| Kopfzeile | header row | |
| Sortieren / Filter | sort / filter | |
| Weitere Zeilen ergänzen | Add more rows | |
| Vorlage | template | |
| Zeitleiste | timeline | Vorlage |
| Bericht(e) | report(s) | |
| Studio-Inhalte einbetten | Embed studio content | |
| Zusammenfassung | summary | |
| Begriffe / Glossar | terms / glossary | |
| Merksatz | key takeaway | |
| Selbsttest | self-test | |
| Eigene Vorgabe | Custom instructions | Vorlage „Custom“ |
| Ihre Vorgabe | Your instructions | Eingabefeld |
| Quelle (Spalte) | source | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Kopfzeile der Reiter |
| Lernübersicht | Study guide | Berichtsvorlage |
| Zusammenfassung / Briefing | Summary / briefing | Berichtsvorlage |
| Eingebettet | Embedded | |
| Wiederholung (doppelte Zeile) | duplicate | |

## Audio und Video

| Deutsch | Englisch | Anzeige gespeicherter Werte |
|---|---|---|
| Audio-Zusammenfassung | audio summary | |
| Sprachausgabe | Text-to-speech | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | |
| Stimme / Stimmen | voice / voices | |
| Sprecher / Sprecherin | speaker / narrator | „Sprecherin“ wird als „Narrator“ angezeigt |
| Moderatorin / Experte | host / expert | Anzeige „Host“ / „Expert“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | nur Anzeige, Prompt bleibt deutsch |
| kurz / mittel / lang | short / medium / long | |
| Schwerpunkt | focus | |
| Skript | script | |
| Beitrag | episode | |
| Abschnitt (Skript) | segment | |
| Audiodatei | audio file | |
| Tonspur | audio track | |
| Wiedergabe / Abspielen | playback / play | |
| Tempo | speed | |
| Erklärvideo | explainer video | |
| Videoübersicht | video overview | |
| Szene(n) | scene(s) | |
| Sprechtext(e) | narration | |
| vertont | narrated | |
| zusammensetzen (Audio) | combine | |
| veraltet | outdated | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | |
| Einführungspreis | introductory price | |
| Sprachausgabe (Option) | text-to-speech option | „The selected text-to-speech option …“ |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Menüpfade wie im Windows der jeweiligen Sprache |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | |
| „Sprachausgabe“ bzw. „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | |
| Kontingent | quota | Gemini |
| kostenlose Stufe | free tier | Gemini |
| Zeitüberschreitung | timeout | |
| Audiodatei erzeugen | Generate audio file | |
| Audio zusammensetzen | Combine audio | |
| Vollbild | full screen | |
| pausiert | paused | |

## Installationsprogramm

| Deutsch | Englisch | Hinweis |
|---|---|---|
| Setup / Assistent | setup / wizard | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | |
| Standardordner | default folder | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | |
| Eintrag im Anwendungsmenü | application menu entry | Linux |
| Benutzerdaten | user data | Profile und Einstellungen |
| Neuinstallation / Update | new installation / update | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Knöpfe |
| Fertig stellen | Finish | letzter Schritt |
| Fertig (Schritt) | Done | Schrittanzeige |
| StudyScope deinstallieren | Uninstall StudyScope | Aktion im Linux-Menü, Fenstertitel |
| Endgültig löschen | Delete permanently | Sicherheitsabfrage |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Menüpfad wie im Windows der jeweiligen Sprache |
| Entwickler-Build | developer build | |
| „… %“ (mit Leerzeichen) | „…%“ (ohne) | Fortschritt `Progress_Percent` |

`install.sh` hat keine `.resx`: Beide Fassungen stehen im Skript (`msg "<Deutsch>" "<English>"`); Befehle wie `sudo apt install …` bleiben unübersetzt.

## Exporte

| Deutsch | Englisch | Hinweis |
|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Bericht HTML |
| F: / A: | Q: / A: | Frage/Antwort in Text- und Markdown-Exporten |
| Lösung / Lösungen | Solution / Solutions | Selbsttest |
| Prüfen | Check | Knopf im Selbsttest der HTML-Datei |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Auswertung (wie Quiz) |
| (mehrere Antworten richtig) | (more than one answer is correct) | Fragetyp |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Mindmap im Bericht |
| Alle umdrehen | Flip all | Karteikarten im Bericht |
| Erstellt mit StudyScope | Created with StudyScope | Fußzeile |
| erstellt am … | created … | Kopfzeile, Datum im Format der Exportsprache |
| Quellen: … | Sources: … | |
| vertont mit … | narrated with … | Video-Skript |
| mit Ton / ohne Ton | with sound / without sound | wie „Without sound: …“ der Meldungen |
| Sprechtexte je Folie | Narration per slide | |
| Vorige / Nächste Folie | Previous / Next slide | HTML-Player |
| Leertaste / Pos1 / Ende | Space / Home / End | Tastenhinweis im Player |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | Auswahlbereich in PowerPoint |

## Websuche

| Deutsch | Englisch | Hinweis |
|---|---|---|
| Websuche | web search | Einstellungsabschnitt „🌐 Web search“, Menüeintrag „Web search“ |
| Suchdienst | search provider | Tavily, SearXNG |
| Kein Suchdienst | No search provider | Auswahl |
| Auch im Internet suchen | Also search the web | Häkchen in der Seitenleiste (ab 4-2) |
| Treffer (der Suche) | result(s) | „Treffer je Frage“ → “Results per question”; Plural über ICU |
| Web-Quelle | web source | Quellenliste unter der Antwort (ab 4-2) |
| Suchanfrage | search query | was ins Netz geht: nur die selbst eingegebene Frage |
| Instanz (SearXNG) | instance | „Adresse der SearXNG-Instanz“ → “Address of the SearXNG instance” |
| Metasuchmaschine | metasearch engine | |
| Kontingent / Monatskontingent | quota / monthly quota | Tavily HTTP 432 |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | Tavily HTTP 433 |
| Credit | credit | Abrechnungseinheit von Tavily, nicht übersetzen |
| Schlüssel holen | Get a key | „Schlüssel bei Tavily holen“ → “Get a key from Tavily” |
| Suchindizes Dritter | third-party search indexes | Datenschutzhinweis |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Hinweisdialog vor dem ersten Einschalten |
| Web an | Web on | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Hinweis im Chat |
| Websuche nicht verfügbar | Web search unavailable | Hinweis im Chat bei Fehler des Suchdienstes |
| Quellen: | Sources: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | „Zugang zu Tavily wird geprüft …“ → “Checking access to Tavily …” |
| Trotzdem speichern | Save anyway | nach nicht möglicher Prüfung |
| Nicht gespeichert: … | Not saved: … | Zugang abgelehnt |
| gespeichert, aber nicht geprüft | saved, but not checked | nach „Trotzdem speichern“ |
| Tavily-Konto öffnen | Open Tavily account | Link nach abgelehntem Schlüssel |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Verbrauch aus Tavily /usage (zählt neue Suchen verzögert); Mehrzahl über ICU |
| Einstellungen der Websuche | Web search settings | ⚙ in der Seitenleiste |
| ⚙ Einstellungen öffnen | ⚙ Open settings | Knopf am Hinweis „Websuche nicht verfügbar“ |
| Im Internet suchen nach | Search the web for | Suchfeld der Datentabelle (6-1) – der einzige Text, der ins Netz geht |
| Suchtext | search text | selbst eingegebener Text für die Websuche (nicht „query“) |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Häkchen bei „Weitere Zeilen ergänzen“ |
| Web: Titel | Web: title | Quellspalte der Datentabelle; „Web:“ in allen Sprachen gleich |
| Quellen aus dem Internet | Sources from the web | Abschnitt im Bericht (6-2) mit den zitierten Treffern |
| [W1] | [W1] | Quellmarke im Berichtstext; in allen Sprachen gleich |
| abgerufen am … | retrieved on … | Abrufdatum einer Web-Quelle |
| Websuche nach „…“ | Web search for “…” | Suchtext über der Quellenliste |
| … Quellen aus dem Internet zitiert | … web sources cited | Meldung nach dem Erstellen eines Berichts |
| … stützt sich auf das Internet | … is based on the web | Meldung nach dem Erstellen |

## Schlüssel in den `.resx`-Dateien

- Aufbau `Bereich_Element[_Variante]`, z. B. `Menu_OpenFile`, `Settings_Ai_Title`, `Chat_Send`, `Quiz_Result_Score`. Unterstriche statt Punkte, weil daraus Eigenschaften der Ressourcenklasse werden.
- Gemeinsame Wörter unter `Common_` (`Common_Save`, `Common_Cancel`, `Common_Close`), damit sie überall gleich lauten.
- Der Schlüssel beschreibt die Bedeutung, nicht den Wortlaut; ändert sich der deutsche Text, bleibt der Schlüssel.
- Kommentar in der `.resx` (Feld `comment`), wenn der Zusammenhang nicht aus dem Schlüssel hervorgeht, z. B. was `{count}` zählt.
