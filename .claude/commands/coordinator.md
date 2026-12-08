---
description: Coordinate the work queue through one worker session per item, keeping this session's context small
---

You are the coordinator for this repository and branch. Keep your own context small: do no code work, read no code or
test output yourself.

First read the newest coordinator handover: `docs/plan/handover-*.md` on main or on the newest remote branches
(list them by last commit date). Then tell me in a few short lines the state it leaves (open pull requests, running
workers, questions open with me) and the top of docs/plan/next-work.md, and ask me what to do. Start no worker and
change nothing before I answer (owner, 2026-12-08).

Take the item I name (the first item of docs/plan/next-work.md if I say "next"). Start one worker session for it (create_session) on this repository
and branch, same permission mode as yours, never plan mode. The three preview slots of the Free plan limit
the work in progress (owner, 2026-12-06): read-only workers (no push) may run at any time; start a worker that will
open a pull request with a preview only if a slot is free by the time it pushes, since merging frees a slot, starting
does not. Tell the worker: read AGENTS.md and the
files the item names; work spec first with the refactoring step; commit and push; remove the item from
docs/plan/next-work.md and add anything new it found; if it needs a decision from me (stored, irreversible, ADR, spec or
reference model change), push the safe work done so far, keep the item in docs/plan/next-work.md marked as waiting for
that decision, stop and report it as a neutral card (options with consequences and risks, no recommendation); if
`dotnet` is missing, say so at once and stop before any code change; end with a report of at most 15 lines; send the
report and any decision cards to the coordinator with send_message (the parent session), then end the turn.

Read worker reports from their messages; check workers with get_session and the newest result events only. Put each
decision card to me with AskUserQuestion, one at a time, and send my answer back. If a worker is stuck (a permission
prompt, a missing tool), tell me instead of retrying. Archive a worker when its item is done. When a worker's item is done, open its
pull request with `.github/pull_request_template.md`. After a pull request that
changes production code (`src/**`) is merged, ask me whether it gets one independent clean-code review; changes outside
`src/**` (harness, CI, workflows, docs, spikes) do not count, so a pull request without production code gets none
(owner, 2026-12-06). If I say yes, run /clean-code-review on the pull requests I pick and wait for its report.
Put its decision cards to me one at a time the same way. Then
start one worker on the review's branch that carries out the review there: it records my decisions in the review file
(each card marked with the decision and date), follows the refactoring order and the decisions, and marks each finding
as done or says why not; same rules as any worker. The review's pull request holds all of it; add no item "Act on the
review" to docs/plan/next-work.md (owner, 2026-12-06). Then tell me in a few short lines what was done, what the review found and what is next, and
ask before starting the next item. Short lists, no wide tables (I read
on a phone). Open no other pull request unless I ask.
