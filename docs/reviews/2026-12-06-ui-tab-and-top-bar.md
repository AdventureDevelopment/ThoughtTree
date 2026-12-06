# Clean-code review of the Tab focus and the top bar (PRs #33 and #37), 2026-12-06

TL;DR: an independent review of the production code that #33 (`e8535f5`: Tab moves the focus, D-196, `keep-keys.js` removed) and #37 (`8e868e4`: top bar with the tree's name, full-width lines, D-115, D-52, D-33) changed, plus the names and rules of the specs and spec helpers they changed. Both changes are small, and the inner loop is green. Two places make the eye stop hardest. First, a private flag in `OutlineLine` decides at the Tab keydown that the next blur keeps the line edited (U1). That is UI state in a component, which ADR-041 puts in Client.App. Second, the indentation alternates CSS custom properties by branch parity with no name that says why (U3). The tree name is a fixed resource text, while ADR-009 and the glossary derive it from the first top-level item (card A). 14 findings: 6 in the client UI, 3 in the application layer, 4 in specs and spec helpers, 1 on terms. 5 touch a protected path. 5 repeat a kind from earlier reviews and are marked "known". 3 needed an owner decision, decided 2026-12-06 (cards at the end). Carried out 2026-12-06 in the same pull request (#40): all 14 findings done; four of the five known kinds got their proposed check or rule (U1, U6, A1, S3), S1's check was not added (see S1).

## How the review ran

- One reviewer agent that did not build the code read AGENTS.md, `docs/adr/README.md` and the Accepted ADRs whose `applies_to` matches the changed files. Read in full: ADR-009, 032, 033, 035, 041, 045, 054, 063 and 064. Read for their rules: ADR-010, 027, 034, 039 and 042. It also read the UX decisions the changes name (D-33, D-52, D-69, D-115, D-196), open question 21, and the queue items on the tutorial, the keyboard UX and the tree list in `docs/plan/next-work.md`.
- Scope (owner, 2026-12-06): the `src/` diffs of `e8535f5^..e8535f5` and `8e868e4^..8e868e4`, plus the names and rules of the specs and spec helpers those commits changed. Harness, workflow and docs changes were read as context only. Summaries (`///`) are left out, because #38 removes them.
- Findings were formed first. The earlier files in `docs/reviews/` were read afterwards, and repeats are marked "known (file, finding id)".
- The inner loop ran on `main` at `8e868e4`. `dotnet test tests/specify/ThoughtTree.Client.App.Specs`: 131 passed. `dotnet test tests/specify/ThoughtTree.Client.Specs`: 59 passed in headless Chromium. `dotnet test tests/secure/ThoughtTree.Architecture.Rules`: 366 passed.
- A temporary UI scenario, not committed and deleted afterwards, probed two keyboard paths. Pressing Enter on Done after tabbing to it ends the editing and leaves the focus on a line. Shift+Tab from the title field ends the editing and moves the focus to the line (U2). No code was changed.
- "Protected" means the fix edits `tests/specify/**`, `tests/data/**`, the reference model, `docs/**` or an `eng/approved-*` list, which needs the owner's approval (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order (value against risk)

1. U3, U4, U6, A1: name the parity indentation, settle the heading-focus rule, typed tutorial text keys, a default-safe `TreeName` (src only, S each).
2. U1 with U2: move "Tab leaves the field but keeps the line edited" into `OutlineScreen` behind Client.App specs, and state what Shift+Tab from the field does in a UI spec (M).
3. U5: extend `CommentRules` to the CSS, JavaScript, HTML and Razor files under `src/` (S).
4. S1, S2, S4, A2: spec placement, a named way to tab to a control, test ids passed into the browser script, `TutorialTree.Empty` into the spec helper (protected, S each). Best done together with the item of `docs/plan/next-work.md` ("Open findings for the next spec and property change").
5. After the cards: A3 (card A), S3 (card B), T1 (card C).

## Client UI (`src/ThoughtTree.Client`)

**U1 · `src/ThoughtTree.Client/Outline/OutlineLine.razor.cs:16, 82, 92-101, 146-148`**
- What: `Edit` sets the private `bool tabsToToolbar` on a Tab keydown. `LeaveUnlessTabbedToToolbar` reads the flag on the next blur and clears it. If the flag is set, the blur does not end the editing.
- Why: two handlers depend on the browser's event order (keydown, then blur), and nothing in either handler says so. The name claims a destination ("to toolbar") that the code does not know: the flag only means "the next blur came from Tab". Whether a blur ends the editing is a UI decision, and ADR-041 rule 1 puts UI state and UI decisions into Client.App. There they would be covered by fast Client.App specs; here only a browser spec covers them.
- Fix: `OutlineScreen` owns it. For example, `Screen.TabOutOfField()` records a state such as `FieldExit { EndsEditing, KeepsEditing }` that the next `Screen.Leave(row)` consumes. Add Client.App specs: "after Tab, leaving the field keeps the line edited" and "leaving the field again after that saves it". The component then forwards `EditingKey.Tab` and the blur, and holds no flag.
- Effort: M. Protected: no (new specs are additions). Known in kind (2026-12-05-slice-1-outline.md, U6: focus state belongs in Client.App under ADR-041).
- Done: 2026-12-06, `OutlineScreen.TabFromTitleField` and `ShiftTabFromTitleField` record a `FieldExit` (`EndsEditing`, `KeepsEditing`) that the next `Leave` consumes; `OutlineLine` forwards the keys and the blur and holds no flag. New Client.App specs in `KeyboardNavigationSpecs`: after Tab the line stays edited; leaving the field again saves it. The proposed check is in `ComponentRules` with `eng/approved-component-fields.txt` (lists `holdsFocus`); it scans every `.razor.cs` under `src/`, not only `src/ThoughtTree.Client`.

**U2 · `src/ThoughtTree.Client/Outline/PressedKeys.cs:11`, `EditingKey.cs:9`**
- What: `EditingKey.Tab when pressed.ShiftKey => EditingKey.Other` turns Shift+Tab into "no key". So Shift+Tab from the title field falls through to the blur and ends the editing: the probe showed the line saved, selected and focused. No spec states this. D-196 specifies only Shift+Tab from the toolbar back to the field.
- Why: a reader of `Editing` sees Shift+Tab deliberately ignored and has to work out that "ignored" means "leaves like a tap elsewhere". `EditingKey.Tab` now silently means "Tab without Shift".
- Fix: keep a named value (`EditingKey.ShiftTab`) whose `case` calls the screen method that says the outcome, or, with U1, leaves through the same `Leave` on purpose. Add a UI spec: "Shift+Tab from the title field saves the line and gives the focus to it" (or whatever the owner reads D-196 to want there).
- Effort: S. Protected: no (a new spec is an addition).
- Done: 2026-12-06, `EditingKey.ShiftTab` calls `OutlineScreen.ShiftTabFromTitleField`, so the blur ends the editing on purpose. New specs: Client.App and UI "Shift+Tab from the title field saves the line and gives the focus to it" (D-196, D-94).

**U3 · `src/ThoughtTree.Client/Outline/OutlineLine.razor.cs:38`, `src/ThoughtTree.Client/wwwroot/css/app.css:52-70, 77`**
- What: `BranchClass` gives a branch's list the class `branch even` or `branch odd` by the parity of its children's level. `app.css` then has three custom properties (`--indent`, `--indent-of-odd`, `--indent-of-even`), and each parity adds one step to the indent of the other parity.
- Why: this is the slowest read of the two changes. The trick exists because a CSS custom property cannot refer to itself (`--indent: calc(var(--indent) + step)` is a cycle) and the CSP (ADR-045) blocks inline styles. Neither "even" nor "odd" says that, and the classes read like zebra striping. The `0px` start values are the only literal sizes in the outline rules (ADR-064 asks for tokens).
- Fix: name the classes and properties after what they carry, for example `branch at-even-level` and `--indent-of-even-level`. Add one approved CSS comment naming the CSS rule outside our code ("a custom property cannot refer to itself, so each level adds to the other parity's indent"). Optionally add a `--indent-none` token for the start values.
- Effort: S. Protected: no (only if the comment is listed in `eng/approved-comments.txt` once U5's check covers CSS: yes).
- Done: 2026-12-06, classes `branch at-even-level` and `at-odd-level`, properties `--indent-of-even-level` and `--indent-of-odd-level`, one approved CSS comment naming the CSS rule, start values from the new token `--indent-none`.

**U4 · `src/ThoughtTree.Client/wwwroot/css/app.css:41-43`, `src/ThoughtTree.Client/Root.razor:4`**
- What: `.tree-name:focus { outline: none; }` styles focus on a heading that has no `tabindex`. The reason sits in another file: `FocusOnNavigate Selector="h1"` in `Root.razor` focuses the first `h1` after each navigation. Before #37 the app had no `h1`, so this focus move is new with the top bar.
- Why: a reader of the CSS sees a rule for an element that cannot take focus. A reader of `Root.razor` does not know that the start focus now lands on the tree's name rather than on the tree's tab stop (ADR-033, ADR-041 focus state).
- Fix: decide what the start focus is. Either remove `FocusOnNavigate` (one page, no navigation; the focus starts on the page), or point its selector at the element that should take the focus and let the CSS rule name that element. In both cases a focus spec states the start focus.
- Effort: S. Protected: no (a new spec is an addition).
- Done: 2026-12-06, `FocusOnNavigate` and `.tree-name:focus` removed; the page starts with no focused element. New UI spec in `KeyboardNavigationScreenSpecs`: after the start the first Tab gives the focus to the first line of the tree (ADR-033).

**U5 · `src/ThoughtTree.Client/wwwroot/css/app.css:1`**
- What: the CSS header comment lists ids (D-33, D-42, D-52, D-54, D-115, ADR-064), and #37 added two of them. `CommentRules` scans only `*.cs` files (`tests/secure/ThoughtTree.Architecture.Rules/Harness/CommentRules.cs:57`), so CSS, JavaScript, HTML and Razor comments are unchecked.
- Why: AGENTS.md section 4b allows ids in summaries, traits and commit messages, never in inline comments. A list of decisions in a comment goes stale with the next decision.
- Fix: remove the ids, or the whole comment. Extend `CommentRules` to `*.css`, `*.js`, `*.html` and `*.razor` under `src/`, with the same approved list.
- Effort: S. Protected: no for the rule; yes for any comment added to `eng/approved-comments.txt`.
- Done: 2026-12-06, the id lists in the headers of `app.css` and `tokens.css` removed; `CommentRules` scans `*.css`, `*.js`, `*.html` and `*.razor` under `src/` with the same approved list.

**U6 · `src/ThoughtTree.Client/Outline/TutorialTexts.cs:12, 14`**
- What: the resource keys `"Tree"` and `"TreeName"` are bare strings at the indexer. `OutlineTexts` names its keys as constants.
- Why: a typo shows the key as the text at run time. `ResourceTextRules` checks that the `.resx` files match each other, but not that the code's keys exist.
- Fix: `public const string TreeName = nameof(TreeName);` on `TutorialTexts`. Rename the `Tree` key to `Lessons`, after `TutorialTree.Lessons`, which also avoids a clash with the method `Tree`.
- Effort: S. Protected: no. Known (2026-12-05-slice-1-outline.md, U2).
- Done: 2026-12-06, with card A: the one key is the constant `TutorialTexts.Outline` (the outline now starts with the top-level item, so neither `Tree` nor `Lessons` fits); the key `TreeName` is gone. The proposed check is in `ResourceTextRules` (no string literal as a text key).

## Application layer (`src/ThoughtTree.Client.App`)

**A1 · `src/ThoughtTree.Client.App/Outline/TreeName.cs:3`, `TutorialTree.cs:6`**
- What: `readonly record struct TreeName(string Text)` takes any string, and `default(TreeName).Text` is `null`. `new TreeName("")` stands for "no name". Next to it, `TitleText` guards `null`, returns `""` for a default value and has `Empty`.
- Why: two single-value text types in one folder are built in two ways. The difference makes a reader look for a reason that does not exist.
- Fix: give `TreeName` the shape of `TitleText` (null guard, `Text => this.text ?? ""`, `Empty`).
- Effort: S. Protected: no. Known in kind (2026-12-05-slice-1-outline.md, A5: `TitleText` coped with `null` until it got this shape).
- Done: 2026-12-06, `TreeName` has the shape of `TitleText` (null guard, `Text => this.text ?? ""`, `Empty`). The proposed rule is in AGENTS.md section 4b.

**A2 · `src/ThoughtTree.Client.App/Outline/TutorialTree.cs:6`**
- What: `TutorialTree.Empty` is used only by `tests/specify/ThoughtTree.Client.App.Specs/Support/Device.cs:14`. #37 gave it an empty tree name, so a screen built from it would show an empty top bar.
- Why: production code that exists for a test helper. A reader of `src/` looks for a caller that is not there.
- Fix: move it to `Device` (`new TutorialTree(new TreeName("Tutorial"), [])`), as `FirstStart` already builds its own tree.
- Effort: S. Protected: yes (`tests/specify/**`).
- Done: 2026-12-06, `TutorialTree.Empty` removed; the Client.App `Device` builds its own empty tutorial.

**A3 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:18, 21`, `src/ThoughtTree.Client/Outline/TutorialTexts.resx`, `TutorialTexts.de.resx`**
- What: the tree name comes from a resource text ("Tutorial"), is copied into `OutlineScreen` once and never changes. ADR-009 (rule 5) and the glossary ("Tree Name") take the tree name from the title of the first visible top-level item, with no event of its own. The tutorial's first top-level item is "1 👋 Welcome".
- Why: D-115 shows "Tutorial ▾" as an example, so the decision and the rule pull in different directions. If the code keeps a stored name, the next screens (tree list, queue item "Tree list from the name at the top"; More › Trees) are built on a name that the Domain does not know, cannot sync and cannot export.
- Fix: per card A.
- Effort: S to M, by option. Protected: no for code; yes for the tutorial outline or the glossary, by option. Owner decision: card A.
- Done: 2026-12-06, per card A (a): `Tree.Name` in the Domain is the title of the first visible top-level item (ADR-009, new `TreeNameSpecs`); `OutlineScreen.TreeName` is computed from it; `TutorialTree` holds no name. The tutorial's lessons sit under the top-level item "Tutorial" (EN and DE), recorded as D-199. Checked against D-197 and the features that exist: lesson 3's "Why:" line removed (D-197, answer 3); lessons 2 and 4 to 8, ▸, "Title ## note" and @@ stay out until their features exist (answer 1); the rest matches. Specs on `main` changed with it: `TutorialScreenSpecs` checks the welcome by title and the first item "Tutorial" with the name at the top; a Domain spec states an empty name for a tree without visible items, which `docs/architecture.md` section 5 shows as "Untitled" (new queue item).

## Specifications and spec helpers (`tests/specify/ThoughtTree.Client.Specs`), all protected

**S1 · `Outline/OutlineScreenSpecs.cs:40, 70`**
- What: the two D-196 scenarios press keys and check where the focus goes, but they sit in `OutlineScreenSpecs` (traits ADR-041, ADR-064). `KeyboardNavigationScreenSpecs` carries `ADR-033` and holds the other keyboard scenarios.
- Why: `dotnet test --filter "ADR=ADR-033"` misses the keyboard path for moving that D-196 introduces. AGENTS.md section 4a puts a scenario in the class named after what its When step does.
- Fix: move both to `KeyboardNavigationScreenSpecs`.
- Effort: S. Protected: yes. Known (2026-11-26-clean-code.md, S5; 2026-12-05-slice-1-outline.md, S2).
- Done: 2026-12-06, both D-196 scenarios moved to `KeyboardNavigationScreenSpecs`. The proposed check (a scenario calling `PressAsync` sits in a class tagged ADR-033) is not added: `KeyShortcutScreenSpecs` and the Escape scenario of `OutlineScreenSpecs` press keys for shortcuts, not navigation, so the check would misplace them; the rule of AGENTS.md section 4a stays the guard.

**S2 · `Outline/OutlineScreenSpecs.cs:82-89`**
- What: "When the user presses Tab three times and then Enter" reaches Move up only because Outdent and Indent come first in the toolbar. The intent "use Move up" is left for the reader to count out.
- Why: a reordered toolbar (D-54 marks its contents as an assumption) breaks the spec with a misleading failure ("Draft" not moved), and the step text hides the intent.
- Fix: add `Phone.TabToControlAsync(OutlineTexts.MoveUp)`, which presses Tab until that control holds the focus and fails after a bound. The step then reads "When the user tabs to Move up and presses Enter".
- Effort: S. Protected: yes.
- Done: 2026-12-06, `Phone.TabToControlAsync` presses Tab until the control holds the focus and fails after 20 presses; the step reads "When the user tabs to Move up and presses Enter".

**S3 · `Outline/OutlineScreenSpecs.cs:161`**
- What: `D_52_D_33_A_selected_nested_line_is_tinted_with_its_divider_across_the_full_width` cites D-52, which places the capture button and the bottom bar, and D-33, the Paper theme. No UX decision states that the dividers and the selection tint run edge to edge. The PR names "the reference sketches".
- Why: ADR-064 asks a UI spec to name the decision it secures. A reader who follows D-52 finds nothing about lines.
- Fix: per card B.
- Effort: S. Protected: yes (spec name; `docs/ux-concept.md` for a new decision). Known in kind (2026-12-05-slice-1-outline.md, S4: a scenario cited a decision that does not state its rule). Owner decision: card B.
- Done: 2026-12-06, per card B (a): D-198 records the full-width divider and tint with the bottom bar and Paper theme sketches; the spec is `D_198_A_selected_nested_line_is_tinted_with_its_divider_across_the_full_width`. The proposed check is in `TestPlacementRules` (every `D-n` in a test name has a row), the proposed rule in AGENTS.md section 4a.

**S4 · `Support/Phone.cs:25-40, 145-151`**
- What: `LineOfTitleScript` writes the test ids `item-title`, `item-line` and `outline` as literals inside the JavaScript, next to the `TestIds` constants. The result is read through `JsonElement.GetProperty("start")` and four more string names that must match the script. The tolerance `0.5` appears twice. `ShownLinesScript` above it (from slice 1) has the same test-id literals.
- Why: a renamed test id compiles and then fails as a JavaScript `null` error, not as "no line found". The property names are a second contract with no type.
- Fix: pass the test ids into the script as an argument object built from `TestIds`. Read the result into a private record (`LineBox(double Start, double Width, double OutlineWidth, …)`) with `EvaluateAsync<LineBox>`. Name the tolerance (`SubPixel`). Fail with a message when no title matches.
- Effort: S. Protected: yes.
- Done: 2026-12-06, both scripts take the test ids from `TestIds` as an argument and return typed records (`ShownLine`, `LineBox`); the tolerance is `SubPixel`; a missing title fails with a message.

## Terms

**T1 · `src/ThoughtTree.Client/TestIds.cs:11`, `Outline/OutlineLine.razor:161, 175`**
- What: #37 adds the test id `item-line` to the element whose CSS class is `row`, inside the component `OutlineLine` (the `li`, test id `item`). Its data is `OutlineRow` with `RowKey` and `RowState`. One element is now called line, row and item-line. ADR-063 and the glossary name "node" as the technical term for "how an item appears in the tree, its line and place; used in rendering and specifications".
- Why: the test id catalogue is to be named after the glossary (ADR-033, ADR-063). A reader cannot tell whether line and row are two things.
- Fix: per card C.
- Effort: S to M, by option. Protected: no for code; yes for the glossary, by option. Owner decision: card C.
- Done: 2026-12-06, per card C (a): the test id is `node` (`TestIds.Node`), not `item-node`, because "Node" is a glossary concept of its own, like `outline` and `tree-name`; `OutlineNode`, `NodeKey`, `NodeState`, `FocusKeepingNode`, the CSS classes `node`, `node-title`, `node-input` and the token `--node-height` follow. The component `OutlineLine` and the `li` class `line` stay: they render the item, and "line" is the UX word. The two screenshot scenarios on `main` say "line" instead of "row" in their names (`D_46_D_91_A_selected_line_...`, `D_46_D_54_A_line_being_edited_...`).

## Overlap with earlier reviews

- U1: known in kind (2026-12-05-slice-1-outline.md, U6). Proposed check: extend `ComponentRules` so that a `.razor.cs` file under `src/ThoughtTree.Client` declares no mutable instance field other than an `ElementReference`, except files listed in an approved list. Today that list would hold `OutlineLine.razor.cs` for `holdsFocus`, the after-render bookkeeping.
- U6: known (2026-12-05-slice-1-outline.md, U2). Proposed check: a Roslyn rule over `src/` that an `IStringLocalizer` indexer argument is never a string literal, only a constant of the texts class.
- A1: known in kind (2026-12-05-slice-1-outline.md, A5). No check can tell a wrapper's intent. Proposed rule for AGENTS.md section 4b: "A value type that wraps a string returns "" for its default value and has `Empty`, as `TitleText` does."
- S1: known (2026-11-26-clean-code.md, S5; 2026-12-05-slice-1-outline.md, S2; rule in AGENTS.md section 4a). Proposed check: extend `TestPlacementRules` so a scenario in `ThoughtTree.Client.Specs` that calls `PressAsync` sits in a class tagged `ADR-033`.
- S3: known in kind (2026-12-05-slice-1-outline.md, S4). Proposed check: a rule that every `D-n` in a scenario name exists as a row of the decision table in `docs/ux-concept.md`. That catches a wrong number, not a wrong decision, so add one short rule for AGENTS.md section 4: "Before you name a D-n in a spec, read its row; if no decision states the behaviour, ask the owner."
- New kinds, each with its check in the finding: CSS and other non-C# comments (U5, `CommentRules`).

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: where the name at the top comes from (A3)**
- (a) Follow ADR-009: the top bar shows the title of the first visible top-level item, computed from the tree. For the tutorial to read "Tutorial", its outline gets a top-level item "Tutorial" that holds the lessons (a change to D-197's outline). No stored name, nothing new to sync. Cost: the tutorial outline and its specs change. A user who places another item first renames the tree, as ADR-009 intends.
- (b) Keep the resource name for the tutorial only, as built, and record it as a tutorial exception in D-115 or in an amending ADR. Small. Risk: a name that no event carries. It is lost on export and on another device, and every later tree needs a different source.
- (c) Keep it as built until the tree list (queue item 24), and note in that item that the name then follows ADR-009. No change now. Risk: the top bar shows "Tutorial" now and "1 👋 Welcome" later, and specs written against "Tutorial" change with it.
- **Decided by the owner, 2026-12-06: (a)**. The name at the top is computed from the tree (ADR-009); the tutorial gets a top-level item "Tutorial" that holds the lessons. The owner adds: check that the tutorial's items are current, against D-197's outline and the features that exist now.

**Card B: which decision the full-width lines secure (S3)**
- (a) Record a new UX decision: "the divider and the selection tint of a line run across the full width; only the text is indented". Link the reference sketch, and rename the spec after it. The rule becomes findable. Cost: one row in `docs/ux-concept.md`.
- (b) Cite the decision whose sketch shows full-width lines (the Paper theme sketch of D-33, or the outline sketch it belongs to), and drop D-52 from the name. No new decision. Risk: the behaviour stays implicit in a picture, and the next reviewer has to open the sketch to check it.
- (c) Keep the name as built. No change. Risk: D-52 keeps pointing a reader at the bottom bar.
- **Decided by the owner, 2026-12-06: (a)**. A new UX decision records that the divider and the selection tint of a line run across the full width and only the text is indented; it links the reference sketch, and the spec is renamed after it.

**Card C: one technical term for an item's line on the screen (T1)**
- (a) Use the glossary's "node": the test id becomes `item-node` or `node`, and over time `OutlineRow`, `RowKey`, `RowState` and the CSS class `row` follow. The code and the glossary agree. Cost: a rename across Client.App, Client and specs (M, partly protected).
- (b) Add "line" to the glossary as the on-screen form of a node (or replace "node" with it), and keep `OutlineLine` and `item-line`. Rename `row` and `OutlineRow` to line. Matches the word the UX decisions use (D-93, D-95: "a new empty line"). Cost: a glossary change (protected) and a rename of the row types (S to M).
- (c) Keep line, row and item-line as built. No change. Risk: three words for one element, and the test id catalogue no longer follows ADR-063.
- **Decided by the owner, 2026-12-06: (a)**. "Node" is the technical term, as ADR-063 and the glossary say; the test id, the row types and the CSS class follow.
