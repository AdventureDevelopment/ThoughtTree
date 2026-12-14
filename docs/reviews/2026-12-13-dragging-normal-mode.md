# Clean-code review of #74 (dragging, normal mode), 2026-12-13

TL;DR: an independent review of the production code of #74 ("feat: drag a row to a new place by press and hold", `5e2d604`), with its specs and spec helpers. The design note held where it mattered: one `NodeState` dimension, a `Dragging` case of `ScreenState`, a closed `DragPosition`, a Domain rule for landing places that the specs cover zone by zone. What is left: the UI spec helper `Phone` (owner focus) is one partial class of 1,325 lines in 10 files that grows 100 to 200 lines per UI feature (card A); the move message does not go away "at the next action" as D-89 says (card B); the drag adapter's route differs from the note; the UI specs of dragging wait on the wall clock and leave rest, edge scrolling and the lifted look unchecked. 16 findings: 4 design, 6 line, 6 in specs and spec helpers (all 6 protected). Two cards for the owner (A, B), three rules cards (R1 to R3). Carried out on 2026-12-13 as the owner decided (section "Owner decisions"): 16 findings done, S3 without the floating row's position, S2 with the queue item "Allow browser callbacks in the adapters".

## How the review ran

- One reviewer session that did not build the code read AGENTS.md, `docs/adr/README.md`, `docs/design/README.md`, the design note `docs/design/2026-12-13-dragging.md` and the `Accepted` ADRs that matter most to the files in scope (ADR-027, 033, 034, 035, 039, 041, 042, 054, 063, 064, 066, 067, 097, 098, 099).
- Scope: the `src/**` changes of #74 and the specs and helpers that changed with it; every type that code touches read whole on `main` (`5e2d604`): `OutlineCommands`, `LandingZone`, `OutlineScreen`, `ScreenState`, `Browsing`, `Dragging`, `Landing`, `DragPosition`, `IDragTarget`, `ScreenMessage`, `CaptureMessage`, `MoveMessage`, `ScreenContext`, `NodeState`, `NodeKey`, `OutlineNodes`, `OutlinePage`, `OutlineLine`, `CapturedLine`, `DragGestures`, `IDragGestures`, `DragReport`, `DragReportEventArgs`, `EventHandlers`, `drag-gestures.js`, the drag rules of `app.css`; the helpers `Phone` (all 10 files), `OutlinePageScripts`, `drag.js`, `RecordingDragGestures`, `Device` and `DeviceDrag`. The docs, sketch and queue changes of #74 were context only.
- Step 1, design: signs 1 to 3 and 7 measured with `python3 -I eng/measure/measure_types.py --at origin/main` (shallow clone of 50 commits: sign 7 counts only those); the partial `Phone` counted by hand (`wc -l`, `grep`), since the script and `SizeRules` count one declaration per file. Step 2, lines: the code, specs and helpers #74 changed.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards (section "Overlap").
- No code was run or changed. "Protected" means the fix edits `tests/specify/**`, the reference model, `tests/data/**` or `docs/**` (ADR-035; spec changes on `main` listed in the pull request, ADR-099). Effort: S under an hour, M a few hours, L a day or more.

### Measurement (`origin/main` at `5e2d604`)

| Type | Lines / limit | Fields not readonly | Public members | Signs |
| --- | --- | --- | --- | --- |
| `OutlineScreen` | 258 / 400 | 1 | 63 | 3 (the components' one entry point, judged in D1's note) |
| `ScreenState` | 124 / 400 | 0 | 51 | 3 (one virtual member per command) |
| `Browsing` | 84 / 400 | 0 | 25 | 3, reached by #74 (the note says "no sign" at 24 -> 25) |
| `OutlineCommands` | 94 / 400 | 0 | 15 | none |
| `OutlineLine` (code-behind) | 175 / 400 | 3 | 4 | 8 by reading: five members and the markup switch on `NodeState` (D4) |
| `OutlinePage` (code-behind) | 138 / 400 | 2 | 1 | none |
| `Phone` (Client.Specs helper, partial, 10 files) | 1,325 in all; 378 in `Phone.cs` | 1 (`touchscreen`, new in #74) | 147 members, 83 of them assertions; 28 nested records | 1, 3, 6 (D1) |

Growth of `Phone` (`git show <merge>:<file> | wc -l` over its partial files): #29 152 lines in 1 file; #39 302; #43 706 in 3; #47 878 in 5; #53 1,062 in 7; #71 1,161 in 9; #74 1,325 in 10.

## Owner decisions (2026-12-13)

- Card A: (a), drivers per screen part held by the phone over a shared page core, each under 400 lines; misplaced members move first.
- Card B: (a), every command takes the "Moved to" and the capture message away, as D-89 says; the status announcement keeps working.
- Card R1: the pull request template is named in one bullet of AGENTS.md section 4 ("When you open a pull request"); the description bullet and CLAUDE.md point to it.
- Card R2: (b), the review bullet of AGENTS.md section 4 keeps its trigger and points to `.claude/commands/coordinator.md` and `.claude/commands/clean-code-review.md`; the steps only the bullet held (the exception for design findings of the effort "item", a returning kind becomes a check) moved into `coordinator.md`.
- Card R3: (b), section 4a says "`bbv.LambdaTale` on xUnit v2 [ADR-075], version in `Directory.Packages.props`".
- Event route (D2): no change in this pull request; the queue item "Allow browser callbacks in the adapters" (source #74) follows it.

## Refactoring order (value against risk)

1. L1, L3, L4, L5, L6: small `src` fixes (no protected path; S each; Domain part under the mutation tests).
2. D4: one look per node state in the Client (src only; S to M).
3. L2 with S1: one status message area, one test id, one assertion (src and helpers, protected; S).
4. S4, S5, S6: dead fakes, two spec names (protected; S each).
5. S2, then S3: the page clock for the drag timers, then the missing UI paths (protected; M).
6. D1 as card A decides, together with the queue item "Size of partial types" (protected; M to L).
7. D2: one line in the design note; D3 as card B decides (protected; S each).

## Design findings

**D1 · `Phone` (`tests/specify/ThoughtTree.Client.Specs/Support/Phone*.cs`, 10 files) · one driver for every screen part, split by file only**
- What: one `partial class` of 1,325 lines with 147 members, used by 22 spec classes, each using the part of its feature (sign 6). The files read as a split by concern, but they are one scope: every part shares `page`, `language`, `errors`, `OutlineIds`, `LookUntilAsync`, `NoItemWithTitle`. #74 shows the cost: `PhoneDrag` adds the helper's first mutable field (`touchscreen`, `PhoneDrag.cs:32`), and `Phone.CloseAsync` (`Phone.cs:232`) must now call `PhoneDrag`'s private `LetGoOfTheTouchscreenAsync`, an order between two files that no reader of either sees. Members sit outside their part: the frame waits every part uses live in `PhoneHost.cs:30-36`; the outline's scroll (`ScrollTheOutlineToTheEndAsync`, `OutlineScrollOffsetAsync`, the latter a public query that `PhoneDrag.cs:96` reads) in `PhoneFocus.cs:63-67`; the openers of other devices (`OpenNarrowAsync`, `OpenTabletAsync`, `OpenOnAsync`) in `PhoneBars.cs:20-33`; `SelectAsync`, `PasteAsync`, `ReloadAsync` and the browser's back and forward in `PhoneFocus.cs`. Private names of all ten files share one namespace (`Lifted`, `LandingAbove` and `Unmarked` in `PhoneDrag.cs:22-30` next to `Line`, `Mark`, `Note` elsewhere).
- Why: every UI feature adds 100 to 200 lines to the same type (growth table); the 400-line limit of AGENTS.md section 4b does not reach it, since `SizeRules` counts per declaration and covers `src/` only.
- Known: `2026-12-12-design-baseline.md`, D7 and card D (decided (b): `SizeRules` counts partial types whole and covers the helpers, `Phone` is split or listed; queue item "Size of partial types", not built). The baseline's order put D7 "with the next UI feature that adds to `Phone`"; #74 was that feature and added 164 lines.
- Fix: as card A decides; the misplaced members move first under every option.
- Effort: M (option a) to L (option b). Protected: yes.
- Status: Done in f0c7a08 as card A (a) decided: `Phone` holds one driver per screen part (`Bars`, `Capture`, `Drag`, `Focus`, `Fonts`, `Marks`, `Messages`, `More`, `Rows`) over the shared `PageCore`; `PageErrors` records the page's errors. The misplaced members moved first (frame waits and scroll queries to `PageCore`; the openers, `SelectAsync`, `PasteAsync`, `ReloadAsync`, back and forward to `Phone`; the status line to `PhoneMessages`), and `Phone.CloseAsync` lets go of the touchscreen through `phone.Drag`. Largest file: `Phone.cs`, 319 lines. Step texts unchanged; step bodies of 22 spec classes call the drivers. The queue item "Size of partial types" now says `Phone` needs no entry; its check is still to build.

**D2 · `DragGestures`, `drag-gestures.js`, `DragReportEventArgs`, `EventHandlers` · the adapter's route differs from the note, and lifting is confirmed by reading the DOM**
- What: the note says the adapter "reports through a `DotNetObjectReference`"; it reports through a custom Blazor DOM event (`dragreport`, registered in `ThoughtTree.Client.lib.module.js`), because `TestBuildRules` fails `[JSInvokable` anywhere in `src/`. The route is one-way, so after reporting `Lift` the script polls up to 10 frames for the class `lifted` on the row (`drag-gestures.js:65-76, 170-179`) to learn whether .NET lifted it (it refuses the inbox and Focus pages); the class name is a literal in `OutlineLine.razor.cs:96` and in the script's `liftedClass`.
- Why: a reader of the note looks for a callback; a reader of the script meets a poll whose reason is in neither file.
- Whether the event route should stay once "Allow browser callbacks in the adapters" (queue, owner) lands: the event route lets Blazor render after `OnDragReport` without `StateHasChanged`, and needs no reference whose lifetime the adapter owns; its cost is only the lift's answer. A callback for `Lift` that returns whether the row lifted would remove the poll and the shared class name; the other seven reports need no answer and can stay events. This is input for that item, not a card.
- Fix: one line in the note's "New types": "reports through the custom event `dragreport` (`TestBuildRules`); the lift is confirmed by the row's `lifted` class".
- Effort: S. Protected: yes (`docs/design/`).
- Status: Done: the note's "New types" line names the custom event and the `lifted` class. The event route stays (owner, 2026-12-13); the queue item "Allow browser callbacks in the adapters" follows this pull request. Done there: `TestBuildRules` allows `[JSInvokable` in `ThoughtTree.Client.Adapters` only, the lift answers the script through `DragLifting`, and the poll and the shared class name went; the other reports stay `dragreport` events.

**D3 · `Browsing.Lift`, `Browsing.OpenCaptureSheet`, `Dragging.Drop`, `ScreenContext.Show` · the move message does not go away at the next action**
- What: D-89 (owner, 2026-12-13) says the confirmation "goes away at the next action, like the capture message". Only two members take a message away: `Browsing.Lift` (`Browsing.cs:44`) and `Browsing.OpenCaptureSheet` (`Browsing.cs:79`). After a drop, a tap, an edit, Add here, More or Focus leave "Moved to ‘Ideas’" in the status area. The capture message behaves the same, so "like the capture message" and "at the next action" describe two different behaviours. The specs cover only the new lift (`LiftingSpecs.D_89_Holding_a_row_again_takes_the_message_of_the_last_drop_away`).
- Why: the decision and the code disagree; with "Undo" (queue), a stale "Moved to" carrying Undo could undo an older move.
- Fix: as card B decides.
- Effort: S to M. Protected: yes (specs).
- Status: Done in acf637a as card B (a) decided: `OutlineScreen` runs each command through `Act`, which takes the message away first; drop and closing the sheet then show theirs. Focus events, blur, the release of Enter, the scroll restore and arrivals at a history entry keep it, so the device's back that closes the sheet keeps its message (D-87). New scenarios in `TappingSpecs` and `KeyboardNavigationSpecs`; no capture spec needed a change. Screen readers: the message stays in the `role="status"` region until the next command, so it is announced as before; a command given before the reader speaks it may cut the announcement off, which no spec can check.

**D4 · `NodeState`, `OutlineLine`, `CapturedLine` · four new values add arms in six places**
- What: `NodeState` gained `Lifted`, `LandingAbove`, `LandingInside`, `LandingBelow` (one dimension, rightly: the note's alternative shows why). Each value is then handled in `OutlineLine.razor` (the case list), `IsSelected`, `ShowsMenuButton`, `AriaSelected`, `NodeClass` (`OutlineLine.razor.cs:77-100`) and `CapturedLine.razor:8-11`, which lists four states it never shows (the note: "never shown there"). Sign 8 was present before; #74 made it grow by arms only, as the note says.
- Why: the next state (sort mode's ticked row, D-88) edits the same six places; the capture sheet has to name drag states.
- Fix: one `NodeLook` per state in the Client (class, `aria-selected`, menu button) from one switch, read by `OutlineLine`; `CapturedLine` asks the node one question (`Node.IsEdited()` as a method, the form AGENTS.md section 4b allows) instead of switching over every state.
- Effort: S to M. Protected: no.
- Status: Done in 12be757: `NodeLook` (Client) maps each state to class, `aria-selected` and menu button from one switch; `OutlineLine` and `CapturedLine` ask `OutlineNode.IsEdited()`.

## Line findings

**L1 · `src/ThoughtTree.Domain/Outline/OutlineCommands.cs:19, 29`**
- What: `OutlineCommands.Landing(...)` returns a `Place?`, and its caller is the Client.App record `Landing`, in `Landing.On` (`Landing.cs:15`): two meanings of one word a line apart. `SiblingsWithout(tree, row, movingItem)` on line 29 lists the row's children, not its siblings.
- Why: the eye stops at "a `Landing` built from `Landing`" and at "siblings" of the row it lands inside.
- Fix: `OutlineCommands.LandingPlace(...)`; `ChildrenWithout(tree, parent, movingItem)` for the helper (it takes a parent in every call).
- Effort: S. Protected: no (the Domain specs call it: protected, listed under ADR-099).
- Status: Done in 3d0dae8: `LandingPlace`, `ChildrenWithout`; `LandingSpecs` call the new name (step bodies only).

**L2 · `src/ThoughtTree.Client/Outline/OutlinePage.razor:76-79`, `OutlinePage.razor.cs:50-52`, `ScreenMessage.cs:11`, `wwwroot/css/app.css:782-792`, `TestIds.cs:67-69`**
- What: the status area now shows the move message, but its classes are `capture-message-area` and `capture-message`. `MessageTestId` exists only to give each message its own test id. `ScreenMessage.Show<TShown>(captured, moved)` chooses a value per case, while `ScreenContext.Show(message)` displays one: one verb, two meanings.
- Why: names after the glossary word of the part (AGENTS.md section 4b); a second member per message kind.
- Fix: `message-area` and `message`; one test id `Message` for the status line (the specs check its text); `ScreenMessage.Show` renamed after what callers get (for example `TextOf`), with one caller left.
- Effort: S. Protected: yes (helpers use both test ids; with S1).
- Status: Done in ec8aec9: `message-area`, `message`, one test id `Message`, `ScreenMessage.TextOf`.

**L3 · `src/ThoughtTree.Client.App/Outline/Browsing.cs:39`**
- What: `context.Tree.Tree.IsInbox(item) || context.Root is not null` means "the inbox cannot move" and "not on a Focus page"; the second reads as a fact about `Root`, and the first repeats the rule `OutlineCommands.Landing` checks again (`OutlineCommands.cs:21`).
- Why: two places know that the inbox does not move; a reader has to know that `Root` stands for a Focus page.
- Fix: a named `ScreenContext.IsOnFocusPage`; one Domain question (`OutlineCommands.CanMove(tree, item)`) that both use.
- Effort: S. Protected: no.
- Status: Done in 3d0dae8: `OutlineCommands.CanMove` (used by `LandingPlace`, the move commands and `Browsing.Lift`) and `ScreenContext.IsOnFocusPage()`.

**L4 · `src/ThoughtTree.Client/Outline/OutlineLine.razor.cs:85-89`**
- What: `AriaSelected` answers `true` for `Lifted`, while the screen has no selection while dragging (`Dragging.Selected => null`; `LiftingSpecs.D_88_Holding_a_row_lifts_it_and_no_row_stays_selected`).
- Why: a screen reader hears "selected" for a row the app holds as not selected; card A of the note decided the look ("keep the selected look"), not the role.
- Fix: `Lifted` maps to `false`; the class `selected` keeps the look.
- Effort: S. Protected: no.
- Status: Done in 12be757: a lifted row is not `aria-selected`; it keeps the `selected` class.

**L5 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:195, 199`**
- What: `Lift` and `Rest` turn the key into an item with `row.ToItem()`, while `Toggle` and `Arrive` (98, 123) use `this.state.ItemOf(node)`.
- Why: two conversions for one kind of key; the reader checks why they differ (they need not: no line is edited while dragging).
- Fix: `this.state.ItemOf(row)` in both.
- Effort: S. Protected: no.
- Status: Done in 3d0dae8.

**L6 · `src/ThoughtTree.Client/wwwroot/js/drag-gestures.js:164-167`, `Outline/DragReportEventArgs.cs:11`**
- What: the script builds `row: { value: key }` to match how `NodeKey` serializes; a rename of `NodeKey.Value` breaks dragging with no build error (only the UI specs would see it).
- Why: a C# record's field name is repeated in JavaScript.
- Fix: the event args carry the key as text (`RowKey`) and convert it once (`NodeKey` from text), so the script sends `{ report, key }`.
- Effort: S. Protected: no.
- Status: Done in 12be757: `DragReportEventArgs.Key` is text; the script sends `{ report, key }`.

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `Client.Specs/Support/PhoneCapture.cs:39-44`, `PhoneDrag.cs:98-103`**
- What: `ShouldAnnounceAsync` and `ShouldAnnounceTheMoveAsync` are the same three statements with another test id; the generic name now means "the capture message".
- Fix: one `ShouldAnnounceAsync(message)` on the status line (with L2's single test id).
- Effort: S.
- Status: Done in ec8aec9: one `ShouldAnnounceAsync`, now on `phone.Messages`.

**S2 · `Client.Specs/Support/PhoneDrag.cs:20, 34-39, 53-63`**
- What: the drag specs run on the wall clock: `SwipeUpFromAndKeepTheFingerDownAsync` waits a fixed 800 ms (`WaitForTimeoutAsync`, the only one in `tests/`) for a 500 ms hold timer; `HoldAsync` waits for the real timer. On a slow runner a late timer makes "lifts nothing" pass for the wrong reason, and every hold costs half a second.
- Why: AGENTS.md section 3, no nondeterministic test; the timers live in the browser (ADR-039 allows them in the adapter), so the spec controls them only through the page's clock.
- Fix: Playwright's page clock (`page.Clock.InstallAsync`, then `RunForAsync` past the hold or rest time) in `PhoneDrag`; `LongerThanAHold` goes.
- Effort: M.
- Status: Done in the pull request of the queue item "Allow browser callbacks in the adapters", after the lift answers directly (D2): `PhoneDrag` installs Playwright's page clock, stands it still for each hold, swipe and rest, and runs it past the hold or rest time; `LongerThanAHold` and the wall-clock wait went. A page that ran on the page clock is closed instead of lent again. The rest step of `D_89_Resting_on_a_collapsed_row_opens_it_and_letting_go_outside_moves_nothing` calls the new `RestInTheMiddleOfAsync`.

**S3 · `Client.Specs/Outline/DraggingScreenSpecs.cs`, `Support/PhoneDrag.cs:22, 113-114`**
- What: no UI spec reaches the reports `Rest` (resting opens a collapsed row) or `HoverOutside`, edge scrolling while lifted, or the floating row that follows the finger; `ShouldShowLiftedAsync` checks only the faint place, not the selected look and ⋯ the owner chose (card A of the note).
- Why: a UI spec checks that each entry point reaches its behaviour once (AGENTS.md section 4a); the Client.App specs check the rules, not the wiring.
- Fix: one path scenario (hold, rest in the middle of a collapsed row: it opens; drag to the bottom edge: the outline scrolls; drag outside, let go: nothing moved); the lifted look checks the selection tint and ⋯, and the floating row's position after a move. Best after S2.
- Effort: M.
- Status: Done in f0c7a08 with two path scenarios: resting in the middle of a collapsed row opens it, dragging outside and letting go moves nothing; dragging to the bottom edge scrolls the outline. The lifted look checks the tint without `aria-selected` and the ⋯. Not done: the floating row's position, since the copy carries no test id (the adapter strips them) and a check would need one. The scenarios found that the click swallowing after a cancel also ate the next tap; fixed in 49bcd1c (a new press ends it).

**S4 · `Client.Specs/Support/RecordingDragGestures.cs`, `Support/RecordingBrowserPage.cs`**
- What: no file uses either fake; the note says "fake for component rules", and no component rules project exists yet.
- Why: dead code (AGENTS.md section 4b, "name what needs it").
- Fix: remove both; the component rules add their fakes when they come.
- Effort: S.
- Status: Done in 7cfbd27.

**S5 · `Domain.Specs/Outline/LandingSpecs.cs:188`**
- What: `The_inbox_has_no_landing_place` means "the inbox itself lands nowhere", and two scenarios above it the inbox is a landing place (`D_89_The_middle_of_the_inbox_lands_the_item_inside_it`).
- Fix: `A_dragged_inbox_lands_nowhere`.
- Effort: S.
- Status: Done in 7cfbd27.

**S6 · `Client.Specs/Outline/DraggingScreenSpecs.cs:14`**
- What: `D_88_D_89_Holding_a_row_lifts_it_and_dragging_shows_where_it_lands` also drops, moves and announces (lines 50-61); the title names half the path.
- Fix: `D_88_D_89_Holding_dragging_and_letting_go_moves_a_row_and_announces_it`.
- Effort: S.
- Status: Done in 7cfbd27.

Scenario classes against their behaviour (AGENTS.md section 4a): every scenario of `LiftingSpecs`, `DraggingSpecs`, `RestingSpecs`, `DroppingSpecs` and the two drag scenarios of `CancellingSpecs` sits in the class its When step names; `LandingSpecs` and `DraggingScreenSpecs` are named after their feature. No finding.

## Decision cards

**Card A: the shape of the UI spec helper `Phone` (D1)**
`Phone` is one partial class of 1,325 lines in 10 files with 147 members; it was 152 lines on 2026-12-06 and grows 100 to 200 lines per UI feature. Card D of the design baseline (owner, 2026-12-12) already decided that `SizeRules` will count partial types whole and cover the spec helpers, so `Phone` must be split or listed in `eng/size-limits.txt`; this card decides which, and how. No further check is needed: the queued item "Size of partial types" is that check.
- (a) Drivers per screen part that the phone holds: `phone.Drag`, `phone.Bars`, `phone.Marks`, `phone.Capture`, `phone.Focus`, `phone.More`, `phone.Rows`, `phone.Fonts`, each a small class given one shared page core (page, language, errors, frame waits, `LookUntilAsync`, title locators). Consequence: each class stays far under 400 lines, a feature adds its own driver, the check needs no entry; step texts stay, step bodies in about 22 spec classes change (`phone.HoldAsync` becomes `phone.Drag.HoldAsync`), listed in the pull request (ADR-099). Risk: M; a large diff of call sites; parts that use each other (drag reads the outline's scroll) need the misplaced members moved first.
- (b) Page objects per screen (outline, capture sheet, Focus page, More menu, item menu), whose actions return the page they lead to (`var focus = await outline.FocusOnAsync("Ideas")`). Consequence: a step on the wrong screen fails to build, and the specs show the flow in their types. Risk: L; most spec bodies are rewritten; the outline page stays the largest (rows, marks, drag and bars all live on it) and needs parts of its own; more structure than today's specs use.
- (c) Keep one `Phone`, listed in `eng/size-limits.txt` with this review and a higher limit (for example 1,500) when "Size of partial types" lands; only the misplaced members move. Consequence: no churn now. Risk: S now; at the measured growth the limit is reached after a few UI features and the question returns; the 400-line rule does not hold for this helper.

**Card B: when the message after a drop goes away (D3)**
D-89 (owner, 2026-12-13) says the "Moved to ‘…’" message "goes away at the next action, like the capture message". As built, both messages go away only when a row is lifted or the capture sheet opens; a tap, an edit, Add here, More or Focus leave them on screen.
- (a) Every command of the screen takes the message away. Consequence: matches "the next action" for both messages, in one place (the screen clears it before each command). Risk: S to M; a screen reader may be cut off when the user acts at once; the capture specs that keep the message through a tap change.
- (b) Only commands that change the tree or open something take it away (lift, capture, edit, Add here, the move buttons, Focus); selecting and scrolling keep it. Consequence: the message stays while the user looks around. Risk: M; the list of commands that count must be named and specified, and each new command must be placed in it.
- (c) As built: the next drag or capture replaces it. Consequence: no code change; D-89's row changes to "until the next drag or capture". Risk: a stale message after many actions; once Undo joins the message (queue item "Undo"), an old message could undo an older move.

## Overlap with earlier reviews

| Finding | Known as | Proposed check from now on |
| --- | --- | --- |
| D1 (`Phone` one partial type past the limit) | `2026-12-12-design-baseline.md`, D7, card D | already decided: queue item "Size of partial types" (`SizeRules` counts partial types whole, covers the spec helpers) |
| L2 (CSS classes and test ids named after another part) | `2026-12-06-editing-state-and-top-bar-fixes.md`, U1 | none: no check can tell which part a class marks; the rule of section 4b stays |
| D2 (a design note not updated when the build differed) | drift findings in `2026-12-13-screen-state-sheet-history-and-archive.md`, D1 | none: no check reads a note against the code |

New kinds a check can catch:
- S2: `WaitForTimeoutAsync` in a spec project fails the branch check (a banned-symbol entry for the test projects, or an architecture rule).
- S4: a type under `Support/` of a spec project or `tests/support` that no other file names fails the branch check.

## Rules (AGENTS.md against this work)

What helped: the sketch rule and the owner's comments on it decided the lifted look before code; the state rules gave one `NodeState` dimension and a closed `DragPosition`; the design note named the impossible states (a lifted inbox, a lifted row on a Focus page) and the specs cover each. What slowed: `TestBuildRules` forced the custom event route (queued as "Allow browser callbacks in the adapters"); the note's bullets run to 200 words each inside its 30-line limit (noted in the previous review, not carded). When "Size of partial types" lands, the size rule of section 4b ("If a type under `src/` grows past 400 lines") needs its wording to follow: no card, the decision is made.

**Card R1: the pull request template named three times**
Section 4 says "When you write a pull request description: follow `.github/pull_request_template.md`" and "When you open a pull request: use `.github/pull_request_template.md`"; CLAUDE.md, which imports AGENTS.md, says it again.
- (a) Keep all three. Consequence: no change.
- (b) One bullet "When you open or update a pull request" in section 4 holds the template, the description rules and the protected paths; CLAUDE.md drops its line. Consequence: one place to read and change. Risk: none found.

**Card R2: the clean-code review procedure inside section 4**
The bullet "When a pull request that changes production code is merged" runs to about 190 words of coordinator procedure (who asks, who writes, who decides, where items go) that `.claude/commands/coordinator.md` and `.claude/commands/clean-code-review.md` carry out.
- (a) Keep it. Consequence: every worker reads the procedure in every session.
- (b) Keep the trigger, the owner's question and the last sentence (a returning kind becomes a check); point to the two command files for the rest, moving any detail they lack into them. Consequence: section 4 about a sixth shorter. Risk: a detail lives only where the coordinator reads it; a worker who needs it reads the command file.

**Card R3: the LambdaTale package line in section 4a**
Its first bullet carries the package's version with a date, its dependency and two source links; `Directory.Packages.props` holds the version, ADR-075 the reason.
- (a) Keep it. Consequence: the date ages with each update.
- (b) "`bbv.LambdaTale` on xUnit v2 [ADR-075]; version in `Directory.Packages.props`", keeping the syntax bullet below it. Consequence: nothing to update on a package upgrade. Risk: an agent looks up the package's source in the props file or ADR-075 instead.
