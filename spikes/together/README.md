# Together spike

Disposable. A copy of `spikes/frame` with the active line of `spikes/active-line` (variant B) in it, the shortcut in the text, collapsed items per view, and a plain connection map. The result is in `docs/spikes/2026-12-27-together.md`. `diff -r ../frame .` shows what changed.

- Tests: `dotnet test Tests`
- Publish (needs `dotnet workload install wasm-tools`): `harness/publish.sh`; quicker, for the browser checks only: `AOT=false harness/publish.sh`
- Drive in Chromium: `node harness/browser.mjs`, `node harness/meetings.mjs` and the other scripts beside them
- Times: `node harness/measure.mjs <items> <rounds> <name=wwwroot> ...`
