#!/usr/bin/env bash
# Wächter für die Linux-Voraussetzungen von StudyScope (Ubuntu 22.04 / Debian 12): Programm und Bibliotheken des
# Engine-Pakets dürfen höchstens GLIBC_<max-glibc> und GLIBCXX_<max-glibcxx> verlangen. Sonst bricht der Bau ab –
# z. B. wenn der Runner auf ein neueres Ubuntu wechselt oder Upstream neuere Funktionen nutzt.
# Liest die Versionsnamen direkt aus den ELF-Dateien (ohne objdump/readelf, damit ein fehlendes Werkzeug den Wächter
# nie still bestehen lässt); findet er für piper_exe keine GLIBC-Version, schlägt er fehl.
# Aufruf: check-glibc.sh <paket-dir> <max-glibc, z. B. 2.35> <max-glibcxx, z. B. 3.4.30>
set -euo pipefail

pkg="$1"; max_glibc="$2"; max_glibcxx="$3"

# Größte in der Datei genannte Version eines Präfixes (GLIBC_2.x bzw. GLIBCXX_3.4.x)
needed() { # datei präfix
  { grep -aoE "$2_[0-9]+(\.[0-9]+)+" "$1" || true; } | sed -E "s/^$2_//" | sort -V | tail -n 1
}

# a <= b (Versionsvergleich)
version_le() { [ "$(printf '%s\n%s\n' "$1" "$2" | sort -V | head -n 1)" = "$1" ]; }

[ -f "$pkg/piper_exe" ] || { echo "::error::$pkg/piper_exe fehlt" >&2; exit 1; }
failed=0
for file in "$pkg/piper_exe" "$pkg"/*.so "$pkg"/*.so.*; do
  [ -f "$file" ] || continue
  glibc=$(needed "$file" GLIBC)
  glibcxx=$(needed "$file" GLIBCXX)
  echo "$(basename "$file"): GLIBC ${glibc:-–}, GLIBCXX ${glibcxx:-–}"
  if [ "$(basename "$file")" = "piper_exe" ] && [ -z "$glibc" ]; then
    echo "::error::piper_exe nennt keine GLIBC-Version – Prüfung nicht möglich" >&2
    failed=1
  fi
  if [ -n "$glibc" ] && ! version_le "$glibc" "$max_glibc"; then
    echo "::error::$(basename "$file") verlangt GLIBC_$glibc (erlaubt höchstens $max_glibc – Ubuntu 22.04 / Debian 12)" >&2
    failed=1
  fi
  if [ -n "$glibcxx" ] && ! version_le "$glibcxx" "$max_glibcxx"; then
    echo "::error::$(basename "$file") verlangt GLIBCXX_$glibcxx (erlaubt höchstens $max_glibcxx – Ubuntu 22.04 / Debian 12)" >&2
    failed=1
  fi
done
[ "$failed" = 0 ] || exit 1
echo "glibc-Wächter bestanden (höchstens GLIBC_$max_glibc, GLIBCXX_$max_glibcxx)."
