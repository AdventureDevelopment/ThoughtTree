"""Tests of eng/feature_check.py: planted breaches that the check has to find, and changes it has to let through.

No network: each test builds its own git repository in a temporary folder. Run by FeatureChangeRules.cs (dotnet test) as
  python3 -I tests/secure/ThoughtTree.Architecture.Rules/Harness/feature_check_tests.py <repository root>
"""

import json
import os
import pathlib
import subprocess
import sys
import tempfile
import unittest

ROOT = pathlib.Path(sys.argv.pop(1) if len(sys.argv) > 1 else ".").resolve()
SCRIPT = ROOT / "eng" / "feature_check.py"
LIST = "src/Next/Features.cs"
LISTED = "[\n    new FirstFeature(),\n]\n"
DATA = {
    "base": "trial",
    "sources": "src/",
    "projects": ["src/Next.App/", "src/Next/"],
    "core_folders": ["Core", "Parts"],
    "feature_list": LIST,
    "core_changes": "eng/core-changes.txt",
    "guarded": ["eng/feature_check.py", "eng/feature-check.json", ".claude/settings.json"],
}


class PlantedChange(unittest.TestCase):
    def setUp(self):
        self.folder = tempfile.TemporaryDirectory()
        self.root = pathlib.Path(self.folder.name).resolve()
        self.git("init", "-q", "-b", "main")
        self.write("eng/feature-check.json", json.dumps(DATA))
        self.write("src/Old/Screen.cs", "old\n")
        self.commit()
        self.git("checkout", "-q", "-b", "trial")
        self.write(LIST, LISTED)
        self.write("eng/core-changes.txt", "# core changes\n")
        self.write("src/Next.App/Core/Line.cs", "line\n")
        self.write("src/Next.App/First/FirstFeature.cs", "first\n")
        self.commit()

    def tearDown(self):
        self.folder.cleanup()

    def git(self, *arguments):
        environment = dict(os.environ, GIT_AUTHOR_NAME="Tester", GIT_AUTHOR_EMAIL="tester@example.invalid",
                           GIT_COMMITTER_NAME="Tester", GIT_COMMITTER_EMAIL="tester@example.invalid",
                           GIT_CONFIG_GLOBAL=os.devnull, GIT_CONFIG_SYSTEM=os.devnull)
        subprocess.run(["git", "-C", str(self.root), "-c", "commit.gpgsign=false", *arguments], check=True,
                       capture_output=True, env=environment)

    def write(self, path, text):
        (self.root / path).parent.mkdir(parents=True, exist_ok=True)
        (self.root / path).write_text(text, encoding="utf-8")

    def commit(self):
        self.git("add", "-A")
        self.git("commit", "-q", "-m", "change")

    def start(self, branch, base="trial"):
        self.git("checkout", "-q", "-b", branch, base)

    def run_check(self, moment, call=None):
        return subprocess.run([sys.executable, "-I", str(SCRIPT), moment, "--repo", str(self.root)],
                              input=json.dumps(call or {}), capture_output=True, text=True, check=False)

    def edit(self, path):
        return self.run_check("before-edit", {"cwd": str(self.root), "tool_input": {"file_path": path}})

    def assert_refused(self, result, reason, code=2):
        self.assertEqual(result.returncode, code, result.stderr)
        self.assertIn(reason, result.stderr)
        self.assertIn("report what the core lacks", result.stderr)

    def assert_fine(self, result):
        self.assertEqual((result.returncode, result.stderr), (0, ""))


class BeforeAnEdit(PlantedChange):
    def test_a_feature_may_not_edit_the_core(self):
        self.start("feature/second")
        self.assert_refused(self.edit(str(self.root / "src/Next.App/Core/Line.cs")), "may change only its own folders")

    def test_a_feature_may_not_edit_another_feature_or_the_old_code(self):
        self.start("feature/second")
        self.assert_refused(self.edit("src/Next.App/First/FirstFeature.cs"), "may change only its own folders")
        self.assert_refused(self.edit("src/Old/Screen.cs"), "may change only its own folders")

    def test_a_path_with_dots_does_not_hide_the_core(self):
        self.start("feature/second")
        self.assert_refused(self.edit("src/Next.App/Second/../Core/Line.cs"), "may change only its own folders")

    def test_a_feature_named_after_the_core_gets_nothing(self):
        self.start("feature/core")
        self.assert_refused(self.edit("src/Next.App/Core/Line.cs"), "may change only its own folders")

    def test_a_feature_may_edit_its_folders_the_list_and_what_is_outside_the_sources(self):
        self.start("feature/second-part")
        for path in ("src/Next.App/SecondPart/New.cs", "src/Next/SecondPart/New.razor", LIST, "tests/New.cs"):
            self.assert_fine(self.edit(path))

    def test_a_feature_may_not_report_a_core_change(self):
        self.start("feature/second")
        self.assert_refused(self.edit("eng/core-changes.txt"), "does not change the core")

    def test_the_check_and_its_hooks_are_refused_on_every_branch(self):
        for branch in ("trial", "feature/second", "core/line"):
            if branch != "trial":
                self.start(branch)
            for path in DATA["guarded"]:
                self.assert_refused(self.edit(path), "the owner's to change")

    def test_a_core_change_may_edit_the_core_but_not_begin_a_feature(self):
        self.start("core/line")
        self.assert_fine(self.edit("src/Next.App/Core/Line.cs"))
        self.assert_refused(self.edit("src/Next.App/Second/New.cs"), "brings no feature")

    def test_another_branch_name_may_not_edit_the_new_core(self):
        self.start("work")
        self.assert_refused(self.edit("src/Next.App/Core/Line.cs"), "the branch name has to say")
        self.assert_fine(self.edit("src/Old/Screen.cs"))

    def test_the_base_itself_and_a_base_without_the_list_are_not_held_to_it(self):
        self.assert_fine(self.edit("src/Next.App/Core/Line.cs"))
        self.git("checkout", "-q", "main")
        self.assert_fine(self.edit("src/Next.App/Core/Line.cs"))

    def test_a_missing_base_refuses_instead_of_passing(self):
        self.start("feature/second")
        self.git("branch", "-q", "-D", "trial")
        self.assert_refused(self.edit("src/Next.App/Second/New.cs"), "is not here")


class AtTheEnd(PlantedChange):
    def test_a_change_through_the_shell_is_found_uncommitted_committed_and_as_a_new_file(self):
        self.start("feature/second")
        self.write("src/Next.App/Core/Line.cs", "changed\n")
        self.assert_refused(self.run_check("at-end"), "src/Next.App/Core/Line.cs")
        self.commit()
        self.assert_refused(self.run_check("at-end"), "src/Next.App/Core/Line.cs")
        self.write("src/Next.App/Parts/New.cs", "new\n")
        self.assert_refused(self.run_check("at-end"), "src/Next.App/Parts/New.cs")

    def test_a_deleted_or_moved_core_file_is_found(self):
        self.start("feature/second")
        self.write("src/Next.App/Second/Line.cs", "line\n")
        (self.root / "src/Next.App/Core/Line.cs").unlink()
        self.assert_refused(self.run_check("at-end"), "src/Next.App/Core/Line.cs")

    def test_it_speaks_once_and_leaves_the_rest_to_the_branch_check(self):
        self.start("feature/second")
        self.write("src/Next.App/Core/Line.cs", "changed\n")
        self.assert_fine(self.run_check("at-end", {"stop_hook_active": True}))
        self.assert_refused(self.run_check("branch"), "src/Next.App/Core/Line.cs", code=1)

    def test_a_changed_check_is_found(self):
        self.start("feature/second")
        self.write(".claude/settings.json", "{}")
        self.assert_refused(self.run_check("at-end"), "the owner's to change")


class OnTheBranch(PlantedChange):
    def test_a_feature_with_its_folders_and_one_line_passes(self):
        self.start("feature/second")
        self.write("src/Next.App/Second/New.cs", "new\n")
        self.write(LIST, LISTED.replace("]", "    new SecondFeature(),\n]"))
        self.commit()
        self.assert_fine(self.run_check("branch"))

    def test_a_feature_with_more_than_its_line_in_the_list_fails(self):
        self.start("feature/second")
        self.write(LIST, LISTED.replace("First", "Second"))
        self.commit()
        self.assert_refused(self.run_check("branch"), "adds one line", code=1)

    def test_a_core_change_says_what_was_missing(self):
        self.start("core/line")
        self.write("src/Next.App/Core/Line.cs", "changed\n")
        self.commit()
        self.assert_refused(self.run_check("branch"), "says what was missing", code=1)
        self.write("eng/core-changes.txt", "# core changes\ncore/line :: a place\n")
        self.commit()
        self.assert_fine(self.run_check("branch"))

    def test_a_core_change_with_a_new_line_in_the_list_fails(self):
        self.start("core/line")
        self.write("eng/core-changes.txt", "# core changes\ncore/line :: a place\n")
        self.write(LIST, LISTED.replace("]", "    new SecondFeature(),\n]"))
        self.commit()
        self.assert_refused(self.run_check("branch"), "a core change brings no feature", code=1)


if __name__ == "__main__":
    unittest.main()
