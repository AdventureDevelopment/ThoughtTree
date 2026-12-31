# Design note: Export keeps its own projection of stored events

- Queue entry and sources: "First slice: Export gets its stored events through a contract"; option B of the patterns page (owner, 2026-12-31); ADR-002, 014, 016, 027, 053, 078, 105; M5, M8.
- UX decisions: D-180 current (points 1 and 2 touched); D-128, D-182, D-204, D-205, D-207 current, untouched.
- Behaviour: unchanged.

## The contract

```csharp
// Client.App/Framework.Contracts
public interface IFeatureProjection { void Take(EventLogChange change); }
public interface IHandOutEventLogChanges { void HandOut(EventLogChange change); }

// Domain/Outline, beside Projector; closed: AddedAtTheEnd, FromTheStart
public abstract record EventLogChange
{
    public abstract TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, TreeEvent, TResult> apply);
}

// Domain/Outline/Projector
public EventLogChange ChangeSince(Projector before);
```

- **Starting over** lies in `Replay`: `AddedAtTheEnd` applies its events to `soFar`, `FromTheStart` applies all events to `empty`. A feature writes only `apply`.
- **`ChangeSince`** holds only if `before` is an earlier state of the same log; `Keep` ensures it, since `Adopt` refuses a branch made from another state. If the last event of `before` still has its position, only the end is new. Otherwise, or if `before` is empty or longer, it answers `FromTheStart`.
- **One path for all:** `TreeInMemory` gets one private `Keep(Projector next)`, used by `Write` and `Adopt`. It gives `next.ChangeSince(before)` to `IHandOutEventLogChanges`; `FeatureProjections` passes it to each projection in the list.
  - Start of the app: the first event starts every projection over.
  - New event: one event at the end.
  - Import: `Adopt` hands over the events of the whole branch, read from the log.
  - Late event: starts over. Only Domain tests reach this; the app has no sync yet.

## New types

| Type | Place | Purpose |
| --- | --- | --- |
| `EventLogChange` | Domain/Outline | what is new in the event log |
| `PastExports` | Domain/Export | immutable: latest export per item, devices that exported; `After(EventLogChange)`, `LatestExportOf`, `HasExportFrom` |
| `IFeatureProjection`, `IHandOutEventLogChanges` | Client.App/Framework.Contracts | the two contracts |
| `FeatureProjections` | Client.App/Framework.Parts | one loop over the projections; keeps nothing else |
| `ExportProjection` | Client.App/Export | holds the current `PastExports` |
| `Features` | Client, beside `Program` | the list; holds `AddProjection` |

The list's only line: `services.AddProjection<ExportProjection>();`

`AddProjection` registers **one** instance for both types: `ExportProjection` as a singleton, `IFeatureProjection` as a transient that fetches it. `Program` registers `FeatureProjections` as a transient too; it keeps nothing. `OutlineScreen` receives `IHandOutEventLogChanges` and `ExportProjection`; with two instances the sheet would never show a last format. `ExportingScreenSpecs` guards this through the real `Program`.

## State

- `PastExports`, owned by `ExportProjection`, in memory only. Computed: last format, kind of warning.
- New domain events, stored formats, UI members: none.

## Types that change

| Type | Lines, limit 400 | Public members | Signs before -> after |
| --- | --- | --- | --- |
| `Projector` | 103 -> 115 | 8 -> 7 | none -> none |
| `TreeInMemory` | 118 -> 124 | 19 -> 18 | 7 -> 7, 10 |
| `ScreenContext` | 101 -> 104 | 20 -> 21 | 7 -> 7 |
| `OutlineScreen` | 327 -> 327 | 75 -> 75 | 1, 3, 7 -> same |

- `BranchExport` (48), `Exporting` (25), `Program` (48 -> 50): no sign.
- Measured at `21b2857` in a shallow clone (sign 7: fetched history only). Sign 2: 0 or 1 field, unchanged.
- `TreeInMemory`: `LatestExportOf` and `HasExported` go, `Device` comes; constructor, `Write` and `Adopt` change once (sign 10, a false alarm per the reviewer: later features do not touch them).
- `OutlineScreen`: only the constructor changes (`IHandOutEventLogChanges` for the tree, `ExportProjection` for the context).
- Helpers: `Log` can write an export; the constructor call in `Device` (signs 3, 7; it always plants a projection) and `TutorialOnTheDevice` (7). `SpecHostProgram` stays as it is: the projection survives a spec run, and the first event of the next one starts it over.
- Guarded by: `ProjectorSpecs`, `ExportingSpecs`, `OpeningTheExportSheetSpecs`, the import specs, `ExportPointProperties`.

## Existing tests

The 39 scenarios of #103 stay word for word. Five lines ask the projector for what leaves it; they stay too:

- `ExportingSpecs.cs:89`: `log.LatestExportOf(Log.Id("ideas"))?.Format.ShouldBe(ExportFormat.Opml)`
- `:92`: `log.LatestExportOf(Log.Id("reading")).ShouldBeNull()`
- `:109`: `log.HasExportFrom(new DeviceId(Log.Laptop)).ShouldBeTrue()`
- `:110`: `log.HasExportFrom(new DeviceId(Log.Phone)).ShouldBeFalse()`
- `ExportPointProperties.cs:57`: `….Where(log.HasExportFrom)…`

## New specs and tests

- `Domain.Specs/Export/RememberingExportsSpecs`; a missing export fails here, while line 89 passes (`?.`)
  - `D_180_An_export_that_arrives_late_does_not_replace_the_format_of_a_later_one`
  - `D_180_A_late_export_of_an_item_never_exported_gives_its_last_format`
  - `D_180_Of_exports_that_arrive_together_the_one_with_the_highest_clock_is_the_last`
  - `D_180_A_late_export_of_another_device_does_not_count_for_this_one`
- `Domain.Specs/Outline/FollowingTheEventLogSpecs`
  - `An_event_that_arrives_late_starts_the_collecting_over`
  - `A_shorter_event_log_than_before_starts_the_collecting_over`
- `Client.App.Specs/Export/OpeningTheExportSheetSpecs`
  - `D_180_After_an_import_the_format_of_the_last_export_is_still_marked`
- `Client.App.Specs/Outline/ReadingDomainEventsSpecs` (ADR-105); its one display: the domain events a planted projection has read
  - `A_feature_reads_the_inbox_and_the_tutorial_from_the_start`
  - `A_feature_reads_every_item_of_an_import_in_the_agreed_order`
  - `A_feature_reads_only_the_new_event_after_a_change`
- `Domain.Properties/Export/PastExportsProperties`: any pieces, order and duplicates give the same answers as all at once.
- `ReplayBudgets`: taking events one at a time, and starting over, each grow about linearly up to 100,000 events.
- No architecture check: a queue entry has it.

## What still names the export event

`Projection` (its empty case), `OutlineCommands.Export`, `TreeInMemory.Export`, `TreeLines`, rule 31 of the reference model. So M8 is not reached; nor is M5, since `OutlineScreen` still needs Export.

## Left out

Saved points, Fluxor, a log listener, relations, tags. Each late batch costs a full pass.

Afterwards we know whether one function per feature is enough, and what the outline still needs.

## Alternative considered

Redux-style reducers; not chosen, because the core would hold state of types it does not know.

## Owner decisions

**1. Who calls the projections?** A class in `Framework.Parts`, behind a second contract (owner, 2026-12-31); ADR-105 stays as it is.

**2. What happens to the five test lines?** They stay word for word (owner, 2026-12-31): extension methods of the same names in `tests/support/ThoughtTree.Testing` answer through `ChangeSince` and `PastExports`, with a global `Using` in both test projects. They always replay from the start.

## Steps

1. `spec`: Domain specs, with `EventLogChange`, `ChangeSince`, `PastExports`.
2. `test`: property and budgets.
3. `feat`: both contracts, `FeatureProjections`, `ExportProjection`, list, `Keep`; its specs.
4. `refactor`: the sheet asks `ExportProjection`; the old methods go, the test helper comes.
