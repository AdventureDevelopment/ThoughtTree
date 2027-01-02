# ADR-111: App events change states too, and Fluxor on the screen

id: ADR-111 · status: Proposed · kind: bet ([bet card of ADR-104](bets.md#adr-104))

applies_to: `src/ThoughtTree.Client*/**`

Amends ADR-104 (a feature may bring a rule for app events too; what holds after an error; the smart marker; states of the screen); owner decision 2026-12-26 (Fluxor for the state of the app), draft asked for by the owner 2027-01-02; relies on ADR-104 (the pure rule, error handling, `Framework.Parts`), ADR-063 (our terms) and ADR-110 (smart and dumb components, app events).

- **MAY** let a feature also bring how one app event changes its state; the rule is pure, as for a domain event
- **MUST NOT** hand out an app event again after an error; the state stays as it was, the error is reported, and no other feature loses the event
- **MUST** let a state hear either domain events or app events, never both; a feature that needs both has two states
- **MUST** mark a smart component by its base class `FluxorComponent`; every other component is dumb
- **MUST NOT** let a component work out what it shows from two Fluxor states; what it needs of another state as it was at that moment comes along with the event
- **MUST** keep a state that exists per pane as one Fluxor state with all panes inside, by pane
- **MUST** use our words in names; Fluxor's (action, feature, reducer, effect) only where Fluxor asks for them

verify:

```bash
dotnet test --filter "ADR=ADR-111"
```

why: ADR-104 was written for a slice without a screen; what happens on the screen is not in the event log, so its states cannot start over from it, and Fluxor reports each changed state by itself, so a component that reads two can see one new and the other still old.
