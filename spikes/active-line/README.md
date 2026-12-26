# Active line spike

Disposable. Tries four ways to wire the line being written to the outline, Capture and Focus; the result is in `docs/spikes/2026-12-26-active-line.md`.

- `Domain` (pretend tree), `App/General` (what all variants share, the line's rules in `Line.cs`), `App/A` to `App/D` (the variants), `Shell` (components), `Tests`, `harness`
- Tests, every variant against the same scenarios: `dotnet test Tests` (also writes `diagrams/` from the compiled code)
- In Chromium: `harness/publish.sh`, then `node harness/browser.mjs` (or `node harness/browser.mjs BC`); by hand: any static server on `publish/wwwroot`, `?A` to `?D`

The browser keeps log and line in `localStorage`; clear it to start again.
