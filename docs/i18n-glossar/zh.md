## Chinesisch, vereinfacht (zh)

Glossar Deutsch → Englisch → Chinesisch (vereinfacht, Festland, `zh`) für die Oberfläche von StudyScope. Grundlage ist `docs/i18n-glossar.md`; übersetzt wird aus dem Deutschen und dem Englischen (Bedeutung des Deutschen, Knappheit des Englischen). Vorbild sind der Microsoft-Styleguide für Chinesisch (vereinfacht) sowie Windows 11 und Office in zh-CN. Verbindlich: Wer einen Begriff hier findet, nimmt genau diese Form – auch in Meldungen, die den Begriff nur erwähnen (Knopf und Meldung müssen übereinstimmen).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | „你“ wie im Microsoft-Styleguide und in Windows 11 (nicht „您“), durchgehend. Pronomen nur wo nötig; Meldungen bevorzugt unpersönlich („文件已保存。“, „无法打开文件。“). Bitten mit „请“ nur in Anweisungen („请在左侧至少选择一个文档。“), nicht in jeder Meldung. |
| Knöpfe und Menübefehle | Knappe Verben bzw. Verb + Objekt wie in Windows/Office: „保存“, „取消“, „关闭“, „删除“, „打开文件…“, „测试连接“, „生成抽认卡“. Überschriften und Reiter als Substantiv („设置“, „外观“, „导出“). Laufende Vorgänge mit „正在…“ + „…“: „正在保存…“, „正在生成回答…“. Abgeschlossene Vorgänge mit „已…“: „已保存报告。“, „已删除配置文件。“. Fragen in Dialogtiteln: „删除配置文件？“, „开启网络搜索？“. |
| Satzzeichen | Im chinesischen Text Satzzeichen in **voller Breite**: ，。：；！？（）、. Kein Leerzeichen vor oder nach vollbreiten Satzzeichen. Aufzählungskomma „、“ zwischen gleichrangigen Wörtern. In Kennungen, die in allen Sprachen gleich bleiben (`Web:`, `[W1]`, Dateinamen, Befehle, Tastenkombinationen, Code), bleiben die lateinischen Zeichen. Steht ein Satz nur aus lateinischem Text in Klammern, halbbreite Klammern. |
| Anführungszeichen | “…” (U+201C/U+201D), verschachtelt ‘…’. Titel von Werken (Bücher, Berichte als Werk) in 《…》 – in der Oberfläche selten; Namen von Profilen, Dateien, Knöpfen in “…”. Nie gerade " oder ' im sichtbaren Text (ein gerades ' verschluckt in ICU-Texten `{ } #`). |
| Leerraum (Microsoft-Regel) | **Ein halbbreites Leerzeichen** zwischen chinesischen Zeichen und lateinischen Buchstaben bzw. Ziffern sowie Platzhaltern: „AI 模型“, „导出为 PDF“, „{count} 张幻灯片“, „Windows 设置“. **Kein** Leerzeichen neben vollbreiten Satzzeichen („（PDF）“, „“StudyScope””), zwischen Zahl und „%“ („{percent}%“) und innerhalb lateinischer Kennungen. Zahl und Einheit mit Leerzeichen („5 MB“, „3 秒“) – Einheiten kommen meist aus `MediaFormat`. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort: „打开文件…“, „正在保存…“. (Das chinesische Doppel-Auslassungszeichen „……“ nur im Fließtext, wenn wirklich ein Satz abbricht – in der Oberfläche nicht verwenden.) |
| Zahlen | Nur über Platzhalter (`{count}`, `#`), nie fest im Text; Format über die Kultur zh-CN. Datum/Uhrzeit nur über die Kultur. |
| Einzahl/Mehrzahl (CLDR zh) | Chinesisch kennt nur die Kategorie **`other`**. Jede `plural`-Auswahl enthält genau `other` (`=0`/`=1` zusätzlich erlaubt, z. B. `=0 {没有文档}`): `{count, plural, other {# 张幻灯片}}`. Das Zählwort gehört in die Phrase: 个 (文档、问题、主题、结果、场景、段落、文件), 张 (抽认卡、幻灯片、表格), 页 (Seiten), 行 / 列 (Zeilen/Spalten: „# 行“, „# 列“), 条 (Einträge, Meldungen, 来源), 份 (报告), 次 (Male). |
| Abkürzungen | Im Chinesischen ausschreiben: z. B. → „例如“, ca. → „约“, ggf. → „如有需要“, inkl. → „包括“, usw. → „等“, d. h. → „即“, max./min. → „最多/最少“. |
| Tastennamen | Wie im chinesischen Windows lateinisch: Ctrl, Shift, Alt, Enter, Esc, Tab, Delete, Home, End, Page Up, Page Down; Leertaste „空格键“; Pfeiltasten „向左键/向右键/向上键/向下键“. Kombinationen wie im Original („Ctrl+B“). |
| KI erzeugt etwas | „生成“ („生成抽认卡“, „生成思维导图“), Status „正在生成…“ |
| Benutzer legt etwas an | „创建“ / „新建“ („创建配置文件“, Menü „新建配置文件…“) |
| Erneut durch die KI | „重新生成“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 🌐 ▶ » › usw. unverändert an derselben Stelle |
| Menüpfade | Trenner „›“ wie im Original, Pfade wie im chinesischen Windows 11 („设置 › 时间和语言 › 语音“); das deutsche „→“ bleibt, wo es im Original steht. |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Apostroph kommt im Chinesischen nicht vor. Namen (`{name}`, `{file}`, `{title}`) in “…” oder nach Doppelpunkt („删除配置文件“{name}”？“). |
| Steuerzeichen | Keine Bidi- oder Steuerzeichen, keine geschützten Leerzeichen im Text. |
| Länge | Chinesisch ist meist deutlich kürzer als Deutsch und Englisch; Knöpfe und Reiter trotzdem knapp halten, keine Füllwörter. |

### Tasten

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | 空格键 | im Player-Hinweis kurz „空格“ |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | 向左键 / 向右键 | |
| Doppelklick | double-click | 双击 | |
| Mausrad | mouse wheel | 鼠标滚轮 | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + 加号 / Ctrl + 减号 | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Hugging Face, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („导出为 PDF“, „PDF 文件“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** bleiben deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle.

### Allgemeine Oberfläche

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | 设置 | wie Windows 11 |
| Profil | profile | 配置文件 | Microsoft-Begriff |
| Profil / Thema | Profile / topic | 配置文件 / 主题 | Beschriftung der Profilauswahl |
| Profil „Standard“ (Anzeige) | Default | 默认 | gespeichert bleibt „Standard“ |
| Themengebiet | subject area | 学科领域 | |
| Neues Profil… | New profile… | 新建配置文件… | |
| Datei öffnen… | Open file… | 打开文件… | |
| Hilfe | Help | 帮助 | |
| Über StudyScope | About StudyScope | 关于 StudyScope | |
| StudyScope unterstützen | Support StudyScope | 支持 StudyScope | |
| Anwendung schließen | Exit | 退出 | |
| Reiter | tab | 选项卡 | |
| Zoom (der Oberfläche) | zoom | 缩放 | „Zoom der Oberfläche“ → „界面缩放“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | 放大 / 缩小 | |
| Standardgröße | default size | 默认大小 | Zoom 100 % |
| » Mehr | » More | » 更多 | |
| Seitenleiste | sidebar | 侧边栏 | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | 折叠/展开侧边栏 | |
| Statusleiste | status bar | 状态栏 | |
| Menü | menu | 菜单 | |
| Fenster | window | 窗口 | |
| Vollbild | full screen | 全屏 | |
| Vortragsmodus | presentation mode | 演示模式 | |
| Ansicht | view | 视图 | |
| Abschnitt | section | 部分 | Einstellungsabschnitt |
| Darstellung | Appearance | 外观 | |
| Farbschema | Color scheme | 颜色模式 | wie Windows 11 |
| Hell / Dunkel / System | Light / Dark / System | 浅色 / 深色 / 跟随系统 | |
| Zurzeit: | Currently: | 当前： | |
| Sprache | Language | 语言 | |
| Oberfläche | interface | 界面 | |
| Sprache der KI-Ergebnisse | AI output language | AI 结果语言 | „Wie Oberfläche“ → „与界面相同“, „Wie Unterlagen“ → „与资料相同“ |
| Übersetzungsfehler melden | Report a translation error | 报告翻译错误 | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Speichern | Save | 保存 | |
| Abbrechen | Cancel | 取消 | |
| Schließen | Close | 关闭 | |
| Übernehmen | Apply | 应用 | |
| Löschen | Delete | 删除 | |
| Umbenennen | Rename | 重命名 | |
| Bearbeiten | Edit | 编辑 | |
| Hinzufügen | Add | 添加 | |
| Exportieren / Export | Export | 导出 | |
| Drucken / PDF | Print / PDF | 打印 / PDF | |
| Kopieren | Copy | 复制 | |
| Senden | Send | 发送 | |
| Erneut versuchen | Try again | 重试 | |
| Weiter / Zurück | Next / Back | 下一步 / 上一步 | im Assistenten; Blättern „下一张/上一张“ |
| Fertig | Done | 完成 | |
| Alle an / Alle aus | Select all / Clear all | 全选 / 全部取消 | |
| Aufklappen / Zuklappen | Expand / Collapse | 展开 / 折叠 | |
| Im Browser öffnen | Open in browser | 在浏览器中打开 | |
| Meldung schließen | Dismiss message | 关闭消息 | |
| Technische Details | Technical details | 技术详细信息 | wie Windows |

### Meldungen

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | 注意 | |
| Tipp | Tip | 提示 | |
| Warnung | Warning | 警告 | |
| Fehler | Error | 错误 | |
| Fehler beim … | Could not … | 无法… | „无法保存文件：{0}“ |
| … wurde abgebrochen. | … was canceled. | 已取消… | |
| … erfolgreich gespeichert | … saved | 已保存… | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | 请在左侧至少选择一个文档。 | |
| nicht verfügbar | not available | 不可用 | |

### KI-Anbindung

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | wie Microsoft zh-CN („AI 模型“); „人工智能“ nur in Fließtext, wo nötig |
| KI-Modell | AI model | AI 模型 | |
| Chat-KI | chat AI | 聊天 AI | |
| Anbieter | provider | 提供商 | |
| Fake-KI (Testmodus) | Fake AI (test mode) | 模拟 AI（测试模式） | |
| Lokal | local | 本地 | „Ollama（本地）“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | 自定义（兼容 OpenAI） | |
| API-Schlüssel | API key | API 密钥 | |
| Endpunkt / Server-Adresse | endpoint / server URL | 终结点 / 服务器地址 | Microsoft-Begriff „终结点“ |
| Modelle suchen | Find models | 查找模型 | |
| Modelle online abrufen | Fetch models online | 在线获取模型 | |
| Speichern & Verbinden | Save & connect | 保存并连接 | |
| Verbindung testen | Test connection | 测试连接 | |
| Zeitüberschreitung | timeout | 超时 | |
| Kontingent | quota | 配额 | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope 正在思考… | |
| Antwortet … | Answering… | 正在回答… | |
| Schlüsselbund (Linux) | keyring | 密钥环 | wie im chinesischen GNOME |

### Dokumente und Chat

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | 文档 | Zählwort 个 |
| aktivierte / angehakte Dokumente | selected documents | 已选文档 | |
| fehlt (Datei nicht gefunden) | missing | 缺失 | |
| Unterlagen | materials | 资料 | „根据我的资料“ |
| Textstelle(n) | passage(s) | 文本片段 | Zählwort 个 |
| Auszüge | excerpts | 摘录 | |
| Quelle / Quelldokumente | source / source documents | 来源 / 来源文档 | |
| Chat & Fragen | Chat & questions | 聊天与提问 | Reitername |
| Gesprächsverlauf | conversation history | 对话记录 | |
| Chat-Protokoll | chat log | 聊天记录 | |
| Sie / Assistent (KI) | You / Assistant (AI) | 你 / 助手 | Rollenanzeige |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | 有帮助 / 没有帮助 | |

### Lernen

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | 抽认卡 | in Lern-Apps üblich; Zählwort 张 |
| Karteikarte(n) | flashcard(s) | 抽认卡 | |
| Stapel | deck | 卡组 | |
| Lernstand | learning progress | 学习进度 | |
| Vorderseite / Rückseite | front / back | 正面 / 背面 | |
| Umdrehen | Flip | 翻转 | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | 记得 / 不记得 | |
| Mindmap | mind map | 思维导图 | Zählwort 张 |
| Ast / Hauptast | branch / main branch | 分支 / 主分支 | |
| Knoten | node | 节点 | |
| Thema / Unterthema | topic / subtopic | 主题 / 子主题 | |
| Im Chat erklären lassen | Explain in chat | 在聊天中解释 | |
| Präsentation | presentation | 演示文稿 | wie PowerPoint |
| Folie(n) | slide(s) | 幻灯片 | Zählwort 张 |
| Titelfolie | title slide | 标题幻灯片 | |
| Stichpunkt(e) | bullet point(s) | 要点 | Zählwort 条 |
| Sprechernotizen | speaker notes | 演讲者备注 | |
| Quiz | quiz | 测验 | |
| Frage / Antwort | question / answer | 问题 / 答案 | |
| Fragenpool | question pool | 题库 | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | 单选题 / 多选题 | |
| Wahr / Falsch | True / False | 正确 / 错误 | Fragetyp „判断题“ |
| Richtig / Falsch | Correct / Incorrect | 回答正确 / 回答错误 | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | 练习模式 / 考试模式 | |
| Falsche wiederholen | Retry incorrect | 重做错题 | |
| Ergebnis / Verlauf | result / history | 结果 / 历史记录 | |

### Datentabelle und Bericht

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | 数据表 | Zählwort 张 |
| Zeile / Spalte | row / column | 行 / 列 | wie Excel |
| Zelle | cell | 单元格 | |
| Kopfzeile | header row | 标题行 | |
| Sortieren / Filter | sort / filter | 排序 / 筛选 | wie Excel |
| Weitere Zeilen ergänzen | Add more rows | 添加更多行 | |
| Vorlage | template | 模板 | |
| Zeitleiste | timeline | 时间线 | |
| Bericht(e) | report(s) | 报告 | Zählwort 份 |
| Studio-Inhalte einbetten | Embed studio content | 嵌入工作室内容 | |
| Zusammenfassung | summary | 摘要 | |
| Begriffe / Glossar | terms / glossary | 术语 / 术语表 | |
| Merksatz | key takeaway | 核心要点 | |
| Selbsttest | self-test | 自测 | |
| Eigene Vorgabe | Custom instructions | 自定义说明 | |
| Ihre Vorgabe | Your instructions | 你的说明 | |
| Quelle (Spalte) | source | 来源 | gespeicherter Name bleibt „Quelle“ |
| Grundlage: … | Based on: … | 依据：… | |
| Lernübersicht | Study guide | 学习指南 | |
| Zusammenfassung / Briefing | Summary / briefing | 摘要 / 简报 | |
| Eingebettet | Embedded | 已嵌入 | |
| Wiederholung (doppelte Zeile) | duplicate | 重复项 | |

### Audio und Video

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | 音频摘要 | |
| Sprachausgabe | Text-to-speech | 文本转语音 | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | 系统语音 | |
| Offline-Stimme | offline voice | 离线语音 | „设置离线语音“, „管理离线语音“ |
| Stimme / Stimmen | voice / voices | 语音 | wie Windows 11 („管理语音“) |
| Sprecher / Sprecherin | speaker / narrator | 讲述者 | Anzeige von „Sprecherin“ |
| Moderatorin / Experte | host / expert | 主持人 / 专家 | |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | 摘要 / 播客对话 / 简短简报 | nur Anzeige |
| kurz / mittel / lang | short / medium / long | 短 / 中 / 长 | |
| Schwerpunkt | focus | 重点 | |
| Skript | script | 脚本 | |
| Beitrag | episode | 节目 | |
| Abschnitt (Skript) | segment | 段落 | |
| Audiodatei | audio file | 音频文件 | |
| Tonspur | audio track | 音轨 | |
| Wiedergabe / Abspielen | playback / play | 播放 | |
| Tempo | speed | 速度 | |
| Erklärvideo | explainer video | 讲解视频 | |
| Videoübersicht | video overview | 视频概览 | |
| Szene(n) | scene(s) | 场景 | Zählwort 个 |
| Sprechtext(e) | narration | 旁白 | |
| vertont | narrated | 已配音 | |
| zusammensetzen (Audio) | combine | 合并 | |
| veraltet | outdated | 已过时 | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | 估算 / 时长 / 费用 | |
| Einführungspreis | introductory price | 推广价 | |
| Sprachausgabe (Option) | text-to-speech option | 文本转语音选项 | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | 设置 › 时间和语言 › 语言和区域 › 语言选项 | bitte prüfen |
| Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | 时间和语言 › 语音 › 管理语音 › 添加语音 | bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | “文本到语音转换” | Name der Sprachfunktion im chinesischen Windows, bitte prüfen |
| Kontingent | quota | 配额 | Gemini |
| kostenlose Stufe | free tier | 免费层级 | Gemini |
| Audiodatei erzeugen | Generate audio file | 生成音频文件 | |
| Audio zusammensetzen | Combine audio | 合并音频 | |
| pausiert | paused | 已暂停 | |

### Installationsprogramm

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | 安装程序 / 向导 | „StudyScope Setup“ → „StudyScope 安装程序“ |
| Installationsordner / Zielordner | installation folder / destination folder | 安装文件夹 / 目标文件夹 | |
| Standardordner | default folder | 默认文件夹 | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | “开始”菜单快捷方式 / 桌面快捷方式 | wie Windows |
| Eintrag im Anwendungsmenü | application menu entry | 应用程序菜单项 | Linux |
| Benutzerdaten | user data | 用户数据 | |
| Neuinstallation / Update | new installation / update | 全新安装 / 更新 | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | 安装 / 更新 / 卸载 | |
| Fertig stellen | Finish | 完成 | |
| StudyScope deinstallieren | Uninstall StudyScope | 卸载 StudyScope | |
| Endgültig löschen | Delete permanently | 永久删除 | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | 设置 → 应用 → 已安装的应用 | wie Windows 11, bitte prüfen |
| Entwickler-Build | developer build | 开发者版本 | |

### Exporte

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | 目录 | |
| F: / A: | Q: / A: | 问： / 答： | |
| Lösung / Lösungen | Solution / Solutions | 答案 | |
| Prüfen | Check | 检查 | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | 回答正确！ / 回答错误。 | |
| (mehrere Antworten richtig) | (more than one answer is correct) | （有多个正确答案） | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | 全部展开 / 全部折叠 | |
| Alle umdrehen | Flip all | 全部翻转 | |
| Erstellt mit StudyScope | Created with StudyScope | 使用 StudyScope 创建 | |
| erstellt am … | created … | 创建于 … | |
| Quellen: … | Sources: … | 来源：… | |
| vertont mit … | narrated with … | 配音：… | |
| mit Ton / ohne Ton | with sound / without sound | 有声 / 无声 | |
| Sprechtexte je Folie | Narration per slide | 每张幻灯片的旁白 | |
| Vorige / Nächste Folie | Previous / Next slide | 上一张 / 下一张幻灯片 | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | “StudyScope 问题” | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | “标题”、“页脚”、“幻灯片编号” | wie im chinesischen PowerPoint |

### Websuche

| Deutsch | Englisch | Chinesisch | Hinweis |
|---|---|---|---|
| Websuche | web search | 网络搜索 | Abschnitt „🌐 网络搜索“ |
| Suchdienst | search provider | 搜索服务 | |
| Kein Suchdienst | No search provider | 无搜索服务 | |
| Auch im Internet suchen | Also search the web | 同时搜索网络 | |
| Treffer (der Suche) | result(s) | 结果 | Zählwort 条 |
| Web-Quelle | web source | 网络来源 | |
| Suchanfrage | search query | 搜索查询 | |
| Instanz (SearXNG) | instance | 实例 | |
| Metasuchmaschine | metasearch engine | 元搜索引擎 | |
| Kontingent / Monatskontingent | quota / monthly quota | 配额 / 每月配额 | |
| Ausgabengrenze (Pay-as-you-go) | spending limit | 支出限额（按需付费） | |
| Credit | credit | 积分 | Abrechnungseinheit von Tavily |
| Schlüssel holen | Get a key | 获取密钥 | |
| Suchindizes Dritter | third-party search indexes | 第三方搜索索引 | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | 开启网络搜索？ / 我已了解，开启 | |
| Web an | Web on | 网络已开 | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | 资料： / 网络： | |
| Keine Web-Treffer | No web results | 无网络结果 | |
| Websuche nicht verfügbar | Web search unavailable | 网络搜索不可用 | |
| Quellen: | Sources: | 来源： | Chat-Protokoll |
| Zugang (prüfen) | access (check) | 访问权限（检查） | |
| Trotzdem speichern | Save anyway | 仍然保存 | |
| Nicht gespeichert: … | Not saved: … | 未保存：… | |
| gespeichert, aber nicht geprüft | saved, but not checked | 已保存，但未检查 | |
| Tavily-Konto öffnen | Open Tavily account | 打开 Tavily 帐户 | „帐户“ wie Microsoft |
| Einstellungen der Websuche | Web search settings | 网络搜索设置 | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ 打开设置 | |
| Im Internet suchen nach | Search the web for | 网络搜索内容 | Beschriftung des Suchfelds |
| Suchtext | search text | 搜索文本 | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | 添加行时同时搜索网络 | |
| Web: Titel | Web: title | Web: 标题 | „Web:“ unverändert |
| Quellen aus dem Internet | Sources from the web | 网络来源 | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | 访问日期：… | |
| Websuche nach „…“ | Web search for “…” | 网络搜索：“…” | |
