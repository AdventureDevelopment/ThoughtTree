# Design note: the sheet of Export on Fluxor

- Queue entry and sources: "Third slice: the sheet of Export"; ADR-019, 041, 042, 045, 051, 064, 080, 089, 104 to 106, 109, 110 and 111 (Proposed); `2026-12-31-fluxor-keeps-exports.md`; #100.
- UX decisions, all current: D-180, D-206, D-207 (coordinator, not confirmed by the owner), D-208 (from #100) (touched); D-53, D-87, D-128, D-131, D-162, D-166, D-167 (provisional), D-179, D-182, D-185 (provisional), D-202, D-204, D-205.
- Behaviour: as on `main`, except the number of thoughts (D-208). No sketch, no tutorial line.

## 1. What moves

```csharp
states.Keep(ChosenExport.None, static (chosen, appEvent) => chosen.After(appEvent));
```

Beside today's `Keep` (tried).

- **State** `ChosenExport`, a closed record: none, or open with item, format (`FormatChoice`), last format, warning (`ExportWarning`).
- **Opening:** `ItemMenuPopover` calls `BranchFiles.Open`, which hands the screen an `ExportOpened`. `NamedSheetOpen` carries it, and `ScreenContext.Enter` alone tells: if the instance changed (by reference; a second opening can be equal), first `SheetClosed`, then the new one.
- **Inside:** `BranchFiles` tells `FormatChosen`, `WarningTicked`, `WarningExplained`, and clears the message first, as today (D-207 (1)).
- **Worked out:** title, number of thoughts, `MayExport`. The number counts ids, builds no texts. Last format and warning stay as opened.
- **Screen:** new `SmartExportSheet` (`FluxorComponent`) reads `IState<ChosenExport>`, gets the sheet from `ExportDisplay`, hands it to the dumb `ExportSheetView` and calls `BranchFiles` until commands have their form.
- **None:** it draws nothing, `BranchFiles` exports nothing. On closing, it redraws before the page removes it (tried); `ExportOpened` can fail.
- **Redraw after an import:** the page does not redraw it, even with a callback (tried); it listens to `OutlineScreen.ChangedByItself`, raised by the import (tried).

## 2. Who names Export

| | Before | After |
| --- | --- | --- |
| `Client.App/Outline` | 11 files | 7: menu (3), message (2), `TreeInMemory`, `TreeLines` |
| `Client/Outline` | 9 files | 9; `OutlinePage` only draws the sheet |
| Without Export's line (M5) | no start | starts; the item menu fails |

`ScreenState`, `ScreenContext`, `Browsing`, `OutlineScreen` no longer name Export. Focus, Import and the tutorial still use `Export/Formats`. Through `SheetSteps`, Export gets selected item, tree, message and log. M4, M6 not reached. Later: sheets drawn by name (`DynamicComponent`), a message contract, formats moved.

## Types

- New, `Framework.Contracts`: `IAppEvent`, `IAppEvents.Tell`, `ISheetOpened`, `SheetClosed`, `SheetName`. `Framework.Parts`: `HeardState`, `AppEventRule`, sharing error handling with `KeptState`. `Outline`: `NamedSheetOpen`, `SheetSteps`. Export: `ChosenExport`, its four events, `ExportDisplay`, `SmartExportSheet`, `ExportTestIds` (the sheet's).
- Gone: `Exporting`, `ExportSteps`.
- Change: `ExportFeature`, `FeatureStateRules`, `FeatureStates`, `FeatureStatesSetup`, `KeptState`, `IFeatureStates`, `OutlineScreen`, `ScreenState`, `ScreenContext`, `Browsing`, `BranchFiles`, `BranchExport`, `ExportSheet`, `ExportSheetView`, `OutlinePage`, `ItemMenuPopover`, `Program`, `TestIds`. Helpers: `Device`, `DeviceExport`, `TutorialOnTheDevice`, `PhoneExport`, `FeaturesInSpecs`, `SpecRun`, `SpecHostProgram`.
- Domain events, stored formats: none.

**Warning signs, `main` -> planned** (limit 400 lines):

| Type | Lines | Public members | Signs |
| --- | --- | --- | --- |
| `OutlineScreen` | 327 -> 322 | 75 -> 74 | 1, 3 stay |
| `ScreenState` | 150 -> 146 | 64 -> 62 | 3 stays |
| `Browsing` | 87 -> 85 | 28 -> 27 | 3 stays |
| `ScreenContext` | 104 -> 106 | 21 | none |
| `BranchFiles` | 35 -> 50 | 5 -> 6 | 10: four members |
| `TestIds` | 137 -> 135 | 67 -> 66 | 3 stays |

The others: none of 1 to 3 and 7; `Device`: 3.

## 3. Fluxor on the screen

- Not used: `StoreInitializer`; it holds an `eval` (ADR-045), and `FeatureStates` starts the store.
- `FeatureStateRules` turns red on `FluxorComponent` (tried); it will allow that one, in Client.
- Download: 17 KiB without AOT (Brotli files of `dotnet publish src/ThoughtTree.Client -c Release`, trial on `main`, 2027-01-02). With AOT: after step 4, also against the app without Fluxor; then ADR-104's number.

## 4. Specs

The 53 application and 22 screen scenarios on the sheet stay word for word; no test moves first.

New, with planted mistakes (new class: the first):

- `HearingAppEventsSpecs`: an app event changes the state; a failing rule leaves it, harms no other state, is reported.
- `StartingTheFrameworkSpecs`: the outline starts without any feature.
- `OpeningTheExportSheetSpecs`: the number follows an import (D-208; on the screen too); "as last time" stays (D-208); opened twice, the second sheet starts afresh.
- `ClosingTheExportSheetSpecs`: after arriving elsewhere, saving exports nothing.

## 5. Rules of ADR-110 and ADR-111

Checked, with planted breaches:

- Components without the marker fetch only texts; 14 old ones in `eng/fetching-components.txt`.
- Kept states reach no port or I/O; no state hears both kinds of events; no type is both kinds.
- No component reads two `IState`. Ours reads one; `ExportDisplay` adds only the tree. `BranchFiles.Open` reads `PastExports`, but is no component.
- Of `Fluxor.Blazor.Web`, only `FluxorComponent`; none subscribes to events through it.

By scenario: no app event twice. By review, as no check can judge it: owner, names, worked out or not, deciding, where an event lies. Not here: state per pane (no panes).

Known breaches, unlisted: `ScreenState` writes events while changing; Export calls message and log; "open" stands in the screen and in `ChosenExport`.

## 6. Steps, each green

1. App events, second `Keep`.
2. Spec host: new store per run.
3. `ChosenExport`; the screen knows the sheet by name.
4. Smart component, rule, package.
5. Measure; queue, `architecture.md`.

## From #100 and the queue

| Point | |
| --- | --- |
| `AppStoreInEachRun`, `SpecRun.Part`; `AppStoreRules` (components); purity of the state; start without Export | this slice |
| `StartingWithoutAFeatureSpecs`, `PlantedNeighbour`, `PlantedSheet`, `FeatureNameRules` | later, with menu and sheets by name |
| `Listener…`, `HearingAChangedTreeSpecs`, order in `TreeInMemory.Keep` | later, with the first listener |
| Dispatcher in the component; state for open sheets; listener per tap | dropped: ADR-104; two owners; not needed |

## Alternative considered

Fluxor's `[ReducerMethod]` and `IDispatcher` in the component (#100): against ADR-104.

## Decisions for the owner

Answered 2027-01-02: **A** (owner): commands get their form next slice. **B** (coordinator): `app.css` waits for a feature with own styles. **C** (coordinator): `FluxorComponent`. D-209 stays out. Open, before step 1: ADR-110, ADR-111.
