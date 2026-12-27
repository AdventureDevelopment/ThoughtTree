# Frame spike

Disposable. A copy of `spikes/decorations` that tries out what stands around the outline: multi-select, the row split, history, panes and overlays, dragging. The result is in `docs/spikes/2026-12-27-frame.md`. `diff -r ../decorations .` shows what changed.

- Tests: `dotnet test Tests`
- Publish (needs `dotnet workload install wasm-tools`): `harness/publish.sh`; quicker, for the browser check only: `AOT=false harness/publish.sh`
- Drive in Chromium: `node harness/browser.mjs`
- Times: `node harness/measure.mjs <items> <rounds> <name=wwwroot> ...`
