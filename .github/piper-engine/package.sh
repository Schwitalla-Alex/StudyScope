#!/usr/bin/env bash
# Stellt das Engine-Paket der Offline-Stimme zusammen (Programm, Bibliotheken, Sprachdaten, Lizenzen, SOURCE.md).
# Aufruf: package.sh <rid> <install-dir> <ort-dir> <espeak-source-dir> <openjtalk-source-dir> <upstream-dir> <ausgabe-dir>
#   rid                  win-x64 | linux-x64
#   install-dir          Ergebnis von „cmake --install“ des Upstream-Projekts (libpiper)
#   ort-dir              entpacktes onnxruntime (lib/, LICENSE, ThirdPartyNotices.txt)
#   espeak-source-dir    Quellbaum von espeak-ng aus dem Bau (für die Lizenzdateien)
#   openjtalk-source-dir Quellbaum von open_jtalk aus dem Bau (für die Lizenzdateien)
#   upstream-dir         Checkout von piper1-gpl
#   ausgabe-dir          hier entsteht piper/ mit dem fertigen Inhalt
# Umgebung: PIPER_VERSION, PIPER_BASE_TAG, PIPER_COMMIT, PIPER_RELEASE, PIPER_FILE_VERSION, ESPEAK_COMMIT,
#           OPENJTALK_COMMIT, ORT_VERSION, ESPEAK_LANGUAGES („de en fr …“, Namen der espeak-Wörterbücher), GITHUB_REPOSITORY
set -euo pipefail

rid="$1"; install="$2"; ort="$3"; espeak_src="$4"; openjtalk_src="$5"; upstream="$6"; out="$7"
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

# Lizenzen aller Teile, die im Programm stecken
cp "$upstream/COPYING" "$pkg/COPYING"
cp "$upstream/COPYING" "$pkg/licenses/piper1-gpl-COPYING.txt"
for f in "$upstream"/licenses/*; do
  [ -f "$f" ] && cp "$f" "$pkg/licenses/piper1-gpl-$(basename "$f").txt"
done
for f in "$espeak_src"/COPYING*; do
  [ -f "$f" ] && cp "$f" "$pkg/licenses/espeak-ng-$(basename "$f").txt"
done
[ -f "$pkg/licenses/espeak-ng-COPYING.txt" ] || { echo "::error::Lizenz von espeak-ng fehlt" >&2; exit 1; }
found_ojt=0
while IFS= read -r f; do
  rel=${f#"$openjtalk_src"/}
  cp "$f" "$pkg/licenses/open_jtalk-$(printf '%s' "$rel" | tr '/' '-').txt"
  found_ojt=1
done < <(find "$openjtalk_src" -maxdepth 3 -type f \( -iname 'COPYING*' -o -iname 'LICENSE*' \) | sort)
[ "$found_ojt" = 1 ] || { echo "::error::Lizenz von open_jtalk fehlt" >&2; exit 1; }
cp "$ort/LICENSE" "$pkg/licenses/onnxruntime-LICENSE.txt"
cp "$ort/ThirdPartyNotices.txt" "$pkg/licenses/onnxruntime-ThirdPartyNotices.txt"

repo_url="https://github.com/${GITHUB_REPOSITORY:-Schwitalla-Alex/StudyScope}"
release_tag="piper-engine-${PIPER_RELEASE}"
short=${PIPER_COMMIT:0:7}
cat > "$pkg/SOURCE.md" <<EOF
# Piper-Engine ${PIPER_RELEASE} für StudyScope ($rid)

Dieses Paket enthält das Kommandozeilenprogramm von Piper (piper1-gpl) für die Offline-Stimme von StudyScope.
StudyScope startet es als eigenen Prozess; StudyScope selbst steht unter der Apache-2.0-Lizenz.
This package contains the Piper command-line program (piper1-gpl) used by StudyScope's offline voice.
StudyScope runs it as a separate process; StudyScope itself is licensed under Apache-2.0.

## Stand / Version

**Upstream-main nach ${PIPER_BASE_TAG}**, Commit \`${PIPER_COMMIT}\` (19.11.2026) – kein offizielles Release.
Gegenüber ${PIPER_BASE_TAG} enthält dieser Stand vier Korrekturen, ohne die das Programm für StudyScope nicht taugt:
**Upstream main after ${PIPER_BASE_TAG}**, commit \`${short}\` – not an official release. It contains four fixes:

1. \`410ca11\`/\`d6f6345\` – Mehrzeichen-Phoneme (Diphthonge wie „aɪ“) wurden auf den ersten Vokal gelegt; Stimmen
   mit Diphthongen (z. B. thorsten, kerstin, joe) sprachen falsche Laute. / multi-codepoint phonemes (diphthongs) no
   longer fold onto their first vowel.
2. \`80406f1\` – espeak-ng-Compat-Header für MSVC 14.52 (Visual Studio 2026). / espeak-ng compat headers for MSVC 14.52.
3. \`7efddae\` – Pfad zu \`espeak-ng-data\` über 160 Byte wurde abgeschnitten. / espeak-ng data paths longer than
   160 bytes were truncated.
4. \`a91c595\` – onnxruntime aus dem NuGet-Paket mit fester Prüfsumme. / onnxruntime from NuGet with a pinned SHA-256.

## Bestandteile / Components

| Teil / Part | Lizenz / License | Quelle / Source |
|---|---|---|
| piper1-gpl ${short} (\`piper_exe\`, \`piper\`-Bibliothek) | GPL-3.0 (\`COPYING\`) | https://github.com/OHF-Voice/piper1-gpl/tree/${PIPER_COMMIT} |
| espeak-ng (statisch in der \`piper\`-Bibliothek, \`espeak-ng-data\`) | GPL-3.0 und weitere (\`licenses/espeak-ng-*\`) | https://github.com/espeak-ng/espeak-ng/tree/${ESPEAK_COMMIT} |
| open_jtalk (statisch in der \`piper\`-Bibliothek, japanisches Frontend) | BSD u. a. (\`licenses/open_jtalk-*\`) | https://github.com/tsukumijima/open_jtalk/tree/${OPENJTALK_COMMIT} |
| onnxruntime ${ORT_VERSION} | MIT (\`licenses/onnxruntime-*\`) | NuGet-Paket Microsoft.ML.OnnxRuntime ${ORT_VERSION} |

\`espeak-ng-data\` enthält nur die Wörterbücher für: ${ESPEAK_LANGUAGES}.
\`espeak-ng-data\` only contains the dictionaries for: ${ESPEAK_LANGUAGES}.

## Quellcode / Corresponding source

Der vollständige Quellcode (piper1-gpl, espeak-ng und open_jtalk auf den oben genannten Commits sowie die
Bauanleitung) liegt im selben Release als \`piper-engine-${PIPER_FILE_VERSION}-source.tar.gz\`:
The complete corresponding source (piper1-gpl, espeak-ng and open_jtalk at the commits above plus the build scripts)
is in the same release as \`piper-engine-${PIPER_FILE_VERSION}-source.tar.gz\`:
${repo_url}/releases/tag/${release_tag}

Gebaut ohne Änderungen am Quellcode mit dem Workflow \`.github/workflows/piper-engine.yml\` von StudyScope
(CMake, Release). / Built without source changes by StudyScope's workflow \`.github/workflows/piper-engine.yml\`.

## Hinweise / Notes

- Windows: Die Dateien brauchen die Microsoft-Visual-C++-Laufzeit (Visual C++ Redistributable v14, x64); sie ist
  nicht im Paket enthalten. / Windows: requires the Microsoft Visual C++ runtime (v14, x64), not included.
- Aufruf / usage: \`piper_exe --espeak_data <ordner>/espeak-ng-data -m <stimme>.onnx -f <ausgabe>.wav\` (Text über stdin).
EOF

echo "Paketinhalt:"
(cd "$pkg" && find . -maxdepth 1 | sort)
ls "$pkg/licenses"
du -sh "$pkg" "$data"
echo "Wörterbücher (Bytes):"
(cd "$data" && ls -l -- *_dict | awk '{print $5, $NF}')
