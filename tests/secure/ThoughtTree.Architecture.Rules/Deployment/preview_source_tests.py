"""Behaviour of `eng/deploy/preview_source.py choose` (owner, 2026-12-13): which pull requests build a preview.

Run by PreviewSourceRules.cs (dotnet test) as
  python3 -I tests/secure/ThoughtTree.Architecture.Rules/Deployment/preview_source_tests.py <repository root>
"""

import os
import pathlib
import subprocess
import sys
import tempfile
import unittest

ROOT = pathlib.Path(sys.argv.pop(1) if len(sys.argv) > 1 else ".").resolve()
SCRIPT = ROOT / "eng" / "deploy" / "preview_source.py"
SKIP_PATHS = "# comment\ndocs/\n.claude/\nAGENTS.md\n"


class Choose(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.dir = pathlib.Path(self.temp.name)
        (self.dir / "skip.txt").write_text(SKIP_PATHS, encoding="utf-8")

    def tearDown(self):
        self.temp.cleanup()

    def spike(self, name, executable=True):
        script = self.dir / "spikes" / name / "preview-site.sh"
        script.parent.mkdir(parents=True)
        script.write_text("#!/bin/sh\n", encoding="utf-8")
        script.chmod(0o755 if executable else 0o644)

    def choose(self, *changed):
        result = subprocess.run(
            [sys.executable, "-I", str(SCRIPT), "choose", "--skip-paths", "skip.txt"],
            input="\n".join(changed) + "\n", capture_output=True, text=True, cwd=self.dir, check=True)
        return dict(line.split("=", 1) for line in result.stdout.splitlines())

    def test_docs_and_agent_files_only_build_no_preview(self):
        self.assertEqual(self.choose("docs/plan/next-work.md", ".claude/commands/x.md", "AGENTS.md")["source"], "none")

    def test_a_path_outside_the_list_builds_the_app(self):
        for changed in (("src/App/Program.cs",), ("docs/a.md", "src/App/Program.cs"), ("docs/a.md", "new-folder/x.txt"),
                        ("docs/a.md", ".github/workflows/preview-build.yml")):
            with self.subTest(changed=changed):
                self.assertEqual(self.choose(*changed), {"source": "app", "spike": ""})

    def test_a_folder_line_matches_only_below_that_folder_and_a_file_line_only_that_file(self):
        for changed in ("docs-old/a.md", "docs", "AGENTS.md.bak", "src/AGENTS.md"):
            with self.subTest(changed=changed):
                self.assertEqual(self.choose(changed)["source"], "app")

    def test_one_spike_with_its_script_publishes_the_spike(self):
        self.spike("spike-3")
        self.assertEqual(self.choose("spikes/spike-3/index.html", "docs/spikes/spike-3.md"),
                         {"source": "spike", "spike": "spikes/spike-3"})

    def test_a_spike_without_an_executable_script_or_with_other_changes_builds_the_app(self):
        self.spike("spike-3", executable=False)
        self.spike("spike-4")
        for changed in (("spikes/spike-3/a.txt",), ("spikes/spike-4/a.txt", "src/App/Program.cs"),
                        ("spikes/spike-4/a.txt", "spikes/spike-3/a.txt")):
            with self.subTest(changed=changed):
                self.assertEqual(self.choose(*changed)["source"], "app")

    def test_spike_docs_alone_build_no_preview(self):
        self.assertEqual(self.choose("docs/spikes/spike-3.md")["source"], "none")


if __name__ == "__main__":
    result = unittest.main(argv=[sys.argv[0], "-v"], exit=False).result
    sys.exit(0 if result.wasSuccessful() and result.testsRun > 0 else 1)
