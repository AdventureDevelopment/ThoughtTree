# ADR-108: A small review before each merge, a clean-code review over two to three slices

id: ADR-108 · status: Accepted · kind: constraint

applies_to: `src/**`, `tests/specify/**`, `docs/design/**`, `.claude/commands/**`

Amends ADR-097 (the clean-code review covers two to three merged slices, and a small review comes before each merge) and ADR-107 (the reviewer before the merge does not get the design note at all); owner decision 2026-12-31, accepted by the owner 2026-12-31; relies on ADR-097 (the clean-code review in two steps) and ADR-107 (own findings before the design notes).

- **MUST** have each pull request that changes `src/**` read once by one independent reviewer before the merge, except a pure rename, a fix without new type or state, and the pull request of a clean-code review
- **MUST** fix in the pull request only what it brought in and is wrong: the app does something wrong or loses something; a rule, an ADR or an owner decision is broken; a new or changed test misses the mistake it should find; a name does not fit the purpose
- **MUST** put every other finding into one entry of `docs/plan/next-work.md` per pull request
- **MUST NOT** review the fixes a second time; the coordinator checks them, and a fix that needs a new type, state or structure goes to the owner
- **MUST NOT** give the reviewer before the merge the design note or the reasons of the plan
- **MUST** ask the owner for a clean-code review after the second merged slice since the last one, and at the latest after the third; it looks at architecture and design across the slices
- **MUST** let the clean-code review, after its own findings and the design notes, go through the entries the small reviews left: each is carried out, dropped or made an item of its own

verify:

```bash
grep -q 'ADR-108' .claude/commands/pull-request-review.md   # the small review before the merge
grep -q 'ADR-108' .claude/commands/clean-code-review.md   # the clean-code review clears what the small ones left
```

why: What is wrong should not reach `main`, where the next slice builds on it; whether the structure holds shows only over several slices; a clear line between wrong and better keeps the fixes small, so nobody has to review the review (owner, 2026-12-31).
