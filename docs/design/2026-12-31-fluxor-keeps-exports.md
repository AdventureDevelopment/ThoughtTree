# Design note: Fluxor keeps what Export works out

- Queue entry and sources: "The client framework, in small slices"; ADR-002, 041, 050, 053, 105, proposed 104; builds on `2026-12-31-export-stored-events.md`.
- UX decisions, all current: D-180 (touched); D-128, D-182, D-204, D-205, D-207.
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

Client does not see Domain; hence `AddExport`.

**The slice after, on paper:** Export's sheet changes by app events, which a second `Keep` takes: `states.Keep(ChosenExport.None, (chosen, appEvent) => chosen.After(appEvent))`. The name still fits; only starting over falls away.

## How it works

`TreeInMemory.Keep` hands over the whole log after each write. Each state remembers the log last taken and asks `ChangeSince` what is new. Inside the error handling it works out the state, remembers the log, sets the state; if a listener throws then, no event is lost or counts twice.

**`ChangeSince` stays (D3).** It is right for any earlier state of the same log (a log only grows, and a late event shifts the last known one) and for another tree (no shared event id). It can be wrong only for logs that share events and each lack some; none exist before a stored log is opened (card A).

## Two checks on Fluxor 6.11.0

1. **Start:** events written before the store starts wait in order and arrive when it starts. `FeatureStates` calls `InitializeAsync()` when made, as Fluxor's tutorial does.
2. **A rule throws:** the caller sees the error; the failing state and those registered after it miss the event for good. So `KeptState` catches and reports it. The state stays, failing there until a late event before it, a new tree or a corrected app helps.

## Files

Go: `IFeatureProjection`, `IHandOutEventLogChanges`, `FeatureProjections`, `ExportProjection`. New: the names below; package `Fluxor`.

Change: `TreeInMemory`, `OutlineScreen`, `ScreenContext`, `Exporting`, `PastExports`, `Features`, `Program`; project files; the queue entry.

## Names (Fluxor's word in brackets)

Built with these; the owner settles them in the pull request.

In `Framework.Contracts`:

- `IFeatureStates.Keep(empty, after)`: keep my state (initial state, reducer)
- `IEventLogFollower.Follow(log)`: hears that the log grew

In `Framework.Parts`:

- `FeatureStates`: starts Fluxor, passes the log (store)
- `KeptState`: a state and the log last taken (feature)
- `StateRule`: what a feature gave
- `EventLogGrew`: carries the log (action)
- `AddFeatureStates` (`AddFluxor`)

Elsewhere:

- `AddExport`: what Export brings
- `IState<PastExports>`: how Export reads (the same)
- `PastExports.After(treeEvent)`
- `ReadingFeature`, `FollowedExports` (test helpers)

## State

`PastExports`, owned by Export, kept in memory by `KeptState`. Computed: last format, warning. Must not exist: a state ahead of its log or with a gap. New events, formats: none.

## Warning signs, `main` -> planned (limit 400)

- Lines: `TreeInMemory` 124 -> 123, `ScreenContext` 104, `OutlineScreen` 327, `Program` 50 -> 49. Public members stay 18, 21, 75, 1.
- Sign 7 stays on all four, 1 and 3 on `OutlineScreen`. Sign 2: at most one field. Sign 10: three constructors. Others: none.

## Specs

First commits, on the old code; afterwards only the helpers' inside changes:

1. `PastExportsProperties` (pieces and order) and two `ReplayBudgets` move onto `FollowedExports` (`tests/support`). Mistakes: first export wins; each change starts over; replay quadratic.
2. `ReadingDomainEventsSpecs` moves from `Outline` to `Framework.Contracts`, onto `ReadingFeature`. Mistakes: start or import not handed out; whole log each time.

`ExportsOfOneTree`, `Device`, `TutorialOnTheDevice` change inside only. The plan needs neither part of the pull request before it.

New, in `Framework.Parts`, with planted mistakes:

- `ReadingFeatureStatesSpecs` (display: what a feature's state holds)
  - A late event starts it over: old answer kept.
  - So does a new, longer tree: only lengths compared.
  - A failing feature, registered first, costs no other an event: error not caught.
  - It stays as it was after the next event: failed event counted as taken.
  - It recovers through a late event: never tried again.
  - A throwing listener makes no event count twice: state set before the log.
- `ShowingFailedFeaturesSpecs` (display: the reported error): error swallowed.
- `StartingTheAppSpecs` (command: start), without any feature: empty list refused.

Existing: `OpeningTheExportSheetSpecs` (store not started), `ExportingScreenSpecs` (Export not listed).

Tried, except the first commits. New architecture rule, with breaches: Fluxor's store, dispatcher or features outside `Framework.Parts`; its types in `Framework.Contracts`; an assembly search.

## M4 to M9

- **M4:** for keeping a state, not reading it. **M8:** unchanged.
- **M5:** not reached; no start without Export.
- **M7:** contracts name no feature or Fluxor type; check later.
- **M9:** the first such state; its rule lies in Domain. Check with the sheet's rule.

Open: several trees. Fluxor keeps one state per type: it must hold all trees, the hand-over name one.

## Findings

- **Review of #104:** settles 2; 4 stays guarded; 3 open.
- **Clean-code review:** settles D4 (card B (b)), C2, C5, C6, T5, D5's spec; partly D1, D7, C3. Open: D2, D6. Card A (c) no longer fits. Not in this slice: T1 to T4, T6 to T11, C1, C4.

## Cost

`Fluxor` 6.11.0, MIT; its dependency and the specs' `Microsoft.Extensions.DependencyInjection` (both MIT) are in the app. Download: 171 KiB with `Fluxor.Blazor.Web` (spike, table 2), which comes later.

## Alternative considered

Fluxor's `[FeatureState]` and `[ReducerMethod]`, not chosen: each feature would write starting over.

## Decisions for the owner

Taken: the first (coordinator, 2026-12-31).

1. **A feature fails:** the user's action goes on, the error goes to console and app log. Risk: an old format until corrected. Instead: the action stops; tree changed, no message.
2. **Reading:** Fluxor's `IState<…>`. Risk: features name Fluxor. Instead: our own contract; components need Fluxor's.
3. **Hand-over:** `IEventLogFollower` in `Framework.Contracts` until the tree has its own folder. Risk: features see it. Instead: the tree tells Fluxor; breaks ADR-105 and ADR-104.
4. **Setup:** `AddFluxor`, documented. Risk: empty list, no full trimming. Instead: `FeatureStates` makes store and dispatcher; less code, trims fully (design reviewer); undocumented, unknown with `Fluxor.Blazor.Web`.
