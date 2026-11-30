"""Gibt die Dauer einer WAV-Datei in Sekunden aus (PCM 16 Bit oder 32-Bit-Float, wie sie piper_exe schreibt).

Aufruf: python wav-duration.py <datei.wav> [<min> <max>]
Mit <min>/<max> endet das Skript mit Fehlercode 1, wenn die Dauer außerhalb des Bereichs liegt.
"""
import struct
import sys


def duration(path: str) -> float:
    with open(path, "rb") as f:
        data = f.read()
    if data[:4] != b"RIFF" or data[8:12] != b"WAVE":
        raise SystemExit(f"{path}: keine WAV-Datei")
    pos, rate, block = 12, None, None
    while pos + 8 <= len(data):
        cid = data[pos:pos + 4]
        size = struct.unpack("<I", data[pos + 4:pos + 8])[0]
        if cid == b"fmt ":
            _, channels, rate, _, block = struct.unpack("<HHIIH", data[pos + 8:pos + 22])
        elif cid == b"data":
            if not rate or not block:
                raise SystemExit(f"{path}: fmt-Block fehlt")
            # piper_exe schreibt beim Streamen Platzhalter (≈ 2^31) als Größe – maßgeblich sind die vorhandenen Bytes
            available = len(data) - (pos + 8)
            return min(size, available) // block / rate
        pos += 8 + size + (size & 1)
    raise SystemExit(f"{path}: data-Block fehlt")


if __name__ == "__main__":
    seconds = duration(sys.argv[1])
    print(f"{seconds:.2f}")
    if len(sys.argv) == 4:
        low, high = float(sys.argv[2]), float(sys.argv[3])
        if not low <= seconds <= high:
            print(f"Dauer {seconds:.2f} s außerhalb von {low}–{high} s", file=sys.stderr)
            sys.exit(1)
