# Design note: Export with Fluxor, pieces A and B

- Sources: [plan](../reviews/2026-12-28-export-with-fluxor-plan.md); D-80, 128, 131, 180, 203 to 209, current; ADR-019, 041, 051, 053, 054. Measured on `main` 8957ed5.
- Behaviour: as today, except D-208 and D-209 (owner, 2026-12-28), both in B. Stored events, formats: none.

## New classes, one responsibility each

**A, Client.App**
- `ShownMessage` (state): which message shows; its slice: how it takes events. `WorkEnded`, `UserActed`: events. `MessageDisplay`: hands it out.
- `AppStoreSetup`: registers named parts with Fluxor, `StoreLifetime.Singleton`.

**B, Client.App**
- Forms: `ISheetWanted`, `ISheetDone` (with `SheetName`), `IUserAction`, `IUserCommand` (with `CommandName`), `IOpenThings`.
- `Listener<TEvent>`: catches a listener's error where it happens; `ListenerErrors` keeps it.
- `OpenSheets` (state) with slice; `CloseSheet`; `SheetsDisplay`.
- `BackOrder` (state) with slice, for sheets only until more is rebuilt; `Back`; `HistoryListener` compares after each event.
- `UserCommandLog`, outside `Diagnostics`: hands a command's name to `FeatureLog`.
- `ChosenExport` (state) with slice; `OpenExport`, `ChooseFormat`, `ConfirmWarning`, `ExplainWarning`: one handler, one event each; `ExportSheetDone`: how `BranchFiles` says so; `ExportDisplay`: works out the sheet, with its cache.
- `Covered`: the old screen's answers while a sheet lies over it. `ScreenListener`: tells the screen that it is gone.

**B, Client:** `Features`: the list. `ExportFeature`: names Export's parts. `Place`: draws what registered. `SheetsView`: the open sheets in `SheetFrame`.

## Classes that change

| Class | Change | Why no addition |
| --- | --- | --- |
| `ScreenContext` | message leaves; a covering sheet answers | it owns both |
| `OutlineScreen` | Export's four members leave; gets the tree store; `StartExport` | commands need the store |
| `ScreenState`, `Browsing` | Export's members leave | removal |
| its 8 cases | derive from `KeptState` | see "Covered" |
| `BranchFiles`, `ExportSteps` | only saving stays | goes in C |
| `MessageArea`, `ExportSheetView` | smart | same markup |
| `SheetFrame` | opt-in: title as markup, Tab stays inside | three old sheets unchanged |
| `KeyboardFocus`, `IBrowserPage` | method: go round inside | adds |
| `OutlinePage`, `Root`, `Program` | places, start | wiring |
| `TreeInMemory`, `OutlineLines`, `ItemMenuPopover` | a line each | |

`Exporting` goes. Helpers: `Device`, `DeviceExport`, `DeviceCapture`, `TutorialOnTheDevice`, `PhoneExport`, spec host.

## Decisions

- **Who builds:** `TreeInMemory` becomes public with only its constructor public. `Program` registers it, `Device` calls it, the spec host makes it anew in each run.
- **Spec host:** `SpecRun` makes every service of `AppStoreSetup` anew in each run, by its registration, not by a list. Proof: a scenario leaves a message and an open sheet, the next on the same page sees neither.
- **`Covered` cannot be stored:** the context's field has the type `KeptState`; the cases derive from it, `Covered` from `ScreenState` only. Every state names what is kept, `Covered` the one beneath. The compiler refuses the rest. Spec: leave the app with the sheet open, return, close.
- **"As last time"** is fixed when the sheet opens, kept in `ChosenExport` (coordinator, D-208), with a scenario.
- **`page.close-sheet`:** `OutlineLines` takes it from `CloseSheet`'s `CommandName`.

## Tab stays inside (D-209)

The browser's `inert` on the page behind, so no key or tap reaches it, and two focus guards around the sheet (as in Angular CDK), since `inert` alone lets Tab go on to the browser's bar. A guard calls `KeyboardFocus`, which asks `IBrowserPage` for the first or last control: a thin script (ADR-042), one focus helper.

A new `<div class="page-behind">` in `OutlinePage` holds everything but sheet place and message (D-80); `display: contents` in `app.css` keeps the layout. The drawing that takes `inert` away also focuses the line: both come from `Covered`.

The menu closes on the kept state.

## Who sees what

- Handlers: `IDispatcher`, own state, tree store. Components: a display, `IDispatcher`.
- `ScreenContext` sees `ISheetOverThePage` (open, close, go back), not Overlays or History.
- Screen and app store need each other. Turned: the store knows only `ICoveredScreen` (sheet gone, draw again); the screen implements it.

## Quality goals

| Goal | Shown by |
| --- | --- |
| Reliability: waiting import | `ChoosingAFileSpecs`; new: a file behind the menu still waits behind the export |
| Security: warning (U3), log | `ConfirmingTheWarningSpecs`; `AppLogPrivacyProperties` |
| Usability: keyboard (U2), Back | `ClosingTheExportSheetSpecs`, `…ScreenSpecs`, `KeepingTheKeyboardInTheExportSheetScreenSpecs`; screen reader: nobody has tried |
| Portability | Chromium in CI; Firefox by hand |
| Maintainability | the new rules; licences by hand, MIT |
| Performance (PF2, PF5) | tap, download: `main` against B |

FIRST: no browser or waiting in application specs; own store per `Device`; ten runs; written first.

New spec classes: `KeepingTheKeyboard…` (command: Tab), `ShowingAListenersErrorSpecs`, `StartingAgainScreenSpecs` (display).

New rules, each with a planted breach: `FeatureRules` (no feature or part knows another; old breaches in `eng/known-breaches.txt`), `AppStoreRules` (slices only calculate; unmarked components fetch only texts; no `IStore`, `IFeature`), `CommandRules` (a component's command is a user command or listed quiet).

## Where the draft overrules, on this branch only

| Rule | Place |
| --- | --- |
| ADR-054, folders by feature | `General`, `Parts` |
| ADR-053, no ceremony | command, handler, event |
| ADR-034, 039 | Fluxor itself uses `UtcNow`, `Task.Run`; our bans stay |
| `AGENTS.md` 4b, `Did` | Export's commands; `CommandRules` guards |

`LogLineRules` would fail twice: `UserCommandLog` makes a line from a `CommandName` (one listed file; the rule also checks `CommandName.Of`); `StartExport` (one quiet entry).

## Bridges

1. The menu's entry calls `StartExport` (until D).
2. `BranchFiles` saves and logs `export.save` (C).
3. Messages keep their visitor (E), `show-message` its old line (C).
4. The store's four export members (C).
5. `End` on `Covered` closes the sheet; the listener would then lose a waiting import. No user path leads there; C to E must not open one.

## Warning signs, before → planned

`OutlineScreen` 327 → 310 lines, 75 → 72 public: 1 goes; 3, 7 stay. `ScreenState` 64 → 62 public: 3. `Browsing` 28 → 27: 3, 7. `ScreenContext`, `OutlinePage`, `TreeInMemory`: 7. 10: old members leave.

Tension: "no abstraction that nothing needs" against open/closed. History, places, forms have one user; the draft wins.
