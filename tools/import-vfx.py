"""Decode local Studio Deimos CC0 animation frames for Unity, without running recipes."""
from pathlib import Path
from PIL import Image

root = Path(__file__).resolve().parents[1]
for name, dest, size in [('lightning-strike', 'StormStrike', (96, 128, 18)),
                         ('ice-shard-impact', 'FrostBurst', (70, 66, 14))]:
    with Image.open(root / 'references/ForgeStudy/PVFX' / (name + '.lit.webp')) as source:
        assert (*source.size, source.n_frames) == size and source.mode == 'RGBA'
        stream = bytearray()
        for frame in range(source.n_frames):
            source.seek(frame)
            stream.extend(source.tobytes())
        (root / 'Shoushan/Assets/Resources' / (dest + '.bytes')).write_bytes(stream)
        print(dest, len(stream))
