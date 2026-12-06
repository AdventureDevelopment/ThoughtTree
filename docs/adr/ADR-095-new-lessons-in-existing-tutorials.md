# ADR-095: New lessons reach a tutorial that already exists

id: ADR-095 · status: Proposed · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`, `src/ThoughtTree.Domain/**`, `src/ThoughtTree.Contracts/**`

Owner decision 2026-12-06 (tutorial review, D-197); relies on ADR-074 (unfinished features hidden, also in the tutorial; later releases only add event types and fields).

- **MUST** add a tutorial lesson whose feature becomes available (its release flag removed, ADR-031) to every tutorial tree on the device that does not hold it yet, as new events in that tree
- **MUST** let a later version tell a tutorial tree and the lessons it holds, also in tutorial trees written by release 1
- **MUST NOT** add a lesson to a tree that is not a tutorial tree

Open options, for the owner to choose before this ADR is accepted:

0. How a later version tells a tutorial tree: (a) a mark on the tree, written when the tutorial is created (a new event or field); (b) device state only (ADR-013), so a device that got the tutorial by exchange does not know it
1. How a later version tells which lessons a tutorial holds: (a) a lesson key on each lesson item, written by a new event when the lesson is written; (b) a content version on the tutorial tree, written when it is created and raised when lessons are added; (c) device state only (ADR-013), so no event, but a paired device does not know what the other one added; (d) matching by title, so no event, but a renamed lesson or another device language breaks it
2. What counts as held: a lesson the user renamed, moved or archived (ADR-091) counts as held and is not added again; or only a lesson still in place counts. An archived tutorial tree (ADR-091) gets the lesson too, or only live tutorial trees do
3. Where an added lesson goes: between the lessons with the next lower and next higher number, or at the end before "✨ Ready?" (D-145)
4. Lines: a hidden line of a lesson the tutorial already holds (for example "⋯ on a selected line opens its actions" in the Welcome) is added too, or only whole lessons are
5. Language: the device's language when the lesson is added, or the language the tutorial was written in, which then has to be stored
6. A tutorial held by two paired devices: both may add the same lesson offline; the duplicates stay as they are, or ids derived from the tree and the lesson make both additions the same events, which needs ADR-034 and ADR-084 (no fixed item ids) amended and clashes when the devices chose differently under options 3 or 5 (as for `related` in merged trees, `docs/architecture.md` section 9)
7. Whether the app says so: a passing message (D-128, level 1) names the added lesson, or the lesson simply appears; and whether adding it is one action the user can undo (ADR-067)
8. ADR-031 lets switches only hide commands and UI, so trees do not differ; a lesson left out of the tutorial makes the tutorial's log depend on the app version's release flags: read as content the version writes (ADR-074), or amend ADR-031

verify:

```bash
dotnet test --filter "ADR=ADR-095"
```

why: Whoever keeps the tutorial meets each feature when it arrives, without losing what they changed in the tutorial (owner, tutorial review, 2026-12-06).
