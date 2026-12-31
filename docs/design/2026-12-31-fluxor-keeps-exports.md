# Design note: Fluxor keeps what Export works out

- Queue entry and sources: "The client framework, in small slices" (owner, 2026-12-31); ADR-002, 041, 050, 053, 105, proposed ADR-104; builds on `2026-12-31-export-stored-events.md`.
- UX decisions: D-180 current (points 1 and 2 touched); D-128, D-182, D-204, D-205, D-207 current, untouched.
- Behaviour: unchanged.

## What a feature writes

```csharp
// Client.App/Export
public static void AddExport(this IFeatureStates states) =>
    states.Keep(PastExports.Empty, (past, treeEvent) => past.After(treeEvent));
// Tags, on paper
public static void AddTags(this IFeatureStates states) =>
    states.Keep(TaggedItems.Empty, (tagged, treeEvent) => tagged.After(treeEvent));
// Client/Features.cs, one line per feature
states.AddExport();
```

Tags' `After` adds or removes one tag on one item. `Features.cs` cannot name `PastExports`, since Client does not see Domain; hence `AddExport`.

## How it works

`TreeInMemory.Keep` hands over the whole log after each write. Each state remembers the log it last took and asks `ChangeSince` what is new to it.

## Two checks on Fluxor 6.11.0 (throwaway programs, 2026-12-31)

1. **Start:** events written before the store starts are kept in order, and all arrive when it starts; until then the state is empty. Smallest way: `FeatureStates` calls `InitializeAsync()` when made, as Fluxor's console tutorial does; it finishes at once.
2. **A rule throws:** the caller sees the error. States registered before the failing one have the event, those after it never get it; the failing one misses it for good. So `KeptState` catches the error and keeps the log it last took; the next event brings the missed ones too.

Also seen: a write made while Fluxor handles another change returns before the state has it. Nothing does that yet.

A rough build of this plan in a copy passed the application specs and Export's UI specs; its trimmed release build starts.

## Files

- Go: `IFeatureProjection`, `IHandOutEventLogChanges`, `FeatureProjections`, `ExportProjection`.
- New: the names below; packages.
- Change: `TreeInMemory`, `OutlineScreen`, `ScreenContext`, `Exporting`, `PastExports`, `Features`, `Program`.
- Stay: `EventLogChange`, `Projector`, our own tree store.

## Names, for the owner (in brackets Fluxor's word)

In `Framework.Contracts`:

- `IFeatureStates.Keep(empty, after)`: "keep this state for me" (initial state, reducer)
- `IEventLogFollower.Follow(log)`: is told that the log moved on

In `Framework.Parts`:

- `FeatureStates`: starts Fluxor, passes the log on (store, dispatcher)
- `KeptState`: one state and the log it last took (feature)
- `StateRule`: the two things a feature gave
- `EventLogMoved`: the message with the log (action)
- `AddFeatureStates`: sets all up at the start (`AddFluxor`)

Elsewhere:

- `AddExport`: what Export brings
- `IState<PastExports>`: how Export reads (the same)
- `PastExports.After(treeEvent)`: takes one event instead of a change
- `ReadingFeature` in the specs: was `PlantedProjection`

## State

`PastExports`, owned by Export, kept in memory by `KeptState`. Computed: last format, kind of warning. Must not exist: a state ahead of its log. New events, formats: none.

## Warning signs, `main` -> planned (limit 400 lines)

- `TreeInMemory`: lines 124 -> 123, public members 18; sign 7 stays.
- `ScreenContext`: 104, 21; sign 7 stays.
- `OutlineScreen`: 327, 75; signs 1, 3, 7 stay.
- `Program`: 50 -> 49; sign 7 stays.
- `PastExports`, `Exporting`, `Features`: none. Sign 2: at most one field. Sign 10: three outline constructors change again.

## Specs

Word for word: all scenarios. Helpers change: `Device`, `TutorialOnTheDevice`, `ExportsInTheLog`; the last also answers `past.After(change)`, so properties and budgets stay too.

New, each with the planted mistake it finds:

- A late event, or a new tree, starts a feature's state over: the old answer is kept.
- A failing feature costs no other an event: error not caught.
- It catches up with the next event: failed event counted as taken.
- Its error is reported: error swallowed.
- The app starts without any feature: Fluxor refuses an empty list.

Existing:

- `ReadingDomainEventsSpecs`: whole log each time.
- `OpeningTheExportSheetSpecs`: store never started.
- `ExportingScreenSpecs`: Export missing in the list.

All but "reported" were tried. New architecture rule, with a breach: only `Framework.Parts` uses Fluxor's store, dispatcher and features.

## M4 to M8

- **M4:** holds for keeping a state, not for reading it: the outline still hands it to the sheet.
- **M5:** not reached; without Export's line the app does not start.
- **M7:** contracts name no feature and no Fluxor type; its check comes later.
- **M8:** unchanged.

Open: a state per tree. Fluxor keeps one state per type, so it will hold all trees, by tree; the hand-over must then name the tree.

## Findings

- **Review of #104:** settles 2 and "empty and apply"; 4 stays guarded; 3 open.
- **Clean-code review:** settles D4 (card B (b)), C2, C5, C6, the spec of D5. Partly: D1, D7, C3, T5. Open: D2, D3, D6, C1, C4, card C. Card A (c) no longer fits: catching up compares two logs.

## Cost

- `Fluxor` 6.11.0, MIT; needs `Microsoft.Extensions.DependencyInjection.Abstractions`. `Fluxor.Blazor.Web` waits for the first component.
- `Microsoft.Extensions.Logging.Abstractions` (Client.App) and `Microsoft.Extensions.DependencyInjection` (specs). All three MIT and already in the app.
- Download: 171 KiB for both Fluxor packages (spike, table 2); less here.

## Alternative considered

Fluxor's documented way, `[FeatureState]` and `[ReducerMethod]`: not chosen: each feature would write starting over, and check 2 applies.

## Decisions for the owner (ADR-104 follows the proposals)

**1. A feature fails: what happens to the user's action?**
- (a) It goes on; the error goes to console and app log. Risk: Export shows an old format until its rule works again. (proposal)
- (b) All states take the event, then the action stops with the error. Risk: the tree has changed, but message and log line are missing.

**2. How does a feature read its state?**
- (a) Fluxor's `IState<…>`. Risk: every feature names Fluxor. (proposal)
- (b) A contract of our own. Risk: one more type, and components need Fluxor's later.

**3. The hand-over between tree and framework**
- (a) `IEventLogFollower` stays in `Framework.Contracts` until the tree has its own folder. Risk: every feature sees it. (proposal)
- (b) The tree tells Fluxor directly. No contract; risk: our own store depends on Fluxor.
