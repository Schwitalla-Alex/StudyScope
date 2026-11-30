# Fremde Bestandteile / Third-party notices

StudyScope selbst steht unter der [Apache-2.0-Lizenz](LICENSE). Hier stehen Programme und Daten, die StudyScope nicht
mitliefert, aber auf Wunsch des Benutzers herunterlädt und nutzt.
StudyScope itself is licensed under [Apache-2.0](LICENSE). Listed here are programs and data that StudyScope does not
ship, but downloads and uses at the user's request.

## Offline-Stimme (Piper) / Offline voice (Piper)

Nur nach ausdrücklichem Klick unter **Einstellungen › Sprachausgabe › Offline-Stimme** heruntergeladen, jede Datei mit
fester Adresse und SHA-256-Prüfsumme. Gespeichert im lokalen Datenordner (Windows `%LOCALAPPDATA%\StudyScope\Piper`,
Linux `~/.local/share/StudyScope-data/Piper`).
StudyScope startet das Programm als **eigenen Prozess**; es wird nicht in StudyScope eingebunden.
Downloaded only after an explicit click in **Settings › Text-to-speech › Offline voice**, each file from a fixed address
with a SHA-256 checksum, and run as a **separate process**.

### Programm / Program

Release [`piper-engine-1.8.0+d82a3ca.2`](https://github.com/Schwitalla-Alex/StudyScope/releases/tag/piper-engine-1.8.0%2Bd82a3ca.2)
von StudyScope (`…-win-x64.zip`, `…-linux-x64.tar.gz`), gebaut ohne Änderungen am Quellcode mit
[`.github/workflows/piper-engine.yml`](.github/workflows/piper-engine.yml) – Linux auf Ubuntu 22.04 (läuft ab glibc 2.34).
Lizenztexte stehen im Paket unter `COPYING` und `licenses/`, der vollständige Quellcode als
`piper-engine-1.8.0-d82a3ca.2-source.tar.gz` im selben Release.

| Bestandteil / Component | Lizenz / License | Quelle / Source |
|---|---|---|
| piper1-gpl (Upstream-main nach v1.8.0, Commit `d82a3ca`) | GPL-3.0 | https://github.com/OHF-Voice/piper1-gpl |
| espeak-ng (Commit `212928b`), inkl. Sprachdaten `espeak-ng-data` (nur de, en) | GPL-3.0 u. a. | https://github.com/espeak-ng/espeak-ng |
| open_jtalk (Commit `4a1ef70`, japanisches Frontend in der Bibliothek) | BSD u. a. | https://github.com/tsukumijima/open_jtalk |
| onnxruntime 1.22.0 (NuGet `Microsoft.ML.OnnxRuntime`) | MIT | https://github.com/microsoft/onnxruntime |

Unter Windows braucht das Programm die **Microsoft-Visual-C++-Laufzeit (x64)**. Sie ist nicht enthalten; StudyScope
verweist bei Bedarf auf den offiziellen Installer von Microsoft (https://aka.ms/vc14/vc_redist.x64.exe).

### Stimmen / Voices

Von Hugging Face [rhasspy/piper-voices](https://huggingface.co/rhasspy/piper-voices), feste Fassung (Commit
`7d1912925c997866f80a3948d2122926c87a6058`). Zu jeder Stimme wird die `MODEL_CARD` mitgespeichert.

| Stimme / Voice | Sprache / Language | Lizenz / License | Herkunft der Daten / Dataset |
|---|---|---|---|
| `de_DE-thorsten-medium` | Deutsch | CC0 | Thorsten-Voice (Thorsten Müller), https://github.com/thorstenMueller/Thorsten-Voice |
| `en_US-joe-medium` | English | CC0 | OHF-Voice voice-datasets, https://github.com/OHF-Voice/voice-datasets |

Beide Stimmen sind vom Basismodell „rdh“ (CC0) feinjustiert. Aufgenommen werden nur Stimmen mit Lizenz ohne
Einschränkung bzw. mit Namensnennung (CC0, gemeinfrei, CC-BY, MIT).
Both voices are fine-tuned from the CC0 "rdh" base model. Only voices with unrestricted or attribution-only licenses are
included.
