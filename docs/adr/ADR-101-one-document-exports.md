# ADR-101: Readable exports as one document

id: ADR-101 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Domain/**`, `src/ThoughtTree.Client*/**`

Amends ADR-078 (when an export event carries `form`; no event id in one-document files), ADR-080 (a zip only for exports with one file per thought) and ADR-019 (`item:` links are rewritten only where the files carry ids); owner decisions 2026-12-22, accepted by the owner 2026-12-22; relies on ADR-016 (new information in new fields, a missing field is never a default) and ADR-078 (the export events and their fields).

`applies_to` changed by the owner 2026-12-24: without `src/ThoughtTree.Contracts/**`, because the readable formats live in Client.App (card B of `docs/reviews/2026-12-24-readable-export-and-import.md`).

- **MUST** write a branch exported as one document (one Markdown document, OPML) into one file, with or without children; the zip of ADR-080 applies only to exports with one file per thought
- **MUST** write `form` into `item.exported` and `tree.exported` only for an export with one file per thought (folders, or flat files with an `up` property); **MUST** read an export event without `form` as an export that has none
- **MUST NOT** write an id of an item or of the export event into one Markdown document or OPML; the file says only that ThoughtTree wrote it and in which version of the format, and the export event stays in the log
- **MUST** start one Markdown document with a visible property block, the lines `---`, `thoughttree-document: 1` and `---`, where the number is the version of the format; the name `thoughttree` alone stays the item id of the exports with one file per thought (ADR-078)
- **MUST** look for this block only at the first line of a file, accept other properties and any order in it, and read a file without it, or without a number in it, as a file from elsewhere; a title or note that starts with `---` is never read as the block
- **MUST** write the line `<!-- thoughts -->` before each nested list of items deeper than Markdown's six heading levels (ADR-072), at the list's indent, and read a list in ThoughtTree's own document as items only after it, so a list in a note stays in the note
- **MUST** mark OPML with the attribute `document="1"` of the namespace `urn:thoughttree:opml` on its root element, with the same meaning of the number
- **MUST** read documents of every earlier version of these formats in every later release, and say so when a file has a newer version than the app knows
- **MUST** write a link to an item (`item:`) in one Markdown document or OPML as its text, or as the item's title where the link has no text of its own; links to web addresses stay as they are; so an imported copy of such a file holds no `item:` link to rewrite (ADR-019)

verify:

```bash
dotnet test --filter "ADR=ADR-101"
```

why: One document is for reading and for a copy, not for updating the tree it came from: ids and a folder layout would say something the file cannot keep, and a link to an id would lead nowhere outside its tree (owner, 2026-12-22).
