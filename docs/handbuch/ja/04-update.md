<!-- quelle: 2707596f495a -->
# 更新、アンインストール、引っ越し

## 新しいバージョンに更新する {#update-neue-version}

StudyScopeは自動では更新されません。

1. {{pfad:☰/Menu_Help/Menu_About}}で、いまのバージョンを確認します。
2. ダウンロード ページから新しいバージョンをダウンロードします: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. StudyScopeを閉じます。
4. 最初のインストールと同じように、新しいファイルを起動します。前のバージョンを削除しておく必要はありません。

プロファイル、設定、学習の進捗状況はそのまま残ります。

## StudyScopeをアンインストールする {#update-entfernen}

- **Windows**: Windowsの設定を開いて「アプリ」を選び、インストール済みのアプリの一覧を開きます。StudyScopeを探して、「アンインストール」を選びます。
- **Linux**: アプリケーション メニューでStudyScopeを右クリックして、アンインストールの項目を選びます。

自分のデータも削除するかどうかをたずねられます: {{SetupStrings:Uninstall_DeleteUserData}}。チェックを入れなければ、データは残ります。チェックを入れると、データは完全に削除されます。どちらの場合も、自分のPDF、TXT、CSVファイルにStudyScopeが手を加えることはありません。

## データの保存場所 {#update-speicherort}

| システム | 自分のデータ | オフライン音声 |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Windowsでデータのフォルダーを開くには、{{taste:Win+R}}を押し、`%APPDATA%\StudyScope`と入力して、{{taste:Enter}}を押します。

このフォルダーには、プロファイル、フラッシュカード、クイズの問題など、すべての結果が入っています。元のドキュメントは入っていません。StudyScopeは、ドキュメントの場所だけを覚えています。

## バックアップと別のコンピューターへの引っ越し {#update-umzug}

1. StudyScopeを閉じます。
2. 上の表の「自分のデータ」のフォルダーを、USBメモリーなどに丸ごとコピーします。
3. 新しいコンピューターにStudyScopeをインストールして、一度閉じます。
4. 新しいコンピューターの同じ場所に、フォルダーをコピーします。
5. ドキュメントもコピーします。前と違うフォルダーに置いた場合は、StudyScopeに追加し直します。
6. オフライン音声を使っている場合は、[音声をもう一度ダウンロード](#audio-offline-stimme)します。音声は別のフォルダーにあるため、一緒には移りません。

::: hinweis
**APIキーは入力し直す必要があります**。キーは元のユーザー アカウントに結び付けられていて、別のコンピューターでは読み取れません。これは、誰かにファイルをコピーされたときのための保護です。
:::
