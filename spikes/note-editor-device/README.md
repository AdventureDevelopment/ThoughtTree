# Spike: note editor device check (2026-12-14)

Disposable build for step 1 of `docs/design/2026-12-14-markdown.md`: the owner opens it on the phone and the tablet and decides go or no-go for CodeMirror 6 as the note editor. Not part of `src/` or the gate; its pull request only builds the preview and is closed, not merged.

- Page: `/spike/note-editor.html` on the preview. `preview-site.sh` publishes the app with `eng/deploy/publish-client.sh` (the app's `staticwebapp.config.json`, import map hash filled in) and adds `page/` under `/spike/`, so the page gets the app's headers (ADR-045).
- `src/`: the editor (GFM Markdown, history, markers faint on the cursor's line and hidden elsewhere, D-61), toolbar commands, the expandable toolbar of decision 8 and D-152, keys of decision 4. `page/csp-watch.js` counts `securitypolicyviolation` events before any other script; the panel under the editor shows them with the user agent.
- `build.mjs`: bundles `src/main.js` to `page/note-editor.js` with the static style-mod shim of `spikes/codemirror-csp`; `generate-css.mjs <site>` writes `page/codemirror.css` from the recorded modules (headless Chromium). Both outputs are committed, so the preview build needs neither npm nor a browser.
- `check.mjs <site> [firefox]`: serves the site with its policy as headers and checks, at 360 and 800 px, violations, style audit, toolbar rows and expand, markers, keys, list indent, undo and redo, Tab; writes `results/report.json`.

```bash
npm ci --ignore-scripts && node build.mjs
../../spikes/note-editor-device/preview-site.sh <site>   # from the repository root
node generate-css.mjs <site> && cp page/* <site>/spike/ && node check.mjs <site> <firefox executable>
```
