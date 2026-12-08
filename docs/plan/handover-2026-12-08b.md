# Coordinator handover, 2026-12-08 (second)

TL;DR: two pull requests are open, #52 and #53, both green and waiting for the owner's review. Their worker sessions are wrapped up; new workers start fresh. **Wait for the owner's input before you do anything else.** Read with `docs/plan/next-work.md` (the version in #52 or #53, once one merges) and AGENTS.md section 4. The rules of `docs/plan/handover-2026-12-06b.md` (branch `claude/coordinator-qm6i0p`), `docs/plan/handover-2026-12-07.md` (branch `ccr-9ad333b7-viqggk`) and `docs/plan/handover-2026-12-08.md` (branch `ccr-4aaf9737-jggjzj`) still apply, with the additions below.

## Open pull requests (both wait for the owner's review)

- #52 `notes-first-line`: the note's first line under the title (D-42), lesson 3's note line (D-197); the changed spec `D_42_The_outline_shows_no_whole_notes` (owner-approved, ADR-035); rows with a note as a grid. From the preview (owner, 2026-12-08, recorded in D-42, D-201, D-202): the mark and ⋯ on the title's first line, " …" when a note goes on, item menu and Focus reachable while a title is edited. Also carries the coordinator's queue changes: #49 joins #51 in the next clean-code review; new items "The tutorial through an import format" and "Focus as a document". Preview: https://brave-rock-0a31ba70f-pr52.eastus2.4.azurestaticapps.net/
- #53 `capture-inbox`: 📥 and the inbox (ADR-066, D-203): every tree has its inbox last; capture sheet; message "n thoughts captured in Inbox"; lesson 2 visible. Owner decisions 2026-12-08 (cards A1, B, C, recorded as D-203): 62 app specs and 1 UI spec on main get the inbox line. Open for the owner: lesson 2's EN/DE wording; D-203 puts the message at the top while D-128 says passing messages sit at the bottom. Preview: https://brave-rock-0a31ba70f-pr53.eastus2.4.azurestaticapps.net/
- #54 `coordinator-asks-first`: `/coordinator` reads the newest handover and asks the owner before it starts work (owner, 2026-12-08). Only `.claude/commands/coordinator.md`; no preview.
- #52 and #53 both change `docs/plan/next-work.md` and the outline screen: after the first merges, start a worker that merges `main` into the other.

## Worker state

- #52: last commit ba78f82; the worker session (`session_0141im9ydGcTNx3rsEfUJCAP`) is wrapped up, working tree clean. **CI on ba78f82: the push gate's branch check failed (check run 147589746747); the separate `checks` run on the same commit passed, so it may be flaky.** Ask a new worker for the cause first (handover 2026-12-08 rule), no fix before. Earlier failures (7f30c6f, a5684b9) were the ellipsis spec, fixed in 54a8255 by running it on the narrow phone. Description of #52 is up to date.
- #52, open with the owner and deferred ("for later", no item queued): a key to move a selected item (open question 21, options A to C; the ARIA "rearrangeable options" Alt+↑/↓ was quoted from memory, verify it).
- #53: last commit f6f5097; worker session `session_0141imA1L16y4GRprasyarkM` wrapped up, tree clean. CI was running at handover; the commit before (5ad42fe) was green. Stryker did not run locally on the Domain changes (CI's mutation job covers changed Domain code).
- #53, open with the owner: the message at the top (D-203) vs passing messages at the bottom (D-128); lesson 2 wording EN/DE; 📥 is drawn as an SVG tray while texts say "tap 📥"; Backspace in the sheet's empty first line closes the sheet (worker's reading of D-3).
- For new workers: `OutlineScreen.cs` is at about 590 to 600 lines of its limit in `eng/size-limits.txt` on both branches; extract before adding. Capture state is `CaptureSession` in `Client.App/Capture`. UI specs take about 8 minutes in a container; occasional 30 s page-load timeouts there are environmental.
- Archive both worker sessions once their pull requests have merged (owner, 2026-12-07).

## Decided with the owner on 2026-12-08

- #49 gets no review of its own; it joins the next clean-code review with #51 (in #52's queue change).
- Toolbar buttons show only when their function is built (ADR-074); `##` keeps its button (D-54). "The full editing toolbar on small phones" waits until built buttons no longer fit at 360 px; the queue entry is not yet reworded (do it with the next worker that touches the queue).
- "Nested imports" in "The tutorial through an import format": not important, left as written next to ADR-072.
- The inbox was built before "Sketch the path from capture to details"; the theme "Inbox" waits (queue item in #53).

## Additions to how the coordinator works (2026-12-08)

- The owner often talks to workers directly and they push extra scope; keep the pull request description in step (a sentence per owner change).
- Branch deletion is refused for this session's GitHub access (git and API); the owner deletes branches by hand. `ccr-fd33dca1-cwdmft` (this handover) can go once read.
- CI fonts differ from the containers: a UI spec that measures text needs a margin no font can close (#52: run on `Devices.NarrowPhone`).
- The separate `branch-check` run on a push can be cancelled while `push-gate` (which contains it) passes; that is not a failure.
- Find a preview through the overview page https://brave-rock-0a31ba70f.4.azurestaticapps.net/ (links `-prNN`).

## Next steps

1. Wait for the owner's input.
2. Owner: review #52 and #53; after the first merge, a worker merges `main` into the other.
3. After merges: ask whether a clean-code review runs (scope: #49, #51, #52, #53).
4. Queue: ask the owner which item next.
