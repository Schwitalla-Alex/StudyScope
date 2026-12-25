<!-- quelle: 2707596f495a -->
# 更新、卸载和迁移

## 更新到新版本 {#update-neue-version}

StudyScope 不会自动更新。

1. 通过{{pfad:☰/Menu_Help/Menu_About}}查看你当前的版本。
2. 从下载页面下载新版本：[`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. 关闭 StudyScope。
4. 像首次安装时一样启动新文件。无需事先卸载旧版本。

你的配置文件、设置和学习进度都会保留。

## 卸载 StudyScope {#update-entfernen}

- **Windows**：打开 Windows 设置，依次选择“应用”和“已安装的应用”。找到 StudyScope，然后选择“卸载”。
- **Linux**：在应用程序菜单中右键单击 StudyScope，然后选择用于卸载的菜单项。

卸载程序会询问是否一并删除你的数据：{{SetupStrings:Uninstall_DeleteUserData}}。如果不勾选，数据会保留；如果勾选，数据将被永久删除。无论如何，StudyScope 都不会改动你自己的 PDF、TXT 和 CSV 文件。

## 数据保存在哪里 {#update-speicherort}

| 系统 | 你的数据 | 离线语音 |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

在 Windows 上，可以这样打开数据文件夹：按{{taste:Win+R}}，输入 `%APPDATA%\StudyScope`，然后按{{taste:Enter}}。

这个文件夹中存放着配置文件、抽认卡、测验问题以及其他所有结果。你的文档不在这里，StudyScope 只会记住它们的位置。

## 备份或迁移到另一台电脑 {#update-umzug}

1. 关闭 StudyScope。
2. 复制上表“你的数据”一列中的整个文件夹，例如复制到 U 盘。
3. 在新电脑上安装 StudyScope，然后将其关闭。
4. 将该文件夹复制到新电脑上的相同位置。
5. 同时复制你的文档。如果文档换了文件夹，请在 StudyScope 中重新添加。
6. 你使用离线语音吗？那就[重新下载语音](#audio-offline-stimme)。语音保存在单独的文件夹中，不会随之迁移。

::: hinweis
**API 密钥需要重新输入**。密钥与你原来的用户帐户绑定，在其他电脑上无法读取。这样，如果有人复制了这些文件，你也能受到保护。
:::
