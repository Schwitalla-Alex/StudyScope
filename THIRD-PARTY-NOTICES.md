# Fremde Bestandteile / Third-party notices

StudyScope selbst steht unter der [Apache-2.0-Lizenz](LICENSE). Hier stehen fremde Bestandteile, die StudyScope
enthält, mitliefert oder auf Wunsch des Benutzers herunterlädt.
StudyScope itself is licensed under [Apache-2.0](LICENSE). Listed here are third-party components that StudyScope
contains, ships, or downloads at the user's request.

## Im Quellcode enthalten / Included in the source code

| Bestandteil / Component | Lizenz / License | Quelle / Source |
|---|---|---|
| Unicode-Bidi-Algorithmus (UAX #9) aus Topten.RichTextKit, Commit `3fd04bc` – `Bidi`, `BidiData` und Hilfsklassen samt Zeichenklassen-Tabelle, unter `StudyScope.Infrastructure/ThirdParty/RichTextKit` (Typen `internal`, sonst unverändert; Lizenztext dort in `LICENSE`) / Unicode bidi algorithm from Topten.RichTextKit (types made internal, otherwise unchanged) | Apache-2.0 | https://github.com/toptensoftware/RichTextKit |

Für den MP4-Export nutzt StudyScope außerdem die NuGet-Pakete SkiaSharp, SkiaSharp.HarfBuzz und HarfBuzzSharp (MIT,
https://github.com/mono/SkiaSharp) mit den nativen Bibliotheken von Skia (BSD-3-Clause) und HarfBuzz („Old MIT“).
For the MP4 export StudyScope also uses the NuGet packages SkiaSharp, SkiaSharp.HarfBuzz and HarfBuzzSharp (MIT) with the
native Skia (BSD-3-Clause) and HarfBuzz ("Old MIT") libraries.

## Mitgelieferte Pakete / Packages shipped with StudyScope

| Bestandteil / Component | Lizenz / License | Quelle / Source |
|---|---|---|
| .NET-Laufzeit / .NET runtime | MIT; einzelne Windows-Dateien (z. B. `coreclr.dll`) / some Windows files: Microsoft .NET Library License | https://github.com/dotnet/core/blob/main/license-information.md |
| Photino.Blazor, Photino.NET, Photino.Native | Apache-2.0 | https://github.com/tryphotino |
| WebView2 Loader (Windows) | BSD-3-Clause (Microsoft) | https://www.nuget.org/packages/Microsoft.Web.WebView2 |
| PdfPig | Apache-2.0 | https://github.com/UglyToad/PdfPig |
| MessageFormat 8.0.0 (Commit `dae6f0b`) | MIT, siehe unten / see below | https://github.com/jeffijoe/messageformat.net |
| Tmds.DBus.Protocol | MIT | https://github.com/tmds/Tmds.DBus |

Das NuGet-Paket MessageFormat nennt selbst keine Lizenz; sie steht im Quellcode desselben Commits:
The MessageFormat package itself states no license; it is in the source code of the same commit:

```text
The MIT License (MIT)

Copyright (c) 2014 Jeff Hansen

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Offline-Stimme (Piper) / Offline voice (Piper)

Nur nach ausdrücklichem Klick unter **Einstellungen › Sprachausgabe › Offline-Stimme** heruntergeladen, jede Datei mit
fester Adresse und SHA-256-Prüfsumme. Gespeichert im lokalen Datenordner (Windows `%LOCALAPPDATA%\StudyScope\Piper`,
Linux `~/.local/share/StudyScope-data/Piper`).
StudyScope startet das Programm als **eigenen Prozess**; es wird nicht in StudyScope eingebunden.
Downloaded only after an explicit click in **Settings › Text-to-speech › Offline voice**, each file from a fixed address
with a SHA-256 checksum, and run as a **separate process**.

### Programm / Program

Release [`piper-engine-1.8.0+d82a3ca.3`](https://github.com/Schwitalla-Alex/StudyScope/releases/tag/piper-engine-1.8.0%2Bd82a3ca.3)
von StudyScope (`…-win-x64.zip`, `…-linux-x64.tar.gz`), gebaut ohne Änderungen am Quellcode mit
[`.github/workflows/piper-engine.yml`](.github/workflows/piper-engine.yml) – Linux auf Ubuntu 22.04 (läuft ab glibc 2.34).
Lizenztexte stehen im Paket unter `COPYING` und `licenses/`, der vollständige Quellcode als
`piper-engine-1.8.0-d82a3ca.3-source.tar.gz` im selben Release. Die espeak-ng-Sprachdaten umfassen die Wörterbücher für
de, en, fr, es, it, pt, nl, pl, sv, da, no, fi, cs, sk, hu, ro, el, bg, hr, sl, uk, ru und ar.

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
| `fr_FR-siwis-medium` | Français | CC BY 4.0 | SIWIS French Speech Synthesis Database (University of Edinburgh), CC BY 4.0, https://datashare.is.ed.ac.uk/handle/10283/2353; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `es_ES-davefx-medium` | Español | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets |
| `it_IT-paola-medium` | Italiano | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `pt_PT-tugao-medium` | Português | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `nl_NL-pim-medium` | Nederlands | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets |
| `pl_PL-gosia-medium` | Polski | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `sv_SE-nst-medium` | Svenska | CC0 | NST Swedish (Språkbanken, Nasjonalbiblioteket), CC0, https://www.nb.no/sprakbanken/en/resource-catalogue/oai-nb-no-sbr-17/; trainiert von KBLab (Kungliga biblioteket) |
| `no_NO-talesyntese-medium` | Norsk bokmål | CC0 | NST text-to-speech dataset (Språkbanken, Nasjonalbiblioteket), CC0, https://www.nb.no/sbfil/talesyntese/NST-tts-dataset-documentation.pdf (Lizenz laut / license per https://huggingface.co/rhasspy/piper-voices/blob/7d1912925c997866f80a3948d2122926c87a6058/no/no_NO/talesyntese/medium/MODEL_CARD) |
| `fi_FI-harri-medium` | Suomi | CC0 | Finnish Single Speaker Speech Dataset (CC0), https://www.kaggle.com/bryanpark/finnish-single-speaker-speech-dataset |
| `cs_CZ-jirka-medium` | Čeština | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `sk_SK-lili-medium` | Slovenčina | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `hu_HU-anna-medium` | Magyar | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `ro_RO-mihai-medium` | Română | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets |
| `el_GR-rapunzelina-medium` | Ελληνικά | CC0 | Greek Single Speaker Speech Dataset (CC0), https://www.kaggle.com/datasets/bryanpark/greek-single-speaker-speech-dataset |
| `bg_BG-dimitar-medium` | Български | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets |
| `sl_SI-artur-medium` | Slovenščina | CC BY 4.0 | ARTUR Studio TTS (ppisljar), CC BY 4.0, https://huggingface.co/datasets/ppisljar/artur_studio_tts/ |
| `uk_UA-ukrainian_tts-medium` | Українська | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Sprecherin „tetiana“ des Modells ukrainian_tts / speaker “tetiana” |
| `ru_RU-dmitri-medium` | Русский | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `ar_JO-clartts-medium` | العربية | CC BY 4.0 | ClArTTS – Classical Arabic Text-to-Speech Corpus (Hörbuch, ein Sprecher / audiobook, one speaker), CC BY 4.0, https://huggingface.co/datasets/MBZUAI/ClArTTS |

Zweite Stimmen für den Podcast / Second voices for the podcast:

| Stimme / Voice | Sprache / Language | Lizenz / License | Herkunft der Daten / Dataset |
|---|---|---|---|
| `de_DE-kerstin-medium` | Deutsch | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `en_US-kristin-medium` | English | gemeinfrei / public domain | LibriVox (public domain), https://librivox.org; trainiert von / trained by Bryce Beattie, https://brycebeattie.com/files/tts/ (Hörbuch / audiobook) |
| `fr_FR-mls-medium`, Sprecher / speaker „6856“ | Français | CC BY 4.0 | Multilingual LibriSpeech (MLS), CC BY 4.0, http://openslr.org/94/ |
| `es_ES-sharvard-medium`, Sprecherin / speaker „F“ | Español | CC BY 3.0 | Sharvard Corpus (University of Edinburgh), CC BY 3.0, https://datashare.ed.ac.uk/handle/10283/574; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `nl_BE-nathalie-medium` | Nederlands (flämisch / Flemish) | CC BY 4.0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets; Basismodell hifi_tts_92: Hi-Fi TTS (Sprecherin Cori Samuel), CC BY 4.0, https://www.openslr.org/109/ |
| `pl_PL-darkman-medium` | Polski | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets |
| `sv_SE-alma-medium` | Svenska | CC BY 4.0 | NST Swedish (Språkbanken, Nasjonalbiblioteket), https://huggingface.co/yeagersthlm/piper-voice-sv-alma; trainiert von / trained by yeagersthlm |
| `no_NO-nvcc-medium`, Sprecherin / speaker „KON“ | Norsk bokmål | CC0 | NVCC (Språkbanken, Nasjonalbiblioteket), CC0, https://www.nb.no/sprakbanken/en/resource-catalogue/oai-nb-no-sbr-75/ |
| `cs_CZ-kasandra-medium` | Čeština | CC BY 4.0 | Ondřej Šimek, CC BY 4.0, https://huggingface.co/ondrazarici/Cassandra-Kasandra-piper-cz |
| `hu_HU-imre-medium` | Magyar | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets |
| `uk_UA-ukrainian_tts-medium`, Sprecher / speaker „mykyta“ | Українська | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets (dieselben Dateien wie Tetiana / same files as Tetiana) |
| `ru_RU-denis-medium` | Русский | CC0 | OHF-Voice voice-datasets (CC0), https://github.com/OHF-Voice/voice-datasets |

darkman, imre und denis sind vom Basismodell „rdh“ (CC0) feinjustiert, kerstin, nathalie und sharvard vom Basismodell
„hifi_tts_92“ (CC BY 4.0, Namensnennung wie oben), kristin, mls, nvcc, alma und kasandra von Grund auf trainiert. Stimmen
aus Modellen mit mehreren Sprechern (mls, sharvard, nvcc, ukrainian_tts) teilen die Dateien des Modells.
darkman, imre and denis are fine-tuned from the CC0 "rdh" base model, kerstin, nathalie and sharvard from the
"hifi_tts_92" base model (CC BY 4.0, attribution as above), kristin, mls, nvcc, alma and kasandra are trained from
scratch. Voices from multi-speaker models (mls, sharvard, nvcc, ukrainian_tts) share the model's files.

thorsten, joe, davefx, pim, talesyntese, harri, mihai, dimitar und clartts sind vom Basismodell „rdh“ (CC0) feinjustiert, nst, rapunzelina, artur und ukrainian_tts von Grund auf trainiert; siwis, paola, tugão, gosia, jirka, lili, anna und dmitri vom
Basismodell „hifi_tts_92“, das auf dem Datensatz Hi-Fi TTS (CC BY 4.0, Sprecherin Cori Samuel) beruht – diese Stimmen
stehen deshalb hier mit CC BY 4.0 und Namensnennung, auch wenn der Datensatz der Stimme selbst CC0 ist. Aufgenommen
werden nur Stimmen mit Lizenz ohne Einschränkung bzw. mit Namensnennung (CC0, gemeinfrei, CC-BY, MIT).
thorsten, joe, davefx, pim, talesyntese, harri, mihai, dimitar and clartts are fine-tuned from the CC0 "rdh" base model, nst, rapunzelina, artur and ukrainian_tts are trained from scratch; siwis, paola, tugão, gosia, jirka, lili, anna and dmitri from the
"hifi_tts_92" base model, which is based on the Hi-Fi TTS dataset (CC BY 4.0, reader Cori Samuel) – these voices are
therefore listed with CC BY 4.0 and attribution, even where the voice's own dataset is CC0. Only voices with
unrestricted or attribution-only licenses are included.
