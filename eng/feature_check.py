"""Check that a feature comes as its own folders and one line in the list of features, and changes nothing else.

The branch name says what a change is: feature/<name> brings a feature, core/<topic> changes the core. The data of the
project is in eng/feature-check.json. The check counts once the base branch has the list of features.

  python3 -I eng/feature_check.py before-edit   Claude Code hook (PreToolUse): refuses an edit, exit code 2
  python3 -I eng/feature_check.py at-end        Claude Code hook (Stop): finds changes made through the shell, exit code 2
  python3 -I eng/feature_check.py branch        branch check: compares with the base, exit code 1

branch takes --base REF and --branch NAME; without them it uses the base of the data file and the current branch.
"""

import argparse
import json
import pathlib
import subprocess
import sys

DATA_FILE = "eng/feature-check.json"
FEATURE_PREFIX = "feature/"
CORE_PREFIX = "core/"
REFUSED = 2
FAILED = 1
WAY_OUT = "Do not work around this: stop and report what the core lacks."


class MissingBase(Exception):
    pass


class Repository:
    def __init__(self, root, base=None, branch=None):
        self.root = pathlib.Path(root).resolve()
        self.data = json.loads((self.root / DATA_FILE).read_text(encoding="utf-8"))
        self.base = base or self.data["base"]
        self.branch = branch or self.git("branch", "--show-current").strip()

    def git(self, *arguments):
        return subprocess.run(["git", "-C", str(self.root), *arguments], check=True, capture_output=True, text=True).stdout

    def finds(self, *arguments):
        return subprocess.run(["git", "-C", str(self.root), *arguments], capture_output=True, check=False).returncode == 0

    def fork_point(self):
        for name in (f"origin/{self.base}", self.base):
            if self.finds("rev-parse", "--verify", "--quiet", f"{name}^{{commit}}") and self.finds("merge-base", name, "HEAD"):
                return self.git("merge-base", name, "HEAD").strip()
        raise MissingBase(f"the base branch {self.base} is not here, so nothing can be compared; run: "
                          f"git fetch origin {self.base}:refs/remotes/origin/{self.base}")

    def base_has(self, path):
        return self.finds("cat-file", "-e", f"{self.fork_point()}:{path}")

    def counts(self):
        return self.branch != self.base and self.base_has(self.data["feature_list"])

    def relative(self, path, folder):
        try:
            return (pathlib.Path(folder) / path).resolve().relative_to(self.root).as_posix()
        except ValueError:
            return None

    def changed_lines(self):
        """Added and removed lines by path, from the fork point to the working tree, new files included."""
        lines = {}
        for row in self.git("diff", "--numstat", "--no-renames", "-z", self.fork_point()).split("\0"):
            if row:
                added, removed, path = row.split("\t", 2)
                lines[path] = (count(added), count(removed))
        for path in self.git("ls-files", "--others", "--exclude-standard", "-z").split("\0"):
            if path:
                lines[path] = (1, 0)
        return lines


def count(number):
    return 0 if number == "-" else int(number)


def folder_in_project(data, path):
    for project in data["projects"]:
        if path.startswith(project):
            folder, separator, _ = path[len(project):].partition("/")
            return (project, folder if separator else "")
    return None


def is_feature_folder(data, folder, branch):
    name = branch[len(FEATURE_PREFIX):].replace("-", "").lower()
    return folder not in ("", *data["core_folders"]) and folder.lower() == name


def reason_against(repository, path):
    data = repository.data
    branch = repository.branch
    place = folder_in_project(data, path)
    if branch.startswith(FEATURE_PREFIX):
        if path == data["core_changes"]:
            return "a feature does not change the core"
        if not path.startswith(data["sources"]) or path == data["feature_list"]:
            return None
        if place and is_feature_folder(data, place[1], branch):
            return None
        return f"{branch} may change only its own folders and one line of {data['feature_list']} under {data['sources']}"
    if place is None:
        return None
    if branch.startswith(CORE_PREFIX):
        project, folder = place
        if folder and folder not in data["core_folders"] and not repository.base_has(project + folder):
            return f"a core change brings no feature, and {project}{folder} is new"
        return None
    return f"the branch name has to say what changes here: {FEATURE_PREFIX}<name> or {CORE_PREFIX}<topic>, not {branch}"


def reasons_against_lines(repository, lines):
    data = repository.data
    added, removed = lines.get(data["feature_list"], (0, 0))
    if repository.branch.startswith(FEATURE_PREFIX) and (added > 1 or removed > 0):
        yield f"{data['feature_list']}: a feature adds one line and changes no other"
    if repository.branch.startswith(CORE_PREFIX):
        if added > removed:
            yield f"{data['feature_list']}: a core change brings no feature"
        reported, taken_away = lines.get(data["core_changes"], (0, 0))
        if any(folder_in_project(data, path) for path in lines) and (reported == 0 or taken_away > 0):
            yield f"{data['core_changes']}: a core change adds a line that says what was missing"


def breaches(repository):
    if not repository.counts():
        return []
    lines = repository.changed_lines()
    found = []
    for path in sorted(lines):
        if path in repository.data["guarded"] and repository.branch.startswith((FEATURE_PREFIX, CORE_PREFIX)):
            found.append(f"{path}: the check and its hooks are the owner's to change")
        else:
            reason = reason_against(repository, path)
            if reason:
                found.append(f"{path}: {reason}")
    return found + list(reasons_against_lines(repository, lines))


def before_edit(repository, call):
    tool_input = call.get("tool_input", {})
    target = tool_input.get("file_path") or tool_input.get("notebook_path")
    path = repository.relative(target, call.get("cwd") or repository.root) if target else None
    if path is None:
        return None
    if path in repository.data["guarded"]:
        return f"{path}: the check and its hooks are the owner's to change"
    concerned = path == repository.data["core_changes"] or path.startswith(repository.data["sources"])
    if not concerned or not repository.counts():
        return None
    reason = reason_against(repository, path)
    return f"{path}: {reason}" if reason else None


def say(heading, lines):
    print("\n".join([heading, *(f"- {line}" for line in lines), WAY_OUT]), file=sys.stderr)


def main(arguments):
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("moment", choices=["before-edit", "at-end", "branch"])
    parser.add_argument("--repo", default=pathlib.Path(__file__).resolve().parent.parent)
    parser.add_argument("--base")
    parser.add_argument("--branch")
    options = parser.parse_args(arguments)
    code = FAILED if options.moment == "branch" else REFUSED
    try:
        repository = Repository(options.repo, options.base, options.branch)
        if options.moment == "before-edit":
            refused = before_edit(repository, json.load(sys.stdin))
            found = [refused] if refused else []
        else:
            if options.moment == "at-end" and json.load(sys.stdin).get("stop_hook_active"):
                return 0
            found = breaches(repository)
    except MissingBase as missing:
        found = [str(missing)]
    if not found:
        return 0
    say("Refused by eng/feature_check.py:" if options.moment == "before-edit" else "Found by eng/feature_check.py:", found)
    return code


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
