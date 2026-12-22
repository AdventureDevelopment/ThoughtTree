"""Writes the files with which a large import is measured on a phone.

Usage: python3 -I eng/phone-measurement/import_files.py <empty folder>
The same call always writes the same bytes. What to watch with each file stands in the pull request that asks for the measurement.
"""
import pathlib
import sys

SIZES = (1_000, 5_000, 20_000, 49_000)
GROUP = 10
NOTE = "A short note with a few words in it."
MEGABYTE = 1024 * 1024


def outline(count, note_of=lambda number: NOTE if number % 5 == 0 else ""):
    yield 0, f"Measure {count}", ""
    for number in range(1, count):
        depth = 1 if number % GROUP == 1 else 2
        yield depth, f"Thought number {number}", note_of(number)


def chain(count):
    for number in range(1, count + 1):
        yield number - 1, f"Step {number}", NOTE if number % 25 == 0 else ""


def markdown(items):
    lines = []
    for depth, title, note in items:
        lines.append("#" * (depth + 1) + " " + title)
        if note:
            lines.append(note)
    return "\n\n".join(lines) + "\n"


def opml(items):
    parts, open_items = ['<?xml version="1.0" encoding="UTF-8"?>\n<opml version="2.0"><body>\n'], 0
    for depth, title, note in items:
        parts.append("</outline>" * (open_items - depth))
        parts.append(f'<outline text="{title}"' + (f' _note="{note}"' if note else "") + ">\n")
        open_items = depth + 1
    return "".join(parts) + "</outline>" * open_items + "</body></opml>\n"


def main():
    folder = pathlib.Path(sys.argv[1])
    folder.mkdir(parents=True, exist_ok=True)
    if any(folder.iterdir()):
        sys.exit(f"{folder} is not empty")

    files = {f"{size}-thoughts.{ending}": write(outline(size)).encode() for size in SIZES for ending, write in (("md", markdown), ("opml", opml))}
    long_note = (NOTE + " ") * 10
    files["49000-thoughts-19-MB.opml"] = opml(outline(49_000, lambda number: long_note)).encode()
    files["too-large-21-MB.opml"] = opml(outline(49_000, lambda number: long_note)).encode().ljust(21 * MEGABYTE)
    files["too-many-51000-thoughts.opml"] = opml(outline(51_000)).encode()
    files["deep-150-levels.opml"] = opml(chain(150)).encode()
    files["damaged.opml"] = opml(outline(200)).encode()[:9_000]
    files["long-note.opml"] = opml([(0, "Long note", " ".join(["words"] * 10_000))]).encode()
    files["old-letters.md"] = "# Grüße aus Zürich\n\nIm Café, größer als gedacht.\n".encode("windows-1252")
    for name, content in files.items():
        (folder / name).write_bytes(content)
        print(f"{len(content) / MEGABYTE:6.2f} MB  {name}")


if __name__ == "__main__":
    main()
