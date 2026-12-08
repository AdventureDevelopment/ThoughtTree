# Clean-code review of Focus with its note (#47, D-202), 2026-12-07

TL;DR: carried out on `review-notes-focus` after cards A (c), B (c) and C (b) (owner, 2026-12-07) and the owner's decisions of 2026-12-08 (UI scenarios; finish the open spec findings): 28 findings done and 9 done in part with the reason in their status; checks added for A1, A17, S1, S2 and S5 and the new kind T1, none for U10 and S6 (reasons in their status). An independent review of the production code of #47 (squash commit `ac225d2` on `main`), with the specifications and spec helpers that changed with it. The slice works and is well specified, but it reads harder than the outline before it: `OutlineScreen` grew from 452 to 682 lines and now holds a second screen (Focus, writing, the paste question), one word means two things twice ("heading" for the focused item's title and for a Markdown heading; "focus" for Focus and for the keyboard focus), and the user-facing word "thought" has moved into type, method and test names. 37 findings: 17 in the application layer, 10 in the Client UI, 4 on terms, 6 in specifications. 8 repeat a kind of an earlier review and are marked "known" with the check that would catch them. 10 touch a protected path. 3 need an owner decision first (cards at the end).

## How the review ran

- One reviewer agent that did not build the code read AGENTS.md, `docs/adr/README.md` and the `Accepted` ADRs whose `applies_to` matches the scope, most closely ADR-013, 029, 032, 033, 035, 041, 042, 052, 053, 054, 063, 064, 065, 067 and 072, plus the rows D-155, D-167 and D-202 of `docs/ux-concept.md` and the glossary of `docs/architecture.md` section 12.
- Scope: `src/**` of #47 (Client.App `Focus/` and `Outline/`, Client `Focus/`, `Outline/`, `Adapters/BrowserPage.cs`, `IBrowserPage.cs`, `wwwroot/`, Domain `OutlineCommands.cs`) and the changed files under `tests/specify/ThoughtTree.Client.App.Specs` and `tests/specify/ThoughtTree.Client.Specs`. The rest of #47 (sketch, plan, ux-concept) and `main` were read as context.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards, and repeats are marked "known (file, finding id)" in the section "Overlap with earlier reviews", with the check proposed for each kind.
- No code was run or changed. Line numbers are those of `main` at `ac225d2`. "Protected" means the fix edits `tests/specify/**` or `docs/**`, which needs the owner's approval (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order (value against risk)

1. A2, A3, A5, A6, A16: one save of the open fields, `UpdateFocused` without the ignored parameter, a clear "leave n pages", one line-break rule for both title fields, one node constructor (src only, guarded by the application specs; S each).
2. A10, A11, A12, A13: name the steps of `TextChange.Between`, one line break and one heading rule, a plain loop in `PastedHeadings.Of`, places of new items by depth in one helper (src only; S to M).
3. U3, U5, U6, U7, U8: one Escape path in the Focus page, Alt+Enter in one switch, no thrown "no focus", one guarded browser call, a direct keyboard-focus helper (src only, guarded by the UI specs; S each).
4. Cards A, B and C, then what they decide: A1, A7, A8, A14, T1, T2, T3, U1, U2 (renames and the move of Focus out of `OutlineScreen`; src M to L, spec renames protected).
5. The checks for the known kinds (section "Overlap with earlier reviews"; tests/secure; M).
6. S1 to S6: scenario classes, one behaviour per scenario, outcomes instead of mechanisms (protected; M).

## Application layer (`src/ThoughtTree.Client.App`)

**A1 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:17-19, 53-57, 196-316, 422-492`**
- What: `OutlineScreen` grows from 452 to 682 lines. Next to selection, editing, collapsing and the More menu it now keeps the item menu, the Focus trail, the scroll to restore, writing the title and the note, typed headings and the paste question. `Focus/` holds the types, `Outline/OutlineScreen` the behaviour.
- Why: the reader of one Focus rule has to page through the outline's; every Focus change touches the class every outline change touches. Known kind (see overlap table).
- Fix: depends on card C. In every option, the Focus methods (`FocusSelected` to `KeepAsOneNote`, `ShowFocusOn` to `PageOf`) move together into one type in `Client.App/Focus`.
- Effort: M to L. Protected: no.
- Status: Done by card C in 12b4ce3: `FocusTrail` in `Client.App/Focus` holds the trail, the written field and the paste question; `OutlineScreen` forwards to it and shrank from 682 to 585 lines. Check: `SizeRules` in fb6c500 (400 lines per type under `src/`), with `OutlineScreen.cs` listed in `eng/size-limits.txt` at 600 lines under this finding, since card C (b) keeps selection, editing and collapse in it.

**A2 · `OutlineScreen.cs:66-67, 147-148, 164-165, 191-192, 363-364, 443-444`**
- What: `this.SaveEditedLine(); this.SaveWriting();` stands six times; `Done()` (361-365) is exactly this pair.
- Why: the next field (tags, D-202's later parts) has to be added in six places; a seventh caller that forgets one loses text.
- Fix: one private `SaveOpenFields()`; `Done()` calls it, the other five too.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `SaveOpenFields()`.

**A3 · `OutlineScreen.cs:282, 286, 289, 304, 315, 483`**
- What: `this.UpdateFocused(_ => thought with { ... })` ignores the lambda's parameter and uses the captured `thought`; `UpdateFocused` (455-461) checks again that a Focus exists.
- Why: the eye stops at the discard: is the captured value the same as the one passed in? It is, only because nothing changed in between.
- Fix: `private void ReplaceFocused(FocusedThought changed)` for these six calls; keep the `Func` form only where the change reads the current value (241, 257, 261, 266, 268).
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `FocusTrail.Replace(changed)`; `Update(change)` only where the change reads the focused item.

**A4 · `OutlineScreen.cs:214, 428`, `Focus/FocusedThought.cs:14-15`**
- What: `FocusedThought.On` always starts writing the note; `ShowFocusOn` then overrides it with `with { Writing = Writing.Nothing }` for a page reached through the address.
- Why: the factory hides a decision (D-202: Focus from the menu opens ready to write) that the second caller has to undo.
- Fix: two named factories, `FocusedThought.ReadyToWrite(item, returnScroll)` and `FocusedThought.Shown(item)`, or the written field as a parameter.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `FocusedItem.ReadyToWrite` and `FocusedItem.Shown`.

**A5 · `OutlineScreen.cs:218-228, 436-453`**
- What: `ShowFocus(null)` leaves every page through `LeaveFocusUntil(this.focusTrail.Count)`; `LeaveFocusUntil(int pagesToLeave)` leaves that many pages, it does not leave "until" anything; it returns early for 0 so that `ShowFocusOn` can call it with a computed count that may be 0.
- Why: three readings are needed to see that "until" means "this many" and that `null` means "the outline".
- Fix: `LeavePages(int count)`; `ShowFocus(NodeKey? node)` becomes `ShowAddress(FocusAddress)` or two methods `ShowOutline()` and `ShowFocusOn(NodeKey)`, the Client deciding which from the address.
- Effort: S. Protected: no.
- Status: Done in part in 12b4ce3: `LeavePages(count)`, and `ShowFocus` switches over the item the address names. `ShowFocus(NodeKey?)` stays one public method, because the spec helper `Device.GoBack` (protected, not covered by the cards) calls it.

**A6 · `OutlineScreen.cs:252-263, 318-331`**
- What: `WriteHeading` and `Type` repeat "strip line breaks; if the draft changed, a line break was typed, so save". In `WriteHeading` the comparison is `==` with an early return, in `Type` it is `!=` with an early return.
- Why: the same rule (Enter in a title ends it, D-77 and D-93) reads as two rules with opposite conditions.
- Fix: one `TitleText.EndsWithEnter(out TitleText withoutLineBreaks)` or a small `TypedTitle` result type (`Typing(draft)`, `Confirmed(title)`), switched over in both methods.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `TypedTitle` with `TitleEntry.Typing` or `Confirmed`, switched over in `Type` and `WriteTitle`.

**A7 · `Focus/Writing.cs:3-8`, `Outline/ScreenMode.cs:7`, `OutlineScreen.cs:41-45, 57`; `tests/specify/ThoughtTree.Client.App.Specs/Support/DeviceFocus.cs:4, 20`**
- What: `Writing` is an enum of fields (`Nothing`, `Heading`, `Note`) and also a value of `ScreenMode`; the spec helper needs `using FieldWritten = ...Writing` because its property `Writing` hides the type. `Mode` reads `this.edited is not null ? ScreenMode.Editing : this.WritingNow switch { ... }`.
- Why: "writing" names a mode and a field; the alias is a workaround for the name, and the ternary in front of a switch hides that editing wins over writing.
- Fix: name the field type after what it holds, `WrittenField { None, Title, Note }` (or `Heading` per card A); `Mode` as a switch over `(this.edited, this.WritingNow)`.
- Effort: S. Protected: the helper in `tests/specify` yes.
- Status: Done in part in 12b4ce3: `Mode` switches over the edited line, then over the written field. The type keeps the name `Writing`, with `Writing.Title` as card A words it, so the alias `FieldWritten` in the protected helper stays.

**A8 · `Focus/FocusedThought.cs:8-10`, `Focus/NoteInput.cs`, `Focus/PasteQuestion.cs`, `OutlineScreen.cs:268, 280-283, 296, 309, 488-491, 301`**
- What: the paste lifecycle is spread over `NoteInput { Typing, Pasting }` (a paste is coming), `TextChange? Paste` (a paste with headings waits for an answer) and `PasteQuestion { NotAsked, Asked }` (the same fact for the page). `PageOf` parses the pasted text on every read only to count headings, and `TurnHeadingsIntoThoughts` parses it again.
- Why: `Paste` reads as the action, not as "the paste waiting for an answer"; three types for one lifecycle make the reader check which combinations can occur (`Input = Pasting` with `Paste` set cannot).
- Fix: one state on `FocusedThought`, for example `PendingPaste` with `None`, `Expected`, `Asking(TextChange change, PastedHeadings headings)`, parsed once when the question is asked; `FocusPage` reads the count from it.
- Effort: M. Protected: no.
- Status: Done in 12b4ce3: `PendingPaste.None`, `PendingPaste.Expected` and `AskedPaste(Change, Headings)`, parsed once when the question is asked; `NoteInput` is gone.

**A9 · `OutlineScreen.cs:244-250`**
- What: `LeaveWriting` saves only when `this.CurrentFocus is { Paste: null }`.
- Why: the rule behind it (the paste sheet takes the keyboard from the note without ending the writing, D-155 scenario "While the question is asked") is only in a spec; the pattern reads as a null check.
- Fix: a named question on the focused item, `IsAskingAboutPaste()` (or the state of A8), in the condition.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `FocusedItem.IsAskingAboutPaste()`.

**A10 · `Focus/TextChange.cs:5-28`**
- What: three loops find the common start, the common end and then move the start of an insertion left while the character before it equals the last inserted one. The parameters are `old` and `changed`.
- Why: the third loop decides where a typed line break counts as inserted (so `TypedHeading` sees the line it ends); nothing says so, and it is the one place where a wrong guess turns text into an item.
- Fix: extract `CommonStart`, `CommonEnd` and `InsertedAsEarlyAsPossible` (or a name the author prefers for the third rule); name the parameters `before` and `after` of the edit.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `CommonStart`, `CommonEnd`, `InsertedAsEarlyAsPossible`; parameters `before` and `after`.

**A11 · `Focus/NoteText.cs:7`, `Focus/TypedHeading.cs:7, 9, 25`, `Focus/PastedHeadings.cs:16, 49, 55, 57`**
- What: the line break is a `char` constant in `NoteText`, a `string` constant in `TypedHeading`, and a literal `'\n'` in `TypedHeading:25` next to its own constant and three times in `PastedHeadings`. A heading is `"## "` in `TypedHeading` and `#{1,6}` with spaces or tabs in the regex of `PastedHeadings`.
- Why: a reader has to compare four spellings to see they agree; the two heading rules may differ on purpose (D-155 names `## …` for typing) but nothing says which is which.
- Fix: one `NoteLines` (or similar) type in `Focus/` with the line break, `Split` and `Join`; one `MarkdownHeading` type with `TypedMarker` and the regex for pasted text, side by side.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `NoteLines` (line break, `Of`, `Joined`) next to `NoteText` in `Outline/`; `MarkdownHeading` holds `TypedMarker` and the regex `Pasted` side by side.

**A12 · `Focus/PastedHeadings.cs:6-47`**
- What: `Of` keeps five mutable locals, aliases `noteLines = lead` so that the first lines land in the lead, and a local function `AddThought` reads three of them. `Lead` is a public `string` of a record.
- Why: the aliasing trick is the eye-stopper of the slice: `noteLines.Add` writes to `lead` until the first heading, which only shows when the reader tracks the assignment at line 34.
- Fix: split the text into sections first (lines before the first heading, then heading plus lines), then map each section to a `NewThought` with its depth from the level stack; `Lead` becomes a `NoteText`.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: sections first, then `ItemsOf` maps them with the stack of open levels; `Lead` is a `NoteText`.

**A13 · `Outline/TreeInMemory.cs:38-55`; `Outline/OutlineNode.cs:1`, `Outline/TreeInMemory.cs:1`, `Focus/*.cs` (`using ThoughtTree.Client.App.Outline`)**
- What: `ChangeNoteAndAddInside` keeps two parallel lists (`parents`, `lastChildren`) indexed by depth and trims both with `RemoveRange(depth + 1, count - depth - 1)`. `TreeInMemory` and `OutlineNode` (Outline) use `NewThought` and `NoteText` (Focus), and Focus uses `TitleText`, `OutlineNode` and `ItemCount` (Outline): the two feature folders depend on each other.
- Why: the place of each new item is computed in the writing adapter, by index arithmetic over two lists that must stay the same length; the folder cycle means neither feature can be read alone.
- Fix: one list of `(ItemId parent, ItemId? last)` per depth, or a small `PlacesByDepth` type with `PlaceAt(depth)` and `Created(depth, item)`; `NoteText` next to `TitleText` in `Outline/` (it is a part of every node), `NewThought` passed as `(Title, Note, depth)` or moved with the trail per card C.
- Effort: S to M. Protected: no.
- Status: Done in part in 12b4ce3: `PlacesByDepth` places the new items; `TreeInMemory.ChangeNoteAndCreate` takes `PlacedItem` values and `NoteText` moved to `Outline/`, so `TreeInMemory` and `OutlineNode` no longer use Focus types. `OutlineScreen` still holds the `FocusTrail` (card C, option b), so the folders still meet in that one class.

**A14 · `Focus/FocusPage.cs:5-6`**
- What: eight positional parameters on one 170-character line; `HeadingRevision` is a counter that exists so the Razor `@key` gives the title field a fresh element after a line break was removed.
- Why: a view model that names a rendering trick leaks the component's need into the application layer, and the one-line record is unreadable on a phone.
- Fix: one parameter per line; name the counter after what the user sees (`TitleResets` or `FieldGeneration`) or keep it in the component, which can compare the title before and after `WriteHeading`.
- Effort: S. Protected: no.
- Status: Done in part in 12b4ce3 and 691b5f1: one parameter per line; the counter is `TitleRevision` (card A). It stays in the view model: the component gives the title field a fresh element through `@key`, and a component may hold no mutable field of its own for it (`eng/approved-component-fields.txt`). The spec step that asserted it is gone (S3).

**A15 · `Focus/NoteText.cs:5-31`**
- What: `NoteText` is a copy of `TitleText` (guard, `Text`, `Empty`, `IsEmpty`, `ToString`, `From`, `To…`). `WithLineWhereTheHeadingWas()` appends a line break unless the note is empty.
- Why: the copy is the shape `StringWrapperRules` asks for (known kind, see overlap table). The method name describes a history, not what it returns.
- Fix: accept the copy (card A of `2026-12-06-editing-state-and-top-bar-fixes.md` chose the shape); rename the method to `WithEmptyLastLine()`.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `WithEmptyLastLine()`; the copy of the shape stays, as the known kind decided.

**A16 · `OutlineScreen.cs:647, 651`, `Outline/OutlineNode.cs:5-7`**
- What: both returns of `NodeOf` repeat `{ Note = NoteOf(item, notes) }`; `Note` is an `init` property while every other part of the node is positional.
- Why: a node built without the initializer silently has no note; the reader wonders why the note is different.
- Fix: make `Note` positional, or build the node once and choose only key, title and state by the edited line.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `Note` is positional and `NodeOf` builds the node once.

**A17 · `OutlineScreen.cs:220`**
- What: `ShowFocus` turns a key into an item with `new ItemId(key.Value)`, next to `ItemOf(node)` (614) that knows edited-line keys.
- Why: a third way from a node key to an item; known kind (see overlap table).
- Fix: use `ItemOf`, or let `FocusAddress` carry an item key type of its own.
- Effort: S. Protected: no.
- Status: Done in 12b4ce3: `NodeKey.Of(item)` and `NodeKey.ToItem()`; `ShowFocus` uses `ItemOf`. Check: `ConstructionRules` in fb6c500 with `eng/approved-constructions.txt`: an `ItemId` is built in `Client.App` only in `NodeKey.cs` and `TreeInMemory.cs`.

## Client UI (`src/ThoughtTree.Client`)

**U1 · `Focus/FocusedThoughtPage.razor.cs:10`, `Client.App/Focus/FocusPage.cs:5`**
- What: the component `FocusedThoughtPage` takes a parameter `Page` of type `FocusPage`.
- Why: two names for one page, one of them a view model; "thought" is the user-facing word (T1).
- Fix: with card C: the component `FocusPage` (namespace `ThoughtTree.Client.Focus`), the view model `FocusView` or `FocusedItem`.
- Effort: S. Protected: no.
- Status: Done in cd2d1a2: the component `FocusPage` in `ThoughtTree.Client.Focus`, the view model `FocusView`.

**U2 · `Focus/FocusedThoughtPage.razor.cs:34-35, 43, 85`, `FocusedThoughtPage.razor:5`**
- What: the page reads its state from the `Page` parameter and also from the injected `OutlineScreen` (`Screen.TreeName`, `Screen.Mode`); `IsWriting` recomputes from `Page.Writing` what `OutlineScreen.Mode` already decides.
- Why: two sources for one screen; a decision (ADR-041: UI decisions in Client.App) is made twice.
- Fix: the view model carries the tree name and the mode (or `IsWriting` comes from `Screen.Mode is ScreenMode.Writing`), and the component reads one of the two sources.
- Effort: S. Protected: no.
- Status: Done in part in cd2d1a2: `IsWriting` reads `Screen.Mode`, so the screen decides it once. The page reads its own facts from the view and the tree name from the screen, which shows it on both pages.

**U3 · `Focus/FocusedThoughtPage.razor:1, 7`, `FocusedThoughtPage.razor.cs:105-143`**
- What: four key handlers each test `PressedKeys.Editing(pressed) is EditingKey.Escape`; the page and the sheet use the *editing* key enum for keys that edit nothing; `@onkeydown="this.OnPageKey"` is bound on the header and on `main`.
- Why: the reader compares four handlers to find the one difference (cancel, done, back, keep); the double binding looks like an accident.
- Fix: one `OnEscape(Action escape)` helper or a `FocusKey` enum translated once in `PressedKeys`; bind the page key once on a wrapping element.
- Effort: S. Protected: no.
- Status: Done in cd2d1a2: `OnEscape(pressed, escape)` over `FocusKey`, translated once in `PressedKeys.Focus`; the page key is bound once on `.focus-screen` (`display: contents`).

**U4 · `Focus/FocusedThoughtPage.razor.cs:82-89`**
- What: after `WriteHeading`, the keyboard moves to ← Back `if (this.Screen.Mode is ScreenMode.Browsing)`.
- Why: the condition stands for "the title was confirmed with Enter" (D-202); a reader has to know that `WriteHeading` saves on a line break to see why the mode is asked.
- Fix: let `WriteHeading` return the outcome (`Typing` or `Confirmed`, see A6) and switch over it.
- Effort: S. Protected: no.
- Status: Done in cd2d1a2: `WriteTitle` returns the `TitleEntry`, and the page switches over it.

**U5 · `Outline/OutlineLine.razor.cs:90-94, 119-123, 139, 181`; `Outline/OutlinePage.razor.cs:69`**
- What: Alt+Enter is handled in `OnLineKey` before `Browse`, so `Browse` has a dead `BrowsingKey.AltEnter` arm next to the Shift+F10 arm it handles; `OnAfterRenderAsync` calls `Release()` right before `KeepOnAsync` for the item menu; `ChooseFocus` and `GoBack` are `async () => await` around one call.
- Why: the key map is split over two switches; release-then-keep reads as a fix for a bug the reader cannot see.
- Fix: `Browse` returns or awaits for every key (Alt+Enter included); a `KeyboardFocus.MoveTo(element)` that replaces the holder; plain `=> this.OnFocusSelected.InvokeAsync()`.
- Effort: S. Protected: no.
- Status: Done in cd2d1a2: `OnLineKey` maps every browsing key in one switch and `Browse` is gone; `KeepOnAsync` moves the keyboard when the holder is another element, so the release before it (and in `CloseItemMenu` and the paste answers) is gone; `ChooseFocus` and `GoBack` return the task.

**U6 · `Outline/OutlinePage.razor.cs:34-36, 50, 59-67, 74`**
- What: `IsFocused` and a `FocusedPage` that throws `"No thought is focused."`; `this.Screen.Focus is null` three times; `FocusSelected` decides in the component that a deeper Focus returns to the top (`ScrollOffset.Top`); `_ = this.InvokeAsync(...)` discards the task.
- Why: a property that throws is a guard the markup rule forces, and the scroll rule is a UI decision outside Client.App (ADR-041).
- Fix: render `FocusedThoughtPage` from a nullable parameter and let it render nothing without a page, or split the markup into two child components; move the return-scroll rule into `OutlineScreen.FocusSelected` (pass the measured offset, let the screen decide whether it is used).
- Effort: S. Protected: no.
- Status: Done in part in 12b4ce3 and cd2d1a2: `@switch (this.Screen.Focus)` renders `FocusPage` with the view or the outline, with no throwing property; `OutlineScreen.FocusSelected` decides the return scroll, and the component measures only the outline it shows. `_ = this.InvokeAsync(this.StateHasChanged)` stays: `LocationChanged` is a plain event and cannot await.

**U7 · `Adapters/BrowserPage.cs:26-93`**
- What: the four methods repeat "load the module, return on failure, try the call, log a `JSException`".
- Why: ADR-042 asks for thin adapters; four copies of the guard hide the one line each method adds.
- Fix: `private Task CallAsync(string function, params object[] arguments)` and `private Task<T> CallAsync<T>(string function, T fallback, params object[] arguments)`.
- Effort: S. Protected: no.
- Status: Done in cd2d1a2: `CallAsync(function, arguments)` and `CallAsync<TResult>(function, fallback, arguments)`.

**U8 · `Outline/KeyboardFocus.cs:9-11`, `IBrowserPage.cs:4-6`**
- What: `KeyboardFocus.MoveWithoutRingAsync(IBrowserPage browser, element)` only forwards to `browser.FocusWithoutRingAsync`; the class mixes static moves with an instance holder. `IBrowserPage` lives in the root namespace `ThoughtTree.Client` and returns `ScrollOffset` from `Client.App.Focus`.
- Why: the wrapper exists only to keep the move "in the one focus helper" (AGENTS.md section 4b); the signature makes every caller pass the browser.
- Fix: inject `IBrowserPage` into one `KeyboardFocus` service (scoped) that offers `MoveTo`, `MoveWithoutRing` and `KeepOn`; `IBrowserPage` with the other ports, `ScrollOffset` next to the outline it measures.
- Effort: S to M. Protected: no.
- Status: Done in part in cd2d1a2: `KeyboardFocus` is a transient service with `IBrowserPage` injected (`MoveToAsync`, `MoveWithoutRingAsync`, `KeepOnAsync`, `Release`); each component gets its own, because each keeps its own holder. `IBrowserPage` stays in `ThoughtTree.Client`: it takes an `ElementReference`, so it cannot join the ports of Client.App. `ScrollOffset` stays in `Client.App/Focus`, where the return scroll lives; moving it would change usings in protected specs.

**U9 · `wwwroot/css/app.css:244-252, 279, 333-345, 557, 563, 601`**
- What: the More menu and the item menu share their styles but not their names (`more-backdrop`/`menu-backdrop`, `more-entry`/`menu-entry`); layers are the literals `z-index: 1` and `2`; the default sheet button is `.chosen`.
- Why: a third menu will pick one of two names; the order of layers is only visible by comparing numbers; "chosen" reads as a state after a tap, not as the default answer.
- Fix: one `menu-backdrop` and `menu-entry` for both menus; layer tokens in `tokens.css` (`--layer-menu`, `--layer-sheet`); `.sheet-button.default` or `.primary`.
- Effort: S. Protected: no.
- Status: Done in cd2d1a2: `menu-backdrop` and `menu-entry` for both menus; tokens `--layer-menu` and `--layer-sheet`; `.sheet-button.default-answer`.

**U10 · `wwwroot/css/app.css:486-540`**
- What: the auto-growing title field and note field copy the hidden-copy trick of the outline's title field (`data-draft`, `::after { content: attr(data-draft) " " }`, shared selector blocks).
- Why: known kind (see overlap table); a third copy makes a fix in one place miss two.
- Fix: one `.growing-field` / `.growing-input` pair used by the three fields.
- Effort: S. Protected: no.
- Status: Done in cd2d1a2: `.growing-field` and `.growing-input` carry the hidden copy for the three fields. Check: not added. A rule over three equal declarations in a row in two CSS rules flags ten ordinary triples on `main` (flex centring, resets of lists and buttons), so it does not fit this change.

## Terms

**T1 · `Client.App/Focus/FocusedThought.cs`, `NewThought.cs`, `PastedHeadings.cs:6`, `OutlineScreen.cs:294`, `TreeInMemory.cs:38`, `Client/Focus/FocusedThoughtPage.*`, `OutlinePage.razor.cs:36`; scenario names in `tests/specify/*/Focus/*.cs`**
- What: type, member, parameter and exception texts say "thought" (`FocusedThought`, `NewThought`, `Thoughts`, `TurnHeadingsIntoThoughts`, `thoughts`), and scenario names say "the thought" (`D_202_D_151_Focus_shows_the_thought_with_…`, `D_131_D_77_…the_focused_thought_selected…`).
- Why: ADR-063: documents, code, tests and test ids say item; "thought" only when quoting a user-facing text. `TurnHeadingsIntoThoughts` as a resource key quotes a button and may stay.
- Fix: `FocusedItem`, `NewItem`, `Items`, `TurnHeadingsIntoItems` (the method), `items`; scenario names with "item", step texts may keep "thought" only where they quote the button.
- Effort: M. Protected: the scenario names yes.
- Status: Done in 12b4ce3 and cd2d1a2 for src, and on the owner's instruction of 2026-12-08 to finish the open spec findings (ADR-035) for the tests: scenario names and step texts say "item" (15 scenarios renamed); "thought" stays where a step quotes a text the user reads ("Turn headings into thoughts", the lesson "Shape thoughts while writing") and in example titles and notes. Check: `NameRules` fails on a word of `eng/user-facing-words.txt` in a name declared under `src/`, except constants of a texts class; test names stay outside it, because a scenario name may quote a button.

**T2 · `Client/TestIds.cs:43`, `Focus/FocusedThoughtPage.razor:9-13`, `wwwroot/css/app.css:486-540`, `tokens.css:48`, `Client.App/Focus/Writing.cs:6`, `FocusPage.cs:6`, `FocusedThought.cs:6, 12`, `OutlineScreen.cs:252-266`; `WritingTheHeadingSpecs.cs` next to `TypingAHeadingSpecs.cs`**
- What: "heading" names the focused item's title (test id `heading`, `heading-field`, `--text-size-heading`, `Writing.Heading`, `WriteHeading`, `CancelHeading`, `WritingTheHeadingSpecs`) and a Markdown heading in a note (`TypedHeading`, `PastedHeadings`, `HeadingsInPaste`, `TypingAHeadingSpecs`).
- Why: `WritingTheHeadingSpecs` and `TypingAHeadingSpecs` sit side by side and mean different things; the glossary knows "Title", not "Heading", and AGENTS.md section 4b names parts after the glossary (`title-field`). D-202 calls the title "the heading", which is where the code took it from. Owner decision: card A.
- Fix: per card A.
- Effort: M. Protected: specs and, for option (c), `docs/**` yes.
- Status: Done by card A in 691b5f1.

**T3 · `OutlineScreen.cs:31, 49, 53`; `tests/specify/ThoughtTree.Client.Specs/Support/PhoneFocus.cs:54-64, 88-94`**
- What: "focus" means Focus (ADR-065: `Focus`, `CurrentFocus`, `FocusSelected`) and the keyboard focus (`FocusedNode`, `ShouldFocusBackAsync`) in the same class and helper; `ShouldShowNoFocusRingOnFocusAsync` checks the keyboard focus ring on the menu entry "Focus".
- Why: `FocusedNode` next to `CurrentFocus` reads as the focused item; the helper name is a riddle.
- Fix: keep bare "Focus" for ADR-065 and say "keyboard" for the other: `KeyboardNode`, `ShouldHaveKeyboardOnBackAsync`, `ShouldShowNoFocusRingOnTheFocusEntryAsync`.
- Effort: S. Protected: the helper yes.
- Status: Done in 12b4ce3 (`KeyboardNode`) and on the owner's instruction of 2026-12-08 to finish the open spec findings (ADR-035): `ShouldHaveTheKeyboardOnBackAsync`, `ShouldHaveTheKeyboardOnBackWithoutRingAsync`, `ShouldShowItemMenuWithTheKeyboardOnFocusAsync`, `ShouldShowNoRingOnTheFocusEntryAsync`, `ShouldShowARingOnTheFocusEntryAsync`.

**T4 · `Outline/OutlineTexts.resx:22-23`, `OutlineTexts.de.resx:22-23`**
- What: the accessible name of ⋯ and the menu is "Item menu" in English and "Menü des Gedankens" (the thought's menu) in German.
- Why: the two languages use different words for the same control; D-140 makes "thought" the user-facing word, D-167 calls the control "item menu". Owner decision: card B.
- Fix: per card B.
- Effort: S. Protected: no.
- Status: Done by card B in 04ca0ae. No UI spec finds the button by its name (they use the test id `item-menu-button`), so none changed.

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `Client.App.Specs/Focus/FocusingSpecs.cs:14, 29`, `TypingAHeadingSpecs.cs:37`, `PastingSpecs.cs:34, 61`, `ShowingNotesInsideSpecs.cs:27`**
- What: `FocusingSpecs` holds the two item-menu scenarios (When "opens the item menu"); the "empty line is not saved" scenario (When "taps Done") sits in `TypingAHeadingSpecs`; the two answers to the paste question (When "chooses …") sit in `PastingSpecs`; D-42 (When "goes back") sits in `ShowingNotesInsideSpecs`.
- Why: AGENTS.md section 4a puts a scenario in the class named after its When step; known kind (see overlap table).
- Fix: `OpeningTheItemMenuSpecs`, `AnsweringThePasteQuestionSpecs`; the Done scenario to `WritingTheNoteSpecs`, D-42 to `LeavingFocusSpecs`.
- Effort: S. Protected: yes.
- Status: Done on the owner's instruction of 2026-12-08 to finish the open spec findings (ADR-035): `OpeningTheItemMenuSpecs` (Outline) and `AnsweringThePasteQuestionSpecs` hold the scenarios of their When steps, the empty-line scenario moved to `WritingTheNoteSpecs` and D-42 to `LeavingFocusSpecs`; the pasted text is `PastedTexts.WithHeadings` in `Support/`. Check: one line in the reviewer brief of `.claude/commands/clean-code-review.md`, as proposed.

**S2 · `PastingSpecs.cs:34-57`, `TypingAHeadingSpecs.cs:13-33`, `WritingTheNoteSpecs.cs:13-35`; `Client.Specs/Focus/FocusingScreenSpecs.cs:15-53, 87-133`, `LeavingFocusScreenSpecs.cs:70-100`, `PastingScreenSpecs.cs:14-40`, `ShowingNotesInsideScreenSpecs.cs:13-40`**
- What: scenarios go on after their Then with a second (and third) When and Then; the titles join the behaviours with "and" (`Shift_F10_opens_the_item_menu_and_Escape_closes_it`).
- Why: one behaviour per scenario (AGENTS.md section 4a); a failure in the third pair hides behind the title of the first. Known kind (see overlap table).
- Fix: one scenario per When; the later Given steps reach the state through the helpers (`Focus`, `TypeInNote`).
- Effort: M. Protected: yes.
- Status: Done in part, by the owner's decision of 2026-12-08 (below): `PastingSpecs`, `TypingAHeadingSpecs` and `WritingTheNoteSpecs` keep one behaviour each (the note of a new item is read under its row; going back after Done is its own scenario in `LeavingFocusSpecs`); of the UI scenarios, the More scenario (Collapse all, Expand all), the toolbar scenario (Move up and Indent, Outdent and Move down) and `ShowingNotesInsideScreenSpecs` (the note shows, a tap on it acts on the row) are split. The other UI scenarios follow one keyboard or touch path, or check one layout rule on both bars, and stay. Check: `SpecHelperRules` fails on a When step after a Then step, except in the projects of `eng/path-spec-projects.txt` (the UI specs).

**S3 · `Client.App.Specs/Focus/WritingTheHeadingSpecs.cs:29-30`**
- What: "And the heading gets a fresh field, without the line break" asserts `HeadingRevision.ShouldBe(FieldRevision.First.Next())`.
- Why: it asserts how the component is told to rebuild its field, not what the user sees (AGENTS.md section 4a); the UI spec `WritingTheHeadingScreenSpecs` already checks the field without a line break.
- Fix: drop the step, or assert the outcome (`Heading` without a line break), which the step before already does; with A14 the counter may leave the view model.
- Effort: S. Protected: yes.
- Status: Done on the owner's instruction of 2026-12-08 to finish the open spec findings (ADR-035): the step is gone, and with it `Device.TitleRevision`; the step before asserts the title without a line break.

**S4 · `Client.App.Specs/Focus/LeavingFocusSpecs.cs:25`**
- What: "Then the outline shows" is asserted as `device.Heading.ShouldBeNull()`.
- Why: the reader has to know that `Heading` is null exactly when no Focus is shown.
- Fix: a helper `device.ShowsOutline` (or `device.Focus.ShouldBeNull()`) named after the outcome.
- Effort: S. Protected: yes.
- Status: Done on the owner's instruction of 2026-12-08 to finish the open spec findings (ADR-035): `device.ShowsOutline.ShouldBeTrue()`.

**S5 · `Client.Specs/Focus/FocusingScreenSpecs.cs:120-125`**
- What: the When step "presses Shift+F10 and Enter" asserts `ShouldShowItemMenuWithFocusFocusedAsync()` between the two presses.
- Why: a When that asserts mixes action and check; known kind (see overlap table).
- Fix: with S2, a Given that ends in the open menu and a When that presses Enter; or a helper that waits without asserting (`WaitForItemMenuAsync`).
- Effort: S. Protected: yes.
- Status: Done in part, for the Domain and application specs, by the owner's decision of 2026-12-08: the same `SpecHelperRules` check fails on a `Should…` call in a Given or When step there. In the UI specs, a `Should…` helper in a Given or When step waits for the browser to settle along a path (here between Shift+F10 and Enter), so it stays.

**S6 · `Client.Specs/Support/RecordingBrowserPage.cs:7-18`**
- What: the property `FocusMoves` stands between `GoBackAsync` and `FocusWithoutRingAsync`, after the method of its kind.
- Why: member order; known kind (see overlap table).
- Fix: both properties first.
- Effort: S. Protected: yes.
- Status: Done on the owner's instruction of 2026-12-08 to finish the open spec findings (ADR-035): both properties first. Check: not added. `MemberOrderRules` orders members within one kind, and a property after a method is another kind, so it would not catch this.

## Overlap with earlier reviews

| Finding | Known as | Proposed check from now on |
| --- | --- | --- |
| A1 | `2026-12-07-bottom-bar-and-expand-collapse.md`, A1 | `SizeRules` in the architecture rules: fail on a type under `src/` longer than a limit in `eng/size-limits.txt` (for example 400 lines), with listed exceptions that name their review |
| A15 | `2026-12-06-editing-state-and-top-bar-fixes.md`, A3 (decided by its card A) | none: the shape is required by `StringWrapperRules`; the copy is the accepted price |
| A17 | `2026-12-05-slice-1-outline.md`, A2; `2026-12-07-bottom-bar-and-expand-collapse.md`, A3 | an architecture rule: `new ItemId(` in `src/ThoughtTree.Client.App` only in one named file (the node key's conversion) |
| U10 | `2026-12-06-editing-state-and-top-bar-fixes.md`, U2, U3 | extend `CloneRules` to `app.css`: a declaration block of three or more equal declarations in two rules fails |
| S1 | `2026-12-05-slice-1-outline.md`, S2 | no check fits (the meaning of a When step is not machine-readable); the AGENTS.md rule exists, so: one line in the reviewer brief of `.claude/commands/clean-code-review.md` "check each scenario's class against its When step" |
| S2 | `2026-12-05-slice-1-outline.md`, S3 | `SpecHelperRules`: fail on a scenario with a step starting with "When" after a step starting with "Then" |
| S5 | `2026-12-06-editing-state-and-top-bar-fixes.md`, S4 | `SpecHelperRules`: fail on a call of a `Should…` helper inside a step starting with "Given" or "When" |
| S6 | `2026-12-06-editing-state-and-top-bar-fixes.md`, S2 | extend `MemberOrderRules` from `src/` to `tests/specify/**/Support` and `tests/support` |

New kinds that a check could catch before they repeat: T1 (`NameRules`: fail on `Thought` in a type, member or test method name under `src/` and `tests/`, except constants of a texts class) and A3 (an analyzer warning for a lambda whose discard parameter shadows a captured local of the same type is not available; no check proposed).

## Decision cards for the owner

**Card A: the word for the focused item's title (T2)**
- (a) Keep "heading" for the title on the Focus page, as D-202 says ("Enter in the heading saves the title"), and rename only the Markdown side (`TypedHeading` → `TypedMarkdownHeading`, `TypingAHeadingSpecs` → `TypingAMarkdownHeadingSpecs`). Cost: renames in Client.App and two spec classes (protected). Risk: the glossary has no "Heading", so the next screen picks between "title" and "heading" again; D-155 also calls the items inside "formatted like headings".
- (b) Code, test ids, CSS and tokens say "title" for the Focus page's field (`title` test id is taken by the row, so for example `focus-title`, `focus-title-field`, `--text-size-focus-title`, `Writing.Title`, `WriteTitle`, `WritingTheTitleSpecs`); "heading" stays only for Markdown headings; D-202's wording stays as user-facing prose. Cost: renames in src and specs (protected); screenshot names change. Risk: the UX concept and the code use different words for the same field.
- (c) As (b), and D-202 and the glossary are updated: D-202 says "title" where it means the field, and the glossary gets a row "Heading: a Markdown heading line in a note; becomes an item (ADR-072)". Cost: (b) plus an edit of `docs/ux-concept.md` and `docs/architecture.md` (protected). Risk: a recorded owner decision is reworded after the fact.

**Owner's decision, 2026-12-07: option (c). Code, test ids, CSS and tokens say "title" for the focused item's title (`focus-title`, `Writing.Title`, `WritingTheTitleSpecs`); "heading" only for a Markdown heading. D-202 in `docs/ux-concept.md` says "title" too, and the glossary gets a row "Heading" (a Markdown heading in a note, which becomes an item).**

**Card B: the name of the item menu in the two languages (T4)**
- (a) Leave as is: "Item menu" / "Menü des Gedankens". No cost. Risk: screen reader users hear different concepts per language; English shows the code term "item" that D-140 keeps out of user texts.
- (b) Both say thought: "Thought menu" / "Menü des Gedankens". Cost: one resource text. Risk: an unusual English phrase; the term "item menu" of D-167 stays only in docs.
- (c) Both name the action, not the thing: for example "More for this thought" / "Mehr zu diesem Gedanken", or "Actions" / "Aktionen". Cost: two resource texts, UI specs that find the button by name. Risk: a wording the owner has not read on the phone yet; "More" is already the name of the bottom bar's ⋯.

**Owner's decision, 2026-12-07: option (c) with the texts "Actions" (English) and "Aktionen" (German); the UI specs that find the button by its name follow.**

**Card C: where Focus lives in the application layer (A1, A13, U1)**
- (a) Keep Focus in `OutlineScreen`; extract only helpers (A2 to A6) and move `NoteText` to `Outline/`. Cost: S. Risk: `OutlineScreen` stays near 650 lines; ADR-041's "navigation state per view, so several views can exist" stays unprepared, because the Focus trail is one list inside the one screen.
- (b) A `FocusTrail` type in `Client.App/Focus` owns the trail, the written field and the paste question; `OutlineScreen` holds one and forwards to it, and stays the one object the UI injects. Cost: M; the application specs stay as they are (they drive `OutlineScreen` through `Device`). Risk: forwarding methods on `OutlineScreen`; selection and keyboard moves inside a Focus still need both types.
- (c) A `FocusScreen` view model per Focus page in `Client.App/Focus`, sharing `TreeInMemory` with `OutlineScreen`; the outline keeps selection, editing and collapse, Focus its own selection inside the branch. Cost: L; the Client injects both, the application spec helper `Device` drives both (protected), `FocusAddress` routing changes. Risk: two selections and two edited lines to keep consistent when going back (D-131 selects the focused item in the outline); the largest change of the three.

**Owner's decision, 2026-12-07: option (b). A `FocusTrail` type in `Client.App/Focus` owns the trail, the written field and the paste question; `OutlineScreen` forwards to it.**

**Owner's decision, 2026-12-08 (on S2 and S5): UI specs cover only what the browser alone shows or wires, and each tap and key keeps one UI spec of its visible outcome; the variations of a rule live in the application or Domain specs. A UI scenario may follow one keyboard or touch path with a Then after each step, and is split where it chains separate commands. The Domain and application specs keep one behaviour per scenario. The owner approves the splits this needs in specs on `main` (ADR-035).**
