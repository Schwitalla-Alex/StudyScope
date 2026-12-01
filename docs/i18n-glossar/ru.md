## Russisch (ru)

Verbindliche Begriffe und Regeln für die russische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus dem Deutschen und dem Englischen (Bedeutung des Deutschen, Knappheit des Englischen).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Höfliche Anrede „вы“ wie im Microsoft-Styleguide für Russisch und in Windows 11/Office: Imperativ Plural („Выберите файл“, „Сохраните изменения“). „вы/ваш“ mitten im Satz **klein** (Microsoft-Konvention, Großschreibung „Вы“ nur in Briefen). Pronomen nur wo nötig; oft unpersönlich („Файл сохранен.“, „Не удалось открыть файл.“). |
| Geschlechtsneutralität | Keine Vergangenheitsformen mit Bezug auf den Benutzer („вы сохранили“ ist neutral, aber „вы выбрали/выбрала“ vermeiden – Plural „вы …-ли“ ist geschlechtsneutral und erlaubt). Bevorzugt Partizip/Passiv auf das Objekt bezogen („Профиль удален“, „Отменено“). Kein Gendern mit Schrägstrich. |
| Fälle (Deklination) | Platzhalter mit Namen (`{name}`, `{file}`, `{title}`) nur an Stellen, die den Nominativ erlauben: Doppelpunkt, Gattungswort, Anführungszeichen („Файл: {name}“, „Удалить профиль «{name}»?“, „в приложении StudyScope“). Produktnamen werden nicht dekliniert. |
| Groß-/Kleinschreibung | Satzanfangs-Großschreibung für Knöpfe, Menüs, Überschriften, Reiter. Großgeschrieben nur Satzanfang und Eigennamen. „интернет“ klein. Monate und Wochentage klein. |
| Knöpfe und Menübefehle | Imperativ Plural bzw. Infinitiv wie in Windows/Office: Knöpfe meist Infinitiv-/Imperativform nach Microsoft („Сохранить“, „Отмена“, „Удалить“, „Открыть файл…“, „Создать карточки“). Microsoft verwendet auf Knöpfen den **Infinitiv** („Сохранить“, „Закрыть“) – so auch hier. Anweisungen in Fließtext im Imperativ Plural („Выберите …“). Überschriften als Substantiv („Параметры“, „Оформление“, „Экспорт“), laufende Vorgänge als Verbalsubstantiv mit „…“ („Сохранение…“, „Генерация ответа…“). Fragen in Dialogtiteln mit Infinitiv: „Удалить профиль?“, „Включить поиск в интернете?“. |
| Anführungszeichen | «…» (Guillemets), verschachtelt „…“ (U+201E/U+201C). Keine geraden "…" im sichtbaren Text. |
| Leerzeichen vor Satzzeichen | Keine Leerzeichen vor `. , ; : ! ?` und nicht innerhalb der Anführungszeichen. Gedankenstrich „ — “ (Geviertstrich mit Leerzeichen, russische Typografie). Zahl und Einheit mit Leerzeichen („5 МБ“, „3 с“). Prozent mit geschütztem Leerzeichen laut CLDR ru („50 %“) – Zahlen aber nur über die Kultur formatieren. |
| Buchstabe ё | Nach Microsoft-Konvention **е** statt ё („сохранен“, „еще“, „выберите“), ё nur bei Verwechslungsgefahr (keine solche Stelle bisher). |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („Открыть файл…“, „Сохранение…“). |
| Zahlen | Über die Kultur ru-RU: Dezimalkomma, Tausendertrenner geschütztes Leerzeichen. Nie im Text festschreiben. |
| Einzahl/Mehrzahl (CLDR ru) | Kategorien `one`/`few`/`many`/`other`, alle vier angeben. `one` = Endziffer 1 außer 11 („1 слайд“, „21 слайд“). `few` = Endziffer 2–4 außer 12–14 („2 слайда“). `many` = 0, 5–20, 25–30 … („5 слайдов“, „11 слайдов“). `other` = Brüche („1,5 слайда“, Genitiv Singular). Beispiel: `{count, plural, one {# слайд} few {# слайда} many {# слайдов} other {# слайда}}`. Verben und Adjektive richten sich nach der Zahl („Добавлена 1 карточка“, „Добавлено 5 карточек“) – ganze Phrase je Kategorie. |
| Abkürzungen | z. B. → „например“, ca. → „около“/„прибл.“, ggf. → „при необходимости“, inkl. → „включая“, usw. → „и т. д.“, d. h. → „т. е.“, max./min. → „макс.“/„мин.“. Lieber ausschreiben. |
| Einheiten | Wie im russischen Windows-Explorer: Б, КБ, МБ, ГБ; Zeit „с“, „мин“, „ч“ (ohne Punkt). |
| Tastennamen | Wie im russischen Windows: Ctrl, Shift, Alt, Enter, Esc, Tab, Delete, Home, End, Page Up, Page Down bleiben lateinisch; „Пробел“ für die Leertaste; Pfeiltasten „стрелка влево/вправо/вверх/вниз“. Kombinationen wie im Original („Ctrl+B“). |
| KI erzeugt etwas | „создать“ auf Knöpfen („Создать карточки“), Status „Создание…“; „сгенерировать“ nur wo die KI-Erzeugung betont wird |
| Benutzer legt etwas an | „создать“ („Создать профиль“) |
| Erneut durch die KI | „Создать заново“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › usw. unverändert an derselben Stelle |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Apostroph kommt im Russischen praktisch nicht vor; falls doch, nur typografisch ’ (U+2019). |

### Tasten

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Пробел | |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | стрелка влево/вправо | |
| Doppelklick | double-click | двойной щелчок | Anweisung: „Дважды щелкните“ |
| Mausrad | mouse wheel | колесико мыши | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Плюс / Ctrl + Минус | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint, Hugging Face. Nicht deklinieren; mit Gattungswort: „в приложении StudyScope“, „в Word“, „служба Tavily“.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („файл PDF“, „экспорт в PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** bleiben deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle, „Credit“ von Tavily (als „кредит“ übersetzt nur im Fließtext, s. u.).

### Allgemeine Oberfläche

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Параметры | wie Windows 11 („Параметры“) |
| Profil | profile | профиль | |
| Profil / Thema | Profile / topic | Профиль / тема | |
| Themengebiet | subject area | предметная область | |
| Neues Profil… | New profile… | Новый профиль… | |
| Datei öffnen… | Open file… | Открыть файл… | |
| Hilfe | Help | Справка | wie Microsoft |
| Über StudyScope | About StudyScope | О программе StudyScope | |
| StudyScope unterstützen | Support StudyScope | Поддержать StudyScope | |
| Anwendung schließen | Exit | Выход | |
| Reiter | tab | вкладка | |
| Zoom (der Oberfläche) | zoom | масштаб | „Масштаб интерфейса“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Увеличить / Уменьшить | |
| Standardgröße | default size | исходный размер | Knopf „Исходный размер“ |
| » Mehr | » More | » Еще | |
| Seitenleiste | sidebar | боковая панель | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Свернуть/развернуть боковую панель | |
| Statusleiste | status bar | строка состояния | |
| Menü | menu | меню | |
| Fenster | window | окно | |
| Vollbild | full screen | полноэкранный режим | kurz „Во весь экран“ auf Knöpfen |
| Vortragsmodus | presentation mode | режим докладчика | |
| Ansicht | view | вид | |
| Abschnitt | section | раздел | |
| Darstellung | Appearance | Оформление | |
| Farbschema | Color scheme | Цветовая схема | |
| Hell / Dunkel / System | Light / Dark / System | Светлая / Темная / Системная | bezogen auf „схема“; „Wie System“ → „Как в системе“ |
| Zurzeit: | Currently: | Сейчас: | |
| Sprache | Language | Язык | |
| Oberfläche | interface | интерфейс | |
| Profil „Standard“ (Anzeige) | Default | По умолчанию | nur Anzeige |
| Sprache der KI-Ergebnisse | AI output language | Язык результатов ИИ | „Wie Oberfläche“ → „Как интерфейс“, „Wie Unterlagen“ → „Как в материалах“ |
| Übersetzungsfehler melden | Report a translation error | Сообщить об ошибке перевода | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Сохранить | |
| Abbrechen | Cancel | Отмена | |
| Schließen | Close | Закрыть | |
| Übernehmen | Apply | Применить | |
| Löschen | Delete | Удалить | |
| Umbenennen | Rename | Переименовать | |
| Bearbeiten | Edit | Изменить | |
| Hinzufügen | Add | Добавить | |
| Exportieren / Export | Export | Экспортировать / Экспорт | |
| Drucken / PDF | Print / PDF | Печать / PDF | |
| Kopieren | Copy | Копировать | |
| Senden | Send | Отправить | |
| Erneut versuchen | Try again | Повторить | |
| Weiter / Zurück | Next / Back | Далее / Назад | |
| Fertig | Done | Готово | |
| Alle an / Alle aus | Select all / Clear all | Выбрать все / Снять все | Seitenleiste („✓ Выбрать все“, „✕ Снять все“) |
| Aufklappen / Zuklappen | Expand / Collapse | Развернуть / Свернуть | |
| Im Browser öffnen | Open in browser | Открыть в браузере | |
| Meldung schließen | Dismiss message | Закрыть сообщение | |
| Technische Details | Technical details | Технические подробности | |

### Meldungen

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Примечание | |
| Tipp | Tip | Совет | |
| Warnung | Warning | Предупреждение | |
| Fehler | Error | Ошибка | |
| Fehler beim … | Could not … | Не удалось … | „Не удалось сохранить файл: {0}“ |
| … wurde abgebrochen. | … was canceled. | … отменено. | |
| … erfolgreich gespeichert | … saved | … сохранено | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Выберите слева хотя бы один документ. | |
| nicht verfügbar | not available | недоступно | Form nach Bezugswort |

### KI-Anbindung

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| KI | AI | ИИ | Microsoft/Yandex üblich |
| KI-Modell | AI model | модель ИИ | |
| Chat-KI | chat AI | ИИ чата | |
| Anbieter | provider | поставщик | |
| Fake-KI (Testmodus) | Fake AI (test mode) | Имитация ИИ (тестовый режим) | |
| Lokal | local | локально | „Ollama (локально)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Пользовательский (совместимый с OpenAI) | |
| API-Schlüssel | API key | ключ API | |
| Endpunkt / Server-Adresse | endpoint / server URL | конечная точка / адрес сервера | |
| Modelle suchen | Find models | Найти модели | |
| Modelle online abrufen | Fetch models online | Загрузить список моделей | |
| Speichern & Verbinden | Save & connect | Сохранить и подключить | |
| Verbindung testen | Test connection | Проверить подключение | |
| Zeitüberschreitung | timeout | превышено время ожидания | |
| Kontingent | quota | квота | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope думает… | |
| Antwortet … | Answering… | Генерация ответа… | |
| Schlüsselbund (Linux) | keyring | связка ключей | wie im russischen GNOME |

### Dokumente und Chat

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | документ / документы | документ / документа / документов |
| aktivierte / angehakte Dokumente | selected documents | выбранные документы | |
| fehlt (Datei nicht gefunden) | missing | файл не найден | |
| Unterlagen | materials | материалы | „на основе моих материалов“ |
| Textstelle(n) | passage(s) | фрагмент / фрагменты | фрагмент / фрагмента / фрагментов |
| Auszüge | excerpts | фрагменты | |
| Quelle / Quelldokumente | source / source documents | источник / исходные документы | |
| Chat & Fragen | Chat & questions | Чат и вопросы | |
| Gesprächsverlauf | conversation history | история беседы | |
| Chat-Protokoll | chat log | журнал чата | |
| Sie / Assistent (KI) | You / Assistant (AI) | Вы / Ассистент (ИИ) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Полезно / Бесполезно | |

### Lernen

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Карточки | |
| Karteikarte(n) | flashcard(s) | карточка / карточки | карточка / карточки / карточек |
| Stapel | deck | колода | |
| Lernstand | learning progress | прогресс | |
| Vorderseite / Rückseite | front / back | лицевая / обратная сторона | |
| Umdrehen | Flip | Перевернуть | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Знаю / Не знаю | Präsens, geschlechtsneutral |
| Mindmap | mind map | интеллект-карта | Reiter „Интеллект-карта“ |
| Ast / Hauptast | branch / main branch | ветвь / главная ветвь | |
| Knoten | node | узел | |
| Thema / Unterthema | topic / subtopic | тема / подтема | |
| Im Chat erklären lassen | Explain in chat | Объяснить в чате | |
| Präsentation | presentation | презентация | |
| Folie(n) | slide(s) | слайд / слайды | слайд / слайда / слайдов |
| Titelfolie | title slide | титульный слайд | |
| Stichpunkt(e) | bullet point(s) | пункт / пункты | |
| Sprechernotizen | speaker notes | заметки докладчика | wie PowerPoint |
| Quiz | quiz | тест | тест / теста / тестов |
| Frage / Antwort | question / answer | вопрос / ответ | |
| Fragenpool | question pool | банк вопросов | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | один вариант / несколько вариантов | |
| Wahr / Falsch | True / False | Верно / Неверно | |
| Richtig / Falsch | Correct / Incorrect | Правильно / Неправильно | |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | режим обучения / режим экзамена | |
| Falsche wiederholen | Retry incorrect | Повторить ошибки | |
| Ergebnis / Verlauf | result / history | результат / история | |

### Datentabelle und Bericht

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | таблица данных | |
| Zeile / Spalte | row / column | строка / столбец | wie Excel |
| Zelle | cell | ячейка | |
| Kopfzeile | header row | строка заголовков | |
| Sortieren / Filter | sort / filter | сортировка / фильтр | |
| Weitere Zeilen ergänzen | Add more rows | Добавить строки | |
| Vorlage | template | шаблон | |
| Zeitleiste | timeline | хронология | |
| Bericht(e) | report(s) | отчет / отчеты | |
| Studio-Inhalte einbetten | Embed studio content | Встроить материалы студии | |
| Zusammenfassung | summary | сводка | |
| Begriffe / Glossar | terms / glossary | термины / глоссарий | |
| Merksatz | key takeaway | главное | Überschrift „Главное“ |
| Selbsttest | self-test | самопроверка | |
| Eigene Vorgabe | Custom instructions | Свои инструкции | |
| Ihre Vorgabe | Your instructions | Ваши инструкции | |
| Quelle (Spalte) | source | Источник | gespeicherter Name bleibt „Quelle“ |
| Grundlage: … | Based on: … | Основа: … | |
| Lernübersicht | Study guide | Учебный конспект | |
| Zusammenfassung / Briefing | Summary / briefing | Сводка / брифинг | |
| Eingebettet | Embedded | Встроено | |
| Wiederholung (doppelte Zeile) | duplicate | дубликат | |

### Audio und Video

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | аудиосводка | |
| Sprachausgabe | Text-to-speech | Озвучивание | Abschnitt und Karte |
| Systemstimme | system voice | системный голос | |
| Offline-Stimme | offline voice | офлайн-голос | „Настроить офлайн-голос“, „Управление офлайн-голосом“ |
| Stimme / Stimmen | voice / voices | голос / голоса | |
| Sprecher / Sprecherin | speaker / narrator | диктор | Anzeige „Диктор“ (geschlechtsneutral üblich) |
| Moderatorin / Experte | host / expert | ведущая / эксперт | |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Сводка / Беседа-подкаст / Краткий брифинг | |
| kurz / mittel / lang | short / medium / long | короткая / средняя / длинная | bezogen auf „длина“ |
| Schwerpunkt | focus | акцент | |
| Skript | script | сценарий | |
| Beitrag | episode | выпуск | |
| Abschnitt (Skript) | segment | фрагмент | |
| Audiodatei | audio file | аудиофайл | |
| Tonspur | audio track | звуковая дорожка | |
| Wiedergabe / Abspielen | playback / play | воспроизведение / воспроизвести | |
| Tempo | speed | скорость | |
| Erklärvideo | explainer video | обучающее видео | |
| Videoübersicht | video overview | видеообзор | |
| Szene(n) | scene(s) | сцена / сцены | сцена / сцены / сцен |
| Sprechtext(e) | narration | текст диктора | |
| vertont | narrated | озвучено | |
| zusammensetzen (Audio) | combine | объединить | |
| veraltet | outdated | устарел(о) | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | оценка / длительность / стоимость | |
| Einführungspreis | introductory price | вводная цена | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region | Settings › Time & language › Language & region | Параметры › Время и язык › Язык и регион | Windows 11 ru – bitte prüfen |
| Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Время и язык › Речь › Управление голосами › Добавить голоса | bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | «Преобразование текста в речь» | bitte prüfen |
| kostenlose Stufe | free tier | бесплатный уровень | Gemini |
| Audiodatei erzeugen | Generate audio file | Создать аудиофайл | |
| Audio zusammensetzen | Combine audio | Объединить аудио | |
| pausiert | paused | приостановлено | |

### Installationsprogramm

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | установщик / мастер | |
| Installationsordner / Zielordner | installation folder / destination folder | папка установки / целевая папка | |
| Standardordner | default folder | папка по умолчанию | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | ярлык в меню «Пуск» / ярлык на рабочем столе | |
| Eintrag im Anwendungsmenü | application menu entry | пункт в меню приложений | Linux |
| Benutzerdaten | user data | данные пользователя | |
| Neuinstallation / Update | new installation / update | новая установка / обновление | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Установить / Обновить / Удалить | |
| Fertig stellen | Finish | Готово | |
| StudyScope deinstallieren | Uninstall StudyScope | Удалить StudyScope | |
| Endgültig löschen | Delete permanently | Удалить безвозвратно | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Параметры → Приложения → Установленные приложения | bitte prüfen |
| Entwickler-Build | developer build | сборка для разработчиков | |

### Exporte

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Содержание | |
| F: / A: | Q: / A: | В: / О: | |
| Lösung / Lösungen | Solution / Solutions | Решение / Решения | |
| Prüfen | Check | Проверить | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Правильно! / Неправильно. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (верных ответов несколько) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Развернуть все / Свернуть все | |
| Alle umdrehen | Flip all | Перевернуть все | |
| Erstellt mit StudyScope | Created with StudyScope | Создано в StudyScope | |
| erstellt am … | created … | создано … | |
| Quellen: … | Sources: … | Источники: … | |
| vertont mit … | narrated with … | озвучено: … | |
| mit Ton / ohne Ton | with sound / without sound | со звуком / без звука | |
| Sprechtexte je Folie | Narration per slide | Текст диктора по слайдам | |
| Vorige / Nächste Folie | Previous / Next slide | Предыдущий / Следующий слайд | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | «StudyScope Вопрос» | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | «Заголовок», «Нижний колонтитул», «Номер слайда» | wie im russischen PowerPoint |

### Websuche

| Deutsch | Englisch | Russisch | Hinweis |
|---|---|---|---|
| Websuche | web search | поиск в интернете | Abschnitt „🌐 Поиск в интернете“ |
| Suchdienst | search provider | поисковая служба | |
| Kein Suchdienst | No search provider | Без поисковой службы | |
| Auch im Internet suchen | Also search the web | Искать и в интернете | |
| Treffer (der Suche) | result(s) | результат / результаты | результат / результата / результатов |
| Web-Quelle | web source | веб-источник | |
| Suchanfrage | search query | поисковый запрос | |
| Instanz (SearXNG) | instance | экземпляр | |
| Metasuchmaschine | metasearch engine | метапоисковая система | |
| Kontingent / Monatskontingent | quota / monthly quota | квота / месячная квота | |
| Ausgabengrenze (Pay-as-you-go) | spending limit | лимит расходов (pay-as-you-go) | |
| Credit | credit | кредит | кредит / кредита / кредитов |
| Schlüssel holen | Get a key | Получить ключ | |
| Suchindizes Dritter | third-party search indexes | сторонние поисковые индексы | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Включить поиск в интернете? / Понятно, включить | |
| Web an | Web on | Веб вкл. | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Материалы: / Веб: | |
| Keine Web-Treffer | No web results | Нет результатов из интернета | |
| Websuche nicht verfügbar | Web search unavailable | Поиск в интернете недоступен | |
| Trotzdem speichern | Save anyway | Все равно сохранить | |
| Nicht gespeichert: … | Not saved: … | Не сохранено: … | |
| Tavily-Konto öffnen | Open Tavily account | Открыть учетную запись Tavily | |
| Im Internet suchen nach | Search the web for | Искать в интернете: | |
| Quellen aus dem Internet | Sources from the web | Источники из интернета | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | дата обращения: … | |
| Websuche nach „…“ | Web search for “…” | Поиск в интернете: «…» | |
