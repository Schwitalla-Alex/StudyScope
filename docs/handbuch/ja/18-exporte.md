<!-- quelle: b5110c5f89be -->
# エクスポート、印刷、ffmpeg

## タブごとの保存形式 {#exporte-formate}

| タブ | 保存できる形式 |
|---|---|
| {{Tab_Chat}} | テキスト |
| {{Tab_Cards}} | PDF、Markdown |
| {{Tab_Mindmap}} | PDF、Markdown |
| {{Tab_Presentation}} | PowerPoint、PDF |
| {{Tab_Tables}} | Excel、CSV、Markdown、PDF |
| {{Tab_Audio}} | WAV、MP3、テキスト、Markdown |
| {{Tab_Video}} | MP4、HTML、MP3、テキスト、Markdown |
| {{Tab_Reports}} | Word、PDF、HTML、Markdown、テキスト |

**Markdown**は、見出しや箇条書きをいくつかの記号で表す、シンプルなテキスト形式です。多くのノート アプリで読み込めます。

## 印刷する、PDFとして保存する {#exporte-drucken}

1. 印刷のボタンか**PDF**をクリックします。
2. 印刷画面でプリンターを選びます。PDFファイルにする場合は、「PDFとして保存」または「ファイルに出力」を選びます。

Linuxでは縦向きで印刷してください。横向きにすると、ページが白紙になります。

## MP3とMP4に必要なffmpeg {#exporte-ffmpeg}

ffmpegは無料の追加プログラムです。必要なのは、MP3ファイルとMP4ファイルを作成するときだけです。

**Windows**:

1. スタート メニューを開き、「ターミナル」と入力して、{{taste:Enter}}を押します。
2. `winget install Gyan.FFmpeg`と入力して、{{taste:Enter}}を押します。
3. StudyScopeを起動し直します。

**Linux (Ubuntu、Debian)**: `sudo apt install ffmpeg`

正しく動くかどうかは、{{pfad:☰/Menu_Settings/Menu_SettingsExport}}の{{Export_Test}}で確認できます。
