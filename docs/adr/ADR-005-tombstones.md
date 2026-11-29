# ADR-005: Tombstones instead of hard deletes

id: ADR-005 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Domain/**`, `src/ThoughtTree.Client*/**`, `src/ThoughtTree.Server*/**`

Amended by ADR-091 (archived instead of deleted; erased content is removed); owner decisions 2026-11-27 to 2026-11-29, accepted by the owner 2026-11-29.

- **MUST** mark deleted items as deleted (tombstone) and keep their data, children and relations (amended by ADR-091: items are archived, not deleted: state `Lifecycle { Live, Archived }`, changed by `item.lifecycle-changed`; their data, children and relations are kept)
- **MUST NOT** physically remove items or events (amended by ADR-091: events stay for good; erasing removes the content blobs of an archived item, its branch and the tag items merged into it, or of an archived tree)

verify:

```bash
dotnet test --filter "ADR=ADR-005"
```

why: Deterministic merges; restore and undo stay possible.
