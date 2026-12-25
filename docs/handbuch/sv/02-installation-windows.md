<!-- quelle: b913b8a7e4ab -->
# Installera på Windows

StudyScope fungerar på Windows 10 och 11. Installationen gäller bara för ditt användarkonto. Du behöver inte vara administratör.

## Ladda ned och starta {#windows-installieren}

1. Öppna StudyScopes nedladdningssida: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Ladda ned filen som slutar på `Setup.exe`.
3. Dubbelklicka på filen för att starta den. Läs nästa avsnitt om Windows visar en blå varning.
4. Klicka dig igenom guiden med {{SetupStrings:Button_Next}}. De förvalda inställningarna passar de flesta.
5. Klicka på {{SetupStrings:Button_Install}} och till sist på {{SetupStrings:Button_Finish}}.

![Installationsprogrammets första sida](setup.webp "Installationsprogrammets första sida")

## Windows visar en varning {#windows-warnung}

Vid den första starten visar Windows ofta en varning om att datorn har skyddats. Det betyder inte att filen är skadlig. Windows känner bara inte till programmet än: StudyScope har ingen digital signatur, för en sådan kräver oftast ett certifikat som kostar pengar.

![Varningen från Windows i två steg](smartscreen.webp "Klicka först på ① och sedan på ②")

1. Klicka på länken under texten i varningen (①).
2. Då visas en ny knapp som startar programmet ändå. Klicka på den (②).

Fönstrets färg och den exakta texten kan se annorlunda ut hos dig.

::: hinweis
**Gör det här bara om filen kommer från den officiella nedladdningssidan.** Har du fått filen någon annanstans ifrån ska du ta bort den och ladda ned den på nytt. Stäng aldrig av skyddet i Windows. Det behövs inte för StudyScope.
:::

## Kontrollera nedladdningen (för den försiktige) {#windows-pruefen}

Med en kontrollsumma ser du om filen är fullständig och oförändrad.

1. Öppna mappen med filen, högerklicka på en tom yta och välj alternativet som öppnar terminalen där.
2. Skriv `Get-FileHash *Setup.exe` och tryck på {{taste:Enter}}.
3. Jämför värdet under ”Hash” med kontrollsumman på nedladdningssidan. Stora och små bokstäver spelar ingen roll.

## Om installationsprogrammet saknar WebView2 {#windows-webview2}

StudyScope behöver ”WebView2 Runtime” från Microsoft. I Windows 11 finns den redan. Om den saknas säger installationsprogrammet till. Du får den gratis [hos Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
