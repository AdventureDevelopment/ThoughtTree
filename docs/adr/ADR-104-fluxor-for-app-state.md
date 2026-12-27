# ADR-104: Fluxor holds the app state

id: ADR-104 · status: Proposed · kind: bet ([bet card](bets.md#adr-104))

applies_to: `src/ThoughtTree.Client*/**`, `Directory.Packages.props`

Older than the draft `docs/reviews/2026-12-26-client-architecture-draft.md` (state of 2026-12-26). Where they differ, the draft and the design note of the trial count; this ADR is rewritten from the draft after the trial of the first slice, then the owner decides on it.

Owner decision 2026-12-26 (Fluxor instead of a store of our own, which the spike recommended); relies on ADR-103 (the parts and their rules), ADR-050 (MIT is an approved licence) and ADR-053 (Client.App without Blazor).

- **MUST** hold every state of ADR-103 except the tree in Fluxor; the tree, its events and their storage stay our own
- **MUST** use only `Fluxor` in Client.App and `Fluxor.Blazor.Web` only in Client
- **MUST** mark a smart component by its base class `FluxorComponent`; every other component is dumb
- **MUST** keep a state that exists per pane as one Fluxor state with all panes inside, by pane
- **MUST NOT** let a component work out what it shows from two Fluxor states; Fluxor reports once per state that changed, so the second may still be the old one; an effect may read several, since Fluxor starts effects after all states have taken the event
- **MUST** write a saga as one effect per step
- **MUST** use the words of ADR-103 in names; Fluxor's own words (action, feature, reducer, effect) only where Fluxor asks for them
- **MUST NOT** publish with full trimming (`TrimMode=full`), with which Fluxor 6.11.0 does not start
- **MAY** do without a check for a forgotten reducer or effect attribute, since the spec of the behaviour fails

verify:

```bash
dotnet test --filter "ADR=ADR-104"
```

why: A documented library that others have tried weighs more than the single report per event and the smaller download of a store of our own (owner, 2026-12-26); in the spike both versions passed the same tests, and Fluxor added 171 KiB to the first download (spike, 2026-12-26, report table 2).
