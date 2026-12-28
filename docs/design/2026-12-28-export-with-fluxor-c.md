# Design note: Export with Fluxor, piece C (saving and the log)

- Sources: [plan](../reviews/2026-12-28-export-with-fluxor-plan.md), steps 2 and 12; [A/B note](2026-12-28-export-with-fluxor-a-b.md); ADR-019, 041, 051, 053, 078. Measured on 06ec458.
- UX decisions, current: D-80, 128, 131, 180, 203 to 205, 207 to 209. D-206 has no row here or on `main`, only on `claude/docs-2026-12-25b`.
- Behaviour, stored events, formats, texts: as today.

## One save

| Event or command, one after the other | Who hears it | What happens |
| --- | --- | --- |
| `SaveExport`, the button's command | `UserCommandLog` | line `export.save`, also when refused |
| | `ConfirmingAnExport` | if confirmed: works out the file, puts out `ExportConfirmed` |
| `ExportConfirmed` | slices | sheet closes, choice forgotten, old message goes |
| | `UncoveringTheScreen` | a waiting import comes in |
| | `SavingAFile` | saves, waits, puts out `FileSaved` or `FileNotSaved` |
| `FileSaved` | `KeepingARecord` | gives the command `RecordExport` |
| `RecordExport`, not the user's | `RecordingAnExport` | writes `ItemExported` (line `item.export`), puts out `Exported` |
| `Exported`, `FileNotSaved` | message slice | the message shows |
| | `MessageLog` | line `show-message` |

- **Refused:** the command's line only; sheet and message stay.
- **Fails:** no `ItemExported`, "Couldn't save the file"; a first export shows the full warning again.
- **Throws:** no record, no message; the error reaches Blazor.
- **A second `SaveExport` meanwhile:** the choice is forgotten, so it is refused.
- **Another export meanwhile:** each event carries its own file, item and export point, so two saves cannot mix and may end in any order.

## No file without a confirmed warning (ADR-019, ADR-041)

| Way round | Closed by |
| --- | --- |
| A component sends `SaveExport` too early | `ConfirmingAnExport` asks the state, not the button |
| It makes a link of the chain | internal types |
| It keeps an `ExportConfirmed` it heard and sends it again: a second file without a new yes | components hear events only through `SmartComponent`, which hands none on. `AppStoreRules` forbids `SubscribeToAction`, `IActionSubscriber` and `IDispatcher.ActionDispatched` elsewhere in Client |
| It hands `IReadableFiles` a file of its own, or changes one by `with` | open today. `ReadableFile`: internal constructor, get-only properties |
| It puts back an earlier state | `AppStoreRules`: no `IStore`, no `IFeature` |

Inside Client.App: `ExportConfirmed` has a private constructor; its one way in takes the chosen export and gives nothing before the tick. `FileSaved` takes an `ExportConfirmed`, `RecordExport` a `FileSaved`; `ExportChoice.Warning` gets `private init`. New `MakerRules` reads the compiled code: a type in `eng/only-makers.txt` is constructed only by its maker (`ReadableFile`, `ExportChoice`, `WarningConfirmed`, `FileSaved`, `RecordExport`). Both rules bring planted breaches.

Still possible: a component sends `ConfirmWarning` though nobody ticked; code inside Client.App calls `Tick()`.

The answer behind `ExportSheet.MayExport` moves to `ExportWarning`: sheet and command ask it.

## New types, one responsibility each

- Export: the commands, events and handlers above. `ExportConfirmed` replaces `PreparedExport` and `ExportSheetDone`; it prints counts only.
- `General/IWorkEnded`: the form "work ended", with its message. `WorkEnded` fills it for old code. Registered words are E.
- `General/WaitingListener<T>`: catches errors after a wait too. `Listener<T>` derives from it; `CommandRules` looks for this base.
- `Outline/MessageLog`, registered by `MessageLogPart` in `AppStoreSetup`: beside `MessageLines`, which name every feature's message until E; in `Parts/Logging` a new breach.

## Types that change

| Type | Change | Lines now → planned |
| --- | --- | --- |
| `OutlineScreen` | `Show(ScreenMessage)` goes; `Log` becomes private | 335 → 333 |
| `ScreenContext` | writes no message line | 107 → 106 |
| `ShownMessageSlice` | hears `IWorkEnded` | 12 |
| `BranchExport` | works out the file; `Prepare`, `Finish`, `Record` go | shorter |
| `ExportParts` | registers the handlers, not `BranchFiles` | shorter |
| `ExportSheetView` | gives `SaveExport`; loses `BranchFiles` | 54 → 53 |

Goes: `BranchFiles` (also in `eng/logged-commands.txt`; `CommandRules` and `LogLineRules` guard `SaveExport`), `ExportLines`, `PreparedExport`, `ExportSheetDone`.

**`OutlineScreen` stays large.** Planned were 310; the bridges cost more. C removes two lines, no public member. Only D (`StartExport`, item menu) can bring it below 320, where sign 1 ends.

## `eng/known-breaches.txt`

All six new pairs stay:

| Pair | Until |
| --- | --- |
| Outline → Parts.History, Parts.Sheets, Parts.Logging | the old sheets are rebuilt |
| Outline → Parts.Message, Parts.Message → Outline | E |
| Parts.Logging → Diagnostics | the old log goes |

Export → Diagnostics, older, goes: 34 → 33.

## What stays

- **D:** `StartExport`; the four export members of `TreeInMemory`. These wait for step 7, so the store is opened once; the A/B note gave them to C. The store still writes `item.export`.
- **E:** `ScreenMessage` with its visitor, `ExportMessage`, `NotSavedMessage`, `MessageLines`, `WorkEnded`.

## How the specs see the end

`Device.ExportAsync` gives `SaveExport` without a synchronisation context, through `InPlace.Run` (was `OneAfterTheOther`), and hands out the task of the save this call started; if it started none, a finished one. `FinishTheHeldSave` does the same: the listener goes on in place, so when the call returns, record, message and lines are there. No delay, no polling. The same call throws an error after the wait.

`FakeReadableFiles`: each save takes its own hold. `TutorialOnTheDevice` gives the command.

## Scenarios

Existing ones unchanged. New, written first:

- `ConfirmingTheWarningSpecs`: ticked and unticked again, nothing is saved.
- `LoggingAnExportSpecs`: a refused save leaves its own line and nothing else.
- `ExportingSpecs`: two saves end in the other order; each keeps its file, message and format.
- `PrintingAnExportSpecs`: no event of a save prints a title.
- `ShowingAListenersErrorSpecs`: an error after a wait shows (red first).

## Warning signs, now → planned

`OutlineScreen` 1, 3 (74 public), 7, unchanged. `ScreenContext`, `TreeInMemory` 7, unchanged. 9: `KeepingARecord` only passes on; the draft wants commands to write.

## Alternative

A saga keeps its step as state; nothing here needs it. Fluxor's `[EffectMethod]` reports errors late, on another thread.

Decisions for the owner: none.
