# ADR-098: A design note only for a new type, state or event, or when the large-class signs fire

id: ADR-098 · status: Accepted · kind: constraint

applies_to: `src/**`, `tests/specify/**`, `docs/design/**`, `.claude/commands/**`

Amends ADR-097 (when a design note is needed); owner decision 2026-12-13 (card R1 (b) of `docs/reviews/2026-12-13-screen-state-sheet-history-and-archive.md`), accepted by the owner 2026-12-13; relies on ADR-097 (the design note, its template, the design reviewer and the warning signs of `docs/design/README.md`).

- **MUST** write a design note, and have it checked by the design reviewer of ADR-097, before the first spec of a work item that adds a type, a stored or synced state, or an event type, or that makes one of warning signs 1 to 3 of `docs/design/README.md` fire on a type it changes
- **MUST** state in one line of the pull request description, for every other work item that adds behaviour or state, why it needs no design note (no new type, state or event; signs 1 to 3 measured and quiet)
- **MAY** skip the design note, as ADR-097 lets, for a change to docs only, to the harness or CI only, a fix without new state, or a pure restructuring, also when it adds a type
- **MUST NOT** treat a skipped design note as a skipped design check: the clean-code review of ADR-097 still reads the types whole and reports a design drift as a finding

verify:

```bash
grep -q 'ADR-098' docs/design/README.md   # the design notes name when a note is needed
grep -q 'ADR-098' .claude/commands/coordinator.md   # the coordinator asks for a note only then
```

why: For a small item the note, its design review and the owner round-trip cost more than the drift they catch; the clean-code review still reads the design afterwards (owner, 2026-12-13).
