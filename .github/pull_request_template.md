## What and why

<!-- A one-line TL;DR first, then a short paragraph: the intent and why. Do not list the changes; the diff and the commit messages show them (the specs on `main` that changed go in their own section below). Link ADR ids (e.g. ADR-064) or the issue. -->

Tutorial (a feature that changes what the user can do): <!-- the entry "Tutorial: ..." in docs/plan/next-work.md, or why none is needed -->

Files that need the owner's review (from `.github/CODEOWNERS`): <!-- the changed files it lists, or "none" -->

## Specs on main that changed

<!-- Each spec on `main` this pull request changes or deletes, with how ("assertion removed", "step renamed", "moved to another class"); the owner's review approves only the listed ones (ADR-099). Write "None" if there is none. -->

## How to test the preview

<!-- Short steps the owner follows on a phone in this pull request's preview: what to open, what to do, what to see. The index of previews on the preview site's main address shows this section as plain text. Write "No preview" if there is nothing to try; a pull request that changes only paths of eng/preview-skip-paths.txt gets none. -->

## Kind of change

- [ ] Feature
- [ ] Fix
- [ ] Docs
- [ ] Test harness
- [ ] Spec
- [ ] Refactor
- [ ] Build or CI
- [ ] Chore
- [ ] ADR proposal

## Checks that always apply

- [ ] Tests added or changed (tagged with the ADR id where an ADR secures the change)
- [ ] No owner-only path (see CODEOWNERS) merged without the owner's review of the latest push; `AGENTS.md`, `CLAUDE.md` and `.github/**` need the independent reviewer's approval (the owner's review until it exists)
- [ ] ADR proposed (status `Proposed`) if a decision would change; existing ADRs are changed only by the owner

<!-- UI CHECKLIST: start. Only for pull requests that change UI (ADR-064). Delete this block for non-UI changes. -->

## UI checklist (ADR-064)

- [ ] Principles checked against the UX principles in `docs/ux-concept.md`
- [ ] Terms used as defined in the Terms section of `docs/ux-concept.md`
- [ ] Design tokens only: no raw colours or sizes in components
- [ ] Sketch linked (stored in `docs/ux/sketches/`, linked from its UX decision, e.g. D-46, D-47)
- [ ] Screenshots attached from the UI specifications: phone and tablet, light and dark, as the link to `/screenshots/index.html` on this pull request's preview (ADR-094); for a pull request without that page, the preview link stands in (ADR-093)
- [ ] Link to this pull request's preview address (Azure Static Web Apps, ADR-047)
- [ ] Keyboard paths covered; accessible names, roles and live-region announcements checked by specs and component rules

<!-- UI CHECKLIST: end -->
