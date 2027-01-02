# Design note: the sheet of Export on Fluxor

- Queue entry and sources: "Third slice: the sheet of Export"; ADR-019, 041, 042, 045, 051, 064, 080, 089, 104 to 106, 109; `2026-12-31-fluxor-keeps-exports.md`; #100.
- UX decisions, all current: D-180, D-206, D-207 (touched); D-87, D-128, D-131, D-162, D-167 (provisional), D-182, D-185 (provisional), D-202, D-204, D-205.
- Behaviour: unchanged, except that the number of thoughts follows an import that ends while the sheet is open (D-180 (1)); `main` keeps the number from opening. No sketch, no tutorial line.

## 1. What moves

```csharp
states.Keep(ChosenExport.None, static (chosen, appEvent) => chosen.After(appEvent));
```

Beside the `Keep` for domain events (tried).

- **State** `ChosenExport`, a closed record: none, or open with item, format, last format, warning. One state type each: `FormatChoice`, `ExportWarning`.
- **App events:** `ExportOpened`, `FormatChosen`, `WarningTicked`, `WarningExplained`, raised by `BranchFiles`; `SheetClosed`, raised by `ScreenContext.Enter`, whatever ended the sheet.
- **Worked out:** title, number of thoughts, `MayExport`. `ExportOpened` brings last format and warning, so neither changes while the sheet is open.
- **Must not exist:** choice without sheet, or the reverse.
- The screen still owns which sheet is open, since that excludes editing and menus; it knows the `SheetName`.

## 2. Who names Export

| | Before | After |
| --- | --- | --- |
| `Client.App/Outline` | 11 files | 7: menu (3), message (2), `TreeInMemory`, `TreeLines` |
| `Client/Outline` | 9 files | 9; `OutlinePage` only draws the sheet |
| Start without Export's line (M5) | fails | starts; choosing "Export…" fails |

Focus, Import and the tutorial still use `Export/Formats`. Export still needs selected item, tree, message and log from the outline, through `SheetSteps`. M4, M6 not reached; `ScreenState`, `ScreenContext`, `Browsing`, `OutlineScreen` no longer break M6. Later: sheets drawn by name (`DynamicComponent`), a message contract, formats moved.

## Types

- New, `Framework.Contracts`: `IAppEvent`, `IAppEvents.Tell`, `ISheetOpened`, `SheetClosed`, `SheetName`. `Framework.Parts`: `HeardState`, `AppEventRule`, sharing the error handling of `KeptState`. `Outline`: `NamedSheetOpen`, `SheetSteps`. Export: `ChosenExport`, its four events, `ExportDisplay`, `ExportTestIds` (the sheet's).
- Gone: `Exporting`, `ExportSteps`.
- Change: `FeatureStates`, `FeatureStatesSetup`, `KeptState`, `IFeatureStates`, `OutlineScreen`, `ScreenState`, `ScreenContext`, `Browsing`, `BranchFiles`, `BranchExport`, `ExportSheet`, `ExportSheetView`, `OutlinePage`, `ItemMenuPopover`, `Program`, `TestIds`. Helpers: `Device`, `DeviceExport`, `TutorialOnTheDevice`, `PhoneExport`, `FeaturesInSpecs`, `SpecRun`, `SpecHostProgram`.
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

The others: none of 1 to 3 and 7, except `Device`, 3.

## 3. Commands (card A)

Export is one command, opening its sheet. Known forms: .NET's `ICommand`, WinUI's `XamlUICommand` (adds label, icon, keys), VS Code (id apart from title, menu, keys). Either way the text stays in Client, in a look: command, text key, icon, test id. Export has no key.

Import opens its picker during the tap, Focus hands over the scroll position, Open link is a link: a form fitted to Export alone would miss all three.

## 4. `app.css` (card B)

The sheet uses only shared classes: no split needed.

## 5. `Fluxor.Blazor.Web` (card C)

- Needed: `FluxorComponent`, the smart marker; it redraws on a changed `IState`. Taps and the page do so too; it serves mainly M9.
- Not used: `StoreInitializer`; its code holds an `eval` (ADR-045), and `FeatureStates` starts the store.
- `FeatureStateRules` turns red on it (tried): outside `Framework.Parts` it allows only `IState`.
- Download: 17 KiB without AOT (Brotli files of `dotnet publish src/ThoughtTree.Client -c Release`, trial on `main`, 2027-01-02). With AOT: after step 4, against `main` and against the app without Fluxor; then ADR-104's number.

## 6. Specs

The 53 application and 22 screen scenarios on sheet, message and log stay word for word; helpers change inside. No test moves first.

New, with planted mistakes:

- `HearingAppEventsSpecs`: an app event changes the state; a failing rule leaves it, costs no other state the event, is reported.
- `StartingTheFrameworkSpecs`: the outline starts without any feature.
- `OpeningTheExportSheetSpecs`: the number follows an import (application and screen).
- `ClosingTheExportSheetSpecs`: after arriving on another page, saving exports nothing.
- Rules: a component without the marker fetches only its texts (old ones listed); a state given to `Keep` reaches no port or I/O.

## 7. Steps, each green

1. App events and the second `Keep`.
2. The spec host makes the store anew in each run.
3. `ChosenExport`; the screen knows the sheet by name.
4. The smart component, its rule, the package.
5. Measure; queue, `architecture.md`.

## From #100 and the queue

| Point | |
| --- | --- |
| `AppStoreInEachRun`, `SpecRun.Part`; `SmartComponent`, `AppStoreRules` (components); purity of the state; start without Export's line | this slice |
| `StartingWithoutAFeatureSpecs`, `PlantedNeighbour`, `PlantedSheet`, `FeatureNameRules` | later, with menu and sheets by name |
| `Listener…`, `HearingAChangedTreeSpecs`, order in `TreeInMemory.Keep` | later, with the first listener |
| Dispatcher in the component; second state for open sheets; listener per tap | dropped: ADR-104; two owners; not needed |

## ADRs to amend (the owner's)

ADR-104: a feature may also bring how an app event changes its state; after an error that event is not taken again; `FluxorComponent` is allowed.

## Alternative considered

Fluxor's `[ReducerMethod]` and `IDispatcher` in the component (#100): against ADR-104.

## Decisions for the owner

- **A. Form of a command:** in this slice, with Export alone; or its own slice, with a second command.
- **B. `app.css`:** joined files, CSS isolation, SCSS, or wait.
- **C. Smart marker:** `FluxorComponent` with the rule widened; or no package yet.
- **D. ADR-104:** amend, before step 1.
