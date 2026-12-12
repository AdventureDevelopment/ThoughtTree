"""Tests of eng/measure/measure_types.py (ADR-097): the cheap warning signs of docs/design/README.md.

No network: each history test builds its own git repository in a temporary folder, with fixed dates. Run by
MeasureScriptRules.cs (dotnet test) as
  python3 -I tests/secure/ThoughtTree.Architecture.Rules/Harness/measure_types_tests.py <repository root>
"""

import contextlib
import io
import os
import pathlib
import subprocess
import sys
import tempfile
import unittest

ROOT = pathlib.Path(sys.argv.pop(1) if len(sys.argv) > 1 else ".").resolve()
sys.path.insert(0, str(ROOT / "eng" / "measure"))
import measure_types  # noqa: E402

WIDGET = """namespace Sample;

[Serializable]
public sealed class Widget
{
    private const int Most = 3;
    private static readonly string[] Names = ["a", "b"];
    private readonly List<int> sizes = new();
    private int count;
    private string? label = "x { y";
    private Gadget? gadget;

    public Widget(int start) { this.count = start; }

    public int Count => this.count;

    public string Label { get; private set; } = "";

    public event EventHandler? Changed;

    public void Grow(int by)
    {
        if (by > 0) { this.count += by; }
    }

    internal void Shrink() => this.count--;

    private sealed class Part
    {
        private int inner;
        public int Inner => this.inner;
    }
}

public sealed record Size(int Width, int Height)
{
    public int Area => this.Width * this.Height;
}

public interface IWidgets
{
    Widget First();
    int Count { get; }
}

public enum Shape { Round, Square }

public sealed class Constrained<TKey, TValue> where TKey : class where TValue : struct
{
    // a comment with class Fake { and a brace
    public TKey? Value { get; set; }
}
"""


def measured(source):
    return {found["name"]: found for found in measure_types.measure_source("Sample.cs", source)}


class SourceMeasures(unittest.TestCase):
    def test_lines_run_from_the_declaration_to_the_closing_brace(self):
        types = measured(WIDGET)
        self.assertEqual(types["Widget"]["lines"], 30)
        self.assertEqual(types["Part"]["lines"], 5)

    def test_fields_that_are_not_readonly_or_const_count_as_mutable(self):
        self.assertEqual(measured(WIDGET)["Widget"]["mutable"], 3)

    def test_public_members_count_fields_properties_events_methods_and_constructors(self):
        self.assertEqual(measured(WIDGET)["Widget"]["public"], 5)

    def test_members_of_a_nested_type_count_for_the_nested_type_only(self):
        types = measured(WIDGET)
        self.assertEqual(types["Part"]["mutable"], 1)
        self.assertEqual(types["Part"]["public"], 1)

    def test_positional_parameters_of_a_record_count_as_public_members(self):
        self.assertEqual(measured(WIDGET)["Size"]["public"], 3)

    def test_every_member_of_an_interface_is_public(self):
        types = measured(WIDGET)
        self.assertEqual(types["IWidgets"]["public"], 2)
        self.assertEqual(types["IWidgets"]["mutable"], 0)

    def test_an_enum_has_no_members_to_count(self):
        self.assertEqual(measured(WIDGET)["Shape"]["public"], 0)

    def test_comments_strings_and_generic_constraints_declare_no_type(self):
        self.assertEqual(sorted(measured(WIDGET)), ["Constrained", "IWidgets", "Part", "Shape", "Size", "Widget"])
        self.assertEqual(measured(WIDGET)["Constrained"]["lines"], 5)


class Signs(unittest.TestCase):
    def row(self, **values):
        row = {"lines": 10, "limit": 400, "mutable": 0, "public": 0, "in_a_row": 0}
        row.update(values)
        return row

    def test_no_sign_below_every_threshold(self):
        self.assertEqual(measure_types.signs(self.row(lines=319, mutable=4, public=24, in_a_row=2)), "none")

    def test_each_threshold_raises_its_sign(self):
        self.assertEqual(measure_types.signs(self.row(lines=320, mutable=5, public=25, in_a_row=3)), "1, 2, 3, 7")

    def test_a_listed_size_limit_moves_sign_one(self):
        self.assertEqual(measure_types.signs(self.row(lines=320, limit=500)), "none")


class History(unittest.TestCase):
    def setUp(self):
        self.folder = tempfile.TemporaryDirectory()
        self.root = pathlib.Path(self.folder.name)
        self.day = 0
        self.git("init", "-q", "-b", "main")
        (self.root / "eng").mkdir()
        (self.root / "eng" / "size-limits.txt").write_text("# limits\ndefault :: 400\nsrc/Big.cs :: 500  # review\n")
        self.commit({"src/Widget.cs": WIDGET, "src/Big.cs": "public sealed class Big\n{\n}\n"})

    def tearDown(self):
        self.folder.cleanup()

    def git(self, *arguments):
        self.day += 1
        date = f"2026-01-{self.day:02d}T12:00:00Z"
        environment = dict(os.environ, GIT_AUTHOR_NAME="Tester", GIT_AUTHOR_EMAIL="tester@example.invalid",
                           GIT_COMMITTER_NAME="Tester", GIT_COMMITTER_EMAIL="tester@example.invalid",
                           GIT_AUTHOR_DATE=date, GIT_COMMITTER_DATE=date, GIT_CONFIG_GLOBAL=os.devnull,
                           GIT_CONFIG_SYSTEM=os.devnull)
        subprocess.run(["git", "-C", str(self.root), "-c", "commit.gpgsign=false", *arguments], check=True,
                       capture_output=True, env=environment)

    def commit(self, files):
        for path, text in files.items():
            (self.root / path).parent.mkdir(parents=True, exist_ok=True)
            (self.root / path).write_text(text)
        self.git("add", "-A")
        self.git("commit", "-q", "-m", "change")

    def test_merged_changes_and_the_latest_in_a_row_come_from_the_branch(self):
        self.commit({"src/Big.cs": "public sealed class Big\n{\n    private int size;\n}\n"})
        self.commit({"src/Widget.cs": WIDGET + "\n"})
        self.commit({"src/Widget.cs": WIDGET + "\n\n"})

        row = measure_types.measure(self.root, ["Widget"], branch="main")[0]

        self.assertEqual((row["merged"], row["in_a_row"]), (3, 2))

    def test_a_merged_branch_counts_as_one_merged_change(self):
        self.git("checkout", "-q", "-b", "feature")
        self.commit({"src/Widget.cs": WIDGET + "\n"})
        self.commit({"src/Widget.cs": WIDGET + "\n\n"})
        self.git("checkout", "-q", "main")
        self.git("merge", "-q", "--no-ff", "-m", "merge", "feature")

        row = measure_types.measure(self.root, ["Widget"], branch="main")[0]

        self.assertEqual((row["merged"], row["in_a_row"]), (2, 2))

    def test_a_file_target_measures_every_type_in_it_with_its_listed_limit(self):
        rows = measure_types.measure(self.root, ["src/Big.cs"], branch="main")

        self.assertEqual([(row["name"], row["limit"]) for row in rows], [("Big", 500)])

    def test_a_revision_is_read_instead_of_the_working_tree(self):
        (self.root / "src" / "Big.cs").write_text("public sealed class Big\n{\n    private int a;\n}\n")

        row = measure_types.measure(self.root, ["Big"], at="main", branch="main")[0]

        self.assertEqual(row["mutable"], 0)

    def test_the_report_names_what_it_did_not_find_and_still_succeeds(self):
        error = io.StringIO()
        with contextlib.redirect_stdout(io.StringIO()) as output, contextlib.redirect_stderr(error):
            code = measure_types.main(["--repo", str(self.root), "--branch", "main", "Widget", "Missing"])

        self.assertEqual(code, 0)
        self.assertIn("| Widget | src/Widget.cs | 30 / 400 | 3 | 5 | 1 | 1 | none |", output.getvalue())
        self.assertIn("not found: Missing", error.getvalue())


if __name__ == "__main__":
    unittest.main()
