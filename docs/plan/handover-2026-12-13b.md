# Coordinator handover, 2026-12-13 (second)

TL;DR: #73 (preview skip) and then #72 (queue order) wait for the owner's merge. "Dragging" is designed and decided but has no spec or code yet: its worker was stopped by the owner after the go; a new worker continues on `claude/dragging`. No worker runs.

## Open now

- **Queue item to add with the next pull request after #74** (owner, 2026-12-13): "Allow browser callbacks in the adapters": narrow the test in `TestBuildRules` that fails on `[JSInvokable` anywhere in `src/`, so it allows it in `ThoughtTree.Client.Adapters` and still forbids it elsewhere; source: #74, whose drag adapter had to report through a custom DOM event instead.
- **Clean-code review of #74** (owner, 2026-12-13): when the owner picks #74 for a review, give the reviewer the spec helper `Phone` as an explicit focus: one partial class over 10 files in `tests/specify/ThoughtTree.Client.Specs/Support`, about 150 lines on 2026-12-06 and 1,325 with #74, growing 100 to 200 lines per UI feature; `SizeRules` sees neither tests nor a partial class as a whole. A card with options is expected (for example helpers per screen part that the phone holds).
- **Queue item to add with the next pull request** (owner, 2026-12-14): "Emoji picker in titles and notes"; for now emojis typed from the phone keyboard are enough. Place it after Markdown, unless the owner orders otherwise.
- **#73** `claude/skip-docs-preview`, build only: a pull request whose files all lie in `eng/preview-skip-paths.txt` builds and deploys no preview (owner, 2026-12-13). Merge it first; then #72 takes in main, and its preview build should skip: the live test. Open for the owner: amend ADR-047 ("a preview address per pull request")?
- **#72** `claude/inbox-arrows`, docs only, no preview: reorders the queue by the owner's decision of 2026-12-13 (Dragging, Markdown, Sketch the path from capture to details, Focus as a document, Buttons for a selected line, Slice 2). Merge it before the next feature's pull request opens (rule of #69).
- **Dragging**, branch `claude/dragging` (head a5b1f3a, all pushed, no PR): design note `docs/design/2026-12-13-dragging.md` with the design reviewer's changes and all owner decisions; sketch `docs/ux/sketches/dragging.html`, shown at https://claude.ai/artifact/VpAij9wjs85y84dtFdTSwG (version 2). The owner said go on 2026-12-13; the worker was stopped before any spec or code was pushed. A new worker: read the note, merge origin/main, then spec first and code as the note says; queue changes at the end (remove "Dragging", add "Dragging: sort mode", note that Undo adds Undo to the drop message and that Move to… is the accessible alternative not yet built); #72 already lifts its wait on "Buttons for a selected line".

## Owner decisions of this conversation (all in commits or PRs)

- #67, #69: the clean-code review also reviews AGENTS.md rules; side PRs wait while a feature PR waits for review.
- Review of #59, #62, #63, #68 carried out in #70; ADR-090, ADR-098 (design note only when needed) and ADR-099 (the owner's PR review approves listed spec changes) accepted.
- #71 spec host merged; card A: shared page per worker on PRs, fresh app nightly (`ui-specs-fresh.yml`).
- Order (owner, 2026-12-13): the features that set ThoughtTree apart from MLO before slice 2: moving by hand, Markdown and emojis, Focus; themes wait. Inbox: ⇤ Outdent is enough to empty it until dragging.
- Dragging cards (in the note): A as sketched, the lifted row keeps the selected look; B a still finger lifts, moving earlier scrolls; C the same press and hold with a mouse; D the bottom third of an expanded row with items lands as its first item inside (change to D-89); E only a tutorial line "Hold a thought to pick it up", no first-use tip (change to D-88); F a collapsed row opened while dragging stays open.

## Next

1. Finish "Dragging" (new worker, see above); its PR has a preview and changes `src/**`, so after the merge ask the owner about a clean-code review (R6 (a): after each).
2. "Markdown in titles and notes" (design note decides the note editor first).
3. "Sketch the path from capture to details", then "Focus as a document".
4. "Buttons for a selected line" (`decision`, sketch first, ADR-064).
Slice 2 after them; "New lessons in an existing tutorial" (ADR-095, still Proposed) is decided with it.

## Lessons of this conversation, not yet decided by the owner

Ask the owner which become a rule, a check or a queue entry:

1. The coordinator does side jobs through workers too (the CI chart was built in the coordinator session; owner corrected it).
2. A claim of speed needs a measurement: "adds no time" came from one container, CI showed +2.5 to 3.5 min until card A.
3. Workers push and let CI run the full branch check instead of running it locally first (the UI suite ran four times for one change).
4. A PR touching only paths outside CODEOWNERS gets no review request; the coordinator requests ProductOwnerRole by hand (or `/.claude/` goes into CODEOWNERS).
5. `create_session` prompts cannot start with "/": start a skill by asking the session to invoke it.
6. Give times in the owner's time zone (Swiss time).
7. The six lessons of the previous handover (handover-2026-12-13.md) are still undecided.

## What cannot be restored from the repository

The conversations of this coordinator and its workers. Everything decided is in the commits named above, in #72 and on `claude/dragging`. The CI duration chart (https://claude.ai/artifact/D7RMAMMix8NDY2xgHZBDZk) is a snapshot of 2026-12-13.
