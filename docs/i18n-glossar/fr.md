## Französisch (fr)

Glossar Deutsch → Englisch → Französisch (Frankreich, fr-FR) für die Oberfläche von StudyScope. Grundlage ist `docs/i18n-glossar.md`; die französischen Texte entstehen aus den englischen `.resx`-Dateien. Verbindlich: Wer einen Begriff hier findet, nimmt genau diese Form – auch in Meldungen, die den Begriff nur erwähnen (Knopf und Meldung müssen übereinstimmen). In der Spalte „Französisch“ stehen vor ; : ! ? % und innerhalb « » bereits echte U+202F-Zeichen – beim Kopieren erhalten.

### Grundregeln

| Thema | Regel |
|---|---|
| Anrede | Durchgehend **« vous »** (Siezen). Microsoft-, Apple- und Google-Styleguides für Französisch verwenden in Software „vous“; Lernsoftware für Studierende und Erwachsene ebenso. Direkt und knapp wie im Englischen: „Sélectionnez …“ statt „Veuillez sélectionner …“; „veuillez“ nur, wenn der Benutzer etwas außerhalb der App tun muss. |
| Knöpfe, Menüs, Befehle | **Infinitiv** (Microsoft-Konvention): „Enregistrer“, „Ouvrir un fichier…“, „Tester la connexion“, „Générer des fiches“. Anweisungen in Meldungen dagegen im **Imperativ** mit „vous“: „Sélectionnez au moins un document.“ |
| Groß-/Kleinschreibung | Wie im Englischen *sentence case*: nur das erste Wort groß („Paramètres de la recherche web“, „Tester la connexion“). Großgeschrieben nur Produktnamen, „StudyScope“, Windows-Begriffe wie „Bureau“ und „menu Démarrer“ wie in Windows. Großbuchstaben mit Akzent behalten den Akzent („À propos de StudyScope“, „État“). |
| Anführungszeichen | **« … »** mit schmalem geschütztem Leerzeichen U+202F innen: « Créer » (zwischen den Zeichen U+202F). Zitat im Zitat: “…”. Nie "…" oder „…“. |
| Leerzeichen vor Satzzeichen | **U+202F** (schmales geschütztes Leerzeichen) vor `;` `:` `!` `?` und vor `%` sowie innerhalb `« »`. Nie ein normales Leerzeichen (Zeilenumbruch vor dem Zeichen). Kein Leerzeichen vor `.` `,` `…` `)`. Ausnahme: Kennungen, die in allen Sprachen gleich bleiben müssen (`Web:` in der Quellspalte, `[W1]`, Dateinamen, Befehle). |
| Auslassungszeichen | „…“ als ein Zeichen (U+2026), direkt am Wort ohne Leerzeichen: „Ouvrir un fichier…“, „StudyScope réfléchit…“. |
| Emojis und Zeichen | ⚠️ ✓ ✗ 📄 ▶ » usw. unverändert an derselben Stelle. |
| Gendern / Platzhalter | Keine Formen wie „enregistré(e)“ oder „utilisateur·rice“. Sätze so bauen, dass das Partizip nicht vom Platzhalter abhängt: „Fichier enregistré : {path}“, „Le rapport « {title} » a été enregistré.“ |
| Mehrzahl (CLDR) | Kategorien **one / many / other**. `one` gilt für 0 und 1 („0 fiche“, „1 fiche“ – französische Regel); `many` nur für große runde Zahlen (1 000 000, 1,5 million) und hat **dieselbe Form wie other**: `{count, plural, one {# fiche} many {# fiches} other {# fiches}}`. Wird aus dem Englischen übernommen `=1` statt `one`, so lautet „0“ dann wie other – bei Bedarf `one` verwenden. |
| Zahlen, Datum, Uhrzeit | Nur über die Kultur (`CurrentCulture`), nie im Text festschreiben. fr-FR: Tausender mit U+202F („1 000“), Dezimalkomma, Datum „01/12/2026“, „1 décembre 2026“, 24-Stunden-Uhr. |
| Abkürzungen | z. B. → **p. ex.**; ca. → **env.**; ggf. → **le cas échéant** (ausgeschrieben); inkl. → **y compris**; usw. → **etc.**; Nr. → **n°**; Min./Sek. → **min / s**; MB → **Mo** nur im Fließtext ist üblich, in StudyScope aber **MB** beibehalten, weil Werte aus `MediaFormat` kommen. |
| Tastennamen | Wie in Windows auf Französisch: **Ctrl** (nicht „Strg“), **Maj** (Umschalt), **Alt**, **Espace**, **Entrée**, **Échap**, **Suppr**, **Origine / Fin**, **Pg préc / Pg suiv**. Kombinationen „Ctrl + B“. |
| KI erzeugt etwas | **générer** („Générer des fiches“, „Générer la carte mentale“). |
| Benutzer legt etwas an | **créer** („Créer un profil“). |
| Erneut durch die KI | **Régénérer**. |
| Platzhalter, Apostroph | Platzhalternamen unverändert. Immer das typografische ’ (U+2019), nie das gerade ' – auch nicht verdoppelt; ein gerades ' vor { } # | würde den Text als ICU-Literal verschlucken (Prüfung im Übersetzungswerkzeug). |
| Länge | Französisch ist ca. 20–30 % länger als Englisch. Knöpfe und Reiter so kurz wie möglich; lieber ein kürzeres Synonym als Abschneiden. |

### Tasten

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Strg | Ctrl | Ctrl | Beschriftung französischer Tastaturen/Windows |
| Umschalt | Shift | Maj | |
| Alt | Alt | Alt | |
| Leertaste | Space | Espace | |
| Eingabetaste / Enter | Enter | Entrée | |
| Esc | Esc | Échap | |
| Entf | Del | Suppr | |
| Pos1 / Ende | Home / End | Origine / Fin | |
| Bild auf / Bild ab | Page Up / Page Down | Pg préc / Pg suiv | ausgeschrieben „Page précédente / Page suivante“ |
| Pfeil links/rechts | Left/Right arrow | Flèche gauche/droite | |
| Doppelklick | double-click | double-clic | „Double-cliquez pour modifier“ |
| Mausrad | mouse wheel | molette de la souris | |
| Strg + Plus / Strg + Minus | Ctrl + Plus / Ctrl + Minus | Ctrl + Plus / Ctrl + Moins | |

### Nicht übersetzt

- **Produkt- und Dienstnamen:** StudyScope, Ollama, LM Studio, Google Gemini, Gemini TTS, OpenAI, Mistral AI, Tavily, SearXNG, Piper, ffmpeg, PayPal, GitHub, Windows, Linux, WebView2, WebKitGTK, Word, Excel, PowerPoint, Visual C++.
- **Dateiformate:** PDF, CSV, TXT, HTML, DOCX, PPTX, XLSX, WAV, MP3, MP4, Markdown, JSON.
- **Befehle und Pfade:** `winget install Gyan.FFmpeg`, `sudo apt install ffmpeg`, Dateinamen, Umgebungsvariablen.
- **Gespeicherte Werte und Prompt-Bestandteile:** Sprecherrollen („Sprecherin“, „Moderatorin“, „Experte“), Formatnamen in Prompts („Podcast-Gespräch“), Spaltenvorschläge der Vorlagen, gespeicherter Spaltenname „Quelle“, Profilname „Standard“ – nur die Anzeige wird übersetzt.
- **Kennungen:** `[W1]`, `Web:` in der Quellspalte, `Credit` als Einheit (aber klein und mit Plural: „crédit(s)“, siehe Websuche).

### Allgemeine Oberfläche

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Einstellungen | Settings | Paramètres | wie Windows |
| Profil | profile | profil | |
| Profil / Thema | Profile / topic | Profil / thème | Beschriftung der Profilauswahl |
| Profil „Standard“ (Anzeige) | Default | Par défaut | gespeichert bleibt „Standard“ |
| Themengebiet | subject area | domaine | |
| Neues Profil… | New profile… | Nouveau profil… | |
| Datei öffnen… | Open file… | Ouvrir un fichier… | |
| Hilfe | Help | Aide | |
| Über StudyScope | About StudyScope | À propos de StudyScope | |
| StudyScope unterstützen | Support StudyScope | Soutenir StudyScope | |
| Übersetzungsfehler melden | Report a translation error | Signaler une erreur de traduction | |
| Anwendung schließen | Exit | Quitter | |
| Reiter | tab | onglet | |
| Zoom (der Oberfläche) | zoom | zoom | „Zoom der Oberfläche“ → „Zoom de l’interface“ |
| Vergrößern / Verkleinern | Zoom in / Zoom out | Zoom avant / Zoom arrière | |
| Standardgröße | default size | Taille par défaut | Zoom 100 % |
| » Mehr | » More | » Plus | Überlaufmenü der Reiter |
| Seitenleiste | sidebar | barre latérale | |
| Seitenleiste ein-/ausklappen | Collapse/expand sidebar | Réduire/développer la barre latérale | |
| Statusleiste | status bar | barre d’état | |
| Menü | menu | menu | |
| Fenster | window | fenêtre | |
| Vollbild | full screen | plein écran | |
| Vortragsmodus | presentation mode | mode présentation | |
| Ansicht | view | vue | |
| Abschnitt | section | section | |
| Darstellung | Appearance | Apparence | |
| Farbschema | Color scheme | Thème de couleur | |
| Hell / Dunkel / System | Light / Dark / System | Clair / Sombre / Système | |
| Zurzeit: | Currently: | Actuellement : | |
| Sprache | Language | Langue | |
| Oberfläche | interface | interface | |
| Sprache der KI-Ergebnisse (Ergebnissprache) | language of AI results | langue des résultats de l’IA | Auswahl „Comme l’interface“ / „Comme les documents“ |

### Knöpfe und Aktionen

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Speichern | Save | Enregistrer | |
| Abbrechen | Cancel | Annuler | |
| Schließen | Close | Fermer | |
| Übernehmen | Apply | Appliquer | |
| Löschen | Delete | Supprimer | |
| Umbenennen | Rename | Renommer | |
| Bearbeiten | Edit | Modifier | |
| Hinzufügen | Add | Ajouter | |
| Exportieren / Export | Export | Exporter / Exportation | Knopf „Exporter“, Abschnitt „Exportation“ |
| Drucken / PDF | Print / PDF | Imprimer / PDF | |
| Kopieren | Copy | Copier | |
| Senden | Send | Envoyer | |
| Erneut versuchen | Try again | Réessayer | |
| Weiter / Zurück | Next / Back | Suivant / Précédent | |
| Fertig | Done | Terminé | |
| Alle an / Alle aus | Select all / Clear all | Tout cocher / Tout décocher | Häkchen der Dokumente |
| Aufklappen / Zuklappen | Expand / Collapse | Développer / Réduire | |
| Im Browser öffnen | Open in browser | Ouvrir dans le navigateur | |
| Meldung schließen | Dismiss message | Masquer le message | |
| Technische Details | Technical details | Détails techniques | |
| Herunterladen | Download | Télécharger | |
| Entfernen | Remove | Retirer | „Supprimer“ bleibt für Löschen |
| Erneut prüfen | Check again | Vérifier à nouveau | |

### Meldungen

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Hinweis | Note | Remarque | |
| Tipp | Tip | Conseil | |
| Warnung | Warning | Avertissement | |
| Fehler | Error | Erreur | |
| Fehler beim … | Could not … | Impossible de … | „Impossible d’enregistrer le fichier : {0}“ |
| … wurde abgebrochen. | … was canceled. | … annulé. / Opération annulée. | Partizip passend zum Nomen, sonst „Opération annulée.“ |
| … erfolgreich gespeichert | … saved | … enregistré | „Fichier enregistré : {path}“ |
| Bitte wählen Sie links mindestens ein Dokument aus. | Select at least one document on the left. | Sélectionnez au moins un document à gauche. | |
| nicht verfügbar | not available | non disponible | |

### KI-Anbindung

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| KI | AI | IA | |
| KI-Modell | AI model | modèle d’IA | Abschnitt „🤖 Modèle d’IA“ |
| Chat-KI | chat AI | IA du chat | |
| Anbieter | provider | fournisseur | |
| Fake-KI (Testmodus) | Fake AI (test mode) | IA factice (mode test) | |
| Lokal | local | local | „Ollama (local)“ |
| Benutzerdefiniert (OpenAI-kompatibel) | Custom (OpenAI-compatible) | Personnalisé (compatible OpenAI) | |
| API-Schlüssel | API key | clé API | |
| Endpunkt / Server-Adresse | endpoint / server URL | point de terminaison / adresse du serveur | |
| Modelle suchen | Find models | Rechercher des modèles | lokale Dienste |
| Modelle online abrufen | Fetch models online | Récupérer les modèles en ligne | Cloud-Dienste |
| Speichern & Verbinden | Save & connect | Enregistrer et connecter | |
| Verbindung testen | Test connection | Tester la connexion | |
| Zeitüberschreitung | timeout | délai d’attente dépassé | |
| Kontingent | quota | quota | |
| StudyScope denkt nach … | StudyScope is thinking… | StudyScope réfléchit… | |
| Antwortet … | Answering… | Réponse en cours… | |
| Schlüsselbund | keyring | trousseau de clés | Linux Secret Service; „Déverrouillez le trousseau de clés“ |
| entsperren / gesperrt | unlock / locked | déverrouiller / verrouillé | |

### Dokumente und Chat

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Dokument(e) | document(s) | document(s) | |
| aktivierte / angehakte Dokumente | selected documents | documents sélectionnés | |
| fehlt (Datei nicht gefunden) | missing | introuvable | |
| Unterlagen | materials | supports | „anhand meiner Unterlagen“ → „à partir de mes supports“; nie „documents“ (Verwechslung) |
| Textstelle(n) | passage(s) | passage(s) | |
| Auszüge | excerpts | extraits | |
| Quelle / Quelldokumente | source / source documents | source / documents sources | |
| Chat & Fragen | Chat & questions | Chat et questions | Reitername |
| Gesprächsverlauf | conversation history | historique de la conversation | |
| Chat-Protokoll | chat log | journal du chat | |
| Sie / Assistent (KI) | You / Assistant (AI) | Vous / Assistant (IA) | Rollenanzeige |
| Hilfreich / Nicht hilfreich | Helpful / Not helpful | Utile / Pas utile | Bewertung |

### Lernen

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Lernkarteikarten (Reiter) | Flashcards | Fiches | Reiter; ausführlich „fiches de révision“ |
| Karteikarte(n) | flashcard(s) | fiche(s) | durchgehend „fiche“, nie „carte mémoire“ (Verwechslung mit „carte mentale“) |
| Stapel | deck | paquet | wie Anki auf Französisch |
| Lernstand | learning progress | progression | |
| Vorderseite / Rückseite | front / back | recto / verso | |
| Umdrehen | Flip | Retourner | |
| Gewusst / Nicht gewusst | Knew it / Didn't know | Je savais / Je ne savais pas | |
| Mindmap | mind map | carte mentale | Reiter „Carte mentale“ |
| Ast / Hauptast | branch / main branch | branche / branche principale | |
| Knoten | node | nœud | |
| Thema / Unterthema | topic / subtopic | thème / sous-thème | |
| Im Chat erklären lassen | Explain in chat | Expliquer dans le chat | |
| Präsentation | presentation | présentation | |
| Folie(n) | slide(s) | diapositive(s) | wie PowerPoint |
| Titelfolie | title slide | diapositive de titre | |
| Stichpunkt(e) | bullet point(s) | puce(s) | |
| Sprechernotizen | speaker notes | notes du présentateur | wie PowerPoint |
| Quiz | quiz | quiz | Mehrzahl unverändert |
| Frage / Antwort | question / answer | question / réponse | |
| Fragenpool | question pool | banque de questions | |
| Einfachauswahl / Mehrfachauswahl | single choice / multiple choice | choix unique / choix multiple | |
| Wahr / Falsch | True / False | Vrai / Faux | Fragetyp |
| Richtig / Falsch | Correct / Incorrect | Correct / Incorrect | Auswertung |
| Lernmodus / Prüfungsmodus | practice mode / exam mode | mode entraînement / mode examen | |
| Falsche wiederholen | Retry incorrect | Revoir les erreurs | |
| Ergebnis / Verlauf | result / history | résultat / historique | |

### Datentabelle und Bericht

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Datentabelle | data table | tableau de données | Reiter „Tableau de données“ |
| Zeile / Spalte | row / column | ligne / colonne | |
| Zelle | cell | cellule | |
| Kopfzeile | header row | ligne d’en-tête | |
| Sortieren / Filter | sort / filter | trier / filtre | |
| Weitere Zeilen ergänzen | Add more rows | Ajouter des lignes | |
| Vorlage | template | modèle | |
| Zeitleiste | timeline | chronologie | Vorlage |
| Bericht(e) | report(s) | rapport(s) | |
| Studio-Inhalte einbetten | Embed studio content | Intégrer le contenu du studio | |
| Zusammenfassung | summary | résumé | |
| Begriffe / Glossar | terms / glossary | termes / glossaire | |
| Merksatz | key takeaway | À retenir | |
| Selbsttest | self-test | auto-évaluation | |
| Eigene Vorgabe | Custom instructions | Instructions personnalisées | Vorlage |
| Ihre Vorgabe | Your instructions | Vos instructions | Eingabefeld |
| Quelle (Spalte) | source | Source | gespeicherter Spaltenname bleibt „Quelle“ |
| Grundlage: … | Based on: … | Basé sur : … | Kopfzeile der Reiter |
| Lernübersicht | Study guide | Guide d’étude | Berichtsvorlage (nicht „fiche“, Verwechslung) |
| Zusammenfassung / Briefing | Summary / briefing | Résumé / note de synthèse | Berichtsvorlage |
| Eingebettet | Embedded | Intégré | |
| Wiederholung (doppelte Zeile) | duplicate | doublon | |

### Audio und Video

| Deutsch | Englisch | Französisch | Hinweis / Anzeige gespeicherter Werte |
|---|---|---|---|
| Audio-Zusammenfassung | audio summary | résumé audio | |
| Sprachausgabe | Text-to-speech | Synthèse vocale | Einstellungsabschnitt und Karte |
| Systemstimme | system voice | voix système | |
| Offline-Stimme | offline voice | voix hors connexion | „💻 Voix hors connexion (Piper)“ |
| Stimme / Stimmen | voice / voices | voix / voix | |
| Sprecher / Sprecherin | speaker / narrator | intervenant / narratrice | „Sprecherin“ wird als „Narratrice“ angezeigt |
| Moderatorin / Experte | host / expert | animatrice / expert | Anzeige „Animatrice“ / „Expert“ |
| Zusammenfassung / Podcast-Gespräch / Kurz-Briefing | Summary / Podcast conversation / Short briefing | Résumé / Conversation podcast / Point rapide | nur Anzeige, Prompt bleibt deutsch |
| kurz / mittel / lang | short / medium / long | court / moyen / long | |
| Schwerpunkt | focus | thème central | |
| Skript | script | script | |
| Beitrag | episode | épisode | |
| Abschnitt (Skript) | segment | segment | |
| Audiodatei | audio file | fichier audio | |
| Tonspur | audio track | piste audio | |
| Wiedergabe / Abspielen | playback / play | lecture / lire | |
| Tempo | speed | vitesse | |
| Erklärvideo | explainer video | vidéo explicative | |
| Videoübersicht | video overview | aperçu vidéo | |
| Szene(n) | scene(s) | scène(s) | |
| Sprechtext(e) | narration | texte(s) de narration | kurz „narration“ |
| vertont | narrated | sonorisé | |
| zusammensetzen (Audio) | combine | assembler | |
| veraltet | outdated | obsolète | |
| Schätzung / Dauer / Kosten | estimate / duration / cost | estimation / durée / coût | |
| Einführungspreis | introductory price | prix de lancement | |
| Sprachausgabe (Option) | text-to-speech option | option de synthèse vocale | |
| Windows: Einstellungen › Zeit und Sprache › Sprache und Region › Sprachoptionen | Settings › Time & language › Language & region › Language options | Paramètres › Heure et langue › Langue et région › Options linguistiques | Windows 11 fr; bitte prüfen |
| Windows 11: Zeit und Sprache › Spracherkennung › Stimmen verwalten › Stimmen hinzufügen | Time & language › Speech › Manage voices › Add voices | Heure et langue › Voix › Gérer les voix › Ajouter des voix | Seite „Speech“ heißt in Windows 11 fr „Voix“; bitte prüfen |
| „Sprachausgabe“ bzw. „Text-zu-Sprache“ (Windows-Sprachpaket) | “Text-to-speech” | « Synthèse vocale » | Funktion des Sprachpakets |
| Kontingent | quota | quota | Gemini |
| kostenlose Stufe | free tier | niveau gratuit | Gemini |
| Zeitüberschreitung | timeout | délai d’attente dépassé | |
| Audiodatei erzeugen | Generate audio file | Générer le fichier audio | |
| Audio zusammensetzen | Combine audio | Assembler l’audio | |
| Vollbild | full screen | plein écran | |
| pausiert | paused | en pause | |
| Visual-C++-Laufzeit | Visual C++ runtime | runtime Visual C++ | wie Microsoft fr („Redistribuable Visual C++“ im Downloadnamen) |
| Probe | Test | Essai | Knopf der Offline-Stimme |

### Installationsprogramm

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Setup / Assistent | setup / wizard | installation / assistant | „StudyScope Setup“ bleibt als Name |
| Installationsordner / Zielordner | installation folder / destination folder | dossier d’installation / dossier de destination | |
| Standardordner | default folder | dossier par défaut | |
| Verknüpfung im Startmenü / auf dem Desktop | Start menu shortcut / Desktop shortcut | raccourci dans le menu Démarrer / sur le Bureau | wie Windows fr |
| Eintrag im Anwendungsmenü | application menu entry | entrée dans le menu des applications | Linux |
| Benutzerdaten | user data | données utilisateur | Profile und Einstellungen |
| Neuinstallation / Update | new installation / update | nouvelle installation / mise à jour | |
| Installieren / Aktualisieren / Deinstallieren | Install / Update / Uninstall | Installer / Mettre à jour / Désinstaller | Knöpfe |
| Fertig stellen | Finish | Terminer | letzter Schritt |
| Fertig (Schritt) | Done | Terminé | Schrittanzeige |
| StudyScope deinstallieren | Uninstall StudyScope | Désinstaller StudyScope | |
| Endgültig löschen | Delete permanently | Supprimer définitivement | |
| Einstellungen → Apps → Installierte Apps | Settings → Apps → Installed apps | Paramètres → Applications → Applications installées | Windows 11 fr; bitte prüfen |
| Entwickler-Build | developer build | version de développement | |
| „… %“ (mit Leerzeichen) | „…%“ (ohne) | „… %“ mit U+202F | Fortschritt `Progress_Percent`, französische Regel |

### Exporte

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Inhalt (Inhaltsverzeichnis) | Contents | Sommaire | Bericht HTML |
| F: / A: | Q: / A: | Q : / R : | U+202F vor dem Doppelpunkt |
| Lösung / Lösungen | Solution / Solutions | Solution / Solutions | |
| Prüfen | Check | Vérifier | Knopf im Selbsttest |
| Richtig! / Leider falsch. | Correct! / Incorrect. | Correct ! / Incorrect. | |
| (mehrere Antworten richtig) | (more than one answer is correct) | (plusieurs réponses correctes) | |
| Alle aufklappen / zuklappen | Expand all / Collapse all | Tout développer / Tout réduire | |
| Alle umdrehen | Flip all | Tout retourner | |
| Erstellt mit StudyScope | Created with StudyScope | Créé avec StudyScope | Fußzeile |
| erstellt am … | created … | créé le … | Datum im Format der Exportsprache |
| Quellen: … | Sources: … | Sources : … | |
| vertont mit … | narrated with … | sonorisé avec … | |
| mit Ton / ohne Ton | with sound / without sound | avec son / sans son | |
| Sprechtexte je Folie | Narration per slide | Narration par diapositive | |
| Vorige / Nächste Folie | Previous / Next slide | Diapositive précédente / suivante | |
| Leertaste / Pos1 / Ende | Space / Home / End | Espace / Origine / Fin | |
| Formatvorlage „StudyScope Frage“ | “StudyScope Question” | « StudyScope Question » | Name in Word, Wortstellung französisch |
| Formen „Titel“, „Fußzeile“, „Foliennummer“ | “Title”, “Footer”, “Slide number” | « Titre », « Pied de page », « Numéro de diapositive » | wie PowerPoint fr |

### Websuche

| Deutsch | Englisch | Französisch | Hinweis |
|---|---|---|---|
| Websuche | web search | recherche web | Abschnitt „🌐 Recherche web“ |
| Suchdienst | search provider | service de recherche | |
| Kein Suchdienst | No search provider | Aucun service de recherche | |
| Auch im Internet suchen | Also search the web | Rechercher aussi sur le web | Häkchen in der Seitenleiste |
| Treffer (der Suche) | result(s) | résultat(s) | „Résultats par question“ |
| Web-Quelle | web source | source web | |
| Suchanfrage | search query | requête de recherche | |
| Instanz (SearXNG) | instance | instance | |
| Metasuchmaschine | metasearch engine | métamoteur de recherche | |
| Kontingent / Monatskontingent | quota / monthly quota | quota / quota mensuel | |
| Ausgabengrenze (Pay-as-you-go) | pay-as-you-go spending limit | plafond de dépenses (paiement à l’usage) | |
| Credit | credit | crédit | Abrechnungseinheit von Tavily |
| Schlüssel holen | Get a key | Obtenir une clé | „Obtenir une clé auprès de Tavily“ |
| Suchindizes Dritter | third-party search indexes | index de recherche tiers | |
| Websuche einschalten? / Verstanden, einschalten | Turn on web search? / Understood, turn on | Activer la recherche web ? / Compris, activer | |
| Web an | Web on | Web activé | Statusleiste |
| Unterlagen: / Web: | Materials: / Web: | Supports : / Web : | Quellenliste unter der Antwort |
| Keine Web-Treffer | No web results | Aucun résultat web | |
| Websuche nicht verfügbar | Web search unavailable | Recherche web indisponible | |
| Quellen: | Sources: | Sources : | Chat-Protokoll |
| Zugang (prüfen) | access (check) | accès (vérifier) | „Vérification de l’accès à Tavily…“ |
| Trotzdem speichern | Save anyway | Enregistrer quand même | |
| Nicht gespeichert: … | Not saved: … | Non enregistré : … | |
| gespeichert, aber nicht geprüft | saved, but not checked | enregistré, mais non vérifié | |
| Tavily-Konto öffnen | Open Tavily account | Ouvrir le compte Tavily | |
| Diesen Monat verbraucht laut Tavily: 3 von 1.000 Credits | Used this month according to Tavily: 3 of 1,000 credits | Utilisés ce mois-ci selon Tavily : 3 crédits sur 1 000 | Zahlen über die Kultur, Plural über ICU |
| Einstellungen der Websuche | Web search settings | Paramètres de la recherche web | |
| ⚙ Einstellungen öffnen | ⚙ Open settings | ⚙ Ouvrir les paramètres | |
| Im Internet suchen nach | Search the web for | Rechercher sur le web | Suchfeld der Datentabelle |
| Suchtext | search text | texte de recherche | |
| Beim Ergänzen auch im Internet suchen | Also search the web when adding rows | Rechercher aussi sur le web lors de l’ajout | |
| Web: Titel | Web: title | Web: titre | „Web:“ in allen Sprachen gleich, ohne Leerzeichen |
| Quellen aus dem Internet | Sources from the web | Sources issues du web | Abschnitt im Bericht |
| [W1] | [W1] | [W1] | unverändert |
| abgerufen am … | retrieved on … | consulté le … | |
| Websuche nach „…“ | Web search for “…” | Recherche web : « … » | |
| … Quellen aus dem Internet zitiert | … web sources cited | … sources web citées | |
| … stützt sich auf das Internet | … is based on the web | … s’appuie sur le web | |
