# ADR-101: Readable exports as one document

id: ADR-101 · status: Proposed · kind: constraint

applies_to: `src/ThoughtTree.Domain/**`, `src/ThoughtTree.Contracts/**`, `src/ThoughtTree.Client*/**`

Amends ADR-078 (when an export event carries `form`; no event id in one-document files), ADR-080 (a zip only for exports with one file per thought) and ADR-019 (`item:` links are rewritten only where the files carry ids); owner decisions 2026-12-22; relies on ADR-016 (new information in new fields, a missing field is never a default) and ADR-078 (the export events and their fields).

- **MUST** write a branch exported as one document (one Markdown document, OPML) into one file, with or without children; the zip of ADR-080 applies only to exports with one file per thought
- **MUST** write `form` into `item.exported` and `tree.exported` only for an export with one file per thought (folders, or flat files with an `up` property); **MUST** read an export event without `form` as an export that has none
- **MUST NOT** write an id of an item or of the export event into one Markdown document or OPML; the file says only that ThoughtTree wrote it and in which version of the format, and the export event stays in the log
- **MUST** write a link to an item (`item:`) in one Markdown document or OPML as its text, or as the item's title where the link has no text of its own; links to web addresses stay as they are; so an imported copy of such a file holds no `item:` link to rewrite (ADR-019)

verify:

```bash
dotnet test --filter "ADR=ADR-101"
```

why: One document is for reading and for a copy, not for updating the tree it came from: ids and a folder layout would say something the file cannot keep, and a link to an id would lead nowhere outside its tree (owner, 2026-12-22).
