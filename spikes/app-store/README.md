# App store spike

Disposable. Compares an own store with Fluxor; the result is in `docs/spikes/2026-12-26-app-store.md`.

- Tests, both versions: `dotnet test Tests`
- Publish (needs `dotnet workload install wasm-tools`): `harness/publish.sh`
- Drive in Chromium: `node harness/browser.mjs OwnApp` or `FluxApp`; sizes: `node harness/sizes.mjs`; times: `node harness/measure.mjs`
