<!-- quelle: 167116bc3c18 -->
# Installing on Linux

StudyScope runs on 64-bit systems (x86_64) with a desktop. You need at least Ubuntu 24.04, Debian 13 or Fedora 39. StudyScope does not start on older systems such as Ubuntu 22.04 or Debian 12.

## Installing {#linux-installieren}

1. Open the StudyScope download page: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Download `StudyScope-linux-x64.tar.gz`.
3. Open a terminal in your download folder.
4. Enter these three lines one after the other:

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

The wizard then opens. Go through it with {{SetupStrings:Button_Next}} and click {{SetupStrings:Button_Install}}. Afterwards you will find StudyScope in the application menu.

## If something is missing {#linux-pakete}

If a system package is missing, the script shows the right command, usually `sudo apt install …`. Run it, then start `bash install.sh` again.

- **Boxes instead of symbols:** Install an emoji font, on Ubuntu with `sudo apt install fonts-noto-color-emoji`.
- **Arabic, Chinese or Japanese characters are missing:** `sudo apt install fonts-noto-core fonts-noto-cjk`.

## What is different on Linux {#linux-unterschiede}

- **Reading aloud:** The system voice is often not available on Linux. Use the offline voice instead.
- **Printing:** Print in portrait format. In landscape format you get blank pages.
- **Keys:** StudyScope protects your API keys with the keyring of your account. If it is locked, Linux asks for your password as soon as a key is needed.
