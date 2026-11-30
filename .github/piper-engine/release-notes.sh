#!/usr/bin/env bash
# Release-Text der Piper-Engine (deutsch/englisch) mit Prüfsummen. Aufruf: release-notes.sh <dist-dir>
# Umgebung: PIPER_RELEASE, PIPER_FILE_VERSION, PIPER_BASE_TAG, PIPER_COMMIT, ESPEAK_COMMIT, OPENJTALK_COMMIT,
#           ORT_VERSION, ESPEAK_LANGUAGES
set -euo pipefail
dist="$1"

cat <<EOF
Programm für die **Offline-Stimme** von StudyScope (Sprachausgabe ohne Cloud). StudyScope lädt es bei Bedarf selbst
herunter und prüft die Prüfsumme – von Hand muss hier nichts installiert werden.
Program for StudyScope's **offline voice** (text-to-speech without the cloud). StudyScope downloads it on demand and
verifies its checksum – nothing needs to be installed by hand.

> Dies ist kein StudyScope-Release. Die App selbst gibt es unter „Latest“.
> This is not a StudyScope release. Get the app from the "Latest" release.

### Stand / Version
piper1-gpl **Upstream-main nach ${PIPER_BASE_TAG}**, Commit [\`${PIPER_COMMIT:0:7}\`](https://github.com/OHF-Voice/piper1-gpl/tree/${PIPER_COMMIT}) – kein offizielles Release.
Enthält gegenüber ${PIPER_BASE_TAG} vier Korrekturen (Diphthonge in Stimmen wie thorsten/kerstin/joe, MSVC 14.52,
espeak-ng-Datenpfad über 160 Byte, onnxruntime aus NuGet mit Prüfsumme); Einzelheiten in \`SOURCE.md\` im Paket.
Upstream main after ${PIPER_BASE_TAG} – not an official release; contains four fixes, see \`SOURCE.md\`.

### Inhalt / Contents
- piper1-gpl (\`piper_exe\`), unverändert gebaut / built without changes – **GPL-3.0**
- espeak-ng [\`${ESPEAK_COMMIT:0:7}\`](https://github.com/espeak-ng/espeak-ng/tree/${ESPEAK_COMMIT}), Sprachdaten nur / language data only: ${ESPEAK_LANGUAGES} – **GPL-3.0**
- open_jtalk [\`${OPENJTALK_COMMIT:0:7}\`](https://github.com/tsukumijima/open_jtalk/tree/${OPENJTALK_COMMIT}) (in der Bibliothek, japanisches Frontend) – **BSD u. a.**
- onnxruntime ${ORT_VERSION} (NuGet Microsoft.ML.OnnxRuntime) – **MIT**
- Lizenztexte im Paket unter \`COPYING\` und \`licenses/\`, Herkunft in \`SOURCE.md\`.
- Vollständiger Quellcode / complete corresponding source: \`piper-engine-${PIPER_FILE_VERSION}-source.tar.gz\`

StudyScope startet das Programm als eigenen Prozess und steht weiter unter Apache-2.0.
Windows: benötigt die Microsoft-Visual-C++-Laufzeit (x64), nicht im Paket. / requires the Microsoft Visual C++ runtime (x64), not included.

### Prüfsummen / Checksums (SHA-256)
\`\`\`
$(cat "$dist/SHA256SUMS.txt")
\`\`\`
EOF
