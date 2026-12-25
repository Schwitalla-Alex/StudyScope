<!-- quelle: b913b8a7e4ab -->
# 在 Windows 上安装

StudyScope 可在 Windows 10 和 11 上运行。安装只对你的用户帐户生效，不需要管理员权限。

## 下载并启动 {#windows-installieren}

1. 打开 StudyScope 的下载页面：[`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. 下载文件名以 `Setup.exe` 结尾的文件。
3. 双击该文件启动安装。如果 Windows 显示蓝色警告，请阅读下一节。
4. 单击{{SetupStrings:Button_Next}}，按照向导逐步操作。默认设置适合大多数人。
5. 单击{{SetupStrings:Button_Install}}，最后单击{{SetupStrings:Button_Finish}}。

![安装程序的第一页](setup.webp "安装程序的第一页")

## Windows 显示警告 {#windows-warnung}

首次启动时，Windows 往往会提示“Windows 已保护你的电脑”。这并不表示文件有害，只是 Windows 还不认识这个程序：StudyScope 没有数字签名，因为数字签名通常需要付费证书。

![Windows 警告的两个步骤](smartscreen.webp "先单击 ①，再单击 ②")

1. 单击链接“更多信息”（①）。
2. 随后会出现一个新按钮。单击“仍要运行”（②）。

你看到的窗口颜色和具体文字可能有所不同。

::: hinweis
**只有当文件来自官方下载页面时，才可以这样做**。如果文件来自其他地方，请将其删除，然后重新下载。切勿关闭 Windows 的保护功能。使用 StudyScope 不需要这样做。
:::

## 检查下载的文件（适合谨慎的用户） {#windows-pruefen}

通过校验和，你可以确认文件是否完整、是否被改动过。

1. 打开文件所在的文件夹，右键单击空白处，然后选择用于打开终端的菜单项。
2. 输入 `Get-FileHash *Setup.exe`，然后按{{taste:Enter}}。
3. 将“Hash”下方的值与下载页面上的校验和进行比较。字母大小写不影响结果。

## 如果安装程序提示缺少 WebView2 {#windows-webview2}

StudyScope 需要 Microsoft 的“WebView2 运行时”。Windows 11 已自带该组件。如果缺少它，安装程序会提示你。你可以[从 Microsoft 网站](https://developer.microsoft.com/microsoft-edge/webview2/)免费获取。
