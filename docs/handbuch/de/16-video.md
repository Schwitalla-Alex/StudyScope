# Video

Aus einer Präsentation wird ein Erklärvideo: StudyScope zeigt die Folien und liest dazu einen passenden Text vor.

![Ein Video mit Folien und Sprechtexten](video.webp "Ein Video mit Folien und Sprechtexten")

## Ein Video erstellen {#video-erstellen}

1. Öffnen Sie den Reiter {{Tab_Video}} und klicken Sie auf {{Video_New}}.
2. Wählen Sie die Folien:
   - {{Video_ProfilePresentation}} nimmt die Folien aus dem Reiter {{Tab_Presentation}}.
   - {{Video_NewSlidesAi}} macht neue Folien aus den angehakten Dokumenten.
3. Klicken Sie auf {{Video_Generate}}.
4. Klicken Sie auf ▶. {{Video_FullScreen}} zeigt das Video groß.

Unter dem Bild steht zu jeder Folie der Sprechtext. Mit einem Doppelklick ändern Sie ihn. Die Stimme wählen Sie wie bei [Audio](#audio-stimmen).

## Das Video speichern {#video-speichern}

| Knopf | Ergebnis | Braucht ffmpeg |
|---|---|---|
| HTML | Datei für den Browser | nein |
| MP4 | normale Videodatei, läuft überall | ja |
| Text, Markdown | nur die Sprechtexte | nein |

**Damit das gespeicherte Video Ton hat,** erzeugen Sie vorher das Audio:

1. Wählen Sie die Offline-Stimme oder Gemini TTS.
2. Klicken Sie auf {{Video_GenerateAudio}} und bestätigen Sie.
3. Speichern Sie danach das Video.

Mit der Systemstimme können Sie das Video ansehen, aber nur ohne Ton speichern.

## Gut zu wissen {#video-gut-zu-wissen}

- {{taste:Space}} hält das Video an, {{taste:Left}} und {{taste:Right}} wechseln die Folie, {{taste:Esc}} beendet das Vollbild.
- Haben Sie die Präsentation geändert, übernimmt {{Video_RefreshSlides}} die neuen Folien.
- Nach einer Textänderung erzeugt StudyScope nur die geänderten Teile neu.
