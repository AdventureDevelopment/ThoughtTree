# ADR-102: "Keep as one note" makes bold lines until the tree feature exists

id: ADR-102 · status: Proposed · kind: constraint

applies_to: `src/ThoughtTree.Domain/**`, `src/ThoughtTree.Client*/**`

Amends ADR-079 (from when "Keep as one note" keeps headings as headings); owner decision 2026-12-22 (card 1 of the readable import, option C); relies on ADR-072 (keep one note with the heading lines as bold text) and ADR-016 (a stored event is never rewritten).

- **MUST**, until a tree can carry the feature "Headings become thoughts" (`tree.feature-changed`, ADR-079), write the heading lines of a text as bold lines when the user chooses "Keep as one note", on pasting and on importing alike
- **MUST**, from the release that brings the feature, follow ADR-079: "Keep as one note" keeps headings as headings, on pasting and on importing alike, changed in the same pull request
- **MUST NOT** turn bold lines of notes written before that release back into headings; the note does not say which bold line was one

verify:

```bash
dotnet test --filter "ADR=ADR-102"
```

why: Until the feature and its offer to turn a note's headings into thoughts are built, a kept heading would be something the app can neither make nor resolve; the cost is that notes kept before then lose their heading levels (owner, 2026-12-22).
