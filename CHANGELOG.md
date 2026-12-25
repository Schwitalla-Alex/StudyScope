# Änderungen

Hier steht, was sich in den einzelnen Versionen von StudyScope geändert hat. Die Installationsdateien gibt es unter [Releases](https://github.com/Schwitalla-Alex/StudyScope/releases).

<!-- Der Abschnitt einer Version beginnt mit „## [x.y.z]“ und reicht bis zum nächsten „## [“.
     Der Release-Workflow übernimmt genau diesen Abschnitt als Text des GitHub-Releases. -->

## [Unveröffentlicht]

## [1.22.1] – 2026-12-25

Diese Version berichtigt die Quellenangaben zweier Offline-Stimmen.

*English summary:* **Corrected source credits for two offline voices.** The links for the Arabic and Norwegian voices pointed to pages that no longer exist, and the Norwegian voice “Talesyntese” now names the right dataset (NST text-to-speech dataset instead of NB Tale). The voices themselves are unchanged; you do not need to download them again.

### Behoben
- **Herkunft der Offline-Stimmen:** Die Quellenangaben der arabischen und der norwegischen Stimme führten zu Seiten, die es nicht mehr gibt. Bei der norwegischen Stimme „Talesyntese“ steht jetzt auch der richtige Datensatz (NST text-to-speech dataset statt NB Tale).

## [1.22.0] – 2026-12-25

StudyScope zeigt jetzt, was von früher gelöschten Profilen noch auf der Festplatte liegt, und räumt auf Wunsch auf.

*English summary:* **Clean up leftovers from former profiles:** Older versions left the results on your hard drive when you deleted a profile. “☰ › Settings › Clean up” now lists them with their size and date. You can delete them (always with a confirmation) or restore them as a profile; StudyScope never deletes anything on its own. If you create a profile with a former name, StudyScope asks whether to keep or delete the old results. **Changes:** The repository contains the full Apache 2.0 license text, all program files carry the same product details, and some Chinese and Arabic terms are now used consistently.

### Neu
- **Reste früherer Profile aufräumen:** Ältere Versionen ließen beim Löschen eines Profils die Ergebnisse auf der Festplatte liegen. „☰ › Einstellungen › Aufräumen“ zeigt, was davon noch da ist – mit Bereichen, Größe und Datum. Sie können die Ergebnisse löschen (einzeln oder alle, immer mit Rückfrage) oder als Profil wiederherstellen. StudyScope löscht nichts von selbst.
- **Neues Profil mit einem früheren Namen:** Gibt es dazu noch alte Ergebnisse, fragt StudyScope, ob Sie sie übernehmen oder löschen möchten. Bisher tauchten sie ungefragt im neuen Profil auf.

### Geändert
- **Lizenz:** Die Datei `LICENSE` enthält jetzt den vollständigen Text der Apache-2.0-Lizenz; die Übersicht fremder Bestandteile nennt auch die mitgelieferten Pakete.
- **Produktangaben:** Alle Programmdateien von StudyScope nennen unter „Eigenschaften › Details“ einheitlich Produktname, Hersteller und Version.
- **Chinesisch:** Der Knopf „Aus Mindmap“ der Präsentation heißt jetzt „从思维导图生成“, das Suchfeld der Websuche bei Datentabelle und Bericht „网络搜索内容“.
- **Arabisch:** „Vortragen“ heißt überall «تقديم» und „Themen“ überall «موضوعات».

## [1.21.0] – 2026-12-25

Die Bedienungsanleitung gibt es jetzt in allen 25 Sprachen.

*English summary:* **User guide in Arabic, Simplified Chinese and Japanese**, each with its own screenshots – in the app (“☰ › Help › User guide” or F1) and as PDFs attached to this release. The guide is now available in all 25 languages. The Arabic guide reads from right to left and shows the mirrored interface. **Changes:** In Greek, the button that saves the chat history is now called “Εξαγωγή συνομιλίας” (export conversation). Searching the guide finds Arabic words even when they are typed with vowel marks.

### Neu
- **Bedienungsanleitung auf Arabisch, Chinesisch (vereinfacht) und Japanisch:** mit eigenen Bildern je Sprache, in der App und als PDF. Damit gibt es die Anleitung in allen 25 Sprachen. Die arabische Anleitung läuft von rechts nach links und zeigt die gespiegelte Oberfläche; chinesische und japanische Texte erscheinen in der Schrift ihrer Sprache.

### Geändert
- **Griechisch:** Der Knopf zum Speichern des Chatverlaufs heißt jetzt „Εξαγωγή συνομιλίας“ (Gespräch exportieren) statt „Εξαγωγή αρχείου“ (Datei exportieren).
- **Suche in der Anleitung:** Arabische Wörter werden auch gefunden, wenn sie mit Vokalzeichen oder in anderer Schreibweise eingegeben werden.

## [1.20.0] – 2026-12-25

Die Bedienungsanleitung gibt es jetzt in 22 Sprachen.

*English summary:* **User guide in seven more languages:** Romanian, Greek, Bulgarian, Croatian, Slovenian, Ukrainian and Russian, each with its own screenshots – in the app (“☰ › Help › User guide” or F1) and as PDFs attached to this release. That makes 22 languages; Arabic, Chinese and Japanese still show the English text with button and menu names from your own interface. **Changes:** The box above the document list is now called “Filter documents…” (or the equivalent) in every language, because it filters the list by file name and does not search the contents. In the Slovenian installer, the title is shorter so that all five steps fit in the header.

### Neu
- **Bedienungsanleitung in sieben weiteren Sprachen:** Rumänisch, Griechisch, Bulgarisch, Kroatisch, Slowenisch, Ukrainisch und Russisch – mit eigenen Bildern je Sprache, in der App und als PDF. Damit sind es jetzt 22 Sprachen; auf Arabisch, Chinesisch und Japanisch erscheint weiter der englische Text.

### Geändert
- **Feld über der Dokumentliste:** Es heißt jetzt in allen Sprachen sinngemäß „Dokumente filtern…“, weil es die Liste nach dem Dateinamen kürzt und nicht im Inhalt sucht. Die Anleitung erklärt es entsprechend.
- **Slowenisch, Installationsprogramm:** Der Titel ist kürzer, damit alle fünf Schritte in die Kopfzeile passen.

## [1.19.0] – 2026-12-25

Die Bedienungsanleitung gibt es jetzt in 15 Sprachen.

*English summary:* **User guide in seven more languages:** Swedish, Danish, Norwegian, Finnish, Czech, Slovak and Hungarian, each with its own screenshots – in the app (“☰ › Help › User guide” or F1) and as PDFs attached to this release. That makes 15 languages; all others still show the English text with button and menu names from your own interface. **Fixes:** In Italian, the search box of the document list is now called “Filtra i documenti…”, because it filters the list by file name. The PDFs no longer show a thin line at the bottom of some pages.

### Neu
- **Bedienungsanleitung in sieben weiteren Sprachen:** Schwedisch, Dänisch, Norwegisch, Finnisch, Tschechisch, Slowakisch und Ungarisch – mit eigenen Bildern je Sprache, in der App und als PDF. Damit sind es jetzt 15 Sprachen; in den übrigen erscheint weiter der englische Text.

### Behoben
- **Italienisch: Suchfeld der Dokumentliste:** Es heißt jetzt „Filtra i documenti…“, weil es die Liste nach dem Dateinamen filtert und nicht im Inhalt sucht. Die Anleitung erklärt es entsprechend.
- **Bedienungsanleitung als PDF:** Am Fuß einzelner Seiten steht kein feiner Strich mehr.

## [1.18.0] – 2026-12-25

Die Bedienungsanleitung gibt es jetzt in acht Sprachen.

*English summary:* **User guide in six more languages:** French, Spanish, Italian, Portuguese, Dutch and Polish, each with its own screenshots – in the app (“☰ › Help › User guide” or F1) and as PDFs attached to this release. All other languages still show the English text with button and menu names from your own interface. **Fixes:** The guide now names the right template when you create a data table, and the notes on sidebar width and confidential material are more precise. In Spanish, hints about web search now use the actual name of the checkbox (“Incluir internet”).

### Neu
- **Bedienungsanleitung in sechs weiteren Sprachen:** Französisch, Spanisch, Italienisch, Portugiesisch, Niederländisch und Polnisch – mit eigenen Bildern je Sprache, in der App und als PDF. Zusammen mit Deutsch und Englisch sind es jetzt acht Sprachen; in den übrigen erscheint weiter der englische Text.

### Behoben
- **Kleine Korrekturen in der Bedienungsanleitung:** Beim Anlegen einer Datentabelle ist jetzt die richtige Vorlage genannt; die Hinweise zur Breite der Seitenleiste und zu vertraulichen Unterlagen sind genauer.
- **Spanisch: Name des Häkchens für die Websuche:** Die Hinweise zur Websuche nennen das Häkchen jetzt so, wie es in der Seitenleiste steht („Incluir internet“).

## [1.17.0] – 2026-12-25

StudyScope hat jetzt eine Bedienungsanleitung – in der App und als PDF.

*English summary:* **User guide:** “☰ › Help › User guide” or F1 opens a guide with 20 illustrated chapters, a table of contents and search, without internet access. F1 jumps straight to the chapter for the active tab. It is available in German and English; all other languages show the English text for now, with button and menu names from your own interface. Both versions are attached to this release as PDFs. **Confirmation before deleting:** Profiles, flashcards, mind maps, presentations, the chat history and the questions of a quiz topic are only deleted after you confirm. **Deleting a profile now removes all its data** from the disk; previously its results reappeared in a new profile with the same name. **Linux requirement corrected:** StudyScope needs at least Ubuntu 24.04, Debian 13 or Fedora 39 (glibc 2.38).

### Neu
- **Bedienungsanleitung in der App:** „☰ › Hilfe › Bedienungsanleitung“ oder F1 – F1 öffnet gleich das Kapitel zum aktiven Reiter. Mit Inhaltsverzeichnis und Suche, ohne Internet. 20 Kapitel mit Bildern, von der Installation bis zur Problemlösung. Deutsch und Englisch; in den übrigen Sprachen erscheint vorerst der englische Text, Knöpfe und Menüs heißen darin wie in der eigenen Oberfläche. Zum Ausdrucken liegt sie jedem Release als PDF bei (Deutsch und Englisch).

### Geändert
- **Rückfrage vor dem Löschen:** Profil, Karteikarten, Mindmap, Präsentation, Chatverlauf und die Fragen eines Quiz-Themas werden erst nach einer Bestätigung gelöscht. Der Dialog sagt, was verloren geht und was erhalten bleibt.

### Behoben
- **Profil löschen entfernt alle Daten:** Bisher blieben Karteikarten, Mindmap, Präsentation, Quiz, Tabellen, Berichte, Audio und Video eines gelöschten Profils auf der Festplatte und erschienen in einem neuen Profil gleichen Namens wieder. Jetzt werden sie mitgelöscht, laufende Aufträge des Profils werden vorher beendet. Lässt sich eine Datei nicht löschen, zeigt StudyScope, wo sie liegt.
- **Angabe zur Linux-Mindestversion korrigiert:** StudyScope braucht mindestens Ubuntu 24.04, Debian 13 oder Fedora 39 (glibc 2.38). Ubuntu 22.04 und Debian 12 reichen nur für das Programm der Offline-Stimme, nicht für StudyScope selbst. An der Software hat sich dadurch nichts geändert.

## [1.16.2] – 2026-12-04

Arabische Texte zeigen lateinische Namen jetzt in der richtigen Reihenfolge – auch die neue Spendenkachel.

*English summary:* **Arabic: Latin names in the right order:** When an Arabic text contains several Latin names separated only by a slash, comma, dash or brackets, each name is now isolated on its own. The donation tile “بطاقة / Google Pay / Apple Pay”, for example, now displays correctly even when it wraps (previously “Google Pay / / بطاقة”). 18 texts were affected, including the donation dialog, export settings, video export, offline voice and web search.

### Behoben
- **Arabisch: lateinische Namen in richtiger Reihenfolge:** Stehen in einem arabischen Text mehrere lateinische Namen, die nur durch Schrägstrich, Komma, Gedankenstrich oder Klammern getrennt sind, werden sie jetzt einzeln isoliert. So erscheint z. B. die Spendenkachel „بطاقة / Google Pay / Apple Pay“ auch mit Zeilenumbruch richtig (vorher „Google Pay / / بطاقة“). Betroffen waren 18 Texte, u. a. Spendendialog, Export-Einstellungen, Video-Export, Offline-Stimme und Websuche.

## [1.16.1] – 2026-12-04

Spenden geht jetzt auch mit Karte, Google Pay oder Apple Pay.

*English summary:* **Donate by card, Google Pay or Apple Pay:** In “☰ › Help › Support StudyScope”, the tile “Card / Google Pay / Apple Pay” is now available; it opens Stripe’s payment page in the browser. StudyScope itself does not process any payment details.

### Neu
- **Spenden mit Karte, Google Pay oder Apple Pay:** Im Dialog „☰ › Hilfe › StudyScope unterstützen“ ist die Kachel „Karte / Google Pay / Apple Pay“ jetzt freigeschaltet; sie öffnet die Zahlungsseite von Stripe im Browser. StudyScope verarbeitet selbst keine Zahlungsdaten.

## [1.16.0] – 2026-12-04

Spenden geht jetzt auch über Ko-fi – einmalig oder monatlich.

*English summary:* **Donate via Ko-fi:** In “☰ › Help › Support StudyScope”, Ko-fi (“One-time or monthly”) is now the second tile next to PayPal; the tiles are arranged in two columns, with the bank transfer in the second row. PayPal stays preselected. A shared tile “Card / Google Pay / Apple Pay” is prepared and appears as soon as its payment link is added. All texts are available in all 25 languages.

### Neu
- **Spenden über Ko-fi:** Im Dialog „☰ › Hilfe › StudyScope unterstützen“ steht Ko-fi („Einmalig oder monatlich“) als zweite Kachel neben PayPal; die Kacheln stehen jetzt in einem Raster mit zwei Spalten, die Überweisung in der zweiten Zeile. PayPal bleibt vorausgewählt. Vorbereitet ist eine gemeinsame Kachel „Karte / Google Pay / Apple Pay“, die erscheint, sobald der Zahlungslink eingetragen ist. Texte in allen 25 Sprachen.

## [1.15.0] – 2026-12-02

KI-Antworten aus dem Chat lassen sich als Dokument übernehmen – gekennzeichnet als KI-generiert und erst nach dem Anhaken genutzt.

*English summary:* **Save a chat answer as a document:** Below every AI answer in the chat, “📄 Save as document” saves the answer as a text file in the profile – with the note “AI-generated – not original material”, the question, date, model and sources (web sources only with title and address). StudyScope suggests a file name from the date and question. The document appears in the document list with 💬 and is not ticked at first; “Select all” leaves AI answers out. Once ticked, the chat and all other areas use it like your own material, and the AI is told that it is an earlier AI answer. An answer that has already been saved is recognised. When removing it, StudyScope asks whether to delete the saved file too; deleting the profile deletes these files. All texts are available in all 25 languages.

### Neu
- **Chat-Antwort als Dokument übernehmen:** Unter jeder KI-Antwort im Chat speichert „📄 Als Dokument übernehmen“ die Antwort als Textdatei im Profil – mit dem Vermerk „KI-generiert – keine Originalunterlage“, Frage, Datum, Modell und Quellen (Web-Quellen nur mit Titel und Adresse). Den Dateinamen schlägt StudyScope aus Datum und Frage vor. Das Dokument erscheint in der Dokumentliste mit 💬 und ist zunächst nicht angehakt; „Alle an“ lässt KI-Antworten aus. Angehakt nutzen Chat und alle anderen Bereiche es wie eine Unterlage, die KI erfährt dabei, dass es sich um eine frühere KI-Antwort handelt. Eine schon übernommene Antwort wird erkannt. Beim Entfernen fragt StudyScope, ob die gespeicherte Datei mitgelöscht wird; beim Löschen des Profils werden die Dateien mitgelöscht. Texte in allen 25 Sprachen.

## [1.14.0] – 2026-12-02

Der Spendendialog bietet jetzt mehrere Spendenwege zur Auswahl – PayPal (auch mit Karte) und Überweisung.

*English summary:* **Donation dialog with payment choice:** “☰ › Help › Support StudyScope” now shows the ways to donate as tiles with a selection and “Continue”: PayPal (also by card, without a PayPal account) opens the donation page in your browser as before, “Bank transfer” shows account holder, IBAN and reference (“Spende StudyScope”) with a copy button for each. StudyScope does not process any payment data. The tiles work with the arrow keys (mirrored in Arabic), and all texts are available in all 25 languages.

### Neu
- **Spendendialog mit Zahlungsauswahl:** „☰ › Hilfe › StudyScope unterstützen“ zeigt die Spendenwege als Kacheln mit Auswahl und „Weiter“: PayPal (auch mit Karte, ohne PayPal-Konto) öffnet wie bisher die Spendenseite im Browser, „Überweisung“ zeigt Kontoinhaber, IBAN und Verwendungszweck („Spende StudyScope“) mit je einem Kopieren-Knopf. StudyScope verarbeitet keine Zahlungsdaten. Bedienbar mit Pfeiltasten (bei Arabisch gespiegelt), Texte in allen 25 Sprachen.

## [1.13.0] – 2026-12-02

Im Podcast sprechen Moderatorin und Experte jetzt mit zwei verschiedenen Offline-Stimmen – in zwölf Sprachen, je Rolle wählbar.

*English summary:* **Podcast with two offline voices:** In the podcast format, host and expert now speak with two different offline voices. A second voice – where possible of the other gender – is available for German, English, French, Spanish, Dutch (Flemish voice), Polish, Swedish, Norwegian, Czech, Hungarian, Ukrainian and Russian; it is downloaded like the first one under Settings › Text-to-speech. Both voices sound equally loud. In the “Audio” tab you can choose the voice for each role (default “Automatic”, saved per language); if the second voice is missing, a hint names it and leads straight to the download. Summary, briefing and video keep the main voice. This applies to the audio file and to reading aloud directly. In the settings, second voices are marked “Second voice for the podcast”, voices sharing one package (Ukrainian: Tetiana and Mykyta) say so, and “Test” now speaks with exactly the voice of its row.

### Neu
- **Podcast mit zwei Offline-Stimmen:** Im Podcast sprechen Moderatorin und Experte jetzt mit zwei verschiedenen Offline-Stimmen – für Deutsch, Englisch, Französisch, Spanisch, Niederländisch (flämische Stimme), Polnisch, Schwedisch, Norwegisch, Tschechisch, Ungarisch, Ukrainisch und Russisch gibt es eine zweite Stimme, möglichst mit anderem Geschlecht. Sie wird wie die erste in Einstellungen › Sprachausgabe heruntergeladen. Ist sie da, moderiert die weibliche und antwortet die männliche Stimme (Russisch: Dmitri und Denis); beide klingen gleich laut. Zusammenfassung, Briefing und Video bleiben bei der bisherigen Stimme; ohne zweite Stimme sprechen beide Rollen wie bisher mit einer. Gilt für die Audiodatei und für das direkte Vorlesen.
- **Stimme je Rolle wählen:** Im Reiter „Audio“ lässt sich beim Podcast für Moderatorin und Experte je eine der heruntergeladenen Offline-Stimmen wählen („Automatisch“ ist voreingestellt, die Wahl gilt je Sprache). Fehlt die zweite Stimme noch, nennt ein Hinweis Name, Geschlecht und Größe und führt direkt zum Herunterladen; Sprachen mit nur einer Offline-Stimme sagen das ausdrücklich.
- **Einstellungen › Sprachausgabe:** Zweite Stimmen sind als „Zweite Stimme für den Podcast“ gekennzeichnet, die flämische Stimme trägt den Zusatz „Flämisch“, und Stimmen aus einem gemeinsamen Paket (Ukrainisch: Tetiana und Mykyta) weisen darauf hin, dass Herunterladen und Entfernen für beide gelten. „Probe“ spricht jetzt mit genau der Stimme der Zeile.

### Geändert
- Der Hinweis zur Offline-Stimme im Reiter „Audio“ sagt nicht mehr, dass beim Podcast beide Rollen mit derselben Stimme sprechen.

## [1.12.0] – 2026-12-02

Die Offline-Stimme liest jetzt direkt vor – im Reiter „Audio“ und im Reiter „Video“, ohne vorher eine Audiodatei zu erzeugen.

*English summary:* **Reading aloud with the offline voice, without an audio file:** ▶ in the “Audio” and “Video” tabs now reads directly with the offline voice (Piper). It generates part by part on this computer, so the first sound comes after about a second, and the remaining parts are generated while you listen. In videos, the slides change with the narration, and slides without narration stay for three seconds. A current audio file still plays as before; after edits, ▶ reads the new version. You only need the audio file for exports and reports. If the offline voice program stops unexpectedly, StudyScope restarts it once and continues with the current part. The provider is now called “Offline voice (free, local)”.

### Neu
- **Audio: Vorlesen mit der Offline-Stimme ohne Audiodatei:** ▶ liest einen Beitrag jetzt direkt mit der Offline-Stimme vor – Stück für Stück auf diesem Computer erzeugt, der erste Ton nach etwa einer Sekunde, die übrigen Stücke entstehen während des Zuhörens. Die Audiodatei brauchen Sie nur noch für Export und Bericht. Ist eine Audiodatei vorhanden und aktuell, wird wie bisher sie abgespielt; wurde das Skript danach bearbeitet, liest ▶ die neue Fassung vor. Hervorhebung, ⏮/⏭, Pause und Tempo funktionieren wie gewohnt. Stürzt das Programm der Offline-Stimme ab, startet StudyScope es einmal neu und macht beim aktuellen Stück weiter – sonst erscheint eine klare Meldung.
- **Video: Vorlesen mit der Offline-Stimme ohne Audio:** Auch im Reiter „Video“ liest ▶ die Sprechtexte jetzt direkt mit der Offline-Stimme vor; die Folien wechseln mit dem Gesprochenen, Folien ohne Sprechtext bleiben wie im fertigen Audio drei Sekunden stehen. Ist das Audio aktuell, wird es wie bisher abgespielt; nach Änderungen an Sprechtexten oder Folien liest ▶ die neue Fassung vor. Das Audio brauchen Sie nur noch für den Export (MP4, HTML) und den Bericht.

### Geändert
- Die Offline-Stimme heißt in der Auswahl jetzt „Offline-Stimme (kostenlos, lokal)“ – der Zusatz „Audiodatei“ entfällt, weil sie auch direkt vorliest.

## [1.11.2] – 2026-12-02

Korrekturen zu 1.11.1: Der Speichern-Dialog schlägt wieder einen Dateinamen vor, und unter Linux weist das Installationsskript auf eine fehlende Emoji-Schrift hin.

*English summary:* A bug-fix release for 1.11.1. **Save dialog:** the file name field of the save dialog was empty for every export (Word, PowerPoint, Excel, PDF, HTML, MP4, MP3 …) on Windows and Linux – the suggested name never arrived. It is now filled in, with folder and file type preselected. **Setup:** “Browse …” opened in the user folder if the suggested installation folder did not exist yet; it now starts in the nearest existing parent folder. **Linux:** `install.sh` now checks for an emoji font and shows the command to install one (e.g. `sudo apt install fonts-noto-color-emoji`) – without it, the symbols in tabs, buttons and lists appear as boxes, mainly on minimal and WSL systems.

### Behoben
- **Dateiname beim Speichern:** Der Speichern-Dialog aller Exporte (Word, PowerPoint, Excel, PDF, HTML, MP4, MP3 …) war unter Windows und Linux leer – der vorgeschlagene Name (z. B. „Mindmap_Standard_20261202_0540.md“) kam nicht an. Jetzt steht er im Feld „Dateiname“, Ordner und Dateityp sind vorgewählt.
- **Installationsprogramm, „Durchsuchen …“:** Der Ordnerdialog öffnete im Benutzerordner, wenn der vorgeschlagene Installationsordner noch nicht existierte. Er startet jetzt im nächsten vorhandenen übergeordneten Ordner.

### Geändert
- **Linux: Emoji-Schrift empfohlen:** `install.sh` prüft jetzt, ob eine Schrift mit Emojis vorhanden ist, und nennt sonst den Befehl zum Nachinstallieren (z. B. `sudo apt install fonts-noto-color-emoji`). Ohne sie erscheinen die Symbole in Reitern, Knöpfen und Listen als Kästchen – betrifft vor allem Minimal- und WSL-Systeme.

## [1.11.1] – 2026-12-01

Korrekturen zu 1.11.0: Das ☰-Menü reagiert wieder zuverlässig auf die Maus, die Herkunftsangaben der Offline-Stimmen erscheinen in der eigenen Sprache und Karteikarten werden unter Linux nicht mehr über den Seitenumbruch geteilt.

*English summary:* A bug-fix release for 1.11.0. **Menu ☰:** moving the mouse onto “Settings” or “Help” opened the submenu, and clicking the same entry then closed it again – this happened especially often in Arabic, where the menu opens at the right edge right under the mouse pointer. The submenu now stays open. **Offline voices:** the source and licence notes of the voices under **☰ ➔ Settings ➔ 🔊 Text-to-speech** contained German additions (“Basismodell …”, “Sprecherin …”) in every language; they now appear in the interface language, while datasets, names, licences and addresses stay unchanged. **Printing flashcards on Linux:** a card could be split across a page break; two cards now always share one row that is never split (only a single card taller than a page still breaks).

### Behoben
- **Herkunft der Offline-Stimmen in allen Sprachen:** Unter **☰ ➔ Einstellungen ➔ 🔊 Sprachausgabe** standen Zusätze wie „Basismodell …“, „Sprecherin …“ oder „Hörbuch …“ bei den Lizenzangaben der Stimmen in jeder Sprache auf Deutsch. Sie erscheinen jetzt in der Sprache der Oberfläche; Datensätze, Namen, Lizenzen und Adressen bleiben unverändert.
- **Menü ☰ mit der Maus:** Fuhr man mit der Maus auf „Einstellungen“ oder „Hilfe“, öffnete sich das Untermenü – ein Klick auf denselben Eintrag schloss es dann wieder. Besonders häufig auf Arabisch, weil das Menü dort am rechten Rand direkt unter dem Mauszeiger aufgeht. Jetzt bleibt das Untermenü beim Klick offen.
- **Karteikarten drucken unter Linux:** Eine Karte konnte über den Seitenumbruch laufen und auf zwei Seiten verteilt werden. Jetzt stehen immer zwei Karten in einer Zeile, die nicht geteilt wird.

## [1.11.0] – 2026-12-01

StudyScope spricht jetzt auch Chinesisch (vereinfacht) und Japanisch – mit Suche, Abschnitten, Zeilenumbruch und Schriften, die auf Sprachen ohne Leerzeichen zwischen den Wörtern zugeschnitten sind.

*English summary:* StudyScope is now available in **Chinese (Simplified)** and **Japanese** – 25 languages in total. Choose them under **☰ ➔ Settings ➔ 🎨 Appearance ➔ Language** or let StudyScope follow your system language (systems set to Traditional Chinese start in English; 中文（简体） can be chosen by hand). Text without spaces between words is handled properly: documents are split into sections at sentence ends, the chat search uses character pairs, the result language “Same as documents” recognises Chinese and Japanese by their script, durations and costs are estimated in characters (about 270 per minute), and slides in the MP4 export wrap between characters without putting punctuation at the start of a line. The app, Word, PowerPoint, Excel and MP4 use a font that fits the language (Microsoft YaHei for Chinese, Yu Gothic for Japanese on Windows; on Linux install e.g. `fonts-noto-cjk`). Data tables recognise dates such as 2026年12月1日 or 19世纪. There is **no offline voice** for Chinese and Japanese: no voice with a suitable license exists for Japanese, and the Chinese voice misreads many common characters with several pronunciations – use the system voice or Gemini TTS, the app points this out. Like the other added languages, Chinese and Japanese are **machine-translated** – please report mistakes via **☰ ➔ Help ➔ Report a translation error**.

### Neu
- **Chinesisch (vereinfacht) und Japanisch** als Sprachen 24 und 25: Oberfläche, Installationsprogramm und Exporte, wählbar unter **☰ ➔ Einstellungen ➔ 🎨 Darstellung ➔ Sprache** oder automatisch nach der Systemsprache (Systeme mit traditionellem Chinesisch starten auf Englisch; 中文（简体） lässt sich dort von Hand wählen). Maschinell übersetzt wie die übrigen Sprachen; Korrekturen über **☰ ➔ Hilfe ➔ Übersetzungsfehler melden**.
- **Text ohne Leerzeichen (Chinesisch, Japanisch):** Texte ohne Leerzeichen werden richtig in Abschnitte geteilt, durchsucht (Zeichenpaare) und als Sprache erkannt; Dauer- und Kostenschätzungen rechnen in Zeichen (ca. 270 pro Minute); Folien im MP4-Export brechen zwischen den Zeichen um, ohne Satzzeichen an den Zeilenanfang zu setzen; Word, PowerPoint, die App und MP4 nehmen je Sprache die passende Schrift (Windows Microsoft YaHei bzw. Yu Gothic); Datentabellen erkennen Datumsangaben wie 2026年12月1日 oder 19世纪.
- **Sprachdaten Chinesisch und Japanisch:** Füllwörter für die Suche, bekannte Systemstimmen (z. B. Huihui, Xiaoxiao, Haruka, Nanami), Maßeinheiten für die Sprachausgabe; eigene Spalten der Datentabelle lassen sich auch mit „、“ oder „，“ trennen.

### Geändert
- **Sprachen ohne Offline-Stimme:** Statt einer Liste aller Sprachen mit Offline-Stimme nennt die Sprachausgabe jetzt die Alternativen (Systemstimme oder Gemini TTS).

### Gut zu wissen
- **Keine Offline-Stimme für Chinesisch und Japanisch:** Für Japanisch gibt es keine Stimme mit passender Lizenz. Die chinesische Stimme „chaowen“ liest viele häufige Zeichen mit mehreren Aussprachen falsch (z. B. 地, 得, 长 in 长江, 了 in 了解) und überspringt Ziffern und lateinische Wörter – sie ist deshalb nicht enthalten. Für beide Sprachen gehen Systemstimme und Gemini TTS; die Sprachausgabe weist darauf hin.
- **Zurück auf 1.10.0:** Möglich ohne Datenverlust. 1.10.0 kennt Chinesisch und Japanisch nicht als Oberflächensprache und folgt dann wieder der Systemsprache bzw. Englisch; Ergebnisse bleiben erhalten und lesbar.
- **Linux und Chinesisch/Japanisch:** Dafür braucht das System eine CJK-Schrift, z. B. `fonts-noto-cjk`; `install.sh` weist darauf hin.

### Intern
- **Schutz der echten Daten in Tests und Prüfwerkzeugen:** Außerhalb der App arbeitet StudyScope nur noch in einem Sandbox-Ordner; zeigt er auf die echten Benutzerdaten oder fehlt er, bricht der Zugriff ab. Für Nutzer der App ändert sich nichts.

## [1.10.0] – 2026-12-01

StudyScope spricht jetzt auch Arabisch – die erste Sprache, die von rechts nach links läuft: Oberfläche, Installationsprogramm und Exporte sind gespiegelt, arabische Inhalte stehen auch in anderen Oberflächensprachen richtig, und Videos zeigen arabische Schrift verbunden und in der richtigen Reihenfolge.

*English summary:* StudyScope is now available in **Arabic** (Modern Standard Arabic, Latin digits) – the first **right-to-left** language. The interface, the installer and all exports are mirrored; choose it under **☰ ➔ Settings ➔ 🎨 Appearance ➔ Language** or let StudyScope follow your system language. Results keep the direction of their own language: an Arabic mind map grows from right to left even in an English interface, an English answer stays left-to-right in the Arabic interface. Word, PowerPoint and Excel exports mark Arabic content as right-to-left. The **MP4 export** now uses text shaping (HarfBuzz): Arabic letters are joined and mixed text (Arabic with Latin terms, numbers, brackets) appears in the right order, as in the app. The **offline voice** gets the Arabic voice “ClArTTS” (male, classical reading style, about 63 MB, CC BY 4.0); for correct pronunciation, Arabic audio and video scripts are written fully vocalized. **No program update is needed** for the offline voice. Like the other added languages, Arabic is **machine-translated** and has not been reviewed by native speakers yet – please report mistakes via **☰ ➔ Help ➔ Report a translation error**. On Linux, Arabic text needs a font with Arabic letters, e.g. `fonts-noto-core`.

### Neu
- **Schreibrichtung rechts nach links vorbereitet (für Arabisch):** Folien, Mindmap, Karteikarten, Quiz, Datentabellen, Audio- und Video-Skripte richten sich nach der Sprache ihres Inhalts – ein arabisches Ergebnis steht auch in deutscher Oberfläche von rechts nach links, eine englische Antwort in arabischer Oberfläche von links nach rechts. Die Mindmap wächst dann von rechts nach links, Blätter-Pfeiltasten und Knöpfe sind gespiegelt; Abspielsteuerung und Zeitleiste bleiben wie bei üblichen Playern links nach rechts. Exporte nach Word, PowerPoint und Excel kennzeichnen arabische Inhalte als rechts nach links (Absätze, Tabellen, Folien, Tabellenblatt).
- **Aufzählungen von Dateinamen und Themen** bleiben in gemischter Schrift lesbar (jeder Eintrag für sich, Trennzeichen der Sprache).
- **Arabisch als 23. Sprache:** Oberfläche, Installationsprogramm und Exporte auf Arabisch (Hocharabisch, lateinische Ziffern), wählbar unter **☰ ➔ Einstellungen ➔ 🎨 Darstellung ➔ Sprache** oder automatisch nach der Systemsprache. Maschinell übersetzt wie die übrigen Sprachen; Korrekturen über **☰ ➔ Hilfe ➔ Übersetzungsfehler melden**.
- **Offline-Stimme Arabisch „ClArTTS“** (männlich, klassischer Vortragsstil, ca. 63 MB, CC BY 4.0). Damit sie richtig ausspricht, schreibt die KI arabische Audio- und Video-Skripte vollständig vokalisiert. Kein Programm-Update nötig.
- **Sprachdaten Arabisch:** Füllwörter für die Suche im Chat und „Wie die Dokumente“, bekannte Systemstimmen (z. B. Hoda, Naayf), Abkürzungen für die Sprachausgabe, Zeitangaben für Datentabellen. Die Suche ignoriert Vokalzeichen und unterschiedliche Alef-Schreibweisen.
- **MP4-Export mit Text-Shaping:** Folienbilder werden jetzt mit HarfBuzz gesetzt – arabische Buchstaben erscheinen verbunden und in der richtigen Reihenfolge, gemischter Text (Arabisch mit lateinischen Begriffen, Zahlen, Klammern) steht wie in der App. Folien in rechts-nach-links-Sprachen sind im Video gespiegelt (Text rechts, Aufzählungspunkt und Akzentbalken rechts, Foliennummer links). Die Installationspakete wachsen dadurch (zusammen mit Arabisch) um etwa 1,3 MB (Windows) bzw. 1,5 MB (Linux).

### Gut zu wissen
- **Linux und Arabisch:** Für arabische Texte braucht das System eine passende Schrift, z. B. `fonts-noto-core`; `install.sh` weist darauf hin, wenn keine gefunden wird.
- **Arabische Offline-Stimme:** ClArTTS liest im klassischen Vortragsstil und braucht Text mit Vokalzeichen. Neue Audio- und Video-Skripte schreibt die KI deshalb vokalisiert; selbst eingegebener oder älterer Text ohne Vokalzeichen kann ungenau ausgesprochen werden – dann die Systemstimme oder Gemini TTS nutzen.
- **Zurück auf 1.9.0:** Möglich ohne Datenverlust. 1.9.0 kennt Arabisch nicht: Die Oberfläche folgt dann wieder der Systemsprache bzw. Englisch, arabische Ergebnisse bleiben erhalten und lesbar, eine installierte arabische Offline-Stimme bleibt im Ordner, wird aber nicht angeboten.

### Behoben
- **Karteikarten als Markdown:** Die Überschrift nennt das Standardprofil jetzt in der Sprache der Oberfläche („Default“ statt „Standard“).

## [1.9.0] – 2026-12-01

StudyScope spricht jetzt 22 Sprachen: Zu den acht bisherigen kommen Schwedisch, Dänisch, Norwegisch, Finnisch, Tschechisch, Slowakisch, Ungarisch, Rumänisch, Griechisch, Bulgarisch, Kroatisch, Slowenisch, Ukrainisch und Russisch hinzu – in der Oberfläche, im Installationsprogramm, in den Exporten und für zwölf davon mit eigener Offline-Stimme.

*English summary:* StudyScope is now available in **22 languages**: the interface, the installer and all exports are now also available in **Swedish, Danish, Norwegian (Bokmål), Finnish, Czech, Slovak, Hungarian, Romanian, Greek, Bulgarian, Croatian, Slovenian, Ukrainian and Russian**. StudyScope follows your system language, or you choose one under **☰ ➔ Settings ➔ 🎨 Appearance ➔ Language**. Like the languages added in 1.8.0, they are **machine-translated** (AI with a glossary per language and a visual check of every view at 100 % and 150 % zoom) and have not been reviewed by native speakers yet – please report mistakes via **☰ ➔ Help ➔ Report a translation error**. The **offline voice** (Piper) gets a voice for twelve of them: Swedish “NST”, Norwegian “Talesyntese”, Finnish “Harri”, Czech “Jirka”, Slovak “Lili”, Hungarian “Anna”, Romanian “Mihai”, Greek “Rapunzelina”, Bulgarian “Dimitar”, Slovenian “Artur”, Ukrainian “Tetiana” and Russian “Dmitri” (about 63 MB each, Ukrainian 77 MB; five of them CC BY 4.0 with attribution, see `THIRD-PARTY-NOTICES.md`). **No program update is needed** this time – the package from 1.8.0 already contains the language data. There is no voice with a suitable license for Danish and Croatian; use the system voice or Gemini TTS there. The chat search, the “Same as documents” result language, voice selection, spoken abbreviations and date sorting in data tables know the new languages as well.

### Neu
- **14 weitere Sprachen der Oberfläche:** Schwedisch, Dänisch, Norwegisch (Bokmål), Finnisch, Tschechisch, Slowakisch, Ungarisch, Rumänisch, Griechisch, Bulgarisch, Kroatisch, Slowenisch, Ukrainisch und Russisch – wählbar unter **☰ ➔ Einstellungen ➔ 🎨 Darstellung ➔ Sprache** oder automatisch nach der Systemsprache, auch im Installationsprogramm und in den Exporten. Wie in Welle 1 maschinell übersetzt (KI mit Glossar je Sprache, Sichtprüfung aller Ansichten bei 100 % und 150 %); Korrekturen über **☰ ➔ Hilfe ➔ Übersetzungsfehler melden**.
- **Offline-Stimme für 12 der neuen Sprachen:** Schwedisch „NST“, Norwegisch „Talesyntese“, Finnisch „Harri“, Tschechisch „Jirka“, Slowakisch „Lili“, Ungarisch „Anna“, Rumänisch „Mihai“, Griechisch „Rapunzelina“, Bulgarisch „Dimitar“, Slowenisch „Artur“, Ukrainisch „Tetiana“ und Russisch „Dmitri“ (je ca. 63 MB, Ukrainisch 77 MB). Das Programmpaket der Offline-Stimme bleibt unverändert – kein Programm-Update nötig. Für Dänisch und Kroatisch gibt es keine Stimme mit passender Lizenz.
- **Sprachdaten für die neuen Sprachen:** Füllwörter für die Suche im Chat und für „Wie die Dokumente“, bekannte Systemstimmen, Abkürzungen für die Sprachausgabe und Zeitangaben für das Sortieren in Datentabellen.

### Gut zu wissen
- **Lizenzen der neuen Stimmen:** NST, Talesyntese, Harri, Mihai, Rapunzelina, Dimitar und Tetiana sind CC0; Jirka, Lili, Anna, Artur und Dmitri stehen unter CC BY 4.0 (Namensnennung in `THIRD-PARTY-NOTICES.md` und in den Einstellungen bei jeder Stimme).

### Behoben
- **Englischer Stimmen-Hinweis:** „a Italian voice“ heißt jetzt „an Italian voice“.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten; an gespeicherten Daten ändert sich nichts. Unter Windows einfach das neue Setup über die bestehende Installation ausführen, unter Linux das neue Paket wie gewohnt installieren. Die Offline-Stimme braucht kein Programm-Update.
- **Zurück auf 1.8.0:** möglich, ohne Datenverlust. War eine der neuen Sprachen gewählt, erscheint 1.8.0 in der Systemsprache bzw. auf Englisch; die Einstellung bleibt gespeichert und gilt nach einem erneuten Update wieder. Eine neue Ergebnissprache kennt 1.8.0 nicht – die Auswahl unter „Sprache der KI-Ergebnisse“ erscheint dann leer, neue Ergebnisse entstehen in der Sprache der Oberfläche. Heruntergeladene Stimmen der neuen Sprachen bleiben im Ordner der Offline-Stimme liegen, 1.8.0 bietet sie nur nicht an.

## [1.8.0] – 2026-12-01

StudyScope spricht jetzt acht Sprachen: Zu Deutsch und Englisch kommen Französisch, Spanisch, Italienisch, Portugiesisch, Niederländisch und Polnisch hinzu – in der Oberfläche, im Installationsprogramm, in den Exporten und mit eigener Offline-Stimme je Sprache.

*English summary:* StudyScope is now available in **eight languages**: in addition to German and English, the interface, the installer and all exports are available in **French, Spanish, Italian, Portuguese (Portugal), Dutch and Polish**. StudyScope follows your system language, or you choose one under **☰ ➔ Settings ➔ 🎨 Appearance ➔ Language**. The new languages are **machine-translated** (AI with a glossary per language and a visual check of every view) and have not been reviewed by native speakers yet – please report mistakes via **☰ ➔ Help ➔ Report a translation error**, which opens a GitHub issue with your language filled in. The **offline voice** (Piper) gets one voice per new language: French “Siwis”, Spanish “Davefx”, Italian “Paola”, Portuguese “Tugão”, Dutch “Pim” and Polish “Gosia” (about 63 MB each; four of them CC BY 4.0 with attribution, see `THIRD-PARTY-NOTICES.md`). They need a **new program package with the language data**: if you already set up the offline voice, the settings show **“Program update available”** – click **“Update”** (about 11 MB on Windows, 15 MB on Linux, verified against its checksum). Your voices are kept, and the previous program is only replaced once the update has succeeded. The chat search, the “Same as documents” result language, voice selection, spoken abbreviations and date sorting in data tables now know the new languages as well.

### Neu
- **Sechs neue Sprachen der Oberfläche:** Französisch, Spanisch, Italienisch, Portugiesisch (Portugal), Niederländisch und Polnisch – wählbar unter **☰ ➔ Einstellungen ➔ 🎨 Darstellung ➔ Sprache** oder automatisch nach der Systemsprache, auch im Installationsprogramm und in den Exporten. Die Texte sind maschinell übersetzt (KI mit Glossar je Sprache); Korrekturen sind willkommen – am einfachsten über **☰ ➔ Hilfe ➔ Übersetzungsfehler melden** (öffnet ein GitHub-Issue mit vorausgefüllter Sprache).
- **Offline-Stimme für die neuen Sprachen:** Französisch „Siwis“, Spanisch „Davefx“, Italienisch „Paola“, Portugiesisch „Tugão“, Niederländisch „Pim“ und Polnisch „Gosia“ (je ca. 63 MB, einmalig unter **☰ ➔ Einstellungen ➔ 🔊 Sprachausgabe ➔ Offline-Stimme**). Dafür braucht es ein neues Programmpaket der Offline-Stimme mit den Sprachdaten – wer sie schon eingerichtet hat, sieht **„Programm-Update verfügbar“** (ca. 11 MB unter Windows, 15 MB unter Linux, geprüft per SHA-256); die vorhandenen Stimmen bleiben erhalten, das bisherige Programm wird erst nach erfolgreichem Update ersetzt.
- **Sprachdaten je Sprache:** Füllwörter für die Suche im Chat und für „Wie die Dokumente“, bekannte Systemstimmen (Wahl passend zur Rolle), Abkürzungen für die Sprachausgabe und Zeitangaben für das Sortieren in Datentabellen („vers 1800“, „siglo“, „p.n.e.“).

### Verbessert
- **Datentabellen sortieren mehr Datumsangaben richtig:** Monatsnamen weiterer Sprachen (z. B. „14 juillet 1789“, „14 lipca 1789“) und englische Angaben wie „19th century“ oder „c. 1800“ werden als Datum erkannt; französisch formatierte Zahlen mit schmalem Leerzeichen („1 234,5“) als Zahl.

### Gut zu wissen
- **Maschinell übersetzt:** Die sechs neuen Sprachen sind mit KI übersetzt – mit verbindlichem Glossar je Sprache und Sichtprüfung aller Reiter, Menüs und Dialoge bei 100 % und 150 % Zoom –, aber noch nicht von Muttersprachlern durchgesehen. Fehler oder holprige Stellen melden Sie über **☰ ➔ Hilfe ➔ Übersetzungsfehler melden**: Das öffnet im Browser ein GitHub-Issue mit vorausgefüllter Sprache und Version (keine weiteren Daten). Deutsch und Englisch bleiben unverändert.
- **Programm-Update der Offline-Stimme nötig (ca. 11 MB):** Die Stimmen der neuen Sprachen brauchen das neue Programmpaket `piper-engine-1.8.0+d82a3ca.3` mit den Sprachdaten (Windows ca. 11 MB, Linux ca. 15 MB, statt bisher 5,8 bzw. 9 MB). Ist die Offline-Stimme schon eingerichtet, zeigen die Einstellungen **„Programm-Update verfügbar“** mit **„Aktualisieren“** – mit derselben Bestätigung und Prüfsumme wie beim ersten Download. Die vorhandenen Stimmen bleiben erhalten, der bisherige Stand wird erst nach erfolgreichem Update entfernt. Bis dahin führen die Reiter „Audio“ und „Video“ mit „Offline-Stimme aktualisieren“ direkt in die Einstellungen.
- **Lizenzen der neuen Stimmen:** Davefx und Pim sind CC0; Siwis, Paola, Tugão und Gosia stehen unter CC BY 4.0 (Namensnennung in `THIRD-PARTY-NOTICES.md` und in den Einstellungen bei jeder Stimme).
- **Systemstimme in den neuen Sprachen:** Zum Vorlesen ohne Datei braucht Windows eine Stimme der jeweiligen Sprache; StudyScope nennt den Installationsweg, wenn sie fehlt.

### Behoben
- **Info-Dialog bei großem Zoom:** „Über StudyScope“ und die übrigen Dialoge werden nie höher als das Fenster; bei 150 % ragte der Info-Dialog über den Rand (Kopfzeile und „Schließen“ nicht erreichbar). Jetzt scrollt nur der Inhalt.
- **Bisher feste Texte übersetzbar:** Der Exportknopf „Text“ (Audio, Video, Berichte) und die Angabe „RAG-Pipeline“ im Info-Dialog erscheinen in der Sprache der Oberfläche.

### Intern
- **Vorbereitung weiterer Sprachen:** Fehlt in einer künftigen Sprache eine Übersetzung, zeigt StudyScope den englischen Text statt des deutschen (auch im Installationsprogramm und in Exporten); die Mehrzahl bleibt dabei richtig. Für Übersetzer listet ein Bericht die noch fehlenden Texte auf. Für Deutsch und Englisch ändert sich nichts. Außerdem: Sprachnamen für die KI-Anweisung stehen in Sprachdateien, die Fake-KI antwortet in anderen Sprachen als Deutsch englisch, und ein Test prüft die Mehrzahlformen jeder Sprache nach CLDR.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten; an gespeicherten Daten ändert sich nichts. Unter Windows einfach das neue Setup über die bestehende Installation ausführen, unter Linux das neue Paket wie gewohnt installieren.
- **Zurück auf 1.7.0:** möglich, ohne Datenverlust (geprüft). War eine der neuen Sprachen gewählt, erscheint 1.7.0 in der Systemsprache bzw. auf Englisch; die Einstellung bleibt gespeichert und gilt nach einem erneuten Update auf 1.8.0 wieder. Ergebnisse in einer neuen Sprache bleiben lesbar; ihre Exporte erscheinen in 1.7.0 mit deutschen festen Texten (Datum und Zahlen im Format der Sprache), weil 1.7.0 die Sprache nicht kennt. Eine neue Ergebnissprache kennt 1.7.0 nicht – die Auswahl unter „Sprache der KI-Ergebnisse“ erscheint dann leer und neue Ergebnisse entstehen in der Sprache der Oberfläche, bis Sie neu wählen. Die Offline-Stimme lädt in 1.7.0 ihr bisheriges Programmpaket einmal neu (ca. 5,8 MB bzw. 9 MB); Stimmen und Audiodateien bleiben erhalten, die Stimmen der neuen Sprachen bietet 1.7.0 nicht an. Nach einem erneuten Update auf 1.8.0 ist wieder das Programm-Update (ca. 11 MB) nötig, alle Stimmen sind sofort wieder da.

## [1.7.0] – 2026-11-30

Die Offline-Stimme gibt es jetzt auch unter Linux: Audio-Beiträge und Videos lassen sich auch dort kostenlos auf dem eigenen Computer vertonen, ohne dass Text das Gerät verlässt.

*English summary:* The **offline voice** (Piper) is now also available on **Linux (x64)**: audio summaries and videos can be voiced locally and free of charge – no text leaves your computer. Download the program (about 9 MB) and a voice (about 63 MB) once under **☰ ➔ Settings ➔ 🔊 Text-to-speech ➔ Offline voice**, then choose **“Offline voice”** in the “Audio” or “Video” tab. **Requirement:** Ubuntu 22.04, Debian 12, Fedora 35 or newer (glibc 2.34) – StudyScope checks the glibc version before downloading and explains why if your system is too old. After unpacking, StudyScope runs the program once as a test; if a library is missing or the program may not be executed (e.g. a home folder mounted with `noexec`), the message tells you what to do. **Windows:** the offline voice uses a new program package – if you set it up in 1.6.0, the settings show **“Program update available”**; click **“Update”** (about 6 MB, verified against its checksum). The previous version is only replaced once the update has succeeded, and your voices are kept. Until then, the Audio and Video tabs point to the update instead of being silently blocked.

### Neu
- **Offline-Stimme jetzt auch unter Linux (x64):** Programm und Stimmen laden Sie wie unter Windows einmalig unter **☰ ➔ Einstellungen ➔ 🔊 Sprachausgabe ➔ Offline-Stimme** herunter (Programm ca. 9 MB, Stimme ca. 63 MB); danach steht im Reiter „Audio“ bzw. „Video“ die Sprachausgabe **„Offline-Stimme“** zur Wahl. Gespeichert wird unter `~/.local/share/StudyScope-data/Piper`.

### Gut zu wissen
- **Voraussetzung unter Linux:** Ubuntu 22.04, Debian 12, Fedora 35 oder neuer (glibc 2.34). Auf älteren Systemen nennt StudyScope den Grund und lädt nichts herunter. Nach dem Entpacken startet StudyScope das Programm einmal zur Probe; fehlt eine Bibliothek oder darf das Programm nicht ausgeführt werden (z. B. Home-Ordner mit `noexec`), sagt die Meldung, was zu tun ist.
- **Sicheres Entpacken:** Das Linux-Paket wird nur mit Ordnern und normalen Dateien entpackt (keine Verknüpfungen, nichts außerhalb des Zielordners); ausführbar ist allein das Programm `piper_exe`.
- **Neues Programmpaket für beide Systeme:** Die Offline-Stimme nutzt jetzt das Release `piper-engine-1.8.0+d82a3ca.2` (unter Windows unverändert im Funktionsumfang). Ist noch der Stand aus 1.6.0 installiert, zeigen die Einstellungen **„Programm-Update verfügbar (ca. 5,8 MB)“** mit dem Knopf **„Aktualisieren“** – mit derselben Bestätigung und Prüfsumme wie beim ersten Download. Der bisherige Stand wird erst nach erfolgreichem Update entfernt (bei Abbruch oder Fehler bleibt er stehen); die Stimmen bleiben erhalten.
- **Download erst auf Klick, keine Texte ins Netz:** wie unter Windows – Programm (GitHub-Release von StudyScope) und Stimme (Hugging Face) werden erst nach Ihrer Bestätigung geladen und anhand ihrer Prüfsumme kontrolliert; vertont wird ausschließlich auf Ihrem Computer.

### Behoben
- **Hinweise zur Sprachausgabe:** Die Hinweise „Mit der Systemstimme ist kein Dateiexport möglich …“ (Audio/Video) und „Unter Linux unterstützt die eingebaute Browser-Komponente (WebKitGTK) die Sprachausgabe häufig nicht …“ empfehlen die Offline-Stimme nur noch auf Systemen, für die es sie gibt (Windows und Linux, je x64); auf anderen Systemen (z. B. Linux auf ARM) nennen sie nur Gemini TTS.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten; an gespeicherten Daten ändert sich nichts. Unter Windows einfach das neue Setup über die bestehende Installation ausführen, unter Linux das neue Paket wie gewohnt installieren.
- **Windows – Offline-Stimme schon eingerichtet:** 1.7.0 nutzt ein neues Programmpaket. Unter **☰ ➔ Einstellungen ➔ 🔊 Sprachausgabe ➔ Offline-Stimme** steht dann „Programm-Update verfügbar (ca. 5,8 MB)“ – ein Klick auf **„Aktualisieren“** genügt; Stimmen und bereits erzeugte Audiodateien bleiben erhalten. Bis dahin nennen die Reiter „Audio“ und „Video“ das Update als Grund und führen mit **„Offline-Stimme aktualisieren“** direkt in die Einstellungen; vorhandene Audiodateien lassen sich weiter abspielen und exportieren.
- **Zurück auf 1.6.0:** möglich, ohne Datenverlust. Unter Windows lädt 1.6.0 sein eigenes Programmpaket einmal neu (ca. 6 MB), Stimmen und Audiodateien bleiben erhalten. Unter Linux kennt 1.6.0 die Offline-Stimme nicht: Ist sie in einem Profil gewählt, zeigt 1.6.0 im Audio- und Video-Reiter „Diese Sprachausgabe ist in dieser Version nicht enthalten“ und sperrt ▶; erzeugte Audiodateien bleiben erhalten und lassen sich weiter als WAV bzw. MP3 exportieren. Wählen Sie in 1.6.0 eine andere Sprachausgabe; nach einem erneuten Update auf 1.7.0 wählen Sie „Offline-Stimme“ wieder aus. Der Ordner `~/.local/share/StudyScope-data/Piper` bleibt unter 1.6.0 unverändert; die Deinstallation von 1.6.0 entfernt ihn nur zusammen mit „Profile und Einstellungen mitlöschen“.

## [1.6.0] – 2026-11-30

Audio-Beiträge und Videos lassen sich jetzt auch offline vertonen: Die neue Offline-Stimme erzeugt Audiodateien kostenlos auf Ihrem Computer, ohne dass Text das Gerät verlässt.

*English summary:* New **offline voice** (Piper) for Windows: audio summaries and videos can now be voiced locally and free of charge – no text leaves your computer. Download the program and a voice once under **☰ ➔ Settings ➔ 🔊 Text-to-speech ➔ Offline voice** (about 69 MB in total from GitHub and Hugging Face, every file checked against its checksum; nothing is downloaded until you click). Then choose **“Offline voice”** in the “Audio” or “Video” tab. Voices: German “Thorsten” and English “Joe” (both CC0); a podcast uses the same voice for both roles. The program needs the **Microsoft Visual C++ runtime** – if it is missing, a button takes you to Microsoft’s official installer. The program (piper1-gpl, GPL-3.0) runs as a separate process; licenses are listed in `THIRD-PARTY-NOTICES.md`. **Linux** support will follow; until then the offline voice does not appear in the Audio and Video tabs on Linux.

### Neu
- **Offline-Stimme (Piper):** Audiodateien für Audio-Beiträge und Videos entstehen auf Wunsch auf Ihrem Computer – kostenlos und ohne dass Text das Gerät verlässt. Programm und Stimmen laden Sie einmalig unter **☰ ➔ Einstellungen ➔ 🔊 Sprachausgabe ➔ Offline-Stimme** herunter. Danach steht im Reiter „Audio“ bzw. „Video“ die Sprachausgabe **„Offline-Stimme“** zur Wahl – mit Schätzung von Dauer und Größe, Fortschritt, Abbrechen und Hervorhebung beim Abspielen wie bei Gemini TTS; Videos werden Szene für Szene vertont.
  - Stimmen: Deutsch „Thorsten“, Englisch „Joe“ (beide CC0); vorgelesen wird in der Sprache des Beitrags, beim Podcast mit einer Stimme für beide Rollen.
  - „Probe“ spricht einen kurzen Satz zur Kontrolle; „Entfernen“ löscht Programm bzw. Stimme wieder.
  - Gespeichert wird unter `%LOCALAPPDATA%\StudyScope\Piper` (nicht im servergespeicherten Profil).

### Gut zu wissen
- **Vorerst nur unter Windows (64 Bit), Linux folgt.** Unter Linux erscheint die Offline-Stimme bis dahin nicht im Audio- und Video-Reiter; die Einstellungen zeigen „bald verfügbar“.
- **Download erst auf Klick:** Programm (ca. 6 MB, GitHub-Release von StudyScope) und Stimme (ca. 63 MB, Hugging Face) – zusammen ca. 69 MB – werden erst geladen, wenn Sie es bestätigen. Jede Datei wird anhand ihrer Prüfsumme kontrolliert; unvollständige oder veränderte Dateien werden verworfen.
- **Keine Texte verlassen den Rechner:** Beim Herunterladen werden nur die Dateien abgerufen. Skripte und Sprechtexte werden ausschließlich auf Ihrem Computer vertont; die Hinweise „wird an Google gesendet“ und der Datenschutzhinweis erscheinen nur noch bei Gemini TTS.
- **Microsoft-Visual-C++-Laufzeit nötig:** Das Programm braucht sie (sie ist auf vielen Windows-Rechnern schon vorhanden). Fehlt sie, zeigt StudyScope einen Knopf zum offiziellen Installer von Microsoft; StudyScope liefert sie nicht mit.
- **Lizenzen:** Das Programm (piper1-gpl) steht unter GPL-3.0 und läuft als eigener Prozess – StudyScope bleibt Apache-2.0. Quellcode und Lizenztexte liegen im Release `piper-engine-1.8.0+d82a3ca`; die Übersicht steht in `THIRD-PARTY-NOTICES.md`.
- Die Deinstallation entfernt Programm und Stimmen der Offline-Stimme nur zusammen mit „Profile und Einstellungen mitlöschen“.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten. Unter Windows einfach das neue Setup über die bestehende Installation ausführen, unter Linux das neue Paket wie gewohnt installieren.
- **Zurück auf 1.5.0:** möglich, ohne Datenverlust. Ist in einem Profil „Offline-Stimme“ gewählt, zeigt 1.5.0 im Audio- und Video-Reiter „Diese Sprachausgabe ist in dieser Version nicht enthalten“ und sperrt ▶; mit Offline-Stimme erzeugte Audiodateien bleiben erhalten und lassen sich weiter als WAV bzw. MP3 exportieren. Wählen Sie in 1.5.0 eine andere Sprachausgabe (z. B. Systemstimme); nach einem erneuten Update auf 1.6.0 wählen Sie „Offline-Stimme“ wieder aus – Programm und Stimmen sind dann noch da. 1.5.0 kennt den Ordner `%LOCALAPPDATA%\StudyScope\Piper` nicht und lässt ihn unverändert; die Deinstallation von 1.5.0 entfernt ihn nicht (bei Bedarf von Hand löschen).

## [1.5.0] – 2026-11-30

Datentabellen und Berichte können sich auf Wunsch zusätzlich auf das Internet stützen – mit klar getrennten Quellen und nur mit dem Suchtext, den Sie selbst eingeben.

*English summary:* Data tables and reports can now optionally include web search results. Tick **“🌐 Also search the web”** in the form and enter your own search text – only that text is sent to the search provider, never your documents. Web sources are listed separately from your documents (data table: “Web: title” in the source column; report: markers **[W1]** in the text and a section **“Sources from the web”**); titles and addresses always come from the search results, never from the AI. With **Tavily**, each data table, “Add more rows” or report with web search costs **1 credit**. With **local models** (Ollama, LM Studio), the web excerpts make the request up to 8,000 characters longer, so generating takes a little more time. Existing tables and reports stay unchanged.

### Neu
- **Websuche in der Datentabelle:** Beim Erstellen einer Datentabelle kann StudyScope zusätzlich im Internet suchen – mit dem eigenen Häkchen **„🌐 Auch im Internet suchen“** im Formular, jedes Mal ausdrücklich (Standard aus, unabhängig vom Häkchen im Chat). Ins Internet geht nur der Text im Feld **„Im Internet suchen nach“** (vorbelegt mit Ihrem Thema) – nie Ihre Dokumente, Auszüge, Dateinamen, Titel oder Vorlagen. Ohne Suchtext erstellt StudyScope die Tabelle nicht.
  - Die Spalte „Quelle“ trennt Unterlagen und Internet: „skript.pdf; Web: Titel“. Web-Quellen öffnen sich per Klick im Browser; Titel und Adresse stammen immer aus den Treffern des Suchdienstes, nie aus dem Text der KI. Exporte (Excel, CSV, Markdown, Bericht) nennen „Web: Titel (Adresse)“.
  - **„Weitere Zeilen ergänzen“** sucht standardmäßig nicht im Internet; mit eigenem Häkchen sucht es mit Ihrem zuletzt eingegebenen Suchtext (änderbar).
  - Vor dem ersten Suchen erscheint derselbe Datenschutzhinweis wie im Chat; die Bestätigung gilt je Profil und Suchdienst und schaltet die Websuche im Chat nicht ein.
  - Ist der Suchdienst nicht erreichbar oder findet er nichts, entsteht die Tabelle nur aus den Unterlagen – mit Hinweis. Bei Tavily kostet jedes Erstellen bzw. Ergänzen mit Häkchen 1 Credit.
  - Gespeichert werden nur Titel, Adresse und Abrufdatum der verwendeten Treffer sowie Ihr Suchtext, nie Ausschnitte von Webseiten.
- **Websuche im Bericht:** Auch ein Bericht kann sich zusätzlich auf das Internet stützen – mit dem eigenen Häkchen **„🌐 Auch im Internet suchen“** im Formular „Neuer Bericht“ und Ihrem Suchtext im Feld **„Im Internet suchen nach“** (nur dieser Text geht ins Internet).
  - Aussagen aus dem Internet sind im Text mit **[W1]**, **[W2]** … gekennzeichnet; der neue Abschnitt **„Quellen aus dem Internet“** nennt Titel, Adresse und Abrufdatum – getrennt von Ihren Unterlagen. Titel und Adresse stammen immer aus den Treffern des Suchdienstes, eine von der KI erfundene Adresse erscheint nirgends.
  - In der App öffnet ein Klick auf eine Quelle die Seite im Browser; Word-Export mit Links, Markdown, Text und HTML ebenso mit Quellenliste.
  - Wie bei der Datentabelle: derselbe Datenschutzhinweis, Warnung statt Abbruch, wenn die Suche nichts findet oder nicht erreichbar ist, bei Tavily 1 Credit je Bericht. Vorhandene Berichte bleiben unverändert.

### Gut zu wissen
- **Kosten bei Tavily:** Jede Erstellung mit Häkchen – Datentabelle, „Weitere Zeilen ergänzen“ oder Bericht – ist eine Suche und kostet **1 Credit** (Tarif „basic“). Ohne Häkchen sucht StudyScope nie; mit SearXNG fallen keine Kosten an. Ihren Verbrauch sehen Sie im Tavily-Dashboard (Tavily verbucht Suchen mit Verzögerung).
- **Lokale Modelle (Ollama, LM Studio):** Mit Websuche gehen zusätzlich bis zu 8.000 Zeichen aus den Treffern an das Modell. Der Auftrag wird dadurch länger und braucht etwas mehr Zeit; kleine Modelle mit kurzem Kontextfenster können Teile davon abschneiden. Ihre Dokumente verlassen das Gerät dabei weiterhin nicht – ins Internet geht nur Ihr Suchtext.

### Behoben
- **Websuche speichern bei gesperrtem Schlüsselbund (Linux):** Ein neuer Tavily-Schlüssel wird jetzt erst nach dem Entsperren des Schlüsselbunds bei Tavily geprüft. Bleibt der Schlüsselbund gesperrt, geht der Schlüssel nicht mehr ins Netz; gespeichert werden wie bisher nur die übrigen Angaben, mit klarer Meldung.
- **Doppelte Web-Treffer:** Treffer, die auf dieselbe Seite zeigen, erscheinen im Chat nur noch einmal – auch wenn eine davon über den Google-Übersetzer verlinkt ist (`….translate.goog`, `translate.google.com/translate?u=…`) oder sich nur in http/https, Groß-/Kleinschreibung des Hosts, einem Abschnitt (`#…`) oder einem abschließenden `/` unterscheidet. Angezeigt und verlinkt wird die Originaladresse.
- **Statusleiste unter Linux bei Zoom:** Dokumentzahl und „Geladene Textstellen“ werden bei wenig Platz mit „…“ gekürzt statt abgeschnitten; der volle Text steht im Tooltip.
- **Einstellungsdialog:** Die Reiter stehen etwas enger und passen unter Linux auch bei 90–150 % Zoom in eine Zeile.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten; an gespeicherten Daten kommen nur Angaben hinzu (Suchtext und Web-Quellen bei Tabellen und Berichten mit Websuche). Unter Windows einfach das neue Setup über die bestehende Installation ausführen, unter Linux das neue Paket wie gewohnt installieren.
- **Zurück auf 1.4.0:** möglich. 1.4.0 öffnet Tabellen und Berichte mit Websuche, zeigt aber die Web-Quellen nicht an (in Berichten bleiben die Marken [W1] … im Text stehen). Sobald 1.4.0 die Datentabellen bzw. Berichte eines Profils speichert – etwa beim Erstellen, Bearbeiten, Umbenennen oder Löschen einer davon –, gehen Web-Quellen und Suchtexte aller Tabellen bzw. Berichte dieses Profils verloren; die Inhalte selbst bleiben.

## [1.4.0] – 2026-11-30

StudyScope schützt Ihre API-Schlüssel jetzt auch unter Linux – über den Schlüsselbund Ihres Linux-Kontos – und druckt unter Linux sauber.

### Sicherheit
- **API-Schlüssel unter Linux im Schlüsselbund geschützt:** Unter Linux speichert StudyScope die Schlüssel für KI-Anbieter, Gemini TTS und Tavily jetzt verschlüsselt; den Schlüssel dazu verwahrt der Schlüsselbund Ihres Linux-Kontos (GNOME-Schlüsselbund, KWallet o. Ä.). Bisher waren sie unter Linux nur verschleiert. Vorhandene Schlüssel werden beim Start neu geschützt, sobald der Schlüsselbund ohne Rückfrage bereitsteht – mit Sicherung `~/.config/StudyScope/Backup/keys-1.2-<Datum>.zip`, die nach 30 Tagen gelöscht wird. „1.2“ im Dateinamen steht für das bisherige Schlüsselformat (aus 1.2), nicht für die App-Version – die Sicherung heißt auch beim Update von 1.3.0 so.
  - Beim Start fragt StudyScope nie nach dem Entsperren. Ist der Schlüsselbund gesperrt, bleiben die Schlüssel erhalten und die Einstellungen sagen das; entsperrt wird erst, wenn Sie speichern, eine Frage stellen bzw. etwas erzeugen oder die Verbindung testen.
  - Während StudyScope auf das Entsperren wartet, steht oben „Warte auf Entsperren des Schlüsselbunds …“. Abbrechen können Sie im Entsperr-Fenster des Schlüsselbunds; ohne Eingabe gibt StudyScope nach 2 Minuten auf. Erscheint kein Entsperr-Fenster, bricht „Abbrechen“ in der Anzeige das Warten ab.
  - Bleibt der Schlüsselbund beim Speichern gesperrt, wird ein neuer Schlüssel nicht gespeichert – mit klarer Meldung, nie schwächer geschützt. Die übrigen Einstellungen werden gespeichert.
  - Ohne Schlüsselbund-Dienst oder ohne Standard-Schlüsselbund bleibt es beim bisherigen Verfahren; die Einstellungen nennen den Grund.
  - Deinstallation mit „Profile und Einstellungen mitlöschen“ entfernt auch den Eintrag im Schlüsselbund. Ist der Schlüsselbund dabei gesperrt, bleibt der Eintrag stehen; das Setup weist darauf hin.

### Behoben
- **Drucken unter Linux:** Mindmap und Karteikarten druckten unter Linux eine große graue Fläche mit, die Mindmap zusätzlich eine leere zweite Seite; die Folien der Präsentation liefen ohne Seitenumbruch ineinander. Jetzt drucken Mindmap, Präsentation, Datentabelle und Karteikarten nur ihren Inhalt, eine Folie je Seite. Unter Windows bleibt der Druck unverändert.
- **Einstellungen:** Die Reiter brachen bei manchen Zoomstufen unsauber um; jetzt brechen sie bei Bedarf ordentlich in eine weitere Zeile um.
- **Statusleiste:** Bleibt auch im schmalen Fenster oder bei großem Zoom einzeilig – weniger wichtige Angaben (Textstellen, Dokumentzahl) treten dann zurück, KI-Modell und Profil werden gekürzt und stehen vollständig im Tooltip.

### Bekannte Einschränkung
- **Drucken im Querformat unter Linux:** Wählt man im Druckdialog unter Linux „Querformat“, druckt die Linux-Anzeigekomponente (WebKitGTK) leere Seiten. Die README nennt das; bitte unter Linux im Hochformat drucken – alle Ansichten passen darauf.

### Intern
- Die Art eines KI-Auftrags, die Websuche im Chat und die Ergebnissprache werden der KI-Anbindung jetzt als eigene Angaben übergeben statt im Text der Anfrage; was an die KI geht, bleibt bis auf eine entfallene interne Markierung im Web-Chat gleich. Ein ungenutztes Paket wurde entfernt.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten. Unter Windows einfach das neue Setup über die bestehende Installation ausführen, unter Linux das neue Paket wie gewohnt installieren.
- **Zurück auf 1.3.0:** Unter Windows ohne Einschränkung. Unter Linux kann 1.3.0 die über den Schlüsselbund geschützten Schlüssel nicht lesen – die Einstellungen sagen „Bitte tragen Sie ihn neu ein“, der gespeicherte Wert bleibt erhalten. Tragen Sie die Schlüssel dort neu ein oder kopieren Sie innerhalb von 30 Tagen `config.json` und den Ordner `Profiles` aus der Sicherung `~/.config/StudyScope/Backup/keys-1.2-<Datum>.zip` nach `~/.config/StudyScope/` zurück; was Sie seit dem Update an Einstellungen und Dokumentlisten geändert haben, geht dabei verloren.

## [1.3.0] – 2026-11-27

StudyScope kann im Chat auf Wunsch zusätzlich im Internet suchen, lässt sich in Stufen vergrößern und verkleinern und schützt Ihre API-Schlüssel unter Windows jetzt deutlich besser.

### Neu
- **Websuche im Chat (optional):** Mit dem Häkchen „🌐 Auch im Internet suchen“ in der Seitenleiste beantwortet der Chat Fragen zusätzlich mit Treffern aus dem Internet – je Profil, standardmäßig aus.
  - Den Suchdienst richten Sie unter ☰ › Einstellungen › 🌐 Websuche ein (oder direkt über ⚙ neben dem Häkchen): Tavily mit Ihrem eigenen, kostenlosen Schlüssel oder eine SearXNG-Instanz.
  - Ins Internet geht nur Ihre selbst eingetippte Frage – nie Ihre Dokumente, Dateinamen oder Profilnamen. Fragen aus der Mindmap („Im Chat erklären lassen“) suchen nie im Internet. Vor dem ersten Einschalten erklärt ein Hinweis, was an den Suchdienst geht.
  - Die Antwort kennzeichnet Unterlagen mit [D1] und Web-Treffer mit [W1]; die Quellen stehen getrennt darunter, Web-Quellen öffnen sich im Browser. Ihre Unterlagen haben Vorrang, Widersprüche nennt die KI.
  - Ist der Suchdienst nicht erreichbar, sagt der Chat das und antwortet nur aus den Unterlagen. Liegt es an Schlüssel oder Einrichtung, führt „⚙ Einstellungen öffnen“ direkt dorthin.
  - „Speichern“ prüft, ob Schlüssel bzw. Adresse funktionieren: Ein abgelehnter Schlüssel wird nicht gespeichert, bei einem gerade nicht erreichbaren Dienst geht „Trotzdem speichern“. Bei Tavily kostet die Prüfung keine Suche und zeigt den Verbrauch des Monats.
- **Oberfläche vergrößern und verkleinern:** Mit Strg + Mausrad, Strg + Plus / Strg + Minus oder unter ☰ › Einstellungen › 🎨 Darstellung zoomen Sie die ganze Oberfläche in Stufen von 80 % bis 150 %; Strg + 0 stellt die Standardgröße wieder her. Die Stufe gilt sofort und auch nach einem Neustart. Weicht sie von 100 % ab, zeigt die Statusleiste sie an – ein Klick darauf stellt die Standardgröße wieder her. Druck/PDF und exportierte Dateien bleiben unverändert.

### Sicherheit
- **API-Schlüssel an Ihr Windows-Konto gebunden:** Unter Windows speichert StudyScope die Schlüssel für KI-Anbieter, Gemini TTS und Tavily jetzt verschlüsselt und an Ihr Windows-Konto gebunden. Bisher ließen sie sich mit StudyScope auf jedem Computer entschlüsseln. Vorhandene Schlüssel werden beim ersten Start automatisch neu geschützt; vorher legt StudyScope eine Sicherung `Backup\keys-1.2-<Datum>.zip` der bisherigen Dateien an, die nach 30 Tagen automatisch gelöscht wird.
- **Anderer Computer oder anderes Konto:** Kann StudyScope einen gespeicherten Schlüssel dort nicht lesen, steht in den Einstellungen „Bitte tragen Sie ihn neu ein“; Chat, Sprachausgabe und Websuche melden dasselbe statt einer Ablehnung durch den Anbieter. Der gespeicherte Wert bleibt erhalten, bis Sie einen neuen eintragen oder ihn ausdrücklich entfernen.
- Unter Linux bleiben die Schlüssel vorerst nur verschleiert; die Einstellungen weisen darauf hin.

### Behobene Fehler und Verbesserungen
- Chatfragen mit Wörtern wie „JSON“ oder „Mindmap“ („Was ist JSON?“, „Erkläre die Mindmap“) bekommen jetzt immer eine normale Antwort. Bisher bat StudyScope die KI bei solchen Fragen teils um eine reine JSON-Antwort (bei Mistral und OpenAI sogar im JSON-Modus), und im Testmodus kamen Karteikarten oder eine Mindmap statt einer Antwort.
- Der Testmodus schreibt auf Englisch „1 excerpt“ bzw. „2 excerpts“ statt „excerpt(s)“.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten. Einfach das neue Setup über die bestehende Installation ausführen.
- **Zurück auf 1.2.0:** Unter Windows kann 1.2.0 die neu geschützten Schlüssel nicht lesen (Anfragen scheitern dann mit „Schlüssel abgelehnt“). Tragen Sie die Schlüssel dort neu ein oder kopieren Sie innerhalb von 30 Tagen `config.json` und den Ordner `Profiles` aus der Sicherung `Backup\keys-1.2-<Datum>.zip` zurück. Gibt es mehrere Sicherungen, nehmen Sie die älteste – nur sie enthält die Schlüssel noch im Format von 1.2.0. Was Sie seit dem Update an Einstellungen und Dokumentlisten geändert haben, geht dabei verloren. Profile und Inhalte bleiben lesbar. Sobald 1.2.0 Einstellungen speichert, gehen dort aber die neuen Einstellungen verloren (Websuche samt Tavily-Schlüssel und Häkchen je Profil, Zoomstufe) – nach einem erneuten Update auf 1.3.0 richten Sie sie einfach wieder ein. Unter Linux ist der Wechsel ohne Einschränkung möglich.

## [1.2.0] – 2026-11-27

StudyScope spricht jetzt Englisch, kann dunkel dargestellt werden und schreibt KI-Ergebnisse auf Wunsch in einer anderen Sprache als die Oberfläche. Das neue Menü ☰ schafft mehr Platz für Ihre Inhalte.

### Neu
- **Menü ☰ oben links statt Menüleiste:** Datei öffnen, neues Profil, Einstellungen und Hilfe stecken jetzt in einem Menü ganz oben links; die frühere Menüzeile entfällt. Jeder Eintrag unter „Einstellungen“ führt direkt in den passenden Bereich. Das Menü lässt sich auch komplett per Tastatur bedienen.
- **Reiter immer in einer Zeile:** Bei schmalem Fenster brechen die Reiter nicht mehr um. Was nicht passt, steht unter „» Mehr“; der geöffnete Reiter bleibt immer sichtbar.
- **Dunkle Darstellung:** Unter ☰ › Einstellungen › 🎨 Darstellung wählen Sie „Hell“, „Dunkel“ oder „Wie System“ (folgt Windows bzw. Linux, auch während des Betriebs). Alle Bereiche werden dunkel dargestellt; Folien, Druck/PDF und exportierte Dateien bleiben hell.
- **StudyScope auf Englisch:** Unter 🎨 Darstellung wählen Sie „Wie System“ (Standard), „Deutsch“ oder „English“. Die Sprache wechselt nach „Speichern“ sofort, ohne Neustart; Chat, Dokumente und eine laufende Wiedergabe bleiben erhalten. Bei „Wie System“ erscheint StudyScope auf deutschsprachigen Systemen auf Deutsch, sonst auf Englisch. In der englischen Oberfläche heißt das Profil „Standard“ „Default“.
- **Installationsprogramm auf Englisch:** Setup, Deinstallation, `install.sh` und die Menüeinträge folgen der Sprache Ihres Systems.
- **Sprache der KI-Ergebnisse wählbar:** Unter ☰ › Einstellungen › 🤖 KI-Modell legen Sie je Profil fest, in welcher Sprache die KI schreibt: „Wie Oberfläche“ (Standard), „Wie die Dokumente“ oder fest „Deutsch“ bzw. „English“. So entstehen z. B. englische Karteikarten aus englischen Unterlagen, auch bei deutscher Oberfläche. Das gilt für Chat, Karteikarten, Mindmap, Präsentation, Quiz, Datentabelle, Bericht sowie Audio- und Video-Skripte.
  - Vorhandene Ergebnisse behalten ihre Sprache, auch wenn Sie sie ergänzen. Ergebnisse in einer anderen Sprache als die Oberfläche tragen ein Kennzeichen wie „EN“.
  - Exporte (Word, PowerPoint, Excel, CSV, HTML, Markdown, Text) erscheinen in der Sprache des Ergebnisses, samt Sprache für die Rechtschreibprüfung in Word und PowerPoint.
  - Fachbegriffe aus den Unterlagen werden in die Ergebnissprache übersetzt.
  - **Vorlesen in der Sprache des Beitrags:** Ein englischer Audio-Beitrag oder ein englisches Video wird mit einer englischen Stimme vorgelesen. StudyScope wählt automatisch eine passende Stimme, merkt sich Ihre eigene Wahl je Sprache und zeigt an, wenn für eine Sprache keine Stimme installiert ist – samt Weg, sie unter Windows nachzuinstallieren.
- **StudyScope unterstützen:** Unter ☰ › Hilfe gibt es einen kurzen Spendenaufruf für das Open-Source-Projekt; der Knopf öffnet die Spendenseite (PayPal) im Browser. „Über StudyScope“ öffnet Lizenz und Quellcode auf GitHub direkt im Browser.
- **Esc schließt Dialoge:** Einstellungen, „Neues Profil“, „Über StudyScope“ und andere Dialoge schließen mit Esc; der Fokus kehrt dorthin zurück, wo er vorher war.

### Behobene Fehler und Verbesserungen
- „Speichern & Verbinden“ in den KI-Einstellungen beendet keine laufende Audio- oder Video-Wiedergabe mehr.
- Lehnt ein KI-Dienst eine Anfrage wegen fehlenden Guthabens ab (z. B. Mistral, HTTP 402), nennt StudyScope den Grund und empfiehlt, die Abrechnung beim Anbieter zu prüfen.
- Richtige Einzahl in Zählern („1 Nachricht“, „1 Karte“, „1 Modell gefunden“ statt „1 Nachrichten“, „Karte(n)“, „Modell(e)“).
- Hinweise nennen Knöpfe jetzt richtig („Speichern & Verbinden“, „✨ Weitere Zeilen ergänzen“) und sprechen von Dokumenten statt nur von PDF-Dokumenten; auch der Chat spricht Sie mit „Sie“ an.
- CSV-Dateien der Datentabelle verwenden das Trennzeichen passend zu Ihren Ländereinstellungen (Semikolon bei Dezimalkomma), damit Excel sie direkt in Spalten öffnet.
- Datum, Uhrzeit, Zahlen und Sortierung richten sich nach der gewählten Sprache.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten. Einfach das neue Setup über die bestehende Installation ausführen.
- Ältere Ergebnisse ohne gespeicherte Sprache werden wie bisher behandelt und in der Sprache der Oberfläche exportiert bzw. in der Sprache ihres Textes vorgelesen.
- Zurück auf 1.1.1 ist möglich: Alle Profile und Inhalte bleiben lesbar. Sobald 1.1.1 etwas speichert, gehen dort aber die neuen Einstellungen verloren (Darstellung, Sprache der Oberfläche und der KI-Ergebnisse, Systemstimmen je Sprache) – nach einem erneuten Update auf 1.2.0 stellen Sie sie einfach wieder ein.

## [1.1.1] – 2026-11

Mehr Platz für Ihre Inhalte: Die linke Seitenleiste lässt sich einklappen und in der Breite anpassen.

### Neu
- **Seitenleiste ein- und ausklappen:** Mit ◀ oben rechts in der Seitenleiste oder mit **Strg+B** wird sie ausgeblendet; die Reiter (Chat, Mindmap, Präsentation, Video usw.) nutzen dann die volle Breite. Eingeklappt bleibt eine schmale Leiste mit ▶ und der Anzahl aktiver Dokumente (z. B. „📄 1/2“ – der Tooltip nennt Profil und Dokumente, ein Klick klappt wieder auf).
  - Strg+B wirkt nicht, während Sie in ein Eingabefeld schreiben, und nicht im Vortrags- oder Vollbildmodus.
  - Der Zustand wird gemerkt und beim nächsten Start wiederhergestellt.
  - Bei sehr schmalem Fenster (unter 900 Pixel) klappt die Seitenleiste automatisch ein; Ihre gewählte Einstellung bleibt dabei erhalten.
- **Breite der Seitenleiste mit der Maus ziehen:** Am rechten Rand der Seitenleiste lässt sich die Breite verändern – z. B. um lange Dokumentnamen ganz zu lesen. Ein **Doppelklick** auf den Rand stellt die Standardbreite wieder her; wer sehr weit nach links zieht, klappt die Seitenleiste ein. Auch per Tastatur möglich (Rand mit Tab auswählen, dann ← → Pos1 Ende). Die Breite wird gemerkt.
- **Voller Dokumentname als Tooltip:** Mit der Maus über einem Eintrag der Dokumentliste erscheint immer der vollständige Dateiname.

### Interne Aufräumarbeiten
- Automatische Prüfungen bei jeder Änderung (Build und alle Tests unter Windows und Linux) und automatisch gebaute Installationsdateien mit Prüfsummen.
- Dauerhafte Download-Links, die immer auf die neueste Version zeigen (siehe README, Abschnitt „Download-Links“).
- Kleinere Bereinigungen im Programmcode ohne Auswirkung auf die Bedienung.

### Hinweis zum Update
- Profile, Dokumente, Inhalte und Einstellungen bleiben erhalten. Einfach das neue Setup über die bestehende Installation ausführen.

## [1.1.0] – 2026-11

Mit dieser Version macht StudyScope aus Ihren Unterlagen auch Tabellen, Hörbeiträge und vertonte Videos – und exportiert sie als Excel, Word, HTML, MP3 oder MP4.

### Neu
- **📊 Datentabelle:** Die KI sammelt Angaben aus den Dokumenten in einer Tabelle, z. B. eine Zeitleiste, Begriffe mit Definitionen, Personen, Vergleiche oder eigene Spalten. Jede Zeile nennt ihre Quelle. Die Tabelle lässt sich sortieren, filtern, direkt bearbeiten und um weitere Zeilen ergänzen. Export als Excel (`.xlsx`), CSV, Markdown, Druck/PDF und als Teil eines Berichts.
- **🎧 Audio-Zusammenfassung:** Die KI schreibt ein Sprechskript, wahlweise als Zusammenfassung, Podcast-Gespräch zu zweit oder kurzes Briefing, in drei Längen und mit eigenem Schwerpunkt.
  - **Systemstimme:** Vorlesen mit den Stimmen Ihres Computers, kostenlos und ohne Internet.
  - **Gemini TTS (optional):** Natürlich klingende Stimmen von Google als Audiodatei (WAV, mit ffmpeg auch MP3). Dafür braucht es einen Gemini-API-Schlüssel; die Kosten werden vor dem Erzeugen geschätzt.
  - Das Skript lässt sich bearbeiten, beim Abspielen wird der gesprochene Abschnitt hervorgehoben.
- **🎬 Videoübersicht:** Aus der Präsentation – oder aus neuen Folien nur für das Video – entsteht ein vertontes Video: Die KI schreibt zu jeder Folie einen Sprechtext, die Stichpunkte erscheinen passend nacheinander, zwischen den Folien wird übergeblendet. Abspielen in der App mit Systemstimme oder Gemini-Ton, Vollbild und Tastatursteuerung.
  - **Export als interaktive HTML-Seite** mit Player, Folien und Ton – läuft in jedem aktuellen Browser, auch ohne StudyScope.
  - **Export als MP4-Video** (1920 × 1080) und der Tonspur als **MP3** – dafür wird ffmpeg benötigt (siehe unten).
  - Geschätzte Dateigröße und Exportdauer werden vorher angezeigt, der Export lässt sich abbrechen.
- **📑 Berichte:** Datentabellen, Audio-Skripte und Video-Skripte lassen sich jetzt einbetten. In der App startet „▶ Video abspielen“ das Video direkt aus dem Bericht. Der HTML-Export kann die Videos auf Wunsch samt Player einbetten.

### Verbesserungen und Fehlerbehebungen
- **Video aus der richtigen Präsentation:** Stammt die vorhandene Präsentation aus anderen Dokumenten als den gerade angehakten, warnt StudyScope und bietet an, die Folien neu aus den angehakten Dokumenten zu erzeugen. Videos zeigen, aus welchen Dokumenten sie entstanden sind.
- **Kein halber Export:** Audio-, Video- und Exportdateien werden zuerst unter einem vorläufigen Namen geschrieben und erst am Ende umbenannt. Bei Abbruch oder Fehler bleibt eine vorhandene Datei unverändert.
- **Verständliche Meldungen bei Gemini TTS:** Ungültiger Schlüssel, aufgebrauchtes Kontingent, nicht unterstützte Region oder Störungen bei Google werden auf Deutsch mit Handlungsempfehlung gemeldet.
- **Einstellungen mit Abschnitten:** Neben der KI-Konfiguration gibt es jetzt „🔊 Sprachausgabe“ (Gemini-Schlüssel, Stimmen, Verbindungstest) und „🎞️ Export“ (ffmpeg suchen und testen).

### Seit 1.0.4 außerdem neu
Version 1.0.5 wurde nicht als Download veröffentlicht. Wer von 1.0.4 aktualisiert, bekommt mit 1.1.0 zusätzlich:
- **🧠 Mindmap** der Inhalte als aufklappbarer Themenbaum, mit Fragen an den Chat, Druck/PDF und Markdown-Export.
- **📽️ Präsentation** mit Stichpunkten und Sprechernotizen, Vortragsmodus im Vollbild, Export als PDF und PowerPoint (`.pptx`).
- **❓ Quiz** mit eigenen oder vorgeschlagenen Themen, Lern- und Prüfungsmodus, Verlauf und „Falsche wiederholen“.
- **📑 Berichte** (Lernübersicht, Zusammenfassung, Glossar, FAQ oder eigene Vorgabe), Export als Word, PDF, Markdown, Text oder interaktive HTML-Seite.
- **Echte Verbindungsprüfung** bei Cloud-KI, **verständliche Fehlermeldungen** statt Fehlertext als vermeintliche Antwort, **Karteikarten hinzufügen statt ersetzen**, stabilere Auswertung der KI-Antworten, Chatverlauf je Profil getrennt.

### ffmpeg ist optional
StudyScope funktioniert vollständig ohne ffmpeg. Nur der Export von Videos als **MP4** und von Audio als **MP3** braucht das kostenlose Programm [ffmpeg](https://ffmpeg.org); es wird nicht mitinstalliert.
- Windows: `winget install Gyan.FFmpeg` in der Eingabeaufforderung, danach StudyScope neu starten.
- Linux: `sudo apt install ffmpeg` (Fedora: `sudo dnf install ffmpeg`).

StudyScope findet ffmpeg meist von selbst; sonst lässt sich der Pfad unter *Einstellungen ➔ 🎞️ Export* eintragen. Ohne ffmpeg sind nur die MP4-/MP3-Knöpfe ausgegraut, mit Hinweis.

### Kosten und Datenschutz
- **Gemini TTS ist kostenpflichtig** (abgerechnet von Google über Ihren API-Schlüssel). StudyScope zeigt vor jedem Erzeugen eine Schätzung von Dauer und Kosten; bei Videos werden nur geänderte Folien neu vertont. Die Preise legt Google fest und können sich ändern.
- **Kostenlose Stufe:** Google bietet für Gemini TTS auch eine kostenlose Stufe mit Tageslimits an. Bei der kostenlosen Stufe kann Google die Eingaben – also die Sprechtexte – zur Verbesserung seiner Dienste nutzen. Für vertrauliche Unterlagen eignen sich deshalb die kostenpflichtige Stufe oder die Systemstimme.
- Für Gemini TTS wird der **Sprechtext an Google übertragen**, für Cloud-KI im Chat und in allen KI-Bereichen wie bisher Auszüge aus Ihren Dokumenten an den gewählten Anbieter. Mit einer lokalen KI (Ollama, LM Studio) und der Systemstimme bleibt alles auf Ihrem Computer.
- Manche Systemstimmen sind Online-Stimmen, die den Text an einen Dienst senden; StudyScope weist darauf hin und bevorzugt lokale Stimmen.

### Hinweis zum Update
- Profile, Dokumentlisten, Karteikarten, Mindmaps, Präsentationen, Quizze, Berichte und Einstellungen bleiben erhalten. Einfach das neue Setup über die bestehende Installation ausführen.
- Ältere Berichte bleiben unverändert; die neuen Einbettungen sind dort zunächst ausgeschaltet.

## [1.0.5] – 2026-11-16 (nicht als Download veröffentlicht)
Alle Inhalte sind in 1.1.0 enthalten (siehe „Seit 1.0.4 außerdem neu“): Mindmap, Präsentation, Quiz, Berichte, echte Verbindungsprüfung bei Cloud-KI, verständlichere Fehlermeldungen, Karteikarten hinzufügen statt ersetzen.

## [1.0.4] – 2026-11-15
- Jedes Profil arbeitet mit seiner eigenen KI-Einstellung (vorher galt die zuletzt gespeicherte).
- API-Schlüssel auch in der globalen Konfiguration verschlüsselt; beschädigte Schlüssel werden repariert.
- „Speichern & Verbinden“ prüft die gerade eingegebenen Werte.

## [1.0.3] – 2026-11-15
- Eigenes Installationsprogramm für Windows (setup.exe) und Linux (tar.gz mit `install.sh`), Updates an Ort und Stelle.
- Umstieg auf Photino 4 (WebKitGTK 4.1) für aktuelle Linux-Distributionen; neues Icon.
- Korrekturen bei Profilnamen und beim Dateidialog unter Linux.

## [1.0.2] – 2026-10-29
- API-Schlüssel mit AES-GCM verschlüsselt gespeichert.
- Mistral AI als Anbieter; Dokumente und KI-Modell je Profil; laufende Anfragen abbrechbar.

## [1.0.1] – 2026-10-27
- Verfügbare Modelle lokaler und Cloud-Anbieter werden automatisch abgefragt; überarbeitete Einstellungen und Chat.

## [1.0.0] – 2026-10-26
- Umstellung auf .NET 10; Karteikarten je Profil löschen oder zurücksetzen; getrennte Dokumentsammlungen je Profil.
