<!-- quelle: 714219d8a502 -->
# Profili e documenti

Un profilo è un’area tematica, ad esempio una materia scolastica. Ogni profilo ha i propri documenti, i propri risultati di studio e le proprie impostazioni dell’IA. Così non si mescola nulla.

![La barra laterale con profilo e documenti](seitenleiste.webp "① Scegliere il profilo, ② nuovo profilo, ③ selezionare un documento, ④ togliere dall’elenco")

## Creare un profilo {#profile-anlegen}

1. Fai clic su **+** accanto all’elenco dei profili (②).
2. Scrivi un nome, ad esempio “Biologia”.
3. Fai clic su {{Sidebar_CreateAndConfigure}}.
4. Si aprono le impostazioni dell’IA. Scegli l’IA per questo profilo, come spiegato nel [capitolo sull’IA](#ki-einrichten).

![Creare un nuovo profilo](profil-neu.webp "Creare un nuovo profilo")

Per cambiare profilo, sceglilo nell’elenco (①).

::: hinweis
**Eliminare un profilo:** il cestino 🗑️ elimina il profilo aperto. Prima StudyScope ti chiede conferma. Elimini così anche tutto ciò che StudyScope ha creato in questo profilo: flashcard, domande dei quiz, report, file audio e tutti gli altri risultati. Non si può tornare indietro. I tuoi documenti restano sul disco. Il profilo {{Profile_DefaultName}} non si può eliminare.
:::

## Resti di profili precedenti {#profile-reste}

Quando si eliminava un profilo, le versioni meno recenti di StudyScope ne lasciavano i risultati sul disco rigido. In {{pfad:☰/Menu_Settings/Menu_SettingsCleanup}} può vedere che cosa è rimasto.

- {{Cleanup_Restore}} recupera i risultati come profilo. Occorre aggiungere di nuovo i documenti e configurare di nuovo l’IA.
- {{Common_Delete}} rimuove i risultati definitivamente. StudyScope chiede prima conferma.

Se crea un profilo con un nome già usato in passato, StudyScope chiede se conservare o eliminare i vecchi risultati.

## Aggiungere documenti {#dokumente-hinzufuegen}

1. Fai clic su {{Sidebar_AddDocument}}.
2. Scegli un file e conferma.

StudyScope legge questi file:

| File | Adatto per |
|---|---|
| `.pdf` | dispense, diapositive, libri |
| `.txt` | appunti e testi semplici |
| `.csv` | tabelle |

- **Word o PowerPoint:** salva lì il file come PDF e poi aggiungi il PDF.
- **Pagine scansionate:** una scansione spesso è solo un’immagine, senza testo leggibile. Fai una prova: nel tuo programma per i PDF riesci a selezionare singole parole? Se no, il file ha prima bisogno di un riconoscimento del testo (OCR).

## Selezionare e deselezionare documenti {#dokumente-anhaken}

StudyScope usa solo i documenti con la spunta (③). Questo vale per la chat e per tutte le altre schede.

- {{Sidebar_SelectAll}} e {{Sidebar_DeselectAll}} mettono o tolgono la spunta a tutti i documenti in una volta.
- Con {{Sidebar_SearchPlaceholder}} riduci l’elenco: scrivi una parte del nome e vedi solo i documenti corrispondenti.
- Un doppio clic sul nome apre il file.

::: tipp
Seleziona solo quello che stai studiando. I risultati saranno più precisi e arriveranno prima.
:::

## Togliere documenti {#dokumente-entfernen}

Fai clic su ✕ accanto al documento (④). Scompare solo dall’elenco. Il file resta dov’è.

Se davanti a un nome barrato c’è ⚠️, StudyScope non ha trovato il file. È stato spostato, rinominato o eliminato. Togli la voce dall’elenco e aggiungi di nuovo il file.

Una voce con 💬 è una risposta dell’IA che hai [salvato come documento](#chat-uebernehmen).
