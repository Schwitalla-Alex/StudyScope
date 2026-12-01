## Ungarisch (hu)

Verbindliche Begriffe und Regeln für die ungarische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus Deutsch und Englisch (Bedeutung des Deutschen, Knappheit des Englischen).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede („magázás“) über die Verbformen der 3. Person wie im Microsoft-Styleguide für Ungarisch und in Windows 11/Office („Válasszon ki egy fájlt.“, „Adja meg a kulcsot.“). Das Pronomen „Ön“ nur, wo es nötig ist (groß geschrieben, „az Ön dokumentumai“); meist genügt das Possessivsuffix („a dokumentumai“). Kein Duzen („válassz“). Wo es geht, unpersönlich formulieren („A fájl mentve.“, „Nem sikerült megnyitni a fájlt.“). |
| Texte an die KI | Anweisungen an die KI (Sprechanweisung `Content_SpeechStyle`) und Fragen, die als Benutzerfrage in den Chat gehen (`Mindmap_Question*`), duzen die KI („Olvasd fel …“, „Magyarázd el …“) – so formulieren ungarische Nutzer üblicherweise Prompts. Die Oberfläche selbst siezt. |
| Platzhalter und Suffixe | Ungarisch hängt Kasus und Postpositionen als Suffix an und wählt den Artikel (a/az) nach dem Anlaut. Deshalb nie ein Suffix oder einen Artikel direkt an einen Platzhalter (`{name}-t`, `a(z) {name}`). Stattdessen Doppelpunkt („Fájl: {name}“), Bezugswort („a(z)“ vermeiden: „a(z) {file}“ → „„{file}” nevű fájl“, „„{title}” című jelentés“) oder Satzumstellung. Zahlen-Platzhalter stehen vor einem Substantiv im Nominativ („{count} kártya“). Produktnamen erhalten Suffixe nur über ein Gattungswort („a StudyScope alkalmazásban“, „a Tavily szolgáltatásnál“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften, Reiter und Beschriftungen („Fájl megnyitása…“, „Kapcsolat tesztelése“). Groß nur Satzanfang, Eigen- und Produktnamen. „internet“, Wochentage und Monate klein. Nach Doppelpunkt klein, außer bei ganzem Satz. |
| Knöpfe und Menübefehle | Wie in Windows/Office ungarisch: Handlungsnomen auf -ás/-és („Mentés“, „Törlés“, „Átnevezés“, „Fájl megnyitása…“, „Kártyák létrehozása“), fest eingeführte Kurzformen bleiben („Mégse“, „Alkalmaz“, „Tovább“, „Vissza“, „Kész“, „OK“). Überschriften und Abschnittsnamen als Substantiv („Beállítások“, „Megjelenés“, „Exportálás“). Laufende Vorgänge mit „…“: „Mentés…“, „Válasz generálása…“. Fragen in Dialogtiteln: „Törli a profilt?“, „Bekapcsolja a webes keresést?“. |
| Anführungszeichen | „…” (U+201E unten, U+201D oben rechts) nach ungarischer Rechtschreibung (AkH. 12. kiadás). Verschachtelt: »…«. Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Gedankenstrich: Halbgeviertstrich mit Leerzeichen („StudyScope – névjegy“). Zahl und Einheit mit Leerzeichen („5 MB“, „3 mp“). Prozent ohne Leerzeichen („50%“, CLDR hu), Zahlen aber nur über die Kultur formatieren. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Mentés…“). |
| Zahlen | Über die Kultur hu-HU: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen („1000“, „10 000“). Nie im Text festschreiben. Ordnungszahlen mit Punkt („3. dia“). |
| Einzahl/Mehrzahl (CLDR hu) | Kategorien `one`/`other`, immer beide angeben. Nach einem Zahlwort steht das Substantiv im Singular („1 kártya“, „5 kártya“), beide Fälle lauten daher meist gleich: `{count, plural, one {# dia} other {# dia}}`. Verben ebenfalls im Singular („5 kártya hozzáadva“). |
| Einheiten | Wie im ungarischen Windows-Explorer: „KB“, „MB“, „GB“; Zeit „mp“ (másodperc), „perc“, „óra“; „kbit/s“. |
| Abkürzungen | z. B. → „pl.“, ca. → „kb.“, ggf. → „szükség esetén“, inkl. → „beleértve“, usw. → „stb.“, d. h. → „azaz“, max./min. → „max.“/„min.“. |
| Tastennamen | Wie im ungarischen Windows (Microsoft-Terminologie): Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, Tab bleiben englisch; „Szóköz“ für die Leertaste; Pfeiltasten „Balra/Jobbra/Fel/Le nyíl“. Kombinationen „Ctrl+B“ wie im Original. |
| KI erzeugt etwas | „létrehozás“ / „generálás“ („Kártyák létrehozása“, Status „Generálás…“) |
| Benutzer legt etwas an | „létrehozás“ („Profil létrehozása“) |
| Erneut durch die KI | „Újragenerálás“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Immer das typografische ’ (U+2019), nie das gerade ' – ein gerades ' vor { } # würde den Text als ICU-Literal verschlucken. |

### Tasten

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Szóköz | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | Balra/Jobbra nyíl | |
| Doppelklick | double-click | dupla kattintás | Anweisung: „Kattintson duplán“ |
| Mausrad | mouse wheel | egérgörgő | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plusz / Ctrl + Mínusz | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Suffixe nur über Gattungswort.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („PDF-fájl“, „exportálás PDF-be“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte, „Credit“ von Tavily.

### Allgemeine Oberfläche

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Beállítások | |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / téma | |
| Themengebiet | subject area | témakör | |
| Neues Profil… | New profile… | Új profil… | |
| Datei öffnen… | Open file… | Fájl megnyitása… | |
| Hilfe | Help | Súgó | |
| Über StudyScope | About StudyScope | A StudyScope névjegye | wie „A … névjegye“ bei Microsoft |
| StudyScope unterstützen | Support StudyScope | A StudyScope támogatása | |
| Anwendung schließen | Exit | Kilépés | |
| Reiter | tab | lap | |
| Zoom (der Oberfläche) | zoom | nagyítás | |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Nagyítás / Kicsinyítés | |
| Standardgröße | default size | alapméret | Knopf „Alapméret“ |
| » Mehr | » More | » Továbbiak | |
| Seitenleiste | sidebar | oldalsáv | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Oldalsáv összecsukása/kibontása | |
| Statusleiste | status bar | állapotsor | |
| Menü | menu | menü | |
| Fenster | window | ablak | |
| Vollbild | full screen | teljes képernyő | |
| Vortragsmodus | presentation mode | előadói mód | |
| Ansicht | view | nézet | |
| Abschnitt | section | szakasz | |
| Darstellung | Appearance | Megjelenés | |
| Farbschema | Color scheme | Színséma | |
| Hell / Dunkel / System | Light / Dark / System | Világos / Sötét / Rendszer | „Wie System“ → „Rendszer szerint“ |
| Zurzeit: | Currently: | Jelenleg: | |
| Sprache | Language | Nyelv | |
| Oberfläche | interface | felület | |
| Profil „Standard“ (Anzeige) | Default | Alapértelmezett | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse | AI output language | MI-eredmények nyelve | „Wie Oberfläche“ → „A felület nyelve“, „Wie Unterlagen“ → „A dokumentumok nyelve“ |
| Übersetzungsfehler melden | Report a translation error | Fordítási hiba bejelentése | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Mentés | |
| Abbrechen | Cancel | Mégse | im Fortschritt: „Megszakítás“ |
| Schließen | Close | Bezárás | |
| Übernehmen | Apply | Alkalmaz | |
| Löschen | Delete | Törlés | |
| Umbenennen | Rename | Átnevezés | |
| Bearbeiten | Edit | Szerkesztés | |
| Hinzufügen | Add | Hozzáadás | |
| Exportieren / Export | Export | Exportálás | |
| Drucken / PDF | Print / PDF | Nyomtatás / PDF | |
| Kopieren | Copy | Másolás | |
| Senden | Send | Küldés | |
| Erneut versuchen | Try again | Újra | |
| Weiter / Zurück | Next / Back | Tovább / Vissza | |
| Fertig | Done | Kész | |
| Alle an / Alle aus | Select all / Clear all | Mind / Egyik sem | kurz, Seitenleiste |
| Aufklappen / Zuklappen | Expand / Collapse | Kibontás / Összecsukás | |
| Im Browser öffnen | Open in browser | Megnyitás böngészőben | |
| Meldung schließen | Dismiss message | Üzenet bezárása | |
| Technische Details | Technical details | Technikai részletek | |

### Meldungen

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Megjegyzés | |
| Tipp | Tip | Tipp | |
| Warnung | Warning | Figyelmeztetés | |
| Fehler | Error | Hiba | |
| Fehler beim … | Could not … | Nem sikerült … | „Nem sikerült menteni a fájlt: {0}“ |
| … wurde abgebrochen. | … was canceled. | … megszakítva. | |
| … erfolgreich gespeichert | … saved | … mentve | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Jelöljön be bal oldalt legalább egy dokumentumot. | |
| nicht verfügbar | not available | nem érhető el | |

### KI-Anbindung

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| KI | AI | MI | mesterséges intelligencia; so bei Microsoft und in ungarischen Medien; mit Bindestrich in Komposita („MI-modell“) |
| KI-Modell | AI model | MI-modell | |
| Chat-KI | chat AI | csevegő MI | |
| Anbieter | provider | szolgáltató | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Szimulált MI (tesztmód) | |
| Lokal | local | helyi | „Ollama (helyi)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Egyéni (OpenAI-kompatibilis) | |
| API-Schlüssel | API key | API-kulcs | |
| Endpunkt / Server-Adresse | endpoint / server URL | végpont / kiszolgáló címe | |
| Modelle suchen | Find models | Modellek keresése | |
| Modelle online abrufen | Fetch models online | Modellek lekérése online | |
| Speichern & Verbinden | Save & connect | Mentés és csatlakozás | |
| Verbindung testen | Test connection | Kapcsolat tesztelése | |
| Zeitüberschreitung | timeout | időtúllépés | |
| Kontingent | quota | kvóta | |
| StudyScope denkt nach … | StudyScope is thinking… | A StudyScope gondolkodik… | |
| Antwortet … | Answering… | Válasz generálása… | |
| Schlüsselbund (Linux) | keyring | kulcstartó | wie im ungarischen GNOME („Kulcstartó feloldása“) – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | dokumentum | |
| aktivierte / angehakte Dokumente | selected documents | bejelölt dokumentumok | |
| fehlt (Datei nicht gefunden) | missing | hiányzik | |
| Unterlagen | materials | dokumentumok / tananyag | „anhand meiner Unterlagen“ → „a dokumentumaim alapján“ |
| Textstelle(n) | passage(s) | szövegrész | |
| Auszüge | excerpts | részletek | |
| Quelle / Quelldokumente | source / source documents | forrás / forrásdokumentumok | |
| Chat & Fragen | Chat & questions | Csevegés és kérdések | Reitername |
| Gesprächsverlauf | conversation history | beszélgetési előzmények | |
| Chat-Protokoll | chat log | csevegésnapló | |
| Sie / Assistent (KI) | You / Assistant (AI) | Ön / Asszisztens (MI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Hasznos / Nem hasznos | |

### Lernen

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Tanulókártyák | |
| Karteikarte(n) | flashcard(s) | kártya / tanulókártya | im Satz kurz „kártya“ |
| Stapel | deck | pakli | |
| Lernstand | learning progress | tanulási előrehaladás | |
| Vorderseite / Rückseite | front / back | előlap / hátlap | |
| Umdrehen | Flip | Megfordítás | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Tudtam / Nem tudtam | |
| Mindmap | mind map | gondolattérkép | |
| Ast / Hauptast | branch / main branch | ág / főág | |
| Knoten | node | csomópont | |
| Thema / Unterthema | topic / subtopic | téma / altéma | |
| Im Chat erklären lassen | Explain in chat | Magyarázat a csevegésben | |
| Präsentation | presentation | bemutató | wie PowerPoint hu |
| Folie(n) | slide(s) | dia | |
| Titelfolie | title slide | címdia | |
| Stichpunkt(e) | bullet point(s) | listajelpont / pont | im Satz „pont“ |
| Sprechernotizen | speaker notes | előadói jegyzetek | wie PowerPoint hu |
| Quiz | quiz | kvíz | |
| Frage / Antwort | question / answer | kérdés / válasz | |
| Fragenpool | question pool | kérdésbank | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | egy helyes válasz / több helyes válasz | |
| Wahr / Falsch | True / False | Igaz / Hamis | |
| Richtig / Falsch | Correct / Incorrect | Helyes / Helytelen | |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | gyakorló mód / vizsgamód | |
| Falsche wiederholen | Retry incorrect | Hibásak ismétlése | |
| Ergebnis / Verlauf | result / history | eredmény / előzmények | |

### Datentabelle und Bericht

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | adattábla | |
| Zeile / Spalte | row / column | sor / oszlop | |
| Zelle | cell | cella | |
| Kopfzeile | header row | fejlécsor | |
| Sortieren / Filter | sort / filter | rendezés / szűrő | |
| Weitere Zeilen ergänzen | Add more rows | További sorok hozzáadása | |
| Vorlage | template | sablon | |
| Zeitleiste | timeline | idővonal | |
| Bericht(e) | report(s) | jelentés | |
| Studio-Inhalte einbetten | Embed studio content | Stúdiótartalmak beágyazása | |
| Zusammenfassung | summary | összefoglaló | |
| Begriffe / Glossar | terms / glossary | fogalmak / szójegyzék | |
| Merksatz | key takeaway | jegyezze meg | Überschrift „Jegyezze meg“ |
| Selbsttest | self-test | önellenőrzés | |
| Eigene Vorgabe | Custom instructions | Egyéni utasítások | |
| Ihre Vorgabe | Your instructions | Az Ön utasításai | |
| Quelle (Spalte) | source | Forrás | gespeicherter Name bleibt „Quelle“ |
| Grundlage: … | Based on: … | Alapja: … | |
| Lernübersicht | Study guide | Tanulási útmutató | |
| Eingebettet | Embedded | Beágyazva | |
| Wiederholung (doppelte Zeile) | duplicate | ismétlődés | |

### Audio und Video

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | hangos összefoglaló | |
| Sprachausgabe | Text-to-speech | Felolvasás | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | rendszerhang | gemeint ist die Sprachausgabe-Stimme des Systems |
| Offline-Stimme | offline voice | offline hang | „Offline hang beállítása“, „Offline hang kezelése“ |
| Stimme / Stimmen | voice / voices | hang / hangok | wie Windows hu („Hangok kezelése“) |
| Sprecher / Sprecherin | speaker / narrator | beszélő / narrátor | |
| Moderatorin / Experte | host / expert | műsorvezető / szakértő | nur Anzeige |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Összefoglaló / Podcastbeszélgetés / Rövid tájékoztató | nur Anzeige |
| kurz / mittel / lang | short / medium / long | rövid / közepes / hosszú | |
| Schwerpunkt | focus | fókusz | |
| Skript | script | forgatókönyv | |
| Beitrag | episode | epizód | |
| Abschnitt (Skript) | segment | szakasz | |
| Audiodatei | audio file | hangfájl | |
| Tonspur | audio track | hangsáv | |
| Wiedergabe / Abspielen | playback / play | lejátszás | |
| Tempo | speed | sebesség | |
| Videoübersicht | video overview | videós áttekintés | |
| Szene(n) | scene(s) | jelenet | |
| Sprechtext(e) | narration | narráció | |
| vertont | narrated | narrációval | |
| zusammensetzen (Audio) | combine | összefűzés | |
| veraltet | outdated | elavult | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | becslés / időtartam / költség | |
| Einführungspreis | introductory price | bevezető ár | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region | Settings › Time & language › Language & region | Gépház › Idő és nyelv › Nyelv és régió | Windows 11 hu – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Idő és nyelv › Beszéd › Hangok kezelése › Hangok hozzáadása | bitte prüfen |
| „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | „Szövegfelolvasás” | bitte prüfen |
| kostenlose Stufe | free tier | ingyenes csomag | Gemini |
| Audiodatei erzeugen | Generate audio file | Hangfájl létrehozása | |
| Audio zusammensetzen | Combine audio | Hang összefűzése | |
| pausiert | paused | szüneteltetve | |

### Installationsprogramm

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | telepítő / varázsló | |
| Installationsordner / Zielordner | installation folder / destination folder | telepítési mappa / célmappa | |
| Standardordner | default folder | alapértelmezett mappa | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | parancsikon a Start menüben / az asztalon | |
| Eintrag im Anwendungsmenü | application menu entry | bejegyzés az alkalmazásmenüben | Linux |
| Benutzerdaten | user data | felhasználói adatok | |
| Neuinstallation / Update | new installation / update | új telepítés / frissítés | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Telepítés / Frissítés / Eltávolítás | |
| Fertig stellen | Finish | Befejezés | |
| Fertig (Schritt) | Done | Kész | |
| StudyScope deinstallieren | Uninstall StudyScope | A StudyScope eltávolítása | |
| Endgültig löschen | Delete permanently | Végleges törlés | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Gépház → Alkalmazások → Telepített alkalmazások | Windows 11 hu – bitte prüfen |
| Entwickler-Build | developer build | fejlesztői build | |

### Exporte

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Tartalom | |
| F: / A: | Q: / A: | K: / V: | Kérdés / Válasz |
| Lösung / Lösungen | Solution / Solutions | Megoldás / Megoldások | |
| Prüfen | Check | Ellenőrzés | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Helyes! / Sajnos helytelen. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (több helyes válasz is van) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Összes kibontása / összecsukása | |
| Alle umdrehen | Flip all | Összes megfordítása | |
| Erstellt mit StudyScope | Created with StudyScope | Készült a StudyScope alkalmazással | |
| erstellt am … | created … | létrehozva: … | |
| Quellen: … | Sources: … | Források: … | |
| vertont mit … | narrated with … | narráció: … | |
| mit Ton / ohne Ton | with sound / without sound | hanggal / hang nélkül | |
| Vorige / Nächste Folie | Previous / Next slide | Előző dia / Következő dia | |
| Leertaste / Pos1 / Ende | Space / Home / End | Szóköz / Home / End | |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | „Cím”, „Élőláb”, „Dia száma” | wie im ungarischen PowerPoint |

### Websuche

| Deutsch | Englisch | Ungarisch | Hinweis |
|---|---|---|---|
| Websuche | web search | webes keresés | Abschnitt „🌐 Webes keresés“ |
| Suchdienst | search provider | keresőszolgáltatás | |
| Kein Suchdienst | No search provider | Nincs keresőszolgáltatás | |
| Auch im Internet suchen | Also search the web | Keresés az interneten is | |
| Treffer (der Suche) | result(s) | találat | |
| Web-Quelle | web source | webes forrás | |
| Suchanfrage | search query | keresőkifejezés | |
| Instanz (SearXNG) | instance | példány | |
| Metasuchmaschine | metasearch engine | metakereső | |
| Kontingent / Monatskontingent | quota / monthly quota | kvóta / havi kvóta | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | költségkorlát (pay-as-you-go) | |
| Credit | credit | credit | nicht übersetzen |
| Schlüssel holen | Get a key | Kulcs igénylése | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Bekapcsolja a webes keresést? / Értem, bekapcsolás | |
| Web an | Web on | Web be | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Dokumentumok: / Web: | |
| Keine Web-Treffer | No web results | Nincs webes találat | |
| Websuche nicht verfügbar | Web search unavailable | A webes keresés nem érhető el | |
| Trotzdem speichern | Save anyway | Mentés mégis | |
| Nicht gespeichert: … | Not saved: … | Nincs mentve: … | |
| Tavily-Konto öffnen | Open Tavily account | Tavily-fiók megnyitása | |
| Im Internet suchen nach | Search the web for | Keresés az interneten: | |
| Quellen aus dem Internet | Sources from the web | Internetes források | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | lekérve: … | |
