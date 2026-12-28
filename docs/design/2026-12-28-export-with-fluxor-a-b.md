# Design note: Export with Fluxor, pieces A and B

- Sources: [plan](../reviews/2026-12-28-export-with-fluxor-plan.md); D-80, 128, 131, 180, 203 to 209, all current; ADR-019, 041, 051, 053, 054. Measured on `main` 8957ed5.
- Behaviour: as today, except D-208 and D-209 (owner, 2026-12-28), both in B.
- New events, stored formats: none.

## New classes, one responsibility each

**A, Client.App**
- `ShownMessage` (state): which message shows. `ShownMessageSlice`: how it takes events.
- `WorkEnded`, `UserActed`: the two events.
- `MessageDisplay`: hands the message to the component.
- `AppStoreSetup`: registers named parts with Fluxor, `StoreLifetime.Singleton`.

**B, Client.App**
- Forms: `ISheetWanted`, `ISheetDone`, `IUserAction`, `IUserCommand` (with `CommandName`), `IOpenThings`.
- `Listener<TEvent>`: catches a listener's error where it happens; `ListenerErrors` keeps it.
- `OpenSheets` (state) with slice: which sheets lie over the page; `CloseSheet`; `SheetsDisplay`.
- `BackOrder` (state) with slice: the order for Back; `Back`; `HistoryListener` compares after each event.
- `UserCommandLog`: hands a command's name to `FeatureLog`.
- `ChosenExport` (state) with slice; `OpenExport`, `ChooseFormat`, `ConfirmWarning`, `ExplainWarning`, one handler and one event each; `ExportDisplay`: works out the sheet, with its cache.
- `Covered`: the old screen's answers while a sheet lies over it. `ScreenListener`: tells the screen that it is gone.

**B, Client**
- `Features`: the list. `ExportFeature`: names Export's parts. `Place`: draws what registered. `SheetsView`: the open sheets in `SheetFrame`.

## Classes that change

| Class | Change | Why no addition |
| --- | --- | --- |
| `ScreenContext` | message leaves; `State` asks for a covering sheet | it owns both today |
| `OutlineScreen` | Export's four members leave; the tree store is handed in; one method starts the export | commands need the store |
| `ScreenState`, `Browsing` | Export's members leave | removal |
| `BranchFiles`, `ExportSteps` | only saving stays | removal; goes in C |
| `MessageArea` | becomes smart | same markup |
| `ExportSheetView` | reads `ExportDisplay`, gives commands | takes over from `OutlinePage` |
| `SheetFrame` | title may be markup; opt-in: Tab stays inside | three old sheets keep both as they are |
| `OutlinePage`, `Root`, `Program` | places, start | wiring |
| `KeyboardFocus`, `IBrowserPage` | one method: go round inside | adds |
| `TreeInMemory`, `OutlineLines`, `ItemMenuPopover` | one line each | |

`Exporting` goes. Helpers: `Device`, `DeviceExport`, `DeviceCapture`, `TutorialOnTheDevice`, `PhoneExport`.

## Tab stays inside (D-209)

Known solutions, combined: the browser's `inert` on the page behind, so no key or tap reaches it; and two focus guards around the sheet (as in Angular CDK), since `inert` alone lets Tab go on to the browser's bar. A guard calls `KeyboardFocus`, which asks `IBrowserPage` for the first or last control inside: a thin script (ADR-042), one focus helper. Not `<dialog>`: Tab leaves it for that bar too. The message stays outside `inert` (D-80).

The other three sheets would need the frame's switch, `inert` and a decision.

So no user reaches an old command behind the sheet: `LeavingTheExportSheetSpecs` and the listener's exception go. `End` stays, since every screen state answers it. The menu closes on the screen's own state, or it would close the new sheet.

## Who sees what

- Handlers see `IDispatcher`, their own state and the tree store; components a display and `IDispatcher`.
- `ScreenContext` sees `ISheetOverThePage` (is one open, close it, go back), not Overlays or History.
- Screen and app store need each other. Turned: the store's side knows only `ICoveredScreen` (sheet gone, draw again), which the screen implements.
- Overlays, History, log: forms only.

## Quality goals

| Goal | Shown by |
| --- | --- |
| Reliability: no waiting import lost | `ChoosingAFileSpecs`, new scenario: a file waiting behind the menu still waits behind the export |
| Security: warning (U3), log | `ConfirmingTheWarningSpecs`; `AppLogPrivacyProperties` |
| Usability: keyboard (U2), Back | `ClosingTheExportSheetSpecs`, `…ScreenSpecs`, `KeepingTheKeyboardInTheExportSheetScreenSpecs`; screen reader: nobody has tried |
| Portability | CI has Chromium only; Firefox by hand |
| Maintainability | the new rules; licences by hand, both MIT |
| Performance (PF2, PF5) | tap and download measured, `main` against B |

FIRST: application specs without browser or waiting; own store per `Device`; ten runs; written first.

## Specs and rules

- New spec classes: `KeepingTheKeyboardInTheExportSheetScreenSpecs` (command: Tab, Shift+Tab, real keys, D-209); `ShowingAListenersErrorSpecs` (display). D-208 goes into `OpeningTheExportSheetSpecs`.
- New architecture rules, each with a planted breach: `FeatureRules` (no feature or part knows another; existing breaches listed in `eng/known-breaches.txt`), `AppStoreRules` (slices only calculate; unmarked components fetch only texts, existing ones listed; no `IStore`, `IFeature`), `CommandRules` (a component's command is a user command or listed quiet).

## Where the draft overrules, on this branch only

| Rule | Place | Stays in force by |
| --- | --- | --- |
| ADR-054, folders by feature | `General`, `Parts` | features keep theirs |
| ADR-053, no ceremony | command, handler, event | draft's flow only |
| ADR-034, 039 | Fluxor itself uses `UtcNow`, `Task.Run` | our code does not; bans unchanged |
| `AGENTS.md` 4b, `Did` before await | Export's commands | `CommandRules` |

Rules that would fail:
- `LogLineRules`, literal names: `UserCommandLog` makes a line from a `CommandName`. One listed file; the rule then also checks `CommandName.Of`.
- `LogLineRules`, silent commands: `OutlineScreen.StartExport`, one quiet entry: the log hears the command.

By reading, no other fails.

## Bridges

1. The menu's Export entry calls `StartExport` (until D).
2. `BranchFiles` saves, tells `ISheetDone`, logs `export.save` (C).
3. Messages keep their visitor (E), `show-message` its old line (C).
4. The store's four export members (C).

## Warning signs, before → planned

- `OutlineScreen`: 327 → 310 lines, 75 → 72 public: 1 goes; 3, 7 stay.
- `ScreenState`: 64 → 61 public: 3. `Browsing`: 28 → 27: 3, 7.
- `ScreenContext`, `OutlinePage`, `TreeInMemory`: 7.
- 10 fires: old members leave.

## Tensions

- "No abstraction that nothing needs" against open/closed: History, places, forms have one user. The draft wins.
- `Covered` keeps Liskov: every old command works on it as on `Exporting`.

Alternative: `Exporting` stays, only its content moves. Not chosen: "a sheet is open" would have two owners.
