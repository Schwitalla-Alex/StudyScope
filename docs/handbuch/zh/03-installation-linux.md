<!-- quelle: 167116bc3c18 -->
# 在 Linux 上安装

StudyScope 可在带图形界面的 64 位系统（x86_64）上运行。至少需要 Ubuntu 24.04、Debian 13 或 Fedora 39。在 Ubuntu 22.04 或 Debian 12 等较旧的系统上，StudyScope 无法启动。

## 安装 {#linux-installieren}

1. 打开 StudyScope 的下载页面：[`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. 下载 `StudyScope-linux-x64.tar.gz`。
3. 在下载文件夹中打开终端。
4. 依次输入以下三行：

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

随后会打开安装向导。单击{{SetupStrings:Button_Next}}逐步操作，然后单击{{SetupStrings:Button_Install}}。安装完成后，你可以在应用程序菜单中找到 StudyScope。

## 如果缺少组件 {#linux-pakete}

如果缺少某个系统软件包，脚本会给出相应的命令，通常是 `sudo apt install …`。运行该命令，然后再次运行 `bash install.sh`。

- **图标显示为方框**：请安装表情符号字体，在 Ubuntu 上使用 `sudo apt install fonts-noto-color-emoji`。
- **缺少阿拉伯文、中文或日文字体**：`sudo apt install fonts-noto-core fonts-noto-cjk`。

## Linux 上的不同之处 {#linux-unterschiede}

- **朗读**：Linux 上往往没有系统语音。中文内容请使用 Gemini TTS。对于其他大多数语言，也可以使用离线语音。
- **打印**：请使用纵向打印。横向打印会得到空白页。
- **密钥**：StudyScope 使用你帐户的密钥环保护 API 密钥。如果密钥环已锁定，Linux 会在需要密钥时要求你输入密码。
