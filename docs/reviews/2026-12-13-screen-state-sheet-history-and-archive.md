# Clean-code review of #59, #62, #63 and #68 (screen state, the sheet's history entry, archive), 2026-12-13

TL;DR: an independent review of the production code of four merged pull requests: #59 (OutlinePage and its page scripts), #62 (D1: one state type for the outline screen), #63 (the capture sheet's own history entry) and #68 (archive by lifecycle events, ADR-091). D1 did what its note promised: no line without its rule, no latch outside its state, `OutlineScreen` down from 387 to 292 lines. What is left is the protocol between the states: `End` both saves and returns the next state, eight commands still build their next state in `OutlineScreen`, and two smaller state types (`MoreMenuState`, `PendingPaste`) keep facts the state type now holds. The Domain change of #68 is small and clean. 24 findings: 5 design, 13 line, 6 in specs (all 6 protected, approved in the review of this pull request, R2 and ADR-099); none needs another owner decision. The rules section has 6 cards, all for the owner. Status 2026-12-13: 21 findings done, L9 and L13 not done (reasons at each), S6 needs no change by R5; the owner decided the six cards the same day (ADR-098 and ADR-099 drafted as Proposed).

## How the review ran

- One reviewer session that did not build the code read AGENTS.md, `docs/adr/README.md`, `docs/design/README.md`, the three design notes of the scope, and the `Accepted` ADRs that matter most to the files in scope (ADR-002, 005, 016, 035, 041, 042, 053, 054, 063, 064, 065, 091, 097), with the others' `applies_to` lines.
- Step 1, design: read whole on `main` (`3bf5dea`) every type in scope: `OutlineScreen`, `ScreenState` and its six cases, `LineState`, `EditedLine`, `ScreenContext`, `CaptureSession`, `OutlineNodes`, `Navigator`, `FocusTrail`, `FocusedItem`, `PendingPaste`, `MoreMenuState`, `SheetHistory`, `OutlinePage`, `OutlineLine`, `IBrowserPage`, `BrowserPage`, `browser-page.js`; `Events`, `Item`, `Tree`, `TreeBuilder`, `Projection`; the spec helpers `Device*`, `Phone*`, `RecordingBrowserPage`, `Log`, `TreeText`. Signs 1 to 3 and 7 measured with `eng/measure/measure_types.py --at origin/main` (full history).
- Step 2, lines: the code, specs and spec helpers the four pull requests changed. Harness, CI and docs changes of those pull requests were context only.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards. No repeat of an earlier finding was found in the code; two kinds repeat (section "Overlap").
- No code was run or changed. "Protected" means the fix edits `tests/specify/**`, the reference model, `tests/data/**` or `docs/**` (ADR-035). Effort: S under an hour, M a few hours, L a day or more.

### Measurement (`origin/main`, signs 1 to 3 and 7)

| Type | Lines / limit | Fields not readonly | Public members | Latest merged changes in a row |
| --- | --- | --- | --- | --- |
| `OutlineScreen` | 292 / 400 | 1 | 59 | 0 |
| `ScreenState` | 110 / 400 | 0 (the script reports 2) | 44 | 0 |
| `LineState` | 123 / 400 | 0 | 19 | 0 |
| `FocusTrail` | 143 / 400 | 1 | 13 | 0 |
| `BrowserPage` | 136 / 400 | 2 | 8 | 0 |
| `Tree` | 158 / 400 | 1 | 16 | 1 |
| `TreeBuilder` | 191 / 400 | 3 | 0 | 1 |

Sign 3 is reached by `OutlineScreen` (the components' one entry point, judged in D1's note) and by `ScreenState` (44: one virtual member per command). `eng/size-limits.txt` lists no file in scope.

## Refactoring order (value against risk)

1. D1 with D2, L3: one ending protocol for the states; the eight transitions move onto `Browsing` (src only, guarded by the 29 classes of `Client.App.Specs`; M).
2. D3: the More menu and the item menu answered by their state case (src only; S).
3. D4 with L8: `PendingPaste` as a closed record, the paste decided in `WritingInFocus`; with the `StateSwitchRules` extension of the overlap section (src and harness; M).
4. D5: the sheet's history rules in one Client.App type, `ShowFocus` renamed (src plus spec helpers, protected; S to M).
5. L1, L2, L4 to L7, L9 to L13: small line fixes (src only; S each).
6. S1 to S6: spec classes, helper names and one split (protected; S each, best in one pull request; under R2 they are listed in its description and approved by the owner's review, ADR-099).

## Design findings

**D1 · `OutlineScreen`, `ScreenState`, `Browsing` · `End` is a command and a query, and eight commands still choose their next state in the screen**
- What: `End(context)` saves (title, note, the capture message) and returns the `Browsing` that follows. Two callers drop the returned state (`OutlineScreen.cs:281` in `LeavePages`, `ScreenState.cs:91` in `StartWriting`), so the reader has to check that dropping it is harmless. Eight commands call `End` and then build the next state in the screen: `Tap` (56-66), `Toggle` (98-103), `OpenMore` (105), `Choose` (113-126), `AddHere` (128-132), `OpenItemMenu` (134-138), `FocusSelected` (142-154), `StartCapture` (209-220). D1's design note says "each command is `this.state = this.state.X(this.context)`": a drift for 8 of 59 commands.
- Why: a new command can be written either way; the transitions from browsing (open More, the item menu, Add here, Focus, capture) are spread over the screen instead of sitting in `Browsing`, which the note made their home.
- Fix: `End` keeps its effect and its result, and every caller assigns or uses the result (`this.state = this.state.End(this.context)` in `LeavePages`; `return new WritingInFocus(...)` after `var ended = this.End(context)` reads the same but drops nothing in `StartWriting`). The eight transitions become members of `Browsing` (`Tap(item, context)`, `OpenMore()`, `OpenItemMenu()`, `AddHere(place)`, `Focus(...)`, `Capture(session, context)`), each command reads `this.state = this.state.End(this.context).X(...)`.
- Effort: M. Protected: no.
- Status: Done in 2f77a41: the eight transitions are members of `Browsing` (`Tap`, `Toggle`, `OpenMore`, `Choose`, `AddHere`, `OpenItemMenu`, `Focus`, `OpenCaptureSheet`), each command reads `this.state = this.state.End(this.context).X(...)`; `LeavePages` uses the result of `End`, `StartWriting` discards it with `_ =` (its next state, `WritingInFocus.Start`, needs nothing from it). The proposed check for a dropped state is not built: D1 is a new kind, not a repeat.

**D2 · `LineState`, `EditingLine`, `CapturingLine`, `ScreenState` · eleven verbs for "the mode stops"**
- What: `End`, `Ended`, `Close`, `Done`, `Cancel`, `CloseCapture`, `EndEmptyNewLine`, `Kept`, `Saved`, `Leave`, `LeaveWriting`. In `LineState`, `End` is `this.Saved(context).Kept.Ended(context)` (`LineState.cs:25`): three past participles, of which `Kept` is both a tuple element and a method (108, 89 of `LineState.cs`). `Ended` is a pure step in `EditingLine` but shows the capture message in `CapturingLine` (`CapturingLine.cs:39-43`), so a name that reads like a query has a side effect in one case.
- Why: the save order is the rule D2 of the design baseline gathered into one place; the names now hide which of the eleven saves, which shows a message and which only picks the next state.
- Fix: three verbs. `End` (save, then the browsing state), `Close` (the user's close command), `Cancel`; the protected steps renamed after what they return: `Saved` to `Save`, `Kept(created)` to `WithCreated(created)`, `Ended` to `BrowsingAfter()`, pure in both cases; `CapturingLine` overrides `End` to show the message.
- Effort: S. Protected: no.
- Status: Done in 2f77a41: `Save`, `WithCreated(created)` and `BrowsingAfter()` (pure in both cases); instead of `CapturingLine` overriding `End`, it overrides the protected step `Finish(context)`, which `End` calls after saving, because the capture message counts the item the save just created and only the saved line holds it.

**D3 · `MoreMenuState`, `MoreMenuOpen`, `ScreenState.ItemMenu` · two sources for whether a menu is open**
- What: since D1 the More menu is open when the state is `MoreMenuOpen`, yet `MoreMenuState` still carries `MoreMenu.Open` or `MoreMenu.Closed` (`MoreMenuState.cs:13-17`), so `new MoreMenuOpen(selection, MoreMenuState.Closed)` is representable (sign 14). The item menu goes the other way: `ScreenState.ItemMenu` (`ScreenState.cs:31-35`) derives "open" from `KeyboardTarget.ItemMenu`, so the menu is open because the keyboard is on it.
- Why: D1's note lists "both menus open" and "item menu without a selection" as unrepresentable; a closed `MoreMenuOpen` is the same kind of state, and the item menu's answer depends on a second question.
- Fix: `MoreMenuOpen(Selection, MoreHighlight)` where the highlight is only the entry index; `ScreenState.More` returns `MoreMenu` (virtual `Closed`, `MoreMenuOpen` answers `Open`) and `HighlightedMoreEntry` a virtual `MoreEntry?`. `ItemMenu` virtual `Closed`, `ItemMenuOpen` answers `Open`.
- Effort: S. Protected: no.
- Status: Done in 7be2152: `MoreMenuState` removed; `MoreMenuOpen(Selection, MoreHighlight)`; `More`, `HighlightedMoreEntry` and `ItemMenu` are virtual members that the two menu cases override.

**D4 · `PendingPaste`, `FocusTrail`, `WritingInFocus` · a closed state answered by type tests, decided outside its owner**
- What: `PendingPaste` has no `private protected` constructor, and its value `AskedPaste` is declared outside it (`PendingPaste.cs:14`). Five places test its type or value: `FocusTrail.cs:57` (`== PendingPaste.Expected`), `FocusTrail.cs:125`, `WritingInFocus.cs:27, 43, 54` (`is AskedPaste`). `FocusTrail.WriteNote(draft, paste)` takes the paste state and returns the next one, though D1 moved the paste into `WritingInFocus` (sign 12, feature envy; sign 8, five readers).
- Why: AGENTS.md section 4b: a closed record's values answer through abstract members. `StateSwitchRules` only sees switches, so `is` and `==` pass the check; a fourth paste state would compile with every test silently false.
- Fix: `PendingPaste` with a `private protected` constructor and its three cases nested; abstract members for what callers ask (`Question`, `Headings`, `AfterTyping(...)`); `FocusTrail` gets `WriteNote(draft)` and `Paste(draft)` returning the pasted headings, and `WritingInFocus` decides the next paste state. With the check of the overlap section.
- Effort: M. Protected: no.
- Status: Done in e934631, with L8 and the check: `PendingPaste` closed, its cases nested, answering `Question`, `Headings`, `WaitsForAnswer()`, `AfterWriting(...)` and `Answer(...)`; `FocusTrail.WriteNote(draft)` and `Paste(draft)` (returns the text change). `StateSwitchRules` now also fails `is` and `==`/`!=` naming a case or static value of a closed record, and an abstract record whose cases are all sealed in its project without a `private protected` constructor; records with positional parameters (the events) are left out, as `Projection` switches over them by type.

**D5 · `OutlineScreen.ArriveAt`, `SheetHistory`, `OutlinePage`, `BrowserPage` · the sheet's history rules in four places**
- What: the pair "is the sheet open, which entry is current" is switched twice: `OutlineScreen.cs:242-256` (what an arrival does) and `SheetHistory.Step` (what the entry must become). `OutlinePage.OnAfterRenderAsync` decides when each is asked, and `BrowserPage` holds a latch (`HistoryStepping.SteppingBack`, `BrowserPage.cs:32, 42-52, 74, 87`) that reports `Page` until `LocationChanged` arrives, a rule only the UI specs guard. `ShowFocus(NodeKey?, HistoryEntry)` now handles every arrival, at the outline too (`ShowFocus(null, ...)`), so its name says less than it does. `IBrowserPage` mixes history (3 members) with focus and scroll (3), used by different callers (sign 6).
- Why: the design note of #63 is followed, but the 2x2 table a reader needs is split between two files and two layers; a change to the sheet's history (for example "Capture: the rest of the sheet") edits four types.
- Fix: `SheetHistory` in Client.App holds both rules (`Arrive(...)` and `Step(...)`), `OutlineScreen` calls it; `ShowFocus` becomes `Arrive(NodeKey? page, HistoryEntry entry)`; `IBrowserPage`'s three history members become `IBrowserHistory`, with `LeaveTheSheetEntryOfAReloadAsync` named in the style of its neighbours (`LeaveReloadedSheetEntryAsync`). The adapter's latch stays.
- Effort: S to M. Protected: yes (`Device`, `Phone` and `RecordingBrowserPage` call `ShowFocus` and `IBrowserPage`).
- Status: Done in da39601: `SheetHistory.Arrive` (answering `SheetArrival`) next to `Step`; `OutlineScreen.Arrive(NodeKey? page, HistoryEntry entry)`; `IBrowserHistory` holds the four history members (`GoBackAsync` with them), `LeaveReloadedSheetEntryAsync`; `BrowserPage` stays one instance behind both interfaces, so its latch is shared. Protected helpers changed: `Device*` call `Arrive`, `RecordingBrowserPage` implements `IBrowserHistory`.

## Line findings

**L1 · `src/ThoughtTree.Client.App/Outline/ScreenState.cs:39, 41`**
- What: `Edits(node)` and `ItemOf(node)` both spell `this.Line is { } line && line.Key == node`.
- Fix: `ItemOf` reads `this.Edits(node) ? this.Line!.Item : node.ToItem()`, or `Line` answers `ItemOf(node)` itself.
- Effort: S. Protected: no.
- Status: Done in e3c3767: `EditedLine.ItemAt(node)`, asked by both `Edits` and `ItemOf`.

**L2 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:258-284`, `Focus/FocusTrail.cs:21`**
- What: `PagesAbove` returns `int?` with three meanings (`null` not open, `0` the current page, `n` pages above); `ShowFocusOn` handles `case 0`, and `LeavePages` checks `count == 0` again.
- Fix: drop one of the two zero checks; better, `PagesAbove` answers a small closed type (`NotOpen`, `Current`, `Above(count)`).
- Effort: S. Protected: no.
- Status: Done in e3c3767: `ShowFocusOn` drops its `case 0`; the closed type was not added, as one zero check is left.

**L3 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:209-220`**
- What: `StartCapture` must read `this.state.Line?.SavedItem` before `End`, then clear the message with `this.context.Show(null)`, then start; the order is the rule (sign 11).
- Fix: with D1, `Browsing.Capture(...)` takes the item to return to from the state before ending, and starting a capture clears the message in one place.
- Effort: S. Protected: no.
- Status: Done in 2f77a41: `ScreenState.StartCapture(inbox, context)` reads the item to return to before it ends the mode; `Browsing.OpenCaptureSheet` clears the message.

**L4 · `src/ThoughtTree.Client.App/Outline/LineState.cs:44-51`**
- What: `Backspace` computes the outdented place twice (once to test, once in `Outdent`) and asks `this.Edited.SavedItem is null` to mean "an empty new line".
- Fix: `if (this.PlaceAfter(...) is { } place) return this.MovedTo(place, context);`; `EditedLine` answers `IsEmptyNewLine()`.
- Effort: S. Protected: no.
- Status: Done in e3c3767.

**L5 · `src/ThoughtTree.Client.App/Outline/EditedLine.cs:18-20`**
- What: `Moves` is a public `init` counter, and `Key` formats `"{item}/{moves}"` so that a moved line gets a new node key; why a move changes the key is not visible.
- Fix: one `NodeKey.OfMovedLine(item, moves)` (or `NodeKey.Of(item).After(moves)`) in `NodeKey`, named after the reason (the row is rendered anew after a move), and `Moves` `private init`.
- Effort: S. Protected: no.
- Status: Done in e3c3767: `NodeKey.OfMovedLine(item, moves)`, `Moves` private.

**L6 · `src/ThoughtTree.Client.App/Outline/OutlineNodes.cs:12-16`**
- What: a private `enum Sheet { Outline, Capture }`, while `HistoryEntry.Sheet` means the capture sheet: `Sheet.Outline` reads as a contradiction.
- Fix: `Listing { Outline, CaptureSheet }`.
- Effort: S. Protected: no.
- Status: Done in e3c3767.

**L7 · `src/ThoughtTree.Client.App/Outline/OutlineNodes.cs:50-52`**
- What: a ternary that builds and deconstructs a three-value tuple (key, title, node state) across two lines.
- Fix: two small methods, `EditedNode(line, item, ...)` and `ShownNode(item, ...)`.
- Effort: S. Protected: no.
- Status: Done in e3c3767: the two cases build the node directly, with `StateOf(item)` for the selection, instead of two methods.

**L8 · `src/ThoughtTree.Client.App/Focus/WritingInFocus.cs:41-61`**
- What: `TurnHeadingsIntoItems` and `KeepAsOneNote` are the same six lines except one call.
- Fix: one private `Answer(Action<AskedPaste> answer, ScreenContext context)`; with D4.
- Effort: S. Protected: no.
- Status: Done in e934631 (`Answer(Action<PendingPaste.Asked>)`).

**L9 · `src/ThoughtTree.Client.App/Outline/ScreenState.cs:89-111`**
- What: of 27 virtual commands, 24 ignore the call by default; `StartWriting`, `CancelTitle` and `WriteNote` act in every mode (the last two on the Focus trail while browsing, editing or capturing). Nothing says which modes need that.
- Fix: name the modes: the default ignores, and `Browsing` (the Focus page shown without writing) overrides `CancelTitle` and `WriteNote`; or a name that says it, as `WriteNoteOutsideWriting`.
- Effort: S. Protected: no.
- Status: Not done: overriding `CancelTitle` and `WriteNote` only in `Browsing` would drop a note or title typed on the Focus page while a line is edited or the sheet is open, which no spec rules out, and `WriteNoteOutsideWriting` would misname the override in `WritingInFocus`; a design question for a later review rather than a rename.

**L10 · `src/ThoughtTree.Client/Outline/OutlinePage.razor.cs:73`**
- What: `private static void Act(Action action) => action();` is passed as `OnAction` to four children; its purpose, that the page renders again after a child's action, is invisible.
- Fix: `RunAndRender` (or `ActAndRender`).
- Effort: S. Protected: no.
- Status: Done in e3c3767 (`RunAndRender`).

**L11 · `src/ThoughtTree.Domain/Outline/Tree.cs:62, 109, 122`**
- What: public `ChildrenOf` only forwards to private `LiveChildrenInboxLast`; the private name tells what the public one does not.
- Fix: one method: the body under `ChildrenOf` (live children, as decided by D6), and `AboveInboxLast` calls `ChildrenOf`.
- Effort: S. Protected: no.
- Status: Done in e3c3767.

**L12 · `src/ThoughtTree.Domain/Outline/TreeBuilder.cs:49, 51, 53`**
- What: `SetLifecycle(Lifecycle newLifecycle)` next to `MarkInbox(ItemId item)` and `SetItem(Item item)`: the parameter name differs from its neighbours without need (`this.` already tells the field apart).
- Fix: `SetLifecycle(Lifecycle lifecycle)`.
- Effort: S. Protected: no.
- Status: Done in e3c3767.

**L13 · `src/ThoughtTree.Domain/Outline/Events.cs:38-39`**
- What: `TreeInboxSet` (`tree.inbox-set`) derives from `ItemEvent`, while `TreeLifecycleChanged`, added beside it, derives from `TreeEvent`; the reader wonders which base a tree event takes.
- Fix: keep the base, which gives the unknown-item check of `Projection.Apply` for free, and rename the base after what it holds (`EventAboutItem`), or keep both names and move `TreeInboxSet` next to `TreeLifecycleChanged` with the other tree events.
- Effort: S. Protected: no.
- Status: Not done: `TreeInboxSet` already stands next to `TreeLifecycleChanged`, and renaming `ItemEvent` touches every event type and the event specs for a naming question; kept out of this restructuring.

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `Client.App.Specs/Capture/ClosingTheCaptureSheetSpecs.cs:163`, `Support/DeviceCapture.cs:23`**
- What: `D_87_Arriving_at_the_sheets_own_entry_while_capturing_keeps_the_sheet_open` sits in the class about closing though nothing closes, and its When ("the browser arrives at the sheet's own history entry") calls `GoForwardToTheSheet`, which is not a forward here.
- Fix: helper `ArriveAtTheSheetEntry`, `GoForwardToTheSheet` built on it; the scenario in a class named after its When (`ArrivingAtTheSheetEntrySpecs`).
- Effort: S. Protected: yes.
- Status: Done in 7e00622: `ArriveAtTheSheetEntry`, `GoForwardToTheSheet` built on it; the scenario in `ArrivingAtTheSheetEntrySpecs`.

**S2 · `Client.Specs/Capture/ClosingTheCaptureSheetScreenSpecs.cs:42, 138, 166`**
- What: `D_203_Going_forward_after_back_closed_the_sheet_opens_an_empty_sheet` (When: forward) and `D_203_A_reload_on_the_sheets_entry_opens_no_sheet` (When: reload) are in the class about closing. `D_87_The_devices_back_closes_the_sheet_on_a_Focus_page_and_the_page_stays` chains two commands: 📥 with typing (Then: the sheet stays open) and back.
- Fix: the forward and reload scenarios into the class of their When (for example `GoingForwardScreenSpecs`, `ReloadingScreenSpecs`); "after 📥 the sheet stays open" its own scenario in `CapturingScreenSpecs`.
- Effort: S. Protected: yes.
- Status: Done in 7e00622: `GoingForwardScreenSpecs`, `ReloadingScreenSpecs`; the back scenario sets up the typed sheet in its Given, and its first Then is the new scenario `D_87_On_a_Focus_page_the_capture_sheet_stays_open_while_the_user_types` in `CapturingScreenSpecs`.

**S3 · `Client.App.Specs/Support/DeviceCapture.cs:21-36`, `DeviceFocus.cs:36, 57-62`, `DeviceHistory.cs`**
- What: the history helpers sit in three files: `GoBack` and `CurrentPage` in `DeviceFocus`, `GoForwardToThePageOf` in `DeviceHistory`, `GoBackFromTheSheet`, `GoForwardToTheSheet` and `ArriveAt` in `DeviceCapture`.
- Fix: all in `DeviceHistory`.
- Effort: S. Protected: yes.
- Status: Done in 7e00622.

**S4 · `Client.App.Specs/Focus/LeavingFocusSpecs.cs:34`**
- What: `D_87_Going_back_from_Focus_while_capturing_closes_the_sheet_and_keeps_the_typed_text` was the interim rule of #62. Since #63 a real back closes the sheet first; the scenario's `GoBack` is now a page change while capturing, a path its title no longer names. #63's design note left the rename "an owner card, not planned"; no card was raised.
- Fix: rename to `D_87_Leaving_a_Focus_page_while_capturing_closes_the_sheet_and_keeps_the_typed_text` with the When "the page changes while the sheet is open".
- Effort: S. Protected: yes.
- Status: Done in 7e00622.

**S5 · `Domain.Specs/Outline/TreeText.cs:25`**
- What: `tree.Find(id)!` where `tree.Get(id)` exists and says the same without the `!`.
- Fix: `tree.Get(id)`.
- Effort: S. Protected: yes.
- Status: Done in 7e00622.

**S6 · `Domain.Specs/Outline/ArchivingSpecs.cs` (all 7 scenarios)**
- What: every When is "the tree is rebuilt", so by AGENTS.md section 4a the scenarios belong in `ProjectorSpecs`; the class is named after the feature instead. The rule cannot hold for replay specs (card R5).
- Fix: none until R5 is decided; then either keep (b, c) or move (a).
- Effort: S. Protected: yes.
- Status: No change, by R5 (b): the class is named after the behaviour its scenarios share, and the When rule holds only for command specs.

## Overlap with earlier reviews

| Finding | Known as | Proposed check from now on |
| --- | --- | --- |
| S1, S2, S6 (scenario in the class of another When) | `2026-12-05-slice-1-outline.md`, S2; `2026-12-07-focus-with-note.md`, S1; `2026-12-09-tutorial-tree-font-and-note-line.md`, S1 | no check can read a step; card R5 changes the rule instead |
| S1 (a helper whose name says another action than its step) | `2026-12-09-tutorial-tree-font-and-note-line.md`, S2, S3, S13 | none; the reviewer brief's line "read each Given and When step against the helper it calls" stays |

New kinds a check can catch:
- D4: extend `StateSwitchRules` to `is` and `is not` type patterns naming a case of a closed record, and to `==` or `!=` with one of its static values; and fail an abstract record in `src/` whose derived records are all sealed in one project but that lacks a `private protected` constructor.
- D1 (a dropped state): an architecture rule that fails an expression statement in `src/` whose call returns a record declared in `src/` (the result of a pure-looking member dropped).

## Rules (AGENTS.md against this work)

What helped here: D1's design note made the state type and its impossible states explicit, and the design reviewer caught two real changes in #68 (`TreeText`, `ChildrenOf` of a hidden item). The architecture rules held the line findings small: none of the 24 findings breaks a checked rule. What slowed: the three design notes are 17 to 21 bullets of up to 150 words each against a limit of 30 lines; #68's note became a log of statuses and in-session ADR-035 approvals; two owner decisions in #62 and #63 are each recorded in a note, `docs/ux-concept.md` and a review card.

**Card R1: when a design note is needed (ADR-097)**
- (a) As now: a note and a design review before the first spec of every item that adds behaviour or state. Keeps the early check; costs a commit, a reviewer session and often an owner round-trip per item.
- (b) A note only when the item adds a type, a stored or synced state, an event, or crosses signs 1 to 3; otherwise one line in the pull request. Fewer steps for small items; risk: a design drift in a small item is found only by the clean-code review.
- (c) No separate design reviewer: the worker writes the note, and the clean-code review checks the drift afterwards. Fastest; risk: a wrong design is built before anyone else reads it.
- Needs an ADR-097 amendment (owner's).
- **Decided by the owner, 2026-12-13: (b).** Drafted as ADR-098 (amends ADR-097), accepted by the owner 2026-12-13; `docs/design/README.md`, AGENTS.md section 4 and `.claude/commands/coordinator.md` follow it and name it.

**Card R2: approving changes to specs on `main` (ADR-035)**
- (a) As now: the owner approves each protected change in the worker's session before it is made. Safest; the approvals in #68 filled a paragraph of its design note.
- (b) The owner's review of the pull request is the approval for spec changes that its description lists; the agent stops asking in the session. The reference model, `tests/data/**` and `*.verified.*` stay as now. Less administration; risk: a change the description does not list slips through unless the reviewer reads the diff.
- Needs an ADR-035 amendment (owner's).
- **Decided by the owner, 2026-12-13: (b),** with the pull request description listing each spec on `main` that changed and how; the reference model, stored data and snapshots stay as they are. Drafted as ADR-099 (amends ADR-035), accepted by the owner 2026-12-13; AGENTS.md section 3, `docs/architecture.md` section 8, `.claude/commands/coordinator.md` and the pull request template (section "Specs on main that changed") follow it.

**Card R3: rules that a check already enforces (AGENTS.md section 4b)**
- (a) As now: each rule spelled out in full next to its check (the state rule is 15 sentences).
- (b) Each checked rule shortened to its trigger, one line and the check's name; the check's failure message carries the detail. AGENTS.md about a third shorter; risk: an agent learns a detail from a failing build, one loop later.
- **Decided by the owner, 2026-12-13: (a).** No change.

**Card R4: the same rule in two places**
- Section 3 ("Never change or delete a spec in `tests/specify/**` that is on `main` ... Inside an unmerged pull request ...") and the last bullets of section 4a ("Add specs freely; never edit or delete an existing spec ...") say the same.
- (a) Keep both. (b) Keep section 3 only, 4a points to it. Risk of (b): none found.
- **Decided by the owner, 2026-12-13:** the end of section 4a keeps "Add specs freely" and points to section 3 for changing a spec on `main`. Done.

**Card R5: "Put a scenario in the class named after what its When step does" (section 4a)**
- (a) As now. Domain replay specs (every When "the tree is rebuilt", S6) cannot follow it; the finding keeps returning (overlap table).
- (b) The class is named after the behaviour its scenarios share (the feature or command, a glossary word); the When rule only for command specs in Client.App and Client. Fewer findings; risk: classes grow by feature.
- (c) Drop the rule; feature folders and glossary names already place a spec. Simplest; risk: a scenario lands in a loosely related class.
- **Decided by the owner, 2026-12-13: (b).** AGENTS.md section 4a and the clean-code review prompt changed; no check enforced the old wording.

**Card R6: one clean-code review per merged pull request (section 4)**
- (a) As now: the coordinator asks after each merged pull request that changes `src/**`. One question per merge.
- (b) The coordinator asks once per batch (for example every three such pull requests, or when the owner asks), as this review did for four. Fewer questions; risk: a pattern spreads across a batch before a review names it.
- **Decided by the owner, 2026-12-13: (a).** No change.
