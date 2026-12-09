# ADR-096: Inter is the base font, shipped with the app

id: ADR-096 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`, `eng/fonts/**`

Amends ADR-061 (the base font, the first load without a font, fonts outside the first-load budget PF5); owner decision 2026-12-08 (option A of the font card, D-37), accepted by the owner 2026-12-09 (card A of `docs/reviews/2026-12-09-tutorial-tree-font-and-note-line.md`). Relies on ADR-061 for the SIL Open Font License, the own origin and the fonts of themes, which stay as they are.

- **MUST** use Inter (SIL Open Font License 1.1) as the base font in weights 400 and 600, served from the app's own origin (ADR-045) and requested with the first load
- **MUST** ship each font as a woff2 subset built by `eng/fonts/subset_font.py` from `eng/fonts/web-fonts.json`, with its licence file next to it
- **MUST** keep the system font stack after Inter in the font token, so text the subset lacks still shows
- **MUST** count the base font in the size budget of the first load (PF5); fonts of themes keep their own budget (ADR-061)
- **MAY** fill a glyph Inter lacks from another font under the SIL Open Font License, limited to that glyph by `unicode-range`

verify:

```bash
dotnet test --filter "ADR=ADR-096"   # every text in Inter; every font file from the app's own origin
```

why: Text that wraps differently on every device broke the two-line rule of the tutorial on CI's default font; one shipped font makes the screens and the specs the same everywhere (owner, 2026-12-08).
