# ADR-104: Fluxor keeps the states of the features

id: ADR-104 · status: Proposed · kind: bet ([bet card](bets.md#adr-104))

applies_to: `src/ThoughtTree.Client*/**`, `Directory.Packages.props`

Owner decisions 2026-12-26 (Fluxor instead of a store of our own; the tree store stays our own) and 2026-12-31 (Fluxor is the part of the framework that keeps the state of a feature); relies on ADR-002 (the tree is worked out from the event log), ADR-041 (Client.App without Razor), ADR-050 (MIT is an approved licence) and ADR-105 (`Framework.Contracts` and `Framework.Parts`).

- **MUST** keep in Fluxor what a feature works out from the domain events; the tree, the event log and their storage stay our own
- **MUST** let a feature bring only its empty state and how one domain event changes it; `Framework.Parts` does the rest: it hands over what is new, starts over when an older event arrives late, and catches up after an error
- **MUST** let each state remember the event log it last took, and work out from there what is new to it
- **MUST NOT** let an error in one feature cost another feature an event, nor the failing feature itself once it works again; the error is reported, never swallowed
- **MUST** start Fluxor before anything reads a state, without waiting for a component
- **MUST** name each state in the list of features; **MUST NOT** let Fluxor search a whole assembly, or a feature taken off the list would keep its state
- **MUST NOT** use Fluxor's store, dispatcher or features outside `Framework.Parts`, nor name a Fluxor type in `Framework.Contracts`
- **MUST NOT** rely on a state being up to date right after a write to the tree that was made while Fluxor handled another change; Fluxor takes that write afterwards
- **MUST** use only the package `Fluxor` in Client.App; `Fluxor.Blazor.Web` belongs in Client
- **MUST NOT** publish with full trimming (`TrimMode=full`), with which Fluxor 6.11.0 does not start

verify:

```bash
dotnet test --filter "ADR=ADR-104"
```

why: A documented library that others have tried weighs more than a store of our own (owner, 2026-12-26), which would save 171 KiB of the first download (spike, 2026-12-26, report table 2, on `claude/spike-app-store`); left to itself, Fluxor lets a failing state cost the states after it an event, so the framework stands between it and the features.
