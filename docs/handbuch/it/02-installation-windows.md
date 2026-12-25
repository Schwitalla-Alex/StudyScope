<!-- quelle: b913b8a7e4ab -->
# Installare su Windows

StudyScope funziona su Windows 10 e 11. L’installazione vale solo per il tuo account utente. Non servono diritti di amministratore.

## Scaricare e avviare {#windows-installieren}

1. Apri la pagina di download di StudyScope: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
2. Scarica il file il cui nome termina con `Setup.exe`.
3. Avvia il file con un doppio clic. Se Windows mostra un avviso blu, leggi la sezione seguente.
4. Prosegui nella procedura guidata con {{SetupStrings:Button_Next}}. Le impostazioni proposte vanno bene quasi per tutti.
5. Fai clic su {{SetupStrings:Button_Install}} e, alla fine, su {{SetupStrings:Button_Finish}}.

![La prima pagina del programma di installazione](setup.webp "La prima pagina del programma di installazione")

## Windows mostra un avviso {#windows-warnung}

Al primo avvio Windows mostra spesso il messaggio “PC protetto da Windows”. Non significa che il file sia dannoso. Windows semplicemente non conosce ancora il programma: StudyScope non ha una firma digitale, perché per averla di solito serve un certificato a pagamento.

![L’avviso di Windows in due passaggi](smartscreen.webp "Fai clic prima su ①, poi su ②")

1. Fai clic sul link “Ulteriori informazioni” (①).
2. Compare un nuovo pulsante. Fai clic su “Esegui comunque” (②).

Il colore della finestra e il testo esatto possono essere diversi sul tuo computer.

::: hinweis
**Fallo solo se il file proviene dalla pagina di download ufficiale.** Se lo hai preso altrove, eliminalo e scaricalo di nuovo. Non disattivare mai la protezione di Windows. Per StudyScope non è necessario.
:::

## Controllare il download (per i più prudenti) {#windows-pruefen}

Con una somma di controllo puoi verificare che il file sia completo e non sia stato modificato.

1. Apri la cartella che contiene il file, fai clic con il pulsante destro del mouse su un punto vuoto e scegli “Apri nel Terminale”.
2. Scrivi `Get-FileHash *Setup.exe` e premi {{taste:Enter}}.
3. Confronta il valore sotto “Hash” con la somma di controllo nella pagina di download. Maiuscole e minuscole non fanno differenza.

## Se il programma di installazione non trova WebView2 {#windows-webview2}

StudyScope ha bisogno del componente “WebView2 Runtime” di Microsoft. In Windows 11 è già presente. Se manca, il programma di installazione te lo segnala. Lo trovi gratis [sul sito di Microsoft](https://developer.microsoft.com/microsoft-edge/webview2/).
