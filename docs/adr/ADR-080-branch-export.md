# ADR-080: Readable export and import of a branch, where the user is

id: ADR-080 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`

Amends ADR-019 (a branch, not only the whole tree); owner decision 2026-11-17 (Zettelkasten session), accepted by the owner 2026-11-19.

Amended by ADR-091 ("deleted" reads "archived"); owner decisions 2026-11-27 to 2026-11-29, accepted by the owner 2026-11-29.

Amended by ADR-101 (a zip only for exports with one file per thought); owner decisions 2026-12-22, accepted by the owner 2026-12-22.

Menu entry changed by the owner 2026-12-24: "Import into this thought…" reads "Import…" (D-204).

`applies_to` changed by the owner 2026-12-24: without `src/ThoughtTree.Contracts/**`, because the readable formats live in Client.App (card B of `docs/reviews/2026-12-24-readable-export-and-import.md`).

- **MUST** offer readable export of an item with its whole branch from the item's actions (its ⋯ menu and Focus), in every readable format, the Obsidian form included
- **MUST** write a single item without children as one `.md` file, and a branch as a zip of files (amended by ADR-101: a branch exported as one Markdown document or OPML is one file, with or without children)
- **MUST** keep every rule of ADR-019 for a branch: unencrypted only after a confirmed warning, never automatic, no history, deleted items or device information, file name marked as unencrypted (amended by ADR-091: archived items, not deleted ones)
- **MUST** offer "Import…" in the same place, accepting one or several files or a zip; files carrying ids of this tree update their items (ADR-078)
- **MUST** write links to items outside the exported branch so that Obsidian can resolve them against earlier exports (the form is fixed with the Zettelkasten export, [zettelkasten-claim.md](../zettelkasten-claim.md))

verify:

```bash
dotnet test --filter "ADR=ADR-080"
```

why: A user who remembers "I want this in Obsidian too" exports it where they are, without exporting the whole tree; a branch reveals less than the tree.
