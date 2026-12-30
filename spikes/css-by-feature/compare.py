"""compare.py <folder of main> <folder of the option>: pixels and computed styles of the same screens, screen by screen."""
import collections, json, pathlib, sys
from PIL import Image, ImageChops

base, other = map(pathlib.Path, sys.argv[1:3])
names = sorted(p.stem for p in base.glob("*.png"))
missing = [n for n in names if not (other / f"{n}.png").exists()] + [p.stem for p in other.glob("*.png") if p.stem not in names]
pixels, styles, kinds = [], 0, collections.Counter()
for name in names:
    if name in missing:
        continue
    a, b = (Image.open(f / f"{name}.png").convert("RGB") for f in (base, other))
    if a.size != b.size:
        pixels.append((name, "size")); continue
    changed = sum(1 for p in ImageChops.difference(a, b).convert("L").point(lambda v: 255 if v else 0).tobytes() if p)
    if changed or ImageChops.difference(a, b).getbbox():
        pixels.append((name, changed))
    if (base / f"{name}.json").exists():
        x, y = (json.loads((f / f"{name}.json").read_text()) for f in (base, other))
        if [k for k, _ in x] != [k for k, _ in y]:
            kinds["different elements in " + name] += 1; continue
        for (key, p), (_, q) in zip(x, y):
            styles += 1
            for prop in (name for name in p.keys() | q.keys() if not name.startswith("--")):
                if p.get(prop) != q.get(prop):
                    kinds[f"{key} {prop}: {p.get(prop)} -> {q.get(prop)}"[:170]] += 1
print(f"{len(names)} pictures, missing {missing}, differing pictures {len(pixels)}: {pixels[:12]}")
print(f"{styles} computed styles compared, differing values: {sum(kinds.values())}")
for kind, count in kinds.most_common(12):
    print(f"  {count} x {kind}")
