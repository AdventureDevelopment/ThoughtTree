# Export with Fluxor: the plan

TL;DR: Export becomes the first feature built as the owner's [draft](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/docs-2026-12-25b/docs/reviews/2026-12-26-client-architecture-draft.md) describes, in eight steps, with Fluxor from the first. The owner replaced the draft's new core beside the app by rebuilding inside it, starting with Export (2026-12-28). One visible difference (step 6), one open question (step 8). Line by line: [draft check](2026-12-28-export-with-fluxor-draft-check.md).

## 1. One export: command → events → states → display → components

**Open.** The menu asks the commands and hands `OpenExport` the item it is about. The command (one item, always available) reads the tree: the last format, whether this device has exported before. Its event `ExportOpened` also fills the form "a sheet is wanted, called export".

- **Chosen export** (Export's state) keeps what the user chooses: item, format, how far the warning is confirmed.
- **Overlays** puts "export" on top; **History** notices it for Back.
- **Message** goes away: the event is the user's own action.
- **Display** works out title, number and "as last time" from tree and chosen export.
- **Components:** Overlays' smart component fills the page's place "over the page" with the dumb dialog frame, which takes the keyboard and reports ✕ and Escape. The frame offers a place; Export's one smart component, `ExportSheetView`, fills it.

**Choose.** `ChooseFormat`, `ConfirmWarning`, `ExplainWarning` put out `FormatChosen`, `WarningConfirmed`, `WarningExplained`.

**Save.** `SaveExport` is refused while the warning is not confirmed (its button is grey): no event. Otherwise it works out the file and puts out `ExportConfirmed`, which also fills "done with the sheet called export": Overlays closes it, the chosen export is forgotten.

- Export's **listener** hands the file to the browser: the side effect. Its outcome is an event, `FileSaved` or `FileNotSaved`.
- On `FileSaved` it starts the command `RecordExport`: first the tree event `ItemExported`, then the app event `Exported` with number and file name.
- `Exported` and `FileNotSaved` fill the general form "work ended, called ___". **Message** takes it; the wording is display, from words Export registered.

**Close.** ✕, Escape and a tap beside the sheet are Overlays' command. Back is History's: "back, for the top one"; Overlays hears it and closes. The chosen export is forgotten, the keyboard returns to the item.

A listener is enough. The file travels in the events: two saves cannot mix.

## 2. Where it meets today's code

| What | Owner | From step |
| --- | --- | --- |
| Export sheet open | Overlays | 6 |
| Menus, other sheets, Focus, selected item | `ScreenState`, each until rebuilt | – |
| What Back does | History while an overlay is open, otherwise the screen, until rebuilt | 6 |
| Message, all kinds | Message | 3 |
| Tree | `TreeInMemory`, our tree store | – |

**The screen asks and keeps no copy.** Its state `Exporting` goes. While an overlay is open, whoever reads `ScreenContext.State` gets `Covered`: worked out on reading, never stored. It answers as `Exporting` did: the keyboard is in the sheet, an import waits. `End`, which old commands call first, asks Overlays to close the sheet.

**Back** arrives through `OutlinePage.OnLocationChanged` → `OutlineScreen.Arrive` → `CloseSheet`. There `Covered` answers with the command Back. Nothing old opens over an overlay, so the two never compete.

**Who tells whom.** A listener tells the screen that an overlay closed: a waiting import may come in, the page draws again. The screen tells the app store user actions and messages.

**Read in the code, to be kept:**

- The menu gives the command first and closes second. Otherwise `ScreenContext.Enter` lets a waiting import in under the export sheet.
- When `End` closes the sheet, the listener stays quiet, or the waiting import is lost.
- Fluxor 6.11.0 handles a dispatch at once and queues what comes meanwhile, so the log knows the tap and `Arrive` sees the sheet closed.
- Fluxor reports each changed state on its own, so smart components draw after the event.
- A listener's error is lost unless somebody subscribes: Fluxor's `StoreInitializer`, in the specs `Device`.
- Fluxor searches the whole assembly. Each feature names its parts, so one taken off hears nothing.

## 3. How the old log hears Export

The log is a listener that knows only the general events and the form of a command, which carries a name such as `export.open`. It hands the name to today's `FeatureLog`, which adds cause and part.

- A refused `SaveExport` is logged as today, because the log hears the command.
- Until the old log goes, `item.export` comes from the tree store's old line and `page.arrive` from the screen.

## 4. The steps

Each has its design note; specs first, scenarios unchanged, all rules running. Steps 1 to 5 change the core, before Export is on the list. The owner sees nothing new, except in step 6. The browser meets Overlays and Back only there, so a spike of it follows step 1.

**1. The app store beside the screen.**
- Adds: Fluxor, the list `Features.cs`, places, Overlays, History, the log's listener, `Covered`; the draft's architecture tests with planted breaches and the list of known breaches.
- Changes: package files, `Program`, `Root`, `OutlinePage` (places), `ScreenContext`; `LogLineRules` also checks command names.
- Fails if Back, keyboard, log line or a waiting import go wrong with a sheet only the specs bring.

**2. The menu asks the commands.**
- Adds: the form of a command; the spot that says which items it is about.
- Changes: `ItemMenu` and its views show offered commands in the list's order, where Export stands today; `TestIds` collects the features' ids. `TreeInMemory` leaves `OutlineScreen` for the small core, with `ItemCount` and `TitleText`; the app store hears its events, with the tree and whose action it was.
- Fails if the menu must know who offers.

**3. The message.**
- Adds: Message, for all six kinds; words by name.
- Changes: `ScreenContext`, `ScreenMessage`, `MessageArea`.
- Fails if a message misses the user's next action.

**4. Reading and writing Markdown files is a skill.** `Export/Formats` moves out unchanged, because Import, Focus and the tutorial use it; 67 files name it. Fails if it needs Export.

**5. The check blocks.** One script for the branch check and the two hooks (before an edit, before "done"), with a planted breach. Proposal for the draft's open point: whoever touches a listed feature's folder changes no other existing file except the list; whoever touches none changes the core and says why. Old files that still name Export stand in a list that only gets shorter; they may only lose lines.

**6. Export's sheet.**
- Adds: Export's line in the list, state, commands, events, display. New spec, red first: **the number in the title follows when an import ends in the same branch.** The one visible difference; today the old number stays.
- Takes out: `Exporting`; Export's members in `OutlineScreen`, `ScreenState`, `Browsing`; its menu entry; its lines in `OutlinePage`. `BranchFiles` saves until step 7.
- Fails if closing loses the keyboard.

**7. Saving.**
- Adds: `SaveExport`, the listener, `RecordExport`.
- Takes out: `BranchFiles`, `ExportSteps`, `ExportLines`, Export's members of `TreeInMemory`.
- Fails if a log line changes place, cause or part.

**8. Export is complete.** Its texts, icon and test ids move into its folder. A test starts the app without Export. Fails if deleting folder and line breaks the build, or any spec but the 13 below.

**Open for the owner, step 8 only.** Without Export, 13 scenarios of other features fail. In 12 it is one among several (9 item menu, 2 waiting import, 1 Back in the log); one is about exporting the tutorial. Each group may get its own answer.

- (a) They move unchanged to Export's specs. The rest passes; the menu's order and movement are secured only while Export exists; the move shows as changed files.
- (b) They stay. Nothing changes; the rest passes except these 13.
- (c) They get texts without Export. The rest passes; accepted specs change.

**Stays outside Export's folder:** `ItemExported` with its format, its place in Domain's projection and its log line: stored events must stay readable without the feature; the browser adapter and its script: interop lives only in `Adapters`; the area `export` in `eng/log-areas.txt`. Client.App's specs cannot see `Features.cs`, so `Device` names Export too.

## 5. What Import uses unchanged

The list, the form of a command, menu, places, dialog frame, Overlays, History, Message, the log's listener, the tree store's events, the skill, the check. It adds an arriving sheet and a saga. First the owner and an independent reader look at Export; the owner decides.

## 6. What nobody has tried yet

- Fluxor in this app, published, under its security policy. With AOT, `main` does not start (queue).
- `Covered`; the keyboard after Back, when sheet and page draw separately.
- Export's component giving the frame its title, through Blazor's sections.
- A phone, a screen reader.

Measured from step 1: download; tap to picture, from the app log; per step time, questions, red checks, files changed outside the folder.
