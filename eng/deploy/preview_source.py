"""What the preview of a pull request publishes, chosen from the files the pull request changes.

Run with `python3 -I` from the repository root, in the preview build. Standard library only.

  choose --skip-paths FILE
      Reads the changed paths, one per line, on stdin and prints for $GITHUB_OUTPUT:
      source=spike and spike=spikes/<name> when every path is under spikes/ or docs/spikes/, exactly one spike
      changes and it holds an executable preview-site.sh; otherwise source=none when every path matches a line of
      FILE, the paths that never reach a preview (a line ending in "/" matches every file below that folder, any
      other line one file; "#" starts a comment line); otherwise source=app. A path FILE does not list builds the
      app, so a new folder gets a preview until it is listed.
"""

import argparse
import os
import pathlib
import re
import sys

SPIKE = re.compile(r"^spikes/([a-z0-9][a-z0-9-]*)/")
SPIKE_AREAS = ("spikes/", "docs/spikes/")
SPIKE_SCRIPT = "preview-site.sh"


def read_skip_paths(path):
    lines = pathlib.Path(path).read_text(encoding="utf-8").splitlines()
    return [line.strip() for line in lines if line.strip() and not line.lstrip().startswith("#")]


def matches(path, skip_paths):
    return any(path.startswith(entry) if entry.endswith("/") else path == entry for entry in skip_paths)


def only_spike(changed):
    if not all(path.startswith(SPIKE_AREAS) for path in changed):
        return None
    spikes = {match.group(1) for path in changed if (match := SPIKE.match(path))}
    if len(spikes) != 1:
        return None
    folder = f"spikes/{spikes.pop()}"
    script = pathlib.Path(folder, SPIKE_SCRIPT)
    return folder if script.is_file() and os.access(script, os.X_OK) else None


def choose(changed, skip_paths):
    if spike := only_spike(changed):
        return {"source": "spike", "spike": spike}
    if all(matches(path, skip_paths) for path in changed):
        return {"source": "none", "spike": ""}
    return {"source": "app", "spike": ""}


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    commands = parser.add_subparsers(dest="command", required=True)
    commands.add_parser("choose").add_argument("--skip-paths", required=True)
    args = parser.parse_args()
    changed = [line.strip() for line in sys.stdin.read().splitlines() if line.strip()]
    for key, value in choose(changed, read_skip_paths(args.skip_paths)).items():
        print(f"{key}={value}")


if __name__ == "__main__":
    main()
