<!-- quelle: b5110c5f89be -->
# 导出、打印和 ffmpeg

## 可以导出哪些格式？ {#exporte-formate}

| 选项卡 | 可保存为 |
|---|---|
| {{Tab_Chat}} | 文本 |
| {{Tab_Cards}} | PDF、Markdown |
| {{Tab_Mindmap}} | PDF、Markdown |
| {{Tab_Presentation}} | PowerPoint、PDF |
| {{Tab_Tables}} | Excel、CSV、Markdown、PDF |
| {{Tab_Audio}} | WAV、MP3、文本、Markdown |
| {{Tab_Video}} | MP4、HTML、MP3、文本、Markdown |
| {{Tab_Reports}} | Word、PDF、HTML、Markdown、文本 |

**Markdown** 是一种简单的文本格式，用少量符号表示标题和列表。许多笔记应用都能读取它。

## 打印和保存为 PDF {#exporte-drucken}

1. 单击打印按钮或 **PDF**。
2. 在打印窗口中选择打印机。如果需要 PDF 文件，请选择“另存为 PDF”或“打印到文件”。

在 Linux 上，请使用纵向打印。横向打印时，页面会是空白的。

## 用于 MP3 和 MP4 的 ffmpeg {#exporte-ffmpeg}

ffmpeg 是一个免费的附加程序。只有生成 MP3 和 MP4 文件时才需要它。

**Windows**：

1. 打开“开始”菜单，输入“Terminal”，然后按{{taste:Enter}}。
2. 输入 `winget install Gyan.FFmpeg`，然后按{{taste:Enter}}。
3. 重新启动 StudyScope。

**Linux（Ubuntu、Debian）**：`sudo apt install ffmpeg`

打开{{pfad:☰/Menu_Settings/Menu_SettingsExport}}，单击{{Export_Test}}，即可查看是否一切正常。
