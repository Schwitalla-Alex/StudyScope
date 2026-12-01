## Japanisch (ja)

Verbindliche Begriffe und Regeln für die japanische Oberfläche. Grundlage ist `docs/i18n-glossar.md` (Deutsch → Englisch); übersetzt wird aus dem Deutschen und dem Englischen (Bedeutung des Deutschen, Knappheit des Englischen). Maßstab sind der Microsoft-Styleguide für Japanisch und die Begriffe von Windows 11/Office ja-JP.

### Grundregeln

| Thema | Regel |
|---|---|
| Stil | Sätze (Meldungen, Hinweise, Erklärungen) im höflichen です/ます-Stil („ファイルを保存しました。“, „ドキュメントを選択してください。“). Keine Anrede „あなた“, wo sie nicht nötig ist; Subjekt weglassen. Keine Keigo-Übertreibung (kein „～させていただきます“). |
| Knöpfe und Menübefehle | Knapp wie in Windows/Office, Substantiv bzw. Verbstamm ohne ます: „保存“, „キャンセル“, „閉じる“, „削除“, „ファイルを開く…“, „フラッシュカードを作成“. Überschriften und Reiter als Substantiv („設定“, „表示“, „エクスポート“). Laufende Vorgänge mit „中…“ („保存中…“, „回答を生成中…“). Fragen in Dialogtiteln: „プロファイルを削除しますか?“ |
| Katakana-Langvokal | Microsoft-Regel (seit 2008): Langvokalzeichen ー auch am Wortende bei -er/-or/-ar/-y: コンピューター, ユーザー, フォルダー, サーバー, プロバイダー, ブラウザー, エクスプローラー, フィルター, ヘッダー, メモリー, ライブラリ (Ausnahme wie Microsoft: ライブラリ, ディレクトリ, エントリ, カテゴリ ohne ー). |
| Satzzeichen | 、 und 。 (vollbreit). Fragezeichen und Ausrufezeichen wie in Windows 11 ja-JP halbbreit „?“/„!“ direkt am Satzende („削除しますか?“); folgt weiterer Text, ein halbbreites Leerzeichen. Doppelpunkt halbbreit „:“ bei Beschriftungen („出典:“), danach ein Leerzeichen nur, wenn ein Wert folgt („ファイル: {name}“). Mittelpunkt „・“ für Aufzählungen von Begriffen. Schrägstrich „/“ halbbreit. |
| Klammern | Wie in Windows/Office ja-JP halbbreite Klammern ( ) – im Satz mit halbbreitem Leerzeichen vor „(“ und nach „)“, nicht vor Satzzeichen („名前を付けて保存 (F12)“, „ダミーAI (テストモード)“, „…を確認してください ({error})。“). Am Anfang eines Textes ohne Leerzeichen („(正解は複数あります)“). Vollbreite （） nicht verwenden. |
| Anführungszeichen | 「…」, verschachtelt 『…』. Namen von Oberflächenelementen (Knöpfe, Menüs, Reiter, Einstellungsabschnitte) wie im Microsoft-Styleguide in eckigen Klammern mit halbbreitem Leerzeichen davor und danach im Satz: „[保存] をクリックします“, „[設定] › [エクスポート] で …“; Menüpfade mit „›“. Keine geraden "…" im sichtbaren Text. Datei- und Profilnamen in Platzhaltern ebenfalls in 「{name}」. |
| Leerzeichen | Kein Leerzeichen zwischen japanischen Zeichen. Festlegung wie in Windows 11/Office ja-JP: **kein** Leerzeichen zwischen japanischem Text und lateinischen Wörtern, Produktnamen, Platzhaltern oder Ziffern („StudyScopeの設定“, „{count}件“, „Geminiの音声“). Microsoft-Komposita aus zwei Katakana-Wörtern behalten das Leerzeichen wie im Microsoft-Glossar („ステータス バー“, „データ テーブル“, „オーディオ ファイル“). Leerzeichen innerhalb lateinischer Wortgruppen bleiben („LM Studio“). Ausnahmen wie in Windows: Nummer oder Version nach einem Gattungswort mit Leerzeichen („スライド {number}“, „バージョン {version}“, „問題 {number} / {total}“), Dateipfade als Platzhalter vor einer Partikel („{file} をコピーしています“), sowie halbbreite Leerzeichen um [UI-Elemente]. |
| Auslassung | „…“ als ein Zeichen (U+2026), direkt am Wort („ファイルを開く…“, „読み込み中…“). |
| Zahlen | Nur über Platzhalter und die Kultur ja-JP formatieren, nie im Text festschreiben. Zahl und Einheit ohne Leerzeichen (über Platzhalter: „{size} MB“ bleibt wie im Original, wenn die Einheit Teil des Platzhalters ist). |
| Einzahl/Mehrzahl (CLDR ja) | Nur die Kategorie `other`. Jede `plural`-Auswahl enthält genau `other` (=0/=1 zusätzlich erlaubt): `{count, plural, other {#枚のスライド}}`. Keine Mehrzahlformen im Japanischen; Zählwörter richtig: 件 (Treffer, Einträge, Dokumente, Fragen, Ergebnisse), 枚 (Folien, Karteikarten), 個 (Gegenstände, Knoten, Stichpunkte), ページ (Seiten), 行/列 (Zeilen/Spalten), 秒/分 (Zeit), 文字 (Zeichen), 回 (Male), つ (allgemein bei kleinen Zahlen vermeiden; lieber 個). |
| Abkürzungen | z. B. → 「例:」 bzw. „たとえば“, ca. → „約“, ggf. → „必要に応じて“, inkl. → „…を含む“, usw. → „など“, max./min. → „最大“/„最小“. |
| Einheiten | Wie im japanischen Explorer: バイト, KB, MB, GB; Zeit 秒, 分, 時間. |
| Tastennamen | Wie im japanischen Windows: Ctrl, Shift, Alt, Enter, Esc, Tab, Delete, Home, End, Page Up, Page Down lateinisch; Leertaste „Space“ (Microsoft ja: 「Space キー」 bzw. 「スペース キー」 – hier „Space“), Pfeiltasten „←/→キー“ bzw. „方向キー“. Kombinationen wie „Ctrl+B“. |
| KI erzeugt etwas | „作成“ auf Knöpfen („フラッシュカードを作成“), Status „作成中…“/„生成中…“; „生成“ wo die KI-Erzeugung betont wird („AIで生成“). |
| Benutzer legt etwas an | „作成“ („プロファイルを作成“) |
| Erneut durch die KI | „再生成“ |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » › usw. unverändert an derselben logischen Stelle. |
| Platzhalter, ICU | Namen und `'…'`-Regeln wie im Original. Ein Apostroph kommt im Japanischen nicht vor; falls nötig typografisch ’. |
| Steuerzeichen | Keine Steuerzeichen, keine Tabulatoren im Text. |
| Wortstellung | Platzhalter dürfen frei umgestellt werden (Verb am Satzende). Nie Teile per Verkettung annehmen. |

### Tasten

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Space | „Spaceキー“ im Fließtext |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | ←キー / →キー | |
| Doppelklick | double-click | ダブルクリック | |
| Mausrad | mouse wheel | マウスホイール | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + プラス / Ctrl + マイナス | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint, Hugging Face.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON („PDFファイル“, „PDFにエクスポート“).
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** bleiben deutsch; übersetzt wird nur die Anzeige.
- **Quellmarken und Kennungen:** „[W1]“, „Web:“ in der Quellspalte der Datentabelle; „Credit“ von Tavily im Fließtext als „クレジット“.

### Allgemeine Oberfläche

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | 設定 | wie Windows 11 |
| Profil | profile | プロファイル | wie Microsoft |
| Profil / Thema | Profile / topic | プロファイル / トピック | |
| Themengebiet | subject area | 分野 | |
| Neues Profil… | New profile… | 新しいプロファイル… | |
| Datei öffnen… | Open file… | ファイルを開く… | |
| Hilfe | Help | ヘルプ | |
| Über StudyScope | About StudyScope | StudyScopeについて | |
| StudyScope unterstützen | Support StudyScope | StudyScopeを支援 | |
| Anwendung schließen | Exit | 終了 | |
| Reiter | tab | タブ | |
| Zoom (der Oberfläche) | zoom | ズーム | „インターフェイスのズーム“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | 拡大 / 縮小 | |
| Standardgröße | default size | 既定のサイズ | |
| » Mehr | » More | » その他 | |
| Seitenleiste | sidebar | サイドバー | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | サイドバーの折りたたみ/展開 | |
| Statusleiste | status bar | ステータス バー | Microsoft schreibt mit Leerzeichen |
| Menü | menu | メニュー | |
| Fenster | window | ウィンドウ | |
| Vollbild | full screen | 全画面表示 | |
| Vortragsmodus | presentation mode | 発表者モード | |
| Ansicht | view | 表示 | |
| Abschnitt | section | セクション | |
| Darstellung | Appearance | 外観 | |
| Farbschema | Color scheme | 配色 | |
| Hell / Dunkel / System | Light / Dark / System | ライト / ダーク / システム | „Wie System“ → „システム設定に従う“ |
| Zurzeit: | Currently: | 現在: | |
| Sprache | Language | 言語 | |
| Oberfläche | interface | インターフェイス | Microsoft-Schreibweise |
| Profil „Standard“ (Anzeige) | Default | 既定 | nur Anzeige |
| Sprache der KI-Ergebnisse | AI output language | AIの出力言語 | „Wie Oberfläche“ → „インターフェイスと同じ“, „Wie Unterlagen“ → „資料と同じ“ |
| Übersetzungsfehler melden | Report a translation error | 翻訳の誤りを報告 | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Speichern | Save | 保存 | |
| Abbrechen | Cancel | キャンセル | |
| Schließen | Close | 閉じる | |
| Übernehmen | Apply | 適用 | |
| Löschen | Delete | 削除 | |
| Umbenennen | Rename | 名前の変更 | |
| Bearbeiten | Edit | 編集 | |
| Hinzufügen | Add | 追加 | |
| Exportieren / Export | Export | エクスポート | |
| Drucken / PDF | Print / PDF | 印刷 / PDF | |
| Kopieren | Copy | コピー | |
| Senden | Send | 送信 | |
| Erneut versuchen | Try again | 再試行 | |
| Weiter / Zurück | Next / Back | 次へ / 戻る | |
| Fertig | Done | 完了 | |
| Alle an / Alle aus | Select all / Clear all | すべて選択 / すべて解除 | |
| Aufklappen / Zuklappen | Expand / Collapse | 展開 / 折りたたむ | |
| Im Browser öffnen | Open in browser | ブラウザーで開く | |
| Meldung schließen | Dismiss message | メッセージを閉じる | |
| Technische Details | Technical details | 技術的な詳細 | |

### Meldungen

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | 注意 | |
| Tipp | Tip | ヒント | |
| Warnung | Warning | 警告 | |
| Fehler | Error | エラー | |
| Fehler beim … | Could not … | …できませんでした | „ファイルを保存できませんでした: {0}“ |
| … wurde abgebrochen. | … was canceled. | …はキャンセルされました。 | |
| … erfolgreich gespeichert | … saved | …を保存しました | |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | 左側でドキュメントを1つ以上選択してください。 | |
| nicht verfügbar | not available | 利用できません | |

### KI-Anbindung

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| KI | AI | AI | |
| KI-Modell | AI model | AIモデル | |
| Chat-KI | chat AI | チャットAI | |
| Anbieter | provider | プロバイダー | |
| Fake-KI (Testmodus) | Fake AI (test mode) | ダミーAI (テストモード) | |
| Lokal | local | ローカル | „Ollama (ローカル)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | カスタム (OpenAI互換) | |
| API-Schlüssel | API key | APIキー | |
| Endpunkt / Server-Adresse | endpoint / server URL | エンドポイント / サーバーのURL | |
| Modelle suchen | Find models | モデルを検索 | |
| Modelle online abrufen | Fetch models online | モデルをオンラインで取得 | |
| Speichern & Verbinden | Save & connect | 保存して接続 | |
| Verbindung testen | Test connection | 接続をテスト | |
| Zeitüberschreitung | timeout | タイムアウト | |
| Kontingent | quota | クォータ | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScopeが考えています… | |
| Antwortet … | Answering… | 回答中… | |
| Schlüsselbund (Linux) | keyring | キーリング | |

### Dokumente und Chat

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | ドキュメント | Zählwort 件 |
| aktivierte / angehakte Dokumente | selected documents | 選択したドキュメント | |
| fehlt (Datei nicht gefunden) | missing | ファイルが見つかりません | |
| Unterlagen | materials | 資料 | „自分の資料に基づいて“ |
| Textstelle(n) | passage(s) | テキスト箇所 | Zählwort 件 („{count}件の箇所“) |
| Auszüge | excerpts | 抜粋 | |
| Quelle / Quelldokumente | source / source documents | ソース / ソース ドキュメント | „出典“ in Exporten/Berichten |
| Chat & Fragen | Chat & questions | チャットと質問 | |
| Gesprächsverlauf | conversation history | 会話履歴 | |
| Chat-Protokoll | chat log | チャット ログ | |
| Sie / Assistent (KI) | You / Assistant (AI) | あなた / アシスタント (AI) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | 役に立った / 役に立たなかった | |

### Lernen

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | フラッシュカード | |
| Karteikarte(n) | flashcard(s) | フラッシュカード | Zählwort 枚 |
| Stapel | deck | デッキ | |
| Lernstand | learning progress | 学習の進捗状況 | |
| Vorderseite / Rückseite | front / back | 表面 / 裏面 | |
| Umdrehen | Flip | 裏返す | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | わかった / わからなかった | |
| Mindmap | mind map | マインドマップ | |
| Ast / Hauptast | branch / main branch | ブランチ / メイン ブランチ | |
| Knoten | node | ノード | Zählwort 個 |
| Thema / Unterthema | topic / subtopic | トピック / サブトピック | |
| Im Chat erklären lassen | Explain in chat | チャットで説明 | |
| Präsentation | presentation | プレゼンテーション | |
| Folie(n) | slide(s) | スライド | Zählwort 枚 |
| Titelfolie | title slide | タイトル スライド | wie PowerPoint |
| Stichpunkt(e) | bullet point(s) | 箇条書き | Zählwort 個 |
| Sprechernotizen | speaker notes | ノート | wie PowerPoint ja („ノート“), im Fließtext „発表者のノート“ |
| Quiz | quiz | クイズ | |
| Frage / Antwort | question / answer | 質問 / 回答 | im Quiz „問題 / 解答“ für Fragen mit Auswahl |
| Fragenpool | question pool | 問題プール | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | 単一選択 / 複数選択 | |
| Wahr / Falsch | True / False | 正 / 誤 | Fragetyp „正誤“ |
| Richtig / Falsch | Correct / Incorrect | 正解 / 不正解 | |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | 練習モード / 試験モード | |
| Falsche wiederholen | Retry incorrect | 間違えた問題を再挑戦 | |
| Ergebnis / Verlauf | result / history | 結果 / 履歴 | |

### Datentabelle und Bericht

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | データ テーブル | |
| Zeile / Spalte | row / column | 行 / 列 | wie Excel |
| Zelle | cell | セル | |
| Kopfzeile | header row | 見出し行 | |
| Sortieren / Filter | sort / filter | 並べ替え / フィルター | |
| Weitere Zeilen ergänzen | Add more rows | 行を追加 | |
| Vorlage | template | テンプレート | |
| Zeitleiste | timeline | タイムライン | |
| Bericht(e) | report(s) | レポート | |
| Studio-Inhalte einbetten | Embed studio content | スタジオのコンテンツを埋め込む | |
| Zusammenfassung | summary | 要約 | |
| Begriffe / Glossar | terms / glossary | 用語 / 用語集 | |
| Merksatz | key takeaway | 要点 | |
| Selbsttest | self-test | 自己テスト | |
| Eigene Vorgabe | Custom instructions | カスタム指示 | |
| Ihre Vorgabe | Your instructions | 指示 | |
| Quelle (Spalte) | source | 出典 | gespeicherter Name bleibt „Quelle“ |
| Grundlage: … | Based on: … | 基にした資料: … | |
| Lernübersicht | Study guide | 学習ガイド | |
| Zusammenfassung / Briefing | Summary / briefing | 要約 / ブリーフィング | |
| Eingebettet | Embedded | 埋め込み済み | |
| Wiederholung (doppelte Zeile) | duplicate | 重複 | |
| Spaltenangabe „durch Komma getrennt“ | separated by commas | 半角コンマ (,) で区切る | `ParseColumns` trennt nur an `,` `;` `|` – Beispiele daher mit „, “, nicht mit „、“ |

### Audio und Video

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | 音声の要約 | |
| Sprachausgabe | Text-to-speech | 音声読み上げ | Abschnitt und Karte |
| Systemstimme | system voice | システム音声 | |
| Offline-Stimme | offline voice | オフライン音声 | „オフライン音声を設定“, „オフライン音声を管理“ |
| Stimme / Stimmen | voice / voices | 音声 | |
| Sprecher / Sprecherin | speaker / narrator | ナレーター | Anzeige „ナレーター“ |
| Moderatorin / Experte | host / expert | 司会者 / 専門家 | |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | 要約 / ポッドキャスト形式の対話 / 短いブリーフィング | |
| kurz / mittel / lang | short / medium / long | 短い / 中程度 / 長い | |
| Schwerpunkt | focus | 重点 | |
| Skript | script | 台本 | |
| Beitrag | episode | エピソード | |
| Abschnitt (Skript) | segment | セグメント | |
| Audiodatei | audio file | オーディオ ファイル | |
| Tonspur | audio track | オーディオ トラック | |
| Wiedergabe / Abspielen | playback / play | 再生 | |
| Tempo | speed | 速度 | |
| Erklärvideo | explainer video | 解説動画 | |
| Videoübersicht | video overview | 動画の概要 | |
| Szene(n) | scene(s) | シーン | Zählwort 個 („{count}個のシーン“) |
| Sprechtext(e) | narration | ナレーション | |
| vertont | narrated | 音声付き | |
| zusammensetzen (Audio) | combine | 結合 | |
| veraltet | outdated | 古い | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | 見積もり / 長さ / コスト | |
| Einführungspreis | introductory price | 導入価格 | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region | Settings › Time & language › Language & region | 設定 › 時刻と言語 › 言語と地域 | Windows 11 ja – bitte prüfen |
| Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | 時刻と言語 › 音声認識 › 音声の管理 › 音声を追加 | bitte prüfen |
| „Sprachausgabe“ (Windows-Sprachpaket) | “Text-to-speech” | 「音声合成」 | bitte prüfen |
| kostenlose Stufe | free tier | 無料枠 | Gemini |
| Audiodatei erzeugen | Generate audio file | オーディオ ファイルを生成 | |
| Audio zusammensetzen | Combine audio | 音声を結合 | |
| pausiert | paused | 一時停止中 | |

### Installationsprogramm

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | セットアップ / ウィザード | |
| Installationsordner / Zielordner | installation folder / destination folder | インストール先フォルダー / 保存先フォルダー | |
| Standardordner | default folder | 既定のフォルダー | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | スタート メニューのショートカット / デスクトップのショートカット | |
| Eintrag im Anwendungsmenü | application menu entry | アプリケーション メニューの項目 | Linux |
| Benutzerdaten | user data | ユーザー データ | |
| Neuinstallation / Update | new installation / update | 新規インストール / 更新 | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | インストール / 更新 / アンインストール | |
| Fertig stellen | Finish | 完了 | |
| StudyScope deinstallieren | Uninstall StudyScope | StudyScopeをアンインストール | |
| Endgültig löschen | Delete permanently | 完全に削除 | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | 設定 → アプリ → インストールされているアプリ | bitte prüfen |
| Entwickler-Build | developer build | 開発者ビルド | |

### Exporte

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | 目次 | |
| F: / A: | Q: / A: | Q: / A: | wie im Englischen, im Japanischen üblich |
| Lösung / Lösungen | Solution / Solutions | 解答 | |
| Prüfen | Check | 答え合わせ | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | 正解! / 不正解です。 | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (正解は複数あります) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | すべて展開 / すべて折りたたむ | |
| Alle umdrehen | Flip all | すべて裏返す | |
| Erstellt mit StudyScope | Created with StudyScope | StudyScopeで作成 | |
| erstellt am … | created … | 作成日: … | |
| Quellen: … | Sources: … | 出典: … | |
| vertont mit … | narrated with … | 音声: … | |
| mit Ton / ohne Ton | with sound / without sound | 音声あり / 音声なし | |
| Sprechtexte je Folie | Narration per slide | スライドごとのナレーション | |
| Vorige / Nächste Folie | Previous / Next slide | 前のスライド / 次のスライド | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | 「StudyScope 質問」 | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | 「タイトル」「フッター」「スライド番号」 | wie im japanischen PowerPoint |

### Websuche

| Deutsch | Englisch | Japanisch | Hinweis |
|---|---|---|---|
| Websuche | web search | Web検索 | Abschnitt „🌐 Web検索“ |
| Suchdienst | search provider | 検索サービス | |
| Kein Suchdienst | No search provider | 検索サービスなし | |
| Auch im Internet suchen | Also search the web | インターネットも検索 | |
| Treffer (der Suche) | result(s) | 検索結果 | Zählwort 件 |
| Web-Quelle | web source | Webソース | |
| Suchanfrage | search query | 検索クエリ | |
| Instanz (SearXNG) | instance | インスタンス | |
| Metasuchmaschine | metasearch engine | メタ検索エンジン | |
| Kontingent / Monatskontingent | quota / monthly quota | クォータ / 月間クォータ | |
| Ausgabengrenze (Pay-as-you-go) | spending limit | 支出上限 (従量課金) | |
| Credit | credit | クレジット | |
| Schlüssel holen | Get a key | キーを取得 | |
| Suchindizes Dritter | third-party search indexes | サードパーティの検索インデックス | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Web検索をオンにしますか? / 了解してオンにする | |
| Web an | Web on | Web オン | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | 資料: / Web: | |
| Keine Web-Treffer | No web results | Webの検索結果なし | |
| Websuche nicht verfügbar | Web search unavailable | Web検索を利用できません | |
| Trotzdem speichern | Save anyway | このまま保存 | |
| Nicht gespeichert: … | Not saved: … | 保存されていません: … | |
| Tavily-Konto öffnen | Open Tavily account | Tavilyアカウントを開く | |
| Im Internet suchen nach | Search the web for | インターネットで検索する語句 | |
| Quellen aus dem Internet | Sources from the web | インターネット上の出典 | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | 取得日: … | |
| Websuche nach „…“ | Web search for “…” | 「…」のWeb検索 | |
