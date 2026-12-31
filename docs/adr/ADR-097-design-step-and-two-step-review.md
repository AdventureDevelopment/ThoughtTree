# ADR-097: A design step before a feature's first spec; reviews look at the design first

id: ADR-097 · status: Accepted · kind: constraint

applies_to: `src/**`, `tests/specify/**`, `docs/design/**`, `.claude/commands/**`

Amends D-46 of `docs/ux-concept.md` (the design note comes between the chosen sketch and the UI specification); owner decision 2026-12-10 (coordinator handover of 2026-12-10, card B), accepted by the owner 2026-12-10; relies on ADR-064 (an HTML sketch before a new screen or visibly new UI part) and ADR-035 (owner review of protected paths).

Amended by ADR-098 (a design note only for a new type, state or event, or when warning signs 1 to 3 fire); owner decision 2026-12-13, accepted by the owner 2026-12-13.

Amended by ADR-100 (one design note per pull request; earlier notes frozen); owner decision 2026-12-15.

Amended by ADR-107 (the comparison with the design note is a step of its own, after the reviewer's own findings are committed); owner decision 2026-12-31.

Amended by ADR-108 (a small review comes before each merge; the clean-code review covers two to three merged slices); owner decision 2026-12-31.

Length limit of a design note changed by the owner 2026-12-24: "at most 30 lines" reads "at most 1,000 words, details in the specs" (card R4 of `docs/reviews/2026-12-24-readable-export-and-import.md`).

- **MUST** write a design note before the first spec of every work item that adds behaviour or state: one file `docs/design/<date>-<feature>.md` (amended by ADR-100: one per pull request) of at most 1,000 words, details in the specs, from the template in `docs/design/README.md`, with the warning signs measured on `main` for every existing type the feature will change, before and as planned after (amended by ADR-098: only for a work item that adds a type, a stored or synced state or an event type, or makes warning signs 1 to 3 fire on a type it changes; every other one says in the pull request why it needs no note)
- **MUST** write the design note after the sketch where ADR-064 asks for one, and before any spec
- **MAY** skip the design step for a change to docs only, to the harness or CI only, a fix without new state, or a pure restructuring; the worker says in one line why it skipped
- **MUST** have the design note checked against `main` by one read-only design reviewer that did not write it, before the first spec; a warning sign it confirms as real goes to the worker as a design change, and only an open decision or "restructure first" reaches the owner, as a neutral card
- **MUST** put every new event type or stored format a design note names to the owner as a card
- **MAY** end the design step with "restructure first": the restructuring is its own pull request before the feature, and changes only the types the feature will change
- **MUST** check, before a restructuring, which specs and tests guard the types it changes, and add the missing ones first
- **MUST NOT** fail a build or a gate on a warning sign; a sign warns, and its threshold is a starting value
- **MUST** run the clean-code review of `.claude/commands/clean-code-review.md` in two steps, the design first, then the lines (amended by ADR-108: over two to three merged slices, with a small review before each merge); its design step reads the types the change touches whole on `main`, may report a finding without `file:line`, reports a drift from the feature's design note (amended by ADR-100: from the design note of each pull request; amended by ADR-107: in a step of its own, after its own findings) as a finding, and may question earlier decisions and size-limit exceptions in its scope as cards

verify:

```bash
grep -q '^## Warning signs' docs/design/README.md   # the warning signs are listed
grep -q 'design-review' .claude/commands/coordinator.md   # the coordinator starts the design reviewer
grep -q 'ADR-097' .claude/commands/clean-code-review.md   # the clean-code review runs in two steps
```

why: Reviews of changed lines against "readable at first glance" missed state that every command of the outline screen kept in step by hand; a design problem shows across commands and types before it shows on one line, and is cheapest to fix before the first spec (owner, 2026-12-10).
