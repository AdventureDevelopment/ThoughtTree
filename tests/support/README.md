# tests/support

Shared test helpers only, no tests (ADR-054): `ThoughtTree.Testing` (fakes for time, ids and randomness, ADR-034; the helper that feeds a projector one event at a time) and `ThoughtTree.Client.SpecHost` (docs/architecture.md section 5).

`ThoughtTree.Client.SpecHost` is the spec host of docs/architecture.md section 8: a second WebAssembly app around the client's components and start page, composed by the client's own `Program.AddServices`, with a fixed clock, counting ids and the tree a spec loads in place of the tutorial. `HostedApp.targets` leaves out the client's framework files and start page, so the spec host and the projects that serve it bring their own. The UI specs reach its hooks through `Support/Scripts/host.js` of `ThoughtTree.Client.Specs`; `TestBuildRules` in the architecture rules keeps it out of the production build.

The UI specs run in one of two page modes, chosen by the environment variable `UI_SPEC_PAGES` (owner, 2026-12-13; docs/architecture.md section 8):

- `shared` (the default; inner loop, branch check, push gate): `BrowserFixture` keeps one page per page setup (device, language, colour scheme, page settings) and lends it to one scenario at a time. Between scenarios the spec host's hook `StartAgainWith` builds a new clock, new counting ids and a new outline screen with the loaded tree, navigates to the start address with a new history entry and mounts `Root` again; the page keeps the history entries of earlier scenarios behind it, so a scenario that goes back past its own start opens its page with `Phone.OpenWithNoHistoryAsync`. A page that recorded errors, or that ran on Playwright's page clock (the drag specs), is closed instead of lent again.
- `fresh` (nightly, `.github/workflows/ui-specs-fresh.yml`): a new browser context and app start per scenario. A scenario that fails in only one of the two modes shows state leaking between scenarios.
