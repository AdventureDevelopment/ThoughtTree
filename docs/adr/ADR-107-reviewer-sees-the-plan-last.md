# ADR-107: The clean-code reviewer opens the design note only after its own findings

id: ADR-107 · status: Accepted · kind: constraint

applies_to: `src/**`, `tests/specify/**`, `docs/design/**`, `.claude/commands/**`

Amends ADR-097 (the comparison with the design note leaves the design step and becomes a step of its own, after the findings of both steps are committed); owner decision 2026-12-31, accepted by the owner 2026-12-31; relies on ADR-097 (the clean-code review in two steps, the design first, then the lines) and ADR-100 (one design note per pull request).

Amended by ADR-108 (the reviewer before the merge does not get the design note at all); owner decision 2026-12-31.

- **MUST** give the clean-code reviewer the code and the rules, and tell it not to open the design notes before its own findings on the design and the lines are committed (amended by ADR-108: the reviewer before the merge does not get them at all)
- **MUST** let it then read the design notes of the pull requests in its scope and report each drift as a finding, in a section of its own
- **MUST NOT** change or remove one of its own findings because of what a design note says; it may add a line that names the note

verify:

```bash
grep -q 'ADR-107' .claude/commands/clean-code-review.md   # the clean-code review opens the design notes last
```

why: A reviewer that knows the plan checks whether the code matches it, not whether the code is good, and takes over the plan's blind spots; code that cannot be understood without the plan is a finding (owner, 2026-12-31).
