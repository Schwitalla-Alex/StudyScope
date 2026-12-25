<!-- quelle: 714219d8a502 -->
# 配置文件和文档

一个配置文件对应一个学科领域，例如一门课程。每个配置文件都有自己的文档、学习成果和 AI 设置，因此不会混在一起。

![包含配置文件和文档的侧边栏](seitenleiste.webp "① 选择配置文件，② 新建配置文件，③ 勾选文档，④ 从列表中移除")

## 创建配置文件 {#profile-anlegen}

1. 单击配置文件列表旁的 **+**（②）。
2. 输入名称，例如“生物”。
3. 单击{{Sidebar_CreateAndConfigure}}。
4. 随后会打开 AI 设置。按照[关于 AI 的章节](#ki-einrichten)中的说明，为此配置文件选择 AI。

![创建新配置文件](profil-neu.webp "创建新配置文件")

要切换配置文件，请在列表中选择（①）。

::: hinweis
**删除配置文件**：回收站图标 🗑️ 会删除当前打开的配置文件。StudyScope 会先请你确认。StudyScope 在此配置文件中生成的所有内容也会一并删除：抽认卡、测验问题、报告、音频文件以及其他所有结果。此操作无法撤消。你自己的文档仍会保留在硬盘上。{{Profile_DefaultName}}配置文件无法删除。
:::

## 以前的配置文件留下的结果 {#profile-reste}

旧版 StudyScope 在删除配置文件时，会把结果留在硬盘上。您可以在 {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}} 中查看还剩下什么。

- {{Cleanup_Restore}}：将结果恢复为配置文件。您需要重新添加文档，并重新设置 AI。
- {{Common_Delete}}：永久删除结果。StudyScope 会先询问您。

如果您用以前的名称新建配置文件，StudyScope 会询问您要保留还是删除旧结果。

## 添加文档 {#dokumente-hinzufuegen}

1. 单击{{Sidebar_AddDocument}}。
2. 选择一个文件并确认。

StudyScope 可以读取以下文件：

| 文件 | 适用于 |
|---|---|
| `.pdf` | 讲义、幻灯片、书籍 |
| `.txt` | 笔记和简单文本 |
| `.csv` | 表格 |

- **Word 或 PowerPoint**：在相应程序中将文件另存为 PDF，然后添加该 PDF。
- **扫描的页面**：扫描件往往只是图片，不含可读取的文本。你可以试一下：在 PDF 程序中能选中单个词语吗？如果不能，就需要先对文件进行文字识别（OCR）。

## 勾选和取消勾选文档 {#dokumente-anhaken}

StudyScope 只使用已勾选的文档（③）。聊天和其他所有选项卡都是如此。

- {{Sidebar_SelectAll}}和{{Sidebar_DeselectAll}}可一次更改所有文档。
- 列表很长时，可以使用{{Sidebar_SearchPlaceholder}}：输入文件名的一部分，就只会显示匹配的文档。
- 双击名称可打开文件。

::: tipp
只勾选你正在学习的内容。这样结果更准确，速度也更快。
:::

## 移除文档 {#dokumente-entfernen}

单击文档旁的 ✕（④）。文档只会从列表中消失，文件本身仍在原处。

如果名称带有删除线，并且前面有 ⚠️，说明 StudyScope 找不到该文件。它可能已被移动、重命名或删除。请移除该条目，然后重新添加文件。

带 💬 的条目是你[保存为文档](#chat-uebernehmen)的 AI 回答。
