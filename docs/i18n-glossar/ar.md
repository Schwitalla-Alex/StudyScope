## Arabisch (ar)

Glossar Deutsch → Englisch → Arabisch (Modernes Hocharabisch, `ar`) für die Oberfläche von StudyScope. Grundlage ist `docs/i18n-glossar.md`; übersetzt wird aus dem Deutschen und dem Englischen (Bedeutung des Deutschen, Knappheit des Englischen), Vorbild sind der Microsoft-Styleguide für Arabisch sowie Windows 11 und Office auf Arabisch. Verbindlich: Wer einen Begriff hier findet, nimmt genau diese Form – auch in Meldungen, die den Begriff nur erwähnen (Knopf und Meldung müssen übereinstimmen). Arabisch ist eine Rechts-nach-links-Sprache; `lang`/`dir` setzt die App selbst (`TextInfo.IsRightToLeft`), die Texte enthalten außer der Isolierung lateinischer Wortgruppen keine Richtungssteuerzeichen.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede und Geschlecht | Möglichst **geschlechtsneutral** und **unpersönlich**. Kein „أنتَ/أنتِ“ mit Vokalzeichen, keine Formen wie „اختر/اختاري“ oder „(ـة)“. Meldungen im Passiv bzw. mit unpersönlichem Verb: „تم الحفظ.“, „تم حذف ملف التعريف.“, „يتعذّر فتح الملف.“, „تعذّر حفظ الملف: {path}“. Besitz der Benutzerdaten über das Suffix „ـك“ nur wo unvermeidlich („تعليماتك“) – ohne Vokalzeichen ist es neutral lesbar. |
| Anweisungen (Imperativ-Regel) | **Erste Wahl:** „يُرجى“ + Verbalnomen – geschlechtsneutral und in Microsoft-Texten üblich: „يرجى تحديد مستند واحد على الأقل.“, „يرجى إدخال مفتاح API.“ (ohne Vokalzeichen: „يرجى“). Nicht in jede kurze Meldung ein „يرجى“ setzen: Wo es geht, die Lage beschreiben („لم يتم تحديد أي مستند.“) oder das Verbalnomen allein nutzen („تحديد ملف…“). **Nur wenn ein Imperativ unvermeidlich ist** (kurze Bedienhinweise in Tooltips und Platzhaltertexten, Tastaturhinweise im Player), gilt die Microsoft-Konvention: **Imperativ maskulin Singular als generische Form** („اضغط Ctrl+B“, „انقر نقرًا مزدوجًا للتحرير“) – immer diese Form, nie gemischt mit Plural oder Femininum. |
| Knöpfe und Menübefehle | **Verbalnomen (مصدر)** wie in Windows/Office: „حفظ“, „فتح ملف…“, „إلغاء“, „حذف“, „إغلاق“, „اختبار الاتصال“, „إنشاء بطاقات تعليمية“. Kein Imperativ auf Knöpfen. Überschriften und Reiter als Substantiv („الإعدادات“, „المظهر“, „تصدير“). Laufende Vorgänge mit „جارٍ“ + Verbalnomen + „…“: „جارٍ الحفظ…“, „جارٍ إنشاء الإجابة…“ („جارٍ“ ist die feste, übliche Schreibung mit Kasra-Tanwin). Fragen in Dialogtiteln mit Verbalnomen: „حذف ملف التعريف؟“, „تشغيل البحث على الويب؟“. |
| Abgeschlossene Vorgänge | „تم“ / „تمت“ + Verbalnomen: „تم حفظ التقرير.“, „تمت إضافة {count, plural, …}.“ – so hängt kein Verb von Geschlecht oder Zahl des Gezählten ab. „تم“ vor maskulinen, „تمت“ vor femininen Verbalnomen: **„تمت“ vor Verbalnomen auf ـة** („تمت إضافة“, „تمت إزالة“), sonst „تم“ („تم حذف“, „تم حفظ“). |
| Vokalzeichen (Tashkīl) | **Keine** Vokalzeichen im Oberflächentext. Ausnahmen, sparsam und einheitlich: **Schadda** wo zur Eindeutigkeit üblich („تعذّر“, „مضمّن“, „مفعّل“, „محدّث“); **Tanwin Fatha auf Adverbien und Akkusativ-Formen mit Alif** in der Form „ًا“ (Zeichen vor dem Alif: „حاليًا“, „تلقائيًا“, „أيضًا“, „15 مستندًا“), nicht „اً“; das feste „جارٍ“. |
| Satzzeichen | Arabische Formen: Komma **،** (U+060C), Semikolon **؛** (U+061B), Fragezeichen **؟** (U+061F). Punkt, Doppelpunkt und Ausrufezeichen wie im Lateinischen (. : !). Kein Leerzeichen vor Satzzeichen, eines danach. In Kennungen, die in allen Sprachen gleich bleiben (`Web:`, `[W1]`, Dateinamen, Befehle, Tastenkombinationen), bleiben die lateinischen Zeichen. |
| Anführungszeichen | **« … »** ohne Leerzeichen innen: «سؤال StudyScope»; verschachtelt **“ … ”**. Nie gerade " oder ' im sichtbaren Text. Ein gerades ' würde zudem vor `{ } #` den Text als ICU-Literal verschlucken. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort: „فتح ملف…“, „جارٍ الحفظ…“. |
| Ziffern (Entscheidung K) | Immer **lateinische Ziffern 0–9**, keine ostarabischen (٠١٢…). Zahlen nur über Platzhalter (`{count}`, `#`), nie fest im Text. Prozent als „%“ direkt an der Zahl („{percent}%“), nicht „٪“. Datum/Uhrzeit nur über die Kultur. |
| Einzahl/Mehrzahl (CLDR ar) | **Alle sechs Kategorien** angeben: `zero` = 0; `one` = 1; `two` = 2; `few` = n % 100 = 3–10 (3–10, 103–110 …); `many` = n % 100 = 11–99 (11–99, 111–199 …); `other` = alles übrige (100–102, 200–202 …, Brüche wie 1,5). Grammatik: `few` → Plural im Genitiv („# شرائح“), `many` → **Akkusativ Singular** („# شريحة“; maskuline Wörter mit Alif: „# مستندًا“, „# سؤالًا“), `other` → Genitiv Singular („# شريحة“, „# مستند“). Vollständiges Beispiel: `{count, plural, zero {لا توجد شرائح} one {شريحة واحدة} two {شريحتان} few {# شرائح} many {# شريحة} other {# شريحة}}`. Maskulin: `{count, plural, zero {لا توجد مستندات} one {مستند واحد} two {مستندان} few {# مستندات} many {# مستندًا} other {# مستند}}`. |
| Mehrzahl – Hinweise | Bei `one`/`two` steht die Zahl meist **nicht** als Ziffer („شريحة واحدة“, „شريحتان“) – erlaubt, solange `#` bzw. der Platzhalter in mindestens einer Kategorie vorkommt. Für `zero` ein Wort statt „0“ verwenden („لا توجد شرائح“, „لا توجد نتائج“). Der **Dual hängt vom Fall ab** (Nominativ „شريحتان“, Genitiv/Akkusativ „شريحتين“): Den Satz so bauen, dass die Zählphrase im Nominativ steht („تمت إضافة …“ verlangt Genitiv → dort „بطاقتين“), im Zweifel mit Doppelpunkt entkoppeln („عدد الشرائح: {count}“). Adjektive und Verben zu nicht-menschlichen Mehrzahlen im Feminin Singular („الشرائح المحددة“). Jede Kategorie enthält die ganze Phrase. |
| Gemischter Text (Bidi) | Lateinische Begriffe bleiben lateinisch und unverändert: StudyScope, Gemini, Ollama, PDF, Word, Excel, MP4, API, Tastennamen. Platzhalter `{name}`, `{count}` usw. unverändert. Keine Steuerzeichen wie RLM/LRM (U+200F/U+200E) in die Texte setzen – die App regelt die Richtung. Ausnahme: Stehen mehrere lateinische Wortgruppen nur durch „/“, Komma, „;“, Gedankenstrich oder Klammern getrennt, steht jede einzeln in U+2066 … U+2069 (gilt auch für die Bedienungsanleitung, Tests `RtlIsolationTests`, `ManualTests`). Emojis und Zeichen (⚠️ ✓ ✗ 📄 🌐 ▶ » ›) an derselben **logischen** Stelle wie im Original (am Textanfang bleibt am Textanfang; die Oberfläche zeigt es dann rechts). Lateinische Begriffe möglichst nicht an den Satzanfang oder ans Satzende stellen, damit die Satzzeichen nicht „springen“ („ملف PDF“, „في Word“). |
| Menüpfade und Pfeile | „›“ in Menüpfaden bleibt „›“ (wird gespiegelt dargestellt): „الإعدادات › المظهر“. Das deutsche „→“ in Pfaden wird im Arabischen durch „›“ ersetzt (→ wird nicht gespiegelt und zeigte in die falsche Richtung). Richtungspfeile ▸ ◀ ▶ bleiben wie im Original (die Oberfläche spiegelt per `.ss-flip-rtl`). |
| Richtungsangaben | „links“/„rechts“ im Text beziehen sich auf die gespiegelte Oberfläche: Die Seitenleiste steht rechts. Besser neutral benennen („في الشريط الجانبي“) statt „على اليسار/اليمين“. |
| Groß-/Kleinschreibung | Gibt es im Arabischen nicht; lateinische Namen wie im Original. Keine Großbuchstaben-Hervorhebung, keine Kaschida-Dehnung (ـــ). |
| Abkürzungen | Im Arabischen unüblich – ausschreiben: z. B. → „مثل“ / „على سبيل المثال“; ca. → „حوالي“; ggf. → „عند الحاجة“; inkl. → „بما في ذلك“; usw. → „إلخ“; max./min. → „الحد الأقصى/الأدنى“. Einheiten wie in Windows: „بايت“, „كيلوبايت“, „ميغابايت“, „غيغابايت“ – kommen aber aus `MediaFormat`; Zeit „ثانية“, „دقيقة“, „ساعة“. |
| Tastennamen | Wie im arabischen Windows lateinisch: Ctrl, Shift, Alt, Enter, Esc, Tab, Delete, Home, End, Page Up, Page Down. Leertaste „مفتاح المسافة“ (kurz „المسافة“). Kombinationen wie im Original („Ctrl+B“). |
| KI erzeugt etwas | **إنشاء** („إنشاء بطاقات تعليمية“, „إنشاء خريطة ذهنية“), Status „جارٍ الإنشاء…“; „توليد“ nur, wo die KI-Erzeugung betont werden muss. |
| Benutzer legt etwas an | **إنشاء** („إنشاء ملف تعريف“). |
| Erneut durch die KI | „إعادة الإنشاء“. |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Ein Apostroph kommt im Arabischen nicht vor. Platzhalter mit Namen (`{name}`, `{title}`, `{file}`) möglichst nach Doppelpunkt oder in « » („حذف ملف التعريف «{name}»؟“), weil Namen nicht dekliniert werden. |
| Länge | Arabisch ist meist ähnlich lang wie Englisch, Verbalnomen-Ketten (Iḍāfa) können länger werden. Knöpfe und Reiter so kurz wie möglich. |

### Tasten

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | مفتاح المسافة | im Player-Hinweis kurz „المسافة“ |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | مفتاح السهم الأيسر/الأيمن | physische Tasten, nicht gespiegelt |
| Doppelklick | double-click | نقر مزدوج | Anweisung: „انقر نقرًا مزدوجًا“ (Imperativ-Regel) |
| Mausrad | mouse wheel | عجلة الماوس | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Minus | Tastennamen lateinisch |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, Gemini TTS, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint, Visual C++, Hugging Face. Mit Gattungswort, wo es den Satz glättet: „تطبيق StudyScope“, „خدمة Tavily“, „في Word“.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („ملف PDF“, „تصدير بتنسيق PDF“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen („Sprecherin“, „Moderatorin“, „Experte“), Formatnamen in Prompts („Podcast-Gespräch“), Spaltenvorschläge der Vorlagen, gespeicherter Spaltenname „Quelle“, Profilname „Standard“ – nur die Anzeige wird übersetzt.
- **Kennungen:** `[W1]`, `Web:` in der Quellspalte der Datentabelle (lateinisch, ohne Übersetzung).

### Allgemeine Oberfläche

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | الإعدادات | wie Windows 11 |
| Profil | profile | ملف التعريف | Microsoft-Begriff; Mehrzahl „ملفات التعريف“ |
| Profil / Thema | Profile / topic | ملف التعريف / الموضوع | Beschriftung der Profilauswahl |
| Profil „Standard“ (Anzeige) | Default | افتراضي | gespeichert bleibt „Standard“ |
| Themengebiet | subject area | المجال الدراسي | |
| Neues Profil… | New profile… | ملف تعريف جديد… | |
| Datei öffnen… | Open file… | فتح ملف… | |
| Hilfe | Help | تعليمات | wie Microsoft |
| Über StudyScope | About StudyScope | حول StudyScope | |
| StudyScope unterstützen | Support StudyScope | دعم StudyScope | |
| Anwendung schließen | Exit | إنهاء | |
| Reiter | tab | علامة تبويب | Mehrzahl „علامات التبويب“ |
| Zoom (der Oberfläche) | zoom | التكبير/التصغير | „Zoom der Oberfläche“ → „تكبير/تصغير الواجهة“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | تكبير / تصغير | |
| Standardgröße | default size | الحجم الافتراضي | Zoom 100 % |
| » Mehr | » More | » المزيد | |
| Seitenleiste | sidebar | الشريط الجانبي | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | طي/توسيع الشريط الجانبي | |
| Statusleiste | status bar | شريط الحالة | |
| Menü | menu | القائمة | |
| Fenster | window | النافذة | |
| Vollbild | full screen | ملء الشاشة | |
| Vortragsmodus | presentation mode | وضع التقديم | Vortragen immer «تقديم»; «عرض تقديمي» ist nur die Präsentation selbst |
| Ansicht | view | طريقة العرض | |
| Abschnitt | section | قسم | |
| Darstellung | Appearance | المظهر | |
| Farbschema | Color scheme | نظام الألوان | |
| Hell / Dunkel / System | Light / Dark / System | فاتح / داكن / النظام | „Wie System“ → „حسب النظام“ |
| Zurzeit: | Currently: | حاليًا: | |
| Sprache | Language | اللغة | |
| Oberfläche | interface | الواجهة | |
| Sprache der KI-Ergebnisse | AI output language | لغة نتائج الذكاء الاصطناعي | „Wie Oberfläche“ → „مثل الواجهة“, „Wie Unterlagen“ → „مثل المواد“ |
| Übersetzungsfehler melden | Report a translation error | الإبلاغ عن خطأ في الترجمة | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Speichern | Save | حفظ | |
| Abbrechen | Cancel | إلغاء | |
| Schließen | Close | إغلاق | |
| Übernehmen | Apply | تطبيق | |
| Löschen | Delete | حذف | |
| Umbenennen | Rename | إعادة تسمية | |
| Bearbeiten | Edit | تحرير | |
| Hinzufügen | Add | إضافة | |
| Exportieren / Export | Export | تصدير | |
| Drucken / PDF | Print / PDF | طباعة / PDF | |
| Kopieren | Copy | نسخ | |
| Senden | Send | إرسال | |
| Erneut versuchen | Try again | إعادة المحاولة | |
| Weiter / Zurück | Next / Back | التالي / السابق | |
| Fertig | Done | تم | |
| Alle an / Alle aus | Select all / Clear all | تحديد الكل / إلغاء تحديد الكل | Seitenleiste („✓ تحديد الكل“, „✕ إلغاء تحديد الكل“) |
| Aufklappen / Zuklappen | Expand / Collapse | توسيع / طي | |
| Im Browser öffnen | Open in browser | فتح في المستعرض | |
| Meldung schließen | Dismiss message | تجاهل الرسالة | |
| Technische Details | Technical details | التفاصيل التقنية | |

### Meldungen

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | ملاحظة | |
| Tipp | Tip | تلميح | |
| Warnung | Warning | تحذير | |
| Fehler | Error | خطأ | |
| Fehler beim … | Could not … | تعذّر … | „تعذّر حفظ الملف: {0}“ |
| … wurde abgebrochen. | … was canceled. | تم إلغاء … | „تم إلغاء الإنشاء.“ |
| … erfolgreich gespeichert | … saved | تم حفظ … | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | يرجى تحديد مستند واحد على الأقل في الشريط الجانبي. | Richtung neutral (Seitenleiste steht rechts) |
| nicht verfügbar | not available | غير متاح | |

### KI-Anbindung

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| KI | AI | الذكاء الاصطناعي | ohne Artikel „ذكاء اصطناعي“; nie „AI“ im Fließtext |
| KI-Modell | AI model | نموذج الذكاء الاصطناعي | |
| Chat-KI | chat AI | الذكاء الاصطناعي للدردشة | |
| Anbieter | provider | الموفّر | Microsoft-Begriff |
| Fake-KI (Testmodus) | Fake AI (test mode) | ذكاء اصطناعي وهمي (وضع الاختبار) | |
| Lokal | local | محلي | „Ollama (محلي)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | مخصص (متوافق مع OpenAI) | |
| API-Schlüssel | API key | مفتاح API | |
| Endpunkt / Server-Adresse | endpoint / server URL | نقطة النهاية / عنوان الخادم | |
| Modelle suchen | Find models | البحث عن النماذج | lokale Dienste |
| Modelle online abrufen | Fetch models online | جلب النماذج عبر الإنترنت | Cloud-Dienste |
| Speichern & Verbinden | Save & connect | حفظ واتصال | |
| Verbindung testen | Test connection | اختبار الاتصال | |
| Zeitüberschreitung | timeout | انتهاء المهلة | Meldung „انتهت المهلة.“ |
| Kontingent | quota | الحصة | |
| StudyScope denkt nach … | StudyScope is thinking… | جارٍ التفكير… | ohne Verb mit Geschlecht |
| Antwortet … | Answering… | جارٍ إنشاء الإجابة… | |
| Schlüsselbund (Linux) | keyring | حلقة المفاتيح | wie im arabischen GNOME – bitte prüfen |

### Dokumente und Chat

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | مستند / مستندات | Plural: مستند واحد / مستندان / # مستندات / # مستندًا / # مستند |
| aktivierte / angehakte Dokumente | selected documents | المستندات المحددة | |
| fehlt (Datei nicht gefunden) | missing | مفقود | „الملف غير موجود“ im Satz |
| Unterlagen | materials | المواد | „بناءً على موادي“; „المواد الدراسية“ wo nötig |
| Textstelle(n) | passage(s) | مقطع / مقاطع | Plural: مقطع واحد / مقطعان / # مقاطع / # مقطعًا / # مقطع |
| Auszüge | excerpts | مقتطفات | |
| Quelle / Quelldokumente | source / source documents | المصدر / المستندات المصدر | |
| Chat & Fragen | Chat & questions | الدردشة والأسئلة | Reitername |
| Gesprächsverlauf | conversation history | سجل المحادثة | |
| Chat-Protokoll | chat log | محضر الدردشة | gespeicherte Datei; anders als „سجل المحادثة“ |
| Sie / Assistent (KI) | You / Assistant (AI) | أنت / المساعد (الذكاء الاصطناعي) | „أنت“ ohne Vokalzeichen |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | مفيد / غير مفيد | |

### Lernen

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | البطاقات التعليمية | |
| Karteikarte(n) | flashcard(s) | بطاقة تعليمية / بطاقات تعليمية | im Text oft kurz „بطاقة“; Plural: بطاقة واحدة / بطاقتان / # بطاقات / # بطاقة / # بطاقة |
| Stapel | deck | مجموعة البطاقات | |
| Lernstand | learning progress | التقدم في التعلم | |
| Vorderseite / Rückseite | front / back | الوجه الأمامي / الوجه الخلفي | |
| Umdrehen | Flip | قلب | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | أعرفها / لا أعرفها | erste Person, geschlechtsneutral |
| Mindmap | mind map | خريطة ذهنية | Reiter „الخريطة الذهنية“ |
| Ast / Hauptast | branch / main branch | فرع / فرع رئيسي | |
| Knoten | node | عقدة | |
| Thema / Unterthema | topic / subtopic | موضوع / موضوع فرعي | Mehrzahl immer «موضوعات», nie die andere Form |
| Im Chat erklären lassen | Explain in chat | الشرح في الدردشة | |
| Präsentation | presentation | عرض تقديمي | wie PowerPoint |
| Folie(n) | slide(s) | شريحة / شرائح | Plural siehe Grundregeln |
| Titelfolie | title slide | شريحة العنوان | |
| Stichpunkt(e) | bullet point(s) | نقطة / نقاط | |
| Sprechernotizen | speaker notes | ملاحظات المتحدث | wie PowerPoint |
| Quiz | quiz | اختبار | Plural „اختبارات“ |
| Frage / Antwort | question / answer | سؤال / إجابة | Plural: سؤال واحد / سؤالان / # أسئلة / # سؤالًا / # سؤال |
| Fragenpool | question pool | بنك الأسئلة | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | اختيار واحد / اختيار متعدد | |
| Wahr / Falsch | True / False | صواب / خطأ | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | صحيح / غير صحيح | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | وضع التدريب / وضع الامتحان | |
| Falsche wiederholen | Retry incorrect | إعادة الأسئلة الخاطئة | |
| Ergebnis / Verlauf | result / history | النتيجة / السجل | |

### Datentabelle und Bericht

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | جدول بيانات | Reiter „جدول البيانات“ |
| Zeile / Spalte | row / column | صف / عمود | wie Excel |
| Zelle | cell | خلية | |
| Kopfzeile | header row | صف الرأس | |
| Sortieren / Filter | sort / filter | فرز / تصفية | |
| Weitere Zeilen ergänzen | Add more rows | إضافة مزيد من الصفوف | |
| Vorlage | template | قالب | |
| Zeitleiste | timeline | مخطط زمني | Vorlage |
| Bericht(e) | report(s) | تقرير / تقارير | |
| Studio-Inhalte einbetten | Embed studio content | تضمين محتوى الاستوديو | |
| Zusammenfassung | summary | ملخص | |
| Begriffe / Glossar | terms / glossary | المصطلحات / مسرد المصطلحات | |
| Merksatz | key takeaway | الخلاصة | |
| Selbsttest | self-test | اختبار ذاتي | |
| Eigene Vorgabe | Custom instructions | تعليمات مخصصة | Vorlage |
| Ihre Vorgabe | Your instructions | تعليماتك | Eingabefeld |
| Quelle (Spalte) | source | المصدر | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | استنادًا إلى: … | Kopfzeile der Reiter |
| Lernübersicht | Study guide | دليل الدراسة | Berichtsvorlage |
| Zusammenfassung / Briefing | Summary / briefing | ملخص / إحاطة | Berichtsvorlage |
| Eingebettet | Embedded | مضمّن | |
| Wiederholung (doppelte Zeile) | duplicate | مكرر | |

### Audio und Video

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | ملخص صوتي | |
| Sprachausgabe | Text-to-speech | تحويل النص إلى كلام | Einstellungsabschnitt und Karte, wie Windows |
| Systemstimme | system voice | صوت النظام | |
| Offline-Stimme | offline voice | صوت دون اتصال | „إعداد الصوت دون اتصال“, „إدارة الصوت دون اتصال“ |
| Stimme / Stimmen | voice / voices | صوت / أصوات | |
| Sprecher / Sprecherin | speaker / narrator | المتحدث / الراوية | Anzeige von „Sprecherin“: „الراوية“ |
| Moderatorin / Experte | host / expert | مقدّمة البرنامج / الخبير | Anzeige; gespeichert bleibt deutsch |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | ملخص / محادثة بودكاست / إحاطة قصيرة | nur Anzeige |
| Podcast | podcast | بودكاست | |
| kurz / mittel / lang | short / medium / long | قصير / متوسط / طويل | bezogen auf „الطول“ |
| Schwerpunkt | focus | محور التركيز | |
| Skript | script | النص | im Zusammenhang „نص الحلقة“; bei Video „نص الفيديو“ |
| Beitrag | episode | حلقة | |
| Abschnitt (Skript) | segment | جزء | nicht „مقطع“ (= Textstelle) |
| Audiodatei | audio file | ملف صوتي | |
| Tonspur | audio track | مسار صوتي | |
| Wiedergabe / Abspielen | playback / play | التشغيل / تشغيل | |
| Tempo | speed | السرعة | |
| Erklärvideo | explainer video | فيديو توضيحي | |
| Videoübersicht | video overview | نظرة عامة بالفيديو | Reiter „الفيديو“ |
| Szene(n) | scene(s) | مشهد / مشاهد | Plural: مشهد واحد / مشهدان / # مشاهد / # مشهدًا / # مشهد |
| Sprechtext(e) | narration | التعليق الصوتي | |
| vertont | narrated | مع تعليق صوتي | |
| zusammensetzen (Audio) | combine | دمج | |
| veraltet | outdated | قديم | „الملف الصوتي قديم“ |
| Schätzung / Dauer / Kosten | estimate / duration / cost | تقدير / المدة / التكلفة | |
| Einführungspreis | introductory price | سعر تمهيدي | |
| Sprachausgabe (Option) | text-to-speech option | خيار تحويل النص إلى كلام | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | الإعدادات › الوقت واللغة › اللغة والمنطقة › خيارات اللغة | Windows 11 ar – bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | الوقت واللغة › الكلام › إدارة الأصوات › إضافة أصوات | bitte prüfen |
| „Sprachausgabe“ bzw. „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | «تحويل النص إلى كلام» | bitte prüfen |
| Kontingent | quota | الحصة | Gemini |
| kostenlose Stufe | free tier | المستوى المجاني | Gemini |
| Zeitüberschreitung | timeout | انتهاء المهلة | |
| Audiodatei erzeugen | Generate audio file | إنشاء ملف صوتي | |
| Audio zusammensetzen | Combine audio | دمج الصوت | |
| Vollbild | full screen | ملء الشاشة | |
| pausiert | paused | متوقف مؤقتًا | |

### Installationsprogramm

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | برنامج الإعداد / المعالج | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | مجلد التثبيت / المجلد الوجهة | |
| Standardordner | default folder | المجلد الافتراضي | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | اختصار في قائمة «ابدأ» / اختصار على سطح المكتب | |
| Eintrag im Anwendungsmenü | application menu entry | إدخال في قائمة التطبيقات | Linux |
| Benutzerdaten | user data | بيانات المستخدم | Profile und Einstellungen |
| Neuinstallation / Update | new installation / update | تثبيت جديد / تحديث | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | تثبيت / تحديث / إلغاء التثبيت | Knöpfe |
| Fertig stellen | Finish | إنهاء | letzter Schritt |
| Fertig (Schritt) | Done | تم | Schrittanzeige |
| StudyScope deinstallieren | Uninstall StudyScope | إلغاء تثبيت StudyScope | |
| Endgültig löschen | Delete permanently | حذف نهائي | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | الإعدادات › التطبيقات › التطبيقات المثبتة | „›“ statt „→“; bitte prüfen |
| Entwickler-Build | developer build | إصدار المطوّرين | |
| „… %“ (mit Leerzeichen) | „…%“ (ohne) | „…%“ (ohne) | Fortschritt `Progress_Percent`, lateinische Ziffern |

### Exporte

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | المحتويات | Bericht HTML |
| F: / A: | Q: / A: | س: / ج: | übliche arabische Kürzel (سؤال / جواب) |
| Lösung / Lösungen | Solution / Solutions | الحل / الحلول | |
| Prüfen | Check | تحقق | Knopf im Selbsttest |
| Richtig! / Leider falsch. | Correct! / Incorrect. | صحيح! / غير صحيح. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (أكثر من إجابة صحيحة) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | توسيع الكل / طي الكل | |
| Alle umdrehen | Flip all | قلب الكل | |
| Erstellt mit StudyScope | Created with StudyScope | تم الإنشاء باستخدام StudyScope | Fußzeile |
| erstellt am … | created … | تاريخ الإنشاء: … | Datum im Format der Exportsprache |
| Quellen: … | Sources: … | المصادر: … | |
| vertont mit … | narrated with … | التعليق الصوتي: … | |
| mit Ton / ohne Ton | with sound / without sound | مع صوت / بدون صوت | |
| Sprechtexte je Folie | Narration per slide | التعليق الصوتي لكل شريحة | |
| Vorige / Nächste Folie | Previous / Next slide | الشريحة السابقة / الشريحة التالية | HTML-Player |
| Leertaste / Pos1 / Ende | Space / Home / End | المسافة / Home / End | Tastenhinweis im Player |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | «سؤال StudyScope» | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | «العنوان»، «التذييل»، «رقم الشريحة» | wie im arabischen PowerPoint |

### Websuche

| Deutsch | Englisch | Arabisch | Hinweis |
|---|---|---|---|
| Websuche | web search | البحث على الويب | Abschnitt „🌐 البحث على الويب“ |
| Suchdienst | search provider | خدمة البحث | Tavily, SearXNG |
| Kein Suchdienst | No search provider | بلا خدمة بحث | Auswahl |
| Auch im Internet suchen | Also search the web | البحث على الويب أيضًا | Häkchen in der Seitenleiste |
| Treffer (der Suche) | result(s) | نتيجة / نتائج | „النتائج لكل سؤال“; Plural: نتيجة واحدة / نتيجتان / # نتائج / # نتيجة / # نتيجة |
| Web-Quelle | web source | مصدر ويب | |
| Suchanfrage | search query | استعلام البحث | |
| Instanz (SearXNG) | instance | مثيل | „عنوان مثيل SearXNG“ |
| Metasuchmaschine | metasearch engine | محرك بحث وصفي | |
| Kontingent / Monatskontingent | quota / monthly quota | الحصة / الحصة الشهرية | Tavily HTTP 432 |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | حد الإنفاق (الدفع حسب الاستخدام) | Tavily HTTP 433 |
| Credit | credit | رصيد | Abrechnungseinheit von Tavily; Plural: رصيد واحد / رصيدان / # أرصدة / # رصيدًا / # رصيد |
| Schlüssel holen | Get a key | الحصول على مفتاح | „الحصول على مفتاح من Tavily“ |
| Suchindizes Dritter | third-party search indexes | فهارس بحث تابعة لجهات خارجية | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | تشغيل البحث على الويب؟ / مفهوم، تشغيل | |
| Web an | Web on | الويب مفعّل | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | المواد: / الويب: | Quellenliste unter der Antwort (nicht die Quellspalte) |
| Keine Web-Treffer | No web results | لا توجد نتائج من الويب | |
| Websuche nicht verfügbar | Web search unavailable | البحث على الويب غير متاح | |
| Quellen: | Sources: | المصادر: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | الوصول (التحقق) | „جارٍ التحقق من الوصول إلى Tavily…“ |
| Trotzdem speichern | Save anyway | الحفظ على أي حال | |
| Nicht gespeichert: … | Not saved: … | لم يتم الحفظ: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | تم الحفظ دون تحقق | |
| Tavily-Konto öffnen | Open Tavily account | فتح حساب Tavily | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | المستخدم هذا الشهر وفقًا لـ Tavily: {used} من {limit} | Zahlen über die Kultur, „رصيد“ über ICU-Plural |
| Einstellungen der Websuche | Web search settings | إعدادات البحث على الويب | ⚙ in der Seitenleiste |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ فتح الإعدادات | |
| Im Internet suchen nach | Search the web for | البحث على الويب عن | Suchfeld der Datentabelle |
| Suchtext | search text | نص البحث | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | البحث على الويب أيضًا عند إضافة صفوف | |
| Web: Titel | Web: title | Web: العنوان | „Web:“ in allen Sprachen gleich, lateinisch |
| Quellen aus dem Internet | Sources from the web | مصادر من الويب | Abschnitt im Bericht |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | تاريخ الاسترداد: … | |
| Websuche nach „…“ | Web search for “…” | البحث على الويب عن «…» | |
| … Quellen aus dem Internet zitiert | … web sources cited | تم الاستشهاد بـ … من مصادر الويب | Zählphrase über ICU-Plural |
| … stützt sich auf das Internet | … is based on the web | … يستند إلى الويب | |
