<!-- quelle: b913b8a7e4ab -->
# Windowsにインストールする

StudyScopeは、Windows 10とWindows 11で動きます。インストールされるのは、自分のユーザー アカウントだけです。管理者の権限は必要ありません。

## ダウンロードして起動する {#windows-installieren}

1. StudyScopeのダウンロード ページを開きます: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. 名前の最後が`Setup.exe`のファイルをダウンロードします。
3. ファイルをダブルクリックして起動します。Windowsの青い警告が表示されたら、次の項目を読んでください。
4. {{SetupStrings:Button_Next}}をクリックして、ウィザードを進めます。ほとんどの場合、設定は最初のままで大丈夫です。
5. {{SetupStrings:Button_Install}}をクリックし、最後に{{SetupStrings:Button_Finish}}をクリックします。

![セットアップの最初のページ](setup.webp "セットアップの最初のページ")

## Windowsの警告が表示されたとき {#windows-warnung}

初めて起動すると、「WindowsによってPCが保護されました」と表示されることがよくあります。これは、ファイルが危険だという意味ではありません。Windowsがこのプログラムをまだ知らないだけです。StudyScopeにはデジタル署名がありません。署名には、たいてい有料の証明書が必要だからです。

![Windowsの警告と2つの手順](smartscreen.webp "①、②の順にクリックします")

1. 「詳細情報」というリンクをクリックします (①)。
2. 新しいボタンが表示されます。「実行」をクリックします (②)。

ウィンドウの色や細かい文言は、お使いの環境によって違うことがあります。

::: hinweis
**この操作は、公式のダウンロード ページから入手したファイルの場合だけ行ってください**。ほかの場所から入手したファイルは削除して、ダウンロードし直してください。Windowsの保護機能は決してオフにしないでください。StudyScopeを使うのに、その必要はありません。
:::

## ダウンロードしたファイルを確かめる (慎重な方向け) {#windows-pruefen}

チェックサムを使うと、ファイルが完全で、変更されていないことを確かめられます。

1. ファイルがあるフォルダーを開きます。何もない場所を右クリックして、ターミナルを開く項目を選びます。
2. `Get-FileHash *Setup.exe`と入力して、{{taste:Enter}}を押します。
3. 「Hash」の下の値を、ダウンロード ページのチェックサムと比べます。大文字と小文字の違いは関係ありません。

## WebView2がないと表示されたとき {#windows-webview2}

StudyScopeには、Microsoftの「WebView2ランタイム」が必要です。Windows 11には最初から入っています。入っていない場合は、セットアップが知らせます。[Microsoftのサイト](https://developer.microsoft.com/microsoft-edge/webview2/)から無料で入手できます。
