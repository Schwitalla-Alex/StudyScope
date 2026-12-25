<!-- quelle: ab20b0921c3e -->
# Configurare l’IA

Senza IA StudyScope mostra solo risposte di esempio. Hai due possibilità:

| | IA sul tuo computer | IA su Internet |
|---|---|---|
| Costi | nessuno | dipendono dal servizio, spesso c’è un livello gratuito |
| Privacy | nulla lascia il computer | domande e brani vengono inviati al servizio |
| Computer | serve molta memoria, meglio se con una buona scheda grafica | va bene qualsiasi computer |
| Internet | solo per scaricare | sempre |

L’impostazione vale per il profilo aperto. Puoi quindi scegliere un’IA diversa per ogni profilo.

## Un’IA sul tuo computer {#ki-lokal}

Con Ollama si fa così:

1. Scarica Ollama da [ollama.com](https://ollama.com/download) e installalo.
2. Apri un terminale, scrivi `ollama pull llama3.2` e premi {{taste:Enter}}. In questo modo scarichi un piccolo modello linguistico. Può richiedere alcuni minuti.
3. In StudyScope apri {{pfad:☰/Menu_Settings/Menu_SettingsAi}}.
4. In alto scegli {{Settings_Provider_Ollama}}.
5. Fai clic su {{Settings_FindModels}} e scegli il modello.
6. Fai clic su {{Settings_SaveConnect}}.

![Configurare Ollama come IA](ki-lokal.webp "Configurare Ollama come IA")

Con [LM Studio](https://lmstudio.ai) si procede in modo simile: scarica lì un modello, avvia il server locale e in StudyScope scegli {{Settings_Provider_LmStudio}}.

::: tipp
I modelli piccoli sono veloci, ma fanno più errori. Se il tuo computer è abbastanza potente, prova un modello più grande.
:::

## Un’IA su Internet {#ki-cloud}

Per questo ti serve una chiave API. È una lunga password con cui StudyScope usa il servizio a tuo nome. La ottieni dal provider:

- [Google Gemini](https://aistudio.google.com/apikey)
- [OpenAI](https://platform.openai.com/api-keys)
- [Mistral AI](https://console.mistral.ai/api-keys)

1. Crea una chiave sul sito del provider e copiala.
2. Apri {{pfad:☰/Menu_Settings/Menu_SettingsAi}} e scegli il provider.
3. Incolla la chiave.
4. Fai clic su {{Settings_FetchModels}} e scegli un modello.
5. Fai clic su {{Settings_SaveConnect}}. StudyScope controlla la chiave e ti avvisa se qualcosa non va.

![Configurare un servizio su Internet](ki-cloud.webp "Configurare un servizio su Internet")

::: hinweis
**Tratta la chiave come una password.** Chi la conosce può usare il servizio a tue spese. Quanto costa un servizio e che cosa fa con i tuoi dati lo spiega il provider. Non usare materiali riservati se non vuoi che arrivino al servizio.
:::

Altri servizi come Groq o OpenRouter si configurano con {{Settings_Provider_Custom}}. Lì inserisci tu l’indirizzo del server e il nome del modello.

## In quale lingua scrive l’IA {#ki-sprache}

In {{Settings_OutputLanguage}} scegli la lingua dei risultati:

- {{OutputLanguage_FollowUi}}: la stessa lingua di pulsanti e menu.
- {{OutputLanguage_FollowDocuments}}: la lingua dei tuoi materiali.
- Oppure una lingua precisa, ad esempio se studi l’inglese.

I risultati già presenti mantengono la loro lingua. Se è diversa da quella dell’interfaccia, vedi una piccola sigla come “EN”.
