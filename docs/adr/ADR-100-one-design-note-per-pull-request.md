# ADR-100: One design note per pull request; earlier notes are frozen

id: ADR-100 · status: Accepted · kind: constraint

applies_to: `src/**`, `tests/specify/**`, `docs/design/**`, `.claude/commands/**`

Amends ADR-097 (the scope of a design note: one per pull request, not one per feature); owner decision 2026-12-15 (card R1 (c) of `docs/reviews/2026-12-15-dragging-and-note-editor.md`); relies on ADR-097 (the design note, its length limit, its template and the design reviewer) and ADR-098 (when a note is needed).

Length limit of a design note changed by the owner 2026-12-24: "at most 30 lines" reads "at most 1,000 words, details in the specs", and "its 30-line limit" in the line above reads "its length limit" (card R4 of `docs/reviews/2026-12-24-readable-export-and-import.md`).

- **MUST** write one design note per pull request that needs one, `docs/design/<date>-<topic>.md`, of at most 1,000 words, details in the specs; a feature built in several pull requests has one note for each
- **MUST** measure each note's warning signs on `main` as its branch starts
- **MUST NOT** change a design note once its pull request has merged; a later note names the earlier one it builds on

verify:

```bash
grep -q 'ADR-100' docs/design/README.md   # the design notes name one note per pull request
grep -q 'ADR-100' .claude/commands/coordinator.md   # the coordinator asks for a note per pull request
```

why: A note kept for a feature of several pull requests grew past its limit by appended sections (card R1 of `docs/reviews/2026-12-15-dragging-and-note-editor.md`); one note per pull request keeps each note short and measured on its own `main` (owner, 2026-12-15).
