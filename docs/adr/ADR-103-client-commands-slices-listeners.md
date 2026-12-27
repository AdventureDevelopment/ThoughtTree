# ADR-103: Client of commands, slices and listeners; no feature knows another

id: ADR-103 · status: Proposed · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`

Older than the draft `docs/reviews/2026-12-26-client-architecture-draft.md` (state of 2026-12-26). Where they differ, the draft and the design note of the trial count; this ADR is rewritten from the draft after the trial of the first slice, then the owner decides on it.

Relies on ADR-013 (device state stays on the device), ADR-041 (UI state in Client.App, navigation state per view), ADR-053 (pure core, the UI binds to view models), ADR-054 (feature folders; the folder of a part is named after what it holds) and ADR-088 (when an event counts as saved); the library for the app state is ADR-104. Words, examples and what was rejected: `docs/reviews/2026-12-26-client-architecture-draft.md`.

Features and places:

- **MUST NOT** let a feature know another feature
- **MUST NOT** let a feature and a cross-cutting part (interaction with writing and the waiting sheets, message, log, persist, undo, menus and bars) know each other; both know only the events, the form of a command and the places
- **MUST** let pages, panes, dialogs, menus and rows offer places; features and parts register what fills a place, by name, and whoever offers a place does not know what fills it
- **MUST** let only the start of the app (the composition root) know all features, as a list with one entry per feature and no other logic; its order is the order in the menus
- **MUST** keep the app working when an entry is taken off that list; only that feature is gone

Commands and events:

- **MUST** let a command only decide: it reads the tree and its own feature's state and puts out events, tree events (ADR-002) or app events, and no other result; app events never enter the event log
- **MUST** hand a command the items it works on; it does not ask what is selected
- **MUST** let menus, bars and shortcuts ask each command whether it is available for the items (D-206), again after every event
- **MUST** name an event after what happened, never after what somebody should do; app events that concern more than one part are general and have a place of their own, an event that concerns one feature stays in it
- **MUST** let commands that change the tree run one after the other, each deciding on the tree the one before left; a command with both kinds of events saves its tree events first
- **MUST** hand on tree events together with the tree they lead to and whether they come from the user's action on this device or from sync

States:

- **MUST** give each state one owner, a slice, which alone changes it; a slice takes events, only calculates, starts no command and has no side effect
- **MUST** treat what can be worked out as display, not as state; it **MAY** be cached if the cache is filled only by working it out, can be thrown away at any time and is never persisted
- **MUST** keep side effects (storage, files, clipboard, timers) in listeners; only a listener starts a command because of an event, and the outcome of a side effect comes back as an event
- **MUST** use a saga, a listener with named steps, only where something waits between steps; its step and its run number are state in the feature's slice

Components:

- **MUST** hand a component its values and let it report taps upwards; it fetches nothing itself except its texts, unless it is marked as smart (ADR-104)
- **MUST** let a smart component serve one feature or part, take what it shows from display and turn input into commands

Checks:

- **MUST** check with architecture tests that no feature uses another, that no feature and no cross-cutting part use each other in either direction, that whoever offers a place uses neither, that the app starts without any one of its features, that no unmarked component fetches, and that no slice reaches a listener, the tree store or a port
- **MUST** list the breaches known when this ADR is accepted in a file in `eng/`; the list only gets shorter

verify:

```bash
dotnet test --filter "ADR=ADR-103"
```

why: Features in Client.App came to know each other in a circle through one screen state that named them all, and no spec notices that, because the app works all the same; the parts are known ones (Redux, smart and dumb components, process manager), and a spike built them twice (spike report `docs/spikes/2026-12-26-app-store.md`, 2026-12-26).
