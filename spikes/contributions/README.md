# Contributions spike

Disposable. Tries the picture of three contributions (commands, views, decorations); the result is in `docs/spikes/2026-12-26-contributions.md`.

- `Domain` (pretend tree), `App` (application layer, no Blazor), `Shell` (components; does not reference `Domain`), `Tests`, `harness`
- Tests: `dotnet test Tests`
- Publish (needs `dotnet workload install wasm-tools`): `harness/publish.sh`
- Drive in Chromium: `node harness/browser.mjs`; sizes: `node harness/sizes.mjs`; times: `node harness/measure.mjs 1000 3` (other builds: `name=wwwroot`); only the rows near the screen: `node harness/near.mjs`
- A component that touches a Domain type does not build: `harness/planted-domain.sh`

Storage is in memory: a reload starts again.
