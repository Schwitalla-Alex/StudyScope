## Ukrainisch (uk)

Verbindliche Begriffe und Regeln für die ukrainische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus dem Deutschen (Bedeutung) und dem Englischen (Knappheit). Eigenständig aus dem Deutschen/Englischen übersetzt, nicht über das Russische – keine Russizismen („настройки“, „на протязі“, „приймати участь“, „співпадати“ u. Ä.).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede „ви“ (2. Person Plural), wie im Microsoft-Styleguide für Ukrainisch und in Windows 11/Office („Виберіть файл“, „Ваші матеріали“). Pronomen mitten im Satz **klein** („ваші матеріали“, „ваш ключ“), Großschreibung „Ви“ nur in Briefen – nicht in Software. Wo es geht, unpersönlich formulieren („Файл збережено.“, „Не вдалося відкрити файл.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer („ви зберегли“ ist zwar neutral, aber „ви вибрали/вибрала“ vermeiden wir ohnehin): unpersönliche Formen auf -но/-то („збережено“, „скасовано“, „видалено“, „призупинено“) oder Präsens/Imperativ. Kein Gendern mit Schrägstrich. |
| Fälle (Deklination) | Ukrainisch hat sieben Fälle. Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) nur an Stellen, an denen der Nominativ stehen kann: Doppelpunkt, Apposition mit Bezugswort oder Anführungszeichen: „Файл: {name}“, „Видалити профіль «{name}»?“, „у програмі StudyScope“. Produktnamen werden nicht dekliniert („у StudyScope“, „через Tavily“). |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften, Reiter und Beschriftungen („Відкрити файл…“, „Перевірити з’єднання“). „інтернет“ klein (Правопис 2019). Monate und Wochentage klein. |
| Knöpfe und Menübefehle | **Infinitiv**, wie in Windows/Office auf Ukrainisch („Зберегти“, „Скасувати“, „Видалити“, „Відкрити файл…“, „Створити картки“). Anweisungen im Fließtext im Imperativ Plural („Виберіть…“, „Натисніть…“, „Спробуйте ще раз.“). Überschriften und Abschnitte als Substantiv („Налаштування“, „Вигляд“, „Експорт“), laufende Vorgänge als Verbalsubstantiv („Збереження…“, „Створення відповіді…“). Fragen in Dialogtiteln mit Infinitiv: „Видалити профіль?“, „Увімкнути пошук в інтернеті?“. |
| Anführungszeichen | «…» (Ялинки, U+00AB/U+00BB), verschachtelt „…“ (U+201E/U+201C). Keine geraden "…" im sichtbaren Text. |
| Apostroph | Teil der Rechtschreibung (з’єднання, комп’ютер, м’який, пам’ять): immer ’ (U+2019), nie das gerade ' – ein gerades ' vor { } # würde den Text als ICU-Literal verschlucken. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?`. Gedankenstrich als Halbgeviertstrich mit Leerzeichen („StudyScope – довідка“). Zahl und Einheit mit (geschütztem) Leerzeichen („5 МБ“, „3 с“). Prozent ohne Leerzeichen („50%“, CLDR uk). |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort ohne Leerzeichen. |
| Zahlen | Über die Kultur uk-UA: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen („1 000“). Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR uk) | Kategorien `one`/`few`/`many`/`other`, alle vier angeben, nie `=1` statt `one`. `one` = 1, 21, 31 … außer 11 („1 слайд“, „21 слайд“). `few` = Endziffer 2–4 außer 12–14 („2 слайди“). `many` = 0, 5–20, 25–30 … sowie 11–14 („5 слайдів“, „11 слайдів“). `other` = Brüche (Genitiv Singular: „1,5 слайда“). Beispiel: `{count, plural, one {# слайд} few {# слайди} many {# слайдів} other {# слайда}}`. Auch Verben/Partizipien richten sich nach der Zahl („Додано 1 картку“, „Додано 3 картки“, „Додано 5 карток“) – die ganze Phrase in jede Kategorie schreiben. |
| Abkürzungen | z. B. → „напр.“, ca. → „бл.“/„приблизно“, ggf. → „за потреби“, inkl. → „включно з“, usw. → „тощо“, d. h. → „тобто“, max./min. → „макс.“/„мін.“. Lieber ausschreiben, wo Platz ist. |
| Einheiten | Wie im ukrainischen Explorer: Б, КБ, МБ, ГБ; Zeit: с, хв, год. |
| Tastennamen | Wie im ukrainischen Windows: Ctrl, Shift, Alt, Enter, Esc, Delete, Home, End, Page Up, Page Down, Tab bleiben lateinisch; „Пробіл“ für die Leertaste; Pfeiltasten „Стрілка вліво/вправо/вгору/вниз“. Tastenkombinationen wie im Original („Ctrl+B“; mit Leerzeichen nur, wenn der Ausgangstext sie hat). |
| KI erzeugt etwas | „створити“ („Створити картки“, Status „Створення…“); „згенерувати“ nur, wo „створити“ missverständlich wäre (Benutzer legt selbst an). |
| Benutzer legt etwas an | „створити“ („Створити профіль“) – Kontext klärt es; bei Doppeldeutigkeit „Додати“. |
| Erneut durch die KI | „Створити повторно“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original; `select`-Schlüssel unverändert. |

### Tasten

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Пробіл | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | im Fließtext „клавіша Delete“ |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | Стрілка вліво/вправо | |
| Doppelklick | double-click | подвійне клацання | Anweisung: „Двічі клацніть“ |
| Mausrad | mouse wheel | коліщатко миші | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint. Nicht deklinieren; bei Bedarf mit Gattungswort: „у програмі StudyScope“, „у Word“, „служба Tavily“.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („файл PDF“, „експорт у PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „Credit“ von Tavily (als „кредит“ im Fließtext erklärt).

### Allgemeine Oberfläche

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Налаштування | App-eigene Einstellungen; Windows-App „Параметри“ nur in Windows-Pfaden |
| Profil | profile | профіль | |
| Profil / Thema | Profile / topic | Профіль / тема | |
| Themengebiet | subject area | галузь | |
| Neues Profil… | New profile… | Новий профіль… | |
| Datei öffnen… | Open file… | Відкрити файл… | |
| Hilfe | Help | Довідка | wie Windows |
| Über StudyScope | About StudyScope | Про StudyScope | |
| StudyScope unterstützen | Support StudyScope | Підтримати StudyScope | |
| Anwendung schließen | Exit | Вийти | |
| Reiter | tab | вкладка | |
| Zoom (der Oberfläche) | zoom | масштаб | |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Збільшити / Зменшити | |
| Standardgröße | default size | стандартний розмір | |
| » Mehr | » More | » Більше | |
| Seitenleiste | sidebar | бічна панель | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Згорнути/розгорнути бічну панель | |
| Statusleiste | status bar | рядок стану | wie Windows |
| Menü | menu | меню | |
| Fenster | window | вікно | |
| Vollbild | full screen | повноекранний режим | kurz „На весь екран“ |
| Vortragsmodus | presentation mode | режим доповіді | |
| Ansicht | view | подання / вигляд | |
| Abschnitt | section | розділ | |
| Darstellung | Appearance | Вигляд | |
| Farbschema | Color scheme | Колірна схема | |
| Hell / Dunkel / System | Light / Dark / System | Світла / Темна / Як у системі | bezogen auf „схема“ (feminin) |
| Zurzeit: | Currently: | Зараз: | |
| Sprache | Language | Мова | |
| Oberfläche | interface | інтерфейс | |
| Profil „Standard“ (Anzeige) | Default | Стандартний | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse | AI output language | Мова результатів ШІ | „Wie Oberfläche“ → „Як інтерфейс“, „Wie Unterlagen“ → „Як у матеріалах“ |
| Übersetzungsfehler melden | Report a translation error | Повідомити про помилку перекладу | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Зберегти | |
| Abbrechen | Cancel | Скасувати | |
| Schließen | Close | Закрити | |
| Übernehmen | Apply | Застосувати | |
| Löschen | Delete | Видалити | |
| Umbenennen | Rename | Перейменувати | |
| Bearbeiten | Edit | Редагувати | |
| Hinzufügen | Add | Додати | |
| Exportieren / Export | Export | Експортувати / Експорт | |
| Drucken / PDF | Print / PDF | Друк / PDF | |
| Kopieren | Copy | Копіювати | |
| Senden | Send | Надіслати | |
| Erneut versuchen | Try again | Спробувати ще раз | |
| Weiter / Zurück | Next / Back | Далі / Назад | |
| Fertig | Done | Готово | |
| Alle an / Alle aus | Select all / Clear all | Усі / Жодного | kurz (Lehre aus Welle 1) |
| Aufklappen / Zuklappen | Expand / Collapse | Розгорнути / Згорнути | |
| Im Browser öffnen | Open in browser | Відкрити в браузері | |
| Meldung schließen | Dismiss message | Закрити повідомлення | |
| Technische Details | Technical details | Технічні подробиці | |

### Meldungen

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Примітка | |
| Tipp | Tip | Порада | |
| Warnung | Warning | Попередження | |
| Fehler | Error | Помилка | |
| Fehler beim … | Could not … | Не вдалося … | „Не вдалося зберегти файл: {0}“ |
| … wurde abgebrochen. | … was canceled. | … скасовано. | unpersönlich |
| … erfolgreich gespeichert | … saved | … збережено | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Виберіть ліворуч принаймні один документ. | |
| nicht verfügbar | not available | недоступно | Form nach Bezugswort |

### KI-Anbindung

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| KI | AI | ШІ | „штучний інтелект“, in ukrainischer Software üblich; unveränderlich |
| KI-Modell | AI model | модель ШІ | |
| Chat-KI | chat AI | ШІ чату | |
| Anbieter | provider | постачальник | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Імітація ШІ (тестовий режим) | |
| Lokal | local | локально | „Ollama (локально)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Власний (сумісний з OpenAI) | |
| API-Schlüssel | API key | ключ API | |
| Endpunkt / Server-Adresse | endpoint / server URL | кінцева точка / адреса сервера | |
| Modelle suchen | Find models | Знайти моделі | |
| Modelle online abrufen | Fetch models online | Отримати моделі онлайн | |
| Speichern & Verbinden | Save & connect | Зберегти й підключити | |
| Verbindung testen | Test connection | Перевірити з’єднання | |
| Zeitüberschreitung | timeout | час очікування минув | |
| Kontingent | quota | квота | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope думає… | |
| Antwortet … | Answering… | Створення відповіді… | |
| Schlüsselbund (Linux) | keyring | в’язка ключів | wie im ukrainischen GNOME (Seahorse „Паролі та ключі“) – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | документ / документи | документ / документи / документів |
| aktivierte / angehakte Dokumente | selected documents | позначені документи | |
| fehlt (Datei nicht gefunden) | missing | файл відсутній | |
| Unterlagen | materials | матеріали | „на основі моїх матеріалів“ |
| Textstelle(n) | passage(s) | фрагмент / фрагменти | фрагмент / фрагменти / фрагментів |
| Auszüge | excerpts | уривки | |
| Quelle / Quelldokumente | source / source documents | джерело / вихідні документи | |
| Chat & Fragen | Chat & questions | Чат і запитання | Reitername |
| Gesprächsverlauf | conversation history | історія розмови | |
| Chat-Protokoll | chat log | журнал чату | |
| Sie / Assistent (KI) | You / Assistant (AI) | Ви / Асистент (ШІ) | Rollenanzeige |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Корисно / Некорисно | |

### Lernen

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Картки | |
| Karteikarte(n) | flashcard(s) | картка / картки | картка / картки / карток |
| Stapel | deck | колода | „колода карток“ |
| Lernstand | learning progress | прогрес навчання | |
| Vorderseite / Rückseite | front / back | лицьовий бік / зворотний бік | |
| Umdrehen | Flip | Перевернути | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Знаю / Не знаю | Präsens (Vergangenheit wäre geschlechtsabhängig) |
| Mindmap | mind map | інтелект-карта | Reiter „Інтелект-карта“; інтелект-карта / -карти / -карт |
| Ast / Hauptast | branch / main branch | гілка / головна гілка | |
| Knoten | node | вузол | |
| Thema / Unterthema | topic / subtopic | тема / підтема | |
| Im Chat erklären lassen | Explain in chat | Пояснити в чаті | |
| Präsentation | presentation | презентація | |
| Folie(n) | slide(s) | слайд / слайди | слайд / слайди / слайдів |
| Titelfolie | title slide | титульний слайд | |
| Stichpunkt(e) | bullet point(s) | пункт / пункти | |
| Sprechernotizen | speaker notes | нотатки доповідача | wie PowerPoint |
| Quiz | quiz | тест | тест / тести / тестів |
| Frage / Antwort | question / answer | запитання / відповідь | |
| Fragenpool | question pool | набір запитань | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | одна відповідь / кілька відповідей | |
| Wahr / Falsch | True / False | Правда / Неправда | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Правильно / Неправильно | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | режим навчання / режим іспиту | |
| Falsche wiederholen | Retry incorrect | Повторити помилкові | |
| Ergebnis / Verlauf | result / history | результат / історія | |

### Datentabelle und Bericht

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | таблиця даних | |
| Zeile / Spalte | row / column | рядок / стовпець | |
| Zelle | cell | клітинка | wie Excel |
| Kopfzeile | header row | рядок заголовків | |
| Sortieren / Filter | sort / filter | сортувати / фільтр | |
| Weitere Zeilen ergänzen | Add more rows | Додати ще рядки | |
| Vorlage | template | шаблон | |
| Zeitleiste | timeline | хронологія | |
| Bericht(e) | report(s) | звіт / звіти | звіт / звіти / звітів |
| Studio-Inhalte einbetten | Embed studio content | Вбудувати вміст студії | |
| Zusammenfassung | summary | підсумок | |
| Begriffe / Glossar | terms / glossary | терміни / глосарій | |
| Merksatz | key takeaway | варто запам’ятати | Überschrift „Варто запам’ятати“ |
| Selbsttest | self-test | самоперевірка | |
| Eigene Vorgabe | Custom instructions | Власні інструкції | |
| Ihre Vorgabe | Your instructions | Ваші інструкції | |
| Quelle (Spalte) | source | Джерело | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | На основі: … | |
| Lernübersicht | Study guide | Посібник для навчання | |
| Zusammenfassung / Briefing | Summary / briefing | Підсумок / брифінг | |
| Eingebettet | Embedded | Вбудовано | |
| Wiederholung (doppelte Zeile) | duplicate | дублікат | |

### Audio und Video

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | аудіопідсумок | |
| Sprachausgabe | Text-to-speech | Озвучення | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | системний голос | |
| Offline-Stimme | offline voice | офлайн-голос | „Налаштувати офлайн-голос“, „Керувати офлайн-голосом“ |
| Stimme / Stimmen | voice / voices | голос / голоси | |
| Sprecher / Sprecherin | speaker / narrator | диктор / дикторка | Anzeige „Дикторка“ |
| Moderatorin / Experte | host / expert | ведуча / експерт | Geschlecht wie im Original |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Підсумок / Розмова-подкаст / Короткий брифінг | nur Anzeige |
| kurz / mittel / lang | short / medium / long | коротка / середня / довга | bezogen auf „тривалість“ |
| Schwerpunkt | focus | основна тема | |
| Skript | script | сценарій | |
| Beitrag | episode | випуск | |
| Abschnitt (Skript) | segment | фрагмент | |
| Audiodatei | audio file | аудіофайл | |
| Tonspur | audio track | звукова доріжка | |
| Wiedergabe / Abspielen | playback / play | відтворення / відтворити | |
| Tempo | speed | швидкість | |
| Erklärvideo | explainer video | пояснювальне відео | |
| Videoübersicht | video overview | відеоогляд | |
| Szene(n) | scene(s) | сцена / сцени | сцена / сцени / сцен |
| Sprechtext(e) | narration | текст диктора | |
| vertont | narrated | озвучено | |
| zusammensetzen (Audio) | combine | об’єднати | |
| veraltet | outdated | застаріле | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | оцінка / тривалість / вартість | |
| Einführungspreis | introductory price | вступна ціна | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Параметри › Час і мова › Мова й регіон › Параметри мови | Windows 11 uk – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Час і мова › Мовлення › Керування голосами › Додати голоси | bitte prüfen |
| „Sprachausgabe“ bzw. „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | «Перетворення тексту на мовлення» | bitte prüfen |
| kostenlose Stufe | free tier | безкоштовний рівень | Gemini |
| Audiodatei erzeugen | Generate audio file | Створити аудіофайл | |
| Audio zusammensetzen | Combine audio | Об’єднати аудіо | |
| pausiert | paused | призупинено | |

### Installationsprogramm

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | інсталятор / майстер | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | папка інсталяції / цільова папка | |
| Standardordner | default folder | стандартна папка | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | ярлик у меню «Пуск» / ярлик на робочому столі | |
| Eintrag im Anwendungsmenü | application menu entry | пункт у меню програм | Linux |
| Benutzerdaten | user data | дані користувача | |
| Neuinstallation / Update | new installation / update | нова інсталяція / оновлення | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Інсталювати / Оновити / Видалити | wie Windows uk („Інстальовані програми“, „Видалити“) |
| Fertig stellen | Finish | Завершити | |
| Fertig (Schritt) | Done | Готово | |
| StudyScope deinstallieren | Uninstall StudyScope | Видалити StudyScope | |
| Endgültig löschen | Delete permanently | Видалити остаточно | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Параметри → Програми → Інстальовані програми | Windows 11 uk – bitte prüfen |
| Entwickler-Build | developer build | збірка для розробників | |
| „… %“ | „…%“ | „…%“ | CLDR uk ohne Leerzeichen |

### Exporte

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Зміст | |
| F: / A: | Q: / A: | З: / В: | Запитання / Відповідь |
| Lösung / Lösungen | Solution / Solutions | Розв’язок / Розв’язки | bei Quiz „Відповідь/Відповіді“ wo passender |
| Prüfen | Check | Перевірити | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Правильно! / На жаль, неправильно. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (правильних відповідей кілька) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Розгорнути все / Згорнути все | |
| Alle umdrehen | Flip all | Перевернути всі | |
| Erstellt mit StudyScope | Created with StudyScope | Створено в StudyScope | |
| erstellt am … | created … | створено … | |
| Quellen: … | Sources: … | Джерела: … | |
| vertont mit … | narrated with … | озвучено: … | |
| mit Ton / ohne Ton | with sound / without sound | зі звуком / без звуку | |
| Sprechtexte je Folie | Narration per slide | Текст диктора до слайдів | |
| Vorige / Nächste Folie | Previous / Next slide | Попередній слайд / Наступний слайд | |
| Leertaste / Pos1 / Ende | Space / Home / End | Пробіл / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | «StudyScope Запитання» | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | «Заголовок», «Нижній колонтитул», «Номер слайда» | wie im ukrainischen PowerPoint |

### Websuche

| Deutsch | Englisch | Ukrainisch | Hinweis |
|---|---|---|---|
| Websuche | web search | пошук в інтернеті | Abschnitt „🌐 Пошук в інтернеті“ |
| Suchdienst | search provider | пошукова служба | |
| Kein Suchdienst | No search provider | Без пошукової служби | |
| Auch im Internet suchen | Also search the web | Шукати також в інтернеті | |
| Treffer (der Suche) | result(s) | результат / результати | результат / результати / результатів |
| Web-Quelle | web source | вебджерело | |
| Suchanfrage | search query | пошуковий запит | |
| Instanz (SearXNG) | instance | екземпляр | „Адреса екземпляра SearXNG“ |
| Metasuchmaschine | metasearch engine | метапошукова система | |
| Kontingent / Monatskontingent | quota / monthly quota | квота / місячна квота | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | ліміт витрат (pay-as-you-go) | |
| Credit | credit | кредит | Tavily-Einheit |
| Schlüssel holen | Get a key | Отримати ключ | |
| Suchindizes Dritter | third-party search indexes | сторонні пошукові індекси | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Увімкнути пошук в інтернеті? / Зрозуміло, увімкнути | |
| Web an | Web on | Веб увімк. | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Матеріали: / Веб: | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Немає результатів з інтернету | |
| Websuche nicht verfügbar | Web search unavailable | Пошук в інтернеті недоступний | |
| Zugang (prüfen) | access (check) | доступ (перевірка) | |
| Trotzdem speichern | Save anyway | Усе одно зберегти | |
| Nicht gespeichert: … | Not saved: … | Не збережено: … | |
| Tavily-Konto öffnen | Open Tavily account | Відкрити обліковий запис Tavily | |
| Einstellungen der Websuche | Web search settings | Налаштування пошуку в інтернеті | |
| Im Internet suchen nach | Search the web for | Шукати в інтернеті: | |
| Web: Titel | Web: title | Web: назва | „Web:“ in Exporten/Quellspalte unverändert |
| Quellen aus dem Internet | Sources from the web | Джерела з інтернету | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | отримано … | |
| Websuche nach „…“ | Web search for “…” | Пошук в інтернеті: «…» | |
