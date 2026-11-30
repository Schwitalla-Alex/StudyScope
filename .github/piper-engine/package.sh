#!/usr/bin/env bash
# Stellt das Engine-Paket der Offline-Stimme zusammen (Programm, Bibliotheken, Sprachdaten, Lizenzen, SOURCE.md).
# Aufruf: package.sh <rid> <install-dir> <ort-dir> <espeak-source-dir> <upstream-dir> <ausgabe-dir>
#   rid                win-x64 | linux-x64
#   install-dir        Ergebnis von „cmake --install“ des Upstream-Projekts (libpiper)
#   ort-dir            entpacktes onnxruntime (lib/, LICENSE, ThirdPartyNotices.txt)
#   espeak-source-dir  Quellbaum von espeak-ng aus dem Bau (für die Lizenzdateien)
#   upstream-dir       Checkout von piper1-gpl
#   ausgabe-dir        hier entsteht piper/ mit dem fertigen Inhalt
# Umgebung: PIPER_VERSION, PIPER_TAG, PIPER_COMMIT, ESPEAK_COMMIT, ORT_VERSION, ESPEAK_LANGUAGES („de en“),
#           GITHUB_REPOSITORY (für den Verweis auf das Quellarchiv)
set -euo pipefail

rid="$1"; install="$2"; ort="$3"; espeak_src="$4"; upstream="$5"; out="$6"
pkg="$out/piper"
rm -rf "$pkg"
mkdir -p "$pkg/licenses"

# Genau eine Datei finden, sonst abbrechen (keine stillen Teilpakete)
one() {
  local found
  found=$(find "$1" -type f -name "$2" | head -n 2)
  if [ -z "$found" ] || [ "$(printf '%s\n' "$found" | wc -l)" -ne 1 ]; then
    echo "::error::$2 nicht eindeutig in $1 gefunden" >&2
    exit 1
  fi
  printf '%s' "$found"
}

case "$rid" in
  win-x64)
    cp "$(one "$install" piper_exe.exe)" "$pkg/"
    cp "$(one "$install" piper.dll)" "$pkg/"
    cp "$ort/lib/onnxruntime.dll" "$ort/lib/onnxruntime_providers_shared.dll" "$pkg/"
    ;;
  linux-x64)
    cp "$(one "$install" piper_exe)" "$pkg/"
    cp "$(one "$install" libpiper.so)" "$pkg/"
    # onnxruntime unter dem Namen, den die Bibliothek als SONAME einträgt (sonst findet der Lader sie nicht)
    soname=$(readelf -d "$ort/lib/libonnxruntime.so" | sed -n 's/.*Library soname: \[\(.*\)\].*/\1/p')
    cp "$ort/lib/libonnxruntime.so" "$pkg/${soname:-libonnxruntime.so}"
    cp "$ort/lib/libonnxruntime_providers_shared.so" "$pkg/"
    chmod 755 "$pkg/piper_exe"
    ;;
  *)
    echo "::error::Unbekannte Plattform $rid" >&2; exit 1 ;;
esac

# Sprachdaten von espeak-ng: gemeinsame Dateien und Verzeichnisse vollständig, Wörterbücher nur für ESPEAK_LANGUAGES.
# Weitere Sprachen: Kürzel in ESPEAK_LANGUAGES ergänzen (zusammen mit StudyScope.Core/Languages/<sprache>/).
data_src="$install/share/espeak-ng-data"
[ -f "$data_src/phontab" ] || { echo "::error::espeak-ng-data fehlt unter $data_src" >&2; exit 1; }
data="$pkg/espeak-ng-data"
mkdir -p "$data"
for entry in "$data_src"/*; do
  name=$(basename "$entry")
  case "$name" in
    *_dict) ;;
    *) cp -R "$entry" "$data/" ;;
  esac
done
for lang in ${ESPEAK_LANGUAGES:?}; do
  [ -f "$data_src/${lang}_dict" ] || { echo "::error::Wörterbuch ${lang}_dict fehlt" >&2; exit 1; }
  cp "$data_src/${lang}_dict" "$data/"
done

# Lizenzen
cp "$upstream/COPYING" "$pkg/COPYING"
cp "$upstream/COPYING" "$pkg/licenses/piper1-gpl-COPYING.txt"
for f in "$upstream"/licenses/*; do
  [ -f "$f" ] && cp "$f" "$pkg/licenses/piper1-gpl-$(basename "$f").txt"
done
for f in "$espeak_src"/COPYING*; do
  [ -f "$f" ] && cp "$f" "$pkg/licenses/espeak-ng-$(basename "$f").txt"
done
[ -f "$pkg/licenses/espeak-ng-COPYING.txt" ] || { echo "::error::Lizenz von espeak-ng fehlt" >&2; exit 1; }
cp "$ort/LICENSE" "$pkg/licenses/onnxruntime-LICENSE.txt"
cp "$ort/ThirdPartyNotices.txt" "$pkg/licenses/onnxruntime-ThirdPartyNotices.txt"

repo_url="https://github.com/${GITHUB_REPOSITORY:-Schwitalla-Alex/StudyScope}"
release_tag="piper-engine-${PIPER_VERSION}"
cat > "$pkg/SOURCE.md" <<EOF
# Piper-Engine ${PIPER_VERSION} für StudyScope ($rid)

Dieses Paket enthält das Kommandozeilenprogramm von Piper (piper1-gpl) für die Offline-Stimme von StudyScope.
StudyScope startet es als eigenen Prozess; StudyScope selbst steht unter der Apache-2.0-Lizenz.
This package contains the Piper command-line program (piper1-gpl) used by StudyScope's offline voice.
StudyScope runs it as a separate process; StudyScope itself is licensed under Apache-2.0.

## Bestandteile / Components

| Teil / Part | Lizenz / License | Quelle / Source |
|---|---|---|
| piper1-gpl ${PIPER_TAG} (\`piper_exe\`, \`piper\`-Bibliothek) | GPL-3.0 (\`COPYING\`) | https://github.com/OHF-Voice/piper1-gpl/tree/${PIPER_COMMIT} |
| espeak-ng (statisch in der \`piper\`-Bibliothek, \`espeak-ng-data\`) | GPL-3.0 und weitere (\`licenses/espeak-ng-*\`) | https://github.com/espeak-ng/espeak-ng/tree/${ESPEAK_COMMIT} |
| onnxruntime ${ORT_VERSION} | MIT (\`licenses/onnxruntime-*\`) | NuGet-Paket Microsoft.ML.OnnxRuntime ${ORT_VERSION} |

\`espeak-ng-data\` enthält nur die Wörterbücher für: ${ESPEAK_LANGUAGES}.
\`espeak-ng-data\` only contains the dictionaries for: ${ESPEAK_LANGUAGES}.

## Quellcode / Corresponding source

Der vollständige Quellcode (piper1-gpl und espeak-ng auf den oben genannten Commits sowie die Bauanleitung) liegt im
selben Release als \`piper-engine-${PIPER_VERSION}-source.tar.gz\`:
The complete corresponding source (piper1-gpl and espeak-ng at the commits above plus the build scripts) is in the
same release as \`piper-engine-${PIPER_VERSION}-source.tar.gz\`:
${repo_url}/releases/tag/${release_tag}

Gebaut ohne Änderungen am Quellcode mit dem Workflow \`.github/workflows/piper-engine.yml\` von StudyScope
(CMake, Release). Das Programm wurde unverändert übernommen.
Built without source changes by StudyScope's workflow \`.github/workflows/piper-engine.yml\` (CMake, Release).

## Hinweise / Notes

- Windows: Die Dateien brauchen die Microsoft-Visual-C++-Laufzeit (Visual C++ Redistributable 2015–2022/v14, x64).
- Windows: requires the Microsoft Visual C++ runtime (Visual C++ Redistributable v14, x64).
- Aufruf / usage: \`piper_exe --espeak_data <ordner>/espeak-ng-data -m <stimme>.onnx -f <ausgabe>.wav\` (Text über stdin).
EOF

echo "Paketinhalt:"
(cd "$pkg" && find . -maxdepth 1 | sort)
du -sh "$pkg" "$data"
