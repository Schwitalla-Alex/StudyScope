## Polnisch (pl)

Verbindliche Begriffe und Regeln für die polnische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus der englischen Fassung, der deutsche Text klärt die Bedeutung.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Direkte Anrede in der 2. Person Singular („ty“) wie im Microsoft-Styleguide für Polnisch und in Windows 11/Office („Wybierz plik“, „Twoje konto“). Kein „Pan/Pani“ (wirkt in Software steif und verdoppelt jede Form nach Geschlecht). Pronomen nur wo nötig, mitten im Satz klein („twoje materiały“), am Satzanfang groß. Wo es geht, unpersönlich formulieren („Zapisano plik.“, „Nie można otworzyć pliku.“) – das ist in polnischer Software üblich und vermeidet Geschlechtsformen. |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer („zapisałeś/zapisałaś“). Stattdessen unpersönliche Formen auf -no/-to („zapisano“, „anulowano“, „usunięto“, „wstrzymano“) oder Präsens/Imperativ. Adjektive nach Möglichkeit auf das Substantiv beziehen, nicht auf die Person. |
| Fälle (Deklination) | Polnisch dekliniert Substantive. Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) nicht in eine Satzstelle setzen, die einen anderen Fall als den Nominativ verlangt; stattdessen Doppelpunkt oder Apposition: „Plik: {name}“, „Usunąć profil „{name}”?“ (Name in Anführungszeichen bleibt unverändert), „w aplikacji StudyScope“ statt „w StudyScope'ie“. Produktnamen werden nicht dekliniert. |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung (*sentence case*) für Knöpfe, Menüs, Überschriften, Reiter und Beschriftungen („Otwórz plik…“, „Testuj połączenie“). Großgeschrieben nur Satzanfang, Eigennamen, Produktnamen und „StudyScope“. „internet“ klein (Regel der Rada Języka Polskiego seit 2019 für den allgemeinen Gebrauch). Wochentage und Monate klein. |
| Knöpfe und Menübefehle | Imperativ 2. Person Singular, wie in Windows/Office: „Zapisz“, „Anuluj“, „Usuń“, „Otwórz plik…“, „Generuj fiszki“. Kein Infinitiv („Zapisać“) auf Knöpfen. Überschriften und Abschnittsnamen als Substantiv („Ustawienia“, „Wygląd“, „Eksport“), Vorgänge in Statusanzeigen als Verbalsubstantiv („Zapisywanie…“, „Generowanie odpowiedzi…“). Fragen in Dialogtiteln mit Infinitiv: „Usunąć profil?“, „Włączyć wyszukiwanie w sieci?“. |
| Anführungszeichen | „…” (U+201E unten, U+201D oben rechts). Verschachtelt: «…» bzw. »…«. Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?` und nicht innerhalb der Anführungszeichen. Halbgeviertstrich mit Leerzeichen als Gedankenstrich („StudyScope – informacje“). Zahl und Einheit mit geschütztem Leerzeichen („5 MB“, „3 s“). Prozent ohne Leerzeichen („50%“, wie CLDR pl), Zahlen aber nur über die Kultur formatieren. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort ohne Leerzeichen („Otwórz plik…“, „Zapisywanie…“). |
| Zahlen | Über die Kultur pl-PL: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen, vierstellige Zahlen ohne Trenner („1000“, aber „10 000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR pl) | Kategorien `one`/`few`/`many`/`other`, alle vier angeben. `one` = genau 1 („1 slajd“; als `=1` bzw. `one` – bei Polnisch gilt `one` nur für 1). `few` = Endziffer 2–4 außer 12–14 („2 slajdy“, „23 slajdy“). `many` = 0, 5–21, 25–31 … sowie 12–14 („0 slajdów“, „5 slajdów“, „12 slajdów“). `other` = Brüche („1,5 slajdu“, Genitiv Singular) – kommt bei Zählern praktisch nie vor, ist aber Pflicht. Beispiel: `{count, plural, one {# slajd} few {# slajdy} many {# slajdów} other {# slajdu}}`. Auch Verben und Adjektive richten sich nach der Zahl („Dodano 1 fiszkę“, „Dodano 3 fiszki“, „Dodano 5 fiszek“) – die ganze Phrase in jede Kategorie schreiben. |
| Abkürzungen | z. B. → „np.“, ca. → „ok.“, ggf. → „w razie potrzeby“, inkl. → „w tym“ bzw. „wraz z“, usw. → „itd.“/„itp.“, d. h. → „tzn.“, max./min. → „maks.“/„min.“. Lieber ausschreiben, wo Platz ist. |
| Tastennamen | Wie im polnischen Windows (Microsoft-Terminologie): Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, Tab bleiben englisch; „Spacja“ für die Leertaste; Pfeiltasten „Strzałka w lewo/w prawo/w górę/w dół“. Tastenkombinationen ohne Leerzeichen „Ctrl+B“ (wie im Original mit „+“; mit Leerzeichen nur, wenn der Ausgangstext sie hat). |
| KI erzeugt etwas | „generuj“/„wygeneruj“ („Generuj fiszki“, Status „Generowanie…“) |
| Benutzer legt etwas an | „utwórz“ („Utwórz profil“) |
| Erneut durch die KI | „Generuj ponownie“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Immer das typografische ’ (U+2019), nie das gerade ' – auch nicht verdoppelt; ein gerades ' vor { } # | würde den Text als ICU-Literal verschlucken (Prüfung im Übersetzungswerkzeug). |

### Tasten

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Spacja | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „klawisz Delete“ |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | Strzałka w lewo/w prawo | |
| Doppelklick | double-click | dwukrotne kliknięcie | Anweisung: „Kliknij dwukrotnie“ |
| Mausrad | mouse wheel | kółko myszy | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Nicht deklinieren; bei Bedarf mit Gattungswort: „w aplikacji StudyScope“, „w programie Word“, „usługa Tavily“.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („plik PDF“, „eksport do PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „Credit“ von Tavily.

### Allgemeine Oberfläche

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Ustawienia | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / temat | Beschriftung der Profilauswahl |
| Themengebiet | subject area | dziedzina | |
| Neues Profil… | New profile… | Nowy profil… | |
| Datei öffnen… | Open file… | Otwórz plik… | |
| Hilfe | Help | Pomoc | |
| Über StudyScope | About StudyScope | Informacje o StudyScope | wie „Informacje o programie …“ bei Microsoft |
| StudyScope unterstützen | Support StudyScope | Wesprzyj StudyScope | |
| Anwendung schließen | Exit | Zakończ | |
| Reiter | tab | karta | |
| Zoom (der Oberfläche) | zoom | powiększenie | „Zoom der Oberfläche“ → „Powiększenie interfejsu“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Powiększ / Pomniejsz | |
| Standardgröße | default size | rozmiar domyślny | Knopf „Rozmiar domyślny“ |
| » Mehr | » More | » Więcej | Überlaufmenü der Reiter |
| Seitenleiste | sidebar | pasek boczny | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Zwiń/rozwiń pasek boczny | |
| Statusleiste | status bar | pasek stanu | |
| Menü | menu | menu | unveränderlich |
| Fenster | window | okno | |
| Vollbild | full screen | pełny ekran | |
| Vortragsmodus | presentation mode | tryb prezentacji | |
| Ansicht | view | widok | |
| Abschnitt | section | sekcja | |
| Darstellung | Appearance | Wygląd | |
| Farbschema | Color scheme | Motyw kolorów | |
| Hell / Dunkel / System | Light / Dark / System | Jasny / Ciemny / Systemowy | bezogen auf „motyw“ (maskulin); „Wie System“ → „Jak w systemie“ |
| Zurzeit: | Currently: | Obecnie: | |
| Sprache | Language | Język | |
| Oberfläche | interface | interfejs | |
| Profil „Standard“ (Anzeige) | Default | Domyślny | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse (Ergebnissprache) | AI output language | Język wyników AI | „Wie Oberfläche“ → „Jak interfejs“, „Wie Unterlagen“ → „Jak materiały“ |
| Übersetzungsfehler melden | Report a translation error | Zgłoś błąd tłumaczenia | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Zapisz | |
| Abbrechen | Cancel | Anuluj | |
| Schließen | Close | Zamknij | |
| Übernehmen | Apply | Zastosuj | |
| Löschen | Delete | Usuń | |
| Umbenennen | Rename | Zmień nazwę | |
| Bearbeiten | Edit | Edytuj | |
| Hinzufügen | Add | Dodaj | |
| Exportieren / Export | Export | Eksportuj / Eksport | Knopf / Abschnitt |
| Drucken / PDF | Print / PDF | Drukuj / PDF | |
| Kopieren | Copy | Kopiuj | |
| Senden | Send | Wyślij | |
| Erneut versuchen | Try again | Spróbuj ponownie | |
| Weiter / Zurück | Next / Back | Dalej / Wstecz | |
| Fertig | Done | Gotowe | |
| Alle an / Alle aus | Select all / Clear all | Zaznacz wszystkie / Odznacz wszystkie | |
| Aufklappen / Zuklappen | Expand / Collapse | Rozwiń / Zwiń | |
| Im Browser öffnen | Open in browser | Otwórz w przeglądarce | |
| Meldung schließen | Dismiss message | Zamknij komunikat | |
| Technische Details | Technical details | Szczegóły techniczne | |

### Meldungen

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Uwaga | |
| Tipp | Tip | Porada | |
| Warnung | Warning | Ostrzeżenie | |
| Fehler | Error | Błąd | |
| Fehler beim … | Could not … | Nie można … / Nie udało się … | „Nie można zapisać pliku: {0}“ |
| … wurde abgebrochen. | … was canceled. | Anulowano … | unpersönlich, geschlechtsneutral |
| … erfolgreich gespeichert | … saved | Zapisano … | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Zaznacz po lewej co najmniej jeden dokument. | |
| nicht verfügbar | not available | niedostępne | Form nach Bezugswort anpassen (niedostępny/-a/-e) oder „brak dostępu“ |

### KI-Anbindung

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | in polnischer Software (Microsoft, Google) inzwischen üblich, kürzer als „SI“; unveränderlich („model AI“, „funkcje AI“) |
| KI-Modell | AI model | model AI | |
| Chat-KI | chat AI | AI czatu | |
| Anbieter | provider | dostawca | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Symulowana AI (tryb testowy) | |
| Lokal | local | lokalnie | „Ollama (lokalnie)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Niestandardowy (zgodny z OpenAI) | |
| API-Schlüssel | API key | klucz API | |
| Endpunkt / Server-Adresse | endpoint / server URL | punkt końcowy / adres serwera | |
| Modelle suchen | Find models | Znajdź modele | lokale Dienste |
| Modelle online abrufen | Fetch models online | Pobierz modele online | Cloud-Dienste |
| Speichern & Verbinden | Save & connect | Zapisz i połącz | |
| Verbindung testen | Test connection | Testuj połączenie | |
| Zeitüberschreitung | timeout | przekroczenie limitu czasu | |
| Kontingent | quota | limit | wie in der polnischen Google-Konsole |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope myśli… | |
| Antwortet … | Answering… | Generowanie odpowiedzi… | |
| Schlüsselbund (Linux) | keyring | zbiór kluczy | wie im polnischen GNOME („Odblokuj zbiór kluczy“) – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokument / dokumenty | Plural: dokument / dokumenty / dokumentów |
| aktivierte / angehakte Dokumente | selected documents | zaznaczone dokumenty | |
| fehlt (Datei nicht gefunden) | missing | brak pliku | |
| Unterlagen | materials | materiały | „anhand meiner Unterlagen“ → „na podstawie moich materiałów“ |
| Textstelle(n) | passage(s) | fragment / fragmenty | Plural: fragment / fragmenty / fragmentów |
| Auszüge | excerpts | fragmenty | im Polnischen gleiches Wort wie Textstelle; Bedeutung ist identisch |
| Quelle / Quelldokumente | source / source documents | źródło / dokumenty źródłowe | |
| Chat & Fragen | Chat & questions | Czat i pytania | Reitername |
| Gesprächsverlauf | conversation history | historia rozmowy | |
| Chat-Protokoll | chat log | zapis czatu | |
| Sie / Assistent (KI) | You / Assistant (AI) | Ty / Asystent (AI) | Rollenanzeige |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Pomocne / Niepomocne | Bewertung |

### Lernen

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Fiszki | gängiger Begriff in polnischer Lernsoftware |
| Karteikarte(n) | flashcard(s) | fiszka / fiszki | Plural: fiszka / fiszki / fiszek |
| Stapel | deck | zestaw | „zestaw fiszek“ |
| Lernstand | learning progress | postęp nauki | |
| Vorderseite / Rückseite | front / back | przód / tył | |
| Umdrehen | Flip | Odwróć | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Wiem / Nie wiem | Präsens statt Vergangenheit (wäre geschlechtsabhängig) |
| Mindmap | mind map | mapa myśli | Reiter „Mapa myśli“ |
| Ast / Hauptast | branch / main branch | gałąź / gałąź główna | |
| Knoten | node | węzeł | |
| Thema / Unterthema | topic / subtopic | temat / podtemat | |
| Im Chat erklären lassen | Explain in chat | Wyjaśnij na czacie | |
| Präsentation | presentation | prezentacja | |
| Folie(n) | slide(s) | slajd / slajdy | Plural: slajd / slajdy / slajdów |
| Titelfolie | title slide | slajd tytułowy | |
| Stichpunkt(e) | bullet point(s) | punkt / punkty | |
| Sprechernotizen | speaker notes | notatki prelegenta | wie PowerPoint |
| Quiz | quiz | quiz | Plural: quiz / quizy / quizów |
| Frage / Antwort | question / answer | pytanie / odpowiedź | |
| Fragenpool | question pool | pula pytań | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | jednokrotny wybór / wielokrotny wybór | |
| Wahr / Falsch | True / False | Prawda / Fałsz | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Dobrze / Źle | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | tryb nauki / tryb egzaminu | |
| Falsche wiederholen | Retry incorrect | Powtórz błędne | |
| Ergebnis / Verlauf | result / history | wynik / historia | |

### Datentabelle und Bericht

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | tabela danych | Reiter „Tabela danych“ |
| Zeile / Spalte | row / column | wiersz / kolumna | |
| Zelle | cell | komórka | |
| Kopfzeile | header row | wiersz nagłówka | |
| Sortieren / Filter | sort / filter | sortuj / filtr | |
| Weitere Zeilen ergänzen | Add more rows | Dodaj więcej wierszy | |
| Vorlage | template | szablon | |
| Zeitleiste | timeline | oś czasu | Vorlage |
| Bericht(e) | report(s) | raport / raporty | |
| Studio-Inhalte einbetten | Embed studio content | Osadź zawartość studia | |
| Zusammenfassung | summary | podsumowanie | |
| Begriffe / Glossar | terms / glossary | pojęcia / słowniczek | |
| Merksatz | key takeaway | do zapamiętania | Überschrift „Do zapamiętania“ |
| Selbsttest | self-test | sprawdź się | Überschrift „Sprawdź się“, wie in polnischen Lehrbüchern |
| Eigene Vorgabe | Custom instructions | Własne instrukcje | Vorlage |
| Ihre Vorgabe | Your instructions | Twoje instrukcje | Eingabefeld |
| Quelle (Spalte) | source | Źródło | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Na podstawie: … | |
| Lernübersicht | Study guide | Przewodnik do nauki | Berichtsvorlage |
| Zusammenfassung / Briefing | Summary / briefing | Podsumowanie / skrót | Berichtsvorlage |
| Eingebettet | Embedded | Osadzone | |
| Wiederholung (doppelte Zeile) | duplicate | duplikat | |

### Audio und Video

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | podsumowanie audio | |
| Sprachausgabe | Text-to-speech | Synteza mowy | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | głos systemowy | |
| Offline-Stimme | offline voice | głos offline | „Skonfiguruj głos offline“, „Zarządzaj głosem offline“ |
| Stimme / Stimmen | voice / voices | głos / głosy | |
| Sprecher / Sprecherin | speaker / narrator | mówca / lektorka | „Sprecherin“ wird als „Lektorka“ angezeigt |
| Moderatorin / Experte | host / expert | prowadząca / ekspert | Anzeige „Prowadząca“ / „Ekspert“ (Geschlecht wie im Original) |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Podsumowanie / Rozmowa podcastowa / Krótkie omówienie | nur Anzeige |
| kurz / mittel / lang | short / medium / long | krótka / średnia / długa | bezogen auf „długość“ (feminin) |
| Schwerpunkt | focus | główny temat | |
| Skript | script | scenariusz | „skrypt“ meint im Polnischen eher Vorlesungsskript |
| Beitrag | episode | odcinek | |
| Abschnitt (Skript) | segment | segment | |
| Audiodatei | audio file | plik audio | |
| Tonspur | audio track | ścieżka dźwiękowa | |
| Wiedergabe / Abspielen | playback / play | odtwarzanie / odtwórz | |
| Tempo | speed | tempo | |
| Erklärvideo | explainer video | film objaśniający | |
| Videoübersicht | video overview | przegląd wideo | |
| Szene(n) | scene(s) | scena / sceny | Plural: scena / sceny / scen |
| Sprechtext(e) | narration | tekst lektora | |
| vertont | narrated | z lektorem | |
| zusammensetzen (Audio) | combine | połącz | |
| veraltet | outdated | nieaktualny | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | szacunek / czas trwania / koszt | |
| Einführungspreis | introductory price | cena promocyjna | |
| Sprachausgabe (Option) | text-to-speech option | opcja syntezy mowy | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Ustawienia › Czas i język › Język i region › Opcje języka | Windows 11 pl – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Czas i język › Mowa › Zarządzaj głosami › Dodaj głosy | bitte prüfen |
| „Sprachausgabe“ bzw. „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | „Zamiana tekstu na mowę” | Name der Sprachfunktion in Windows pl – bitte prüfen |
| Kontingent | quota | limit | Gemini |
| kostenlose Stufe | free tier | poziom bezpłatny | Gemini |
| Zeitüberschreitung | timeout | przekroczenie limitu czasu | |
| Audiodatei erzeugen | Generate audio file | Generuj plik audio | |
| Audio zusammensetzen | Combine audio | Połącz audio | |
| Vollbild | full screen | pełny ekran | |
| pausiert | paused | wstrzymano | |

### Installationsprogramm

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | instalator / kreator | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | folder instalacji / folder docelowy | |
| Standardordner | default folder | folder domyślny | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | skrót w menu Start / skrót na pulpicie | |
| Eintrag im Anwendungsmenü | application menu entry | pozycja w menu aplikacji | Linux |
| Benutzerdaten | user data | dane użytkownika | Profile und Einstellungen |
| Neuinstallation / Update | new installation / update | nowa instalacja / aktualizacja | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Zainstaluj / Zaktualizuj / Odinstaluj | Knöpfe |
| Fertig stellen | Finish | Zakończ | letzter Schritt |
| Fertig (Schritt) | Done | Gotowe | Schrittanzeige |
| StudyScope deinstallieren | Uninstall StudyScope | Odinstaluj StudyScope | |
| Endgültig löschen | Delete permanently | Usuń trwale | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Ustawienia → Aplikacje → Zainstalowane aplikacje | Windows 11 pl – bitte prüfen |
| Entwickler-Build | developer build | wersja deweloperska | |
| „… %“ (mit Leerzeichen) | „…%“ (ohne) | „…%“ (ohne) | wie CLDR pl |

### Exporte

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Spis treści | |
| F: / A: | Q: / A: | P: / O: | Pytanie / Odpowiedź |
| Lösung / Lösungen | Solution / Solutions | Rozwiązanie / Rozwiązania | |
| Prüfen | Check | Sprawdź | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Dobrze! / Niestety źle. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (więcej niż jedna poprawna odpowiedź) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Rozwiń wszystko / Zwiń wszystko | |
| Alle umdrehen | Flip all | Odwróć wszystkie | |
| Erstellt mit StudyScope | Created with StudyScope | Utworzono w StudyScope | |
| erstellt am … | created … | utworzono … | |
| Quellen: … | Sources: … | Źródła: … | |
| vertont mit … | narrated with … | lektor: … | |
| mit Ton / ohne Ton | with sound / without sound | z dźwiękiem / bez dźwięku | |
| Sprechtexte je Folie | Narration per slide | Tekst lektora do slajdów | |
| Vorige / Nächste Folie | Previous / Next slide | Poprzedni slajd / Następny slajd | |
| Leertaste / Pos1 / Ende | Space / Home / End | Spacja / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | „StudyScope Pytanie” | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | „Tytuł”, „Stopka”, „Numer slajdu” | wie im polnischen PowerPoint |

### Websuche

| Deutsch | Englisch | Polnisch | Hinweis |
|---|---|---|---|
| Websuche | web search | wyszukiwanie w sieci | Abschnitt „🌐 Wyszukiwanie w sieci“ |
| Suchdienst | search provider | usługa wyszukiwania | |
| Kein Suchdienst | No search provider | Brak usługi wyszukiwania | |
| Auch im Internet suchen | Also search the web | Szukaj też w internecie | |
| Treffer (der Suche) | result(s) | wynik / wyniki | „Treffer je Frage“ → „Wyniki na pytanie“; Plural wynik / wyniki / wyników |
| Web-Quelle | web source | źródło internetowe | |
| Suchanfrage | search query | zapytanie | |
| Instanz (SearXNG) | instance | instancja | „Adres instancji SearXNG“ |
| Metasuchmaschine | metasearch engine | metawyszukiwarka | |
| Kontingent / Monatskontingent | quota / monthly quota | limit / limit miesięczny | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | limit wydatków (pay-as-you-go) | |
| Credit | credit | credit | nicht übersetzen, nicht deklinieren; Konstruktion „Credits: 3 z 1000“ |
| Schlüssel holen | Get a key | Uzyskaj klucz | „Uzyskaj klucz od Tavily“ |
| Suchindizes Dritter | third-party search indexes | indeksy wyszukiwania innych firm | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Włączyć wyszukiwanie w sieci? / Rozumiem, włącz | |
| Web an | Web on | Sieć wł. | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Materiały: / Sieć: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Brak wyników z sieci | |
| Websuche nicht verfügbar | Web search unavailable | Wyszukiwanie w sieci niedostępne | |
| Quellen: | Sources: | Źródła: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | dostęp (sprawdzanie) | „Sprawdzanie dostępu do Tavily…“ |
| Trotzdem speichern | Save anyway | Zapisz mimo to | |
| Nicht gespeichert: … | Not saved: … | Nie zapisano: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | zapisano, ale nie sprawdzono | |
| Tavily-Konto öffnen | Open Tavily account | Otwórz konto Tavily | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Wykorzystano w tym miesiącu wg Tavily: 3 z 1000 (credits) | vierstellig ohne Tausendertrenner (CLDR pl) |
| Einstellungen der Websuche | Web search settings | Ustawienia wyszukiwania w sieci | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Otwórz ustawienia | |
| Im Internet suchen nach | Search the web for | Szukaj w internecie: | Suchfeld Datentabelle/Bericht |
| Suchtext | search text | tekst wyszukiwania | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Przy dodawaniu wierszy szukaj też w internecie | |
| Web: Titel | Web: title | Web: tytuł | „Web:“ in allen Sprachen gleich |
| Quellen aus dem Internet | Sources from the web | Źródła z internetu | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | pobrano … | |
| Websuche nach „…“ | Web search for “…” | Wyszukiwanie w sieci: „…” | |
| … Quellen aus dem Internet zitiert | … web sources cited | Cytowane źródła internetowe: … | mit ICU-Plural, falls Zahl im Satz |
| … stützt sich auf das Internet | … is based on the web | … korzysta ze źródeł internetowych | |
