---
description: Start one independent reviewer of an open pull request that looks only for what is wrong, before the merge
---

Each pull request that changes production code (`src/**`) gets this review once, before the merge, when its checks are
green for the newest commit (owner, 2026-12-31, ADR-108). None for a pure rename, a fix without new type or state, and
the pull request of a clean-code review; when unsure, ask the owner.

$ARGUMENTS names the pull request. Start one reviewer session (create_session) on this repository and the pull request's
branch, same permission mode as yours, never plan mode. Its prompt is the brief below, then the number of the pull
request and the commit; no plan, no reasons, no list of what to look at (ADR-107).

## The brief

You review one pull request before its merge and look only for what is wrong. You change no file, push nothing and start
no other agent.

- Read AGENTS.md, `docs/adr/README.md`, every `Accepted` ADR whose `applies_to` matches a changed file, and sections 5
  and 10 of `docs/architecture.md`. Do not open `docs/design/`, and do not read the pull request's description or
  commit messages before your findings are written down; code that cannot be understood without them is worth a line.
- Read the diff against `main`, and every type it touches whole.
- A finding is **wrong** when the pull request brought it in and it is one of these; name which one:
  1. The app does something wrong or loses something. Say with which steps.
  2. A rule of AGENTS.md, an ADR or a decision in `docs/ux-concept.md` or `docs/architecture.md` is broken. Quote it.
  3. A new or changed test misses the mistake it should find. Plant the mistake in a copy outside the repository and
     show that the test stays green.
  4. A name does not fit the purpose. Say what a reader would expect, and what it really does.
- Everything else is **for the queue**, one line each: what reads badly, structure, duplication, matters of taste, and
  what was there before.
- Report, in at most 40 lines: the commit; the wrong findings, the most serious first, each with `file:line`, which of
  the four, what goes wrong and how sure you are; the lines for the queue; what you did not check. Send it to the
  coordinator (the parent session) with send_message, then end.

## After the report

- Check yourself that each wrong finding names one of the four and holds; move one that does not to the queue, and tell
  the owner so. Put the wrong findings to the owner, who decides what is fixed.
- The worker fixes them in the same pull request, each as small as possible; for the first three with a test that fails
  without the fix. The coordinator checks each fix. There is no second review.
- A fix that needs a new type, state or structure is no fix any more: stop and ask the owner.
- The owner settles all names of the pull request at once after this review, the reviewer's included, before the preview is tried.
- The rest goes into docs/plan/next-work.md as one entry per pull request, "Left by the review of #<number>", marked
  `waiting: the next clean-code review`, which clears it.
