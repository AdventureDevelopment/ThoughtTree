# ADR-109: A folder for the graph in Domain

id: ADR-109 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Domain/**`, `tests/**/ThoughtTree.Domain.*/**`

Amends ADR-054 (folders by feature: Domain also has the folder `Graph`); owner decisions 2026-12-30 (a folder of its own for the tree) and 2026-12-31 (its name), accepted by the owner 2026-12-31; relies on ADR-105 (the core and the skills) and ADR-053 (dependencies point inwards).

- **MUST** put into the folder `Graph` of Domain the graph (the items with their texts, their nesting and, once built, the relations), what builds it from the domain events, and the basic domain events, also those about the tree itself (its inbox, archiving it)
- **MUST** keep the event log and the order of its events in `Graph` until they have a folder of their own
- **MUST** leave in `Outline` only what the outline alone needs; it may use `Graph`, `Graph` **MUST NOT** use `Outline`
- **MUST NOT** let `Graph` know a feature; what names Export there when this ADR is accepted stays until writing an export moves to Export
- **MUST** put the domain event of a feature, and what is worked out from it, into the folder of that feature, as with Export
- **MUST** move the files in a pull request that only moves them and adapts namespaces, the tests with them

verify:

```bash
dotnet test --filter "ADR=ADR-109"
```

why: The graph belongs to the core and the outline is a feature like the others (owner, 2026-12-30); as long as both lie in one folder, every feature that reads the graph seems to use the outline, and no check can tell the two apart.
