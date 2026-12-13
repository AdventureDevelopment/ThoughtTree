# tests/support

Shared test helpers only, no tests (ADR-054): `ThoughtTree.Testing` (fakes for time, ids and randomness, ADR-034; the helper that feeds a projector one event at a time) and `ThoughtTree.Client.SpecHost` (docs/architecture.md section 5).

`ThoughtTree.Client.SpecHost` is the spec host of docs/architecture.md section 8: a second WebAssembly app around the client's components and start page, composed by the client's own `Program.AddServices`, with a fixed clock, counting ids and the tree a spec loads in place of the tutorial. `HostedApp.targets` leaves out the client's framework files and start page, so the spec host and the projects that serve it bring their own. The UI specs reach its hooks through `Support/Scripts/host.js` of `ThoughtTree.Client.Specs`; `TestBuildRules` in the architecture rules keeps it out of the production build.
