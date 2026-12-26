# ADR-103: Client of commands, slices and listeners; no feature knows another

id: ADR-103 · status: Proposed · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`

Relies on ADR-013 (device state stays on the device), ADR-041 (UI state in Client.App, navigation state per view), ADR-053 (pure core, the UI binds to view models), ADR-054 (feature folders) and ADR-088 (when an event counts as saved); the library for the app state is ADR-104. Words, examples and what was rejected: `docs/reviews/2026-12-26-client-architecture-draft.md`.

Features:

- **MUST NOT** let a feature use a type of another feature; only the composition root and the page that lays the features out know them all
- **MUST NOT** let a feature and a cross-cutting part (interaction, waiting sheets, message, log, persist, undo, menus and bars) know each other; both know only the events and the form of a command, and a part passes on a name it finds in an event (of a sheet, for the log) without understanding it
- **MUST** hand a command the items it works on; it does not ask what is selected
- **MUST** keep app events that concern more than one part in a place of their own and general ("sheet wanted", "copied"); an event that concerns one feature stays in it
- **MAY** let display read the state of a cross-cutting part it shows (a tick on a row); it changes nothing
- **MUST** let a feature bring its commands; menus, bars and shortcuts ask each command whether it is available for the chosen items (D-206) and know no feature

Commands and events:

- **MUST** let a command only decide: it reads the tree and its own feature's state and puts out events, tree events (ADR-002) or app events, and no other result; app events never enter the event log
- **MUST** let commands that change the tree run one after the other, each deciding on the tree the one before left; a command with both kinds of events saves its tree events first
- **MUST** hand on tree events together with the tree they lead to and whether they come from the user's action on this device or from sync

States:

- **MUST** give each state one owner, a slice, which alone changes it; a slice takes events, only calculates, starts no command and has no side effect
- **MUST** treat what can be worked out as display, not as state; it **MAY** be cached if the cache is filled only by working it out, can be thrown away at any time and is never persisted
- **MUST** keep side effects (storage, files, clipboard, timers) in listeners; only a listener starts a command because of an event, and the outcome of a side effect comes back as an event
- **MUST** use a saga, a listener with named steps, only where something waits between steps; its step and its run number are state in the feature's slice

Components:

- **MUST** hand a component its values and let it report taps upwards; it fetches nothing itself except its texts, unless it is marked as smart (ADR-104)
- **MUST** let a smart component serve one feature, take what it shows from display and turn input into commands

Checks:

- **MUST** check with architecture tests that no feature uses another, that no feature and no cross-cutting part use each other except display reading a state, that no unmarked component fetches, and that no slice reaches a listener, the tree store or a port
- **MUST** list the breaches known when this ADR is accepted in a file in `eng/`; the list only gets shorter

verify:

```bash
dotnet test --filter "ADR=ADR-103"
```

why: Features in Client.App came to know each other in a circle through one screen state that named them all, and no spec notices that, because the app works all the same; the parts are known ones (Redux, smart and dumb components, process manager), and a spike built them twice (spike report `docs/spikes/2026-12-26-app-store.md`, 2026-12-26).
