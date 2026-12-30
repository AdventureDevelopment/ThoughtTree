# ADR-106: The outline is one layout among others

id: ADR-106 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`

Amends ADR-062 (the outline view of an item without views; the fallback for an unknown layout); owner decision 2026-12-30 (the outline is a feature: one way of looking at the current state of the tree), accepted by the owner 2026-12-30; relies on ADR-062 (layouts have fixed ids shipped with the app).

- **MUST** let each layout (the outline, later maps and others) be brought by a feature, with its fixed id; no layout knows another
- **MUST** name one layout as the default in the list of features, the outline as long as the app has it; nothing else names the outline as the default
- **MUST** show an item without views, and a view with an unknown layout, in the default layout
- **MUST** keep the layout id of the view as it is stored when the default stands in for it

verify:

```bash
dotnet test --filter "ADR=ADR-106"
```

why: The outline alone does not fulfil the purpose of the app (vision in `docs/ux-concept.md`); as long as other parts name it, no other way of looking at the tree can stand beside it as an equal (owner, 2026-12-30).
