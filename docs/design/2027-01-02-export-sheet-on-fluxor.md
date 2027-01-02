# Design note: the sheet of Export on Fluxor

- Queue entry and sources: "Third slice: the sheet of Export"; ADR-019, 041, 042, 045, 051, 064, 080, 089, 104 to 106, 109; `2026-12-31-fluxor-keeps-exports.md`; #100.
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
- **None:** `ExportSheetView` draws nothing, `BranchFiles` exports nothing. On closing, the sheet redraws before the page removes it (tried); `ExportOpened` can fail.
- **Redraw after an import:** the page does not redraw the sheet, even one with a callback (tried); the sheet listens to `OutlineScreen.ChangedByItself`, raised by the import (tried).

## 2. Who names Export

| | Before | After |
| --- | --- | --- |
| `Client.App/Outline` | 11 files | 7: menu (3), message (2), `TreeInMemory`, `TreeLines` |
| `Client/Outline` | 9 files | 9; `OutlinePage` only draws the sheet |
| Without Export's line (M5) | no start | starts; the item menu fails |

`ScreenState`, `ScreenContext`, `Browsing`, `OutlineScreen` no longer name Export. Focus, Import and the tutorial still use `Export/Formats`. Through `SheetSteps`, Export gets selected item, tree, message and log. M4, M6 not reached. Later: sheets drawn by name (`DynamicComponent`), a message contract, formats moved.

## Types

- New, `Framework.Contracts`: `IAppEvent`, `IAppEvents.Tell`, `ISheetOpened`, `SheetClosed`, `SheetName`. `Framework.Parts`: `HeardState`, `AppEventRule`, sharing error handling with `KeptState`. `Outline`: `NamedSheetOpen`, `SheetSteps`. Export: `ChosenExport`, its four events, `ExportDisplay`, `ExportTestIds` (the sheet's).
- Gone: `Exporting`, `ExportSteps`.
- Change: `ExportFeature`, `FeatureStateRules` (card C), `FeatureStates`, `FeatureStatesSetup`, `KeptState`, `IFeatureStates`, `OutlineScreen`, `ScreenState`, `ScreenContext`, `Browsing`, `BranchFiles`, `BranchExport`, `ExportSheet`, `ExportSheetView`, `OutlinePage`, `ItemMenuPopover`, `Program`, `TestIds`. Helpers: `Device`, `DeviceExport`, `TutorialOnTheDevice`, `PhoneExport`, `FeaturesInSpecs`, `SpecRun`, `SpecHostProgram`.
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

## 3. Commands (card A)

Export is one command, opening its sheet. Known forms: .NET's `ICommand`, WinUI's `XamlUICommand` (adds label, icon, keys), VS Code (id apart from menu). Either way text, icon and test id stay in Client. Export has no key.

Import opens its picker during the tap, Focus needs the scroll position, Open link is a link: a form for Export alone misses all three.

## 4. `app.css` (card B)

Only shared classes; no split needed.

## 5. `Fluxor.Blazor.Web` (card C)

- Needed: `FluxorComponent`, the smart marker; it redraws on a changed `IState`, as taps do; mainly for M9.
- Not used: `StoreInitializer`; it holds an `eval` (ADR-045), and `FeatureStates` starts the store.
- `FeatureStateRules` turns red on it (tried): outside `Framework.Parts` it allows only `IState`.
- Download: 17 KiB without AOT (Brotli files of `dotnet publish src/ThoughtTree.Client -c Release`, trial on `main`, 2027-01-02). With AOT: after step 4, also against the app without Fluxor; then ADR-104's number.

## 6. Specs

The 53 application and 22 screen scenarios on sheet, message and log stay word for word; no test moves first.

New scenarios, with planted mistakes (new class: the first):

- `HearingAppEventsSpecs`: an app event changes the state; a failing rule leaves it, harms no other state, is reported.
- `StartingTheFrameworkSpecs`: the outline starts without any feature.
- `OpeningTheExportSheetSpecs`: the number follows an import (D-208; on the screen too); "as last time" stays (D-208); opened twice, the second sheet starts afresh.
- `ClosingTheExportSheetSpecs`: after arriving elsewhere, saving exports nothing.
- Rules: components without the marker fetch only texts (old ones listed); kept states reach no port or I/O.

## 7. Steps, each green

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

- **A. Form of a command:** now, with Export alone; or its own slice, with a second command.
- **B. `app.css`:** joined, isolation, SCSS, or wait.
- **C. Smart marker:** `FluxorComponent`, rule widened; or no package yet.
- **D. Amend ADR-104**, before step 1: a feature may also bring how an app event changes its state; after an error it is not taken again; `FluxorComponent` is allowed.
