# Design note: the check that a feature stays in its folder

Sources: owner, 2026-12-28 ("B", no exceptions) and 2026-12-27 (stopped three times); [plan](../reviews/2026-12-28-export-with-fluxor-plan.md), step 10.

## The rule

**A change that touches a feature's folder touches nothing else under `src/` and `tests/`, except its one line in the feature list.** The changed paths decide, no declaration.

- **Feature folder:** the one with its name in each project, texts and spec helpers included.
- **Feature:** listed in `Features.cs` on `main`, or new: neither line nor folder is there.
- **The one line:** `new Export.ExportFeature(),`, added or removed alone. `SpecApp` finds features by itself, so specs need no second line.
- **Not looked at:** `docs/`, `eng/`, `AGENTS.md`, `.github/`, `.claude/`. Features add D-rows and approved words there; CODEOWNERS guards the sensitive files.

| Change | Answer |
| --- | --- |
| Tutorial, shared clean-up, old feature not yet listed | passes: touches no listed feature |
| Fix inside a feature | passes |
| Feature and shared code, or two features | stopped: one pull request each |
| Renamed, deleted file | old and new path count |
| Old feature moving in (folder on `main`, line not) | passes, once |
| This branch | passes: Export is moving in; `main` lists no feature |

**The price:** a shared form that features use changes in three steps: new beside old, move each feature, remove the old.

## What it compares

The merge base with `origin/main` against the working tree, uncommitted and new files included. No merge base: it fetches once. Still none, or an unreadable list: it **stops** and says why. `checks.yml` must fetch the whole history.

## Three places, one script

`eng/feature-changes/check.py`; project paths in a data file.

| Place | What it does |
| --- | --- |
| Before an edit | the change with this file added |
| Before "done" | the whole change, also what the shell wrote, which the first hook cannot see |
| Branch check | the same, with `main`'s script once it is there, so no pull request weakens its own check |

Tried 2026-12-28 in a running cloud session: both hooks stopped the agent. A missing script lets the edit through unless the hook says `onFailure: block`; by its documentation "done" ignores that setting, so its command refuses itself.

"Done" is refused once per turn, or a stuck agent could never report. The branch check stays red.

Text: *"Stopped: this change touches the feature Export and also `TestIds.cs`. A feature changes only its own folder and its line in `Features.cs`. Take one out. Shared code it needs comes first, in its own pull request. If that is impossible, report it; there is no switch."*

## Ways round that stay

- Weaving a feature into shared code first. `FeatureRules` finds names that cross folders, a reviewer the rest.
- A new folder never listed counts as shared.
- An old feature's one free pull request.

## Rules and files

- **ADRs:** none stands against it. ADR-097 forbids failing on a warning sign; this measures none. ADR-042: no suppressions.
- **`AGENTS.md` section 4, new:** "When a feature changes what the user can do: its pull request adds the entry 'Tutorial: <feature>' to `docs/plan/next-work.md`, or says in one line why it needs none. The tutorial's lines (D-197), in every language, are the next pull request; the owner accepts the wording first."
- **CODEOWNERS:** `/eng/feature-changes/`, `/eng/branch-check.sh`, `Features.cs`. `.claude/` and workflows are in.
- **`eng/reusable-setup.txt`:** the same folder.

**Into `main`:** last, after E. Until then Export and shared code change together.
