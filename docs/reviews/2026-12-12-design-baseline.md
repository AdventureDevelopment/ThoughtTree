# Design baseline of the code base (2026-12-12)

TL;DR: the Domain is in good shape; the design debt sits in the screen state of Client.App. `OutlineScreen` carries 7 mutable fields next to three stateful helpers, and nothing keeps their combinations valid: a capture sheet without an edited line and a Focus page over a still edited outline line are both reachable on `main` (run, not only read). The smallest high-value step is one end-of-line path (D2, S); the large one is one state type for what the screen is doing (D1, item, card A). 21 warning signs found, 16 of them real after judgement, all marked known; 7 design findings; 4 cards, card C among them. The owner decided the 4 cards on 2026-12-12 (marked at each card): D1 now as its own queue entry with D2 to D5 and card C in it, the capture sheet's own history entry, and `SizeRules` counting partial types whole. D1 to D5 and card C are done by the queue item D1 (2026-12-12).

## How the review ran

- One read-only reviewer that did not write the code. Read AGENTS.md (section 4b with the state-type rule as worded 2026-12-10), ADR-097, `docs/design/README.md` and the design step of `.claude/commands/clean-code-review.md`; read every type under `src/` of `main` at `8e1f56d`, and the spec helpers (`Support/` of the spec projects, `tests/support`), whole for Client.App and the helpers, by members for the rest.
- Cheap signs (1 to 3, 7): `python3 -I eng/measure/measure_types.py --at origin/main <every .cs under src/>` and the same with `--scope tests/` for the spec helpers, after `git fetch --unshallow` (full history). The script counts one partial declaration per file; the totals of the partial helpers `Phone` and `Device` were added by hand (`wc -l`).
- Signs 4 to 6 and 8 to 14 by reading. Sign 4 (WMC, TCC, ATFD) has no tool; it is not given a number, signs 5 and 6 stand in for it.
- Two suspected impossible states were confirmed with a throwaway console program in the reviewer's scratch folder that drives the public `OutlineScreen` (not committed, no file of the repository changed). Each finding says whether it was run or read.
- Findings were formed first; then the earlier files in `docs/reviews/` were read, and repeats are marked "known (file, id)".
- Effort: S = under an hour, M = a few hours, L = a day or more, item = its own queue entry. Line numbers are those of `8e1f56d`.

## Starting measurement

Every sign below is **known** from this date: a later design note counts only a new sign or a growing value. "Real" is the reviewer's judgement (a measured sign can be a false alarm, ADR-097: a sign warns). Types not listed showed no sign (full table: the command above).

| Type | Sign | Measured | Threshold | Real | Status |
| --- | --- | --- | --- | --- | --- |
| `OutlineScreen` (Client.App) | 1 lines | 387 / 400 | 320 (80 %) | yes | known |
| `OutlineScreen` | 2 fields not readonly | 7 | 5 | yes | known |
| `OutlineScreen` | 3 public members | 59 | 25 | yes | known |
| `OutlineScreen` | 7 divergent change | last 4 merges under `src/` in a row (#52, #53, #58, #59) | 3 | yes: #52 and #53 are features, #58 and #59 restructurings | known |
| `OutlineScreen` | 5 cohesion without hub fields | 5 groups: selection, More menu, item menu, capture (`capture`, `message`), return scroll | 2 | yes | known |
| `OutlineScreen` | 6 callers' view | `OutlinePage`, `OutlineLine`, `FocusPage`, `CaptureSheet`, `EditingToolbar` use disjoint subsets | disjoint | yes | known |
| `OutlineScreen` | 8 repeated switches | "is a line edited" read in 6 members (`Mode`, `KeyboardNode`, `KeyboardTarget`, `SelectedWhileBrowsing`, `Select`, `CloseEndedCapture`); `capture` in 4 | 3 | yes | known |
| `OutlineScreen` | 9 middle man | 17 of 59 members only pass on | 1/3 | no (29 %, near) | known |
| `OutlineScreen` | 11 temporal coupling | `PressEnter`/`ReleaseEnter`, `ScrollToRestore`/`ScrollRestored` | judged | yes | known |
| `OutlineScreen` | 14 impossible combinations | see D1 | judged | yes (run) | known |
| `LineEditor` (Client.App) | 8 repeated switches | the scope's questions read in 5 members (`Backspace`, `Cancel`, `Reorder`, `PlaceAfter`, `Save`) | 3 | yes | known |
| `LineEditor` | 11 temporal coupling | `TabFromTitleField` then `Leave` (`nextFieldExit`) | judged | yes | known |
| `LineEditor` | 14 impossible combinations | `scope` set while `Line` is null | judged | yes (read) | known |
| `CaptureSession` (Client.App) | 7 divergent change | last 3 merges in a row (#53, #58, #59) | 3 | no: #58 and #59 are restructurings | known |
| `CaptureSession` | 5 cohesion | 2 groups: the line rules (`Allows`, three questions) and the session record (`Keep`, `Holds`, `Close`) | 2 | yes | known |
| `FocusTrail` (Client.App) | 14 impossible combinations | `PendingPaste.Expected` or `AskedPaste` while `Writing` is `Title` or `Nothing` | judged | small (read; guarded by `SaveWriting`) | known |
| `OutlineTexts` (Client) | 3, 7 | 33 public; last 3 merges | 25; 3 | no: a texts class grows with each text by design | known |
| `TestIds` (Client) | 3 | 32 public | 25 | no: one constant per test id by design | known |
| `Phone` (Client.Specs helper, partial) | 1, 3, 6 | 336 / 400 in `Phone.cs`; 1,079 lines in 8 partial files; 34 public in `Phone.cs`, 210 in all | 320; 25 | yes | known |
| `Device` (Client.App.Specs helper, partial) | 3 | 36 in `Device.cs`, 27 in `DeviceFocus.cs`; 337 lines and 86 public in 5 partial files | 25 | yes, by area | known |
| `OutlinePageScripts` (Client.Specs helper) | 3 | 40 public | 25 | no: one call per page script by design | known |

No sign in the Domain (`Tree` 168, `TreeBuilder` 185, `Projection` 108, `Projector` 97 lines; no state outside immutable records and the builder) or in the Client components (their mutable fields are `ElementReference`s).

## Design findings

**D1 · `OutlineScreen`, `LineEditor`, `FocusTrail`, `KeyboardTarget`, `ScreenMode` · one state for what the screen is doing**
- What: what the screen is doing is spread over `selected`, `enterPressedOn`, `more`, `itemMenu`, `scrollToRestore`, `capture`, `message` and the state inside `LineEditor` (`Line`, `scope`, `nextFieldExit`), `FocusTrail` (`pages`, each page's `Writing` and `Paste`) and `Navigator` (`Collapsed`). `ScreenMode` and `KeyboardTarget` are computed from four of them. Combinations that should not exist can be represented, and some are reachable:
  - a capture session without an edited line: start capture on a Focus page, type, press the device's back; `LeavePages` saves the line, `capture` stays, `Mode` is `Capturing`, the sheet shows no new line and the keyboard node is an outline row behind it (run);
  - a Focus page over an edited outline line: edit a title, go forward in the browser to another item's page; `ShowFocusOn` saves the written note but not the line, so `Mode` is `Editing` and the editing toolbar and `KeyboardTarget.Title` point to a row that is not on screen (run);
  - the More menu and the item menu open together, and an open item menu follows `Tap` to another row (run through `OutlineScreen`; on screen the menus' backdrop keeps the tap away);
  - `KeyboardTarget`'s arm `(ItemMenu.Open, { })` handles "item menu open while a line is edited", a state no command means to make.
- Why: AGENTS.md section 4b (owner, 2026-12-10): values that exclude each other are one dimension and share one state type. Browsing with a selection, the More menu, the item menu, editing a line (in the outline or the capture sheet) and writing in Focus exclude each other; each new command must know which fields to reset, which is the cause ADR-097's why line names. The capture feature changed at least 9 existing members of `OutlineScreen` (#53); the next features of the queue ("Notes: `##` moves the rest into the note", "Capture: back where the user was", "Capture: the rest of the sheet", Undo) land on the same fields.
- Smallest restructuring: one immutable state type in Client.App, e.g. `Interaction` with the cases `Browsing(selected, menu: none | More(highlight) | Item)`, `Editing(line, scope)` and `Writing(field, paste)`, its transitions as methods that return the next state; `OutlineScreen` holds that one field next to the trail of Focus pages and the collapsed items, and `ScreenMode`, `KeyboardTarget`, `KeyboardNode` are switches on it. The one-shot latches of D5 become data of the case they belong to.
- Size: item (L). Guarded by the 29 spec classes of `Client.App.Specs` (Outline, Capture, Focus); the two run states above have no spec, so a restructuring adds them first (ADR-097). Decision: card A.
- Status: Done by the queue item "D1: one state type for what the outline screen does" (`claude/d1-screen-state-71613`): `ScreenState`, a closed record with one case per mode (`Browsing`, `MoreMenuOpen`, `ItemMenuOpen`, `EditingLine`, `CapturingLine`, `WritingInFocus`); `OutlineScreen` holds it beside the Focus trail and the collapsed items; the two run states have specs (`LeavingFocusSpecs`, `GoingForwardSpecs`); `StateSwitchRules` fails on a switch that names a value of a closed record. One combination stays representable, guarded by one page-change path: a line not on the current page.

**D2 · `OutlineScreen` · one path that ends the edited line**
- What: ending the line is written seven ways: `SaveOpenFields` (line, then written note), `StartWriting` (line only), `StartCapture` (line, then note, keeps the result), `CloseCapture` (line, then close capture), `LeavePages` (line, then the trail saves the note), `CollapseAll` and `ExpandAll` (line only); `ShowFocusOn` saves only the note. The capture closes after `Done`, `Leave`, `Cancel` and `CloseCapture` (`CloseEndedCapture`), but not after the other paths that end the line, which is how both run states of D1 arise.
- Why: the save order and its side effects (close an ended capture, move the selection) are a rule of the screen, not of each command; a new command picks one of seven variants by copying.
- Smallest restructuring: one private `EndEditing()` that saves the line and closes an ended capture, called by every path that ends the line, `ShowFocusOn` included; `SaveOpenFields` built on it. Closing the sheet on a page change is a behaviour change (card B), so a pure restructuring keeps the behaviour of `main` and only gathers the paths.
- Size: S. Guarded by `CapturingSpecs`, `ClosingTheCaptureSheetSpecs`, `LeavingFocusSpecs`, `FocusingSpecs`, `ChoosingInMoreSpecs`.
- Status: Done by the queue item "D1: one state type for what the outline screen does" (`claude/d1-screen-state-71613`): every path that ends the line calls the mode's `End`; a capture ending there shows its message; a page change ends the line first (the closing of the sheet on a page change is the owner's interim decision of 2026-12-12, card B).

**D3 · `LineEditor`, `ILineScope`, `OutlineScope`, `CaptureSession` · the scope outlives its line**
- What: `scope` and `Line` are two fields; after a capture ends, `scope` still holds the closed `CaptureSession` until the next `Start`. `Cancel` asks `KeepsTextOnCancel()` before it checks that a line exists. The three questions `AllowsReordering`, `ClosesEmptyLine` and `KeepsTextOnCancel` are constants of each scope, read in five members (sign 8).
- Why: a field that is valid only while another is set is one dimension in two fields (AGENTS.md section 4b); a reader of `Cancel` must check that the stale scope does no harm.
- Smallest restructuring: the edited line carries its scope (`EditedLine` gets the scope, or `LineEditor` holds one nullable pair), so no scope exists without a line. The form of the three questions is card C.
- Size: S. Guarded by `CancellingSpecs`, `MovingSpecs`, `EditingSpecs`, `CapturingSpecs`.
- Status: Done by the queue item "D1: one state type for what the outline screen does" (`claude/d1-screen-state-71613`): the line is data of `EditingLine` and `CapturingLine`, so no rule exists without its line; `LineEditor` and `ILineScope` are gone.

**D4 · `CaptureSession` · two reasons to change**
- What: one class is both the line rules of the capture sheet (`ILineScope`: the place stays in the inbox, no reordering, an empty line stays, Cancel keeps the text) and the session's record (inbox, the item to return to, the captured items, the message on close). The two halves share only `Inbox`.
- Why: "Capture: back where the user was" changes the record, "Capture: the rest of the sheet" the line rules; both would edit one type.
- Smallest restructuring: split the line rules (a scope that knows the inbox) from the session record; `OutlineScreen` keeps the record, `LineEditor` the scope. With D3 and card C.
- Size: S. Guarded by `CapturingSpecs`, `ClosingTheCaptureSheetSpecs`.
- Status: Done by the queue item "D1: one state type for what the outline screen does" (`claude/d1-screen-state-71613`): `CaptureSession` is the immutable record of the capture; the line rules are members of `CapturingLine`.

**D5 · `OutlineScreen`, `LineEditor`, `OutlinePage` · one-shot latches between browser events**
- What: three fields hold a fact between two browser events and work only in that order: `enterPressedOn` (key down, then key up opens the line), `nextFieldExit` (Tab's key down, then the field's blur), `scrollToRestore` (leaving the last Focus page, then the page's next render calls `ScrollRestored`).
- Why: temporal coupling (sign 11); each latch is valid only in one state of D1 (Browsing, Editing, back on the outline) but is stored for all of them.
- Smallest restructuring: with D1, each latch becomes data of its state case; without D1, nothing smaller removes the coupling. Known in part: (2026-12-06-editing-state-and-top-bar-fixes.md, A2) for `nextFieldExit`.
- Size: S, inside D1.
- Status: Done by the queue item "D1: one state type for what the outline screen does" (`claude/d1-screen-state-71613`): `enterPressedOn` and `scrollToRestore` are data of `Browsing`, `nextFieldExit` of the line cases.

**D6 · `Tree.ChildrenOf` and its readers in Client.App · archived items are not filtered**
- What: `Tree.ChildrenOf` returns archived items; only `VisibleOutline` and `Name` filter by `Lifecycle`. `OutlineNodes`, `CollapsedItems.ShownUnder`, `Navigator`, `AddHerePlace` and the moves of `OutlineCommands` read `ChildrenOf` directly.
- Why: no command emits `ItemDeleted` yet, so nothing shows; the first feature that archives (or Undo of a create) must change five readers, or archived items are shown, selected and used as move targets (read).
- Smallest restructuring: one Domain query for the live children (or `ChildrenOf` live only, with the full list kept for the projection), before the first feature that archives.
- Size: S to M. Guarded by the Domain specs and properties of the projection.

**D7 · `Phone`, `Device` (spec helpers) · one driver per screen, split by file only**
- What: `Phone` is one partial class of 1,079 lines in 8 files with 210 public members; `Device` one of 337 lines in 5 files. Each spec class uses the part of its feature (sign 6). `SizeRules` and the measuring script count each partial declaration, so the type passes a 400-line limit it exceeds 2.7 times.
- Why: the split by file reads as a split by concern, but every part shares one page and one error list, and every new feature adds to the same type. Known in part: (2026-12-09-tutorial-tree-font-and-note-line.md, S7 to S10), partly done by "Refactor OutlinePage and OutlinePageScripts".
- Smallest restructuring: one small driver per area (bars, marks, Focus, capture, More) that the phone hands out, sharing the page; protected (ADR-035). How the size sign counts partials: card D.
- Size: M. Protected: yes.

## Line findings

None outside the design findings above; the line findings of this scope are in the earlier reviews.

## Ranking of restructurings (value against risk)

1. D2: one end-of-line path (S, low risk, guarded; removes the cause of both reachable states once card B decides the behaviour).
2. D3 with card C: the scope travels with its line (S, low risk).
3. D4: split the capture's line rules from its record (S; before "Capture: back where the user was" and "Capture: the rest of the sheet").
4. D1 with D5: one state for what the screen is doing (item, highest value, highest risk; after D2 to D4 it starts from a smaller `OutlineScreen`; card A).
5. D7: drivers per area for the spec helpers (M, protected; with the next UI feature that adds to `Phone`).
6. D6: live children in one query (S to M; before the first feature that archives).

## Cards for the owner

**Card A: when the screen gets one state type (D1)**
- (a) Now, as its own queue item before the next features. Consequence: the next features start on a screen whose states exclude each other by type; `OutlineScreen`, `LineEditor`, `KeyboardTarget`, `ScreenMode` and the specs' helpers change. Risk: L; touches every command of the screen; the two reachable states need specs first.
- (b) D2 to D4 now (S each); D1 only through "restructure first" when a feature's design note shows it growing. Consequence: small, guarded steps; the representable combinations stay. Risk: each feature that adds a mode keeps adding resets by hand, and the design reviewer must catch it each time.
- (c) Keep it as it is; the design notes count signs against this baseline. Consequence: no restructuring cost. Risk: the two reachable states stay; `OutlineScreen` is at 387 of 400 lines, so the next feature that adds to it hits `SizeRules`.
- **Decision (owner, 2026-12-12):** (a), D1 now as its own queue entry; specs first for the two reachable states; D2 to D4 fold into it where they fit; its design note decides between records and an enum, and whether `StateSwitchRules` is extended.

**Card B: the device's back while the capture sheet is open (D2)**
D-87 and D-203 name the device's back as one way to close the sheet. On the outline it does nothing (the sheet adds no history entry); on a Focus page it leaves the page and leaves the sheet open without a line (run).
- (a) Fix with D2: leaving a page ends the line and closes an ended capture. Consequence: the sheet closes as Close does, with its message; D2 is then a change of behaviour with a new spec, not a pure restructuring. Risk: back still does nothing on the outline, so D-87 holds only in part.
- (b) Give the sheet its own history entry, so back closes it on every page. Consequence: D-87 holds everywhere; needs `IBrowserPage` and a UI spec. Risk: a new browser behaviour (history entries) to keep in step with Focus pages' addresses.
- (c) Leave it to the queue item "Capture: the rest of the sheet". Consequence: no change now. Risk: the reachable state stays until then.
- **Decision (owner, 2026-12-12):** (b), the sheet gets its own browser history entry, so the device's back closes it on every page (D-87 everywhere), through `IBrowserPage` with a UI spec, kept in step with the addresses of Focus pages.
- Status: Done by the queue item "The capture sheet's own browser history entry" (`claude/capture-history-88351`, design note `docs/design/2026-12-12-capture-history.md`): back closes the sheet and the page stays; forward after that opens an empty sheet (owner, 2026-12-12, amends D-203); D1's interim rule stays as the arrival at a page entry while capturing.

**Card C: `ILineScope`'s three `bool` questions (`AllowsReordering`, `ClosesEmptyLine`, `KeepsTextOnCancel`) (D3)**
On `main` each scope answers with constants (outline: true, true, false; capture: false, false, true); the three always move together.
- (a) They stay `bool` methods. Consequence: no change; AGENTS.md section 4b allows a question computed on demand as a `bool` method. Risk: they are not computed but fixed facts of the scope, which the rule for stored `bool`s covers; a further scope rule adds a fourth question and an `if` in `LineEditor`.
- (b) Three state types, one per dimension (for example `Reordering { Allowed, Blocked }`, `EmptyLine { Closes, Stays }`, `CancelledText { Discarded, Kept }`), switched without a catch-all. Consequence: the state rule of section 4b followed literally; a new value fails the build where it is not handled. Risk: three types for two scopes, and switches of two arms where an `if` stood; by the 2026-12-10 wording they may count as one dimension, since not every combination occurs.
- (c) One state type for the kind of sheet (`Outline`, `Capture`), and `LineEditor` switches on it. Consequence: matches the 2026-12-10 wording (values that move together are one dimension); `OutlineScope` goes away. Risk: sign 8, the same switch in three or more members of `LineEditor`; a third sheet (for example "More › Inbox") edits each of them.
- (d) No question at all: each scope does the step itself (`Cancel`, `Backspace on an empty line`, `Reorder` as methods of the scope that get what they need from the editor). Consequence: no `bool` and no switch; each scope's behaviour in one place. Risk: the scope needs a way to save, discard and move the line (callbacks or a wider interface), and the editing rules are spread over three types.
- **Decision (owner, 2026-12-12):** goes into D1's design note, together with the owner's question whether `LineEditor` becomes "dumb": text and caret only, it reports key events, the modes of D1 decide, `ILineScope` goes, and one small handler per mode keeps `OutlineScreen` from growing.
- Status: Done by the queue item "D1: one state type for what the outline screen does" (`claude/d1-screen-state-71613`): option (d); each line case does Cancel, Backspace on an empty line, reordering and the allowed place itself; `LineEditor` is gone (the component keeps text and caret, the mode decides).

**Card D: how the size sign counts a partial type (D7)**
- (a) Sign 1 and the measuring script count a partial type as a whole. Consequence: `Phone` shows at 1,079 lines; design notes see the real size. Risk: a change to `eng/measure/measure_types.py`; only a report, nothing fails.
- (b) (a), and `SizeRules` also counts partial types whole and covers the spec helpers. Consequence: the 400-line limit holds for helpers too; `Phone` needs an entry in `eng/size-limits.txt` or a split. Risk: the branch check fails on main until D7 or an entry; protected paths.
- (c) Keep counting per declaration. Consequence: no change. Risk: a type can grow past the limit by adding partial files, unseen by every sign.
- **Decision (owner, 2026-12-12):** (b), `SizeRules` counts partial types whole and covers the spec helpers too; `Phone` is split or listed in `eng/size-limits.txt` with a review; the measuring script counts partial types whole too.
