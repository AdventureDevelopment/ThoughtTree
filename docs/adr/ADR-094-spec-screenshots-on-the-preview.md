# ADR-094: The screenshots of the UI specifications are shown on the pull request's preview

id: ADR-094 · status: Accepted · kind: constraint

applies_to: `tests/specify/**`, `.github/workflows/preview-build.yml`, `.github/pull_request_template.md`, `eng/deploy/**`

Amends ADR-064 (screenshots attached to every pull request that changes UI) and ADR-093 (the preview link stands in for them); owner decision 2026-12-06 (option B of the coordinator's card on the branch `ui-spec-screenshots`), accepted by the owner 2026-12-06.

- **MUST** generate the screenshots of ADR-064 (phone and tablet, light and dark) from the UI specifications, in the screen states the owner names (2026-12-06: the outline with the tutorial, a selected row, a row being edited with the editing toolbar)
- **MUST** put them onto the pull request's preview site at `/screenshots/index.html`, one page that shows all of them; for ADR-064, "screenshots attached" means the link to that page in the pull request
- **MUST** build that page in `preview-build.yml` without credentials, with no script and no inline style, so the preview passes the checks of `preview-deploy.yml` and the policy of ADR-045 unchanged
- **MUST NOT** compare the screenshots as a gate; the specifications check the states, the images are for the owner's eye
- **MAY** keep the screenshots also as the CI artifact `ui-screenshots` of the branch check

verify:

```bash
grep -c 'add-screenshots.sh "' .github/workflows/preview-build.yml   # expect 1: the preview build adds the screenshots page
dotnet test --filter "ADR=ADR-094"   # the specifications that save the screenshots
```

why: The owner reviews on the phone; one page on the preview opens there without downloading a zip, and GitHub's API cannot attach images to a pull request (owner, 2026-12-06).
