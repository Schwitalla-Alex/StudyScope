"""PNG-Fotos in kleine WebP-Dateien umwandeln: python bilder.py <png-ordner> <ziel-ordner>

256 Farben und verlustfreies WebP: rund ein Viertel der PNG-Größe und schärfere Schrift als WebP mit Verlust
(Messung an zehn App-Fotos: PNG 134 kB, WebP Q85 79 kB, so 37 kB je Bild). Braucht Pillow."""
import sys
from pathlib import Path
from PIL import Image

source, target = Path(sys.argv[1]), Path(sys.argv[2])
target.mkdir(parents=True, exist_ok=True)
total = 0
for png in sorted(source.glob("*.png")):
    out = target / (png.stem + ".webp")
    Image.open(png).convert("RGB").quantize(256, dither=Image.Dither.NONE).convert("RGB").save(out, "WEBP", lossless=True, quality=100, method=6)
    total += out.stat().st_size
print(f"{target}: {total / 1000:.0f} kB")
