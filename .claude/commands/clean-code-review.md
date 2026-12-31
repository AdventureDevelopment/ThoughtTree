---
description: Start one independent clean-code review of architecture and design over the merged pull requests the owner picks (or a given commit range) in its own session
---

It covers two to three merged slices and asks whether the structure holds; what is wrong in a single pull request is
found before its merge by `.claude/commands/pull-request-review.md` (owner, 2026-12-31, ADR-108).

Start one reviewer session (create_session) on this repository and branch, same permission mode as yours, never plan
mode. One reviewer at a time; do no review work yourself. Scope: the
production code (`src/**`) of the merged pull requests the owner picked, with the specifications and tests that changed
with it (owner, 2026-12-06), and every type that code touches, read whole on `main` (ADR-097); changes to the harness,
CI, workflows, docs and spikes in those pull requests are context, not scope. $ARGUMENTS names those pull requests (or a commit range). Send the reviewer this brief, with the
scope filled in:

- Read AGENTS.md, `docs/adr/README.md` and every `Accepted` ADR whose `applies_to` matches a file in the scope.
- Review in two steps (ADR-097): the design first, then the lines. Read those pull requests' diffs and `main` as
  context, but leave out `docs/design/` until the comparison with the design notes below (ADR-107), and say so in the
  report if you saw part of a note before. Code that cannot be understood without its note is a finding.
- Look at the slices together: who depends on whom, what each new feature had to repeat, what grew with each of them.
- Step 1, design: read every type in the scope whole on `main`, its spec helpers included. Measure the
  warning signs of `docs/design/README.md` (of that folder, open only this file; signs 1 to 3 and 7 with
  the measuring script of AGENTS.md section 6). Ask of each type: how many reasons to change does it have; how many
  existing members did each feature change to add its behaviour; what does each caller use of it; which combinations
  of its state can be represented, and which of them should be impossible. Earlier decisions and the size-limit exceptions of `eng/size-limits.txt` in scope may be
  questioned as cards.
- Step 2, lines: review the code, specifications and tests changed in the scope.
- Yardstick: the goal of AGENTS.md section 4b, code readable at first glance; report every place where the eye stops
  and wonders, even when no rule names it.
- Emphasis: clean code (naming, size and responsibility, duplication, dead code, terms of the glossary, ADR-063); names
  of tests and specifications and their rules (AGENTS.md section 4a, ADR-054, ADR-035); refactoring opportunities
  ordered by value and risk; other ideas that make the code easier to maintain.
- Check each scenario's class against the behaviour its class names: in a command class of Client.App and Client against its When step, in a display class (`Showing…`, `Reading…`) against its Then step (AGENTS.md section 4a); no check can read what a step means.
- Then the comparison with the design notes (ADR-107): commit a first version of the review file (named
  below) with the findings of both steps, which the later steps complete, and only then open the design notes of those pull requests in `docs/design/`. Report each drift from a note as a finding, in a
  section of its own. Change or remove none of your findings because of a note; you may add a line that names it.
- Then go through the entries "Left by the review of …" and "Left by the clean-code review of …" in docs/plan/next-work.md (ADR-108), which you leave unread
  until here. Give each line of them one outcome in a section of its own: a finding of this review (name it), dropped
  (say why), or an item of its own.
- Step 3, rules (owner, 2026-12-13): read AGENTS.md whole against the work in scope and ask of each rule whether it
  helped, slowed the work without catching anything, repeats another rule or a check, or no longer fits the stage of
  the product. Propose removing, merging or shortening rules, and lighter owner steps, as cards; a proposed new rule
  or check names a rule it replaces where it can. Report this as its own section at the end.
- Only after that read the earlier files in `docs/reviews/` and mark each of your findings that repeats one as
  "known (file, finding id)". For each known kind, propose the check (architecture rule,
  analyzer or `.editorconfig` setting) that would catch it from now on, or one short rule for AGENTS.md if no check can.
- Write `docs/reviews/<date>-<topic>.md` in the style of `docs/reviews/2026-11-26-clean-code.md`: TL;DR, how the review
  ran, refactoring order, then the design findings, the line findings, the drift from the design notes, what the small
  reviews left, and the rules; per finding an id, `file:line`, what, why,
  fix, effort (S, M, L) and protected path (yes or no); a design finding may name types instead of `file:line` and may
  have the effort "item" (too large for the review's pull request; the owner decides whether it becomes an entry in
  docs/plan/next-work.md); findings that need an owner decision end as neutral cards (options with consequences and risks, no
  recommendation).
- Change no other file and run no fix. Commit with the prefix `docs:`; if the push is rejected, merge the remote branch
  and push again (no force-push, no rebase).
- Send the coordinator (the parent session) a report of at most 15 lines with send_message: the file, the number of
  findings, the first steps of the refactoring order, and each decision card in full. Then end.

Check the reviewer with get_session and its newest result events only. When the report arrives, archive the reviewer. The
review's branch and pull request also carry out the review (owner, 2026-12-06): once the owner has decided the cards,
the coordinator starts one worker that acts on the review in the same branch, and that worker removes the entries the
review cleared. The review's pull request gets no review of its own; if it changes behaviour, ask the owner (ADR-108).
