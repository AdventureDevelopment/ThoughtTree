# Design note: Export on its own

- Sources: the owner's yes of 2026-12-28; the draft of the client architecture (`claude/docs-2026-12-25b`); builds on `2026-12-22-readable-export.md` and `2026-12-25-app-log-review.md`. Measured on `main` 8957ed5.
- Decisions and today's places: `docs/reviews/2026-12-28-export-on-its-own-decisions.md`. 207 D-rows and 104 ADRs read, 68 and 58 apply, 32 and 19 of these without a spec; five departures.
- Behaviour: unchanged. No new stored event, format or dependency.

## How it works

**Forms of the core** (Client.App `Outline/`; known: contributions in VS Code):

- `IItemCommand`: a menu entry that starts something with the item handed to it. `ItemMenuEntry.Export` becomes one case for all contributed commands.
- `PageSheet`: base record of a sheet over the page. The state `SheetOpen` (item, sheet) replaces `Exporting`; Back, ✕, Escape and keyboard belong to it.
- `ContributedMessage`: replaces the message visitor's two export cases.
- `PageSheets`: what a feature may do: open, read, change and close its sheet, show a message, reach the tree. Replaces `ExportSteps`.

**Client**: a record `Feature` holds a feature's command with icon, text and test id, its sheet's component, its words for messages, its services and its listener. `Features.cs` lists them in menu order; `Program`, menu, page and message area read only that. Blazor's `DynamicComponent`, draws the sheet.

**Announcing**: `ExportNews`, a plain .NET event, tells `ExportEvent`s: opened, format chosen, warning ticked, warning explained, save asked, message shown. A command announces first, synchronously, before any await; so cause and order stay. `item.export` still comes from the tree. "Save asked" can carry the warning's state, so the listener could tell a refused save apart (open with the owner).

**Listening**: `ExportToLog`, in a folder of its own, turns each event into today's line: `Did` for commands, `Tell` for the message.

## Principles

- Single responsibility: `ExportNews` announces; `ExportToLog` words the log; `SheetOpen` holds what is open; `Feature` is data.
- Open/closed: the core's files that name Export (decisions file, last table) change once; until then nothing can be added from outside.
- Interface segregation: Export gets `PageSheets` instead of `OutlineScreen` (75 public members).
- Dependency inversion: the menu owns `IItemCommand`, Export implements it; `IReadableFiles` stays Export's.
- Liskov: every `PageSheet` closes, takes the keyboard and has a history entry alike; no caller asks which it is.
- FIRST: specs run on fakes; only wiring needs the browser.

**Where they pull apart**: four forms have one user until Import, against "no abstraction nothing needs". An interface for `PageSheets` and a general event hub are left out for that reason.

## Rules

- `LogLineRules` and `eng/logged-commands.txt` (card 3): a public command of a listed file must reach `Did`, `Caused` or `Announce`; no two commands announce the same `ExportEvent`; the listener is a visitor without a default, so an event without a line fails the build; two events with one line fail. A spec fails if nobody listens.
- New: Export uses only itself, `Formats`, `Formatting`, Domain and the core types listed in `eng/`; outside, only listed files name it. Today's breaches go on a list that only shrinks. Each rule first finds a planted breach.

## Steps, each green and mergeable alone

1. Move `Export/Formats` to `Formats/` (Import, Focus and the tutorial use it); add the border rules with their list. Preview: no change.
2. News and listener; the gate; cost against `main`. Preview: the same log lines.
3. `PageSheet`, `SheetOpen`, `PageSheets`. Preview: sheet, Back, keyboard as before.
4. Messages.
5. Menu entry and `Features.cs`. Preview: the same menu; a throwaway one without the line.
6. Counter-check in CI, as cards 1 and 2 decide.

Helpers that change: `Device`, `DeviceExport`, `DeviceFocus`, `TutorialOnTheDevice`, `PhoneExport`, `SpecHostProgram`. Scenarios only change `using` lines (step 1).

**Import could use unchanged**: list, `Feature`, `IItemCommand`, `PageSheet`, `SheetOpen`, `ContributedMessage`, border rules. Unproven until Import. Not covered: a hidden entry (D-206), a waiting sheet, the progress band, a picker opened during the tap.

## Measured signs, before -> planned

- 1: `OutlineScreen` 327 of 400 lines -> 320. 3: `OutlineScreen` 75 -> 76, `ScreenState` 64 -> 62, `TestIds` 67 -> 65. 7: `OutlineScreen`, `Browsing`, `TreeInMemory`, `OutlinePage` 5, `ScreenContext` 4, `BranchFiles` 3 in a row. 10 fires, once.
- Alternative: features as contributions to a store (Fluxor, the draft)

## Departures

1. Architecture section 8 and AGENTS.md 4b (owner, 2026-12-25): each feature owns its log lines. Here the listener does.
2. The goal of 2026-12-27 is not fully reached; below.
3. The draft passes a sheet's name; here its value, so name and content cannot contradict each other.
4. Fluxor (owner, 2026-12-26; ADR-104, Proposed) is not used: no state needs it yet.
5. This note covers several pull requests and follows specs (ADR-097, ADR-100); each step writes its own or says why none.

## What contradicts the approach

Export cannot be separated as cleanly as agreed; outside its folder stay:

- The listener: it knows Export, so "only its line in the list" cannot hold.
- `item.exported`, stored for good (ADR-016): Domain, `TreeInMemory`, `TreeLines`, reference model.
- The download's adapter and script (ADR-042).
- Scenarios of menu, Import, tutorial and log that expect Export and may not change; the tutorial's lines (D-197).

## Not proven

- Order and cause through a listener, also after the spec host restarts: step 2.
- Focus return and AOT with a sheet drawn dynamically: step 3.
- The app starts without the line: step 5.

## Decisions for the owner

**Card 1, what the counter-check deletes.** (a) Folders plus listed companions (listener, adapter, script); risk: the list grows. (b) Events carry their log words for one general listener; against the approach. (c) As (a), adapters move into feature folders; ADR-042's rule changes.

**Card 2, other features' scenarios.** (a) The counter-check skips a named list; risk: it hides breaks. (b) They change to a neutral entry; the owner approves each. (c) It only builds and starts the app; proves less.

**Card 3, the gate.** (a) As under Rules; risk: a chain of checks instead of one. (b) `BranchFiles` stays under today's rule; then Export keeps knowing the log.
