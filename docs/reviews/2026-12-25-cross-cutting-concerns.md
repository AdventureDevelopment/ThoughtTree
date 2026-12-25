# Cross-cutting concerns: a list for the owner, 2026-12-25

## TL;DR

- Occasion: the owner said that logging is infrastructure for a cross-cutting concern, not a feature, and that the
  architecture needs a second axis across the features (owner, 2026-12-25). This file lists the candidates; it decides
  nothing and changes no code.
- **All eight folders of Client.App refer to each other in one circle** (M1). The log leaves the circle on
  `claude/review-app-log`; the other seven stay in it.
- Three different things hide in the folder `Outline`:
  - a **concern**: text and counts (`TitleText`, `NoteText`, `ItemCount` and three more), over half of all uses of
    `Outline` by other folders;
  - **the domain's use on the device**: the tree in memory, the places of new items;
  - **the screen**: `OutlineScreen`, `ScreenState`, the messages. It names every feature, and every feature names it.
    This is the real tangle.
- `Formatting` is a concern but for two types. `Export.Formats` is half a feature and half shared: `ReadableItem` is
  the word four folders use for "an item to be added".
- Candidates that look like concerns and that the next queue items touch: sheets, menus and Back; long work;
  gestures; undo; messages; keyboard focus; text.
- Not concerns: selection (part of the screen), sync, search and import (features), drag and drop (a feature on top of
  a gesture concern).
- Only the log has a check that it knows no feature, and only on its branch. ADR-054's rule for
  folders knows only features.
- Five cards for the owner stand at the end.

## How to read this

- Base: `main` at `7123e5c`. "Log branch": `claude/review-app-log` at `072bd8d`, still being built.
- **(m)** measured, **(r)** read in the code or a document, **(i)** inferred.
- `A/` is `src/ThoughtTree.Client.App/`, `C/` is `src/ThoughtTree.Client/`, `D/` is `src/ThoughtTree.Domain/`.
- "Verdict" says concern, feature, layer or part of the domain model. It is this review's reading, not a decision.
- "Keyboard focus" is where the keys go. "Focus" alone is the feature.
- `Contracts` and `Server.Core` hold no type, and `Server` only its start (r). Nothing below lives there.
- How it was measured, with its limits: section "Measurements". Numbers with "M1" to "M4" come from its lists.

The order follows the main queue: what its next items touch comes first.

## Candidates

### 1. The screen, and what `Outline` hides

**Verdict: not one concern. Three things in one folder, one of them a tangle.**

- What: the state of the one page the user sees, and who reacts to a tap or key.
- Where: `A/Outline/OutlineScreen.cs`, `ScreenState.cs`, `ScreenContext.cs`, `Browsing.cs`, `ScreenMessage.cs`;
  `C/Outline/OutlinePage.razor`.
- Part 1, text and counts, is a concern (candidate 7):
  - 6 types make up 98 of 186 uses of `Outline` by other folders (m, M2).
  - 46 of the 73 types that use `Outline` use nothing else of it (m, M2).
- Part 2, the tree in memory, is the application's side of the domain model:
  - `TreeInMemory`, `Navigator`, `PreparedBranch`, `CollapsedItems`, places and marks: 25 of 186 uses (m, M2).
  - Features need it to read and write items. That is a dependency in the right direction (i).
- Part 3, the screen, is the tangle:
  - `ScreenState` and four types around it are used by Capture, Export, Focus, Import and Diagnostics; 53 of
    186 uses fall on the ten screen types (m, M2).
  - It names them back: `Browsing` and `OutlineScreen` each name types of five other folders, `ScreenState` too
    (m, M3).
- Why it is a tangle: the screen is a closed set of cases. `ScreenState` has a member for each feature's sheet
  (`A/Outline/ScreenState.cs:34-38`), and each case lives in its feature's folder (`A/Export/Exporting.cs:8`,
  `A/Import/Importing.cs:8`).
- What each new sheet has to touch (r): two members in `ScreenState`, two in `OutlineScreen`, one in `Browsing`, one
  `@switch` in `OutlinePage.razor` (lines 72, 81, 90).
- Planned: the queue adds the rest of More, the target picker, sort mode, search and settings. Each lands here (i).
- Holds it: `SizeRules` (400 lines), warning signs 1, 3 and 7 (ADR-097), `StateSwitchRules` for closed records.
- Nothing holds the direction between the screen and a feature.
- On paper (m, M4): moving text out frees text and the file formats from the circle; the formats return to it if
  `ReadableItem` moves to the tree's data. The screen, the features and the tree's data stay in it. Moving files alone does not undo this part.

### 2. Sheets, menus and Back

**Verdict: concern, without a home of its own.**

- What: something opens over the page, takes the keys, and closes by ✕, Escape, a tap beside it or the device's Back.
- Who uses it: Export, Import, the log's sheet, Capture, the paste question of Focus, More, the item menu.
- Where it lives, spread:
  - the frame: `C/Layout/SheetFrame.razor`, used by 3 sheets (m);
  - two sheets draw their own: `C/Capture/CaptureSheet.razor:1`, `C/Focus/FocusPage.razor:58`;
  - two menus draw their own area behind: `C/Outline/OutlinePage.razor:45`, `C/Outline/ItemMenuPopover.razor:1`;
  - Back: `A/Capture/HistoryEntry.cs`, `SheetHistory.cs`, `HistoryStep.cs`, `SheetArrival.cs`, and
    `C/Adapters/BrowserPage.cs`;
  - moving in a menu: `A/Outline/Highlight.cs`.
- What it knows of features:
  - `Capture` owns Back for all sheets. Four other folders use `HistoryEntry` (m): Outline, Export, Import,
    Diagnostics.
  - `SheetFrame` uses five types of `C/Outline` (m): `KeyboardFocus`, `PressedKeys`, `FocusKey`, `BarIcon`,
    `BarIconShape`.
- What each feature repeats: `Exporting`, `Importing` and `ReadingAppLog` give the same answers for mode, keyboard
  target, selection, writing and history entry (r; for example `A/Export/Exporting.cs:10-20`).
- What each has to remember: what a tap beside the sheet does. It differs by decision: Capture closes and keeps the
  text (D-87), Import does nothing (D-204).
- Planned: "A delayed tap closes a sheet that has just opened" asks to check every sheet and menu. Later sheets:
  target picker (D-9), history (D-85), conflicts, pairing, archived trees.
- If each feature solves it: the guard against a delayed tap is written up to seven times (i).
- Holds it: ADR-033 (keyboard), D-131, D-128 level 3, the specs of each sheet. Nothing makes a new sheet use the
  frame or an entry in the browser's history.

### 3. Long work with progress and cancel

**Verdict: concern, with one user so far.**

- What: work in pieces, so that the page stays alive, with a band that shows progress and can cancel.
- Who uses it: Import. By plan or by size later: opening a large tree, export, search index, encryption, exchange (i).
- Where: `A/Import/ImportSlices.cs`, `ImportRun.cs`, `ImportPhase.cs`, `ItemProgress.cs`, `AddingPace.cs`;
  `A/Export/Formats/DocumentReading.cs`; `C/Import/ImportProgressBand.razor`.
- What it knows of features:
  - `ImportSlices` knows only the time (r). It is general already.
  - `ImportRun` knows a target item, a file name and the import's phases (r).
- What features know of it: the outline and Focus each place the band (`C/Outline/OutlinePage.razor:15`,
  `C/Focus/FocusPage.razor:9`). A third page would have to remember it.
- What a feature repeats: the loop "is the piece over, let the page draw, was it cancelled", twice in Import
  (`A/Import/FileImport.cs:101-115`, `A/Import/FileReading.cs:65-77`).
- Planned: "Prepare the import sheet in steps", the second task in the queue; the rebuild after an update with progress
  (`docs/architecture.md` section 8, Persistence).
- If built as part of Import: a second long job copies it or refers to `Import` (i).
- Holds it: ADR-039 (waiting only through `TimeProvider`). Nothing finds work that blocks the page; the log's
  `StandstillWatch` only reports it.

### 4. Logging

**Verdict: concern. The case furthest along, since its direction is being turned.**

- What: a text of what the user and the app did, kept on the device (ADR-051, D-205).
- Where: `A/Diagnostics/` (52 types), `C/Diagnostics/`, and 12 adapter types that use it (m), among them `LogStore`,
  `PageReports`, `ErrorLog` and `PartWords`.
- On `main` (m, M1): 12 of its types use `Outline`, 5 `Import`, 2 `Capture`, 1 `Export`, 1 `Focus`; four folders
  use the log.
- On the log branch (m): it uses no feature folder in Client.App. 26 types of six folders use it.
- What each feature supplies there (r): its lines (`CaptureLines`, `ImportLines`, …), told through one class,
  `FeatureLog`.
- What each has to remember there: that a command names its line. `LogLineRules` checks the classes listed in
  `eng/logged-commands.txt`; a new class has to be added to that list by hand.
- Two things still name features there (r): `MessageLines` lists every message, and the sheet's state
  `ReadingAppLog` moved to `Outline`.
- One gap (m): `C/Diagnostics` may use `Layout`, and `SheetFrame` in `Layout` uses `C/Outline`. So the log's sheet
  still reaches `C/Outline`, one step on.
- Planned: feedback and the performance report (ADR-051); more lines with each feature.
- Holds it: `LogWordRules` (fixed words). On the log branch also `The_log_knows_no_feature`, tagged ADR-054, though
  ADR-054 has no such sentence.

### 5. Touch gestures

**Verdict: the press is a concern; drag and drop is a feature of the outline.**

- What: hold, move, swipe and let go, told apart from tapping, scrolling and selecting text.
- Who uses it: dragging. Next: swipes on rows of the outline and of Focus. Later: the map (i).
- Where: `C/wwwroot/js/drag-gestures.js` (252 lines, press and drag in one class), `C/IDragGestures.cs`,
  `C/Adapters/DragGestures.cs`, `DragLifting.cs`; the move itself in `A/Outline/Dragging.cs` and
  `D/Outline/LandingZone.cs`.
- What it knows of features: the script knows rows by `data-key` and reports `Lift`, `Hover…`, `Drop`.
- What features know of it: every gesture needs its event in `C/Outline/EventHandlers.cs:6-9` and again in
  `C/wwwroot/ThoughtTree.Client.lib.module.js`. `EventHandlers` in `Outline` names two events of Focus (r).
- What a second gesture has to remember: the hold time and tolerance, the click after a drop, Escape, the row being
  edited, scrolling, right-to-left.
- Planned: "Swipes: a row to Focus, back from the edge". Its note (branch `claude/swipes`) already moves hold time and
  tolerance into a shared `press.js` and keeps drag and swipe apart. Back from the edge is left to the browser there.
- If each gesture stands alone: several listeners judge the same press. The swipes note settles hold against swipe by
  movement and time; a third gesture needs its own answer (i).
- Holds it: ADR-042 (behind an interface), ADR-033 (an alternative for every gesture). Nothing checks that only one
  gesture takes a press.

### 6. Undo and actions

**Verdict: part of the domain model (action, revert), with a concern on the screen (offer it, say what it did).**

- What: one step back through the user's own actions, for every feature that writes events.
- Where:
  - `D/Outline/Events.cs:5-7`: every event has `ActionId` and may have `Reverts`;
  - `A/Outline/TreeInMemory.cs:122`: a new action, taken once per command;
  - one small undo of events exists: Escape while editing reverts the moves made (`A/Outline/EditingLine.cs:30`,
    `EditedLine.cs:131-135`, `D/Outline/OutlineCommands.cs:57`);
  - "Clear log" has an Undo of its own on `main`, without events (`A/Diagnostics/AppLog.cs:156`); the log branch drops
    it;
  - undo of typing is another thing and belongs to the note editor (`A/Formatting/INoteEditor.cs:7`, D-26);
  - empty slots wait in three bars (`C/Outline/ReservedFor.cs`).
- What it knows of features: nothing yet. ADR-059 derives the steps from the event log and forbids a list of its
  own.
- What each feature has to remember: to write everything of one user action under one action id. Read in the code:
  - import, a typed heading and the answer to the paste question do (`TreeInMemory.cs:57-65`, `:88-92`);
  - the tutorial writes one action per item (`TreeInMemory.cs:41-49`), so the first undo steps on a fresh device could
    take the tutorial apart item by item (i).
- Planned: "Undo", then Move to…, archive, sort mode, "Turn a nested list into thoughts", item history; messages with
  Undo after a drop and an import (D-89, D-204, D-99).
- An open point for any rule (i): the message may have to name the action ("Undone: moved 7 items to 'Ideas'",
  ADR-067; ADR-059), but the event log tells only the kinds of events. Import and paste both look like "items created".
- If built as a feature: it would need to know every feature's words, as `ScreenLines` did for the log (i).
- Holds it: ADR-059, ADR-067, INV-14 (not yet tested), `EventConstructionRules`. Nothing checks "one user action, one
  action id".

### 7. Text and formatting

**Verdict: concern. It hides in `Formatting`, `Outline` and a bit of `Focus`.**

- What: titles and notes as text, and the Markdown in them: reading, plain text, lines, links, headings.
- Who uses it: every feature.
- Where:
  - `D/Outline/`: `Title`, `Note`, `NormalisedText`, `TextLength`;
  - `A/Outline/`: `TitleText`, `NoteText`, `NoteLines`, `VisibleCharacters`, and the neighbours `ItemCount`, `NodeKey`;
  - `A/Formatting/`: 50 types; `A/Focus/TextChange.cs`;
  - `C/Focus/`: the components that draw formatted text (`FormattedInline`, `FormattedNote`, …), also used by
    `Outline` and `Capture` (m).
- The references in both directions:
  - `Formatting` uses 5 types of `Outline` and 2 of `Focus`; `Outline` uses 4 of `Formatting` (m).
  - 7 of the 9 `Formatting` types that use `Outline` need only text types (m, M2).
  - The other two are part of writing in Focus: `NoteFormatting` and `NoteReport` call `OutlineScreen`
    (`A/Formatting/NoteReport.cs:12-20`).
- On paper (m, M4): `Formatting` without these two, plus the six text types and `TextChange`, knows no other folder.
- What each feature has to remember: to take the markers out before it shows or compares a title
  (`TitleText.PlainFrom`, `WithoutMarkers`), and to know code fences (`MarkdownFence`).
- Planned: "Code fences when pasting and while writing" (one grammar for all three readings), Paste as Markdown,
  `##` in titles, links and the target picker.
- A layer problem ahead (i): `docs/architecture.md` section 5 puts search matching into Domain, section 8 lets search
  ignore Markdown markers and the projection read `item:` links. The grammar stands in Client.App, which Domain may
  not use.
- Holds it: ADR-029, ADR-052, `StringWrapperRules`, `eng/untrusted-readers.txt`. That list allows all of `Formatting`,
  which itself reaches `OutlineScreen`, so the wall around untrusted files has a door one step on (m).

### 8. Messages and announcements

**Verdict: concern. Its shape names every feature.**

- What: a short line after an action, also read out by a screen reader.
- Where: `A/Outline/ScreenMessage.cs`, `IScreenMessageVisitor.cs`; `C/Outline/MessageArea.razor`; one message type per
  feature (`ExportMessage`, `ImportMessage`, …), six in all (m).
- What it knows of features: the visitor names Capture, Diagnostics, Export and Import
  (`A/Outline/IScreenMessageVisitor.cs:1-4`); `MessageArea` injects the texts of four folders
  (`C/Outline/MessageArea.razor.cs:20-30`).
- What each new message touches: the visitor, `MessageArea`, and the log's list of words (r). The compiler asks for
  it, so nothing is forgotten.
- A second way exists: the log's sheet and the progress band have their own `role="status"`
  (`C/Diagnostics/AppLogSheetView.razor:24`, `:31`, `C/Import/ImportProgressBand.razor:4`).
- Planned: messages with a button (Undo, Go there: D-7, D-99), "Moved to the note" at the top (D-78), "You're at the
  start" (D-131), "Announcements for indent, outdent and move".
- If each feature adds its own: the visitor grows by one method each, and a button needs an action that the message
  area can call without knowing the feature (i).
- Holds it: ADR-033 (live region), D-128 (three levels), `VisitorRules`. The visitor itself comes from a rule
  (AGENTS.md section 4b: from four values on). A rule "a concern knows no feature" contradicts it here.

### 9. Keyboard and keyboard focus

**Verdict: concern.**

- What: which part gets the keys, where the keyboard focus goes after an action, which key means what.
- Where: `C/Outline/KeyboardFocus.cs` (the one helper), `PressedKeys.cs` with four key enums, `KeyboardHold.cs`,
  `FocusKeepingButton.razor`; `A/Outline/KeyboardTarget.cs`, `PageKeyboard.cs`; `C/wwwroot/js/page-visibility.js`.
- What it knows of features: `KeyboardFocus` knows none (m: only `IBrowserPage`). `KeyboardTarget` has a value
  for the item menu and one for sheets.
- What features know of it: 7 components inject the helper (m): 5 in `Outline`, `FocusPage`, `SheetFrame`. The last
  two refer to `Outline` for it.
- What each feature has to remember: to hold the focus while open and to give it back after closing.
- Planned: "Focus returns where the user was", "Keyboard path for moving a line", "Keyboards on phones", Ctrl+Z with
  Undo, a shortcut per bar button on wide screens.
- If built per feature: each sheet and page finds its own way back, which that queue entry reports as broken in three
  places (r).
- Holds it: `ComponentRules` (`FocusAsync` in one file only), ADR-033, D-196. Single specs check where the
  focus goes after closing (export, import); no rule makes a new sheet or page do so.

### 10. Items to be added: `ReadableItem` and the shared formats

**Verdict: the file formats are a feature part (Export and Import); `ReadableItem` with `PlacesByDepth` belongs to the
tree in memory.**

- What: a list of items with depth, title and note that are not in the tree yet, and where each goes.
- Where: `A/Export/Formats/ReadableItem.cs`, `A/Focus/PlacesByDepth.cs`, `A/Outline/PreparedBranch.cs`,
  `TreeInMemory.cs`.
- References (m): 19 types in Export, Import, Focus and Outline use `ReadableItem`. All 5 `Focus` types that use
  `Export.Formats` use only this one.
- `Outline` refers to `Formats` for the tutorial (a document of ThoughtTree) and for adding branches (r).
- `Import` refers to `Focus` for `PastedHeadings`, which turns headings into such items (`A/Import/SheetMaker.cs:39`).
- So: a file format's type became the general word, because it was there first (i).
- Planned: Paste as Markdown, templates, copy between trees, "Turn a nested list into thoughts". All add many items as
  one action.
- Holds it: ADR-052 for the readers, ADR-067. Nothing keeps a new user from referring to `Export.Formats`.

### 11. Selection

**Verdict: not a concern. Part of the screen.**

- What: the item that commands act on.
- Where: the field `Selection` in six screen states (m), for example `A/Outline/Browsing.cs:11`.
- What features repeat: Export, Import and the log carry the selection through their sheet and give it back
  (`Browsing.With(this.Selection)`).
- Planned: sort mode (several ticked items), "Buttons for a selected line", three columns.
- Reason: it has no life outside the screen's state. The repetition goes with candidate 2.
- Holds it: ADR-041 (per view), D-91.

### 12. Leaving and coming back to the page (found)

**Verdict: concern, small.**

- What: the phone hides the page, the user comes back; text in work must not be lost.
- Where: `A/Outline/ScreenState.cs` (`LeavePage`, `ReturnToPage`), answered in `A/Outline/LineState.cs:77-83` and
  `A/Focus/WritingInFocus.cs:39-45`; `C/IPageVisibility.cs`; `C/wwwroot/js/page-visibility.js`.
- Sign that it cuts across: the specs hold `LeavingThePageSpecs` and `ReturningToThePageSpecs` three times each, in
  Capture, Focus and Outline (m).
- What each writing feature has to remember: to save its draft when the page goes.
- Planned: drafts (ADR-013) and "Slice 2: keep the tree on the device".
- Nothing makes a new writing state answer `LeavePage`: the base does nothing (r).

### 13. Search

**Verdict: feature, with matching rules in the domain model.**

- What: find items by words; filters the outline in place (D-12).
- Where: nowhere yet; an empty slot in the bar.
- Who needs its rules: Move to…, links, tags, views, relation targets (D-9, D-13).
- Planned: "Search on the device" and "Move to… with the target picker"; whichever comes first builds the matching.
- What it needs from concerns: plain text (candidate 7), long work for the index (3), a mode of the screen (1).
- If the matching sits in a folder `Search`, others refer to that feature. If it sits in Domain, as planned in
  section 5, it lacks the Markdown grammar (candidate 7).
- Holds it: section 8 "Search", ADR-029 (normalise when comparing).

### 14. Storing on the device

**Verdict: concern (a port with adapters), and close to a layer.**

- What: keep data in the browser's store: events, drafts, collapsed items, settings, the log.
- Where: only the log stores: `A/Diagnostics/ILogStore.cs`, `C/Adapters/LogStore.cs`, `C/wwwroot/js/log-store.js`,
  which opens its own database (line 14).
- What each user repeats, seen on the log: when to write, what to do when it fails (`LogStorage`), a second tab.
- Planned: slice 2 (tree, collapsed items, last place), slice 3 (encrypted), "Remove everything from this device",
  which has to know every store.
- If each feature opens its own database: removing, migrating and versions go through many places (i).
- Holds it: ADR-088 (durability, with a list of `relaxed` stores), ADR-038 (layout version), ADR-042. No check reads
  the durability in a script; no test carries ADR-038 (m).

### 15. Versions of stored formats

**Verdict: concern. Named in section 5 (`Versioning`), not built.**

- What: each stored or exported format says its version, and a newer one is recognised.
- Where, spread (r): `A/Export/Formats/DocumentVersion.cs`; `A/Diagnostics/LogPageKey.cs:7`;
  `A/Diagnostics/AppLog.cs:9`; `C/wwwroot/js/log-store.js:14`.
- What each repeats: the number, and what happens with a newer or unreadable one.
- Planned: event schema, envelope, export file, pairing code, view queries, store layout (ADR-016, ADR-038, ADR-085).
- The versions share a habit, hardly any code (i): each reader answers a newer version in its own way.
- Holds it: those ADRs, `tests/data/formats` once filled. Nothing finds a stored format without a version.

### 16. Encryption

**Verdict: concern. Named in section 5 (`Crypto`), not built.**

- What: events, drafts, snapshots and the export file are encrypted.
- Where: nowhere in `src/`. Planned as a port in Client.App with an adapter; envelope and sizes in Contracts.
- What features should know of it: nothing, if it stands between storing or sending and the rest (i).
- The one exception to look at: the app log is stored in plain text and holds no content (ADR-051).
- Planned: "Slice 3: encrypt local data", ADR-073, ADR-087 (padding).
- Holds it: ADR-015, ADR-030, ADR-073. No architecture rule for its direction yet.

### 17. Sync

**Verdict: feature, with a transport as adapter.**

- What: exchange events with other devices.
- Where: nowhere yet.
- Reason: it has its own screens, words and decisions (ADR-006, ADR-057). It works on events, so no feature supplies a
  part.
- What cuts across is its effect (i): events arrive while a sheet, a drag or an import is open. Import meets this
  already: it checks whether the tree changed meanwhile (`A/Outline/TreeInMemory.cs:94-99`).
- Planned: "Exchange and pairing", later the server.

### 18. Settings and switches

**Verdict: the settings page is a feature; keeping and asking for a setting is a concern.**

- What: choices of the device (hand, language, reminders, the log) and of the tree (tags, relations, headings).
- Where: one switch exists, the log's: `A/Diagnostics/LogKeeping.cs`, stored with the log
  (`C/Adapters/LogStore.cs`).
- What each feature would repeat: read, keep, write, react to a change in another tab.
- Planned: More › Settings (D-188) inside "The rest of the outline screen"; "This tree… settings" (D-183, ADR-079);
  release flags (ADR-031).
- Where a check for a switch goes is open: ADR-031 lets switches hide only commands and UI.
- One difference to settle (r): ADR-088 writes device settings `strict`; the log's switch is `relaxed`, by its list.
- Holds it: ADR-013, ADR-031 (no test carries it yet, m), ADR-088.

### 19. Languages and texts

**Verdict: concern. Its files belong to the features already.**

- What: every text in English and German.
- Where: eight texts classes with their resource files (m), one of them the tutorial's document, each beside its feature; `C/CountedTexts.cs` for one
  or many.
- What does not follow this: Focus and Capture take texts from `OutlineTexts`; about 16 of its 37 keys are theirs (r).
- What it knows of features: `CountedTexts` knows `ItemCount` only.
- What each has to remember: a German text, a sentence for one and one for many.
- Planned: Easy language, a language setting, right-to-left.
- On `main` it works as "the feature supplies its own part". The report of an import shows the hard case: texts that become
  content reach Client.App through a port (`A/Import/IImportTexts.cs`).
- Holds it: ADR-032, `ResourceTextRules`.

### 20. Accessibility

**Verdict: concern, but a quality of all parts more than code of its own.**

- What: names, roles, order of keys, announcements, `dir="auto"`, sizes for touch.
- Where: in every component; `C/Aria.cs` is its only own type. `dir="auto"` stands 24 times in 14 files (m).
- What each has to remember: all of it.
- Planned: axe scan after each step, keyboard-only rerun, contrast test ("Rest of the UI specification harness").
- Holds it: ADR-033 and specs. The component rules of section 8 (`Client.Rules`) do not exist yet (r).

### 21. Look: tokens, icons and shared controls

**Verdict: concern. Tokens have a home, the controls do not.**

- What: colours, sizes, icons, buttons, toolbar slots.
- Where: `C/wwwroot/css/tokens.css`, one `app.css`; the controls in `C/Outline/`: `BarIcon`, `Drawings`, `ToolButton`,
  `FocusKeepingButton`, `ReservedSlot`, `FreeSlot`.
- References (m): `C/Focus` uses 15 types of `C/Outline`, `C/Capture` 9, `C/Layout` 5; 19 of these 29 are
  such controls or keyboard helpers, in Capture 3 of 9 (r).
- What it knows of features: the controls know none; `BarIconShape` lists icons for Export and Import by name (r).
- Planned: themes (ADR-060) swap token values; three columns; more toolbars.
- Holds it: ADR-064 with its `verify` line. Nothing names a place for shared controls.

### 22. Errors

**Verdict: concern. Half built.**

- What: something fails; the user learns what is safe, the log learns the kind.
- Where: `C/Adapters/JavaScriptModule.cs:32`, `:46`, `:59` catches failing scripts; `C/Adapters/ErrorLog.cs` passes
  the type to the log; the "Reload" line in `C/wwwroot/index.html`.
- What each feature repeats: an outcome type of its own: `SaveOutcome`, `CopyOutcome`, `LogStorage`, `Refusal`.
- What each has to remember: a failing call gives a fallback value. If the feature does not look, nobody tells the
  user (r).
- Planned: the lasting banner of D-128 (level 2) for storage, updates and reminders. None exists in `src/` (r).
- Holds it: D-128, ADR-089 (no content in messages). Nothing finds an outcome that is ignored.

### 23. Limits of size and depth

**Verdict: part of the domain model (the numbers); the wish to tell the user is a concern.**

- What: 1,000 characters a title, 50,000 a note, 100 levels, 20 MB and 50,000 items a file.
- Where: `D/Outline/Title.cs:15`, `Note.cs:15`, `Depth.cs:7`; `A/Outline/OutlineLimits.cs`;
  `A/Export/Formats/DocumentBounds.cs`; `A/Formatting/BlockReader.cs:8`.
- Who respects them (r): only Import. It divides long texts (`A/Import/TextDivider.cs:36`, `:69`) and lists deep items.
- **Found:** ADR-087 wants the lengths enforced when an event is written and in the UI. Nothing in `src/` does this for
  typing, pasting or a heading that becomes an item (r).
- Each new way in (paste, templates, Move to…) has to remember length and depth.
- Planned: "How a large outline is drawn, and the bounds of an import"; export is to respect the bounds too.
- Holds it: ADR-087 in words; its tests cover measuring and import (r).

### 24. Privacy and untrusted input

**Verdict: concern, held by checks more than by a folder.**

- What: no content in printed text or in the log; content from outside cannot do harm.
- Where: `ToString()` is overridden in 52 files (m); `A/Diagnostics/LogWord.cs`; `A/Formatting/LinkTarget.cs` (allowed
  link schemes); the readers in `A/Export/Formats/`.
- What each has to remember: `ToString()` on every new record with text.
- Planned: Paste as Markdown, links, feedback, sharing.
- Holds it: ADR-045, 051, 052, 071, 089; `LogWordRules`, `AppLogPrivacyProperties`, `PrintingRules` in two test
  projects, which test types named by hand. Nothing finds a new record without the override (r).

### 25. Time, ids and randomness

**Verdict: concern, solved.**

- What: time and ids come from outside, so every run can be repeated.
- Where: `TimeProvider`; `A/IIdGenerator.cs`; `C/Adapters/RandomIds.cs`; the event clock in `D/Clock/`, which is part
  of the domain model.
- References (m): `IIdGenerator` is used by 5 types in two folders and refers to none.
- What features have to remember: nothing; the build stops them.
- Holds it: ADR-034, ADR-039, banned APIs, `BannedApiRules`, `ConcurrencyRules`.
- It lies in the project's root, not in a folder.

### 26. Drawing large trees (found)

**Verdict: concern of the outline and Focus; open in the queue.**

- What: draw only what changed, later perhaps only what is near.
- Where: `A/Outline/ShownNodes.cs`, `OutlineNode.cs`, `C/Outline/OutlineLine.razor.cs` (`ShouldRender`).
- Who uses it: the outline and Focus's branch; the capture sheet does not go through `ShownNodes` (r).
- Planned: "How a large outline is drawn, and the bounds of an import" (decision).
- Holds it: `KeepingUnchangedLinesSpecs`, ADR-041. No budget for drawing.

### 27. Browser adapters

**Verdict: layer, not a concern.**

- What: the only place for JavaScript interop.
- Where: `C/Adapters/`; its interfaces lie in Client.App and in the root of `C/`.
- References (m): it uses the seven folders of Client.App, `Export.Formats` by a constant, and the project roots. That is the direction
  of ADR-053.
- One thing to know (r): interfaces in the root of `C/` name feature types, such as `IBrowserHistory` (Capture),
  `IBrowserPage` (Focus, Formatting), `IClipboard` (Diagnostics). "May use the project root" therefore says less than
  it seems.
- Holds it: ADR-042, ADR-053, `TypeDependencyRules`.

### 28. Test support

**Verdict: concern of the tests. It copies the shape of `src/`.**

- What: the fake device, the phone, fakes, the spec host.
- Where: `tests/specify/*/Support/`, `tests/support/`.
- What it knows of features: `Device` is one partial class with a file per feature; `Phone` is split into one driver
  class per part of the screen (r).
- The spec folders follow the feature folders; `Formatting` has none in `specify`, its specs stand in Focus and
  Outline (m).
- `SpecRun` builds the log and the screen by hand (`tests/support/ThoughtTree.Client.SpecHost/SpecRun.cs`); each new
  service with state joins there.
- Planned: "Size of partial types", "Load spec trees instead of typing them".
- Holds it: ADR-054 (places and intents), `TestPlacementRules`, `SpecHelperRules`.
- If concerns get folders: specs that are about a concern move, and `tests/specify` is protected.

### Capture, Focus, Export, Import, Outline

**Verdict: features.** Each has its own words, commands and decisions. What they lend to others is named above:

- Capture lends Back (candidate 2).
- Focus lends `Writing`, `ScrollOffset`, `TextChange`, `PlacesByDepth` and the drawing of formatted text (7, 10).
- Export lends `Formats` (10).
- Import lends the slices, the band and `ByteCount` (3).
- Outline lends text, screen, keyboard and controls (1, 7, 9, 21).

## What holds the second axis

- `docs/architecture.md` section 5 names four parts: `Clock`, `Text`, `Versioning`, `Crypto`. Only `D/Clock` exists
  as a folder (r).
- Section 8, "Cross-cutting Concepts", describes behaviour, not who may know whom (r).
- ADR-054 says "folders by feature, with the same feature names in every project" and names no exception (r).
- ADR-053 orders the layers. Nothing orders the folders inside a layer (r).
- Apart from the checks of the layers (adapters, endpoints, stores), `eng/untrusted-readers.txt` and, on the log
  branch, `The_log_knows_no_feature` with its twin for the source text are the only checks between folders (r).

## Questions for the owner

Each card is neutral: options with consequences and risks, no recommendation.

### Card 1 · Which candidates count as concerns

- (a) Only what works without a screen: logging (its sheet is a separate question), time and ids, storing, versions, encryption, text.
  - Consequence: a short list; most of it matches section 5.
  - Risk: sheets, keyboard focus, messages, long work and gestures stay in the features that had them first.
- (b) Those, and what every screen part needs: sheets with menus and Back, messages, keyboard focus, gestures, long
  work, controls.
  - Consequence: the next queue items get a place to build into.
  - Risk: many small folders at once; some have one user (long work, gestures).
- (c) No list. A part becomes a concern when a second feature needs it.
  - Consequence: nothing is moved ahead of need, as AGENTS.md section 4b asks for types.
  - Risk: the second feature refers to the first, as happened with `HistoryEntry` and `ReadableItem`.
- Separate from all three: whether the screen (candidate 1) is a feature, a layer of its own above the features, or
  stays as it is.

### Card 2 · The wording of the rule

- (a) "A concern knows no feature; the feature supplies its own part."
  - Consequence: one sentence, easy to check.
  - Risk: it does not hold in these places, and each needs an answer:
    - messages and menu entries: a visitor names every case, as AGENTS.md section 4b wants from four values on;
    - undo: it reads the event log and has to name actions of features;
    - text: a link can point to an item, so `LinkTarget` holds a `NodeKey`;
    - the page has to list the sheets somewhere, and the start of the app names everything.
- (b) The same, with "and says which other concerns it uses".
  - Consequence: it covers the log's sheet, which uses the shared frame, and `ItemCount`, which on the log branch
    offers a count for the log.
  - Risk: a second order, among concerns, has to be kept. The four places under (a) stay open here too.
- (c) Only a direction per concern, written when one is named.
  - Consequence: messages and undo get a rule that fits them.
  - Risk: several rules to know instead of one.

### Card 3 · Where concerns live

- (a) Folders beside the features, with a list that says which are concerns.
  - Consequence: no move for `Formatting` and `Diagnostics`; ADR-054 gets a sentence.
  - Risk: a folder does not show what it is; a reader has to know the list.
- (b) A namespace of their own, such as `ThoughtTree.Client.App.Concerns.…`.
  - Consequence: visible in every `using`; a check needs one pattern.
  - Risk: many files change once, with open branches; specs and `eng/` lists that name namespaces follow. It must not
    turn into the "Shared" that ADR-054 forbids for projects.
- (c) As it is: section 5 names a few, the rest stays where it grew.
  - Consequence: no work.
  - Risk: the circle of M1 grows with each feature.

### Card 4 · How a check could hold it

- (a) One rule per concern, as `The_log_knows_no_feature`.
  - Consequence: strict where it exists; works at once for a clean concern.
  - Risk: each concern needs its own exceptions; it sees only the next step, not what lies behind (candidates 4, 7).
- (b) One rule with a list in `eng/`: each concern and what it may use.
  - Consequence: one place to read the second axis; a new folder without an entry fails.
  - Risk: the list grows by exceptions unless its changes need the owner's review.
- (c) A rule against circles between folders.
  - Consequence: finds every tangle, also over several steps.
  - Risk: it fails on `main` at once, in Client.App, in Client and in Domain (`Outline` and `Export`, M1); it needs a
    list of accepted circles that only shrinks.
- (d) A warning sign for design notes, not a check.
  - Consequence: no build fails; the design reviewer looks.
  - Risk: ADR-097's signs warn only, and depend on someone looking.
- For all: the compiler copies constants, so a check of the compiled code misses them. The log branch adds a check of
  the source text for that reason.

### Card 5 · Which planned items wait for the decision

For each item: what happens if it waits, and if it does not.

- **Undo**
  - Waits: the rule for naming actions is there before the first message with Undo. Move to…, item history, "Turn a
    nested list into thoughts" and the entry points of "Archive and restore commands" wait with it.
  - Does not wait: the part in Domain is fixed by ADR-059 and ADR-067. Risk: messages, bar and names are built into
    `Outline` and moved later.
- **"When steps say one thing"**, three pull requests (queue entry on the log branch)
  - Waits: files that change folder with a concern are touched once. The old wording stays longer, and new specs may
    copy it.
  - Does not wait: wording, steps and some checks change, not folders. Risk: a later move of spec files needs a second review
    of the same files.
- **Swipes**
  - Waits: a home for gestures is known first. The owner reached for it when trying the app (queue).
  - Does not wait: its note already shares hold time and tolerance between two scripts. Risk: `EventHandlers` and `OutlinePage` get
    one more entry each, which a later decision may move.
- **Search on the device**
  - Waits: where text and matching live is settled first (candidate 7). "Use ThoughtTree for ThoughtTree" likely needs
    search (queue).
  - Does not wait: whoever builds it decides between Domain and Client.App. Risk: a second Markdown reading, or a move
    of the grammar inside a feature's pull request.
- **Settings** ("This tree… settings", and More › Settings in "The rest of the outline screen")
  - Waits: storing on the device (slice 2) shapes it too. The app log stays in More until then (D-205).
  - Does not wait: tree settings are events and need no store. Risk: device settings copy the way of the log's switch.
- Also touched, not asked for: "A delayed tap closes a sheet that has just opened" and "Prepare the import sheet in
  steps" are the first two tasks in the queue and touch candidates 2 and 3. Both repair something the owner met on the phone.

## Measurements

How: `main` and the log branch were built in copies outside the repository, with SDK 11.0.100 in place of 11.0.101,
since the container lacks the latter. A small program (Mono.Cecil 0.11.6) read the compiled assemblies and listed, for
each top-level type, the other types its members, signatures and method bodies name. Nested types count for their outer
type. A folder is a namespace.

Limits: constants are copied by the compiler and do not show, for example most uses of `TestIds`; types in attributes
do not show either. Types in the signature of a called member count, though the source does not name them. Counts of files and
of `grep` hits come from the source text. A second count from the source text gave the same pairs of folders, except
where a name means two things or where only the source, or only the compiled code, shows the use.

**M1 · Circles between folders**

- Client.App: 8 of 8 folders in one circle: Capture, Diagnostics, Export, Export.Formats, Focus, Formatting, Import,
  Outline.
- Client: 7 of 7 UI folders in one circle: Capture, Diagnostics, Export, Focus, Import, Layout, Outline.
- Domain: `Outline` and `Export` refer to each other; `Clock` refers to none.
- Log branch: `Diagnostics` of Client.App is out of the circle, the other 7 folders are in it. Client is unchanged.

Types of a Client.App folder that use `Outline`, and types of `Outline` that use the folder:

- Import: 28, and 5 back
- Diagnostics: 12, and 6 back
- Export: 10, and 4 back
- Formatting: 9, and 5 back
- Focus: 8, and 10 back
- Capture: 4, and 5 back
- Export.Formats: 2, and 4 back

Types of the log on `main` that use a feature folder: Outline 12, Import 5, Capture 2, Export 1, Focus 1. Types that
use the log on `main`: Outline 6, Import 2, Export 1, Formatting 1. On the log branch: Outline 15, Import 5, Export 2,
Formatting 2, Capture 1, Focus 1.

**M2 · What the others use of `Outline` in Client.App**

One use is one type of another folder naming one type of `Outline`. 73 types, 186 uses.

- Text and counts, 98 uses: `ItemCount` 38, `TitleText` 29, `NoteText` 21, `NodeKey` 4, `NoteLines` 4,
  `VisibleCharacters` 2. 46 of the 73 types use only these.
- Screen, 53 uses: `ScreenMessage` 10, `ScreenContext` 8, `ScreenState` 7, `Browsing` 6, its message visitor 6,
  `OutlineScreen` 5, `ScreenMode` 5, `KeyboardTarget` 4, `KeyboardInUse` 1, `KeyboardReturn` 1.
- Tree in memory, 25 uses: `TreeInMemory` 7, `Mark` 4, `AddOutcome` 3, `Navigator` 3, `CollapsedItems` 2, `PlacedItem` 2,
  `PreparedBranch` 2, `AddHerePlace` 1, `TreeName` 1.
- The rest, 10 uses.

**M3 · Types of `Outline` that name other folders**

20 of its types do. The widest:

- `Browsing`: Capture, Diagnostics, Export, Focus, Import
- `OutlineScreen`: the same five
- `ScreenState`: the same five
- the message visitor: Capture, Diagnostics, Export, Import
- `ScreenContext`: Diagnostics, Focus, Import

**M4 · Moves tried on paper, on the references of M1**

- `Formatting` without `NoteFormatting` and `NoteReport` (they go to Focus), together with `TitleText`, `NoteText`,
  `NoteLines`, `VisibleCharacters`, `ItemCount`, `NodeKey` and `TextChange`: this group refers to no other folder, and
  `Export.Formats` leaves the circle too. Six folders stay in it.
- The same on the log branch, with `FormattingLines` moved to Focus too: the group refers to the log once, through `ItemCount`. Five folders stay in the circle.
- With the tree in memory and `ReadableItem` as a further group: that group stays in the circle, on `main` through
  `Navigator` (the log's lines) and `TreeInMemory` (the tutorial). `Export.Formats` returns to the circle, since it
  uses `ReadableItem`.
- With the screen types as a further group: the circle between the screen and the features stays.
