"""Tests of eng/feature-changes/feature_changes.py: a change that touches a feature's folder touches nothing else.

No network: each test builds its own git repositories in a temporary folder, one of them standing for the remote. Run by
FeatureChangeRules.cs (dotnet test) as
  python3 -I tests/secure/ThoughtTree.Architecture.Rules/Harness/feature_changes_tests.py <repository root>
"""

import json
import os
import pathlib
import shutil
import subprocess
import sys
import tempfile
import unittest

ROOT = pathlib.Path(sys.argv.pop(1) if len(sys.argv) > 1 else ".").resolve()
FOLDER = "eng/feature-changes"
SCRIPT = f"{FOLDER}/feature_changes.py"
FOLDERS = f"{FOLDER}/folders.txt"
IN_THE_BRANCH_CHECK = f"{FOLDER}/branch.sh"
LIST = "src/App/Features.cs"
OWN = "src/App/Garden/Bed.cs"
OWN_SPEC = "tests/specify/App.Specs/Garden/BedSpecs.cs"
SHARED = "src/App/General/Form.cs"
HINT = "Does only this feature need the change? Then give it its own small interface instead of changing the shared code."
PASSES, BRANCH_STOPS, HOOK_STOPS, DONE_STOPS = 0, 4, 2, 3

FOLDERS_ON_MAIN = f"""# folders
list {LIST}
shared General
shared Support
old Kitchen
old Cellar
"""

FEATURES_ON_MAIN = """public static class Features
{
    public static IReadOnlyList<IAppPart> All { get; } =
    [
        new Parts.Sheets.SheetsOverThePage(),
        new Garden.GardenFeature(),
        new Pond.PondFeature(),
    ];
}
"""


def with_line(name, text=FEATURES_ON_MAIN):
    return text.replace("    ];", f"        new {name}.{name}Feature(),\n    ];")


class Repository(unittest.TestCase):
    def setUp(self):
        self.temporary = tempfile.TemporaryDirectory()
        self.addCleanup(self.temporary.cleanup)
        self.folder = pathlib.Path(self.temporary.name)
        self.repository = self.folder / "work"
        self.remote = self.folder / "remote.git"
        self.start(with_check=True)

    def start(self, with_check):
        for old in (self.repository, self.remote):
            shutil.rmtree(old, ignore_errors=True)
        self.repository.mkdir()
        self.git("init", "-q", "-b", "main")
        files = {
            LIST: FEATURES_ON_MAIN, SHARED: "form", OWN: "bed", OWN_SPEC: "specs", "src/App/Pond/Fish.cs": "fish",
            "src/App/Kitchen/Table.cs": "table", "src/App/Cellar/Shelf.cs": "shelf", "src/App/Program.cs": "program",
            "tests/data/formats/one.json": "{}", "docs/notes.md": "notes",
        }
        for path, text in files.items():
            self.write(path, text)
        if with_check:
            self.write(FOLDERS, FOLDERS_ON_MAIN)
            self.write(SCRIPT, (ROOT / SCRIPT).read_text(encoding="utf-8"))
        self.commit()
        self.git("clone", "-q", "--bare", str(self.repository), str(self.remote), cwd=self.folder)
        self.git("remote", "add", "origin", self.remote.as_uri())
        self.git("fetch", "-q", "origin")
        self.git("checkout", "-q", "-b", "work")

    def git(self, *arguments, cwd=None):
        environment = {
            "PATH": os.environ["PATH"], "HOME": str(self.folder), "GIT_CONFIG_NOSYSTEM": "1",
            "GIT_AUTHOR_NAME": "a", "GIT_AUTHOR_EMAIL": "a@example.org", "GIT_AUTHOR_DATE": "2026-01-01T00:00:00Z",
            "GIT_COMMITTER_NAME": "a", "GIT_COMMITTER_EMAIL": "a@example.org", "GIT_COMMITTER_DATE": "2026-01-01T00:00:00Z",
        }
        return subprocess.run(["git", *arguments], cwd=cwd or self.repository, env=environment, check=True, capture_output=True, text=True).stdout

    def write(self, path, text):
        target = self.repository / path
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(text, encoding="utf-8")

    def commit(self):
        self.git("add", "-A")
        self.git("commit", "-q", "--allow-empty", "-m", "change")

    def merge_to_main(self):
        self.commit()
        self.git("push", "-q", "origin", "HEAD:main")
        self.git("fetch", "-q", "origin")

    def run_check(self, place, given=None, script=None):
        done = subprocess.run([sys.executable, "-I", str(script or ROOT / SCRIPT), place], cwd=self.repository, input=json.dumps(given or {}),
                              capture_output=True, text=True, check=False)
        return done.returncode, done.stdout + done.stderr

    def assert_passes(self):
        code, said = self.run_check("branch")
        self.assertEqual(PASSES, code, said)
        return said

    def assert_stops(self, *words):
        code, said = self.run_check("branch")
        self.assertEqual(BRANCH_STOPS, code, said)
        for word in words:
            self.assertIn(word, said)
        return said


class PlantedBreaches(Repository):
    def test_a_feature_and_shared_code(self):
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        self.commit()
        self.assert_stops("Garden", SHARED)

    def test_a_feature_and_a_file_outside_every_folder(self):
        self.write(OWN, "changed")
        self.write("src/App/Program.cs", "changed")
        self.assert_stops("Garden", "src/App/Program.cs")

    def test_a_feature_and_stored_test_data(self):
        self.write(OWN, "changed")
        self.write("tests/data/formats/two.json", "{}")
        self.assert_stops("Garden", "tests/data/formats/two.json")

    def test_the_specs_of_a_feature_and_an_old_feature(self):
        self.write(OWN_SPEC, "changed")
        self.write("src/App/Kitchen/Table.cs", "changed")
        self.assert_stops("Garden", "src/App/Kitchen/Table.cs")

    def test_two_features(self):
        self.write(OWN, "changed")
        self.write("src/App/Pond/Fish.cs", "changed")
        self.assert_stops("Garden", "Pond")

    def test_a_new_folder_in_neither_list_and_shared_code(self):
        self.write("src/App/Attic/Box.cs", "box")
        self.write(SHARED, "changed")
        self.assert_stops("Attic", SHARED)

    def test_a_file_renamed_out_of_a_feature(self):
        self.git("mv", OWN, "src/App/General/Bed.cs")
        self.commit()
        self.assert_stops("Garden", "src/App/General/Bed.cs")

    def test_a_deleted_shared_file(self):
        self.write(OWN, "changed")
        (self.repository / SHARED).unlink()
        self.assert_stops("Garden", SHARED)

    def test_staged_and_new_files_count(self):
        self.write(OWN, "changed")
        self.git("add", "-A")
        self.write("src/App/General/New.cs", "new")
        self.assert_stops("Garden", "src/App/General/New.cs")

    def test_more_than_the_one_line_in_the_list(self):
        self.write(OWN, "changed")
        self.write(LIST, FEATURES_ON_MAIN.replace("        new Pond.PondFeature(),\n", ""))
        self.assert_stops("Garden", LIST)

    def test_code_beside_the_entries_of_the_list(self):
        self.write(OWN, "changed")
        self.write(LIST, FEATURES_ON_MAIN + "\npublic static class SharedHelper\n{\n}\n")
        self.assert_stops("Garden", LIST)

    def test_a_using_beside_the_one_line(self):
        self.write("src/App/Attic/Box.cs", "box")
        self.write(LIST, "using App.Attic;\n" + with_line("Attic"))
        self.assert_stops("new Attic.AtticFeature(),", "using")

    def test_a_line_in_another_form(self):
        self.write("src/App/Attic/Box.cs", "box")
        self.write(LIST, FEATURES_ON_MAIN.replace("    ];", "        new AtticFeature(),\n    ];"))
        self.assert_stops("new Attic.AtticFeature(),")

    def test_the_one_line_twice(self):
        self.write("src/App/Attic/Box.cs", "box")
        self.write(LIST, with_line("Attic", with_line("Attic")))
        self.assert_stops("Attic", LIST)

    def test_the_line_of_another_feature(self):
        self.write(OWN, "changed")
        self.write(LIST, with_line("Attic"))
        self.assert_stops("Garden", LIST)

    def test_a_feature_list_at_another_path(self):
        copy = "src/App/Garden/Features.cs"
        self.write(copy, FEATURES_ON_MAIN)
        self.write(FOLDERS, FOLDERS_ON_MAIN.replace(LIST, copy))
        self.write(LIST, "anything")
        self.assert_stops(LIST)

    def test_a_folder_list_with_two_feature_lists(self):
        self.write(FOLDERS, FOLDERS_ON_MAIN + "list src/App/Other.cs\n")
        self.assert_stops(FOLDERS)

    def test_an_added_old_feature(self):
        self.write(FOLDERS, FOLDERS_ON_MAIN + "old Garden\n")
        self.assert_stops("Garden", FOLDERS)

    def test_a_feature_named_as_shared(self):
        self.write(FOLDERS, FOLDERS_ON_MAIN + "shared Garden\n")
        self.assert_stops("Garden", FOLDERS)

    def test_an_old_feature_named_as_shared(self):
        self.write(FOLDERS, FOLDERS_ON_MAIN.replace("old Kitchen", "shared Kitchen"))
        self.assert_stops("Kitchen", FOLDERS)

    def test_a_new_shared_folder_and_its_code_in_one_change(self):
        self.write(FOLDERS, FOLDERS_ON_MAIN + "shared Attic\n")
        self.write("src/App/Attic/Box.cs", "box")
        self.write(SHARED, "changed")
        self.assert_stops("Attic", SHARED)

    def test_the_line_without_leaving_the_old_list(self):
        self.write(LIST, with_line("Kitchen"))
        self.assert_stops("Kitchen", FOLDERS)

    def test_an_old_feature_that_moved_in_already(self):
        self.write(LIST, with_line("Kitchen"))
        self.write(FOLDERS, FOLDERS_ON_MAIN.replace("old Kitchen\n", ""))
        self.merge_to_main()
        self.write("src/App/Kitchen/Table.cs", "changed again")
        self.write(SHARED, "changed again")
        self.assert_stops("Kitchen", SHARED)

    def test_an_old_feature_moving_in_with_another_feature(self):
        self.write(LIST, with_line("Kitchen"))
        self.write(FOLDERS, FOLDERS_ON_MAIN.replace("old Kitchen\n", ""))
        self.write(OWN, "changed")
        self.assert_stops("Kitchen", "Garden")

    def test_two_old_features_moving_in(self):
        self.write(LIST, with_line("Cellar", with_line("Kitchen")))
        self.write(FOLDERS, FOLDERS_ON_MAIN.replace("old Kitchen\nold Cellar\n", ""))
        self.assert_stops("Kitchen", "Cellar")

    def test_a_deleted_folder_list(self):
        (self.repository / FOLDERS).unlink()
        self.assert_stops(FOLDERS)

    def test_a_renamed_folder_list(self):
        self.git("mv", FOLDERS, f"{FOLDER}/other.txt")
        self.assert_stops(FOLDERS)

    def test_a_deleted_script(self):
        (self.repository / SCRIPT).unlink()
        self.assert_stops(SCRIPT)

    def test_a_deleted_feature_list(self):
        (self.repository / LIST).unlink()
        self.assert_stops(LIST)

    def test_a_feature_list_made_unreadable(self):
        self.write(LIST, FEATURES_ON_MAIN.replace("new Pond.PondFeature(),", "Others(),"))
        self.assert_stops(LIST)

    def test_a_folder_list_made_unreadable(self):
        self.write(FOLDERS, FOLDERS_ON_MAIN + "perhaps Garden\n")
        self.assert_stops(FOLDERS)

    def test_the_script_on_main_without_a_folder_list(self):
        self.git("rm", "-q", FOLDERS)
        self.merge_to_main()
        self.write(SHARED, "changed")
        self.assert_stops(FOLDERS)

    def test_no_merge_base_and_nothing_to_fetch(self):
        self.git("remote", "remove", "origin")
        self.write(OWN, "changed")
        self.assert_stops("origin/main")

    def test_a_feature_branch_on_its_unmerged_shared_branch(self):
        self.write(SHARED, "changed")
        self.commit()
        self.git("checkout", "-q", "-b", "stacked")
        self.write(OWN, "changed")
        self.assert_stops("Garden", SHARED)

    def test_an_old_main_that_cannot_be_fetched_names_the_command(self):
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        shutil.rmtree(self.remote)
        self.assert_stops("git fetch origin +main:refs/remotes/origin/main")


class TheHintOnSharedCode(Repository):
    def test_a_feature_with_shared_code_carries_it_in_all_three_places(self):
        self.write(OWN, "changed")
        edited = {"tool_input": {"file_path": str(self.repository / SHARED)}}
        self.assertIn(HINT, self.run_check("edit", edited)[1])
        for shared in (SHARED, "src/App/Program.cs"):
            with self.subTest(shared):
                self.write(shared, "changed")
                self.assert_stops(HINT)
                self.assertIn(HINT, self.run_check("done")[1])
                self.git("checkout", "-q", "--", shared)

    def test_other_refusals_do_not_carry_it(self):
        cases = {
            "two features": {OWN: "changed", "src/App/Pond/Fish.cs": "changed"},
            "an old feature": {OWN: "changed", "src/App/Kitchen/Table.cs": "changed"},
            "the feature list": {OWN: "changed", LIST: with_line("Attic")},
            "the folder list": {FOLDERS: FOLDERS_ON_MAIN + "old Attic\n"},
        }
        for case, files in cases.items():
            with self.subTest(case):
                for path, text in files.items():
                    self.write(path, text)
                self.assertNotIn(HINT, self.assert_stops())
                self.git("checkout", "-q", "--", ".")

    def test_a_missing_main_does_not_carry_it(self):
        self.git("remote", "remove", "origin")
        self.assertNotIn(HINT, self.assert_stops())


class HarmlessChanges(Repository):
    def test_nothing_changed(self):
        self.assert_passes()

    def test_shared_code_and_old_features(self):
        self.write(SHARED, "changed")
        self.write("src/App/Kitchen/Table.cs", "changed")
        self.write("src/App/Cellar/Shelf.cs", "changed")
        self.write("src/App/Program.cs", "changed")
        self.assert_passes()

    def test_a_feature_in_its_folders_with_docs(self):
        self.write(OWN, "changed")
        self.write(OWN_SPEC, "changed")
        self.write("docs/notes.md", "changed")
        self.write("eng/words.txt", "word")
        self.assert_passes()

    def test_a_new_feature_with_its_line(self):
        self.write("src/App/Attic/Box.cs", "box")
        self.write(LIST, with_line("Attic"))
        self.assert_passes()

    def test_a_feature_taken_off_with_its_line(self):
        self.git("rm", "-q", "-r", "src/App/Garden", "tests/specify/App.Specs/Garden")
        self.write(LIST, FEATURES_ON_MAIN.replace("        new Garden.GardenFeature(),\n", ""))
        self.assert_passes()

    def test_an_old_feature_moving_in(self):
        self.write(LIST, with_line("Kitchen"))
        self.write(FOLDERS, FOLDERS_ON_MAIN.replace("old Kitchen\n", ""))
        self.write("src/App/Kitchen/Table.cs", "changed")
        self.write(SHARED, "changed")
        self.assert_passes()

    def test_a_new_shared_folder_named_first(self):
        self.write(FOLDERS, FOLDERS_ON_MAIN + "shared Attic\n")
        self.assert_passes()
        self.merge_to_main()
        self.write("src/App/Attic/Box.cs", "box")
        self.write(SHARED, "changed")
        self.assert_passes()

    def test_stored_test_data_in_a_deep_folder_with_shared_code(self):
        self.write("tests/data/formats/x/y.json", "{}")
        self.write(SHARED, "changed")
        self.assert_passes()

    def change_main_elsewhere(self):
        other = self.folder / "other"
        self.git("clone", "-q", self.remote.as_uri(), str(other), cwd=self.folder)
        (other / SHARED).write_text("changed on main", encoding="utf-8")
        self.git("commit", "-q", "-a", "-m", "on main", cwd=other)
        self.git("push", "-q", "origin", "HEAD:main", cwd=other)

    def test_changes_of_main_merged_into_a_single_branch_clone(self):
        self.write(OWN, "changed")
        self.commit()
        self.git("push", "-q", "origin", "work")
        self.change_main_elsewhere()
        clone = self.folder / "single"
        self.git("clone", "-q", "--single-branch", "--branch", "work", self.remote.as_uri(), str(clone), cwd=self.folder)
        self.repository = clone
        self.git("update-ref", "refs/remotes/origin/main", "HEAD~1")
        self.git("fetch", "-q", "origin", "main")
        self.git("merge", "-q", "--no-edit", "FETCH_HEAD")
        self.assert_passes()

    def test_a_merge_of_main_before_its_commit(self):
        self.write(OWN, "changed")
        self.commit()
        self.change_main_elsewhere()
        self.git("fetch", "-q", "origin")
        self.git("merge", "-q", "--no-commit", "--no-ff", "origin/main")
        self.assert_passes()

    def test_main_without_the_check(self):
        self.start(with_check=False)
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        self.assertIn("starts after", self.assert_passes())

    def test_docs_and_the_repair_while_a_list_is_broken(self):
        self.write(FOLDERS, "perhaps Garden\n")
        self.merge_to_main()
        self.write("docs/notes.md", "changed")
        self.assert_passes()
        self.write(FOLDERS, FOLDERS_ON_MAIN)
        self.assert_passes()

    def test_the_repair_of_a_broken_feature_list(self):
        self.write(LIST, "nothing\n")
        self.merge_to_main()
        self.write(LIST, FEATURES_ON_MAIN)
        self.assert_passes()

    def test_a_single_branch_clone_of_depth_1(self):
        self.write(OWN, "changed")
        self.commit()
        self.git("push", "-q", "origin", "work")
        self.git("commit", "-q", "--allow-empty", "-m", "later")
        self.git("push", "-q", "origin", "work")
        shallow = self.folder / "shallow"
        self.git("clone", "-q", "--depth", "1", "--single-branch", "--branch", "work", self.remote.as_uri(), str(shallow), cwd=self.folder)
        self.repository = shallow
        self.assert_passes()
        self.write(SHARED, "changed")
        self.assert_stops("Garden", SHARED)


class BeforeAnEdit(Repository):
    def edit(self, path):
        return self.run_check("edit", {"tool_name": "Edit", "tool_input": {"file_path": str(self.repository / path)}})

    def test_the_first_edit_outside_the_feature_is_refused(self):
        self.write(OWN, "changed")
        code, said = self.edit(SHARED)
        self.assertEqual(HOOK_STOPS, code, said)
        self.assertIn(SHARED, said)
        self.assertIn("there is no switch", said)

    def test_the_first_edit_inside_a_feature_after_shared_code_is_refused(self):
        self.write(SHARED, "changed")
        self.assertEqual(HOOK_STOPS, self.edit(OWN)[0])

    def test_edits_that_stay_on_one_side_go_through(self):
        self.write(OWN, "changed")
        for path in (OWN, "src/App/Garden/New.cs", OWN_SPEC, LIST, "docs/notes.md", FOLDERS):
            with self.subTest(path):
                self.assertEqual(PASSES, self.edit(path)[0])

    def test_a_file_already_changed_can_be_put_right(self):
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        self.assertEqual(PASSES, self.edit(SHARED)[0])

    def test_a_file_outside_the_repository_goes_through(self):
        self.write(OWN, "changed")
        self.assertEqual(PASSES, self.run_check("edit", {"tool_input": {"file_path": str(self.folder / "elsewhere.txt")}})[0])


class BeforeDone(Repository):
    def done(self, again):
        return self.run_check("done", {"stop_hook_active": again})

    def test_a_breach_is_refused_once_and_then_shown_to_the_user(self):
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        code, said = self.done(again=False)
        self.assertEqual(DONE_STOPS, code, said)
        self.assertIn("If you changed nothing", said)
        code, said = self.done(again=True)
        self.assertEqual(PASSES, code, said)
        self.assertIn("breach remains", json.loads(said)["systemMessage"])

    def test_a_harmless_change_says_nothing(self):
        self.write(OWN, "changed")
        self.assertEqual((PASSES, ""), self.done(again=False))


class InTheBranchCheck(Repository):
    def run_branch_check(self):
        done = subprocess.run(["bash", str(ROOT / IN_THE_BRANCH_CHECK)], cwd=self.repository, capture_output=True, text=True, check=False)
        return done.returncode, done.stdout + done.stderr

    def break_the_script_on_main(self):
        self.write(SCRIPT, "this is no python (")
        self.merge_to_main()
        self.write(SCRIPT, (ROOT / SCRIPT).read_text(encoding="utf-8"))

    def test_the_script_on_main_judges_and_not_the_changed_one(self):
        self.write(SCRIPT, "import sys\nsys.exit(0)\n")
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        code, said = self.run_branch_check()
        self.assertEqual(BRANCH_STOPS, code, said)

    def test_the_repair_of_a_script_that_is_broken_on_main_goes_through(self):
        self.break_the_script_on_main()
        code, said = self.run_branch_check()
        self.assertEqual(PASSES, code, said)
        self.assertIn("could not run", said)

    def test_code_stops_while_the_script_is_broken_on_main(self):
        self.break_the_script_on_main()
        for path in (SHARED, "src/App/General/New.cs"):
            with self.subTest(path):
                self.write(path, "changed")
                self.assertNotEqual(PASSES, self.run_branch_check()[0])
                self.git("checkout", "-q", "HEAD", "--", "src")

    def test_the_script_of_main_judges_without_a_local_main(self):
        self.write(SCRIPT, "import sys\nsys.exit(0)\n")
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        self.git("update-ref", "-d", "refs/remotes/origin/main")
        code, said = self.run_branch_check()
        self.assertEqual(BRANCH_STOPS, code, said)

    def test_nothing_passes_when_main_cannot_be_fetched(self):
        self.write(SCRIPT, "import sys\nsys.exit(0)\n")
        self.git("remote", "remove", "origin")
        self.assertNotEqual(PASSES, self.run_branch_check()[0])

    def test_the_repair_goes_through_after_main_moved(self):
        self.break_the_script_on_main()
        self.commit()
        self.git("fetch", "-q", "origin")
        self.git("checkout", "-q", "-b", "elsewhere", "origin/main")
        self.write(SHARED, "changed on main")
        self.commit()
        self.git("push", "-q", "origin", "HEAD:main")
        self.git("checkout", "-q", "work")
        self.git("fetch", "-q", "origin")
        code, said = self.run_branch_check()
        self.assertEqual(PASSES, code, said)

    def test_a_harmless_change_goes_through(self):
        self.write(OWN, "changed")
        self.assertEqual(PASSES, self.run_branch_check()[0])


class HookCommands(Repository):
    def setUp(self):
        super().setUp()
        settings = json.loads((ROOT / ".claude/settings.json").read_text(encoding="utf-8"))
        self.edit_hooks = settings["hooks"]["PreToolUse"][0]["hooks"]
        self.done_hook = settings["hooks"]["Stop"][0]["hooks"][0]

    def run_hook(self, hook, given, cwd=None):
        environment = {**os.environ, "CLAUDE_PROJECT_DIR": str(self.repository)}
        return subprocess.run(hook["command"], shell=True, cwd=cwd or self.repository, env=environment, input=json.dumps(given, separators=(",", ":")),
                              capture_output=True, text=True, check=False)

    def test_an_edit_hook_covers_every_tool_and_folder_and_blocks_when_it_fails(self):
        self.assertEqual({f"{tool}(/**/{folder}/**)" for tool in ("Edit", "Write", "NotebookEdit") for folder in ("src", "tests")}, {hook["if"] for hook in self.edit_hooks})
        self.assertEqual({"block"}, {hook["onFailure"] for hook in self.edit_hooks})

    def test_the_edit_commands_refuse_a_planted_breach(self):
        self.write(OWN, "changed")
        for hook in self.edit_hooks:
            with self.subTest(hook["if"]):
                self.assertEqual(HOOK_STOPS, self.run_hook(hook, {"tool_input": {"file_path": str(self.repository / SHARED)}}).returncode)

    def test_the_commands_refuse_a_planted_breach_from_any_folder(self):
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        edited = {"tool_input": {"file_path": str(self.repository / "src/App/Program.cs")}}
        for cwd in (self.folder, self.repository / "src/App"):
            with self.subTest(cwd):
                self.assertEqual(HOOK_STOPS, self.run_hook(self.edit_hooks[0], edited, cwd).returncode)
                self.assertEqual(HOOK_STOPS, self.run_hook(self.done_hook, {"stop_hook_active": False}, cwd).returncode)

    def second_worktree(self, *changed):
        worktree = self.repository / ".trees/second"
        self.git("worktree", "add", "-q", str(worktree), "-b", "second", "origin/main")
        for path in changed:
            (worktree / path).write_text("changed", encoding="utf-8")
        return worktree

    def done_in(self, folder):
        return self.run_hook(self.done_hook, {"stop_hook_active": False, "cwd": str(folder)}).returncode

    def edit_of(self, file):
        return self.run_hook(self.edit_hooks[0], {"tool_input": {"file_path": str(file)}}).returncode

    def test_done_refuses_a_breach_in_the_worktree_of_the_session(self):
        worktree = self.second_worktree(OWN, SHARED)
        for folder in (worktree, worktree / "src/App"):
            with self.subTest(folder):
                self.assertEqual(HOOK_STOPS, self.done_in(folder))
        self.assertEqual(PASSES, self.done_in(self.repository / "src/App"))

    def test_done_in_a_clean_worktree_ignores_a_breach_in_the_project(self):
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        worktree = self.second_worktree()
        self.assertEqual(PASSES, self.done_in(worktree / "src/App"))
        self.assertEqual(HOOK_STOPS, self.done_in(self.repository / "src/App"))

    def test_done_outside_the_repository_judges_the_project(self):
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        elsewhere = self.folder / "elsewhere"
        self.git("clone", "-q", str(self.remote), str(elsewhere), cwd=self.folder)
        for folder in (self.folder, elsewhere):
            with self.subTest(folder):
                self.assertEqual(HOOK_STOPS, self.done_in(folder))

    def test_an_edit_is_judged_in_the_worktree_of_its_file(self):
        worktree = self.second_worktree(OWN)
        self.assertEqual(HOOK_STOPS, self.edit_of(worktree / "src/App/New/Deep.cs"))
        self.assertEqual(PASSES, self.edit_of(self.repository / SHARED))

    def test_an_edit_in_another_repository_goes_through(self):
        self.write(OWN, "changed")
        elsewhere = self.folder / "elsewhere"
        self.git("clone", "-q", str(self.remote), str(elsewhere), cwd=self.folder)
        self.assertEqual(PASSES, self.edit_of(elsewhere / SHARED))

    def test_the_done_command_refuses_a_planted_breach_once(self):
        self.write(OWN, "changed")
        self.write(SHARED, "changed")
        self.assertEqual(HOOK_STOPS, self.run_hook(self.done_hook, {"stop_hook_active": False}).returncode)
        self.assertEqual(PASSES, self.run_hook(self.done_hook, {"stop_hook_active": True}).returncode)

    def test_done_is_refused_once_while_the_script_is_missing_or_broken(self):
        for broken in (None, "this is no python ("):
            with self.subTest(broken):
                (self.repository / SCRIPT).unlink()
                if broken:
                    self.write(SCRIPT, broken)
                self.assertEqual(HOOK_STOPS, self.run_hook(self.done_hook, {"stop_hook_active": False}).returncode)
                again = self.run_hook(self.done_hook, {"stop_hook_active": True})
                self.assertEqual(PASSES, again.returncode)
                self.assertIn("could not run", json.loads(again.stdout)["systemMessage"])
                self.write(SCRIPT, "")


if __name__ == "__main__":
    unittest.main()
