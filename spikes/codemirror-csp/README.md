# Spike: CodeMirror 6 under ADR-045's policy (2026-12-14)

Disposable probe for `docs/spikes/2026-12-14-codemirror-csp-firefox.md`. Not part of `src/` or the gate.

- `src/editor.js`, `src/main.js`: the editor (GFM, history, keymap, highlight style, a theme, the marker plugin), mounted in the page or in an open shadow root (`?mount=page|shadow`).
- `build.mjs`: two bundles. `editor-runtime.js` uses style-mod as published. `editor-static.js` resolves `style-mod` to `dist/static-style-mod.js`, derived from the installed style-mod by two text replacements (its `mount()` records the modules instead of writing to the DOM; `StyleSet` removed); the build fails if either replacement does not match once.
- `generate-css.mjs`: writes `dist/codemirror.css` from the recorded modules and compares it rule by rule with the sheet style-mod adopts in a shadow root.
- `serve.mjs`: serves the pages on `localhost:8090` with the policy of `src/ThoughtTree.Client/wwwroot/staticwebapp.config.json` as an HTTP header (import map hash removed); `127.0.0.1:8091` plays the third party and logs every request.
- `probe.mjs [chromium,firefox]`: the editor variants, the attack page (`src/attack.js`), Trusted Types; writes `results/report.json` and screenshots.
- `bundle-rule.mjs <bundle>...`: fails on style injection APIs in a bundle.

Run (Node 22, Playwright 1.63 with Firefox installed):

```bash
npm ci --ignore-scripts
node build.mjs && node generate-css.mjs && node probe.mjs chromium,firefox
node bundle-rule.mjs dist/editor-runtime.js dist/editor-static.js
```
