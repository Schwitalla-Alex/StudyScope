#!/usr/bin/env bash
# Prüft das fertige Engine-Paket: je eine deutsche und eine englische Stimme (feste Hugging-Face-Fassung, SHA-256)
# sprechen denselben Lernkarten-Text wie bei der Vorprüfung 7-0b, mit den gekürzten Sprachdaten des Pakets.
# Die Länge der Ausgabe muss in einem engen Bereich liegen: Referenz ist piper1-gpl d82a3ca unter Windows
# (6 Läufe: de 18,07–18,52 s, en 17,69–18,12 s; Grenzen ≈ ±5 % um den Mittelwert). Ein Fehler wie in v1.8.0
# (Diphthonge → zusätzliche falsche Laute, thorsten 23,12 s) fällt damit durch; nur „Datei nicht leer“ reicht nicht.
# Aufruf: smoke-test.sh <paket-dir (enthält piper_exe)> <stimmen-cache-dir>
# Umgebung: VOICES_COMMIT
set -euo pipefail

pkg="$1"; cache="$2"
here="$(cd "$(dirname "$0")" && pwd)"
mkdir -p "$cache"
base="https://huggingface.co/rhasspy/piper-voices/resolve/${VOICES_COMMIT:?}"
py=$(command -v python3 || command -v python)

# Name | Pfad im Repo | SHA-256 .onnx | SHA-256 .onnx.json | Sprache | min s | max s
voices=(
  "de_DE-thorsten-medium|de/de_DE/thorsten/medium|fd270eb3d1ebf91d763f8a0f949b1b1bebdfefaea18c3aaf8577dd34536e064f|e5bb7410dcbbcc0be6f4544f6bc66612b315ab5cb3099ec44bb46d860bc7cca9|de|17.3|19.3"
  "en_US-joe-medium|en/en_US/joe/medium|abf4b998e34045cbd00eaf050de2de620f81ded6eb8b85a24b022a1c2b3f08d2|9b91a652090ffa8a49e36569afa9acc8ead2b3a22a950e8e6ca11914f3e85d56|en|17.0|19.0"
)

declare -A text=(
  [de]="Frage: Was versteht man unter Photosynthese? Antwort: Bei der Photosynthese wandeln grüne Pflanzen mithilfe von Lichtenergie Kohlenstoffdioxid und Wasser in Traubenzucker und Sauerstoff um. Dieser Vorgang findet in den Chloroplasten statt und wurde schon 1779 von Jan Ingenhousz beschrieben."
  [en]="Question: What is photosynthesis? Answer: In photosynthesis, green plants use light energy to convert carbon dioxide and water into glucose and oxygen. This process takes place in the chloroplasts and was first described by Jan Ingenhousz in 1779."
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

failed=0
for v in "${voices[@]}"; do
  IFS='|' read -r name path sha_onnx sha_json lang low high <<< "$v"
  fetch "$base/$path/$name.onnx" "$cache/$name.onnx" "$sha_onnx"
  fetch "$base/$path/$name.onnx.json" "$cache/$name.onnx.json" "$sha_json"
  wav="$cache/$name.wav"
  rm -f "$wav"
  printf '%s\n' "${text[$lang]}" | "$exe" --espeak_data "$pkg/espeak-ng-data" -m "$cache/$name.onnx" -f "$wav" >/dev/null
  if seconds=$("$py" -X utf8 "$here/wav-duration.py" "$wav" "$low" "$high"); then
    echo "$name: $seconds s (erwartet $low–$high s) – in Ordnung"
  else
    echo "::error::$name: gesprochener Testsatz ${seconds:-?} s, erwartet $low–$high s (falsche Laute oder fehlende Wörter?)" >&2
    failed=1
  fi
done
[ "$failed" = 0 ] || exit 1
echo "Probelauf bestanden."
