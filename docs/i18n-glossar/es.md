## Spanisch (es)

Zielvariante: Spanisch (Spanien, es-ES). Grundlage: `docs/i18n-glossar.md` (Deutsch → Englisch). Wo Englisch und Spanisch sich unterscheiden, gilt diese Tabelle.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend **„tú“** (informell, direkt): „Selecciona al menos un documento.“, „Introduce tu clave de API.“ Begründung: Der aktuelle Microsoft-Styleguide für Spanisch verlangt „tú“, ebenso Apple und Google; Lernsoftware (Duolingo, Quizlet, Anki) duzt ebenfalls. Kein „usted“, kein „por favor“ in jeder Meldung (wie im Englischen). Possessiva entsprechend: „tus materiales“, „tu perfil“. |
| Groß-/Kleinschreibung | Satzschreibung (*sentence case*) für Knöpfe, Menüs, Reiter, Überschriften und Beschriftungen: nur das erste Wort groß („Abrir archivo…“, „Probar conexión“). Großgeschrieben nur Eigennamen, Produktnamen und „StudyScope“. Sprachnamen, Monate und Wochentage klein („inglés“, „julio“). „internet“ klein (RAE). |
| Anführungszeichen | « » (spanische Winkel, RAE-Empfehlung), ohne Leerzeichen innen: «Guardar». Verschachtelt: «… “…” …». |
| Leerzeichen vor Satzzeichen | Keines vor `. , ; : ! ? …`. **Prozent mit geschütztem Leerzeichen** (U+00A0): „50 %“ (RAE/Microsoft es-ES) – wie im Deutschen. |
| Frage- und Ausrufezeichen | Immer mit öffnendem Zeichen: „¿Eliminar el perfil?“, „¡Correcto!“. Steht ein Platzhalter am Satzanfang, trotzdem „¿{name}…?“. |
| Auslassungszeichen | „…“ als ein Zeichen (U+2026), direkt am Wort ohne Leerzeichen: „Pensando…“, „Abrir archivo…“. |
| Knopfform | **Infinitiv** für Knöpfe, Menüeinträge und Befehle („Guardar“, „Generar tarjetas“, „Crear perfil“) – Microsoft-Konvention. Anweisungen in Meldungen im Imperativ mit „tú“ („Comprueba la conexión.“). |
| Verbformen in Meldungen | Spanien: Pretérito perfecto für gerade Geschehenes („Se ha guardado el archivo.“, „Se ha cancelado la generación.“), nicht das lateinamerikanische Indefinido („Se guardó“). |
| KI erzeugt / Benutzer legt an / erneut | „generar“ (KI: „Generar tarjetas“) / „crear“ (Benutzer: „Crear perfil“) / „Regenerar“ (erneut durch die KI). |
| Mehrzahl (CLDR) | Kategorien **one / many / other**. `one` = genau 1 („# diapositiva“). `many` gilt für große runde Zahlen (1 000 000, 2 000 000 …) – Form wie `other` („# diapositivas“). `other` für alles andere inkl. 0. Alle drei Kategorien in jeder `plural`-Auswahl angeben. |
| Zahlen | Über die Kultur; vierstellige Zahlen ohne Tausendertrenner (RAE: „1000“), sonst Punkt bzw. geschütztes Leerzeichen laut `es-ES` – nie im Text festschreiben. |
| Genus | Viele Platzhalter-Texte brauchen Kongruenz („Se ha eliminado la tarjeta“ / „el informe“). Bei Platzhaltern unbekannten Geschlechts Konstruktionen ohne Artikel wählen („Elemento eliminado: {name}“). |
| Abkürzungen | z. B. → „p. ej.“; ca. → „aprox.“; ggf. → „si es necesario“ (ausschreiben); inkl. → „incl.“; usw. → „etc.“; Nr. → „n.º“. Sparsam verwenden. |
| Tastennamen | Wie in Windows es-ES / auf spanischen Tastaturen: Ctrl, Mayús, Alt, Barra espaciadora, Entrar, Esc, Supr, Inicio, Fin, Re Pág, Av Pág. Kombination mit „+“: „Ctrl + B“. |
| Rechtschreibung | Aktuelle RAE-Norm: „guion“ (ohne Akzent), „solo“ (ohne Akzent), „este/ese“ ohne Akzent, „pódcast“, „vídeo“ (Spanien, mit Akzent), „coste“ (Spanien statt „costo“), „ordenador“ statt „computadora“, „archivo“ (Microsoft) statt „fichero“. |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle. |
| Platzhalter, ICU | Namen unverändert, Reihenfolge darf sich ändern; `'` als Apostroph kommt im Spanischen kaum vor. |

### Tasten

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | Windows es-ES schreibt „Ctrl“ (Tastatur „Control“) |
| Umschalt | Shift | Mayús | |
| Alt | Alt | Alt | |
| Leertaste | Space | Barra espaciadora | kurz im Player: „Espacio“ |
| Eingabetaste / Enter | Enter | Entrar | Microsoft-Styleguide; Tastaturaufdruck „Intro“ |
| Esc | Esc | Esc | |
| Entf | Del | Supr | |
| Pos1 / Ende | Home / End | Inicio / Fin | |
| Bild auf / Bild ab | Page Up / Page Down | Re Pág / Av Pág | |
| Pfeil links/rechts | Left/Right arrow | Flecha izquierda/derecha | |
| Doppelklick | double-click | doble clic | „Haz doble clic para editar“ |
| Mausrad | mouse wheel | rueda del ratón | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Más / Ctrl + Menos | |

### Allgemeine Oberfläche

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Configuración | wie Windows es-ES |
| Profil | profile | perfil | |
| Profil / Thema | Profile / topic | Perfil / tema | |
| Themengebiet | subject area | área temática | |
| Neues Profil… | New profile… | Nuevo perfil… | |
| Datei öffnen… | Open file… | Abrir archivo… | |
| Hilfe | Help | Ayuda | |
| Über StudyScope | About StudyScope | Acerca de StudyScope | |
| StudyScope unterstützen | Support StudyScope | Apoyar StudyScope | |
| Anwendung schließen | Exit | Salir | |
| Reiter | tab | pestaña | |
| Zoom (der Oberfläche) | zoom | zoom | „Zoom de la interfaz“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Acercar / Alejar | Microsoft-Begriffe |
| Standardgröße | default size | tamaño predeterminado | |
| » Mehr | » More | » Más | |
| Seitenleiste | sidebar | barra lateral | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Contraer/expandir barra lateral | |
| Statusleiste | status bar | barra de estado | |
| Menü | menu | menú | |
| Fenster | window | ventana | |
| Vollbild | full screen | pantalla completa | |
| Vortragsmodus | presentation mode | modo presentación | |
| Ansicht | view | vista | |
| Abschnitt | section | sección | |
| Darstellung | Appearance | Apariencia | |
| Farbschema | Color scheme | Esquema de colores | |
| Hell / Dunkel / System | Light / Dark / System | Claro / Oscuro / Sistema | |
| Zurzeit: | Currently: | Actualmente: | |
| Sprache | Language | Idioma | „idioma“ für Sprachen, „lenguaje“ nie |
| Oberfläche | interface | interfaz | „idioma de la interfaz“ |
| Profil „Standard“ (Anzeige) | Default | Predeterminado | nur Anzeige, gespeichert bleibt „Standard“ |
| Sprache der KI-Ergebnisse (Ergebnissprache) | Language of AI results | Idioma de los resultados de la IA | kurz: „idioma de los resultados“; Option „Como la interfaz“ / „Como los documentos“ |
| Übersetzungsfehler melden | Report a translation error | Notificar error de traducción | |

### Knöpfe und Aktionen

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Guardar | |
| Abbrechen | Cancel | Cancelar | |
| Schließen | Close | Cerrar | |
| Übernehmen | Apply | Aplicar | |
| Löschen | Delete | Eliminar | nicht „Borrar“ (das ist „Clear“) |
| Umbenennen | Rename | Cambiar nombre | |
| Bearbeiten | Edit | Editar | |
| Hinzufügen | Add | Añadir | es-ES; „Agregar“ ist lateinamerikanisch |
| Exportieren / Export | Export | Exportar / exportación | |
| Drucken / PDF | Print / PDF | Imprimir / PDF | |
| Kopieren | Copy | Copiar | |
| Senden | Send | Enviar | |
| Erneut versuchen | Try again | Reintentar | |
| Weiter / Zurück | Next / Back | Siguiente / Atrás | |
| Fertig | Done | Listo | |
| Alle an / Alle aus | Select all / Clear all | Seleccionar todo / Desmarcar todo | |
| Aufklappen / Zuklappen | Expand / Collapse | Expandir / Contraer | |
| Im Browser öffnen | Open in browser | Abrir en el navegador | |
| Meldung schließen | Dismiss message | Cerrar mensaje | |
| Technische Details | Technical details | Detalles técnicos | |

### Meldungen

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Nota | |
| Tipp | Tip | Consejo | |
| Warnung | Warning | Advertencia | |
| Fehler | Error | Error | |
| Fehler beim … | Could not … | No se ha podido … | „No se ha podido guardar el archivo: {0}“ |
| … wurde abgebrochen. | … was canceled. | Se ha cancelado … | „Se ha cancelado la generación.“ |
| … erfolgreich gespeichert | … saved | … guardado / Se ha guardado … | Genus beachten |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Selecciona al menos un documento a la izquierda. | |
| nicht verfügbar | not available | no disponible | |

### KI-Anbindung

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| KI | AI | IA | |
| KI-Modell | AI model | modelo de IA | |
| Chat-KI | chat AI | IA del chat | |
| Anbieter | provider | proveedor | |
| Fake-KI (Testmodus) | Fake AI (test mode) | IA ficticia (modo de prueba) | gespeicherter Modellname bleibt deutsch |
| Lokal | local | local | „Ollama (local)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Personalizado (compatible con OpenAI) | |
| API-Schlüssel | API key | clave de API | |
| Endpunkt / Server-Adresse | endpoint / server URL | punto de conexión / dirección del servidor | Microsoft: „punto de conexión“ |
| Modelle suchen | Find models | Buscar modelos | |
| Modelle online abrufen | Fetch models online | Obtener modelos en línea | |
| Speichern & Verbinden | Save & connect | Guardar y conectar | |
| Verbindung testen | Test connection | Probar conexión | |
| Zeitüberschreitung | timeout | tiempo de espera agotado | |
| Kontingent | quota | cuota | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope está pensando… | |
| Antwortet … | Answering… | Respondiendo… | |

### Dokumente und Chat

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | documento(s) | |
| aktivierte / angehakte Dokumente | selected documents | documentos seleccionados | |
| fehlt (Datei nicht gefunden) | missing | no encontrado | Kennzeichen in der Liste |
| Unterlagen | materials | materiales | „según mis materiales“; durchgehend dabei bleiben |
| Textstelle(n) | passage(s) | fragmento(s) | |
| Auszüge | excerpts | extractos | |
| Quelle / Quelldokumente | source / source documents | fuente / documentos de origen | |
| Chat & Fragen | Chat & questions | Chat y preguntas | Reitername |
| Gesprächsverlauf | conversation history | historial de la conversación | |
| Chat-Protokoll | chat log | registro del chat | |
| Sie / Assistent (KI) | You / Assistant (AI) | Tú / Asistente (IA) | |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Útil / No útil | |

### Lernen

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Tarjetas | Reiter kurz; ausführlich „tarjetas de estudio“ |
| Karteikarte(n) | flashcard(s) | tarjeta(s) | wie Anki/Quizlet es; nicht „ficha“ |
| Stapel | deck | mazo | wie Anki es |
| Lernstand | learning progress | progreso de aprendizaje | |
| Vorderseite / Rückseite | front / back | anverso / reverso | |
| Umdrehen | Flip | Voltear | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Lo sabía / No lo sabía | |
| Mindmap | mind map | mapa mental | Reiter „Mapa mental“ |
| Ast / Hauptast | branch / main branch | rama / rama principal | |
| Knoten | node | nodo | |
| Thema / Unterthema | topic / subtopic | tema / subtema | |
| Im Chat erklären lassen | Explain in chat | Explicar en el chat | |
| Präsentation | presentation | presentación | |
| Folie(n) | slide(s) | diapositiva(s) | |
| Titelfolie | title slide | diapositiva de título | |
| Stichpunkt(e) | bullet point(s) | viñeta(s) | wie PowerPoint es |
| Sprechernotizen | speaker notes | notas del orador | wie PowerPoint es |
| Quiz | quiz | cuestionario | Reiter „Cuestionario“ (wie Microsoft Forms es) |
| Frage / Antwort | question / answer | pregunta / respuesta | |
| Fragenpool | question pool | banco de preguntas | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | respuesta única / respuesta múltiple | |
| Wahr / Falsch | True / False | Verdadero / Falso | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Correcto / Incorrecto | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | modo práctica / modo examen | |
| Falsche wiederholen | Retry incorrect | Repetir las incorrectas | |
| Ergebnis / Verlauf | result / history | resultado / historial | |

### Datentabelle und Bericht

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | tabla de datos | Reiter „Tabla de datos“ |
| Zeile / Spalte | row / column | fila / columna | |
| Zelle | cell | celda | |
| Kopfzeile | header row | fila de encabezado | |
| Sortieren / Filter | sort / filter | ordenar / filtro | |
| Weitere Zeilen ergänzen | Add more rows | Añadir más filas | |
| Vorlage | template | plantilla | |
| Zeitleiste | timeline | cronología | Vorlage |
| Bericht(e) | report(s) | informe(s) | nicht „reporte“ (Lateinamerika) |
| Studio-Inhalte einbetten | Embed studio content | Insertar contenido del estudio | „insertar“ wie Office es |
| Zusammenfassung | summary | resumen | |
| Begriffe / Glossar | terms / glossary | términos / glosario | |
| Merksatz | key takeaway | idea clave | |
| Selbsttest | self-test | autoevaluación | |
| Eigene Vorgabe | Custom instructions | Instrucciones personalizadas | |
| Ihre Vorgabe | Your instructions | Tus instrucciones | |
| Quelle (Spalte) | source | Fuente | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Basado en: … | |
| Lernübersicht | Study guide | Guía de estudio | |
| Zusammenfassung / Briefing | Summary / briefing | Resumen / informe breve | |
| Eingebettet | Embedded | Insertado | |
| Wiederholung (doppelte Zeile) | duplicate | duplicado | |

### Audio und Video

| Deutsch | Englisch | Spanisch | Anzeige gespeicherter Werte / Hinweis |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | resumen de audio | |
| Sprachausgabe | Text-to-speech | Texto a voz | Einstellungsabschnitt und Karte (wie Windows es) |
| Systemstimme | system voice | voz del sistema | |
| Offline-Stimme | offline voice | voz sin conexión | „sin conexión“ wie Microsoft es |
| Stimme / Stimmen | voice / voices | voz / voces | |
| Sprecher / Sprecherin | speaker / narrator | locutor / narradora | „Sprecherin“ wird als „Narradora“ angezeigt |
| Moderatorin / Experte | host / expert | presentadora / experto | Anzeige „Presentadora“ / „Experto“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Resumen / Conversación de pódcast / Resumen breve | nur Anzeige, Prompt bleibt deutsch |
| kurz / mittel / lang | short / medium / long | corto / medio / largo | |
| Schwerpunkt | focus | enfoque | |
| Skript | script | guion | RAE ohne Akzent |
| Beitrag | episode | episodio | |
| Abschnitt (Skript) | segment | segmento | |
| Audiodatei | audio file | archivo de audio | |
| Tonspur | audio track | pista de audio | |
| Wiedergabe / Abspielen | playback / play | reproducción / reproducir | |
| Tempo | speed | velocidad | |
| Erklärvideo | explainer video | vídeo explicativo | |
| Videoübersicht | video overview | resumen en vídeo | Reiter „Vídeo“ |
| Szene(n) | scene(s) | escena(s) | |
| Sprechtext(e) | narration | narración | |
| vertont | narrated | narrado | |
| zusammensetzen (Audio) | combine | combinar | |
| veraltet | outdated | desactualizado | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | estimación / duración / coste | es-ES „coste“ |
| Einführungspreis | introductory price | precio de lanzamiento | |
| Sprachausgabe (Option) | text-to-speech option | opción de texto a voz | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Configuración › Hora e idioma › Idioma y región › Opciones de idioma | Windows 11 es-ES |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Hora e idioma › Voz › Administrar voces › Agregar voces | Windows nutzt hier „Agregar“; bitte prüfen |
| „Sprachausgabe“ bzw. „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | «Texto a voz» | Funktion im Sprachpaket; bitte prüfen |
| Kontingent | quota | cuota | Gemini |
| kostenlose Stufe | free tier | nivel gratuito | Gemini |
| Zeitüberschreitung | timeout | tiempo de espera agotado | |
| Audiodatei erzeugen | Generate audio file | Generar archivo de audio | |
| Audio zusammensetzen | Combine audio | Combinar audio | |
| Vollbild | full screen | pantalla completa | |
| pausiert | paused | en pausa | |

### Installationsprogramm

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | instalación / asistente | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | carpeta de instalación / carpeta de destino | |
| Standardordner | default folder | carpeta predeterminada | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | acceso directo en el menú Inicio / en el escritorio | |
| Eintrag im Anwendungsmenü | application menu entry | entrada en el menú de aplicaciones | Linux |
| Benutzerdaten | user data | datos de usuario | |
| Neuinstallation / Update | new installation / update | instalación nueva / actualización | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Instalar / Actualizar / Desinstalar | |
| Fertig stellen | Finish | Finalizar | |
| Fertig (Schritt) | Done | Listo | |
| StudyScope deinstallieren | Uninstall StudyScope | Desinstalar StudyScope | |
| Endgültig löschen | Delete permanently | Eliminar definitivamente | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Configuración → Aplicaciones → Aplicaciones instaladas | Windows 11 es-ES |
| Entwickler-Build | developer build | versión de desarrollo | |
| „… %“ (mit Leerzeichen) | „…%“ (ohne) | „… %“ (mit geschütztem Leerzeichen) | RAE; wie Deutsch |
| Schlüsselbund | keyring | depósito de claves | wie GNOME es; KWallet bleibt Name |

### Exporte

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Índice | |
| F: / A: | Q: / A: | P: / R: | |
| Lösung / Lösungen | Solution / Solutions | Solución / Soluciones | |
| Prüfen | Check | Comprobar | |
| Richtig! / Leider falsch. | Correct! / Incorrect. | ¡Correcto! / Incorrecto. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (hay más de una respuesta correcta) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Expandir todo / Contraer todo | |
| Alle umdrehen | Flip all | Voltear todas | |
| Erstellt mit StudyScope | Created with StudyScope | Creado con StudyScope | |
| erstellt am … | created … | creado el … | |
| Quellen: … | Sources: … | Fuentes: … | |
| vertont mit … | narrated with … | narrado con … | |
| mit Ton / ohne Ton | with sound / without sound | con sonido / sin sonido | |
| Sprechtexte je Folie | Narration per slide | Narración por diapositiva | |
| Vorige / Nächste Folie | Previous / Next slide | Diapositiva anterior / siguiente | |
| Leertaste / Pos1 / Ende | Space / Home / End | Espacio / Inicio / Fin | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | «StudyScope Pregunta» | Name in Word |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | «Título», «Pie de página», «Número de diapositiva» | wie PowerPoint es |

### Websuche

| Deutsch | Englisch | Spanisch | Hinweis |
|---|---|---|---|
| Websuche | web search | búsqueda web | Abschnitt „🌐 Búsqueda web“ |
| Suchdienst | search provider | proveedor de búsqueda | |
| Kein Suchdienst | No search provider | Ningún proveedor de búsqueda | |
| Auch im Internet suchen | Also search the web | Incluir internet | Name des Häkchens; Hinweise nennen es genau so |
| Treffer (der Suche) | result(s) | resultado(s) | „Resultados por pregunta“ |
| Web-Quelle | web source | fuente web | |
| Suchanfrage | search query | consulta de búsqueda | |
| Instanz (SearXNG) | instance | instancia | „Dirección de la instancia de SearXNG“ |
| Metasuchmaschine | metasearch engine | metabuscador | |
| Kontingent / Monatskontingent | quota / monthly quota | cuota / cuota mensual | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | límite de gasto de pago por uso | |
| Credit | credit | crédito | Abrechnungseinheit von Tavily; direkte Entsprechung, kein anderes Wort |
| Schlüssel holen | Get a key | Obtener una clave | „Obtener una clave de Tavily“ |
| Suchindizes Dritter | third-party search indexes | índices de búsqueda de terceros | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | ¿Activar la búsqueda web? / Entendido, activar | |
| Web an | Web on | Web activada | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Materiales: / Web: | |
| Keine Web-Treffer | No web results | Sin resultados web | |
| Websuche nicht verfügbar | Web search unavailable | Búsqueda web no disponible | |
| Quellen: | Sources: | Fuentes: | |
| Zugang (prüfen) | access (check) | acceso (comprobar) | „Comprobando el acceso a Tavily…“ |
| Trotzdem speichern | Save anyway | Guardar de todos modos | |
| Nicht gespeichert: … | Not saved: … | No guardado: … | |
| gespeichert, aber nicht geprüft | saved, but not checked | guardado, pero sin comprobar | |
| Tavily-Konto öffnen | Open Tavily account | Abrir cuenta de Tavily | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Consumido este mes según Tavily: 3 de 1000 créditos | Zahl über die Kultur; Mehrzahl über ICU |
| Einstellungen der Websuche | Web search settings | Configuración de la búsqueda web | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Abrir configuración | |
| Im Internet suchen nach | Search the web for | Buscar en internet | Suchfeld; einziger Text, der ins Netz geht |
| Suchtext | search text | texto de búsqueda | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Buscar también en internet al añadir filas | |
| Web: Titel | Web: title | Web: título | „Web:“ in allen Sprachen gleich |
| Quellen aus dem Internet | Sources from the web | Fuentes de internet | |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | consultado el … | |
| Websuche nach „…“ | Web search for “…” | Búsqueda web de «…» | |
| … Quellen aus dem Internet zitiert | … web sources cited | … fuentes web citadas | Mehrzahl über ICU |
| … stützt sich auf das Internet | … is based on the web | … se basa en internet | |

### Bleibt unübersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, KWallet, Word, Excel, PowerPoint; „StudyScope Setup“.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON.
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen, Formatnamen in Prompts, Spaltenvorschläge der Vorlagen, Profilname „Standard“, Spaltenname „Quelle“ – nur die Anzeige wird übersetzt.
- **Quellmarken** „[W1]“ und das Präfix „Web:“.
