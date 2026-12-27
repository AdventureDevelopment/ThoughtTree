# Decorations spike

Disposable. A copy of `spikes/contributions` in which **Decorations** is a part of its own; the result is in `docs/spikes/2026-12-27-decorations.md`. `diff -r ../contributions .` shows what changed.

- Tests: `dotnet test Tests`
- Publish (needs `dotnet workload install wasm-tools`): `harness/publish.sh`; the earlier form with the same measuring code: `harness/publish-earlier.sh <empty folder>`
- Drive in Chromium: `node harness/browser.mjs`
- Times and memory: `node harness/measure.mjs <items> <rounds> <name=wwwroot> ...`
