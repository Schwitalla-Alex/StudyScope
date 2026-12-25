# 📚 StudyScope

> **Intelligente Desktop-Lernsoftware mit lokaler LLM-Unterstützung und Dokumenten-RAG.**

[![CI](https://github.com/Schwitalla-Alex/StudyScope/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/Schwitalla-Alex/StudyScope/actions/workflows/ci.yml)
![Lizenz](https://img.shields.io/badge/Lizenz-Apache%202.0-blue.svg)
![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)
![Plattform](https://img.shields.io/badge/Plattform-Windows%20%7C%20Linux-lightgrey.svg)

**StudyScope** ist eine schlanke, plattformübergreifende Desktop-Anwendung für Windows und Linux zur gezielten Wissensabfrage auf Basis eigener Lernunterlagen. Aus Ihren Dokumenten erstellt StudyScope Karteikarten, Mindmaps, Präsentationen, Quizze, Datentabellen, Berichte, Audio-Zusammenfassungen und vertonte Erklärvideos. Dank Retrieval-Augmented Generation (RAG) durchsucht StudyScope Dokumente semantisch und beantwortet Fragen präzise anhand Ihrer Quellen – wahlweise vollständig offline und datenschutzfreundlich oder über gängige Cloud-KI-Dienste.

---

## ✨ Features

- 🔍 **Dokumenten-Chat (RAG):** Stellen Sie gezielte Fragen an Ihre Vorlesungsfolien, Skripte und Unterlagen.
- 🎴 **Automatische Karteikarten:** Generieren Sie auf Knopfdruck interaktive Lernkarten aus den geladenen Texten.
- 🧠 **Mindmap:** Die KI ordnet die Inhalte der aktivierten Dokumente als aufklappbaren Themenbaum an. Ein Klick auf ein Thema zeigt eine Kurzerklärung und stellt auf Wunsch eine passende Frage im Chat; Export als Markdown-Gliederung oder als Grafik über „Drucken / PDF“.
- 📽️ **Präsentation:** Folien mit Stichpunkten und Sprechernotizen – von der KI aus den Dokumenten erstellt oder sofort aus der Mindmap abgeleitet. Vortragsmodus im Vollbild (Pfeiltasten, Esc), Export als PDF (eine Folie pro Seite) und als PowerPoint-Datei (`.pptx`).
- ❓ **Quiz:** Themen selbst anlegen (mit zugeordneten Dokumenten) oder von der KI vorschlagen lassen, mehrere Themen zu einem Quiz mit 5–100 Fragen kombinieren. Fragetypen: Multiple Choice, Wahr/Falsch und mehrere richtige Antworten. Lernmodus (Rückmeldung mit Erklärung nach jeder Frage) oder Prüfungsmodus (Auswertung am Ende), Verlauf mit Statistik je Thema und „Falsche wiederholen“.
- 📊 **Datentabelle:** Strukturierte Angaben aus den aktivierten Dokumenten als Tabelle herausziehen lassen – Vorlagen Begriffe & Definitionen, Vergleich, Zeitleiste, Personen & Beiträge, Formeln & Kennzahlen oder eigene Vorgabe (optional mit eigenen Spalten), wahlweise auf ein Thema eingegrenzt. Jede Zeile nennt ihr Quelldokument; Fehlendes bleibt leer statt erfunden. Spalten per Klick sortieren (Zahlen und Datumsangaben richtig), filtern, Zellen per Doppelklick bearbeiten, Zeilen und Spalten hinzufügen, umbenennen oder löschen, „Weitere Zeilen ergänzen“ per KI (ohne Wiederholungen, bis 500 Zeilen). Mehrere Tabellen je Profil; Export als Excel (.xlsx), CSV, Markdown oder PDF.
- 🎧 **Audio-Zusammenfassung:** Aus den aktivierten Dokumenten ein Sprechskript schreiben lassen – als Zusammenfassung (eine Stimme), Podcast-Gespräch (Moderatorin und Experte) oder Kurz-Briefing, Länge kurz (~3 Min.), mittel (~8 Min.) oder lang (~15 Min.), optional mit Schwerpunkt. Das Skript ist in natürlicher gesprochener Sprache (ohne Aufzählungen, Abkürzungen ausgeschrieben) – in der Sprache der KI-Ergebnisse – und lässt sich bearbeiten. Vorlesen mit der **Systemstimme** (kostenlos, offline, Stimme passend zur Rolle – z. B. Moderatorin weiblich, Experte männlich –, Tempo einstellbar; Abspielen/Pause, Vor/Zurück, der gesprochene Abschnitt wird hervorgehoben, die Wiedergabe läuft beim Reiterwechsel weiter und lässt sich in der Statusleiste anhalten) mit der **Offline-Stimme** (Piper, kostenlos und lokal: liest direkt vor und erzeugt die Audiodatei, siehe unten) oder mit **Gemini TTS** als Audiodatei (WAV, Podcast mit zwei Stimmen; vor dem Erzeugen werden Dauer, Dateigröße und geschätzte Kosten angezeigt, Fortschritt mit Abbrechen, Export als WAV oder – mit ffmpeg – als MP3). Die Sprachausgabe ist unabhängig von der Chat-KI wählbar – auch mit Ollama oder LM Studio, die selbst keine Sprache erzeugen; den Gemini-Schlüssel tragen Sie dafür unter Einstellungen › Sprachausgabe ein. Mehrere Beiträge je Profil; Export des Skripts als Text oder Markdown; Skripte lassen sich in Berichte einbetten. Unter Linux (WebKitGTK) steht die Systemstimme oft nicht zur Verfügung; der Reiter zeigt das vorab an.
- 🎬 **Videoübersicht:** Aus der Präsentation des Profils (oder aus neu erzeugten Folien nur für das Video) ein vertontes Erklärvideo machen: Die KI schreibt zu jeder Folie einen kurzen Sprechtext; hat die Präsentation ausführliche Sprechernotizen, lassen sich diese auch direkt übernehmen (ohne KI). Abgespielt wird wie ein Video – jede Folie bleibt so lange stehen, wie ihr Sprechtext dauert, die Stichpunkte erscheinen nacheinander, sanfte Übergänge, Vollbild (Esc beendet), Play/Pause, Vor/Zurück je Folie, Fortschrittsleiste zum Springen und Tempo. Vorgelesen wird mit derselben Sprachausgabe wie im Audio-Reiter: **Systemstimme** live oder **Gemini TTS** als Audiodatei – je Folie eine eigene Anfrage, damit die Folienwechsel exakt zum Ton passen; nach Änderungen werden nur die geänderten Folien neu erzeugt (Kosten, Dauer und Größe werden vorher angezeigt). Die Sprechtexte lassen sich je Folie bearbeiten; das Video speichert eine Kopie der Folien und meldet, wenn sich die Präsentation geändert hat („Folien aktualisieren“). Es läuft immer nur eine Wiedergabe (Audio oder Video); die laufende wird in der Statusleiste angezeigt. Mehrere Videos je Profil; Export der Sprechtexte als Text oder Markdown und des ganzen Videos als **interaktive HTML-Datei** (Folien, Stichpunkt-Einblendung, Überblendung, Play/Pause, Vor/Zurück, Fortschrittsleiste, Vollbild – mit eingebettetem Gemini-Ton synchron zu den Folien; ohne Gemini-Audio laufen die Folien stumm im festen Takt) oder – mit ffmpeg – als **MP4-Video** (1920 × 1080, H.264/AAC, Folien wie in der App, Stichpunkte nacheinander, Überblendung) sowie die Tonspur als MP3. Ungefähre Dateigröße und Exportdauer werden vorher angezeigt; der Export lässt sich abbrechen.
- 📑 **Berichte:** Aus den aktivierten Dokumenten einen Bericht erstellen lassen – Vorlagen Lernübersicht, Zusammenfassung/Briefing, Glossar, FAQ oder eigene Vorgabe. Der Bericht wird interaktiv angezeigt und kann Mindmap, Karteikarten, Selbsttest (Quizfragen), Präsentation, Datentabellen (per Klick sortierbar), Audio-Skripte und Video-Skripte (je als Text, aufklappbar) einbetten. Aus dem Video-Abschnitt startet „▶ Video abspielen“ das Video im Reiter „Video“; beim HTML-Export können die Videos auf Wunsch als Player mit Folien und Ton eingebettet werden. Mehrere Berichte je Profil; Export als Word (.docx), PDF, Markdown, Text oder interaktive HTML-Datei.
- 📁 **Unterstützte Formate:** Volle Unterstützung für `.pdf`, `.txt` und `.csv`.
- 🗂️ **Profilverwaltung:** Strukturieren Sie Unterlagen nach Semestern, Schulfächern oder Themengebieten.
- ◀ **Mehr Platz:** Die linke Seitenleiste lässt sich mit ◀ bzw. **Strg+B** einklappen; eingeklappt bleibt eine schmale Leiste mit ▶ und der Anzahl aktiver Dokumente (z. B. „📄 1/2“). Der Zustand wird gemerkt, bei sehr schmalem Fenster (unter 900 px) klappt sie automatisch ein. Die Breite lässt sich an der Trennlinie mit der Maus ziehen (oder per Tastatur mit ← → Pos1 Ende), Doppelklick stellt die Standardbreite wieder her; lange Dokumentnamen zeigen den vollen Namen als Tooltip.
- ☰ **Aufgeräumte Oberfläche:** Datei öffnen, neues Profil, Einstellungen (direkt im passenden Bereich) und Hilfe liegen im Menü ☰ oben links – mit Maus oder Tastatur bedienbar (Pfeiltasten, Enter, Esc). Die Reiter bleiben immer einzeilig; was bei schmalem Fenster nicht mehr passt, steht unter „» Mehr“.
- 📖 **Bedienungsanleitung in der App:** ohne Internet, mit Suche; F1 öffnet das Kapitel zum aktiven Reiter.
- 🔒 **Volle Datenkontrolle & Flexibilität:**
  - **Lokale KI:** Nutzen Sie lokale Sprachmodelle via **Ollama** oder **LM Studio** ganz ohne Internetverbindung und API-Kosten.
  - **Cloud-KI:** Anbindung an **Google Gemini**, **OpenAI (GPT-4)** und **Mistral AI**. „Speichern & Verbinden“ prüft den API-Schlüssel über die kostenlose Modellliste.
  - **Benutzerdefiniert:** Beliebige OpenAI-kompatible Endpunkte (Groq, DeepSeek, vLLM, OpenRouter).
- 🖨️ **Export & Druck:** Karteikarten als Markdown (`.md`) oder DIN-A4-Druckbögen; Mindmap, Präsentation, Datentabellen und Berichte mit eigenen Exporten (siehe oben).

---

## 🚀 Download & Installation

Für reguläre Anwender ist keine Installation von .NET oder Programmier-Tools erforderlich. Die Installationsprogramme finden Sie im Bereich **[Releases](https://github.com/Schwitalla-Alex/StudyScope/releases)**, was sich in den einzelnen Versionen geändert hat, im **[CHANGELOG](CHANGELOG.md)**.

### Windows
1. Laden Sie `StudyScope-<Version>-Setup.exe` herunter und starten Sie die Datei.
2. Folgen Sie dem Assistenten. Installiert wird nur für Ihr Benutzerkonto (Standard: `%LOCALAPPDATA%\Programs\StudyScope`), Administratorrechte sind nicht nötig.
3. Deinstallation über **Einstellungen ➔ Apps ➔ Installierte Apps ➔ StudyScope**.

Voraussetzung ist die Microsoft Edge WebView2-Runtime (unter Windows 11 vorinstalliert). Fehlt sie, weist das Setup darauf hin.

Das Setup erscheint in der Sprache Ihres Systems, wenn StudyScope sie anbietet (siehe [Sprache](#-sprache)), sonst auf Englisch; `install.sh` auf Deutsch oder Englisch.

> **Hinweis zur SmartScreen-Warnung:** Die `setup.exe` ist (noch) nicht digital signiert. Windows zeigt deshalb beim ersten Start „Der Computer wurde durch Windows geschützt“ an. Klicken Sie auf **Weitere Informationen** und dann auf **Trotzdem ausführen**. Wer sichergehen will, prüft vorher die SHA-256-Prüfsumme (siehe [Download prüfen](#download-prüfen-sha-256)).

### Linux
Voraussetzung: Ubuntu 24.04, Debian 13, Fedora 39 oder neuer (x86_64, glibc 2.38 – verlangt von Photino 4).

1. `StudyScope-<Version>-linux-x64.tar.gz` herunterladen.
2. Im Terminal entpacken und das Installationsskript starten:
   ```bash
   tar -xzf StudyScope-<Version>-linux-x64.tar.gz
   cd StudyScope-<Version>-linux-x64
   bash install.sh
   ```
3. Fehlen Systembibliotheken, nennt das Skript den passenden Befehl (z. B. `sudo apt install …`). Diesen ausführen und danach erneut `bash install.sh` starten.

`install.sh` prüft die benötigten Systembibliotheken (WebKitGTK 4.1, GTK 3, libnotify, ICU), nennt bei Bedarf den passenden Installationsbefehl Ihrer Distribution und startet dann den Setup-Assistenten. Installiert wird nach `~/.local/share/StudyScope`, mit Eintrag im Anwendungsmenü. Deinstallation über den Menüeintrag (Rechtsklick ➔ „StudyScope deinstallieren“) oder mit `bash install.sh --uninstall`.

**Drucken unter Linux:** Querformat ist derzeit nicht zuverlässig – wählt man im Druckdialog unter „Seite einrichten“ das Querformat, erzeugt WebKitGTK leere Seiten (auch außerhalb von StudyScope). Bitte im Hochformat drucken; alle Druckansichten von StudyScope sind dafür ausgelegt.

### Download-Links
Diese Links zeigen immer auf die neueste veröffentlichte Version und eignen sich z. B. für eine Homepage:

- Windows: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Setup.exe>
- Linux (x86_64): <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-linux-x64.tar.gz>

Die Dateien sind inhaltlich identisch mit den Dateien mit Versionsnummer im selben Release (gleiche Prüfsumme). Das Linux-Archiv entpackt sich weiterhin in einen Ordner mit Versionsnummer:
```bash
tar -xzf StudyScope-linux-x64.tar.gz
cd StudyScope-*-linux-x64
bash install.sh
```

### Bedienungsanleitung
Die Anleitung erklärt alles Schritt für Schritt und mit Bildern. In der App öffnen Sie sie mit **F1** oder über **☰ ➔ Hilfe ➔ Bedienungsanleitung**. Zum Ausdrucken gibt es sie als PDF:

- Deutsch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-de.pdf>
- Englisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-en.pdf>
- Französisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-fr.pdf>
- Spanisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-es.pdf>
- Italienisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-it.pdf>
- Portugiesisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-pt.pdf>
- Niederländisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-nl.pdf>
- Polnisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-pl.pdf>
- Schwedisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-sv.pdf>
- Dänisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-da.pdf>
- Norwegisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-nb.pdf>
- Finnisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-fi.pdf>
- Tschechisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-cs.pdf>
- Slowakisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-sk.pdf>
- Ungarisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-hu.pdf>
- Rumänisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-ro.pdf>
- Griechisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-el.pdf>
- Bulgarisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-bg.pdf>
- Kroatisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-hr.pdf>
- Slowenisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-sl.pdf>
- Ukrainisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-uk.pdf>
- Russisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-ru.pdf>
- Arabisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-ar.pdf>
- Chinesisch (vereinfacht): <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-zh.pdf>
- Japanisch: <https://github.com/Schwitalla-Alex/StudyScope/releases/latest/download/StudyScope-Manual-ja.pdf>

### Download prüfen (SHA-256)
Zu jedem Release stehen in der Beschreibung die SHA-256-Prüfsummen der Dateien, zusätzlich liegt die Datei `SHA256SUMS.txt` bei. Stimmt die Prüfsumme Ihrer heruntergeladenen Datei mit der angegebenen überein, ist die Datei vollständig und unverändert.

- **Windows (PowerShell)** im Download-Ordner:
  ```powershell
  Get-FileHash .\StudyScope-<Version>-Setup.exe -Algorithm SHA256
  ```
  Den angezeigten Wert (`Hash`) mit der Tabelle im Release vergleichen (Groß-/Kleinschreibung spielt keine Rolle).
- **Linux** im Download-Ordner:
  ```bash
  sha256sum StudyScope-<Version>-linux-x64.tar.gz
  # oder automatisch gegen die mitgelieferte Liste:
  sha256sum -c --ignore-missing SHA256SUMS.txt
  ```

Ihre Profile und Einstellungen (Windows: `%APPDATA%\StudyScope`, Linux: `~/.config/StudyScope`) bleiben bei Updates erhalten und werden bei der Deinstallation nur auf ausdrücklichen Wunsch gelöscht.

### Optional: ffmpeg für MP4- und MP3-Export
StudyScope funktioniert vollständig ohne ffmpeg. Nur für den Export von Videos als **MP4** und von Audio als **MP3** (auch als kleinere Tonspur in HTML-Exporten) wird das kostenlose Programm [ffmpeg](https://ffmpeg.org) genutzt. Es wird nicht mitgeliefert:

- Windows: `winget install Gyan.FFmpeg` in der Eingabeaufforderung, danach StudyScope neu starten.
- Linux: `sudo apt install ffmpeg` (Fedora: `sudo dnf install ffmpeg`).

StudyScope sucht ffmpeg automatisch (PATH, unter Windows auch im WinGet-Ordner). Wird es nicht gefunden, lässt sich der Pfad unter **☰ ➔ Einstellungen ➔ Export** eintragen und mit „ffmpeg suchen/testen“ prüfen. Ohne ffmpeg sind die Knöpfe ausgegraut und nennen den Grund.

---

## 🌐 Sprache

StudyScope gibt es auf Deutsch, Englisch, Französisch, Spanisch, Italienisch, Portugiesisch (Portugal), Niederländisch, Polnisch, Schwedisch, Dänisch, Norwegisch (Bokmål), Finnisch, Tschechisch, Slowakisch, Ungarisch, Rumänisch, Griechisch, Bulgarisch, Kroatisch, Slowenisch, Ukrainisch, Russisch, Arabisch (von rechts nach links), Chinesisch (vereinfacht) und Japanisch. Unter **☰ ➔ Einstellungen ➔ 🎨 Darstellung ➔ Sprache** wählen Sie „Wie System“ (Standard) oder eine Sprache; die Oberfläche wechselt beim Speichern sofort. Bei „Wie System“ folgt StudyScope der Systemsprache, sonst erscheint es auf Englisch. Das Installationsprogramm richtet sich immer nach der Systemsprache.

> **Maschinell übersetzt:** Original ist Deutsch, Englisch ist von Hand geprüft. Alle anderen Sprachen sind mit KI übersetzt (mit Glossar je Sprache und Sichtprüfung jeder Ansicht), aber nicht von Muttersprachlern durchgesehen. Fehler oder holprige Stellen melden Sie am einfachsten unter **☰ ➔ Hilfe ➔ Übersetzungsfehler melden** – das öffnet ein [GitHub-Issue](https://github.com/Schwitalla-Alex/StudyScope/issues/new?template=translation.yml) mit vorausgefüllter Sprache. Korrekturen sind sehr willkommen.

**Sprache der KI-Ergebnisse:** Unabhängig von der Oberfläche legen Sie unter **☰ ➔ Einstellungen ➔ 🤖 KI-Modell ➔ Sprache der KI-Ergebnisse** je Profil fest, in welcher Sprache die KI schreibt: „Wie Oberfläche“ (Standard), „Wie die Dokumente“ (erkennt die Sprachen der Oberfläche an typischen Füllwörtern; ist das unsicher, gilt die Oberfläche) oder fest eine Sprache der Oberfläche. Neue Ergebnisse entstehen in dieser Sprache, vorhandene behalten ihre – auch wenn Sie sie ergänzen. Exporte erscheinen in der Sprache des jeweiligen Ergebnisses; weicht sie von der Oberfläche ab, zeigen Listen und Kopfzeilen ein Kennzeichen wie „EN“. Audio-Beiträge und Videos werden in ihrer Sprache vorgelesen; die Systemstimme braucht dafür eine installierte Stimme der Sprache (StudyScope zeigt an, wenn sie fehlt), eine selbst gewählte Stimme gilt je Sprache.

## 🔎 Websuche (optional)

Im Chat kann StudyScope zusätzlich im Internet suchen – nur wenn Sie es je Profil ausdrücklich einschalten. Dafür richten Sie unter **☰ ➔ Einstellungen ➔ 🌐 Websuche** einen Suchdienst ein: **Tavily** (eigener kostenloser Schlüssel mit 1.000 Suchen pro Monat, ohne Kreditkarte) oder eine **SearXNG**-Instanz (eigene bzw. selbst gewählte Adresse, ohne Schlüssel). Danach setzen Sie in der Seitenleiste das Häkchen **„🌐 Auch im Internet suchen“**.

- **Datenschutz:** Ins Internet geht nur die Frage, die Sie selbst eintippen – nie Ihre Dokumente, Auszüge daraus, Dateinamen oder Profilnamen. Fragen aus der Mindmap („Im Chat erklären lassen“) suchen nie im Internet. Der Suchdienst kann Anfragen speichern; Tavily nutzt sie laut Datenschutzerklärung auch zur Verbesserung des Dienstes und kann sie an Suchindizes Dritter weitergeben. Vor dem ersten Einschalten (und nach einem Wechsel des Dienstes) zeigt StudyScope dazu einen Hinweis. Mit lokaler KI (Ollama, LM Studio) entsteht die Antwort mit Websuche nicht mehr vollständig offline.
- **Antwort:** Die KI kennzeichnet Aussagen mit Quellmarken – `[D1]` für Ihre Unterlagen, `[W1]` für Web-Treffer – und die Quellen stehen getrennt unter der Antwort; Web-Quellen öffnen sich per Klick im Browser. Ist der Suchdienst nicht erreichbar oder das Kontingent aufgebraucht, sagt der Chat das und antwortet nur aus den Unterlagen.
- Web-Inhalte werden nicht gespeichert; das Chat-Protokoll nennt nur Titel und Adressen der Quellen.
- **Datentabelle:** Auch beim Erstellen einer Datentabelle kann StudyScope im Internet suchen – über das eigene Häkchen **„🌐 Auch im Internet suchen“** im Formular, jedes Mal ausdrücklich. Ins Internet geht nur der Text im Feld **„Im Internet suchen nach“**. Die Spalte „Quelle“ zeigt Unterlagen und Web getrennt („skript.pdf; Web: Titel“); Titel und Adresse stammen immer aus den Treffern des Suchdienstes. Gespeichert werden nur Titel, Adresse und Abrufdatum der verwendeten Treffer und Ihr Suchtext. „Weitere Zeilen ergänzen“ sucht nur mit eigenem Häkchen. Bei Tavily kostet jede Erstellung mit Häkchen 1 Credit. Mit lokalen Modellen wird der Auftrag durch die Web-Treffer länger (bis zu 8.000 Zeichen) und braucht etwas mehr Zeit.
- **Bericht:** Ebenso im Formular „Neuer Bericht“ (eigenes Häkchen, eigener Suchtext). Aussagen aus dem Internet tragen im Text Marken wie **[W1]**; der Abschnitt **„Quellen aus dem Internet“** nennt Titel, Adresse und Abrufdatum der zitierten Treffer, getrennt von Ihren Unterlagen. Ein Klick auf eine Quelle öffnet sie im Browser. Bei Tavily kostet jeder Bericht mit Häkchen 1 Credit.

## 💻 Offline-Stimme (optional)

Audio-Beiträge und Videos lassen sich auch **ohne Cloud und kostenlos** auf dem eigenen Computer vorlesen und als Audiodatei erzeugen – mit der Offline-Stimme [Piper](https://github.com/OHF-Voice/piper1-gpl). ▶ liest direkt vor (Stück für Stück erzeugt, der erste Ton nach etwa einer Sekunde); die Audiodatei brauchen Sie nur für Export und Bericht. Programm und Stimmen sind nicht im Installationsprogramm enthalten, sondern werden einmalig unter **☰ ➔ Einstellungen ➔ 🔊 Sprachausgabe ➔ Offline-Stimme** heruntergeladen (Programm ca. 11 MB unter Windows bzw. 15 MB unter Linux, je Stimme ca. 63 MB, Ukrainisch 77 MB). Danach wählen Sie im Reiter „Audio“ bzw. „Video“ **„Offline-Stimme“**.

- **Datenschutz:** Der Skripttext verlässt das Gerät nicht. Beim Herunterladen werden nur die Dateien abgerufen (GitHub-Release von StudyScope bzw. Hugging Face); jede Datei wird anhand ihrer SHA-256-Prüfsumme kontrolliert.
- **Stimmen:** je Sprache eine Hauptstimme – Deutsch „Thorsten“, Englisch „Joe“, Spanisch „Davefx“, Niederländisch „Pim“, Schwedisch „NST“, Norwegisch „Talesyntese“, Finnisch „Harri“, Rumänisch „Mihai“, Griechisch „Rapunzelina“, Bulgarisch „Dimitar“, Ukrainisch „Tetiana“ (CC0) sowie Französisch „Siwis“, Italienisch „Paola“, Portugiesisch „Tugão“, Polnisch „Gosia“, Tschechisch „Jirka“, Slowakisch „Lili“, Ungarisch „Anna“, Slowenisch „Artur“, Russisch „Dmitri“, Arabisch „ClArTTS“ (CC BY 4.0, Namensnennung in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)). Eine zweite Stimme für den Podcast gibt es auf Deutsch, Englisch, Französisch, Spanisch, Niederländisch, Polnisch, Schwedisch, Norwegisch, Tschechisch, Ungarisch, Ukrainisch und Russisch: Sind beide installiert, sprechen Moderatorin und Experte mit verschiedenen Stimmen, sonst mit derselben. Für Dänisch, Kroatisch, Chinesisch und Japanisch gibt es keine Offline-Stimme – dort Systemstimme oder Gemini TTS. Vorgelesen wird in der Sprache des Beitrags.
- **Windows:** Das Programm braucht die Microsoft-Visual-C++-Laufzeit (x64). Fehlt sie, zeigt StudyScope einen Knopf zum offiziellen Installer von Microsoft.
- **Linux (x64):** Ubuntu 22.04, Debian 12, Fedora 35 oder neuer (glibc 2.34); auf älteren Systemen nennt StudyScope den Grund und lädt nichts herunter. Programm ca. 15 MB. Abgespielt wird über GStreamer, das WebKitGTK unter Ubuntu/Debian schon mitbringt.
- **Speicherort:** Windows `%LOCALAPPDATA%\StudyScope\Piper` (nicht im servergespeicherten Profil), Linux `~/.local/share/StudyScope-data/Piper`. „Entfernen“ in den Einstellungen löscht Programm bzw. Stimme; die Deinstallation entfernt den Ordner nur zusammen mit „Profile und Einstellungen mitlöschen“.
- **Lizenzen:** Piper (piper1-gpl) steht unter GPL-3.0 und läuft als eigenes Programm; StudyScope bleibt Apache-2.0. Einzelheiten in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

## ⚙️ KI-Einrichtung

Öffnen Sie in StudyScope oben links das Menü **☰ ➔ Einstellungen ➔ KI-Modell**:

- **Lokale Modelle (Ollama / LM Studio):**
  Starten Sie Ihre lokale Instanz (z. B. Port `11434` oder `1234`), wählen Sie im Menü den entsprechenden Provider und klicken Sie auf *Modelle suchen*.
- **Cloud-Modelle (OpenAI / Gemini / Mistral):**
  Wählen Sie den Anbieter aus, tragen Sie Ihren API-Schlüssel ein, rufen Sie die Modelle online ab und wählen Sie eines aus. „Speichern & Verbinden“ meldet einen abgelehnten Schlüssel oder eine Störung des Dienstes.
- **Benutzerdefiniert:**
  Geben Sie Ihre individuelle Base-URL (z. B. `https://api.groq.com/openai/v1`), den Modellnamen und optional Ihren Bearer-Token/API-Key ein.

### 🔑 Wo liegen meine Schlüssel?

API-Schlüssel (KI-Anbieter, Gemini TTS, Tavily) speichert StudyScope in Ihren Benutzerdaten: unter Windows in `%APPDATA%\StudyScope\`, unter Linux in `~/.config/StudyScope/` (Datei `config.json` und je Profil `Profiles\<Profil>.json`). Sie gehen nie an andere Stellen als an den jeweiligen Dienst.

- **Windows:** Die Schlüssel werden verschlüsselt und an Ihr Windows-Konto gebunden gespeichert. Wer die Dateien auf einen anderen Computer oder in ein anderes Konto kopiert, kann sie dort nicht lesen. Vor Programmen, die unter Ihrem eigenen Konto laufen, schützt das nicht.
- **Linux:** Die Schlüssel werden verschlüsselt gespeichert; den Schlüssel dazu verwahrt der Schlüsselbund Ihres Linux-Kontos (z. B. GNOME-Schlüsselbund oder KWallet, im Standard-Schlüsselbund). Wer nur die Dateien kopiert, kann sie nicht lesen. Ist der Schlüsselbund gesperrt, bleiben die Schlüssel erhalten: StudyScope fragt beim Start nie, sondern erst, wenn Sie speichern, eine Frage stellen oder die Verbindung testen; abbrechen können Sie im Entsperr-Fenster des Schlüsselbunds. Bleibt er gesperrt, wird ein neu eingetragener Schlüssel nicht gespeichert – nie schwächer geschützt. Ohne Schlüsselbund-Dienst oder ohne Standard-Schlüsselbund werden Schlüssel wie bisher nur verschleiert gespeichert; die Einstellungen weisen darauf hin. Vor Programmen, die unter Ihrem eigenen Konto laufen, schützt das nicht. Geprüft mit dem GNOME-Schlüsselbund; andere Dienste nach dem Secret-Service-Standard (z. B. KWallet) sollten ebenso funktionieren.
- **Anderer Computer oder anderes Konto:** Kann StudyScope einen gespeicherten Schlüssel nicht lesen, steht in den Einstellungen „Bitte tragen Sie ihn neu ein“. Der alte Wert bleibt gespeichert, bis Sie einen neuen eintragen oder „Gespeicherten Schlüssel entfernen“ wählen – zurück auf dem alten Computer funktioniert er wieder.
- **Update von 1.2.0 bzw. (Linux) von 1.3.0:** Beim ersten Start schützt StudyScope vorhandene Schlüssel neu – unter Linux nur, wenn der Schlüsselbund ohne Rückfrage bereitsteht. Vorher legt es eine Sicherung mit den bisherigen Dateien an – unter Windows `%APPDATA%\StudyScope\Backup\keys-1.2-<Datum>.zip`, unter Linux `~/.config/StudyScope/Backup/keys-1.2-<Datum>.zip`; sie wird nach 30 Tagen automatisch gelöscht. „1.2“ im Dateinamen steht für das bisherige Schlüsselformat (aus 1.2), nicht für die App-Version – die Sicherung heißt auch beim Update von 1.3.0 so.
- **Zurück auf eine ältere Version:** Sie kann die neu geschützten Schlüssel nicht lesen (1.2.0 unter Windows, 1.3.0 unter Linux) – tragen Sie sie dort neu ein. Alternativ lassen sich innerhalb von 30 Tagen `config.json` und die Profile aus der Sicherung zurückkopieren (bei mehreren Sicherungen die älteste); danach geänderte Einstellungen und Dokumentlisten gehen dabei verloren.
- **Deinstallation:** Benutzerdaten und damit die Schlüssel bleiben erhalten, außer Sie wählen „Profile und Einstellungen mitlöschen“; unter Linux entfernt das Setup dann auch den Eintrag „StudyScope – Schutz gespeicherter API-Schlüssel“ aus dem Schlüsselbund (bei gesperrtem Schlüsselbund bleibt er stehen, mit Hinweis).

---

## ❤️ StudyScope unterstützen

StudyScope ist freie Open-Source-Software unter der [Apache License 2.0](LICENSE) und bleibt kostenlos – ohne Werbung, ohne Abo und ohne Funktionen, die erst nach einer Spende freigeschaltet werden. Wenn Ihnen StudyScope beim Lernen hilft, freue ich mich über eine freiwillige Unterstützung:

**[❤ Spenden über PayPal](https://www.paypal.com/ncp/payment/JS8K7QTNVQGN8)** – auch mit Karte, ohne PayPal-Konto.

**[☕ Spenden über Ko-fi](https://ko-fi.com/alexforchheimgmail)** – einmalig oder monatlich.

In der App finden Sie unter **☰ ➔ Hilfe ➔ StudyScope unterstützen** dieselben Links und zusätzlich die Bankverbindung für eine SEPA-Überweisung (mit Kopieren-Knopf). Eine Spendenquittung kann ich nicht ausstellen; StudyScope ist kein gemeinnütziger Verein. Genauso willkommen sind Fehlerberichte und Ideen über die [Issues](https://github.com/Schwitalla-Alex/StudyScope/issues).

---

## 🛠️ Für Entwickler

### Voraussetzungen
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (oder neuer)
- Visual Studio 2022 / VS Code / JetBrains Rider
- Unter Linux zusätzlich WebKitGTK 4.1, GTK 3 und libnotify (benötigt von Photino 4 für die Oberfläche) sowie ICU (benötigt von .NET), z. B. unter Ubuntu 26.04:
  ```bash
  sudo apt install libwebkit2gtk-4.1-0 libgtk-3-0t64 libnotify4 libicu78
  ```
  Für den MP4-Export (Folienbilder mit SkiaSharp) zusätzlich fontconfig (`libfontconfig1`, mit GTK meist schon vorhanden); optional `ffmpeg` für MP4/MP3. Eine Emoji-Schrift wie `fonts-noto-color-emoji` wird für die ganze Oberfläche empfohlen: Reiter, Knöpfe und Listen zeigen ihre Symbole als Emojis, ohne Emoji-Schrift erscheinen dort (und auf den MP4-Folien) Kästchen; Ubuntu Desktop bringt sie mit, Minimal- und WSL-Systeme nicht, `install.sh` weist darauf hin. Für Arabisch (Oberfläche, Inhalte, MP4-Folien) eine Schrift mit arabischen Buchstaben, z. B. `fonts-noto-core` (Noto Sans/Naskh Arabic); `install.sh` weist darauf hin, wenn keine gefunden wird. Für Chinesisch und Japanisch ebenso eine CJK-Schrift, z. B. `fonts-noto-cjk` (Noto Sans CJK SC/JP).
  Das ICU-Paket trägt die Versionsnummer im Namen und unterscheidet sich je nach Ubuntu-Version (Ubuntu 24.04: `libicu74`, Ubuntu 26.04: `libicu78`). Den passenden Namen zeigt `apt-cache search --names-only '^libicu[0-9]+$'`.

### Quellcode ausführen
```bash
# Repository klonen
git clone https://github.com/Schwitalla-Alex/StudyScope.git
cd StudyScope

# Abhängigkeiten wiederherstellen
dotnet restore

# Anwendung starten
dotnet run --project StudyScope.UI
```

### Installationsprogramm bauen
```bash
# Windows (PowerShell) – setup.exe und/oder Linux-Paket nach artifacts/
.\build\build-setup.ps1 -Runtime all

# Linux
./build/build-setup.sh all
```
Mit `-OutputDirectory <ordner>` (PowerShell) bzw. der Umgebungsvariable `STUDYSCOPE_ARTIFACTS_DIR=<ordner>` landen die Pakete in einem anderen Ordner; vorhandene Dateien in `artifacts/` bleiben dann unberührt.

### Automatische Prüfungen (CI)
Jeder Pull Request nach `master` und jeder Push auf `master` wird mit GitHub Actions unter Windows und Linux gebaut und getestet (inklusive der Tests mit echtem ffmpeg und SkiaSharp). Nach dem Merge auf `master` entstehen zusätzlich die Installationspakete als Download (Reiter **Actions** › Lauf › *Artifacts*, 7 Tage aufbewahrt).

### Release erstellen
Version in `Directory.Build.props` anheben und den Abschnitt `## [<Version>]` in `CHANGELOG.md` ergänzen (per Pull Request). Nach dem Merge auf `master` einen Tag `v<Version>` setzen und pushen – der Workflow `release.yml` prüft Tag, Version und CHANGELOG, baut und testet, erzeugt setup.exe, linux-x64.tar.gz und Prüfsummen und legt ein GitHub-Release als **Entwurf** an, das von Hand veröffentlicht wird.
