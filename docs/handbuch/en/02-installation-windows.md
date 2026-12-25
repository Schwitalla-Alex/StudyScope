<!-- quelle: b913b8a7e4ab -->
# Installing on Windows

StudyScope runs on Windows 10 and 11. It is installed for your user account only. You do not need administrator rights.

## Download and start {#windows-installieren}

1. Open the StudyScope download page: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Download the file ending in `Setup.exe`.
3. Double-click the file to start it. If Windows shows a blue warning, read the next section.
4. Go through the wizard with {{SetupStrings:Button_Next}}. The defaults suit most people.
5. Click {{SetupStrings:Button_Install}} and finally {{SetupStrings:Button_Finish}}.

![The first page of the setup program](setup.webp "The first page of the setup program")

## Windows shows a warning {#windows-warnung}

The first time you start the file, Windows often says: “Windows protected your PC”. This does not mean that the file is harmful. Windows just does not know the program yet: StudyScope has no digital signature, because that usually requires a paid certificate.

![The Windows warning in two steps](smartscreen.webp "Click ① first, then ②")

1. Click the “More info” link (①).
2. A new button appears. Click “Run anyway” (②).

The window may have a different colour on your computer.

::: hinweis
**Only do this if the file comes from the official download page.** If you got it from somewhere else, delete it and download it again. Never turn off Windows protection. StudyScope does not need that.
:::

## Checking the download (if you want to be sure) {#windows-pruefen}

A checksum tells you whether the file is complete and unchanged.

1. Open the folder with the file, right-click an empty area and choose “Open in Terminal”.
2. Type `Get-FileHash *Setup.exe` and press {{taste:Enter}}.
3. Compare the value under “Hash” with the checksum on the download page. Upper and lower case do not matter.

## If the setup cannot find WebView2 {#windows-webview2}

StudyScope needs Microsoft's “WebView2 Runtime”. Windows 11 already includes it. If it is missing, the setup tells you. You can get it free of charge [from Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
