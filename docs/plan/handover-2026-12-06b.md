# Coordinator handover, 2026-12-06 (second)

TL;DR: state of the UI slice at 09:05 UTC; read with `docs/plan/next-work.md` and AGENTS.md section 4. No worker session is running.

## Open pull requests

- #39 `editing-state`: edited line as a tinted row, titles on up to two lines; main (#38) merged in, checks green. Owner judges the look in the preview (long title opens scrolled to its end), then it becomes a D-n. No D-n added.
- #40 `review-ui-33-37`: the independent review of #33 and #37 (`docs/reviews/2026-12-06-ui-tab-and-top-bar.md`), the owner's card decisions (all (a)) and their fixes in the same branch: tree name per ADR-009 with a top item "Tutorial" (D-199), full-width divider and tint (D-198), "node" as the technical term (test id `node`), new checks, new review rule. Changes specs on main (screenshot names, tutorial steps): owner review.
- #39 and #40 change the same outline line, CSS and screen code. Suggested order: merge #39 first, then a worker merges main into #40 and adapts its renames to the editing state.

## Merged on 2026-12-06

#32 screenshots on the preview site, #33 Tab moves the focus (D-196), #34 preview slots, #35 preview overview page, #36 tutorial outline (D-197, Proposed ADR-095), #37 top bar, #38 no doc comments (DocCommentRules) and the queue as bullets referred to by bold title.

## How the coordinator works now (owner, 2026-12-06)

- One pull request per queue item from `main`, at most two writing jobs at a time, read-only jobs any time; at most three open pull requests with a preview.
- Workers cannot open pull requests (the permission check refuses): they push and send the coordinator the title and body; the coordinator opens the pull request with `gh api repos/.../pulls`.
- Workers cannot be reached by title from a new coordinator session; start new workers on the branch instead.
- After each merge, tell the running workers to merge `main` in; after a merge that leaves another open pull request behind or in conflict, start a worker that merges `main` into it. The owner merges; the coordinator never merges unless the owner asks in plain words.
- Reviews: after each merged pull request that changes `src/**`, ask the owner whether it gets an independent clean-code review (harness, CI and docs complexity do not count). The review's pull request also carries out the review after the owner decides its cards (rule lands with #40).
- Preview overview: https://brave-rock-0a31ba70f.4.azurestaticapps.net/ (lists open previews with "How to test the preview").
- The environment's setup script installs .NET 11.0.100 (updated 2026-12-06, works).

## Next steps

1. Owner: review #39 and #40; merge #39 first; then a worker merges main into #40.
2. After #40: ask the owner whether #39 gets a review (it changes `src/**`).
3. Queue from the top of `next-work.md`: "Bottom bar", then the cards "Buttons for a selected line" and "Screenshots that show what a pull request tests" (put to the owner one at a time), then "Announcements for indent, outdent and move", then slice 2.
4. Open with the owner: whether one pull request per item with the preview-slot rule worked.
