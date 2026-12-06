# Clean-code review of the edited line and the top-bar fixes (PRs #39 and #40), 2026-12-06

TL;DR: carried out on `review-ui-33-37` after card A (option a, owner, 2026-12-06); every finding is done, S3 and S4 with the limits their status lines name. An independent review of `4a5c004..4559504` on `review-ui-33-37`: #39 (edited line as a tinted row, titles on up to two lines) and all of #40 (the fixes of `docs/reviews/2026-12-06-ui-tab-and-top-bar.md`, the merge of main with the node renames, and the tutorial line in "9 ✨ Ready?", D-145, D-199). The changes are small and the inner loop is green. Two places make the eye stop hardest. First, the parser of the tutorial's indented text exists three times: in the Client and in two spec helpers (A4). Second, the CSS for the title field needs a hidden copy of the draft that nothing names, and its rules are spread over six blocks that override each other (U2, U3). Smaller findings: names of the title's parts, typing a line break, the one-shot Tab flag and the spec helper `Phone`. 17 findings: 1 in the Domain, 4 in the application layer, 4 in the client UI, 5 in specs and spec helpers, 3 in the harness. 7 touch a protected path. 6 repeat a kind from earlier reviews and are marked "known". 1 needs an owner decision (card A at the end).

## How the review ran

- One reviewer agent that did not build the code read AGENTS.md, `docs/adr/README.md` and the Accepted ADRs whose `applies_to` matches the changed files. Read for their rules: ADR-009, 027, 032, 033, 035, 041, 042, 054, 063 and 064. It also read the UX decisions the changed specs name (D-46, D-54, D-91, D-93, D-94, D-115, D-145, D-196, D-197, D-198, D-199) and the glossary in `docs/architecture.md` section 12 ("Node", "Tree Name", "Archive").
- Scope (owner, 2026-12-06): `git diff 4a5c004817deff7a7fc1b6572a8c35a1c272dafa..4559504`, read in full for `src/`, `tests/` and `eng/`. The docs and agent-file changes were read as context only. The whole branch was read where the diff pointed to it (`OutlineScreen`, `OutlineLine`, `Phone`, `Device`, `Texts`).
- Findings were formed first. The earlier files in `docs/reviews/` were read afterwards, and repeats are marked "known (file, finding id)".
- The inner loop ran on `4559504`: `dotnet test tests/specify/ThoughtTree.Client.App.Specs` 151 passed, `tests/specify/ThoughtTree.Domain.Specs` 201 passed, `tests/secure/ThoughtTree.Architecture.Rules` 391 passed, `tests/specify/ThoughtTree.Client.Specs` 91 passed in headless Chromium. No code was changed.
- "Protected" means the fix edits `tests/specify/**`, `tests/data/**`, the reference model, `docs/**` or an `eng/approved-*` list, which needs the owner's approval (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order (value against risk)

1. D1, A1, A2: `Title.Empty` and a plain `Tree.Name`, one branch for a typed line break, a switch over `FieldExit` (src only, guarded by the specs, S each).
2. U1, U3, U2: one word per part of the title in classes and tokens, one CSS block per element, a name for the field that grows with its draft (Client, S each; U2's comment needs an approved line).
3. H1, H2, H3: names and one enumeration in the architecture rules (S each).
4. A4: one parser of the tutorial text in Client.App, reused by both spec projects (M, protected for the spec helpers).
5. S1 to S5: `Phone`'s page scripts and assertion names, an `EditAsync` helper, waits in Given steps, a stale step text (protected, S to M). Best done together with the item "Open findings for the next spec and property change" of `docs/plan/next-work.md`.
6. After card A: A3. U4 can go with any step.

## Domain (`src/ThoughtTree.Domain`)

**D1 · `src/ThoughtTree.Domain/Outline/Tree.cs:50`**
- What: `Name => this.TopLevelOrder.Select(id => this.Items[id]).FirstOrDefault(IsLive)?.Title ?? new Title("")` builds a new empty title on every read, because `Title` has no `Empty`. The line also reads items with `this.Items[id]`, while the members around it use `Get` and `Find`.
- Why: AGENTS.md section 4b gives every value type that wraps a string an `Empty`, as `TitleText` and `TreeName` have. `Title` is the Domain's own string wrapper and the only one without it. `new Title("")` makes the reader check what normalising an empty string does.
- Fix: add `public static Title Empty { get; } = new("");` and write `this.TopLevelOrder.Select(this.Get).FirstOrDefault(IsLive)?.Title ?? Title.Empty`.
- Effort: S. Protected: no. Known in kind (2026-12-06-ui-tab-and-top-bar.md, A1).
- Status: Done in a387a99 (`Title.Empty`, `Tree.Name` through `Get`); check `StringWrapperRules` in ef9ca3a, which also gave `Note` its `Empty`.

## Application layer (`src/ThoughtTree.Client.App`)

**A1 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:82-95`, `TitleText.cs:25-27`**
- What: `Type` computes `nests` first, then checks `draft.HasLineBreak()`, and uses `nests` only in the `else if`. `HasLineBreak()` is `this != this.WithoutLineBreaks()`: it builds a new string to answer yes or no.
- Why: the reader works out that the first branch never needs `nests`, and that typing a line break means Enter (D-93). The name `Type` does not show that branch. The comparison is correct only because both members use the same `ReplaceLineEndings`, which the reader has to look up.
- Fix: branch first and return: `var withoutBreaks = draft.WithoutLineBreaks(); if (withoutBreaks != draft) { this.EnterAfterTyping(withoutBreaks); return; }`, then compute `nests`. Remove `HasLineBreak()`.
- Effort: S. Protected: no.
- Status: Done in 66a3db9.

**A2 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:125-137`**
- What: `Leave` reads and resets the one-shot `nextFieldExit` and then compares it: `exit == FieldExit.EndsEditing && this.IsEdited(node)`. `ShiftTabFromTitleField()` sets `EndsEditing`, which is the value the field already holds unless a Tab's blur never came.
- Why: AGENTS.md section 4b branches on a state with a switch expression without `_`, so a new value fails the build. With `==`, a third `FieldExit` compiles and falls into "keeps editing". `ShiftTabFromTitleField` reads as a no-op; its job (drop a Tab that did not leave the field) is in no name and no spec.
- Fix: `var endsEditing = exit switch { FieldExit.EndsEditing => this.IsEdited(node), FieldExit.KeepsEditing => false };`. Either name what Shift+Tab does (`ForgetTabFromTitleField`) or add a Client.App spec for it: "Shift+Tab after a Tab that did not leave the field still saves the line".
- Effort: S. Protected: no (a new spec is an addition).
- Status: Done: the switch in 66a3db9; the spec "Shift+Tab after a Tab that did not leave the title field still saves the line" in 9b85bd3 (Client.App.Specs, an addition); the name `ShiftTabFromTitleField` stays. Check: `StateSwitchRules` fails on `==` or `!=` with a value of a `src/` enum (2d43daa).

**A3 · `src/ThoughtTree.Client.App/Outline/TreeName.cs:5-21`, `TitleText.cs:5-32`**
- What: `TreeName` is now a copy of `TitleText`'s shape (null guard, `Text`, `Empty`, `ToString`, `From(Title)`). `TreeName.Empty` has no caller in `src/` or `tests/`. #40 gave it `Empty` because the AGENTS.md rule asks for one (2026-12-06-ui-tab-and-top-bar.md, A1).
- Why: two AGENTS.md rules pull in different directions. Section 4b says "a value type that wraps a string … has `Empty`", and also "name what needs it in the current change; if nothing does, do not add it". A reader of `TreeName` looks for the caller of `Empty`.
- Fix: per card A.
- Effort: S. Protected: no for code; yes for AGENTS.md, by option. Owner decision: card A.
- Status: Done by card A, option (a): `TreeName.Empty` stays; the rule in AGENTS.md section 4b now says "also without a caller" (c1f909d).

**A4 · `src/ThoughtTree.Client/Outline/TutorialTexts.cs:10-31`; `tests/specify/ThoughtTree.Client.App.Specs/Support/Device.cs:24-28, 143-155`; `tests/specify/ThoughtTree.Client.Specs/Support/Texts.cs:10, 19-31`**
- What: the format of the tutorial's text (one line per item, two spaces per level) is parsed three times. `TutorialTexts` has `LevelIndent`, `ItemsAt` and `LevelOf`. `Device` copies `ItemsAt` and `LevelOf` line for line. `Texts` has its own `LevelIndent`, `LevelOf` and the split on line breaks.
- Why: the three copies must agree. A change of the format (for example a note line or `▸`, D-197) has to be made three times, and two of the copies are in protected spec helpers. `TutorialTexts` is both a text-key class and a parser.
- Fix: move the parser to Client.App as `TutorialTree.Parse(string outline)`, next to the type it builds. `TutorialTexts.Tree` becomes `TutorialTree.Parse(texts[Outline].Value)`. `Device.FirstStart` joins its lines and calls `Parse`. `Texts.TutorialFollowedBy` renders the parsed tree with `OutlineText`.
- Effort: M. Protected: yes (the two spec helpers). Known in kind (2026-12-05-slice-1-outline.md, S6: one text format, one renderer).
- Status: Done in b5d919f: `TutorialTree.Parse` in Client.App, used by `TutorialTexts`, `Device.FirstStart` and `Texts`; the level of an indented spec line comes from `OutlineText.DepthOf` in `tests/support`. `Parse`'s string parameter is listed in `eng/approved-primitives.txt`. Check: `CloneRules` (92c5e6b).

## Client UI (`src/ThoughtTree.Client`)

**U1 · `src/ThoughtTree.Client/Outline/OutlineLine.razor:1, 6-9, 23-24`, `wwwroot/css/tokens.css:7, 27`, `wwwroot/css/app.css:82-140`**
- What: after card C of the earlier review, the parts of one item on the screen are named like this: `li` class `line`, test id `item`. Box `div` class `node`, test id `node`. Shown title class `node-title`, test id `item-title`. Field wrapper class `title-field`. Textarea class `node-input`, test id `item-title`. The token `--line` is the divider colour, `--line-width` its width, and `--line-height` the text's line height.
- Why: the title is "node-…" in one class and "title-…" in the next, and the field is `title-field` around a `node-input`. "line" means the list element, the divider and the typographic line height. A reader cannot tell from a class which part it styles. D-198 calls the divider "divider".
- Fix: keep the decided words (`line` for the `li`, `node` for the box, card C) and name the title's parts after the title: `node-title` stays, `title-field` stays, `node-input` becomes `title-input`. Rename the tokens `--line` and `--line-width` to `--divider` and `--divider-width`.
- Effort: S. Protected: no. Known in kind (2026-12-06-ui-tab-and-top-bar.md, T1).
- Status: Done in f15505c (`title-input`, `--divider`, `--divider-width`). Sketches and prototypes under `docs/ux` keep the old names: they record what was shown. Rule in AGENTS.md section 4b (c1f909d).

**U2 · `src/ThoughtTree.Client/Outline/OutlineLine.razor:23`, `wwwroot/css/app.css:107-129`**
- What: the field grows to two lines through a hidden copy of the draft. `data-draft` repeats the title in the markup, and `.title-field::after { content: attr(data-draft) " "; visibility: hidden; }` shares one grid cell with the textarea, so the copy sets the cell's height. Nothing names the trick or the trailing `" "`.
- Why: this is the slowest read of the change. A reader sees the title twice in the DOM, a pseudo-element that is never visible, and a grid with one cell, and has to know the CSS behaviour behind it: a textarea does not size to its content.
- Fix: name the wrapper after what it does (for example `field-sized-by-draft`). Add one approved CSS comment that names the CSS behaviour: "A textarea does not grow with its text, so a hidden copy of the draft sizes the grid cell both share." If `field-sizing: content` works in all three browsers of the push gate, it replaces the copy.
- Effort: S. Protected: yes (the comment line in `eng/approved-comments.txt`).
- Status: Done in f15505c: the approved CSS comment. The wrapper keeps the name `title-field`, which U1 keeps; `field-sizing: content` is not in Firefox, one of the three push-gate browsers.

**U3 · `src/ThoughtTree.Client/wwwroot/css/app.css:82-139`**
- What: three elements (shown title, field wrapper, textarea with its hidden copy) are styled in six blocks of shared selectors: `.node-title, .title-field`, `.node-title, .node-input, .title-field::after`, `.node-title`, `.title-field`, `.title-field::after`, `.node-input, .title-field::after`, `.node-input`. `padding-block` is set on `.title-field` and set to `0` on `.node-input, .title-field::after`. The shown title gets its vertical space from `margin-block`, the field from `padding-block`.
- Why: to know one element's final style, the reader rebuilds the cascade over six blocks. Two mechanisms for the same space make the reader wonder whether the edited and the shown line differ in height on purpose (D-54, D-91 ask that they do not).
- Fix: one block per element, plus one shared block for the text metrics (`padding-inline`, `overflow-wrap`, `font`). Use the same mechanism for the vertical space of the shown title and the field.
- Effort: S. Protected: no.
- Status: Done in f15505c: one block per element, one shared block for the text metrics; the shown title and the field both use `margin-block`.

**U4 · `src/ThoughtTree.Client/Outline/EditingKey.cs:9`, `PressedKeys.cs:9-17`**
- What: `Named` maps a browser key to an `EditingKey` by comparing `ToString()` with the key name. `ShiftTab` is not a browser key name. It is derived from `Tab` with Shift.
- Why: one enum holds two kinds of values: browser key names and a combination. A reader of `Named` sees that a browser key "ShiftTab" would match. That never happens, but the reader has to work that out.
- Fix: keep `ShiftTab`, and in `Editing` map the browser keys first and the combination after, with a name for each step (`var key = Named(...)` and `key is EditingKey.Tab && pressed.ShiftKey`). Or move the combinations into their own switch in `PressedKeys`.
- Effort: S. Protected: no.
- Status: Done in 0c86c8e (first option).

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `tests/specify/ThoughtTree.Client.Specs/Support/Phone.cs:10-105, 107`**
- What: `Phone` has grown to 386 lines with seven page scripts. Four of them repeat "find the title element by its text" and "read a title: the textarea's value or the text". They do it in two variants: `LineOfTitleScript` and `MarksOfLineScript` read `textContent` only, so they cannot find an edited line. `LineOfTitleScript` checks for a missing title, `MarksOfLineScript` does not. `'rgba(0, 0, 0, 0)'` is written in `MarkedAsSelectedScript` and again as `TransparentColour` in C#.
- Why: a reader compares seven scripts to see which differences are on purpose. A spec that probes an edited line with the wrong script fails with a JavaScript `null` error, not with "no line found".
- Fix: move the scripts into one class (`OutlinePageScripts`), or one `.js` file added once with `AddInitScriptAsync`, that defines `titleOf(element)` and `nodeOfTitle(ids, title)`. Each probe then is a few lines. Pass `TransparentColour` in with the test ids.
- Effort: M. Protected: yes.
- Status: Done in 530ca99: `OutlinePageScripts` with an init script (`titleOf`, `titleElementOf`, `nodeOfTitle`, `colourOf`).

**S2 · `tests/specify/ThoughtTree.Client.Specs/Support/Phone.cs:121-125, 154, 237-260`**
- What: member order: a `const` (`ToolsOfDebugBuilds`) after a `static readonly`, and the private static `OpenAsync` between public methods. Assertion names follow two patterns: `ShouldShowAsync`, `ShouldMarkOnlyAsSelectedAsync`, but `TreeNameShouldBeAsync`, `SelectedLineShouldShowOnlyItsTintAsync`, `EditedLineShouldBeTintedWithTheAccentCaretAsync`. `ShouldMarkOnlyAsSelectedAsync` compares a built string `"selected: X; tinted: X"`.
- Why: in a 386-line helper the reader finds members by order and by name. The built string is there so that `LookUntilAsync` can compare two values. Nothing names that.
- Fix: order constants, fields, constructor, public members, then private members. Use one pattern, `Should…Async`. Name the string after what it holds (`var onlyThisLine = SelectionMarks.Of(title)`), or compare a record with an equality of its own.
- Effort: S. Protected: yes.
- Status: Done in 530ca99: member order, `Should…Async` names, `SelectionMarks` record.

**S3 · `Client.Specs/Outline/OutlineScreenSpecs.cs:120-121, 194-195`, `OutlineScreenshotSpecs.cs:68-69, 99-100`, `KeyboardNavigationScreenSpecs.cs:103-106`**
- What: "with 'Ideas' being edited" is spelled as `TapAsync` twice (or `TapAsync` and `TypeAsync`) in Given steps and in When steps whose behaviour is not the double tap.
- Why: `Device.Edit` does this for the Client.App specs. The UI specs got `WriteAsync` but no counterpart for editing.
- Fix: `Phone.EditAsync(title)`. Keep the two taps where the When step specifies them (D-91, `OutlineScreenSpecs.cs:55-56, 153-154`).
- Effort: S. Protected: yes. Known (2026-12-05-slice-1-outline.md, S5).
- Status: Done in 530ca99: `Phone.EditAsync` in `OutlineScreenSpecs` (D_54_D_91 When step, D_91_D_93 Given step) and both editing scenarios of `OutlineScreenshotSpecs`. `KeyboardNavigationScreenSpecs.cs:103-106` keeps one tap: the written line is already selected there, so a second tap would miss. The clone check for repeated step sequences is not added: `CloneRules` covers method bodies only.

**S4 · `Client.Specs/Outline/KeyboardNavigationScreenSpecs.cs:40, 62, 107`**
- What: three Given steps end with an assertion (`ShouldSelectAndFocusAsync("Ideas")`, `ShouldShowAsync(...)`). The assertion waits until the app has settled before the When step runs.
- Why: a reader sees a Then inside a Given and wonders whether the scenario specifies two behaviours. The real reason, waiting for the page, is in no name.
- Fix: a named wait in `Phone` (`WaitUntilSelectedAsync`, `WaitUntilShownAsync`) that the Given steps call, or let `TapAsync` and `TypeAsync` wait for the render they cause.
- Effort: S. Protected: yes. Known in kind (2026-12-05-slice-1-outline.md, S3; 2026-11-26-clean-code.md, S7: steps that do not read Given, When, Then).
- Status: Done in 530ca99: `WaitUntilSelectedAsync` and `WaitUntilShownAsync` in the three Given steps. The check waits with H4 of `docs/reviews/2026-11-26-clean-code.md` (item "Rest of the clean-code review" of `docs/plan/next-work.md`), which needs the owner's answers first.

**S5 · `Client.Specs/Outline/OutlineScreenshotSpecs.cs:22`**
- What: the step text reads "Then each outline starts with the tutorial's welcome". It asserts `Texts.TutorialFirstLine`, which #40 renamed from `TutorialWelcome`. Since D-199 the first line is "Tutorial".
- Why: the step text no longer says what the step checks. The rename of the helper did not reach the step that calls it.
- Fix: "Then each outline starts with the tutorial's top-level item".
- Effort: S. Protected: yes.
- Status: Done in 530ca99: "Then each outline starts with the tutorial's top-level item". Rule in AGENTS.md section 4a (c1f909d).

## Harness (`tests/secure/ThoughtTree.Architecture.Rules`)

**H1 · `Harness/CommentRules.cs:69-85`**
- What: `MarkupPatterns` holds the comment patterns for `.css` and `.js` as well as `.html` and `.razor`. `CommentsIn` uses the dictionary or falls back to the C# parser.
- Why: CSS and JavaScript are not markup. The reader of `CommentsIn` looks for where styles and scripts are handled.
- Fix: rename to `CommentPatternByExtension`.
- Effort: S. Protected: no.
- Status: Done in 453aaf5.

**H2 · `Harness/ComponentRules.cs:17-36`**
- What: both new facts enumerate `Repository.Files("src", "*.razor.cs").SelectMany(file => MutableFieldsIn(...))`.
- Why: the two facts must see the same set of fields. A change to one enumeration (for example adding `tests/`) breaks the stale-line check without a failure.
- Fix: `private static IEnumerable<string> AllMutableComponentFields()`, used by both.
- Effort: S. Protected: no.
- Status: Done in 453aaf5.

**H3 · `Support/Repository.cs:31`**
- What: `IsBuildOutput` is a chain of five `parts.Contains(...)` joined with `||`. #40 added `StrykerOutput` to the end.
- Why: each new tool output folder makes the line longer. The list of folders is data, not logic.
- Fix: `private static readonly string[] BuildOutputFolders = ["bin", "obj", "TestResults", "node_modules", "StrykerOutput"];` and `parts.Intersect(BuildOutputFolders).Any()`.
- Effort: S. Protected: no.
- Status: Done in 453aaf5.

## Overlap with earlier reviews

- D1: known in kind (2026-12-06-ui-tab-and-top-bar.md, A1). That review proposed only a rule for AGENTS.md. Proposed check: a `StringWrapperRules` case in the architecture rules: a `readonly record struct` under `src/` whose only instance field is a `string` guards `null` in its constructor and declares a static `Empty`. This depends on card A.
- A4: known in kind (2026-12-05-slice-1-outline.md, S6; rule in AGENTS.md section 4a: one text format, one renderer). Proposed check: a clone rule in the architecture rules that fails when a method body of three or more statements appears token for token in two files under `src/` or `tests/`. It would have caught `ItemsAt` and `LevelOf`.
- U1: known in kind (2026-12-06-ui-tab-and-top-bar.md, T1). No check can judge a word. Proposed rule for AGENTS.md section 4b: "Name a CSS class, a design token and a test id after the glossary word of the part it styles or marks; parts of one thing share its word."
- S3: known (2026-12-05-slice-1-outline.md, S5). The same clone rule as for A4, applied to sequences of two or more statements that repeat in three or more step lambdas of one project, would catch it.
- S4: known in kind (2026-12-05-slice-1-outline.md, S3; 2026-11-26-clean-code.md, S7). Proposed check: extend the proposed `SpecConventionRules` (2026-11-26-clean-code.md, H4) so that the lambda of a step whose text starts with "Given" calls no method whose name starts with `Should`.
- The Domain spec `TreeNameSpecs` says "archives" in its step texts and calls `Log.Delete`. This is known (2026-11-29-item-10-sweep.md: `ItemDeleted` against the term "Archive", ADR-091) and not repeated as a finding.
- New kinds, each with its check: a comparison with `==` or `!=` against a value of a `src/` enum (A2). Proposed check: extend `StateSwitchRules` to fail on such a comparison outside a switch. A step text left behind when a helper is renamed (S5): no check can read intent. Proposed rule for AGENTS.md section 4a: "When you rename a spec helper, read the step texts of every scenario that calls it."

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: `Empty` on a string wrapper that no code calls (A3, D1)**: decided (a), owner, 2026-12-06.
- (a) Keep the rule of AGENTS.md section 4b as it stands: every value type that wraps a string has `Empty`, also without a caller. `TreeName.Empty` stays, `Title` gets `Empty` (D1). Consequence: all wrappers have one shape, and a check can enforce it (proposed with D1). Risk: members with no caller in `src/`, against the rule "name what needs it", and the reader keeps looking for the caller.
- (b) Narrow the rule: a string wrapper guards `null` and returns `""` for its default value; it gets `Empty` only when a caller needs it. `TreeName.Empty` goes; `Title.Empty` comes with D1, which uses it. Consequence: no member without a caller. Risk: the shape differs between wrappers, and a check can enforce only the null guard and the default.
- (c) Drop `TreeName` and let `OutlineScreen.TreeName` return `TitleText`, because the tree name is the title of an item (ADR-009, glossary "Tree Name"). Consequence: one wrapper less and no duplicate shape. Risk: the type no longer tells a tree name from a title. The glossary keeps them as two terms, and a later tree list (D-115) passes names where a title would also compile.
