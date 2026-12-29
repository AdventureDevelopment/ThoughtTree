"""Stops a change that touches a feature's folder and anything else under src/ or tests/, except the feature's one line.

  python3 -I eng/feature-changes/feature_changes.py branch   the whole change; exit code 4 stops
  python3 -I eng/feature-changes/feature_changes.py edit     hook before an edit, its JSON on stdin; exit code 2 stops
  python3 -I eng/feature-changes/feature_changes.py done     hook before "done", its JSON on stdin; exit code 3 stops
                                                            (python itself ends with 1 on an error, 2 without the script)

It compares the working tree with the merge base of origin/main, and reads folders.txt and the feature list as they are
there. Tests: feature_changes_tests.py, run by FeatureChangeRules.
"""

import dataclasses
import json
import os
import pathlib
import re
import subprocess
import sys

FOLDER = "eng/feature-changes"
SCRIPT = f"{FOLDER}/feature_changes.py"
FOLDERS = f"{FOLDER}/folders.txt"
REMOTE_MAIN = "origin/main"
REFSPEC = "+main:refs/remotes/origin/main"
FETCH_SECONDS = 60
HINT = " Does only this feature need the change? Then give it its own small interface instead of changing the shared code."
PASSES = 0
STOPS = {"branch": 4, "edit": 2, "done": 3}

ENTRY = re.compile(r"^\s*new (?P<type>[A-Za-z_][\w.]*)\(\),\s*$")
FEATURE = re.compile(r"^(?:\w+\.)*(?P<folder>\w+)\.(?P=folder)Feature$")


class Stop(Exception):
    """The change is refused, or nobody can tell whether it may pass."""


@dataclasses.dataclass(frozen=True)
class Folders:
    feature_list: str
    shared: frozenset
    old: frozenset


@dataclasses.dataclass(frozen=True)
class State:
    folders: Folders
    entries: tuple
    list_text: str

    @property
    def listed(self):
        return {feature_of(entry) for entry in self.entries} - {None}


def git(*arguments, seconds=None):
    try:
        done = subprocess.run(["git", *arguments], capture_output=True, text=True, check=False, timeout=seconds)
    except subprocess.TimeoutExpired:
        return None
    return done.stdout if done.returncode == 0 else None


def feature_of(entry):
    match = FEATURE.match(entry)
    return match["folder"] if match else None


def folders_in(text):
    if text is None:
        raise Stop(f"{FOLDERS} is missing.")
    names = {"list": [], "shared": [], "old": []}
    for line in text.splitlines():
        if not line.strip() or line.startswith("#"):
            continue
        kind, _, name = line.partition(" ")
        if kind not in names or not name or " " in name:
            raise Stop(f"{FOLDERS} is unreadable at the line '{line}'.")
        names[kind].append(name)
    if len(names["list"]) != 1:
        raise Stop(f"{FOLDERS} is unreadable: it names no feature list, or more than one.")
    return Folders(names["list"][0], frozenset(names["shared"]), frozenset(names["old"]))


def entries_in(path, text):
    if text is None:
        raise Stop(f"{path} is missing.")
    lines = [line.rstrip() for line in text.splitlines()]
    try:
        start = next(index for index, line in enumerate(lines) if line.strip() == "[")
        end = next(index for index, line in enumerate(lines) if line.strip() == "];" and index > start)
    except StopIteration:
        raise Stop(f"{path} is unreadable: it holds no list with one entry on each line.") from None
    found = [(line, ENTRY.match(line)) for line in lines[start + 1:end] if line.strip()]
    wrong = [line.strip() for line, match in found if not match]
    if wrong:
        raise Stop(f"{path} is unreadable at the line '{wrong[0]}'.")
    return tuple(match["type"] for _, match in found)


def text_at(base, path):
    return git("show", f"{base}:{path}")


def text_now(path):
    file = pathlib.Path(path)
    return file.read_text(encoding="utf-8") if file.is_file() else None


def state_from(read):
    folders = folders_in(read(FOLDERS))
    list_text = read(folders.feature_list)
    return State(folders, entries_in(folders.feature_list, list_text), list_text)


def fetch_main(*options):
    return git("fetch", "--quiet", *options, "origin", REFSPEC, seconds=FETCH_SECONDS) is not None


def common_commit():
    merging = ["MERGE_HEAD"] if git("rev-parse", "--quiet", "--verify", "MERGE_HEAD") else []
    return git("merge-base", REMOTE_MAIN, "HEAD", *merging)


def merge_base():
    found = common_commit()
    if found is None:
        shallow = (git("rev-parse", "--is-shallow-repository") or "").strip() == "true"
        fetch_main(*(["--unshallow"] if shallow else []))
        found = common_commit()
    if found is None:
        raise Stop(f"nobody can tell what changed: there is no common commit with {REMOTE_MAIN}, also after a fetch.")
    return found.strip()


def changed_since(base):
    changed = git("diff", "--name-only", "--no-renames", "-z", base)
    new = git("ls-files", "--others", "--exclude-standard", "-z")
    if changed is None or new is None:
        raise Stop("nobody can tell what changed: git gives no list of changed files.")
    return {path for path in (changed + new).split("\0") if path}


def is_code(path):
    return path.startswith(("src/", "tests/"))


def folder_of(path):
    parts = path.split("/")
    if parts[0] == "src" and len(parts) > 3:
        return parts[2]
    if parts[0] == "tests" and parts[1] != "data" and len(parts) > 4:
        return parts[3]
    return None


def features_among(paths, folders):
    return {folder for folder in map(folder_of, filter(is_code, paths)) if folder} - folders.shared - folders.old


def check_the_check_itself(base, before):
    guarded = [SCRIPT, FOLDERS] + ([before.folders.feature_list] if before else [])
    for path in guarded:
        if text_at(base, path) is not None and text_now(path) is None:
            raise Stop(f"{path} belongs to this check and may not be deleted or renamed.")


def check_the_lists(base, before, now):
    if now.folders.feature_list != before.folders.feature_list:
        raise Stop(f"{FOLDERS} may not name another feature list than {before.folders.feature_list}.")
    added = now.folders.old - before.folders.old
    if added:
        raise Stop(f"{FOLDERS} gets no new old features, and this change adds {named(added)}.")
    on_main = features_among((git("ls-tree", "-r", "-z", "--name-only", base) or "").split("\0"), before.folders) | before.folders.old
    renamed = (now.folders.shared - before.folders.shared) & on_main
    if renamed:
        raise Stop(f"{FOLDERS} may not call {named(renamed)} shared: on main it is a feature.")
    staying = (now.listed - before.listed) & now.folders.old
    if staying:
        raise Stop(f"{named(staying)} gets its line in {now.folders.feature_list}, so its name has to leave the old features in {FOLDERS}.")


def named(names):
    return " and ".join(sorted(names))


def moving_in(before, now):
    moving = (now.listed - before.listed) & before.folders.old
    if len(moving) > 1:
        raise Stop(f"{named(moving)} move in together. Each old feature moves in with a pull request of its own.")
    return moving


def is_the_one_line(feature, before, now):
    shorter, longer = sorted((before.list_text.split("\n"), now.list_text.split("\n")), key=len)
    if longer == shorter:
        return True
    return [line for line in longer if not is_line_of(feature, line)] == shorter and len(longer) == len(shorter) + 1


def is_line_of(feature, line):
    match = ENTRY.match(line)
    return match is not None and feature_of(match["type"]) == feature


def check_the_paths(paths, before, now):
    moving = moving_in(before, now)
    features = features_among(paths, before.folders) - moving
    if moving and features:
        raise Stop(f"{named(moving)} moves in, and this change also touches the feature {named(features)}.")
    if moving or not features:
        return
    if len(features) > 1:
        raise Stop(f"this change touches the features {named(features)}. Each gets a pull request of its own.")
    feature, = features
    own_list = before.folders.feature_list
    outside = sorted(path for path in paths if is_code(path) and folder_of(path) != feature and not (path == own_list and is_the_one_line(feature, before, now)))
    if outside:
        hint = HINT if any(path != own_list and folder_of(path) not in before.folders.old for path in outside) else ""
        shown = ", ".join(outside[:5]) + (f" and {len(outside) - 5} more" if len(outside) > 5 else "")
        raise Stop(f"this change touches the feature {feature} and also {shown}. "
                   f"A feature changes only its own folder and, in {own_list}, its one line 'new {feature}.{feature}Feature(),', without a using.{hint}")


def judge(base, paths):
    if text_at(base, SCRIPT) is None:
        return "Feature changes: main does not have this check yet; it starts after its own merge."
    try:
        before, unreadable = state_from(lambda path: text_at(base, path)), None
    except Stop as stop:
        before, unreadable = None, stop
    check_the_check_itself(base, before)
    code = {path for path in paths if is_code(path)}
    if before is None:
        if code <= {repaired_list()}:
            return "Feature changes: passed, and the lists on main need a repair."
        raise Stop(f"on main, {unreadable}")
    now = state_from(text_now)
    check_the_lists(base, before, now)
    check_the_paths(code, before, now)
    return "Feature changes: passed."


def judge_against_fresh_main(edited=frozenset()):
    base = merge_base()
    try:
        return judge(base, changed_since(base) | edited)
    except Stop as stop:
        if not fetch_main():
            raise Stop(f"{stop} {REMOTE_MAIN} may be old: if the files came with main, run 'git fetch origin {REFSPEC}'.") from None
        fresh = merge_base()
        if fresh == base:
            raise
    return judge(fresh, changed_since(fresh) | edited)


def repaired_list():
    try:
        return folders_in(text_now(FOLDERS)).feature_list
    except Stop:
        return None


def refusal(stop):
    return (f"Stopped: {stop}\nTake one side out. Shared code that a feature needs comes first, in a pull request of its own. "
            "If that is impossible, report it; there is no switch. If you changed nothing, just report.")


def worktree_of(folder):
    folder = pathlib.Path(folder)
    while not folder.is_dir():
        folder = folder.parent
    repository = ("rev-parse", "--path-format=absolute", "--git-common-dir")
    if git("-C", str(folder), *repository) != git(*repository):
        return None
    return (git("-C", str(folder), "rev-parse", "--show-toplevel") or "").strip() or None


def before_an_edit(given):
    file = os.path.realpath(given.get("tool_input", {}).get("file_path") or given.get("tool_input", {}).get("notebook_path") or "")
    worktree = worktree_of(os.path.dirname(file))
    if worktree is None:
        return PASSES
    os.chdir(worktree)
    path = os.path.relpath(file, os.path.realpath("."))
    if not is_code(path):
        return PASSES
    if path not in changed_since(merge_base()):
        judge_against_fresh_main({path})
    return PASSES


def before_done(given):
    os.chdir(worktree_of(given.get("cwd") or ".") or ".")
    try:
        judge_against_fresh_main()
    except Stop as stop:
        if not given.get("stop_hook_active"):
            raise
        print(json.dumps({"systemMessage": f"The breach remains; the branch check will be red: {stop}"}))
    return PASSES


def in_the_branch_check():
    print(judge_against_fresh_main())
    return PASSES


def main(place):
    os.chdir((git("rev-parse", "--show-toplevel") or ".").strip())
    try:
        if place == "branch":
            return in_the_branch_check()
        return {"edit": before_an_edit, "done": before_done}[place](json.load(sys.stdin))
    except Stop as stop:
        print(refusal(stop), file=sys.stderr)
        return STOPS[place]


if __name__ == "__main__":
    sys.exit(main(sys.argv[1]))
