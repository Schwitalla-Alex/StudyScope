#!/usr/bin/env bash
# Prüft das fertige Engine-Paket: je eine deutsche und eine englische Stimme (feste Hugging-Face-Fassung, SHA-256)
# sprechen einen kurzen Satz mit den gekürzten Sprachdaten des Pakets.
# Aufruf: smoke-test.sh <paket-dir (enthält piper_exe)> <stimmen-cache-dir>
# Umgebung: VOICES_COMMIT
set -euo pipefail

pkg="$1"; cache="$2"
mkdir -p "$cache"
base="https://huggingface.co/rhasspy/piper-voices/resolve/${VOICES_COMMIT:?}"

# Name | Pfad im Repo | SHA-256 .onnx | SHA-256 .onnx.json
voices=(
  "de_DE-thorsten-medium|de/de_DE/thorsten/medium|fd270eb3d1ebf91d763f8a0f949b1b1bebdfefaea18c3aaf8577dd34536e064f|e5bb7410dcbbcc0be6f4544f6bc66612b315ab5cb3099ec44bb46d860bc7cca9"
  "en_US-joe-medium|en/en_US/joe/medium|abf4b998e34045cbd00eaf050de2de620f81ded6eb8b85a24b022a1c2b3f08d2|9b91a652090ffa8a49e36569afa9acc8ead2b3a22a950e8e6ca11914f3e85d56"
)

fetch() { # url ziel sha256
  if [ -f "$2" ] && echo "$3  $2" | sha256sum -c --status; then return; fi
  curl -fsSL --retry 3 -o "$2.part" "$1"
  echo "$3  $2.part" | sha256sum -c --status || { echo "::error::Prüfsumme falsch: $1" >&2; rm -f "$2.part"; exit 1; }
  mv "$2.part" "$2"
}

exe="$pkg/piper_exe"; [ -f "$exe.exe" ] && exe="$exe.exe"
if [ "$(uname -s)" = "Linux" ]; then
  echo "Bibliotheken (ohne LD_LIBRARY_PATH):"
  ldd "$exe" | tee /tmp/ldd.txt
  if grep -q "not found" /tmp/ldd.txt; then echo "::error::Bibliothek nicht gefunden" >&2; exit 1; fi
fi

declare -A text=(
  [de]="Bei der Photosynthese wandeln Pflanzen Lichtenergie in chemische Energie um."
  [en]="In photosynthesis, plants convert light energy into chemical energy."
)

for v in "${voices[@]}"; do
  IFS='|' read -r name path sha_onnx sha_json <<< "$v"
  fetch "$base/$path/$name.onnx" "$cache/$name.onnx" "$sha_onnx"
  fetch "$base/$path/$name.onnx.json" "$cache/$name.onnx.json" "$sha_json"
  lang="${name%%_*}"
  wav="$cache/$name.wav"
  rm -f "$wav"
  start=$(date +%s.%N)
  printf '%s\n' "${text[$lang]}" | "$exe" --espeak_data "$pkg/espeak-ng-data" -m "$cache/$name.onnx" -f "$wav"
  end=$(date +%s.%N)
  size=$(wc -c < "$wav")
  echo "$name: $size Byte in $(awk -v a="$start" -v b="$end" 'BEGIN { printf "%.2f", b - a }') s"
  # ≈ 4 s Sprache bei 22.050 Hz, 32 Bit → deutlich über 100 kB; weniger heißt: Text wurde nicht gesprochen
  if [ "$size" -lt 100000 ]; then echo "::error::$name: Ausgabe zu klein ($size Byte)" >&2; exit 1; fi
done
echo "Probelauf bestanden."
