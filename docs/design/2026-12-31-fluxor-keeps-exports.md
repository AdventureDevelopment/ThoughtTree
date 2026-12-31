# Design note: Fluxor keeps what Export works out

- Queue entry and sources: "The client framework, in small slices" (owner, 2026-12-31); ADR-002, 041, 050, 053, 105, proposed ADR-104; builds on `2026-12-31-export-stored-events.md`.
- UX decisions, all current: D-180 (points 1, 2 touched); D-128, D-182, D-204, D-205, D-207 (untouched).
- Behaviour: unchanged.

## What a feature writes

```csharp
// Client.App/Export
public static void AddExport(this IFeatureStates states) =>
    states.Keep(PastExports.Empty, (past, treeEvent) => past.After(treeEvent));
// Tags, on paper: which item carries which tag
states.Keep(TaggedItems.Empty, (tagged, treeEvent) => tagged.After(treeEvent));
// Client/Features.cs, one line per feature
states.AddExport();
```

`Features.cs` cannot name `PastExports`, since Client does not see Domain; hence `AddExport`.

**The slice after, on paper:** Export's sheet changes by app events, which a second `Keep` takes: `states.Keep(ChosenExport.None, (chosen, appEvent) => chosen.After(appEvent))`. The name still fits; the compiler tells them apart (tried). Only starting over falls away.

## How it works

`TreeInMemory.Keep` hands over the whole log after each write. Each state remembers the log it last took and asks `ChangeSince` what is new. Inside the error handling, in order: work out the state, remember the log, set the state. Fluxor tells listeners while setting; if one throws, no event is lost or counts twice.

## Two checks on Fluxor 6.11.0 (throwaway code)

1. **Start:** events written before the store starts wait in order and arrive when it starts. `FeatureStates` calls `InitializeAsync()` when made, as Fluxor's tutorial does.
2. **A rule throws:** the caller sees the error; states registered after the failing one, and that one itself, miss the event for good. So `KeptState` catches and reports it. The state stays as it was and fails again on that event until a late event before it, a new tree or a corrected app helps.

A write made while Fluxor handles another change returns before the state has it; nothing does that yet.

## Files

- Go: `IFeatureProjection`, `IHandOutEventLogChanges`, `FeatureProjections`, `ExportProjection`. New: the names below; package `Fluxor`.
- Change: `TreeInMemory`, `OutlineScreen`, `ScreenContext`, `Exporting`, `PastExports`, `Features`, `Program`; project files (`Domain.Budgets`: a `Using` for the test helper); the queue entry.

## Names, for the owner (in brackets Fluxor's word)

In `Framework.Contracts`:

- `IFeatureStates.Keep(empty, after)`: keep this state for me (initial state, reducer)
- `IEventLogFollower.Follow(log)`: is told that the log grew

In `Framework.Parts`, the middle three internal:

- `FeatureStates`: starts Fluxor, passes the log on (store)
- `KeptState`: a state and the log it last took (feature)
- `StateRule`: the two things a feature gave
- `EventLogGrew`: carries the log (action)
- `AddFeatureStates`: sets all up (`AddFluxor`)

Elsewhere:

- `AddExport`: what Export brings
- `IState<PastExports>`: how Export reads (the same)
- `PastExports.After(treeEvent)`: takes one event
- `ReadingFeature` (specs), was `PlantedProjection`

## State

`PastExports`, owned by Export, kept in memory by `KeptState`. Computed: last format, kind of warning. Must not exist: a state ahead of its log or with a gap. New events or formats: none.

## Warning signs, `main` -> planned (limit 400)

- Lines: `TreeInMemory` 124 -> 123, `ScreenContext` 104, `OutlineScreen` 327, `Program` 50 -> 49. Public members stay 18, 21, 75, 1.
- Sign 7 stays on all four, 1 and 3 on `OutlineScreen`. Sign 2: at most one field. Sign 10: three outline constructors again. Other types: none.

## Specs

Scenarios stay word for word. Helpers change: `Device`, `TutorialOnTheDevice`, `ExportsInTheLog` (also answers `past.After(change)`).

New, each with its planted mistake:

- `ReadingFeatureStatesSpecs` (display: what a feature's state holds)
  - A late event or a new tree starts it over: old answer kept.
  - A failing feature, registered first, costs the other no event: error not caught.
  - It stays as it was after the next event: failed event counted as taken.
  - It recovers through a late event: never tried again.
  - A throwing listener makes no event count twice: state set before the log.
- `ShowingFailedFeaturesSpecs` (display: the reported error): error swallowed.
- `StartingTheAppSpecs` (command: start), without any feature: empty list refused.

Existing: `ReadingDomainEventsSpecs` (whole log each time), `OpeningTheExportSheetSpecs` (store never started), `ExportingScreenSpecs` (Export not listed).

All tried. New architecture rule, a breach each: Fluxor's store, dispatcher or features outside `Framework.Parts`; a Fluxor type in `Framework.Contracts`; a search of a whole assembly.

## M4 to M9

- **M4** holds for keeping a state, not for reading it. **M8** is unchanged.
- **M5** is not reached: without Export's line the app does not start.
- **M7:** contracts name no feature and no Fluxor type; its check comes later.
- **M9:** the first such state; its rule lies in Domain, which reaches nothing outside (ADR-027). The check comes with the sheet's rule.

Open: several trees. Fluxor keeps one state per type: it must hold all trees, the hand-over name one.

## Findings

- **Review of #104:** settles 2; 4 stays guarded; 3 open.
- **Clean-code review:** settles D4 (card B (b)), C2, C5, C6, D5's spec; partly D1, D7, C3, T5. Open: D2, D3, D6, C1, C4, card C. Card A (c) no longer fits.

## Cost

`Fluxor` 6.11.0, MIT; its dependency and, for the specs, `Microsoft.Extensions.DependencyInjection` (both MIT) are already in the app. `Fluxor.Blazor.Web` waits for the first component. Download: 171 KiB for both (spike, table 2), less here.

## Alternative considered

Fluxor's documented `[FeatureState]` and `[ReducerMethod]`, not chosen: each feature would write starting over, and check 2 applies.

## Decisions for the owner

Note and ADR-104 take the first (coordinator, 2026-12-31).

1. **A feature fails:** the user's action goes on, the error goes to console and app log. Risk: an old format shows until the app is corrected. Instead: the action stops, with the tree changed but no message.
2. **Reading:** Fluxor's `IState<…>`. Risk: features name Fluxor. Instead: our own contract; components need Fluxor's anyway.
3. **Hand-over:** `IEventLogFollower` in `Framework.Contracts` until the tree has its own folder. Risk: features see it. Instead: the tree tells Fluxor, which breaks ADR-105 and ADR-104 as written.
4. **Setup:** `AddFluxor`, documented. Risk: empty list, no full trimming. Instead: `FeatureStates` makes store and dispatcher; less code, trims fully (design reviewer), but undocumented and unknown with `Fluxor.Blazor.Web`.
