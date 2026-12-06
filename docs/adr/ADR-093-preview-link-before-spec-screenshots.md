# ADR-093: The preview link stands in for screenshots until the UI specifications make them

id: ADR-093 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`, `tests/specify/**`, `.github/pull_request_template.md`

Amends ADR-064 (screenshots attached to every pull request that changes UI); owner decision 2026-12-05, accepted by the owner 2026-12-05.

Amended by ADR-094 (the screenshots are shown on the pull request's preview, and the link to that page counts as attached); owner decision 2026-12-06, accepted by the owner 2026-12-06.

- **MUST** attach the link to the pull request's preview address (ADR-047) to every pull request that changes UI; while the UI specifications generate no screenshots, the preview link stands in for them and no screenshots are attached
- **MUST** attach the screenshots of ADR-064 (phone and tablet, light and dark) from the first pull request after the UI specifications generate them (amended by ADR-094: as the link to `/screenshots/index.html` on the pull request's preview)
- **MUST NOT** attach screenshots made outside the UI specifications in their place

verify:

```bash
grep -c "preview link stands in" .github/pull_request_template.md   # expect 1: the checklist names the stand-in
```

why: Screenshots made by hand cannot be uploaded through the GitHub API and drift from what the specifications check; the preview lets the owner try the real app on the phone until the specifications produce the screenshots (owner, 2026-12-05).
