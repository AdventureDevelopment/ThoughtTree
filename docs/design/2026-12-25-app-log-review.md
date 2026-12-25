# Design note: app log, after its review

- Queue entry and sources: `docs/reviews/2026-12-25-app-log.md` with the owner's decisions; builds on `docs/design/2026-12-24-app-log.md`; ADR-042, 051, 054, 085, 088. Measured on `main` 609e0d1.
- UX decisions: D-205 (revised: no Undo, form of the words), D-122, D-128, D-188, D-197, D-204 current.
- Behaviour: "Clear log" deletes for good; an import's steps pair up; a second tab no longer switches the log on; new words (review, card B).

## How it works

- **One way in**: features know only `IAppLog`: `Did(line)` for a command, `Tell(line)`, `TellNow(line)` (survives a crash), `TellCounted(line, times)`, `TellWhenDrawn()`, `Memory()`. `LogLine.Of("import.choose")` starts a line; the log adds `user` or `app`.
- **Ownership**: each feature folder has its `…Lines` class; `ImportLog`, one per import, holds the open step and ends only what began. Tree events, tree shape and messages move to `Outline`, the keyboard's lines to `PageKeyboard`. So do the screen types `ReadingAppLog` and `LogCopiedMessage`.
- **`Diagnostics` refers to no feature**: it gets its own `LogCount` and `LogSize` (L2) and a port `ILoggedScreen` (rows, tree line, sheet), implemented in `Outline`. A type rule in `TypeDependencyRules` covers Client.App and Client.
- **Words**: `LogLineRules` reads every `LogLine.Of`: a literal, `area.action`, area in `eng/log-areas.txt`, no literal twice. It fails on a public command of the classes in `eng/logged-commands.txt` without `Did`, unless listed there as quiet.
- **Cause**: `Did` first asks `IInputCause.Current()`, a direct call into the script, before any await. The script holds the facts of the press, click, key, drop or paste being handled and forgets them after the event's task; a press lasts until release, so a long press has its cause. C# decides tap, click, key or drag. Paste is an addition: its key event may be over by then. A held key joins the last action if the line is equal.
- **Second tab** (D1): only the switch writes the choice. Each write of lines answers the stored choice, so an open second tab stops with its next write.
- **Opening** (D9): part of the facts, with the moment it was taken.
- **Page** (D10): `AppLogRun`, a component without markup, starts and stops the log; the sheet's view injects `AppLogControls`; the visibility adapter tells `PageLog`. `OutlinePage` injects `IAppLog` only (14 -> 12 services).

## Types that change (lines now -> planned, limit 400)

| Type | Lines | Change |
| --- | --- | --- |
| `AppLog` | 252 -> 170 | lines, start, switch, clear |
| `ActionLog` | 103 -> 60 | command, cause, held key |
| `AppLogControls` | 139 -> 110 | start and stop |
| `PageLog` | 108 -> 85 | keyboard leaves |
| `FileImport` | 178 -> 165 | log leaves, two sheet choices arrive |
| `ImportSteps` | 100 -> 95 | `Log`, `MarkOf` leave |
| `BranchFiles` | 20 -> 45 | three sheet choices |
| `OutlineScreen` | 326 -> 315 | words; three `Show` internal (L10) |
| `OutlinePage` | 211 -> 190 | log leaves |

- Small changes: `ScreenContext`, `Browsing`, `Navigator`, `TreeInMemory`, `PreparedBranch`, `NoteFormatting`, `PageKeyboard`, `JavaScriptModule`, `ErrorLog`, `IBrowserPage`, `MoreEntryLook`, `ExportSheetView`, `ImportSheetView`, `LogStore`, `LogWord`; `HistoryEntry` gets `CaptureSheet` and `PageSheet` (D13); `LogBlock` for 100 lines, `AppRun` for a loading (D12).
- Helpers: `Device`, `PhoneAppLog`, `FakePageReports` (split), `FakeLogStore`, `SpecLog`.
- New types: `IAppLog` with `FeatureLog`; `PictureLog`; `PageClock`; `IPagePictures`, `IInputCause`, `ILoggedScreen`; `LogCount`, `LogSize`; `LogActor`; `ImportLog`; `WrittenEvents`; `AppLogRun`.

## State

- `AppLog`: phase (starting, started) × choice (off, on), with the place fixed; all combinations possible; `LogKeeping` is computed.
- Sheet: `SheetAnswer` (none, cleared, copy refused) replaces two states that must not stand together.
- `ImportLog`: the open step (none, choose, fetch, read, add).
- UI receives: nothing new on `OutlineScreen`. Existing members that change: about 70, mostly one word per command.

## Specs

New classes:

| Class | Command or display |
| --- | --- |
| `ClearingTheLogSpecs`, `ClearingTheLogScreenSpecs` | Clear log |
| `CopyingTheLogSpecs`, `CopyingTheLogScreenSpecs` | Copy |
| `ClosingTheAppLogSpecs` | closing the sheet |
| `OpeningTheAppLogScreenSpecs` | opening the sheet |
| `KeepingTheLogScreenSpecs` | reloading the page |
| `LoggingInputScreenSpecs` | display: taps, keys, drops, scrolls, edits |
| `LoggingTheOpeningScreenSpecs` | display: the opening |
| `NamingPartsAndBrowsersSpecs`, `NamingCausesSpecs` | display: words for parts, browsers, causes |
| `LoggingTheTreeSpecs` (Outline), `LoggingAnExportSpecs` (Export) | display: events and shape; export lines |

- Moved: `LoggingAnImportSpecs` to `Import`. Guards: Client.App.Specs and Client.Specs of every changed folder; `AppLogPrivacyProperties`.
- `verify` lines covering the new files: builds of ADR-027, 034, 039; filters of ADR-027, 039, 041, 042, 051, 053, 054, 064, 088, 089; greps of ADR-020, 033, 063, 064, 065, 071.

## Warning signs (measured, before -> after)

- 1: `OutlineScreen` 326 -> 315 of 400 (threshold 320). 2: none (`AppLog` 4 -> 3).
- 3: `OutlineScreen` 77 -> 74, `ScreenState` 64, `Browsing` 28, `TestIds` 67, `Device` (four parts over 25) stay; `LogKeys` 32 -> about 15, since keys of one feature move there.
- 5: `AppLog` (time, lines) -> none. 6: `AppLog`, `IPageReports` -> none. 4, 8: none.
- 7: `OutlineScreen`, `TreeInMemory`, `OutlinePage`, `Browsing` 4 -> 5; `FileImport`, `ImportSteps`, `ScreenContext`, `PreparedBranch`, `OutlineNode` 3 -> 4.
- 9: `ImportSteps` 5 of 14 -> 3 of 12. `FeatureLog` only passes on, by design.
- 10: fires.
- Alternative considered: areas as an enum in `Diagnostics`, not chosen because the log's folder would name every feature.

## Decisions for the owner

**Card S, how the log keeps two facts** (D6): how many lines were dropped, and how the last run ended. Both are read back out of the text.
- (a) As values beside the text; stored format 2. Consequence: renamed words never change the answers. Risk: logs kept so far are cleared once, at the first start.
- (b) From the text, by one class that writes and reads those lines; format 1 stays. Consequence: kept logs survive, with old and new words in one text. Risk: a later change of these lines must consider stored ones; the first start after the update may call the previous run "not closed".
