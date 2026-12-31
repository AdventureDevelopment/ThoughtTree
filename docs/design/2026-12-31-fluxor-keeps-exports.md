# Design note: Fluxor keeps what Export works out

- Queue entry and sources: "The client framework, in small slices"; ADR-002, 041, 050, 053, 104, 105; `2026-12-31-export-stored-events.md`; draft #100.
- UX decisions, all current: D-180 (touched); D-128, D-182, D-204, D-205, D-207.
- Behaviour: unchanged.

## What a feature writes

```csharp
// Client.App/Export
public static void AddExport(this IFeatureStates states) =>
    states.Keep(PastExports.Empty, static (past, treeEvent) => past.After(treeEvent));
// Tags, on paper: which item carries which tag
states.Keep(TaggedItems.Empty, static (tagged, treeEvent) => tagged.After(treeEvent));
// Client/Features.cs, one line per feature
states.AddExport();
```

Client cannot see Domain; hence `AddExport`. **The slice after:** a second `Keep` takes the sheet's app events: `states.Keep(ChosenExport.None, static (chosen, appEvent) => chosen.After(appEvent))`.

## How it works

`TreeInMemory.Keep` hands over the whole log after each write. Each state asks `ChangeSince` what is new since the log it last took. Inside the error handling it works out the state, remembers the log, then sets the state. So the log is taken **idempotently**: the same log or event again changes nothing, also after an error, a throwing listener or a write during a dispatch (tried). The rule given to `Keep` is a **pure function**; it need not be idempotent (it may count).

**`ChangeSince` stays (D3).** It is right for any earlier state of the same log (a log only grows; a late event shifts the last known one) and for another tree (no shared event id). It can skip events only between logs that each lack some of the other's, once one is stored (card A).

## Two checks on Fluxor 6.11.0

1. **Start:** events written before the store starts wait in order and arrive when it starts. `FeatureStates` calls `InitializeAsync()` when made and throws unless it finishes at once (#100). Its services are singletons, like `OutlineScreen`; scoped, the default, the app does not open.
2. **A rule throws:** the caller sees it; the failing state and those registered after it lose the event. So `KeptState` catches and reports it. The state stays until an event before it, a new tree or a corrected app helps.

## Files

Go: `IFeatureProjection`, `IHandOutEventLogChanges`, `FeatureProjections`, `ExportProjection`. New: the names below, `Fluxor`. Change: `TreeInMemory`, `OutlineScreen`, `ScreenContext`, `Exporting`, `PastExports`, `Features`, `Program`; project files; the queue entry.

## Names (Fluxor's in brackets; the owner settles them in the pull request)

`Framework.Contracts`:

- `IFeatureStates.Keep(empty, after)` (initial state, reducer)
- `IEventLogFollower.Follow(log)`: hears that the log grew

`Framework.Parts`:

- `FeatureStates`: starts Fluxor, passes the log (store)
- `KeptState`: a state and the log last taken (feature)
- `StateRule`; `EventLogGrew`: carries the log (action); `AddFeatureStates` (`AddFluxor`)

Elsewhere:

- `AddExport`; `PastExports.After(treeEvent)`; `IState<PastExports>`: how Export reads (the same)
- `ReadingFeature`, `FollowedExports`, `FeaturesInSpecs` (test helpers)

## State

`PastExports`, owned by Export, kept in memory by `KeptState`. Computed: last format, warning. Must not exist: a state ahead of its log or with a gap. New events, formats: none.

## Warning signs, `main` -> planned (limit 400)

Lines: `TreeInMemory` 124 -> 123, `ScreenContext` 104, `OutlineScreen` 327, `Program` 50 -> 49. Public members stay 18, 21, 75, 1. Sign 7 stays on all four, 1 and 3 on `OutlineScreen`; sign 10: three constructors; others: none.

## Specs

First commits, on the old code; afterwards only helpers change inside:

1. `PastExportsProperties` (order) and two `ReplayBudgets` move onto `FollowedExports` (`tests/support`). Mistakes: first export wins; each change starts over; replay quadratic.
2. `ReadingDomainEventsSpecs` moves from `Outline` to `Framework.Contracts`, onto `ReadingFeature`. Mistakes: start or import not handed out; whole log each time.

**Specs turn red when a feature fails:** `Device` and `TutorialOnTheDevice` use `FeaturesInSpecs`, whose log throws inside the user's action and which refuses scoped services; in the browser the console error does it. Spec host unchanged.

New, in `Framework.Parts`, with planted mistakes:

- `ReadingFeatureStatesSpecs` (display: a feature's state)
  - A late event starts it over: old answer kept.
  - So does a new, longer tree: only lengths compared.
  - Taking the same events again changes nothing (a rule that counts): last known event handed out again.
  - A failing feature, registered first, costs no other an event: not caught.
  - It stays as it was after the next event: failed event taken.
  - It recovers through a late event: never tried again.
  - A throwing listener doubles no event: state set first.
- `ShowingFailedFeaturesSpecs` (display: the error): swallowed.
- `StartingTheAppSpecs` (command: start), without any feature: empty list refused.

Old: `OpeningTheExportSheetSpecs` (store not started), `ExportingScreenSpecs` (Export missing). All tried.

`FeatureStateRules`, with breaches, after #100:

- Only `Framework.Parts` uses Fluxor's store, dispatcher or features; no Fluxor type in `Framework.Contracts`; no assembly search.
- The rule given to `Keep` is pure: it captures nothing, calls only its own state.

## M4 to M9

**M4:** for keeping a state, not reading it. **M5:** no start without Export. **M7:** contracts name no feature or Fluxor type. **M8:** unchanged. **M9:** checked for `Keep`.

Open: several trees. one state per type must hold them all, the hand-over name one.

## Findings

**Review of #104:** settles 2; 4 stays guarded; 3 open. **Clean-code review:** settles D4 (card B (b)), C2, C5, C6, T5, D5's spec; partly D1, D7, C3. Open: D2, D6. Card A (c) no longer fits. Not here: T1 to T4, T6 to T11, C1, C4.

## Cost

`Fluxor` 6.11.0, MIT; its dependency and the specs' `Microsoft.Extensions.DependencyInjection` (MIT) are in the app. Download, not AOT: 49 KiB over `main` (Brotli files of `dotnet publish src/ThoughtTree.Client -c Release`, 2026-12-31).

## Alternative considered

Fluxor's `[FeatureState]` and `[ReducerMethod]`: each feature would write starting over.

## Decisions for the owner (first one decided, 2026-12-31)

1. **A feature fails:** the action goes on, the error goes to console and app log. Risk: old format, no sign on screen. Instead: the action stops, or Blazor shows the error (#100).
2. **Reading:** Fluxor's `IState<…>`; features name Fluxor. Instead: our own contract.
3. **Hand-over:** `IEventLogFollower` in `Framework.Contracts` until the tree has its own folder; features see it. Instead: the tree tells Fluxor; breaks ADR-105 and ADR-104.
4. **Setup:** `AddFluxor`, documented; no full trimming. Instead: `FeatureStates` makes store and dispatcher; trims fully (design reviewer), undocumented, unknown with `Fluxor.Blazor.Web`.
