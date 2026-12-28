# Export with Fluxor: the plan

TL;DR: Export becomes the first feature built as the owner's [draft](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/docs-2026-12-25b/docs/reviews/2026-12-26-client-architecture-draft.md) describes, inside the running app, in seven steps, with Fluxor from the first. One visible difference (step 3), one open question (step 7). Line by line: [draft check](2026-12-28-export-with-fluxor-draft-check.md).

## 1. One export: command → events → states → display → components

**Open.** The menu asks the commands and hands `OpenExport` the item it is about. The command (one item, always available) reads the tree: the last format, whether this device has exported before. Its event `ExportOpened` also fills the form "a sheet is wanted, called export".

- **Running export** (Export's state) keeps the item, the preselected format and the stage of the warning.
- **Overlays** puts "export" on top; **History** notices it for Back.
- **Message** goes away: the event is the user's own action.
- **Display** works out title, number of thoughts and "as last time" from tree and running export.
- **Components:** Overlays fills the page's place "over the page" with the dialog frame (✕, Escape, keyboard). The frame offers a place; Export's one smart component, `ExportSheetView`, fills it. Below it all is dumb.

**Choose, tick, explain.** `ChooseFormat`, `TickWarning`, `ExplainWarning` put out `FormatChosen`, `WarningTicked`, `WarningExplained`.

**Save.** `SaveExport` is refused while the warning is not ticked: no event. Otherwise it works out the file and puts out `ExportConfirmed`, which also fills "sheet closed, called export": Overlays takes it away, the running export ends.

- Export's **listener** hands the file to the browser: the side effect. Its outcome is an event, `FileSaved` or `FileNotSaved`.
- On `FileSaved` it starts the command `RecordExport`: first the tree event `ItemExported`, then the app event `Exported` with number and file name.
- `Exported` and `FileNotSaved` fill the general form "work finished, called ___". **Message** takes it; its wording is display, from words Export registered. Its component fills the page's place for messages.

**Close.** ✕, Escape and a tap beside the sheet are Overlays' command; its event is "sheet closed" too. Back is History's command: "back, for export"; Overlays hears it and closes.

A listener is enough, no saga. The file travels in the events, so two saves cannot mix.

## 2. Where it meets today's code

| What | Owner | From step |
| --- | --- | --- |
| Export sheet open | Overlays | 3 |
| Menus, other sheets, Focus, selected item | `ScreenState`, as today | – |
| What Back does | History while an overlay is open, otherwise the screen | 3 |
| Message, all kinds | Message | 4 |
| Tree | `TreeInMemory`, our tree store | – |

**The screen asks and keeps no copy.** Its state `Exporting` goes. While an overlay is open, whoever reads `ScreenContext.State` gets `Covered`: worked out on reading, never stored. It answers as `Exporting` did: the keyboard is in the sheet, an arrived import waits. `End`, which old commands call first, asks Overlays to close the sheet. `OutlineScreen`'s other commands stay.

**Back** arrives through `OutlinePage.OnLocationChanged` → `OutlineScreen.Arrive` → `CloseSheet`. There `Covered` answers with the command Back. The browser's entry stays. Nothing old opens over an overlay, so the two never compete.

**Who tells whom.** A listener tells the screen that an overlay closed: a waiting import may come in, the page draws again. The screen tells the app store the user's actions and, until rebuilt, its messages.

**Read in the code, to be kept:**

- The menu gives the command first and closes second. Otherwise `ScreenContext.Enter` lets a waiting import in under the export sheet.
- When `End` closes the sheet, the listener stays quiet, or the waiting import is lost.
- Fluxor 6.11.0 handles a dispatch at once and queues what comes meanwhile, so the log knows the tap and `Arrive` sees the sheet closed.
- Fluxor reports each changed state on its own, so a sheet could draw with its export gone. Smart components draw after the event, as in the spikes.
- A listener's error is lost unless somebody subscribes: in the app Fluxor's `StoreInitializer`, in the specs `Device`.
- Fluxor searches the whole assembly. Each feature names its parts, so one taken off hears nothing.

## 3. How the old log hears Export

The form of a command carries a name, such as `export.open`. The log is a listener that knows only this form and the general events. It hands the name to today's `FeatureLog`, which adds cause and part.

- A refused `SaveExport` is logged as today, because the log hears the command.
- `item.export` still comes from the tree store, `show-message` from "work finished": same order.
- Back has no line of its own; `page.arrive` stays the screen's.

## 4. The steps

Each has its design note, specs first, all scenarios unchanged, all rules running. Steps 1, 2, 4 and 6 come without the feature. In the preview the owner sees nothing new, except in step 3. Better merge 1 and 2 only when 3 is green: only 3 shows them in the browser.

**1. The app store beside the screen.**
- Adds: Fluxor, the list `Features.cs`, places, Overlays, History, the log's listener, `Covered`; the draft's architecture tests with planted breaches and the list of known breaches.
- Changes: package files, `Program`, `Root`, `OutlinePage` (offers places), `ScreenContext`; `LogLineRules` also checks command names.
- Fails if Back, keyboard, log line or a waiting import go wrong with a sheet only the specs bring.

**2. The menu asks the commands.**
- Adds: the form of a command (name, number of items, availability); the spot that says which items it is about.
- Changes: `ItemMenu` and its views take offered commands between Open link and Import. `TreeInMemory` leaves `OutlineScreen` for the small core, with `ItemCount` and `TitleText`, and hands its events with the tree to the app store.
- Fails if the menu must know who offers.

**3. Export's sheet.**
- Adds: Export's line in the list, state, commands, events, display. New spec, red first: **the number in the title follows when an import ends in the same branch.** The one visible difference; today the old number stays.
- Takes out: `Exporting`; Export's members in `OutlineScreen`, `ScreenState`, `Browsing`; its menu entry; its lines in `OutlinePage`. `BranchFiles` saves until step 5.
- Owner sees: the sheet as before.
- Fails if closing loses the keyboard.

**4. The message.**
- Adds: Message for all six kinds, each with words by name.
- Changes: `ScreenContext`, `ScreenMessage`, `MessageArea`, which stop naming Export.
- Fails if a message misses the next action in the old part.

**5. Saving.**
- Adds: `SaveExport`, the listener, `RecordExport`.
- Takes out: `BranchFiles`, `ExportSteps`, `ExportLines`, Export's members of `TreeInMemory`.
- Fails if a log line changes place, cause or part.

**6. Reading and writing files is a skill.** `Export/Formats` moves out unchanged, because Import, Focus and the tutorial use it; 67 files name it. Fails if it needs Export.

**7. Export is complete, and the check blocks.**
- Export's texts, icon and test ids move into its folder. A test starts the app without Export.
- The blocking check and the two hooks (before an edit, before "done") share one script, with a planted breach. Proposal for the draft's open point: whoever touches a listed feature's folder changes no other existing file under `src/`; whoever touches none changes the core and says why.
- Fails if deleting folder and line breaks the build.

**Open for the owner, step 7 only.** Without Export, 13 scenarios of other features fail. In 12 it is one among several (9 item menu, 2 waiting import, 1 Back in the log); one is about exporting (the tutorial's text). The groups may get different answers.

- (a) They move word for word to Export's specs. The rest passes; the menu's order and movement are secured only while Export exists; the move shows as changed files.
- (b) They stay. Nothing changes; the rest passes except these 13.
- (c) They get texts without Export. The rest passes; accepted specs change.

**Stays outside Export's folder:** `ItemExported` with its format, its place in Domain's projection and its log line: stored events must stay readable without the feature; the browser adapter and its script: interop lives only in `Adapters`; the area `export` in `eng/log-areas.txt`. Client.App's specs cannot see `Features.cs`, so `Device` names Export too.

## 5. What Import uses unchanged

The list, the form of a command, menu, places, dialog frame, Overlays, History, Message, the log's listener, the tree store's events, the skill, the check. It adds a sheet that arrives by itself, and a saga.

## 6. What nobody has tried yet

- Fluxor in this app, published, under its security policy. By its code it needs no script. With AOT, `main` does not start (queue).
- `Covered`; the keyboard when sheet and page draw separately after Back.
- Export's component giving the frame its title, through Blazor's sections.
- A phone; a screen reader.

Measured from step 1: download; tap to picture, from the app log; per step time, red checks, files changed outside the folder.
