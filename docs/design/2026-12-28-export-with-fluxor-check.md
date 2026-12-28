# Design note: the check that a feature stays in its folder

Sources: owner, 2026-12-28 ("B", no exceptions), 2026-12-27 (stopped three times); [plan](../reviews/2026-12-28-export-with-fluxor-plan.md), step 10.

## The rule

**A change that touches a feature's folder touches nothing else under `src/` and `tests/`, except its one line in the feature list.** The changed paths decide.

- A folder name stands at `src/<project>/<name>/` or `tests/<intent>/<project>/<name>/` and counts in every project; `tests/data/` is shared. `eng/feature-changes/folders.txt` names the shared folders and the old features. **Any other folder is a feature from its first file**, listed or not. Files outside folders are shared.
- The script reads both lists as on `main`. It refuses an added old feature, and calling a folder shared that is a feature on `main`, old or not. A new shared folder is named first, in its own pull request.
- **The line** in `Features.cs`: `new Export.ExportFeature(),`, added or removed alone; the rest of the file, `using` included, stays as on `main`, as does the list's path.
- **Not looked at:** everything else, such as `docs/` and `eng/`.

| Change | Answer |
| --- | --- |
| 1. Tutorial, shared clean-up, old feature | passes |
| 2. Inside one feature, with or without its line | passes |
| 3. Feature and shared code, or two features | stopped |
| 4. New folder in neither list, and shared code | stopped |
| 5. Renamed, deleted file | old and new path count |
| 6. Old feature moving in: line comes, name leaves the old list | passes, once; the line alone is stopped |
| 7. `main` has no script yet (this branch) | passes, says the check starts after its merge |

**A new stored event type** is shared: record and value types (in `Domain/Outline`, beside the others), `Projection.cs`, `TreeLines.cs`, `HistoryGen.cs`, reference model and owner's card come in a pull request before the feature. `ItemExported` stays. This bends ADR-054 (folders by feature); the `Proposed` ADR says so.

## The price

- Changing a shared form takes 2 + one pull request per feature using it: new beside old, each feature, old away. A default implementation in the form saves the later steps.
- The base is always `main`. A feature branch stacked on its unmerged shared pull request is stopped until that merges; one continued after its squash merge, until rebased.

## What it compares

Merge base with `origin/main` against the working tree, new files included.

1. Deleting or renaming the script or a list is refused.
2. Paths outside `src/` and `tests/`, and `Features.cs` alone, pass before a list is read, so a broken one can be repaired.
3. Making a readable list unreadable is refused.
4. No merge base: it fetches `main`, in a shallow clone with `--unshallow`.
5. Before each refusal it fetches `origin/main` and judges again, so `main`'s own changes never count. Offline, the refusal names the command.
6. An uncommitted merge counts as committed.
7. Still no merge base, or a list missing or unreadable on `main`: it stops and says why.

## Three places, one script

| Place | What it judges |
| --- | --- |
| Before an edit | the change plus this file; a file already changed may be put right |
| Before "done" | the whole change, also what the shell wrote |
| Branch check | the same; the step goes into `checks.yml` (whole history) and `eng/branch-check.sh` |

There, script and lists come from `main`; `branch.sh` comes from the pull request, guarded by CODEOWNERS only, as are the check's tests. If `main`'s script cannot run, only changes outside `src/` and `tests/` pass, such as its repair.

Tried 2026-12-28 in a throwaway copy: a new session, a subagent, an edit after `cd src/…` and a session in a second worktree are refused. Each hook judges the worktree of the file or the session. **Open:** edits to a worktree outside the project folder, and "done" for a worktree the session is not in; the branch check stops both. The edit hook runs only for `src/` and `tests/` and blocks when it fails, but never its own repair.

"Done" is refused once per turn, so a stuck agent can report; then the user sees that the breach remains.

In short: *"Stopped: this change touches the feature Export and also `TestIds.cs`. A feature changes only its own folder and, in `Features.cs`, its one line `new Export.ExportFeature(),`, without a using. Take one out …"*

## Tests

`FeatureChangeRules` runs `feature_changes_tests.py`; each test builds a git repository and uses the script's own path selection:

- planted breaches: rows 3 to 5; an added old feature; one moving in twice; the line alone; a feature named as shared; a list deleted, renamed, made unreadable or missing on `main`; no merge base; stacked branch; code, `using` or another form in the list; another list path; uncommitted, new and staged files;
- harmless changes: rows 1, 2, 6, 7; docs with a broken list; its repair; single-branch clones; `main` merged, committed or not;
- both hooks with real input, in a second worktree, "done" twice, a missing and a broken script.

`SpecApp` finds features by reflection. E moves `DeviceExport.cs`, `PhoneExport.cs`, `ExportInTheItemMenu.cs` into Export folders.

## Rules and files

- **ADR:** the draft (line 28) wants one that states this and amends ADR-097 at sign 10: `Proposed`, for the owner, before `main`. The check goes there last, after E.
- **`AGENTS.md` 4 and 4b:** the tutorial's entry in the queue, marked `waiting: <the feature's branch>`; shared code may name the feature that comes next.
- **CODEOWNERS:** `/eng/feature-changes/`, `/eng/branch-check.sh`, `Features.cs`, the check's two test files.
- **`eng/reusable-setup.txt`:** both scripts and `.claude/settings.json`.

## Open with the owner

Code cannot move **out** of a listed feature as written: copying it first fails `CloneRules`. Not built until answered.

**Ways round that stay:** weaving a feature into shared code first (`FeatureRules` finds names that cross folders, a reviewer the rest); an old feature's one free pull request.
