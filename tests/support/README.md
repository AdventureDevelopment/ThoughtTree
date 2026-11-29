# tests/support

Shared test helpers only, no tests (ADR-054), for example `ThoughtTree.Testing` (fakes for time, ids and randomness, ADR-034) and `ThoughtTree.Client.SpecHost` (docs/architecture.md section 5). `ThoughtTree.Testing` exists and holds the helper that feeds a projector one event at a time; `ThoughtTree.Client.SpecHost` follows with the client shell.
