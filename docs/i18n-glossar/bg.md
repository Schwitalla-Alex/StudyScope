## Bulgarisch (bg)

Verbindliche Begriffe und Regeln für die bulgarische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus dem Deutschen (Bedeutung) und dem Englischen (Knappheit). Orientierung: Microsoft-Styleguide für Bulgarisch und die Terminologie von Windows 11/Office (bg-BG).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede in der 2. Person Plural („Вие“-Form) in Meldungen, Hinweisen und Anleitungen, wie in Windows 11/Office: „Изберете файл.“, „Проверете ключа в настройките.“ Pronomen nur wo nötig und mitten im Satz klein („вашите материали“), am Satzanfang groß. Die Pluralform ist im Bulgarischen auch im Perfekt geschlechtsneutral („сте записали“). |
| Knöpfe und Menübefehle | Imperativ 2. Person Singular wie in Windows/Office-Befehlen: „Запиши“, „Отвори файл…“, „Изтрий“, „Генерирай флаш карти“; „Abbrechen“ als „Отказ“ (Windows-Standard). Überschriften und Abschnitte als Substantiv („Настройки“, „Външен вид“, „Експорт“), laufende Vorgänge als Verbalsubstantiv bzw. Präsens („Записване…“, „Генериране на отговор…“). Fragen in Dialogtiteln mit „Да се …?“: „Да се изтрие ли профилът?“, „Да се включи ли уеб търсенето?“. |
| Geschlechtsneutralität | Keine Formen, die das Geschlecht des Benutzers verraten (kein „записал/записала“). Unpersönlich/passiv formulieren („Файлът е записан.“, „Отменено.“) oder die Вие-Form verwenden. |
| Bestimmter Artikel und Platzhalter | Bulgarisch hängt den Artikel an. Nie einen Artikel an einen Platzhalter hängen; stattdessen Bezugswort mit Artikel davor („файлът „{name}““, „профилът „{name}““) oder Doppelpunkt („Файл: {name}“). Produktnamen werden nicht flektiert („в StudyScope“, „услугата Tavily“). Voller/kurzer Artikel (-ът/-а) nach der Schulregel (Subjekt → voller Artikel). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften, Reiter und Beschriftungen („Отвори файл…“, „Тествай връзката“). Groß nur Satzanfang, Eigennamen, Produktnamen und „StudyScope“. „интернет“ klein. Monate und Wochentage klein. |
| Anführungszeichen | „…“ (U+201E unten, U+201C oben), wie im Bulgarischen üblich und bei Microsoft bg. Verschachtelt: «…» bzw. ‚…‘. Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Gedankenstrich als Halbgeviertstrich mit Leerzeichen („StudyScope – информация“). Zahl und Einheit mit Leerzeichen („5 МБ“, „3 сек“). Prozent ohne Leerzeichen („50%“, CLDR bg). |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort ohne Leerzeichen („Отвори файл…“, „Записване…“). |
| Zahlen | Über die Kultur bg-BG: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen ab fünf Stellen („1000“, „10 000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR bg) | Genau `one` und `other`. `one` = 1 („1 слайд“), `other` = alles andere („0 слайда“, „3 слайда“, „5 слайда“). Maskuline unbelebte Substantive nach Zahlen in der Zählform (-а/-я): „3 файла“, „5 документа“, „2 откъса“; feminine/neutrale im normalen Plural („3 сцени“, „5 флаш карти“). Verben und Adjektive in jeder Kategorie mitführen („Добавена е 1 карта“ / „Добавени са # карти“). Beispiel: `{count, plural, one {# слайд} other {# слайда}}`. |
| Abkürzungen | z. B. → „напр.“, ca. → „ок.“ bzw. „около“, ggf. → „при нужда“, inkl. → „вкл.“, usw. → „и т.н.“, d. h. → „т.е.“, max./min. → „макс.“/„мин.“. Wo Platz ist, ausschreiben. |
| Einheiten | Wie im bulgarischen Windows-Explorer: „КБ“, „МБ“, „ГБ“; Zeit „мин“, „сек“ (ohne Punkt), Stunde „ч“. |
| Tastennamen | Wie im bulgarischen Windows: Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, Tab bleiben englisch; Leertaste „интервал“; Pfeiltasten „стрелка наляво/надясно/нагоре/надолу“. Kombinationen ohne Leerzeichen „Ctrl+B“ (mit Leerzeichen nur, wenn das Original sie hat). Im Fließtext „клавиша Enter“. |
| KI erzeugt etwas | „генерирай“ („Генерирай флаш карти“, Status „Генериране…“) |
| Benutzer legt etwas an | „създай“ („Създай профил“) |
| Erneut durch die KI | „Генерирай отново“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › ☰ usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen, `select`-Schlüssel und `'…'`-Regeln wie im Original. Apostroph nur typografisch ’ (U+2019); im Bulgarischen kommt es praktisch nicht vor. Ein gerades ' vor { } # würde den Text als ICU-Literal verschlucken. |

### Tasten

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Интервал | im Fließtext „клавиша за интервал“ |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | Стрелка наляво/надясно | |
| Doppelklick | double-click | двукратно щракване | Anweisung: „Щракнете двукратно“ |
| Mausrad | mouse wheel | колелце на мишката | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Nicht flektieren; bei Bedarf mit Gattungswort: „в приложението StudyScope“, „в Word“, „услугата Tavily“.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („PDF файл“, „експорт в PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „Credit“ von Tavily (als „кредит“ nur im Fließtext).

### Allgemeine Oberfläche

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Настройки | |
| Profil | profile | профил | |
| Profil / Thema | Profile / topic | Профил / тема | Beschriftung der Profilauswahl |
| Themengebiet | subject area | област | |
| Neues Profil… | New profile… | Нов профил… | |
| Datei öffnen… | Open file… | Отвори файл… | |
| Hilfe | Help | Помощ | |
| Über StudyScope | About StudyScope | За StudyScope | wie „За програмата“ bei Microsoft |
| StudyScope unterstützen | Support StudyScope | Подкрепете StudyScope | |
| Anwendung schließen | Exit | Изход | |
| Reiter | tab | раздел | |
| Zoom (der Oberfläche) | zoom | мащаб | „Мащаб на интерфейса“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Увеличи / Намали | |
| Standardgröße | default size | размер по подразбиране | Knopf „По подразбиране“ |
| » Mehr | » More | » Още | Überlaufmenü der Reiter |
| Seitenleiste | sidebar | странична лента | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Свий/разгъни страничната лента | |
| Statusleiste | status bar | лента на състоянието | |
| Menü | menu | меню | |
| Fenster | window | прозорец | |
| Vollbild | full screen | цял екран | |
| Vortragsmodus | presentation mode | режим на презентация | |
| Ansicht | view | изглед | |
| Abschnitt | section | раздел | in den Einstellungen |
| Darstellung | Appearance | Външен вид | |
| Farbschema | Color scheme | Цветова схема | |
| Hell / Dunkel / System | Light / Dark / System | Светла / Тъмна / Системна | bezogen auf „схема“ (feminin); „Wie System“ → „Като системата“ |
| Zurzeit: | Currently: | В момента: | |
| Sprache | Language | Език | |
| Oberfläche | interface | интерфейс | |
| Profil „Standard“ (Anzeige) | Default | По подразбиране | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse (Ergebnissprache) | AI output language | Език на резултатите от ИИ | „Wie Oberfläche“ → „Като интерфейса“, „Wie Unterlagen“ → „Като материалите“ |
| Übersetzungsfehler melden | Report a translation error | Съобщи за грешка в превода | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Запиши | |
| Abbrechen | Cancel | Отказ | Windows-Standard |
| Schließen | Close | Затвори | |
| Übernehmen | Apply | Приложи | |
| Löschen | Delete | Изтрий | |
| Umbenennen | Rename | Преименувай | |
| Bearbeiten | Edit | Редактирай | |
| Hinzufügen | Add | Добави | |
| Exportieren / Export | Export | Експортирай / Експорт | Knopf / Abschnitt |
| Drucken / PDF | Print / PDF | Печат / PDF | |
| Kopieren | Copy | Копирай | |
| Senden | Send | Изпрати | |
| Erneut versuchen | Try again | Опитай отново | |
| Weiter / Zurück | Next / Back | Напред / Назад | |
| Fertig | Done | Готово | |
| Alle an / Alle aus | Select all / Clear all | Всички / Нито един | kurz, Seitenleiste |
| Aufklappen / Zuklappen | Expand / Collapse | Разгъни / Свий | |
| Im Browser öffnen | Open in browser | Отвори в браузъра | |
| Meldung schließen | Dismiss message | Затвори съобщението | |
| Technische Details | Technical details | Технически подробности | |

### Meldungen

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Забележка | |
| Tipp | Tip | Съвет | |
| Warnung | Warning | Предупреждение | |
| Fehler | Error | Грешка | |
| Fehler beim … | Could not … | Неуспешно … / … не може да се … | „Файлът не може да бъде записан: {error}“ |
| … wurde abgebrochen. | … was canceled. | … е отменено. | passiv, geschlechtsneutral |
| … erfolgreich gespeichert | … saved | … е записан(о) | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Изберете поне един документ вляво. | |
| nicht verfügbar | not available | не е налично / недостъпно | Form nach Bezugswort |

### KI-Anbindung

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| KI | AI | ИИ | „изкуствен интелект“, wie bei Microsoft bg; unveränderlich („модел на ИИ“) |
| KI-Modell | AI model | модел на ИИ | |
| Chat-KI | chat AI | ИИ за чата | |
| Anbieter | provider | доставчик | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Симулиран ИИ (тестов режим) | |
| Lokal | local | локално | „Ollama (локално)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Персонализиран (съвместим с OpenAI) | |
| API-Schlüssel | API key | API ключ | |
| Endpunkt / Server-Adresse | endpoint / server URL | крайна точка / адрес на сървъра | |
| Modelle suchen | Find models | Намери модели | lokale Dienste |
| Modelle online abrufen | Fetch models online | Извлечи модели онлайн | Cloud-Dienste |
| Speichern & Verbinden | Save & connect | Запиши и свържи | |
| Verbindung testen | Test connection | Тествай връзката | |
| Zeitüberschreitung | timeout | изтекло време за изчакване | |
| Kontingent | quota | квота | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope мисли… | |
| Antwortet … | Answering… | Отговаря… | |
| Schlüsselbund (Linux) | keyring | ключодържател | wie im bulgarischen GNOME – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | документ / документи | Zählform „3 документа“ |
| aktivierte / angehakte Dokumente | selected documents | избрани документи | |
| fehlt (Datei nicht gefunden) | missing | липсва | |
| Unterlagen | materials | материали | „въз основа на моите материали“ |
| Textstelle(n) | passage(s) | откъс / откъси | Zählform „3 откъса“ |
| Auszüge | excerpts | откъси | wie Textstelle |
| Quelle / Quelldokumente | source / source documents | източник / изходни документи | |
| Chat & Fragen | Chat & questions | Чат и въпроси | Reitername |
| Gesprächsverlauf | conversation history | история на разговора | |
| Chat-Protokoll | chat log | запис на чата | |
| Sie / Assistent (KI) | You / Assistant (AI) | Вие / Асистент (ИИ) | Rollenanzeige |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Полезно / Неполезно | |

### Lernen

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Флаш карти | in bulgarischer Lernsoftware üblich |
| Karteikarte(n) | flashcard(s) | флаш карта / флаш карти | kurz auch „карта/карти“, wenn eindeutig |
| Stapel | deck | тесте | „тесте флаш карти“ |
| Lernstand | learning progress | напредък | |
| Vorderseite / Rückseite | front / back | лице / гръб | |
| Umdrehen | Flip | Обърни | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Знам / Не знам | Präsens, geschlechtsneutral |
| Mindmap | mind map | мисловна карта | Reiter „Мисловна карта“ |
| Ast / Hauptast | branch / main branch | клон / основен клон | |
| Knoten | node | възел | |
| Thema / Unterthema | topic / subtopic | тема / подтема | |
| Im Chat erklären lassen | Explain in chat | Обясни в чата | |
| Präsentation | presentation | презентация | |
| Folie(n) | slide(s) | слайд / слайдове | Zählform „3 слайда“ |
| Titelfolie | title slide | заглавен слайд | |
| Stichpunkt(e) | bullet point(s) | точка / точки | |
| Sprechernotizen | speaker notes | бележки на презентатора | wie PowerPoint bg |
| Quiz | quiz | тест | Plural тестове, Zählform „3 теста“ |
| Frage / Antwort | question / answer | въпрос / отговор | Zählform „3 въпроса“ |
| Fragenpool | question pool | набор от въпроси | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | един верен отговор / няколко верни отговора | |
| Wahr / Falsch | True / False | Вярно / Невярно | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Правилно / Грешно | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | режим за упражнение / режим на изпит | |
| Falsche wiederholen | Retry incorrect | Повтори грешните | |
| Ergebnis / Verlauf | result / history | резултат / история | |

### Datentabelle und Bericht

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | таблица с данни | Reiter „Таблица с данни“ |
| Zeile / Spalte | row / column | ред / колона | Zählform „3 реда“ |
| Zelle | cell | клетка | |
| Kopfzeile | header row | заглавен ред | |
| Sortieren / Filter | sort / filter | сортиране / филтър | |
| Weitere Zeilen ergänzen | Add more rows | Добави още редове | |
| Vorlage | template | шаблон | |
| Zeitleiste | timeline | времева линия | Vorlage |
| Bericht(e) | report(s) | доклад / доклади | Zählform „3 доклада“; „доклад“ = schriftliche Ausarbeitung (Schule/Uni) |
| Studio-Inhalte einbetten | Embed studio content | Вграждане на съдържание от студиото | |
| Zusammenfassung | summary | резюме | |
| Begriffe / Glossar | terms / glossary | понятия / речник | |
| Merksatz | key takeaway | за запомняне | Überschrift „За запомняне“ |
| Selbsttest | self-test | самопроверка | |
| Eigene Vorgabe | Custom instructions | Собствени указания | Vorlage |
| Ihre Vorgabe | Your instructions | Вашите указания | Eingabefeld |
| Quelle (Spalte) | source | Източник | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Въз основа на: … | |
| Lernübersicht | Study guide | Учебно ръководство | Berichtsvorlage |
| Zusammenfassung / Briefing | Summary / briefing | Резюме / брифинг | Berichtsvorlage |
| Eingebettet | Embedded | Вградено | |
| Wiederholung (doppelte Zeile) | duplicate | дубликат | |

### Audio und Video

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | аудио резюме | |
| Sprachausgabe | Text-to-speech | Синтез на реч | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | системен глас | |
| Offline-Stimme | offline voice | офлайн глас | „Настрой офлайн глас“, „Управление на офлайн гласа“ |
| Stimme / Stimmen | voice / voices | глас / гласове | Zählform „2 гласа“ |
| Sprecher / Sprecherin | speaker / narrator | говорител / говорителка | „Sprecherin“ → Anzeige „Говорителка“ |
| Moderatorin / Experte | host / expert | водеща / експерт | Anzeige „Водеща“ / „Експерт“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Резюме / Подкаст разговор / Кратък брифинг | nur Anzeige |
| kurz / mittel / lang | short / medium / long | кратко / средно / дълго | |
| Schwerpunkt | focus | акцент | |
| Skript | script | сценарий | |
| Beitrag | episode | епизод | |
| Abschnitt (Skript) | segment | сегмент | |
| Audiodatei | audio file | аудиофайл | |
| Tonspur | audio track | аудиозапис / звукова пътечка | |
| Wiedergabe / Abspielen | playback / play | възпроизвеждане / пусни | |
| Tempo | speed | скорост | |
| Erklärvideo | explainer video | обяснително видео | |
| Videoübersicht | video overview | видео обзор | |
| Szene(n) | scene(s) | сцена / сцени | |
| Sprechtext(e) | narration | текст за озвучаване | |
| vertont | narrated | озвучено | |
| zusammensetzen (Audio) | combine | обедини | |
| veraltet | outdated | остаряло | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | оценка / продължителност / цена | |
| Einführungspreis | introductory price | промоционална цена | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region | Settings › Time & language › Language & region | Настройки › Час и език › Език и регион | Windows 11 bg – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Час и език › Говор › Управление на гласовете › Добавяне на гласове | bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | „Преобразуване на текст в говор“ | Name der Sprachfunktion in Windows bg – bitte prüfen |
| kostenlose Stufe | free tier | безплатно ниво | Gemini |
| Audiodatei erzeugen | Generate audio file | Генерирай аудиофайл | |
| Audio zusammensetzen | Combine audio | Обедини аудиото | |
| pausiert | paused | на пауза | |

### Installationsprogramm

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | инсталационна програма / съветник | Fenstertitel „Инсталиране на StudyScope“ (wie bei Microsoft-Installern) |
| Installationsordner / Zielordner | installation folder / destination folder | папка за инсталиране / целева папка | |
| Standardordner | default folder | папка по подразбиране | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | пряк път в менюто „Старт“ / на работния плот | |
| Eintrag im Anwendungsmenü | application menu entry | запис в менюто с приложения | Linux |
| Benutzerdaten | user data | потребителски данни | |
| Neuinstallation / Update | new installation / update | нова инсталация / актуализация | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Инсталирай / Актуализирай / Деинсталирай | Knöpfe |
| Fertig stellen | Finish | Готово | letzter Schritt |
| StudyScope deinstallieren | Uninstall StudyScope | Деинсталиране на StudyScope | |
| Endgültig löschen | Delete permanently | Изтрий окончателно | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Настройки → Приложения → Инсталирани приложения | Windows 11 bg – bitte prüfen |
| Entwickler-Build | developer build | версия за разработчици | |

### Exporte

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Съдържание | |
| F: / A: | Q: / A: | В: / О: | Въпрос / Отговор |
| Lösung / Lösungen | Solution / Solutions | Решение / Решения | |
| Prüfen | Check | Провери | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Правилно! / За съжаление, грешно. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (верни са няколко отговора) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Разгъни всички / Свий всички | |
| Alle umdrehen | Flip all | Обърни всички | |
| Erstellt mit StudyScope | Created with StudyScope | Създадено със StudyScope | „със“ vor с-/з-Anlaut |
| erstellt am … | created … | създадено на … | |
| Quellen: … | Sources: … | Източници: … | |
| vertont mit … | narrated with … | озвучено с … | |
| mit Ton / ohne Ton | with sound / without sound | със звук / без звук | |
| Sprechtexte je Folie | Narration per slide | Текст за озвучаване по слайдове | |
| Vorige / Nächste Folie | Previous / Next slide | Предишен / Следващ слайд | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | „StudyScope Въпрос“ | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | „Заглавие“, „Долен колонтитул“, „Номер на слайд“ | wie im bulgarischen PowerPoint |

### Websuche

| Deutsch | Englisch | Bulgarisch | Hinweis |
|---|---|---|---|
| Websuche | web search | уеб търсене | Abschnitt „🌐 Уеб търсене“ |
| Suchdienst | search provider | услуга за търсене | |
| Kein Suchdienst | No search provider | Без услуга за търсене | |
| Auch im Internet suchen | Also search the web | Търси и в интернет | |
| Treffer (der Suche) | result(s) | резултат / резултати | Zählform „3 резултата“ |
| Web-Quelle | web source | уеб източник | |
| Suchanfrage | search query | заявка за търсене | |
| Instanz (SearXNG) | instance | инстанция | „Адрес на инстанцията SearXNG“ |
| Metasuchmaschine | metasearch engine | метатърсачка | |
| Kontingent / Monatskontingent | quota / monthly quota | квота / месечна квота | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | лимит на разходите (pay-as-you-go) | |
| Credit | credit | кредит | Zählform „3 кредита“ |
| Schlüssel holen | Get a key | Вземи ключ | „Вземи ключ от Tavily“ |
| Suchindizes Dritter | third-party search indexes | индекси за търсене на трети страни | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Да се включи ли уеб търсенето? / Разбрах, включи | |
| Web an | Web on | Уеб вкл. | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Материали: / Уеб: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Няма резултати от уеб | |
| Websuche nicht verfügbar | Web search unavailable | Уеб търсенето не е налично | |
| Quellen: | Sources: | Източници: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | достъп (проверка) | „Проверка на достъпа до Tavily…“ |
| Trotzdem speichern | Save anyway | Запиши въпреки това | |
| Nicht gespeichert: … | Not saved: … | Не е записано: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | записано, но непроверено | |
| Tavily-Konto öffnen | Open Tavily account | Отвори акаунта в Tavily | |
| Einstellungen der Websuche | Web search settings | Настройки на уеб търсенето | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Отвори настройките | |
| Im Internet suchen nach | Search the web for | Търси в интернет: | Suchfeld Datentabelle/Bericht |
| Suchtext | search text | текст за търсене | |
| Web: Titel | Web: title | Web: заглавие | „Web:“ in allen Sprachen gleich |
| Quellen aus dem Internet | Sources from the web | Източници от интернет | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | извлечено на … | |
| Websuche nach „…“ | Web search for “…” | Уеб търсене за „…“ | |
