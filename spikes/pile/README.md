# Pile spike

Disposable. A copy of `spikes/together`: fewer forms, a pile of pages per pane, "sorting is on", and marks that wait until a title is finished. The result is in `docs/spikes/2026-12-27-pile.md`. `diff -r ../together .` shows what changed.

- Tests: `dotnet test Tests`
- Publish (needs `dotnet workload install wasm-tools`): `harness/publish.sh`; quicker, for the browser checks only: `AOT=false harness/publish.sh`
- Drive in Chromium: `node harness/browser.mjs`, `node harness/meetings.mjs` and the other scripts beside them
- Times: `node harness/measure.mjs <items> <rounds> <name=wwwroot> ...`
