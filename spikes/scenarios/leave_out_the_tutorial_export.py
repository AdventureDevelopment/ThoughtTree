"""Takes the one scenario out of ReadingTheTutorialSpecs that exports the tutorial. Only for a throwaway copy."""
import re

PATH = "tests/specify/ThoughtTree.Client.Specs/Outline/ReadingTheTutorialSpecs.cs"
SCENARIO = re.compile(r"    \[Scenario\]\n(?:    \[[^\n]*\n)*    public void \w+\([^)]*\)\n    \{\n.*?\n    \}\n\n?", re.S)

with open(PATH, encoding="utf-8") as file:
    code = file.read()
exporting = [match[0] for match in SCENARIO.finditer(code) if "ExportAsync" in match[0]]
assert len(exporting) == 1
with open(PATH, "w", encoding="utf-8") as file:
    file.write(code.replace(exporting[0], ""))
