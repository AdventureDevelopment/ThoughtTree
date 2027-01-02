# ADR-110: Components and states of the client

id: ADR-110 · status: Proposed · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`

Owner decisions 2026-12-26 and 2026-12-27 (recorded in `docs/reviews/2026-12-26-client-architecture-draft.md`), draft asked for by the owner 2027-01-02; relies on ADR-002 (the tree is worked out from the event log), ADR-013 (device state stays out of the event log), ADR-041 (thin components), ADR-104 (Fluxor keeps the states of the features; the pure rule) and ADR-105 (the folders). Words: glossary, `docs/architecture.md` section 12.

Components:

- **MUST** treat a component as dumb unless it carries the smart marker (ADR-104 and its amendments name the marker)
- **SHOULD** give a feature one smart component; a second one needs a state of its own to show
- **MUST** hand a dumb component its values and let it report taps and keys upwards; it knows no store, no command and no feature other than the one in whose folder it lies, and fetches nothing except its texts
- **MUST** let a smart component connect one feature to that feature's state: it passes on what is shown and turns taps and keys into commands; **MUST NOT** let it decide anything

States:

- **MUST** give each state one owner, which alone changes it, and name it after what it remembers; a name that needs an "and" is two states
- **MUST NOT** keep as a state what can be worked out; it **MAY** be cached if the cache is filled only by working it out and is never stored (what is worked out from the event log is kept as ADR-002 and ADR-104 say)
- **MUST** hold every state that takes an event to the pure rule of ADR-104, wherever it is kept; taking an event starts no command
- **MUST** keep what one feature needs as that feature's state, and what several need as the state of a cross-cutting part, which changes it by the events it hears; the tree belongs to the core (ADR-105)

App events:

- **MUST** keep an app event short-lived: it is not stored and never enters the event log
- **MUST** name an app event after what happened, never after what somebody should do
- **MUST** leave an app event in the folder of its feature as long as only that feature needs it; a general one lies in `Framework.Contracts`

Known breaches:

- **MUST** list the breaches a check finds when this ADR is accepted in a file in `eng/`; the list only gets shorter, and new code keeps to the rules (owner, 2026-12-26)

verify:

```bash
dotnet test --filter "ADR=ADR-110"
```

why: A feature can be added beside the others and taken out again only if its components hold no decisions, each state has one owner, and nothing is kept twice, since two copies can contradict each other (draft, "The parts", "Rules that follow").
