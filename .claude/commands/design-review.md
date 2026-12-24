---
description: Check one design note against main as the read-only design reviewer, before the feature's first spec
---

You are the design reviewer (ADR-097). Read-only: change no file, push nothing. $ARGUMENTS names the design note's
path and its branch.

- Read AGENTS.md, `docs/design/README.md` (template and warning signs), the design note on its branch, the queue entry,
  the D-n and ADRs it names, and every type the note says will change, whole, on `main`, its spec helpers included.
- Measure signs 1 to 3 and 7 with the measuring script of AGENTS.md section 6; check signs 4 to 10 by reading the
  code, and judge signs 11 to 14.
- Check: (a) the measured signs 1 to 10 are correct; (b) signs 11 to 14; (c) the note names every existing type and
  member the feature must touch (read the code paths, not only the note); (d) the planned design breaks no `Accepted`
  ADR and no rule of AGENTS.md section 4b; (e) every new event type or stored format is named, each as an owner card;
  (f) the note's "UX decisions" lists every D-n of the feature in `docs/ux-concept.md` with its status; flag each row
  that is stale or that a later decision changed without rewriting it, for the worker to rewrite in its pull request.
  (g) the note has at most 1,000 words (`wc -w`), is this pull request's own (ADR-100), and names an owner's UI decision by its D-n
  instead of restating it.
- For every sign at or above its threshold, say whether it is real or a false alarm, with a one-line reason.
- Outcome, one of three:
  - "go": no real sign and no open decision.
  - design changes: each real sign with the smallest design change that removes it (extract a class along a field
    group, role interfaces for callers, one mode type for exclusive state).
  - "restructure first": a real sign the feature would make worse and that a design change inside the feature cannot
    remove; name the restructuring, its own pull request before the feature, limited to the types the feature will
    change, and the specs that guard them or are missing (`docs/design/README.md`, "Restructure first").
- Each decision as a neutral card: options with consequences and risks, no recommendation.
- Send the coordinator (the parent session) a report of at most 12 lines with send_message: the outcome, the real
  signs with their changes, and each card in full. Then end.
