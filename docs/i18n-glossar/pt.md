## Portugiesisch (pt)

Gilt für **europäisches Portugiesisch (pt-PT)**, ausdrücklich nicht für brasilianisches Portugiesisch. Rechtschreibung nach dem *Acordo Ortográfico de 1990* in der in Portugal üblichen Form: „ação“, „ativar“, „atual“, „ótimo“, „aspeto“, „direção“, „selecionar“, „autoavaliação“, aber „secção“, „receção“ (in Portugal weiter mit c/p, wo es gesprochen wird). Wortschatz Portugal: *ficheiro* (nicht arquivo), *ecrã* (nicht tela), *rato* (nicht mouse), *utilizador* (nicht usuário), *definições* (nicht configurações), *guardar* (nicht salvar), *ligação* (nicht conexão), *eliminar* (nicht excluir/deletar), *transferir* (nicht baixar), *equipa* (nicht equipe), *diapositivo* (nicht slide), *guião* (nicht roteiro), *registo* (nicht registro), *ambiente de trabalho* (nicht área de trabalho), Verlaufsform *está a pensar* (nicht está pensando).

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Wie im Microsoft-Styleguide für pt-PT: **keine Pronomen „você“ oder „tu“**. Anweisungen im formellen Imperativ der 3. Person („Selecione …“, „Clique em …“, „Introduza a chave de API“), Besitz mit „o seu / a sua“ („as suas instruções“), sonst unpersönlich („É necessário …“, „Não foi possível …“). Begründung: „você“ wirkt in Portugal distanziert bis unhöflich, „tu“ zu vertraulich; Microsoft, Apple und Google lösen das in pt-PT genauso über Verbform und Possessiv. Kein „por favor“ in jeder Meldung (wie im Englischen). |
| Knöpfe und Menüs | **Infinitiv** („Guardar“, „Cancelar“, „Gerar cartões“, „Testar ligação“, „Abrir ficheiro…“) – Microsoft-Konvention pt-PT. Anweisungen in Meldungen und Hinweisen dagegen im Imperativ („Selecione pelo menos um documento à esquerda.“). |
| Groß-/Kleinschreibung | Satzanfang groß, sonst klein (*sentence case*) für Knöpfe, Menüs, Reiter, Überschriften, Beschriftungen („Abrir ficheiro…“, „Testar ligação“, „Tabela de dados“). Groß nur Eigennamen, Produktnamen, „StudyScope“, „Windows“, „Web“ (als Eigenname: „pesquisa na Web“, Microsoft pt-PT), „Internet“. Monats- und Wochentagsnamen klein (AO90). |
| Artikel bei Namen | Produkt- und Dienstnamen mit bestimmtem Artikel, wo es der Satz verlangt: „o StudyScope“, „Acerca do StudyScope“, „o Ollama“, „o ffmpeg“, „a Tavily“, „o Google Gemini“. In Knöpfen und Titeln möglichst kurz („Apoiar o StudyScope“). |
| Anführungszeichen | Primär « … » (Guillemets, **ohne** Leerzeichen innen): «Gerar mapa mental». Innerhalb davon “ … ”. Nie die deutschen „…“ übernehmen. Gerade " nur in Code/JSON. |
| Leerzeichen vor Satzzeichen | **Keine** Leerzeichen vor `: ; ! ?` und keine innerhalb « ». Wie im Deutschen. |
| Auslassung | „…“ als **ein** Zeichen (U+2026), direkt am Wort ohne Leerzeichen („Abrir ficheiro…“, „A responder…“). |
| Gedankenstrich | Halbgeviertstrich „–“ mit Leerzeichen wie im Deutschen/Englischen. |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle. |
| Prozent | Ohne Leerzeichen: „50%“ (wie Englisch, `Progress_Percent`). |
| Zahlen, Datum, Uhrzeit | über die Kultur, nie im Text festgeschrieben. Zur Orientierung pt-PT: Dezimalkomma, Tausender mit Leerzeichen („1 000“), Datum „01/12/2026“. |
| Mehrzahl (CLDR) | Kategorien **one / many / other**. „many“ gilt nur für große runde Zahlen mit Exponent (1 000 000 in Kompaktschreibung u. Ä.) und hat dieselbe Form wie „other“: `{count, plural, one {# diapositivo} many {# diapositivos} other {# diapositivos}}`. **0:** StudyScope wendet für „pt“ die Regeln von pt-PT an (`Loc.PluralCulture`), 0 fällt also unter „other“ („0 ficheiros“) – keine zusätzlichen `=0`-Fälle nötig. |
| Geschlecht und Kongruenz | Partizipien richten sich nach dem Bezugswort („O relatório foi guardado.“ / „A tabela foi guardada.“). Steht ein Platzhalter für Unbekanntes, Formulierung ohne Partizip-Kongruenz wählen („Guardado: {name}“, „Concluído.“). |
| Abkürzungen | p. ex. (z. B.), aprox. (ca.), se necessário (ggf.), incl. (inkl.), etc., n.º (Nr.), pág. (S.), máx./mín., seg. (Sek.), min (Min.). In Knöpfen keine Abkürzungen. |
| KI erzeugt etwas | „gerar“ („Gerar cartões de estudo“). |
| Benutzer legt etwas an | „criar“ („Criar perfil“). |
| Erneut durch die KI | „Gerar novamente“. |
| Tastennamen | Wie in Windows pt-PT und auf portugiesischen Tastaturen: Ctrl, Shift, Alt, Alt Gr, Esc, Enter, Tab bleiben; „Barra de espaço“ bzw. kurz „Espaço“; „Delete“; „Home/End“, „Page Up/Page Down“; Pfeiltasten „Seta para a esquerda/direita“. Kombination mit „+“ und Leerzeichen wie im Original („Ctrl + Mais“), in kurzen Tooltips „Ctrl+B“. |

### Tasten

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | |
| Umschalt | Shift | Shift | |
| Alt | Alt | Alt | |
| Leertaste | Space | Espaço / Barra de espaço | im Player-Hinweis kurz „Espaço“ |
| Eingabetaste / Enter | Enter | Enter | |
| Esc | Esc | Esc | |
| Entf | Del | Delete | |
| Pos1 / Ende | Home / End | Home / End | so auf PT-Tastaturen |
| Bild auf / Bild ab | Page Up / Page Down | Page Up / Page Down | |
| Pfeil links/rechts | Left/Right arrow | seta para a esquerda/direita | |
| Doppelklick | double-click | duplo clique | „fazer duplo clique“ |
| Mausrad | mouse wheel | roda do rato | „rato“, nicht „mouse“ |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Mais / Ctrl + Menos | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint (mit Artikel im Satz, siehe Grundregeln).
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON.
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen („Sprecherin“, „Moderatorin“, „Experte“), Formatnamen in Prompts („Podcast-Gespräch“), Spaltenvorschläge der Vorlagen bleiben in Dateien und Prompts deutsch; übersetzt wird nur die Anzeige.
- **Tavily-Einheit „Credit“:** bleibt „credit(s)“ (Abrechnungseinheit, wie im Englischen nicht übersetzt).
- **Quellmarken** [W1], [D1] und das Präfix „Web:“ in der Quellspalte.

### Allgemeine Oberfläche

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Definições | Windows/Office pt-PT |
| Profil | profile | perfil | |
| Profil / Thema | Profile / topic | Perfil / tema | Beschriftung der Profilauswahl |
| Themengebiet | subject area | área temática | |
| Neues Profil… | New profile… | Novo perfil… | |
| Datei öffnen… | Open file… | Abrir ficheiro… | |
| Hilfe | Help | Ajuda | |
| Über StudyScope | About StudyScope | Acerca do StudyScope | Microsoft pt-PT „Acerca de“ |
| StudyScope unterstützen | Support StudyScope | Apoiar o StudyScope | |
| Anwendung schließen | Exit | Sair | |
| Reiter | tab | separador | Microsoft pt-PT, nicht „aba“ (BR) |
| Zoom (der Oberfläche) | zoom | zoom | „Zoom der Oberfläche“ → „Zoom da interface“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Ampliar / Reduzir | |
| Standardgröße | default size | Tamanho predefinido | Zoom 100% |
| » Mehr | » More | » Mais | Überlaufmenü der Reiter |
| Seitenleiste | sidebar | barra lateral | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Ocultar/mostrar barra lateral | |
| Statusleiste | status bar | barra de estado | pt-PT „estado“, nicht „status“ |
| Menü | menu | menu | |
| Fenster | window | janela | |
| Vollbild | full screen | ecrã inteiro | nicht „tela cheia“ |
| Vortragsmodus | presentation mode | modo de apresentação | |
| Ansicht | view | vista | nicht „visualização“ |
| Abschnitt | section | secção | pt-PT mit „c“ |
| Darstellung | Appearance | Aspeto | AO90 pt-PT ohne „c“ |
| Farbschema | Color scheme | Esquema de cores | |
| Hell / Dunkel / System | Light / Dark / System | Claro / Escuro / Sistema | |
| Zurzeit: | Currently: | Atualmente: | |
| Sprache | Language | Idioma | „Idioma da interface“ |
| Oberfläche | interface | interface | weiblich: „a interface“ |
| Profil „Standard“ (Anzeige) | Default | Predefinido | gespeichert bleibt „Standard“; „perfil predefinido“ |
| Übersetzungsfehler melden | Report a translation error | Comunicar erro de tradução | „comunicar“ (Microsoft pt-PT), nicht „reportar“ |

### Knöpfe und Aktionen

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Speichern | Save | Guardar | nicht „Salvar“ (BR) |
| Abbrechen | Cancel | Cancelar | |
| Schließen | Close | Fechar | |
| Übernehmen | Apply | Aplicar | |
| Löschen | Delete | Eliminar | nicht „Excluir“ (BR) |
| Umbenennen | Rename | Mudar o nome | Microsoft pt-PT |
| Bearbeiten | Edit | Editar | |
| Hinzufügen | Add | Adicionar | |
| Exportieren / Export | Export | Exportar / exportação | |
| Drucken / PDF | Print / PDF | Imprimir / PDF | |
| Kopieren | Copy | Copiar | |
| Senden | Send | Enviar | |
| Erneut versuchen | Try again | Tentar novamente | |
| Weiter / Zurück | Next / Back | Seguinte / Anterior | Assistent: „Seguinte“, „Anterior“ |
| Fertig | Done | Concluído | |
| Alle an / Alle aus | Select all / Clear all | Selecionar tudo / Limpar tudo | |
| Aufklappen / Zuklappen | Expand / Collapse | Expandir / Reduzir | |
| Im Browser öffnen | Open in browser | Abrir no browser | „browser“ ist in pt-PT üblich (Microsoft) |
| Meldung schließen | Dismiss message | Fechar mensagem | |
| Technische Details | Technical details | Detalhes técnicos | |

### Meldungen

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Hinweis | Note | Nota | |
| Tipp | Tip | Sugestão | Microsoft pt-PT; nicht „Dica“ (BR) |
| Warnung | Warning | Aviso | |
| Fehler | Error | Erro | |
| Fehler beim … | Could not … | Não foi possível … | „Não foi possível guardar o ficheiro: {0}“ |
| … wurde abgebrochen. | … was canceled. | … foi cancelado. / Operação cancelada. | Kongruenz beachten, bei Unklarem „Operação cancelada.“ |
| … erfolgreich gespeichert | … saved | … guardado | „✓ Guardado: {path}“ |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Selecione pelo menos um documento à esquerda. | |
| nicht verfügbar | not available | indisponível | |

### KI-Anbindung

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| KI | AI | IA | „a IA“ |
| KI-Modell | AI model | modelo de IA | |
| Chat-KI | chat AI | IA do chat | |
| Anbieter | provider | fornecedor | |
| Fake-KI (Testmodus) | Fake AI (test mode) | IA simulada (modo de teste) | gespeichert bleibt deutsch |
| Lokal | local | local | „Ollama (local)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Personalizado (compatível com OpenAI) | |
| API-Schlüssel | API key | chave de API | |
| Endpunkt / Server-Adresse | endpoint / server URL | ponto final / endereço do servidor | |
| Modelle suchen | Find models | Procurar modelos | lokale Dienste |
| Modelle online abrufen | Fetch models online | Obter modelos online | Cloud-Dienste |
| Speichern & Verbinden | Save & connect | Guardar e ligar | „ligar“ = verbinden in pt-PT |
| Verbindung testen | Test connection | Testar ligação | nicht „conexão“ |
| Zeitüberschreitung | timeout | tempo limite excedido | als Substantiv „tempo limite“ |
| Kontingent | quota | quota | |
| StudyScope denkt nach … | StudyScope is thinking… | O StudyScope está a pensar… | Verlaufsform pt-PT |
| Antwortet … | Answering… | A responder… | |
| Schlüsselbund | keyring | porta-chaves | Linux Secret Service; GNOME pt-PT „Porta-chaves“, nicht „chaveiro“ (BR) |
| Sprache der KI-Ergebnisse (Ergebnissprache) | Language of AI results | Idioma dos resultados da IA | kurz „idioma dos resultados“ |
| Wie Oberfläche / Wie Unterlagen | Same as interface / Same as materials | Igual à interface / Igual aos materiais | Auswahl der Ergebnissprache |

### Dokumente und Chat

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | documento(s) | |
| aktivierte / angehakte Dokumente | selected documents | documentos selecionados | |
| fehlt (Datei nicht gefunden) | missing | em falta | |
| Unterlagen | materials | materiais | „com base nos meus materiais“; nicht „apontamentos“ (= Mitschriften) |
| Textstelle(n) | passage(s) | passagem / passagens | |
| Auszüge | excerpts | excertos | pt-PT „excerto“ |
| Quelle / Quelldokumente | source / source documents | fonte / documentos de origem | |
| Chat & Fragen | Chat & questions | Chat e perguntas | Reitername |
| Gesprächsverlauf | conversation history | histórico da conversa | |
| Chat-Protokoll | chat log | registo do chat | pt-PT „registo“ |
| Sie / Assistent (KI) | You / Assistant (AI) | Utilizador / Assistente (IA) | Rollenanzeige ohne „você“ |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Útil / Pouco útil | Bewertung |

### Lernen

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Cartões de estudo | Reitername |
| Karteikarte(n) | flashcard(s) | cartão / cartões de estudo | im Kontext kurz „cartão/cartões“; nicht „flashcard“, nicht „ficha“ |
| Stapel | deck | baralho | |
| Lernstand | learning progress | progresso de aprendizagem | |
| Vorderseite / Rückseite | front / back | frente / verso | |
| Umdrehen | Flip | Virar | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Sabia / Não sabia | |
| Mindmap | mind map | mapa mental | Reiter „Mapa mental“ |
| Ast / Hauptast | branch / main branch | ramo / ramo principal | |
| Knoten | node | nó | |
| Thema / Unterthema | topic / subtopic | tema / subtema | |
| Im Chat erklären lassen | Explain in chat | Explicar no chat | |
| Präsentation | presentation | apresentação | |
| Folie(n) | slide(s) | diapositivo(s) | PowerPoint pt-PT, nicht „slide“ |
| Titelfolie | title slide | diapositivo de título | |
| Stichpunkt(e) | bullet point(s) | ponto(s) | „pontos principais“; nicht „marcador“ |
| Sprechernotizen | speaker notes | notas do orador | PowerPoint pt-PT |
| Quiz | quiz | questionário | Reiter „Questionário“ |
| Frage / Antwort | question / answer | pergunta / resposta | |
| Fragenpool | question pool | banco de perguntas | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | escolha única / escolha múltipla | |
| Wahr / Falsch | True / False | Verdadeiro / Falso | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Correto / Incorreto | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | modo de prática / modo de exame | |
| Falsche wiederholen | Retry incorrect | Repetir as erradas | |
| Ergebnis / Verlauf | result / history | resultado / histórico | |

### Datentabelle und Bericht

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Datentabelle | data table | tabela de dados | Reiter „Tabela de dados“ |
| Zeile / Spalte | row / column | linha / coluna | |
| Zelle | cell | célula | |
| Kopfzeile | header row | linha de cabeçalho | |
| Sortieren / Filter | sort / filter | ordenar / filtro | |
| Weitere Zeilen ergänzen | Add more rows | Adicionar mais linhas | |
| Vorlage | template | modelo | |
| Zeitleiste | timeline | cronologia | Vorlage |
| Bericht(e) | report(s) | relatório(s) | |
| Studio-Inhalte einbetten | Embed studio content | Incorporar conteúdos do estúdio | |
| Zusammenfassung | summary | resumo | |
| Begriffe / Glossar | terms / glossary | termos / glossário | |
| Merksatz | key takeaway | ideia-chave | |
| Selbsttest | self-test | autoavaliação | AO90 zusammengeschrieben |
| Eigene Vorgabe | Custom instructions | Instruções personalizadas | Vorlage |
| Ihre Vorgabe | Your instructions | As suas instruções | Eingabefeld |
| Quelle (Spalte) | source | Fonte | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Com base em: … | Kopfzeile der Reiter |
| Lernübersicht | Study guide | Guia de estudo | Berichtsvorlage |
| Zusammenfassung / Briefing | Summary / briefing | Resumo / síntese | Berichtsvorlage |
| Eingebettet | Embedded | Incorporado | |
| Wiederholung (doppelte Zeile) | duplicate | duplicado | |

### Audio und Video

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | resumo áudio | Reiter „Resumo áudio“ |
| Sprachausgabe | Text-to-speech | Síntese de voz | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | voz do sistema | |
| Offline-Stimme | offline voice | voz offline | Piper; „Configurar voz offline“, „Gerir voz offline“ |
| Stimme / Stimmen | voice / voices | voz / vozes | |
| Sprecher / Sprecherin | speaker / narrator | orador / narradora | „Sprecherin“ → Anzeige „Narradora“ |
| Moderatorin / Experte | host / expert | apresentadora / especialista | Anzeige „Apresentadora“ / „Especialista“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Resumo / Conversa em podcast / Síntese breve | nur Anzeige |
| kurz / mittel / lang | short / medium / long | curto / médio / longo | |
| Schwerpunkt | focus | foco | |
| Skript | script | guião | pt-PT, nicht „roteiro“/„script“ |
| Beitrag | episode | episódio | |
| Abschnitt (Skript) | segment | segmento | |
| Audiodatei | audio file | ficheiro de áudio | |
| Tonspur | audio track | faixa de áudio | |
| Wiedergabe / Abspielen | playback / play | reprodução / reproduzir | |
| Tempo | speed | velocidade | |
| Erklärvideo | explainer video | vídeo explicativo | |
| Videoübersicht | video overview | resumo em vídeo | Reiter „Vídeo“ |
| Szene(n) | scene(s) | cena(s) | |
| Sprechtext(e) | narration | narração | |
| vertont | narrated | narrado | |
| zusammensetzen (Audio) | combine | juntar | |
| veraltet | outdated | desatualizado | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | estimativa / duração / custo | |
| Einführungspreis | introductory price | preço de lançamento | |
| Sprachausgabe (Option) | text-to-speech option | opção de síntese de voz | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Definições › Hora e idioma › Idioma e região › Opções de idioma | Windows 11 pt-PT (bitte prüfen) |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Hora e idioma › Voz › Gerir vozes › Adicionar vozes | Windows 11 pt-PT (bitte prüfen) |
| „Sprachausgabe“ bzw. „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | «Conversão de texto em voz» | Funktion im Sprachpaket (bitte prüfen) |
| Kontingent | quota | quota | Gemini |
| kostenlose Stufe | free tier | escalão gratuito | Gemini; pt-PT „escalão“ |
| Zeitüberschreitung | timeout | tempo limite excedido | |
| Audiodatei erzeugen | Generate audio file | Gerar ficheiro de áudio | |
| Audio zusammensetzen | Combine audio | Juntar áudio | |
| Vollbild | full screen | ecrã inteiro | |
| pausiert | paused | em pausa | |

### Installationsprogramm

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | instalação / assistente | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | pasta de instalação / pasta de destino | |
| Standardordner | default folder | pasta predefinida | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | atalho no menu Iniciar / atalho no ambiente de trabalho | pt-PT „ambiente de trabalho“ |
| Eintrag im Anwendungsmenü | application menu entry | entrada no menu de aplicações | Linux |
| Benutzerdaten | user data | dados do utilizador | |
| Neuinstallation / Update | new installation / update | nova instalação / atualização | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Instalar / Atualizar / Desinstalar | Knöpfe |
| Fertig stellen | Finish | Concluir | letzter Schritt |
| Fertig (Schritt) | Done | Concluído | Schrittanzeige |
| StudyScope deinstallieren | Uninstall StudyScope | Desinstalar o StudyScope | Linux-Menü, Fenstertitel |
| Endgültig löschen | Delete permanently | Eliminar permanentemente | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Definições → Aplicações → Aplicações instaladas | Windows 11 pt-PT (bitte prüfen) |
| Entwickler-Build | developer build | compilação de programador | |
| „… %“ (mit Leerzeichen) | „…%“ (ohne) | „…%“ (ohne) | `Progress_Percent` |

### Exporte

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Índice | Bericht HTML |
| F: / A: | Q: / A: | P: / R: | Pergunta/Resposta |
| Lösung / Lösungen | Solution / Solutions | Solução / Soluções | |
| Prüfen | Check | Verificar | Knopf im Selbsttest |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Correto! / Incorreto. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (mais do que uma resposta correta) | pt-PT „mais do que“ |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Expandir tudo / Reduzir tudo | |
| Alle umdrehen | Flip all | Virar todos | |
| Erstellt mit StudyScope | Created with StudyScope | Criado com o StudyScope | Fußzeile |
| erstellt am … | created … | criado em … | |
| Quellen: … | Sources: … | Fontes: … | |
| vertont mit … | narrated with … | narrado com … | |
| mit Ton / ohne Ton | with sound / without sound | com som / sem som | |
| Sprechtexte je Folie | Narration per slide | Narração por diapositivo | |
| Vorige / Nächste Folie | Previous / Next slide | Diapositivo anterior / seguinte | |
| Leertaste / Pos1 / Ende | Space / Home / End | Espaço / Home / End | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | «StudyScope Pergunta» | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | «Título», «Rodapé», «Número do diapositivo» | PowerPoint pt-PT |

### Websuche

| Deutsch | Englisch | Portugiesisch (pt-PT) | Hinweis |
|---|---|---|---|
| Websuche | web search | pesquisa na Web | „🌐 Pesquisa na Web“; nicht „busca“ (BR) |
| Suchdienst | search provider | serviço de pesquisa | |
| Kein Suchdienst | No search provider | Nenhum serviço de pesquisa | |
| Auch im Internet suchen | Also search the web | Pesquisar também na Web | |
| Treffer (der Suche) | result(s) | resultado(s) | „Resultados por pergunta“ |
| Web-Quelle | web source | fonte da Web | |
| Suchanfrage | search query | consulta de pesquisa | |
| Instanz (SearXNG) | instance | instância | „Endereço da instância SearXNG“ |
| Metasuchmaschine | metasearch engine | metamotor de pesquisa | |
| Kontingent / Monatskontingent | quota / monthly quota | quota / quota mensal | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | limite de gastos pay-as-you-go | |
| Credit | credit | credit(s) | nicht übersetzen |
| Schlüssel holen | Get a key | Obter uma chave | „Obter uma chave da Tavily“ |
| Suchindizes Dritter | third-party search indexes | índices de pesquisa de terceiros | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Ativar a pesquisa na Web? / Compreendi, ativar | |
| Web an | Web on | Web ativa | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Materiais: / Web: | |
| Keine Web-Treffer | No web results | Sem resultados da Web | |
| Websuche nicht verfügbar | Web search unavailable | Pesquisa na Web indisponível | |
| Quellen: | Sources: | Fontes: | Chat-Protokoll |
| Zugang (prüfen) | access (check) | acesso (verificar) | „A verificar o acesso à Tavily…“ |
| Trotzdem speichern | Save anyway | Guardar mesmo assim | |
| Nicht gespeichert: … | Not saved: … | Não guardado: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | guardado, mas não verificado | |
| Tavily-Konto öffnen | Open Tavily account | Abrir conta Tavily | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Utilizados este mês segundo a Tavily: 3 de 1000 credits | Zahl über die Kultur; Mehrzahl über ICU |
| Einstellungen der Websuche | Web search settings | Definições da pesquisa na Web | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Abrir definições | |
| Im Internet suchen nach | Search the web for | Pesquisar na Web por | Suchfeld Datentabelle |
| Suchtext | search text | texto de pesquisa | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Pesquisar também na Web ao adicionar linhas | |
| Web: Titel | Web: title | Web: título | „Web:“ bleibt |
| Quellen aus dem Internet | Sources from the web | Fontes da Internet | Abschnitt im Bericht |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | consultado em … | |
| Websuche nach „…“ | Web search for “…” | Pesquisa na Web por «…» | |
| … Quellen aus dem Internet zitiert | … web sources cited | … fontes da Web citadas | |
| … stützt sich auf das Internet | … is based on the web | … baseia-se na Web | |
