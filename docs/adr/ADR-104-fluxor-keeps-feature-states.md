# ADR-104: Fluxor keeps the states of the features

id: ADR-104 · status: Accepted · kind: bet ([bet card](bets.md#adr-104))

applies_to: `src/ThoughtTree.Client*/**`, `Directory.Packages.props`

Owner decisions 2026-12-26 (Fluxor instead of a store of our own; the tree store stays our own) and 2026-12-31 (Fluxor is the part of the framework that keeps the state of a feature), accepted by the owner 2026-12-31; relies on ADR-002 (the tree is worked out from the event log), ADR-041 (Client.App without Razor), ADR-050 (MIT is an approved licence) and ADR-105 (`Framework.Contracts` and `Framework.Parts`).

Amended by ADR-111 (a feature may bring a rule for app events too; no second try for an app event after an error; the smart marker; states of the screen); owner decision 2026-12-26, accepted by the owner 2027-01-02.

Why line corrected 2027-01-02 at the owner's request of 2026-12-31: 135 KiB and 64 KiB instead of 171 KiB (measured by the worker who built the sheet of Export: `dotnet publish src/ThoughtTree.Client -c Release`, Brotli files, the app against a copy with a small store of our own instead of Fluxor; the 171 KiB were from the spike of 2026-12-26, report table 2).

Decided with it: what happens after an error, reading through `IState`, the hand-over through a contract, and `AddFluxor`; the alternatives not chosen are in `docs/design/2026-12-31-fluxor-keeps-exports.md`, last section. Compared with the trial on `claude/export-with-fluxor` (draft #100).

- **MUST** keep in Fluxor what a feature works out from the domain events; the tree, the event log and their storage stay our own (amended by ADR-111: also a state that app events change)
- **MUST** let a feature bring only its empty state and how one domain event changes it (amended by ADR-111: or how one app event changes it, never both for one state); `Framework.Parts` does the rest: it hands over what is new, starts over when an older event arrives late, and handles errors
- **MUST** make the rule a feature brings a pure function: same state and same event, same result, nothing else touched; so starting over, or trying again after an error, gives the same state. It need not be idempotent
- **MUST** take the event log idempotently: the same log or the same event again changes no state; each state remembers the log it last took and works out from there what is new to it
- **MUST NOT** let an error in one feature, or in a listener of its state, cost another feature an event
- **MUST** leave a state as it was, and its log not taken, when its rule fails, so that no event is skipped or counted twice; the user's action goes on, and the error is reported in the browser's console and the app log (amended by ADR-111: an app event is not handed out again after an error)
- **MUST** let a spec turn red when a feature reports an error, in the application layer inside the user's action
- **MUST** set Fluxor up with `AddFluxor`, its documented way, also when no feature brings a state, and with its services as singletons (`StoreLifetime.Singleton`); its default, scoped, does not fit the singletons that read a state
- **MUST** start Fluxor before anything reads a state, without waiting for a component, and fail if the start has not finished at once
- **MUST** name each state in the list of features; **MUST NOT** let Fluxor search a whole assembly, or a feature taken off the list would keep its state
- **MUST** hand the event log to `Framework.Parts` through a contract in `Framework.Contracts`, as long as the tree has no folder of its own
- **MUST** let a feature read its state through Fluxor's `IState`
- **MUST NOT** use Fluxor's store, dispatcher or features outside `Framework.Parts`, nor name a Fluxor type in `Framework.Contracts`
- **MUST NOT** rely on a state being up to date right after a write to the tree that was made while Fluxor handled another change; Fluxor takes that write afterwards
- **MUST** use only the package `Fluxor` in Client.App; `Fluxor.Blazor.Web` belongs in Client
- **MAY** leave Fluxor's own use of `Task.Run` and the system clock as it is; ADR-034 and ADR-039 bind our code
- **MUST NOT** publish with full trimming (`TrimMode=full`), with which Fluxor 6.11.0 does not start

verify:

```bash
dotnet test --filter "ADR=ADR-104"
```

why: A documented library that others have tried weighs more than a store of our own (owner, 2026-12-26), which would save 135 KiB of the first download with AOT and 64 KiB without (2027-01-02, line above); left to itself, Fluxor lets a failing state cost the states after it an event, so the framework stands between it and the features.
