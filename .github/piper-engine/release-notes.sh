#!/usr/bin/env bash
# Release-Text der Piper-Engine (deutsch/englisch) mit Prüfsummen. Aufruf: release-notes.sh <dist-dir>
# Umgebung: PIPER_VERSION, PIPER_TAG, PIPER_COMMIT, ESPEAK_COMMIT, ORT_VERSION, ESPEAK_LANGUAGES
set -euo pipefail
dist="$1"

cat <<EOF
Programm für die **Offline-Stimme** von StudyScope (Sprachausgabe ohne Cloud). StudyScope lädt es bei Bedarf selbst
herunter und prüft die Prüfsumme – von Hand muss hier nichts installiert werden.
Program for StudyScope's **offline voice** (text-to-speech without the cloud). StudyScope downloads it on demand and
verifies its checksum – nothing needs to be installed by hand.

> Dies ist kein StudyScope-Release. Die App selbst gibt es unter „Latest“.
> This is not a StudyScope release. Get the app from the "Latest" release.

### Inhalt / Contents
- piper1-gpl [${PIPER_TAG}](https://github.com/OHF-Voice/piper1-gpl/tree/${PIPER_COMMIT}) (\`piper_exe\`), unverändert gebaut / built without changes – **GPL-3.0**
- espeak-ng [\`${ESPEAK_COMMIT:0:7}\`](https://github.com/espeak-ng/espeak-ng/tree/${ESPEAK_COMMIT}), Sprachdaten nur / language data only: ${ESPEAK_LANGUAGES} – **GPL-3.0**
- onnxruntime ${ORT_VERSION} (NuGet Microsoft.ML.OnnxRuntime) – **MIT**
- Lizenztexte im Paket unter \`COPYING\` und \`licenses/\`, Herkunft in \`SOURCE.md\`.
- Vollständiger Quellcode / complete corresponding source: \`piper-engine-${PIPER_VERSION}-source.tar.gz\`

StudyScope startet das Programm als eigenen Prozess und steht weiter unter Apache-2.0.
Windows: benötigt die Microsoft-Visual-C++-Laufzeit (x64). / requires the Microsoft Visual C++ runtime (x64).

### Prüfsummen / Checksums (SHA-256)
\`\`\`
$(cat "$dist/SHA256SUMS.txt")
\`\`\`
EOF
