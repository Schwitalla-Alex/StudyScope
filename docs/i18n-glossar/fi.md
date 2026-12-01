## Finnisch (fi)

Verbindliche Begriffe und Regeln für die finnische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus dem Deutschen (Bedeutung) und dem Englischen (Knappheit).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Wie im Microsoft-Styleguide für Finnisch und in Windows 11: direkte Anrede in der **2. Person Singular**, aber fast immer **ohne Pronomen** – Imperativ („Valitse tiedosto“, „Tallenna“) bzw. Possessivsuffix („aineistosi“, „tiliäsi“). Kein Siezen („Te“, „Valitkaa“) – wirkt in Software altertümlich. Wo es geht, Passiv oder unpersönlich: „Tiedosto tallennettiin.“, „Yhteyttä ei voitu muodostaa.“ – auch geschlechtsneutral. Kein „ole hyvä ja“ in Meldungen. |
| Knöpfe, Menüs, Befehle | **Imperativ 2. Person Singular** wie in Windows/Office: „Tallenna“, „Peruuta“, „Poista“, „Avaa tiedosto…“, „Luo muistikortit“. Überschriften und Abschnitte als Substantiv („Asetukset“, „Ulkoasu“, „Vienti“). Laufende Vorgänge als „-taan/-tään“ (Passiv Präsens) + Auslassung: „Tallennetaan…“, „Luodaan vastausta…“. Fragen in Dialogtiteln: „Poistetaanko profiili?“, „Otetaanko verkkohaku käyttöön?“. |
| Fälle (Kasus) und Platzhalter | Finnisch hängt Kasusendungen an das Wort – an einen Platzhalter darf keine Endung (`{name}:ssa` ist verboten, weil Vokalharmonie und Stammform unbekannt sind). Lösung: Bezugswort davor, das den Kasus trägt („tiedostossa {name}“, „profiilin {name} asetukset“), oder Doppelpunkt („Tiedosto: {name}“, „Tallennettu: {path}“). Produktnamen ebenso mit Gattungswort im Bindestrich-Kompositum: „StudyScope-sovelluksessa“, „Tavily-palvelussa“, „Word-tiedosto“. |
| Groß-/Kleinschreibung | *Sentence case* für Knöpfe, Menüs, Überschriften, Reiter und Beschriftungen („Testaa yhteys“, „Avaa tiedosto…“). Großgeschrieben nur Satzanfang, Eigennamen, Produktnamen und „StudyScope“. Sprachnamen, Wochentage und Monate klein („suomi“, „englanti“). Windows-Begriffe wie im finnischen Windows: „Käynnistä-valikko“, „työpöytä“. |
| Anführungszeichen | **”…”** (U+201D auf beiden Seiten, finnische Norm, so auch Microsoft). Zitat im Zitat: ’…’ (U+2019). Nie "…", „…“ oder “…”. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Gedankenstrich: Halbgeviertstrich mit Leerzeichen („StudyScope – tietoja“). Zahl und Einheit mit Leerzeichen („5 Mt“, „3 s“), **Prozent mit Leerzeichen** („50 %“, finnische Norm und CLDR fi). Zahlen nur über die Kultur fi-FI (Dezimalkomma, Tausender mit geschütztem Leerzeichen). |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Avaa tiedosto…“, „Tallennetaan…“). |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › usw. unverändert an derselben Stelle. |
| Mehrzahl (CLDR fi) | Kategorien **one** und **other**, beide angeben (`one`, nicht `=1`). Nach Zahlen > 1 steht der **Partitiv Singular**: `{count, plural, one {# kortti} other {# korttia}}`, „3 diaa“, „5 asiakirjaa“. Verben nach Zahlen stehen im Singular („Lisättiin 3 korttia“; Passiv ist ohnehin numerusneutral). |
| Abkürzungen | z. B. → **esim.**; ca. → **n.** bzw. **noin**; ggf. → **tarvittaessa**; inkl. → **mukaan lukien**/„sis.“; usw. → **jne.**; d. h. → **eli**; max./min. → **enint.**/**väh.**; Nr. → **nro**. Lieber ausschreiben, wo Platz ist. |
| Einheiten | Wie im finnischen Windows-Explorer: **kt, Mt, Gt** (kilotavu, megatavu, gigatavu) im Fließtext; Werte aus `MediaFormat` (CoreStrings) ebenso; **min**, **s**, **h**. kbit/s bleibt. |
| Tastennamen | Wie im Microsoft-Glossar für Finnisch: **Ctrl**, **Vaihto** (Shift), **Alt**, **välilyönti**, **Enter**, **Esc**, **Delete**, **Home**, **End**, **Page Up**, **Page Down**, **Tab**; Pfeiltasten „vasen/oikea nuolinäppäin“. Kombinationen wie im Ausgangstext („Ctrl + B“ bzw. „Ctrl+B“). |
| KI erzeugt etwas | **luo / luoda** („Luo muistikortit“, Status „Luodaan…“) – wie Microsoft Copilot auf Finnisch. |
| Benutzer legt etwas an | ebenfalls **luo** („Luo profiili“); bei Unterscheidungsbedarf „lisää“. |
| Erneut durch die KI | **Luo uudelleen**. |
| Platzhalter, Apostroph | Platzhalternamen, `select`-Schlüssel und HTML-Tags unverändert. Immer das typografische ’ (U+2019), nie das gerade ' – ein gerades ' vor { } # würde den Text als ICU-Literal verschlucken. |
| Länge | Finnische Komposita sind lang. Knöpfe, Reiter, Menüs und Statusleiste so kurz wie möglich: kurze Synonyme („Vie“ statt „Vie tiedostoon“), notfalls ohne Objekt, wenn der Zusammenhang es klärt. |

### Tasten

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | finnische Tastaturen tragen „Ctrl“ |
| Umschalt | Shift | Vaihto | Microsoft-Terminologie |
| Alt | Alt | Alt | |
| Leertaste | Space | välilyönti | im Satz klein, am Anfang groß |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | vasen/oikea nuolinäppäin | |
| Doppelklick | double-click | kaksoisnapsautus | Anweisung: „kaksoisnapsauta“ |
| Mausrad | mouse wheel | hiiren rulla | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + plus / Ctrl + miinus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Nicht beugen; mit Gattungswort: „StudyScope-sovellus“, „Tavily-palvelu“, „Word-asiakirja“.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („PDF-tiedosto“, „vie PDF-muotoon“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „Credit“ von Tavily (im Satz „krediitti“ nur als Anzeige der Mehrzahl, siehe Websuche).

### Allgemeine Oberfläche

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Asetukset | |
| Profil | profile | profiili | |
| Profil / Thema | Profile / topic | Profiili / aihe | |
| Themengebiet | subject area | aihealue | |
| Neues Profil… | New profile… | Uusi profiili… | |
| Datei öffnen… | Open file… | Avaa tiedosto… | |
| Hilfe | Help | Ohje | wie in Windows |
| Über StudyScope | About StudyScope | Tietoja StudyScopesta | wie „Tietoja Windowsista“; Ausnahme von der Gattungswort-Regel, weil fester Menüname |
| StudyScope unterstützen | Support StudyScope | Tue StudyScopea | |
| Anwendung schließen | Exit | Lopeta | |
| Reiter | tab | välilehti | |
| Zoom (der Oberfläche) | zoom | zoomaus | „Käyttöliittymän zoomaus“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Lähennä / Loitonna | Microsoft |
| Standardgröße | default size | oletuskoko | |
| » Mehr | » More | » Lisää | |
| Seitenleiste | sidebar | sivupalkki | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Kutista/laajenna sivupalkki | |
| Statusleiste | status bar | tilarivi | |
| Menü | menu | valikko | |
| Fenster | window | ikkuna | |
| Vollbild | full screen | koko näyttö | |
| Vortragsmodus | presentation mode | esitystila | |
| Ansicht | view | näkymä | |
| Abschnitt | section | osio | |
| Darstellung | Appearance | Ulkoasu | |
| Farbschema | Color scheme | Värimalli | |
| Hell / Dunkel / System | Light / Dark / System | Vaalea / Tumma / Järjestelmä | |
| Zurzeit: | Currently: | Nyt: | |
| Sprache | Language | Kieli | |
| Oberfläche | interface | käyttöliittymä | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Finnisch |
|---|---|---|
| Speichern | Save | Tallenna |
| Abbrechen | Cancel | Peruuta |
| Schließen | Close | Sulje |
| Übernehmen | Apply | Käytä |
| Löschen | Delete | Poista |
| Umbenennen | Rename | Nimeä uudelleen |
| Bearbeiten | Edit | Muokkaa |
| Hinzufügen | Add | Lisää |
| Exportieren / Export | Export | Vie / Vienti |
| Drucken / PDF | Print / PDF | Tulosta / PDF |
| Kopieren | Copy | Kopioi |
| Senden | Send | Lähetä |
| Erneut versuchen | Try again | Yritä uudelleen |
| Weiter / Zurück | Next / Back | Seuraava / Takaisin |
| Fertig | Done | Valmis |
| Alle an / Alle aus | Select all / Clear all | Kaikki / Ei mitään |
| Aufklappen / Zuklappen | Expand / Collapse | Laajenna / Kutista |
| Im Browser öffnen | Open in browser | Avaa selaimessa |
| Meldung schließen | Dismiss message | Sulje ilmoitus |
| Technische Details | Technical details | Tekniset tiedot |

### Meldungen

| Deutsch | Englisch | Finnisch |
|---|---|---|
| Hinweis | Note | Huomautus |
| Tipp | Tip | Vinkki |
| Warnung | Warning | Varoitus |
| Fehler | Error | Virhe |
| Fehler beim … | Could not … | „… ei onnistunut: {0}“ bzw. „Tiedostoa ei voitu tallentaa: {0}“ |
| … wurde abgebrochen. | … was canceled. | … peruutettiin. |
| … erfolgreich gespeichert | … saved | … tallennettu / tallennettiin |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Valitse vasemmalta vähintään yksi asiakirja. |
| nicht verfügbar | not available | ei käytettävissä |

### KI-Anbindung

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| KI | AI | tekoäly | |
| KI-Modell | AI model | tekoälymalli | |
| Chat-KI | chat AI | chatin tekoäly | |
| Anbieter | provider | palveluntarjoaja | kurz „palvelu“ |
| Fake-KI (Testmodus) | Fake AI (test mode) | Testitekoäly (testitila) | |
| Lokal | local | paikallinen | „Ollama (paikallinen)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Mukautettu (OpenAI-yhteensopiva) | |
| API-Schlüssel | API key | API-avain | |
| Endpunkt / Server-Adresse | endpoint / server URL | päätepiste / palvelimen osoite | |
| Modelle suchen | Find models | Etsi malleja | |
| Modelle online abrufen | Fetch models online | Hae mallit verkosta | |
| Speichern & Verbinden | Save & connect | Tallenna ja yhdistä | |
| Verbindung testen | Test connection | Testaa yhteys | |
| Zeitüberschreitung | timeout | aikakatkaisu | |
| Kontingent | quota | kiintiö | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope miettii… | |
| Antwortet … | Answering… | Vastataan… | |

### Dokumente und Chat

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | asiakirja(t) | Microsoft-Begriff |
| aktivierte / angehakte Dokumente | selected documents | valitut asiakirjat | |
| fehlt (Datei nicht gefunden) | missing | puuttuu | |
| Unterlagen | materials | aineisto (Sammelbegriff, Singular) | „aineistoni perusteella“ |
| Textstelle(n) | passage(s) | tekstikohta / tekstikohtaa | |
| Auszüge | excerpts | otteet | |
| Quelle / Quelldokumente | source / source documents | lähde / lähdeasiakirjat | |
| Chat & Fragen | Chat & questions | Chat ja kysymykset | Reiter |
| Gesprächsverlauf | conversation history | keskusteluhistoria | |
| Chat-Protokoll | chat log | chat-loki | |
| Sie / Assistent (KI) | You / Assistant (AI) | Sinä / Avustaja | Rollenanzeige |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Hyödyllinen / Ei hyödyllinen | |

### Lernen

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Muistikortit | |
| Karteikarte(n) | flashcard(s) | muistikortti / muistikorttia; kurz „kortti“ | |
| Stapel | deck | pakka | |
| Lernstand | learning progress | oppimisen tila | |
| Vorderseite / Rückseite | front / back | etupuoli / takapuoli | |
| Umdrehen | Flip | Käännä | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Osasin / En osannut | |
| Mindmap | mind map | miellekartta | |
| Ast / Hauptast | branch / main branch | haara / päähaara | |
| Knoten | node | solmu | |
| Thema / Unterthema | topic / subtopic | aihe / alateema | |
| Im Chat erklären lassen | Explain in chat | Selitä chatissa | |
| Präsentation | presentation | esitys | |
| Folie(n) | slide(s) | dia / diaa | |
| Titelfolie | title slide | otsikkodia | |
| Stichpunkt(e) | bullet point(s) | luettelokohta | |
| Sprechernotizen | speaker notes | puhujan muistiinpanot | PowerPoint |
| Quiz | quiz | tietovisa | Microsoft Forms |
| Frage / Antwort | question / answer | kysymys / vastaus | |
| Fragenpool | question pool | kysymyspankki | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | yksi oikea / monivalinta | |
| Wahr / Falsch | True / False | Tosi / Epätosi | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Oikein / Väärin | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | harjoitustila / koetila | |
| Falsche wiederholen | Retry incorrect | Kertaa väärät | |
| Ergebnis / Verlauf | result / history | tulos / historia | |

### Datentabelle und Bericht

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | tietotaulukko | Reiter „Tietotaulukko“ |
| Zeile / Spalte | row / column | rivi / sarake | |
| Zelle | cell | solu | |
| Kopfzeile | header row | otsikkorivi | |
| Sortieren / Filter | sort / filter | lajittele / suodatin | |
| Weitere Zeilen ergänzen | Add more rows | Lisää rivejä | |
| Vorlage | template | malli | |
| Zeitleiste | timeline | aikajana | |
| Bericht(e) | report(s) | raportti / raporttia | |
| Studio-Inhalte einbetten | Embed studio content | Upota studion sisältöä | |
| Zusammenfassung | summary | yhteenveto | |
| Begriffe / Glossar | terms / glossary | käsitteet / sanasto | |
| Merksatz | key takeaway | muistettava | „Muista:“ |
| Selbsttest | self-test | itsearviointi | |
| Eigene Vorgabe | Custom instructions | Omat ohjeet | |
| Ihre Vorgabe | Your instructions | Ohjeesi | |
| Quelle (Spalte) | source | Lähde | |
| Grundlage: … | Based on: … | Pohjana: … | |
| Lernübersicht | Study guide | Opiskeluopas | |
| Zusammenfassung / Briefing | Summary / briefing | Yhteenveto / tiivistelmä | |
| Eingebettet | Embedded | Upotettu | |
| Wiederholung (doppelte Zeile) | duplicate | kaksoiskappale | |

### Audio und Video

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | äänikooste | Reiter „Ääni“ |
| Sprachausgabe | Text-to-speech | Ääneenluku | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | järjestelmän ääni | |
| Offline-Stimme | offline voice | offline-ääni | |
| Stimme / Stimmen | voice / voices | ääni / äänet | |
| Sprecher / Sprecherin | speaker / narrator | puhuja / lukija | „Sprecherin“ → „Lukija“ |
| Moderatorin / Experte | host / expert | juontaja / asiantuntija | |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Yhteenveto / Podcast-keskustelu / Lyhyt katsaus | |
| kurz / mittel / lang | short / medium / long | lyhyt / keskipitkä / pitkä | |
| Schwerpunkt | focus | painopiste | |
| Skript | script | käsikirjoitus | |
| Beitrag | episode | jakso | |
| Abschnitt (Skript) | segment | osio | |
| Audiodatei | audio file | äänitiedosto | |
| Tonspur | audio track | ääniraita | |
| Wiedergabe / Abspielen | playback / play | toisto / toista | |
| Tempo | speed | nopeus | |
| Erklärvideo | explainer video | selitysvideo | |
| Videoübersicht | video overview | videokatsaus | |
| Szene(n) | scene(s) | kohtaus / kohtausta | |
| Sprechtext(e) | narration | puheteksti | |
| vertont | narrated | äänitetty | |
| zusammensetzen (Audio) | combine | yhdistä | |
| veraltet | outdated | vanhentunut | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | arvio / kesto / kustannukset | |
| Einführungspreis | introductory price | tutustumishinta | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Asetukset › Aika ja kieli › Kieli ja alue › Kieliasetukset | finnisches Windows 11 |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Aika ja kieli › Puhe › Hallitse ääniä › Lisää ääniä | |
| „Sprachausgabe“/„Text-zu-Sprache“ (Sprachpaket) | “Text-to-speech” | ”Tekstistä puheeksi” | Sprachfunktion im finnischen Windows |
| kostenlose Stufe | free tier | maksuton taso | Gemini |
| Audiodatei erzeugen | Generate audio file | Luo äänitiedosto | |
| Audio zusammensetzen | Combine audio | Yhdistä ääni | |
| pausiert | paused | keskeytetty | |

### Installationsprogramm

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | asennus / ohjattu asennus | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | asennuskansio / kohdekansio | |
| Standardordner | default folder | oletuskansio | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | Käynnistä-valikon pikakuvake / työpöydän pikakuvake | |
| Eintrag im Anwendungsmenü | application menu entry | sovellusvalikon kohde | Linux |
| Benutzerdaten | user data | käyttäjätiedot | |
| Neuinstallation / Update | new installation / update | uusi asennus / päivitys | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Asenna / Päivitä / Poista asennus | |
| Fertig stellen | Finish | Valmis | |
| Fertig (Schritt) | Done | Valmis | |
| StudyScope deinstallieren | Uninstall StudyScope | Poista StudyScope | |
| Endgültig löschen | Delete permanently | Poista pysyvästi | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Asetukset → Sovellukset → Asennetut sovellukset | |
| Entwickler-Build | developer build | kehittäjäversio | |
| „… %“ | „…%“ | „… %“ (mit Leerzeichen) | finnische Norm |

### Exporte

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Sisällys | |
| F: / A: | Q: / A: | K: / V: | Kysymys / Vastaus |
| Lösung / Lösungen | Solution / Solutions | Ratkaisu / Ratkaisut | |
| Prüfen | Check | Tarkista | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Oikein! / Väärin. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (useampi vastaus on oikein) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Laajenna kaikki / Kutista kaikki | |
| Alle umdrehen | Flip all | Käännä kaikki | |
| Erstellt mit StudyScope | Created with StudyScope | Luotu StudyScope-sovelluksella | |
| erstellt am … | created … | luotu … | |
| Quellen: … | Sources: … | Lähteet: … | |
| vertont mit … | narrated with … | äänitetty: … | |
| mit Ton / ohne Ton | with sound / without sound | äänen kanssa / ilman ääntä | |
| Sprechtexte je Folie | Narration per slide | Puhetekstit dioittain | |
| Vorige / Nächste Folie | Previous / Next slide | Edellinen / Seuraava dia | |
| Leertaste / Pos1 / Ende | Space / Home / End | välilyönti / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | ”StudyScope kysymys” | |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | ”Otsikko”, ”Alatunniste”, ”Dian numero” | |

### Websuche

| Deutsch | Englisch | Finnisch | Hinweis |
|---|---|---|---|
| Websuche | web search | verkkohaku | „🌐 Verkkohaku“ |
| Suchdienst | search provider | hakupalvelu | |
| Kein Suchdienst | No search provider | Ei hakupalvelua | |
| Auch im Internet suchen | Also search the web | Hae myös verkosta | |
| Treffer (der Suche) | result(s) | hakutulos / hakutulosta | |
| Web-Quelle | web source | verkkolähde | |
| Suchanfrage | search query | hakukysely | |
| Instanz (SearXNG) | instance | instanssi | |
| Metasuchmaschine | metasearch engine | metahakukone | |
| Kontingent / Monatskontingent | quota / monthly quota | kiintiö / kuukausikiintiö | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | pay-as-you-go-kulukatto | |
| Credit | credit | krediitti | Tavily |
| Schlüssel holen | Get a key | Hanki avain | |
| Suchindizes Dritter | third-party search indexes | kolmansien osapuolten hakuindeksit | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Otetaanko verkkohaku käyttöön? / Selvä, ota käyttöön | |
| Web an | Web on | Verkko päällä | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Aineisto: / Web: | |
| Keine Web-Treffer | No web results | Ei verkkohakutuloksia | |
| Websuche nicht verfügbar | Web search unavailable | Verkkohaku ei käytettävissä | |
| Quellen: | Sources: | Lähteet: | |
| Zugang (prüfen) | access (check) | käyttöoikeus (tarkista) | |
| Trotzdem speichern | Save anyway | Tallenna silti | |
| Nicht gespeichert: … | Not saved: … | Ei tallennettu: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | tallennettu, mutta ei tarkistettu | |
| Tavily-Konto öffnen | Open Tavily account | Avaa Tavily-tili | |
| Einstellungen der Websuche | Web search settings | Verkkohaun asetukset | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Avaa asetukset | |
| Im Internet suchen nach | Search the web for | Hae verkosta | |
| Suchtext | search text | hakuteksti | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Hae myös verkosta rivejä lisättäessä | |
| Web: Titel | Web: title | Web: otsikko | „Web:“ unverändert |
| Quellen aus dem Internet | Sources from the web | Lähteet verkosta | |
| [W1] | [W1] | [W1] | |
| abgerufen am … | retrieved on … | haettu … | |
| Websuche nach „…“ | Web search for “…” | Verkkohaku: ”…” | |
