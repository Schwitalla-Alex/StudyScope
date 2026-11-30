#!/usr/bin/env bash
# Baut das Quellarchiv zur Piper-Engine (GPL-3.0 §6: vollständiger Quellcode am selben Ort wie das Programm):
# piper1-gpl und espeak-ng auf den gebauten Commits, dazu Workflow und Skripte von StudyScope.
# Aufruf: source-archive.sh <studyscope-dir> <ausgabe-datei.tar.gz>
# Umgebung: PIPER_VERSION, PIPER_TAG, PIPER_COMMIT, ESPEAK_COMMIT, ORT_VERSION
set -euo pipefail

repo="$1"; out="$2"
work=$(mktemp -d)
root="$work/piper-engine-${PIPER_VERSION:?}-source"
mkdir -p "$root"

clone_at() { # url commit ziel
  git init -q "$3"
  git -C "$3" remote add origin "$1"
  git -C "$3" fetch -q --depth 1 origin "$2"
  git -C "$3" checkout -q FETCH_HEAD
  [ "$(git -C "$3" rev-parse HEAD)" = "$2" ] || { echo "::error::$1: Commit $2 nicht erhalten" >&2; exit 1; }
}

clone_at https://github.com/OHF-Voice/piper1-gpl.git "${PIPER_COMMIT:?}" "$work/piper1-gpl"
clone_at https://github.com/espeak-ng/espeak-ng.git "${ESPEAK_COMMIT:?}" "$work/espeak-ng"

git -C "$work/piper1-gpl" archive --format=tar --prefix=piper1-gpl/ HEAD | tar -x -C "$root"
git -C "$work/espeak-ng" archive --format=tar --prefix=espeak-ng/ HEAD | tar -x -C "$root"

mkdir -p "$root/build-studyscope"
cp "$repo/.github/workflows/piper-engine.yml" "$root/build-studyscope/"
cp "$repo"/.github/piper-engine/*.sh "$root/build-studyscope/"

cat > "$root/README.md" <<EOF
# Quellcode der Piper-Engine ${PIPER_VERSION} für StudyScope / Corresponding source

- \`piper1-gpl/\` – https://github.com/OHF-Voice/piper1-gpl, Tag ${PIPER_TAG}, Commit ${PIPER_COMMIT} (GPL-3.0)
- \`espeak-ng/\` – https://github.com/espeak-ng/espeak-ng, Commit ${ESPEAK_COMMIT} (GPL-3.0; von piper1-gpl beim Bau
  eingebunden, siehe \`piper1-gpl/libpiper/CMakeLists.txt\`)
- \`build-studyscope/\` – Workflow und Skripte, mit denen StudyScope das Programm gebaut hat (ohne Änderungen am Quellcode)
- onnxruntime ${ORT_VERSION} (MIT) ist kein Teil des GPL-Programms; Quelle: NuGet-Paket Microsoft.ML.OnnxRuntime ${ORT_VERSION}.

Bauen / Build: \`cmake -S piper1-gpl/libpiper -B build -DCMAKE_BUILD_TYPE=Release -DONNXRUNTIME_DIR=<onnxruntime>\`,
\`cmake --build build --config Release\`, \`cmake --install build --config Release\` (Details in \`build-studyscope/piper-engine.yml\`).
Der CMake-Bau holt espeak-ng selbst über Git; für einen Bau ohne Netz \`espeak-ng/\` als Quelle angeben.
EOF

tar -czf "$out" -C "$work" "$(basename "$root")"
rm -rf "$work"
ls -l "$out"
