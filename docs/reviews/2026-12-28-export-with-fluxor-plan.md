# Export with Fluxor: the plan

TL;DR: Export becomes the first feature built as the owner's [draft](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/docs-2026-12-25b/docs/reviews/2026-12-26-client-architecture-draft.md) describes: a spike first, then fourteen small steps, with Fluxor from the first. The owner replaced the draft's new core beside the app by rebuilding inside it, starting with Export (2026-12-28). One visible difference (step 12), one open question (step 14). Line by line: [draft check](2026-12-28-export-with-fluxor-draft-check.md).

## 1. One export: command → events → states → display → components

**Open.** The menu asks the commands and hands `OpenExport` the item it is about. The command (one item, always available) reads from the tree the last format and whether this device has exported before. Its event `ExportOpened` also fills the form "a sheet is wanted, called export".

- **Chosen export** (Export's state) keeps what the user chooses: item, format, how far the warning is confirmed.
- **Overlays** puts "export" on top; **History** notices it for Back.
- **Message** goes away: the event is the user's own action.
- **Display** works out title, number and "as last time" from the tree and the chosen export.
- **Components:** Overlays' smart component fills the page's place "over the page" with the dumb dialog frame, which takes the keyboard and reports ✕ and Escape. The frame offers a place; Export's one smart component, `ExportSheetView`, fills it.

**Choose.** `ChooseFormat`, `ConfirmWarning`, `ExplainWarning` put out `FormatChosen`, `WarningConfirmed`, `WarningExplained`.

**Save.** `SaveExport` is refused while the warning is not confirmed (its button is grey): no event. Otherwise it works out the file and puts out `ExportConfirmed`, which also fills "done with the sheet called export": Overlays closes it, the chosen export is forgotten.

- Export's **listener** hands the file to the browser: the side effect. Its outcome is an event, `FileSaved` or `FileNotSaved`.
- On `FileSaved` it starts the command `RecordExport`: first the tree event `ItemExported`, then the app event `Exported` with number and file name.
- `Exported` and `FileNotSaved` fill the general form "work ended, called ___". **Message** takes it; the wording is display, from words Export registered.

**Close.** ✕, Escape and a tap beside the sheet are Overlays' command. Back is History's: "back, for the top one"; Overlays hears it and closes. The chosen export is forgotten, the keyboard returns to the item.

A listener is enough. The file travels in the events: two saves cannot mix.

**Nobody gets around the warning** (ADR-019, ADR-041). The listener saves only on `ExportConfirmed`. That event has a private constructor; its one way in takes the chosen export and gives nothing while the warning is not confirmed. Event and state are internal to Client.App, so no component in Client can create or name either. The compiler enforces both. `ExportSheetView` needs neither: it reads the public, read-only `ExportDisplay` and draws again after every event, which it hears by the general form of an event. Fluxor's `IStore` and `IFeature` could put back an earlier state, so no component may inject them, a smart one included (architecture rule, from step 1).

**The file's content stays out of the log** (D-205 (4), ADR-051): the log's listener reads only names from forms, and `FeatureLog` takes only lines of fixed words. `LogWordRules` and `AppLogPrivacyProperties`, which runs an export, guard that.

## 2. Where it meets today's code

| What | Owner | From step |
| --- | --- | --- |
| Export sheet open | Overlays | 12 |
| Menus, other sheets, Focus, selected item | `ScreenState`, each until rebuilt | – |
| What Back does | History while an overlay is open, otherwise the screen, until rebuilt | 12 |
| Message, all kinds | Message | 2 |
| Tree | `TreeInMemory`, our tree store | – |

**`Covered`: the old screen asks and keeps no copy.** While Export's sheet is open, the old screen must behave as if a sheet of its own were open: leave the keyboard there, let an import wait. `Covered` is that answer, worked out from Overlays, never stored. It disappears when Overlays own every menu and sheet.

**`End`: finish what is open.** Old commands call it before their own work, to save a title or close a sheet, now also one of Overlays. It disappears with the last old command.

**Back** arrives through `OutlinePage.OnLocationChanged` → `OutlineScreen.Arrive` → `CloseSheet`. There `Covered` answers with the command Back. Nothing old opens over an overlay, so the two never compete.

**Two sources.** The sheet reads one app state, the chosen export, so line 301 of the draft holds, and the tree, which a feature may read directly (line 188). Whether the tree counts as a second state is open (line 361); I rely on "allowed after the event". Were one new and the other old, the sheet would show an old number until the next event. That cannot last: drawing follows the event, after every state has taken it.

**Who tells whom.** A listener tells the screen that an overlay closed: a waiting import may come in, the page draws again.

**Read in the code, to be kept:**

- The menu gives the command first and closes second. Otherwise `ScreenContext.Enter` lets a waiting import in under the export sheet.
- When `End` closes the sheet, the listener stays quiet, or the waiting import is lost.
- Fluxor 6.11.0 handles a dispatch at once and queues what comes meanwhile: the log knows the tap, `Arrive` sees the sheet closed.
- A listener's error is lost unless somebody subscribes: Fluxor's `StoreInitializer`, in the specs `Device`.
- Fluxor searches the whole assembly. Each feature names its parts, so one taken off hears nothing.

## 3. How the old log hears Export

The log is a listener that knows only the general events and the form of a command, which carries a name such as `export.open`. It hands the name to today's `FeatureLog`, which adds cause and part. So a refused `SaveExport` is logged as today. Until the old log goes, `item.export` still comes from the tree store, `page.arrive` from the screen.

## 4. The spike and the steps

**First a spike, thrown away:** Export's sheet through Overlays, with Fluxor in the real app, published. The owner decides whether to build it, then whether step 1 starts. It must show in the browser: ✕, Escape and Back close the sheet, and the keyboard is on the item again; an import arriving meanwhile waits, then opens; the log lines are the same; the app starts under its security policy; Fluxor handles the internal event and the sheet draws again without naming the state. **It ends this plan if** one of these needs a copy of "a sheet is open" in the old screen, or a change in old commands one by one.

Each step goes in alone: design note, specs first, scenarios unchanged, all rules running. The owner sees a difference only in step 12.

| Step | Goes in | Needed by | Fails if |
| --- | --- | --- | --- |
| 1 | Fluxor starts, empty | 2 | the published app does not start |
| 2 | Message, all six kinds | at once | a message misses the user's next action |
| 3 | The log's listener writes `show-message` | at once | a line changes its place |
| 4 | The list `Features.cs` and places; the message's component and words register | at once | whoever offers a place must know who fills it |
| 5 | Overlays, dialog frame, the command that closes; the log hears command names | 6, 7, 12 | the frame must know what it shows |
| 6 | `Covered` and its listener | 12 | a waiting import is lost |
| 7 | History and the command Back | 12 | Back leaves a sheet open |
| 8 | Tree store, `ItemCount`, `TitleText` in the small core; its events reach the app store with tree and origin | 9 | an event arrives without its tree |
| 9 | The menu asks the commands (number of items, availability); the spot that says which items | 12 | the menu must know who offers |
| 10 | Skill: `Export/Formats` moves out, also used by Import, Focus, tutorial; the port that saves a file becomes general | at once | it needs Export |
| 11 | The check and the two hooks, one script | 12 | a planted breach passes |
| 12 | Export's sheet | the user | closing loses the keyboard |
| 13 | Saving | the user | a log line changes place, cause or part |
| 14 | Export's texts, icon, test ids in its folder | the user | deleting folder and line breaks more than named below |

Nothing in the app needs 5 to 9 before 12; until then only specs use them: the price of "the core first". The draft's architecture tests, with planted breaches: no component injects `IStore` or `IFeature` (1); slices only calculate (2); nobody knows a feature, unmarked components fetch nothing (4, with the list of known breaches); the app starts without Export (14).

**11, the check.** Proposal for the draft's open point: whoever touches a listed feature's folder changes no other existing file except the list; whoever touches none changes the core and says why. Old files that still name Export stand in a list that only gets shorter, and may only lose lines.

**12** takes out the state `Exporting`, Export's members in `OutlineScreen`, `ScreenState`, `Browsing`, `OutlinePage`, and its menu entry. New spec, red first: **the number in the title follows when an import ends in the same branch.** The one visible difference; today the old number stays. **13** takes out `BranchFiles`, `ExportSteps`, `ExportLines` and Export's four members of `TreeInMemory`. `ConfirmingTheWarningSpecs` proves that the command refuses; a new architecture rule with a planted breach, that nobody else can create `ExportConfirmed`; `PrintingAnExportSpecs` gets the event, so its text shows no content.

**Open for the owner, step 14 only.** Without Export, 13 scenarios of other features fail, and two securing test classes (import round trip, privacy of the log). In 12 it is one among several (9 item menu, 2 waiting import, 1 Back in the log); one exports the tutorial. Each group may get its own answer.

- (a) They move unchanged to Export's specs. The rest passes; menu order and movement are secured only while Export exists; the move shows as changed files.
- (b) They stay. The rest passes except these.
- (c) New texts without Export. The rest passes; accepted specs change.

**Outside Export's folder afterwards, and why:**

- `ItemExported` in Domain, its log line, reference model and properties: stored events stay readable without the feature.
- The tutorial's lines: one text with accepted wording (D-197).
- `export` in `eng/log-areas.txt`: the owner's list.
- `Device`: Client.App's specs cannot see `Features.cs`.

Gone: `eng/untrusted-readers.txt` (10), `eng/logged-commands.txt` (13), `TestIds`, `OutlineTexts` and the icon (14). After 10 the browser adapter names no feature.

## 5. Decided or rewritten before

- **Step 1:** the draft and D-206 reach `main`. ADR-104 is rewritten from the draft and accepted. MIT is approved (ADR-050).
- **Step 2:** ADR-103 is rewritten and accepted; today it lets rows offer places and knows an "interaction". It settles lines 360 and 361. ADR-054 gets folders for core and parts.
- **Step 5:** `AGENTS.md` 4b: a feature names its command and hands `FeatureLog` nothing.
- **Step 11:** ADR-097, and one conflict: `AGENTS.md` makes a feature change the tutorial and `next-work.md`, both existing files.

## 6. The owner's principles

Single responsibility cuts states and steps. Open/closed is the goal itself: list, menu, places take a new feature unchanged. Small forms are interface segregation; the port between listener and browser is dependency inversion; any message can stand for another (Liskov). FIRST: specs run on fakes, without a browser. **Open/closed pulls against "no abstraction that nothing needs":** History and the forms have one user until Import. The draft wins.

## 7. What Import uses unchanged

The list, the form of a command, menu, places, dialog frame, Overlays, History, Message, the log's listener, the tree store's events, the skill, the check. It adds an arriving sheet and a saga. Before it, owner and independent reader look at Export, and the owner decides.

## 8. What nobody has tried yet

What the spike has to show; AOT, with which `main` does not start (queue); Export's component giving the frame its title, through Blazor's sections; a phone; a screen reader.

Measured from step 1: download (PF5); tap to picture; per step time, questions, red checks, files changed outside the folder.
