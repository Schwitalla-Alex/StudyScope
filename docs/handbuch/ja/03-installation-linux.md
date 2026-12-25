<!-- quelle: 167116bc3c18 -->
# Linuxにインストールする

StudyScopeは、デスクトップ画面のある64ビット (x86_64) のシステムで動きます。Ubuntu 24.04、Debian 13、Fedora 39か、それより新しいものが必要です。Ubuntu 22.04やDebian 12のような古いシステムでは起動しません。

## インストールする {#linux-installieren}

1. StudyScopeのダウンロード ページを開きます: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. `StudyScope-linux-x64.tar.gz`をダウンロードします。
3. ダウンロード先のフォルダーでターミナルを開きます。
4. 次の3行を、1行ずつ順番に入力します。

```
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

すると、ウィザードが開きます。{{SetupStrings:Button_Next}}をクリックして進み、{{SetupStrings:Button_Install}}をクリックします。インストールが終わると、アプリケーション メニューにStudyScopeが表示されます。

## 足りないものがあるとき {#linux-pakete}

システムのパッケージが足りないときは、必要なコマンドが表示されます。たいていは`sudo apt install …`です。それを実行してから、もう一度`bash install.sh`を実行してください。

- **記号が四角になる**: 絵文字フォントをインストールします。Ubuntuでは`sudo apt install fonts-noto-color-emoji`を実行します。
- **アラビア語、中国語、日本語の文字が表示されない**: `sudo apt install fonts-noto-core fonts-noto-cjk`を実行します。

## Linuxで異なる点 {#linux-unterschiede}

- **読み上げ**: Linuxでは、システム音声を使えないことがよくあります。日本語のテキストにはGemini TTSを使ってください。ほかのほとんどの言語では、オフライン音声も使えます。
- **印刷**: 縦向きで印刷してください。横向きにすると、白紙のページが出てきます。
- **キー**: StudyScopeは、アカウントのキーリングを使ってAPIキーを保護します。キーリングがロックされていると、キーが必要になったときにLinuxがパスワードをたずねます。
