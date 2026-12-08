"""Web fonts from open-licence font sources: static instances, subset to the characters a site needs, as woff2.

Run with `python3 -I eng/fonts/subset_font.py <config.json> <source folder>` from the repository root.
Needs fontTools and brotli (`pip install fonttools brotli`); a developer tool, not part of any check.

The config lists the faces. Each face names its source file (looked up in the source folder), the output path,
the axis values of its static instance (for example {"wght": 600, "opsz": 14}), and the characters to keep:
"ranges" as inclusive hex pairs, "text" as extra characters. The output is reproducible for the same inputs.
"""

import json
import sys
from pathlib import Path

from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer


def code_points(face):
    points = set()
    for first, last in face.get("ranges", []):
        points.update(range(int(first, 16), int(last, 16) + 1))
    points.update(ord(character) for character in face.get("text", ""))
    return sorted(points)


def build(face, source_folder):
    font = TTFont(Path(source_folder) / face["source"], recalcTimestamp=False)
    if "fvar" in font:
        font = instancer.instantiateVariableFont(font, face.get("axes", {}))
    font.recalcTimestamp = False
    options = subset.Options()
    options.flavor = "woff2"
    options.layout_features = ["*"]
    options.name_IDs = ["*"]
    options.notdef_outline = True
    subsetter = subset.Subsetter(options)
    subsetter.populate(unicodes=code_points(face))
    subsetter.subset(font)
    font.flavor = "woff2"
    output = Path(face["output"])
    output.parent.mkdir(parents=True, exist_ok=True)
    font.save(output)
    missing = sorted(point for point in code_points(face) if point not in font.getBestCmap() and point > 0x7E)
    shown = "".join(chr(point) for point in missing if point in {ord(character) for character in face.get("text", "")})
    print(f"{output}: {output.stat().st_size} bytes" + (f", missing from source: {shown}" if shown else ""))


def main(config_path, source_folder):
    for face in json.loads(Path(config_path).read_text(encoding="utf-8"))["faces"]:
        build(face, source_folder)


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit("usage: python3 -I eng/fonts/subset_font.py <config.json> <source folder>")
    main(sys.argv[1], sys.argv[2])
