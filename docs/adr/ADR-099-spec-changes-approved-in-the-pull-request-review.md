# ADR-099: The owner's pull request review approves the spec changes its description lists

id: ADR-099 · status: Accepted · kind: constraint

applies_to: `tests/specify/**`, `.github/**`, `.claude/commands/**`

Amends ADR-035 (how a change to a spec on `main` is approved); owner decision 2026-12-13 (card R2 (b) of `docs/reviews/2026-12-13-screen-state-sheet-history-and-archive.md`), accepted by the owner 2026-12-13; relies on ADR-035 (the owner's review of `tests/specify/**` through CODEOWNERS, for the latest push).

- **MUST** list in the pull request description each spec on `main` the pull request changes or deletes, with how (for example "assertion removed", "step renamed", "moved to another class")
- **MUST** count the owner's review of the latest push as the one approval of the spec changes that description lists; agents do not ask for approval of them in their session
- **MUST NOT** count that review as approval of a spec change the description does not list
- **MUST NOT** change how the reference model, the invariant catalogue, `tests/data/**` and `*.verified.*` are approved (ADR-035)

verify:

```bash
grep -q 'ADR-099' .github/pull_request_template.md   # the template asks for the list of changed specs
grep -q 'ADR-099' .claude/commands/coordinator.md   # workers list changed specs instead of asking in the session
```

why: Approvals asked in the session filled design notes and stopped workers, while the owner reviews the same diff in the pull request anyway; the list keeps that review pointed at each changed spec (owner, 2026-12-13).
