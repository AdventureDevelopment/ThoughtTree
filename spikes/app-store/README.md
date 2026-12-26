# App store spike

Disposable. Compares an own store with Fluxor; the result is in `docs/spikes/2026-12-26-app-store.md`.

- Tests, both versions: `dotnet test Tests`
- Publish (needs `dotnet workload install wasm-tools`): `harness/publish.sh`
- Drive in Chromium: `node harness/browser.mjs OwnApp` or `FluxApp`; sizes: `node harness/sizes.mjs`; times: `node harness/measure.mjs`

The Fluxor version follows the proposed ADR-103 and ADR-104 (commit 9f59554): features and cross-cutting parts fill places and do not know each other. The own-store version stays as it was measured at 9862df1; only the places of the shared types it uses, and the button bar, changed. The harness removes `publish/`, so keep a build to compare with elsewhere (`harness/measure-places.mjs`).
