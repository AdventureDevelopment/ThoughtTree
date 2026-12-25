# Design note: app log, after its review

- Queue entry and sources: `docs/reviews/2026-12-25-app-log.md` with the owner's decisions; builds on `docs/design/2026-12-24-app-log.md`; ADR-042, 051, 054, 085, 088. Measured on `main` 609e0d1.
- UX decisions: D-205 (revised: no Undo, form of the words), D-122, D-128, D-188, D-197, D-204 current.
- Behaviour: "Clear log" deletes for good; an import's steps pair up; a second tab no longer switches the log on; new words (review).

## How it works

- **One way in**: features know only the class `FeatureLog`: `Did(line)` for a command, `Tell(line)`, `TellNow(line)` (survives a crash), `TellCounted(line, times)`, `TellWhenDrawn()`, `Memory()`, `Sheet()`. `LogLine.Of("import.choose")` starts a line; the log adds `user` or `app`.
- **Ownership**: each feature folder has its `…Lines` class. Tree events, tree shape, messages, `ReadingAppLog` and `LogCopiedMessage` move to `Outline`, the keyboard's lines to `PageKeyboard`. Each `ImportRun` has one `ImportLog`; it ends the open step, also when the run is cancelled and the picker never answers.
- **`Diagnostics` refers to no feature**: it has its own `LogCount` and `LogSize` and a port `ILoggedScreen`, implemented by `LogOnScreen` in `Outline`; `AppLogControls` hands it to `PictureLog` at the start. A rule allows only its own namespace, the project roots and `Layout`, in types and in source text.
- **Words**: `LogLineRules`: `LogLine.Of` takes a literal `area.action`, area in `eng/log-areas.txt`; no literal twice, no line used by two commands; a public command of the classes in `eng/logged-commands.txt` reaches `Did` or is listed there as quiet.
- **Cause**: before any await, `Did` asks `IInputCause.Current()`, which returns plain values. The script holds the facts of the press, key, drop or paste being handled. A press lasts through its click; `pointercancel`, leaving the page or the next input ends it. The note's focus takes the cause of its `focusin`. Keys are heard on `window`, clicks on `document`. C# decides tap, click, key or drag. A held key joins the last action if command, kind and part are equal. ADR-042 gets the sentence of card C.
- **Off**: the script listens only while the log is on or its sheet is open, so the tap on the switch has its cause.
- **Second tab**: only the switch writes the choice. Each write of lines is stored and answers the choice; "off" makes `AppLog` tell `AppLogControls`, which stops script and timer and refreshes the sheet. Ignored where the log is always on, or for a write older than this tab's last switch. "Clear log" empties the store; a second tab then writes its current block again.
- **Opening**: part of the facts, with the moment it was taken.
- **Page**: `AppLogRun`, a component without markup, starts and stops the log; the sheet's view injects `AppLogControls`; the visibility adapter tells `PageLog`. `OutlinePage` injects nothing of the log (14 -> 11 services).
- **Cost** of a tap: `docs/spikes/2026-12-25-app-log-cost.md`, table 6.

## Types that change (lines on `main` -> built, limit 400)

| Type | Lines | Change |
| --- | --- | --- |
| `AppLog` | 252 -> 215 | lines, start, switch, clear |
| `ActionLog` | 103 -> 41 | command, cause, held key |
| `AppLogControls` | 139 -> 142 | start, stop, the open sheet |
| `PageLog` | 108 -> 60 | keyboard leaves |
| `FileImport` | 178 -> 170 | log leaves, two sheet choices arrive |
| `ImportSteps` | 100 -> 109 | changes of the sheet arrive |
| `BranchFiles` | 20 -> 35 | three sheet choices |
| `OutlineScreen` | 326 -> 325 | words; three `Show` internal (L10) |
| `OutlinePage` | 211 -> 184 | log leaves |

- Small changes: `ScreenContext`, `ScreenState`, `Browsing`, `Navigator`, `TreeInMemory`, `PreparedBranch`, `OutlineNode`, `ShownNodes`, `ImportRun`, `NoteFormatting`, `PageKeyboard`, `JavaScriptModule`, `ErrorLog`, `IBrowserPage`, `MoreEntryLook`, `ExportSheetView`, `ImportSheetView`, `LogStore`, `LogWord`; `HistoryEntry` gets `CaptureSheet` and `PageSheet`. Glossary: `menu`, `page`, `LogBlock` (100 lines), `AppRun` (a loading).
- Helpers: `Device`, `PhoneAppLog`, `FakePageReports` (split), `FakeLogStore`, `SpecLog`.
- New types: `FeatureLog`, `PictureLog`, `PageClock`, `IPagePictures`, `IInputCause`, `ILoggedScreen`, `LogOnScreen`, `LogCount`, `LogSize`, `LogActor`, `LogChoice`, `SheetAnswer`, `ImportLog`, `WrittenEvents`, `AppLogRun`.

## State

- `AppLog`: the choice (off, on), empty until the store is read; `LogKeeping` is computed from it and the fixed place.
- Sheet: `SheetAnswer` (none, cleared, copy refused) replaces two states that must not stand together.
- `ImportLog`: the open step, or none.
- UI receives: nothing new on `OutlineScreen`. Existing members that change: about 70.

## Specs

New classes:

| Class | Command or display |
| --- | --- |
| `ClearingTheLogSpecs`, `ClearingTheLogScreenSpecs` | Clear log |
| `CopyingTheLogSpecs`, `CopyingTheLogScreenSpecs` | Copy |
| `ClosingTheAppLogSpecs` | closing the sheet |
| `OpeningTheAppLogSpecs`, `OpeningTheAppLogScreenSpecs` | opening the sheet |
| `KeepingTheLogScreenSpecs` | reloading the page |
| `LoggingInputScreenSpecs` | display: taps, keys, drops, scrolls, edits |
| `LoggingTheOpeningScreenSpecs` | display: the opening |
| `NamingPartsAndBrowsersSpecs`, `NamingCausesSpecs` | display: words for parts, browsers, causes |
| `LoggingTheTreeSpecs`, `LoggingTheKeyboardSpecs` (Outline), `LoggingAnExportSpecs` (Export) | display: events, keyboard, export |

- Two tabs: `SwitchingTheLogSpecs`, `ClearingTheLogSpecs`; three import ways: `LoggingAnImportSpecs`, moved to `Import`; causes: `LoggingInputScreenSpecs`. Guards: Client.App.Specs and Client.Specs of every changed folder; `AppLogPrivacyProperties`.
- `verify` lines covering the new files: builds of ADR-027, 034, 039; filters of ADR-027, 039, 041, 042, 051, 053, 054, 064, 088, 089; greps of ADR-020, 033, 063, 064, 065, 071.

## Warning signs (measured, before -> built)

- 1: `OutlineScreen` 326 -> 325 of 400, still over 320. 2: none (`AppLog` 4 -> 3).
- 3: `OutlineScreen` 77 -> 75, `ScreenState` 64, `Browsing` 28, `TestIds` 67, `Device` (four parts over 25) stay; `LogKeys` 32 -> 26.
- 5: `AppLog` (time, lines) -> none. 6: `AppLog`, `IPageReports` -> none. 4, 8: none.
- 7: `OutlineScreen`, `TreeInMemory`, `OutlinePage`, `Browsing` 4 -> 5; `FileImport`, `ImportSteps`, `ScreenContext`, `PreparedBranch`, `OutlineNode` 3 -> 4.
- 9: `ImportSteps` 5 of 14 -> 5 of 15. `FeatureLog` only passes on: it is the one way in.
- Alternative considered: areas as an enum in `Diagnostics`, not chosen because the log's folder would name every feature.

## Decisions for the owner

None open. D6 is not done (2026-12-25): the stored format stays.
