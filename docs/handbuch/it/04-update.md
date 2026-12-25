<!-- quelle: 2707596f495a -->
# Aggiornare, rimuovere, cambiare computer

## Passare a una nuova versione {#update-neue-version}

StudyScope non si aggiorna da solo.

1. Guarda in {{pfad:☰/Menu_Help/Menu_About}} quale versione hai.
2. Scarica la nuova versione dalla pagina di download: [`https://github.com/Schwitalla-Alex/StudyScope/releases/latest`](https://github.com/Schwitalla-Alex/StudyScope/releases/latest)
3. Chiudi StudyScope.
4. Avvia il nuovo file come hai fatto per la prima installazione. Non devi rimuovere nulla prima.

I tuoi profili, le impostazioni e i progressi di studio restano.

## Rimuovere StudyScope {#update-entfernen}

- **Windows:** apri le impostazioni di Windows, poi “App” e “App installate”. Cerca StudyScope e scegli “Disinstalla”.
- **Linux:** nel menu delle applicazioni fai clic con il pulsante destro del mouse su StudyScope e scegli la voce per disinstallarlo.

Il programma ti chiede se eliminare anche i tuoi dati: {{SetupStrings:Uninstall_DeleteUserData}}. Senza la spunta i dati restano. Con la spunta vengono eliminati definitivamente. In nessun caso StudyScope tocca i tuoi file PDF, TXT e CSV.

## Dove si trovano i tuoi dati {#update-speicherort}

| Sistema | I tuoi dati | Voci offline |
|---|---|---|
| Windows | `%APPDATA%\StudyScope` | `%LOCALAPPDATA%\StudyScope` |
| Linux | `~/.config/StudyScope` | `~/.local/share/StudyScope-data` |

Su Windows apri la cartella con i tuoi dati così: premi {{taste:Win+R}}, scrivi `%APPDATA%\StudyScope` e premi {{taste:Enter}}.

In questa cartella ci sono i profili, le flashcard, le domande dei quiz e tutti gli altri risultati. I tuoi documenti non sono lì. StudyScope ricorda solo dove si trovano.

## Fare una copia o passare a un altro computer {#update-umzug}

1. Chiudi StudyScope.
2. Copia l’intera cartella “I tuoi dati” indicata nella tabella qui sopra, ad esempio su una chiavetta USB.
3. Installa StudyScope sul nuovo computer e poi chiudilo.
4. Copia lì la cartella nella stessa posizione.
5. Copia anche i tuoi documenti. Se poi si trovano in un’altra cartella, aggiungili di nuovo in StudyScope.
6. Usi la voce offline? Allora [scarica di nuovo le voci](#audio-offline-stimme). Si trovano in una cartella separata e non vengono copiate insieme al resto.

::: hinweis
**Devi inserire di nuovo le chiavi API.** Sono legate al tuo vecchio account utente e non si possono leggere su un altro computer. Questo ti protegge se qualcuno copia i file.
:::
