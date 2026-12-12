"""Measure the cheap warning signs of docs/design/README.md for given C# types or files (ADR-097).

Report only: it prints a Markdown table and exits 0 whatever it finds. Per type: lines from its declaration to its
closing brace against the size limit, fields that are not readonly, public members; per file: merged changes on the
branch (first-parent commits) and how many of the latest merged changes under the scope touched it in a row.

  python3 -I eng/measure/measure_types.py [--repo DIR] [--at REV] [--branch REV] [--scope DIR] TARGET...

TARGET is a repository-relative .cs file or a type name, searched in the .cs files of the repository. --at reads the
files at a git revision instead of the working tree (for example origin/main). --branch names the history to count
(default: origin/main, else main, else HEAD); --scope the folder whose merged changes form the row (default src/).
"""

import argparse
import pathlib
import re
import subprocess
import sys

LIMIT_FILE = "eng/size-limits.txt"
DEFAULT_LIMIT = 400
SIZE_SHARE = 0.8
MUTABLE_FIELDS = 5
PUBLIC_MEMBERS = 25
CHANGES_IN_A_ROW = 3

TYPE_DECLARATION = re.compile(r"\b(class|struct|interface|enum|record(?:[ \t]+struct|[ \t]+class)?)[ \t]+([A-Za-z_]\w*)")
TYPE_KEYWORDS = re.compile(r"\b(class|struct|interface|enum|record|delegate)\b")
TYPE_MODIFIERS = {"public", "private", "protected", "internal", "static", "sealed", "abstract", "partial", "file",
                  "readonly", "ref", "unsafe", "new"}


def blank_literals(source):
    """Replace comments, strings and characters by spaces, keeping line breaks, so braces can be counted."""
    result = []
    index = 0
    length = len(source)

    def blank(text):
        return "".join(character if character == "\n" else " " for character in text)

    while index < length:
        rest = source[index:index + 3]
        if source.startswith("//", index):
            end = source.find("\n", index)
            end = length if end < 0 else end
        elif source.startswith("/*", index):
            end = source.find("*/", index + 2)
            end = length if end < 0 else end + 2
        elif re.match(r'[$@]*"""', source[index:index + 6]):
            start = source.find('"""', index)
            end = source.find('"""', start + 3)
            end = length if end < 0 else end + 3
        elif re.match(r'[$]*@[$]*"', source[index:index + 4]):
            end = source.find('"', index) + 1
            while end < length:
                if source.startswith('""', end):
                    end += 2
                elif source[end] == '"':
                    end += 1
                    break
                else:
                    end += 1
        elif rest[:1] == '"' or re.match(r'\$+"', source[index:index + 3]):
            end = source.find('"', index) + 1
            while end < length and source[end] != '"' and source[end] != "\n":
                end += 2 if source[end] == "\\" else 1
            end = min(end + 1, length)
        elif rest[:1] == "'":
            end = index + 1
            while end < length and source[end] != "'" and source[end] != "\n":
                end += 2 if source[end] == "\\" else 1
            end = min(end + 1, length)
        else:
            result.append(source[index])
            index += 1
            continue
        result.append(blank(source[index:end]))
        index = end
    return "".join(result)


def matching_brace(text, opening):
    depth = 0
    for index in range(opening, len(text)):
        if text[index] == "{":
            depth += 1
        elif text[index] == "}":
            depth -= 1
            if depth == 0:
                return index
    return len(text) - 1


def member_headers(body):
    """Split a type body into the declarations at its own level; nested blocks are skipped."""
    headers = []
    current = []
    index = 0
    while index < len(body):
        character = body[index]
        if character == "{":
            headers.append(("".join(current).strip(), "block"))
            current = []
            index = matching_brace(body, index) + 1
            continue
        if character == ";":
            headers.append(("".join(current).strip(), "statement"))
            current = []
        elif character == "(" or character == "[" or character == "<":
            closing = {"(": ")", "[": "]", "<": ">"}[character]
            depth = 0
            end = index
            while end < len(body):
                if body[end] == character:
                    depth += 1
                elif body[end] == closing:
                    depth -= 1
                    if depth == 0:
                        break
                elif body[end] in "{;" and character != "(":
                    end = index
                    break
                end += 1
            current.append(body[index:end + 1])
            index = end + 1
            continue
        else:
            current.append(character)
        index += 1
    return [(re.sub(r"^(\s*\[[^\]]*\]\s*)+", "", text).strip(), kind) for text, kind in headers if text.strip()]


def is_field(header, kind):
    if kind != "statement" or "=>" in header or TYPE_KEYWORDS.search(header) or re.search(r"\bevent\b", header):
        return False
    declaration = header.split("=", 1)[0]
    return "(" not in declaration and len(declaration.split()) >= 2


def positional_parameters(declaration_text):
    match = re.search(r"\(([^)]*)\)\s*$", declaration_text.strip())
    if not match or not match.group(1).strip():
        return 0
    return len([part for part in re.split(r",(?![^<]*>)", match.group(1)) if part.strip()])


def measure_source(path, source):
    text = blank_literals(source)
    types = []
    for match in TYPE_DECLARATION.finditer(text):
        keyword, name = match.group(1), match.group(2)
        start_line = text.count("\n", 0, match.start()) + 1
        line_start = text.rfind("\n", 0, match.start()) + 1
        prefix = re.sub(r"\[[^\]]*\]", " ", text[line_start:match.start()])
        if not set(prefix.split()) <= TYPE_MODIFIERS:
            continue
        brace = text.find("{", match.end())
        semicolon = text.find(";", match.end())
        has_body = brace >= 0 and (semicolon < 0 or brace < semicolon)
        head_end = brace if has_body else semicolon
        head = text[match.end():head_end]
        end = matching_brace(text, brace) if has_body else head_end
        end_line = text.count("\n", 0, end) + 1
        headers = member_headers(text[brace + 1:end]) if has_body else []
        is_enum = keyword == "enum"
        is_interface = keyword == "interface"
        members = [(header, kind) for header, kind in headers if not TYPE_KEYWORDS.search(header.split("(")[0])]
        fields = [header for header, kind in members if is_field(header, kind)]
        mutable = 0 if is_enum or is_interface else len(
            [field for field in fields if not re.search(r"\b(readonly|const)\b", field.split("=", 1)[0])])
        if is_enum:
            public = 0
        elif is_interface:
            public = len(members)
        else:
            public = len([header for header, _ in members if re.match(r"(\w+\s+)*?public\b", header)])
            if keyword.startswith("record"):
                public += positional_parameters(head.split(":")[0])
        types.append({"name": name, "file": path, "lines": end_line - start_line + 1, "mutable": mutable, "public": public})
    return types


class WorkingTree:
    def __init__(self, root):
        self.root = root

    def files(self):
        return sorted(str(path.relative_to(self.root)) for path in self.root.rglob("*.cs")
                      if not set(path.relative_to(self.root).parts) & {"bin", "obj", ".git"})

    def read(self, path):
        return (self.root / path).read_text(encoding="utf-8-sig")


class Revision:
    def __init__(self, root, revision):
        self.root = root
        self.revision = revision

    def files(self):
        listed = git(self.root, "ls-tree", "-r", "--name-only", self.revision).splitlines()
        return sorted(path for path in listed if path.endswith(".cs"))

    def read(self, path):
        return git(self.root, "show", f"{self.revision}:{path}")


def git(root, *arguments):
    return subprocess.run(["git", "-C", str(root), *arguments], check=True, capture_output=True, text=True).stdout


def default_branch(root):
    for candidate in ("origin/main", "main", "HEAD"):
        if subprocess.run(["git", "-C", str(root), "rev-parse", "--verify", "--quiet", candidate],
                          capture_output=True).returncode == 0:
            return candidate
    return "HEAD"


def size_limits(root, tree):
    limits = {"default": DEFAULT_LIMIT}
    try:
        text = tree.read(LIMIT_FILE)
    except (OSError, subprocess.CalledProcessError):
        return limits
    for line in text.splitlines():
        entry = line.split("#", 1)[0].strip()
        if " :: " in entry:
            path, limit = entry.split(" :: ", 1)
            limits[path.strip()] = int(limit.strip())
    return limits


def history(root, branch, scope, path):
    merged = git(root, "log", "--first-parent", "--format=%H", branch, "--", path).split()
    latest = git(root, "log", "--first-parent", "--format=%H", branch, "--", scope).split()
    touched = set(merged)
    in_a_row = 0
    for commit in latest:
        if commit not in touched:
            break
        in_a_row += 1
    return len(merged), in_a_row


def signs(row):
    found = []
    if row["lines"] >= SIZE_SHARE * row["limit"]:
        found.append("1")
    if row["mutable"] >= MUTABLE_FIELDS:
        found.append("2")
    if row["public"] >= PUBLIC_MEMBERS:
        found.append("3")
    if row["in_a_row"] >= CHANGES_IN_A_ROW:
        found.append("7")
    return ", ".join(found) or "none"


def measure(root, targets, at=None, branch=None, scope="src/"):
    tree = Revision(root, at) if at else WorkingTree(root)
    branch = branch or default_branch(root)
    limits = size_limits(root, tree)
    files = tree.files()
    measured = {}
    rows = []
    for target in targets:
        if target.endswith(".cs"):
            candidates = [target] if target in files else []
            wanted = None
        else:
            candidates = [path for path in files if re.search(rf"\b{re.escape(target)}\b", tree.read(path))]
            wanted = target
        for path in candidates:
            if path not in measured:
                measured[path] = measure_source(path, tree.read(path))
            for found in measured[path]:
                if (wanted and found["name"] != wanted) or any(row["name"] == found["name"] and row["file"] == path for row in rows):
                    continue
                row = dict(found)
                row["limit"] = limits.get(path, limits["default"])
                row["merged"], row["in_a_row"] = history(root, branch, scope, path)
                rows.append(row)
    return rows


def report(rows):
    lines = [
        "| Type | File | Lines / limit | Not readonly fields | Public members | Merged changes | Latest in a row | Signs |",
        "| --- | --- | --- | --- | --- | --- | --- | --- |",
    ]
    for row in rows:
        lines.append(f"| {row['name']} | {row['file']} | {row['lines']} / {row['limit']} | {row['mutable']} | "
                     f"{row['public']} | {row['merged']} | {row['in_a_row']} | {signs(row)} |")
    return "\n".join(lines)


def main(arguments):
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("targets", nargs="+")
    parser.add_argument("--repo", default=".")
    parser.add_argument("--at")
    parser.add_argument("--branch")
    parser.add_argument("--scope", default="src/")
    options = parser.parse_args(arguments)
    root = pathlib.Path(options.repo).resolve()
    rows = measure(root, options.targets, options.at, options.branch, options.scope)
    print(report(rows))
    if git(root, "rev-parse", "--is-shallow-repository").strip() == "true":
        print("shallow clone: merged changes count only the fetched history", file=sys.stderr)
    missing = [target for target in options.targets if not any(target in (row["name"], row["file"]) for row in rows)]
    if missing:
        print("not found: " + ", ".join(missing), file=sys.stderr)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
