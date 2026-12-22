# ADR-101: Readable exports as one document

id: ADR-101 · status: Proposed · kind: constraint

applies_to: `src/ThoughtTree.Domain/**`, `src/ThoughtTree.Contracts/**`, `src/ThoughtTree.Client*/**`

Amends ADR-078 (when an export event carries `form`); owner decision 2026-12-22; relies on ADR-016 (a missing field never means a default) and ADR-078 (the export events and their fields).

- **MUST** write `form` into `item.exported` and `tree.exported` only for an export as many Markdown files (folders, or flat files with an `up` property); an export as one document (Markdown, OPML, JSON) carries no `form`
- **MUST** read an export event without `form` as an export that has none, never as folders or flat files

verify:

```bash
dotnet test --filter "ADR=ADR-101"
```

why: One document has no folder layout; a value for it would only repeat `format`, and later code could take a wrong form for the import that updates a tree (owner, 2026-12-22).
