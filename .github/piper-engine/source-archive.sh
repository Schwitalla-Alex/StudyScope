#!/usr/bin/env bash
# Baut das Quellarchiv zur Piper-Engine (GPL-3.0 §6: vollständiger Quellcode am selben Ort wie das Programm):
# piper1-gpl, espeak-ng und open_jtalk auf den gebauten Commits, dazu Workflow und Skripte von StudyScope.
# Aufruf: source-archive.sh <studyscope-dir> <ausgabe-datei.tar.gz>
# Umgebung: PIPER_RELEASE, PIPER_FILE_VERSION, PIPER_BASE_TAG, PIPER_COMMIT, ESPEAK_COMMIT, OPENJTALK_COMMIT, ORT_VERSION
set -euo pipefail

repo="$1"; out="$2"
work=$(mktemp -d)
root="$work/piper-engine-${PIPER_FILE_VERSION:?}-source"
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
clone_at https://github.com/tsukumijima/open_jtalk.git "${OPENJTALK_COMMIT:?}" "$work/open_jtalk"

for p in piper1-gpl espeak-ng open_jtalk; do
  git -C "$work/$p" archive --format=tar --prefix="$p/" HEAD | tar -x -C "$root"
done

mkdir -p "$root/build-studyscope"
cp "$repo/.github/workflows/piper-engine.yml" "$root/build-studyscope/"
cp "$repo"/.github/piper-engine/*.sh "$repo"/.github/piper-engine/*.py "$root/build-studyscope/"

cat > "$root/README.md" <<EOF
# Quellcode der Piper-Engine ${PIPER_RELEASE:?} für StudyScope / Corresponding source

- \`piper1-gpl/\` – https://github.com/OHF-Voice/piper1-gpl, Upstream-main nach ${PIPER_BASE_TAG:?}, Commit ${PIPER_COMMIT}
  (GPL-3.0). Kein offizielles Release; enthält gegenüber ${PIPER_BASE_TAG} u. a. die Korrekturen 410ca11/d6f6345,
  80406f1, 7efddae und a91c595 (siehe SOURCE.md im Programmpaket).
- \`espeak-ng/\` – https://github.com/espeak-ng/espeak-ng, Commit ${ESPEAK_COMMIT} (GPL-3.0; von piper1-gpl beim Bau
  eingebunden, siehe \`piper1-gpl/libpiper/CMakeLists.txt\`)
- \`open_jtalk/\` – https://github.com/tsukumijima/open_jtalk, Commit ${OPENJTALK_COMMIT} (BSD u. a.; ebenso eingebunden)
- \`build-studyscope/\` – Workflow und Skripte, mit denen StudyScope das Programm gebaut hat (ohne Änderungen am Quellcode)
- onnxruntime ${ORT_VERSION:?} (MIT) ist kein Teil des GPL-Programms; Quelle: NuGet-Paket Microsoft.ML.OnnxRuntime ${ORT_VERSION}.

Bauen / Build: \`cmake -S piper1-gpl/libpiper -B build -DCMAKE_BUILD_TYPE=Release -DONNXRUNTIME_DIR=<onnxruntime>\`,
\`cmake --build build --config Release\`, \`cmake --install build --config Release\` (Details in \`build-studyscope/piper-engine.yml\`).
Der CMake-Bau holt espeak-ng und open_jtalk selbst über Git; für einen Bau ohne Netz die Ordner hier als Quelle angeben.
EOF

tar -czf "$out" -C "$work" "$(basename "$root")"
rm -rf "$work"
ls -l "$out"
