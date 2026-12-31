# Design note: Export keeps its own projection of stored events

- Queue entry and sources: "First slice: Export gets its stored events through a contract"; option B of the patterns page (owner, 2026-12-31); ADR-002, 014, 016, 027, 053, 078, 105; M5, M8.
- UX decisions: D-180 current (points 1 and 2 touched); D-128, D-204, D-205, D-207 current, untouched.
- Behaviour: unchanged.

## The contract

```csharp
// Client.App/Framework.Contracts
public interface IFeatureProjection { void Take(StoredEvents events); }

// Domain/Outline, beside Projector; closed: AddedAtTheEnd, FromTheStart
public abstract record StoredEvents
{
    public abstract TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, TreeEvent, TResult> apply);
}

// Domain/Outline/Projector
public StoredEvents StoredSince(Projector before);
```

- **Starting over** lies in `Replay`: `AddedAtTheEnd` applies its events to `soFar`, `FromTheStart` applies all events to `empty`. A feature writes only `apply`.
- **`StoredSince`** compares two states of the log. If the last event of `before` still has its position, only the end is new. Otherwise, or if `before` is empty, it answers `FromTheStart`.
- **One path for all:** `TreeInMemory` gets one private `Keep(Projector next)`, used by `Write` and `Adopt`. It hands `next.StoredSince(before)` to each projection.
  - Start of the app: the first event starts every projection over; the rest of inbox and tutorial follows.
  - New event: one event at the end.
  - Import: `Adopt` hands over the events of the whole branch, read from the log.
  - Late event: starts over. The app receives none yet (no sync), so only Domain specs reach this.

## New types

| Type | Place | Purpose |
| --- | --- | --- |
| `StoredEvents` | Domain/Outline | what is new in the log |
| `PastExports` | Domain/Export | immutable: latest export per item, devices that exported; `After(StoredEvents)`, `LatestExportOf`, `HasExportFrom` |
| `IFeatureProjection` | Client.App/Framework.Contracts | the contract |
| `ExportProjection` | Client.App/Export | holds the current `PastExports` |
| `Features` | Client, beside `Program` | the list |

The ADRs allow this as they are: calculation in Domain, contract in the client. The list names a contract that mentions a Domain type Client cannot see; that compiles (tried outside the repository).

```csharp
public static void AddFeatures(this IServiceCollection services)
{
    services.AddProjection<ExportProjection>();
}
```

## State

- `PastExports`, owned by `ExportProjection`, in memory only. Computed: last format, kind of warning.
- New events or stored formats: none. The UI receives nothing new.

## Types that change

| Type | Lines, limit 400 | Public members | Signs before -> after |
| --- | --- | --- | --- |
| `Projector` | 103 -> about 110 | 8 -> 7 | none -> none |
| `TreeInMemory` | 118 -> about 122 | 19 -> 18 | 7 -> 7, 10 |
| `ScreenContext` | 101 -> about 104 | 20 -> 21 | 7 -> 7 |
| `OutlineScreen` | 327 -> about 328 | 75 -> 75 | 1, 3, 7 -> same |

- `BranchExport` (48 lines), `Exporting` (25), `Program` (48 -> 49): no sign before or after.
- Measured at `21b2857` in a shallow clone, so sign 7 counts only the fetched history. Sign 2: 0 or 1 field, unchanged.
- `TreeInMemory`: `LatestExportOf` and `HasExported` go, `Device` comes; constructor, `Write` and `Adopt` change (sign 10).
- `OutlineScreen`: only the constructor changes (the projections, and `ExportProjection` for the context). Outline already knows Export; this adds one place.
- Helpers: the constructor call in `Device` (signs 3, 7) and `TutorialOnTheDevice` (7).
- Guarded by: `ProjectorSpecs`, `ExportingSpecs`, `OpeningTheExportSheetSpecs`, the import specs, `ExportPointProperties`.

## Existing tests

**No line changes.** The five lines call `log.LatestExportOf(…)` and `log.HasExportFrom(…)`. When these leave `Projector`, extension methods of the same names in `tests/support/ThoughtTree.Testing` answer through `StoredSince` and `PastExports`.

Before and after:

- `ExportingSpecs.cs:89`: `log.LatestExportOf(Log.Id("ideas"))?.Format.ShouldBe(ExportFormat.Opml)`
- `:92`: `log.LatestExportOf(Log.Id("reading")).ShouldBeNull()`
- `:109`: `log.HasExportFrom(new DeviceId(Log.Laptop)).ShouldBeTrue()`
- `:110`: `log.HasExportFrom(new DeviceId(Log.Phone)).ShouldBeFalse()`
- `ExportPointProperties.cs:57`: `….Where(log.HasExportFrom)…`

- Cost of keeping them: one helper of two methods and a global `Using` in both test projects. The lines read as if the log answered, and they always replay from the start; the new specs cover the rest.
- Without the helper, each would read `PastExports.Empty.After(log.StoredSince(Projector.Empty))…`; step texts and assertions would stay.
- The 39 scenarios of #103 stay word for word.

## New specs and tests

- `Domain.Specs/Export/RememberingExportsSpecs`
  - `D_180_An_export_that_arrives_late_does_not_replace_the_format_of_a_later_one`
  - `D_180_A_late_export_of_an_item_never_exported_gives_its_last_format`
  - `D_180_Of_exports_that_arrive_together_the_one_with_the_highest_clock_is_the_last`
  - `D_180_A_late_export_of_another_device_does_not_count_for_this_one`
- `Client.App.Specs/Export/OpeningTheExportSheetSpecs`
  - `D_180_After_an_import_the_format_of_the_last_export_is_still_marked`
- `Client.App.Specs/Outline/HearingStoredEventsSpecs` (ADR-105), with a listening projection planted
  - `A_feature_hears_the_inbox_and_the_tutorial_from_the_start`
  - `A_feature_hears_every_item_of_an_import_in_the_agreed_order`
- `Domain.Properties/Export/PastExportsProperties`: events taken in any pieces and any order, with duplicates, give the same answers as all at once.
- `Domain.Budgets`, `ReplayBudgets`: taking events one at a time, and starting over, each grow about linearly up to 100,000 events.
- No architecture check: the one for pure contracts is its own queue entry.

## What still names the export event

`Projection` (its empty case), `OutlineCommands.Export`, `TreeInMemory.Export`, `TreeLines`, rule 31 of the reference model. So M8 is not reached. Taken off the list, Export leaves its events readable, but `OutlineScreen` still needs it: M5 is not reached either.

## Left out

Saved points, Fluxor, `Framework.Parts`, a log listener, relations, tags. Each late batch costs a full pass.

We will know whether one function per feature is enough, and what the outline needs from Export once the projection is out.

## Alternative considered

Redux-style reducers whose state the core keeps; not chosen, because the core would hold state of types it does not know.

## Decision for the owner

**Who calls the projections?** ADR-105 puts what calls the features into `Framework.Parts`; the queue says the core hands the events over.

- (a) `TreeInMemory` loops over the contract (as above). Least code; the core does a part's work.
- (b) A class in `Framework.Parts` loops, behind a second contract. Follows ADR-105 literally; one more type and interface for one feature.

## Steps

1. `spec`: Domain specs, with `StoredEvents`, `StoredSince`, `PastExports`.
2. `test`: property and budgets.
3. `feat`: contract, `ExportProjection`, list, `Keep`; its specs.
4. `refactor`: the sheet asks `ExportProjection`; the old methods go, the test helper comes.
