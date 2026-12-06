# Clean-code review of slice 1 (outline in memory), 2026-12-05

TL;DR: an independent review of commits `3664b89^..1c0dd82` on `slice-1-outline` (application layer, Blazor client, `Client.App.Specs`, the UI spec harness `Client.Specs`, CI and docs). The slice is small, its specs read as the UX decisions they name, and the inner loop is green. The largest finding is architectural: the command logic (where indent, outdent and move put an item, and how events are stamped) sits in Client.App, where ADR-027 and architecture.md section 5 put it in the Domain (A1). The rest is mostly hidden couplings, repeated conversions and spec shape. 25 findings: 10 in the application layer, 6 in the client UI, 7 in specs, 2 in the harness. 8 touch a protected path (all `tests/specify`), U2 in part. 4 repeat a kind from earlier reviews and are marked "known". 3 needed an owner decision (cards at the end, decided by the owner on 2026-12-05: A (b), B (a), C (b)): Escape also reverts the moves of the current edit through undo events (ADR-059); the outline follows the ARIA tree pattern; a class's primary-constructor parameters only assign `readonly` fields, checked by a Roslyn rule.

## How the review ran

- One reviewer agent that did not build the code read AGENTS.md, `docs/adr/README.md` and the Accepted ADRs whose `applies_to` matches the slice's files: ADR-002, 013, 027, 029, 032, 033, 034, 035, 039, 041, 042, 045, 053, 054, 059, 063, 064, 065, 067, 075 (rules read in full), plus the UX decisions the specs name (D-2, D-3, D-54, D-75, D-76, D-91, D-93 to D-95, D-100) and open question 21 of `docs/ux-concept.md`.
- Every file the slice changes under `src/`, `tests/`, `eng/` and `.github/` was read; the Domain types the slice uses (`Tree`, `Title`, `Events`) were read as context.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards, and repeats are marked "known (file, finding id)".
- The inner loop ran on the branch head: `dotnet test tests/specify/ThoughtTree.Client.App.Specs` (74 passed), `dotnet test tests/specify/ThoughtTree.Client.Specs` (16 passed, headless Chromium), `dotnet test tests/secure/ThoughtTree.Architecture.Rules` (327 passed). No code was changed.
- "Protected" means the fix edits `tests/specify/**`, `tests/data/**`, the reference model or `docs/**`, which needs the owner's approval (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order (value against risk)

1. A6, A7, A5, A2: remove the dead `Draft` property, name what `EndEditing` returns, one pair of title conversions and one pair of row-key conversions (src only, guarded by the specs, S each).
2. A1 with A3, A4, A8: move the command logic (`Place` and event stamping) into the Domain behind Domain specs; `Find(...)!`, the "children of a maybe-top-level parent" copies and the `self` lambdas disappear with it (src plus new Domain specs, M). Card A (decided: (b)): moves of an existing line stay written at once, and Escape reverts them through undo events.
3. U1, U4, U3, U2: one code file for the outline page, a named way to keep the field focused, the toolbar symbols in one catalogue, typed text keys with a resource-parity check (Client and a new rule, S to M).
4. U6: give focus back to the row when editing ends (Client.App state plus Client, M); card B (decided: (a)) with it.
5. H1, H2: one browser-install script, one error filter in the UI spec phone (S).
6. S1 to S7: spec texts, topics and helpers (protected, M), best together with the item of `docs/plan/next-work.md` ("Open findings for the next spec and property change").

## Application layer (`src/ThoughtTree.Client.App`)

**A1 · `src/ThoughtTree.Client.App/Outline/Place.cs:16-39`, `TreeInMemory.cs:17-32`**
- What: the decisions which events a user action writes live in Client.App: `Place.Indented`, `Outdented`, `MovedUp`, `MovedDown` decide the new parent and sibling (ADR-004 order), and `TreeInMemory` builds `ItemCreated`, `ItemTitleChanged`, `ItemMoved` and advances the hybrid clock itself (`highestClock`).
- Why: ADR-027 rule 1 and ADR-053 put "the command logic that decides which events a user action writes" into ThoughtTree.Domain; architecture.md section 5 (Command Handler row) says Client.App only calls it. In Client.App the logic escapes the Domain's mutation tests (Stryker runs on Domain only), the properties and the later simulation, and slice 2 would build storage on top of it.
- Fix: Domain functions such as `OutlineCommands.Indent(tree, item)` returning the target place, and a Domain stamp (device, clock from the log's highest clock, event id, action id) that builds the events; `TreeInMemory` keeps only the projector and calls them; new Domain specs first. The new line not yet in the tree keeps its place in the screen state, computed by the same Domain function with no item.
- Effort: M. Protected: no (new specs only). Known in part (2026-11-26-domain-core.md, design/L7: no API gives the highest clock in the local log).
- Done: 2026-12-05, `OutlineCommands` in the Domain places an item for every move, Add here and Enter, and builds the events from a `Stamp` stamped after `Projector.HighestClock`; `TreeInMemory` only writes and projects; new Domain specs in `OutlineCommandSpecs`. The proposed check is `EventConstructionRules` (the application layer calls no constructor of a Domain event).

**A2 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:26, 157, 173`**
- What: `Tap` turns a row key into an item with `new ItemId(row.Value)`; that only works because `RowOf` builds a plain row's key as `new RowKey(item.Id.Value)`, while an edited line's key is `"{item}/{moves}"`.
- Why: two lines 130 apart must agree on a format no type states; a change to either breaks tapping without a compile error.
- Fix: one private pair `KeyOf(ItemId)` and `ItemOf(RowKey)` next to each other (or `RowKey.Of(ItemId)` with the edited-line key built from it).
- Effort: S. Protected: no.
- Done: 2026-12-05, one private pair `KeyOf` and `ItemOf` in `OutlineScreen`; the edited line's key builds on `KeyOf`.

**A3 · `OutlineScreen.cs:29, 58, 131, 141`, `Place.cs:10, 20`**
- What: six `this.tree.Tree.Find(item)!` with the null-forgiving operator.
- Why: the eye stops at each `!` and has to prove the item exists; a stale selection would throw a `NullReferenceException` far from the cause.
- Fix: a Domain `Tree.ParentOf(ItemId)` and `Tree.Get(ItemId)` that throw a named exception on an unknown id; most uses go away with A1.
- Effort: S. Protected: no.
- Done: 2026-12-05, `Tree.Get` and `Tree.ParentOf` throw `KeyNotFoundException` on an unknown id; no `Find(...)!` is left in `src/`.

**A4 · `Place.cs:41-47`, `OutlineScreen.cs:125-131, 139`**
- What: "children of a parent, or the top level when the parent is null" is written three times, and "last of a list or null" twice (`LastOf`, `topLevel[^1]`).
- Fix: `Tree.ChildrenOf(ItemId? parent)` in the Domain (it already reads `FirstOf(null)` for the top level), `LastOrDefault()` for the rest.
- Effort: S. Protected: no.
- Done: 2026-12-05, `Tree.ChildrenOf(ItemId? parent)` gives the top level for no parent; one `LastOf` in `OutlineCommands`.

**A5 · `OutlineScreen.cs:14, 29, 103, 109, 120, 157`, `TitleText.cs:6-8`**
- What: `new TitleText(x.Title.Text)` and `new Title(draft.Text)` are written out at four places; `default` stands for the empty title at two, which is why `TitleText` copes with a null `Text` in `IsEmpty` and `ToString`.
- Fix: `internal static TitleText From(Title)` and `internal Title ToTitle()` on `TitleText`, and `TitleText.Empty`.
- Effort: S. Protected: no.
- Done: 2026-12-05, `TitleText.From`, `ToTitle` and `TitleText.Empty`; `Text` is never null.

**A6 · `OutlineScreen.cs:14`**
- What: the public `Draft` property has no caller in `src/` or `tests/`.
- Fix: delete it. Effort: S. Protected: no.
- Done: 2026-12-05, deleted.

**A7 · `OutlineScreen.cs:54-60, 95-116`**
- What: `EndEditing()` ends the editing and returns the item it saved; `Enter` reads `if (this.EndEditing() is { } item)`, and only the summary says what the returned id is. The first case mixes a property pattern and a declaration (`NewLine { Draft: var draft } newLine when !draft.IsEmpty()`).
- Fix: name it after its result (`SaveEditedLine()` returning the saved item, or `ItemId? saved = this.EndEditing()` at the call), and `case NewLine line when !line.Draft.IsEmpty()`.
- Effort: S. Protected: no.
- Done: 2026-12-05, `SaveEditedLine()`, called as `if (this.SaveEditedLine() is { } saved)`; the first case reads `case NewLine newLine when !newLine.Draft.IsEmpty()`.

**A8 · `OutlineScreen.cs:73-93`, `Place.cs:16-39`**
- What: `MoveEditedLine(Func<Place, ItemId?, Place?> move)` passes `null` as `self` for a line not yet in the tree; `Outdented` takes no `self`, so its lambda reads `(place, _)`. A new line's move changes only screen state, an existing line's move writes an event at once (card A).
- Why: "self" does not say "the item to leave out of the siblings"; four lambdas wrap calls that differ only in name.
- Fix: one signature for the four moves (`Place? Indented(Tree tree, ItemId? movingItem)` and the same for `Outdented`), so the calls become method groups; with A1 the function moves to the Domain.
- Effort: S. Protected: no.
- Done: 2026-12-05, one signature `Place.Move(Tree, Place, ItemId movingItem)`; the four moves are method groups of `OutlineCommands`, for a new line with its item id not yet in the tree.

**A9 · `TreeInMemory.cs:7-15, 30`**
- What: `ids.NewId().ToString()` four times; the primary-constructor parameters `time` and `ids` are used without `this.` next to fields that use it (`this.device`, `this.projector`); the device id is drawn anew at every start.
- Fix: a private `NextId()` returning the text; the primary-constructor question is card C; the device id is slice 2's to store (ADR-013), nothing now.
- Effort: S. Protected: no. Owner decision: card C (for the convention only; decided: (b)).
- Done: 2026-12-05, `TreeInMemory.NextId()`; per card C (b) its constructor assigns `readonly` fields, `PrimaryConstructorRules` checks every class in `src/` (one more, `Tree.ItemCollection`, changed with it), and AGENTS.md section 4b states the rule.

**A10 · `OutlineScreen.cs:71, 88-90`**
- What: `Cancel` drops the draft, but moves of an existing line were already written as `ItemMoved` events (one action each); Escape after "move up, move up" restores the title and keeps the moves. A new line's moves are dropped with it.
- Why: D-94 says Escape "cancels the edit and brings back the previous title"; whether the moves are part of "the edit" was not decided (card A), and the code answers differently for new and existing lines.
- Fix: per card A. Effort: S to M. Protected: no (a new spec for the chosen behaviour is an addition). Owner decision: card A (decided: (b)).
- Done: 2026-12-05, per card A (b): `Cancel` writes one `ItemMoved` per move of the edit, newest first, under one action, each naming its move in `Reverts` (`OutlineCommands.MoveBack`); new spec class `CancellingSpecs`.

## Client UI (`src/ThoughtTree.Client`)

**U1 · `src/ThoughtTree.Client/Outline/OutlinePage.razor:40-111`, `OutlinePage.razor.cs:8-19`**
- What: the page's code is split: `RowClass` and `Current` in the code-behind, `OnAfterRenderAsync`, `Line`, `Tool`, `OnTitleKey` and the `typed.Value?.ToString() ?? string.Empty` conversion in the `@code` block and the markup.
- Fix: keep the markup and render fragments in the `.razor`, every method in `.razor.cs`; name the conversion (`OnTyped(ChangeEventArgs)`).
- Effort: S. Protected: no.
- Done: 2026-12-05, the `.razor` holds the markup and the render fragments `Line` and `Tool`; every method, the injected services and `OnTyped(ChangeEventArgs)` are in `OutlinePage.razor.cs`.

**U2 · `OutlinePage.razor:10, 23, 28-34, 62, 71`, `tests/specify/ThoughtTree.Client.Specs/Support/Texts.cs:12`, `Outline/OutlineScreenSpecs.cs`**
- What: text keys are bare strings (`this.Texts["AddHere"]`, `this.Tool("Outdent", …)`, `phone.TapControlAsync("AddHere")`); a typo shows the key as the label at run time; nothing checks that `OutlineTexts.de.resx` has every key of `OutlineTexts.resx`. No test carries `ADR-032` or `ADR-033` yet.
- Why: ADR-032 requires every text in English and German; the specs check only the English names.
- Fix: constants on `OutlineTexts` (`public const string AddHere = nameof(AddHere);`) used by the page and the spec helper, and a rule test tagged `ADR-032` that every key exists in each `.resx` of the client with a non-empty value.
- Effort: M. Protected: no for the page and the new rule; yes for the spec calls (S5).
- Done: 2026-12-05, constants on `OutlineTexts` used by the page; `ResourceTextRules` (tagged `ADR-032`) checks that every key of each `.resx` under `src/` is in each language file, not empty, and the other way round. The spec calls use the constants since S5 (2026-12-05).

**U3 · `OutlinePage.razor:22, 29-34`**
- What: the symbols `＋` (fullwidth plus), `⇤`, `⇥`, `↑`, `↓`, `✓` are literals in the markup.
- Why: they are part of the UX vocabulary (D-75, D-95) and will recur in the capture sheet (D-75); the fullwidth plus makes the eye stop.
- Fix: one `Symbols` catalogue next to `TestIds`, named after the action.
- Effort: S. Protected: no.
- Done: 2026-12-05, `Symbols` next to `TestIds`, named after the action.

**U4 · `OutlinePage.razor:21, 59, 90`**
- What: `@onmousedown:preventDefault` on every button, so a tap does not take the focus from the title field (which would end the editing through `Leave`); the reason is nowhere in code.
- Fix: one named render fragment or a small `ToolButton` component that carries it, so the name says "keeps the field focused".
- Effort: S. Protected: no.
- Done: 2026-12-05, `FocusKeepingButton` carries `@onmousedown:preventDefault` for the bottom bar, the toolbar and the rows.

**U5 · `OutlinePage.razor:53`, `OutlinePage.razor.cs:15-19`**
- What: the selected and the edited row carry `aria-current="true"`; the method is called `Current`.
- Why: in WAI-ARIA `aria-current` marks the current item of a set such as the current page, not a selection; screen readers would announce "current" for the selected row. Which pattern fits the outline (tree, list with selection, buttons) is a UX decision for every later screen.
- Fix: per card B; rename `Current` after the attribute it computes. Effort: S to M. Protected: no. Owner decision: card B (decided: (a)).
- Done: 2026-12-05, per card B (a): the outline is a `tree`, each line a `treeitem` with `aria-level`, `aria-selected`, `aria-expanded` (with children) and `aria-labelledby` its title, nested lines in a `group`; one tab stop (`OutlineScreen.TabStop`, the focused line or else the first); ↑ ↓ ← → Home End select, Enter opens the title (D-91); `Current` is gone. No UX decision names the arrow keys yet; the specs cite ADR-033.

**U6 · `OutlinePage.razor:43-49`; `OutlineScreen.cs:52, 71`**
- What: when editing ends (✓, Escape, or Enter then Escape on the empty line), the input disappears and the focus falls to the page body; a keyboard user starts again from the top. `OnAfterRenderAsync` focuses the field after every render while editing and ignores `firstRender`.
- Why: ADR-033 (keyboard only, WCAG 2.4.3 focus order); ADR-041 puts navigation state, focus included, into the application layer.
- Fix: a focus target in `OutlineScreen` (the edited field, or the selected row after editing ends), consumed once by the page after render.
- Effort: M. Protected: no (a new UI spec is an addition).
- Done: 2026-12-05, `OutlineScreen.FocusedRow` (the edited field, else the selected line); the page moves the focus once when it changes, after render; new specs in `KeyboardNavigationSpecs` and `KeyboardNavigationScreenSpecs`.

## Specifications (`tests/specify`), all protected

**S1 · `Client.App.Specs/Outline/IndentingSpecs.cs:18-19, 63-64, 93-94`, `MovingSpecs.cs:18-19, 33-34, 48-49`, `AddingItemsSpecs.cs:33-34, 48-49`**
- What: the step text says "When the user indents" (or "adds here and types 'Travel'"), the body also calls `.Done()`.
- Why: AGENTS.md section 4a: steps state what happens; a reader of the text does not know the edit was ended before the Then.
- Fix: "When the user indents and is done", or move `.Done()` into its own "And" step.
- Effort: S. Protected: yes.
- Done: 2026-12-05 (owner's approval, card 1 (a)), every When step that ends the edit says "and is done".

**S2 · `RenamingSpecs.cs:11, 85`, `AddingItemsSpecs.cs:101`, `IndentingSpecs.cs:101`**
- What: `RenamingSpecs` holds the select-then-edit scenario (D-91) and an Enter scenario (D-93) that renames nothing; `AddingItemsSpecs:101` and `RenamingSpecs:85` specify the same rule (the field left behind by Enter does not end the next line) from two starts in two classes; `IndentingSpecs:101` is about leaving the field, not indenting.
- Fix: a `SelectingSpecs` (or `EditingSpecs`) class for D-91 and the leave-the-field rules; keep both Enter starts together.
- Effort: S. Protected: yes. Known in kind (2026-11-26-clean-code.md, S5: scenarios in the class of their topic).
- Done: 2026-12-05, `EditingSpecs` holds D-91 (select, then edit), the leave-the-field rules (D-94) and both Enter starts (D-93); `RenamingSpecs` keeps the renames.

**S3 · `RenamingSpecs.cs:28-32`; `Client.Specs/Outline/OutlineScreenSpecs.cs:33-39, 64-69, 100-105, 136-142`**
- What: scenarios go on after their Then with "And when the user …", one step holding both the action and the check.
- Why: AGENTS.md section 4a: one behaviour per scenario, steps read Given, When, Then.
- Fix: split each into two scenarios, or for the UI specs, where a browser start is costly, keep one scenario per user path but give the second action its own When and Then steps.
- Effort: S. Protected: yes. Known in kind (2026-11-26-clean-code.md, S7; 2026-11-26-domain-core.md, test-strength/L13: steps that do not read Given, When, Then).
- Done: 2026-12-05, D-91 in `Client.App.Specs` is two scenarios; the four UI scenarios give the second action its own When and Then steps.

**S4 · `IndentingSpecs.cs:71, 101`; `Client.App.Specs` class traits**
- What: `D_3_Outdenting_an_item_at_the_top_level_changes_nothing` cites D-3, which says Backspace at the top level removes the empty line; `D_2_A_line_stays_edited_when_the_field_at_its_old_place_loses_the_focus` cites D-2 for a rule of D-94 (leaving saves). The `Client.App.Specs` classes carry `ADR-041` but not `ADR-064`, although they specify UI behaviour by D-n.
- Fix: name the decision the scenario secures (D-94 for the second; for the first, the decision that outdent at the top level does nothing, or an open question if none states it); add `ADR-064` where the class specifies UX decisions.
- Effort: S. Protected: yes.
- Done: 2026-12-05, `D_76_Outdenting_an_item_at_the_top_level_changes_nothing` (D-76 places outdent; D-3's removal applies to new empty lines only, owner 2026-12-05) and `D_94_A_line_stays_edited_…`; every `Client.App.Specs` class carries `ADR-064`.

**S5 · `Client.App.Specs` (`.Tap(x).Tap(x)` 14 times), `Client.Specs/Outline/OutlineScreenSpecs.cs:47-55, 77-87, 113-123`**
- What: "being edited" is spelled as two taps in 14 Given steps; the UI specs build their trees with the same four to six `TapControlAsync`/`TypeAsync`/`PressAsync` calls each time.
- Fix: `Phone.Edit("Ideas")` in `Client.App.Specs/Support`; `Phone.WriteAsync("Ideas", "Reading")` in `Client.Specs/Support`, as the application-layer `Phone.Write` does.
- Effort: S. Protected: yes.
- Done: 2026-12-05, `Device.Edit` for a line being edited; `Phone.WriteAsync` and `Phone.TypeLinesAsync` build the UI specs' trees; the UI specs name text keys through `OutlineTexts` (U2).

**S6 · `Client.App.Specs/Support/Phone.cs:104-112`, `Client.Specs/Support/Phone.cs:9-19`**
- What: the outline text format (`- `, two spaces per level, `|` for the edited line) is rendered twice, in C# and in JavaScript, and the two differ for an untitled item (`(untitled)` against the shown text `Untitled`).
- Fix: let the browser script return rows (depth, text, edited) and format them with one C# renderer in `tests/support`, used by both projects.
- Effort: M. Protected: yes. Known in kind (2026-11-26-clean-code.md, S4; 2026-11-29-item-10-sweep.md, S5: two renderers of one text format).
- Done: 2026-12-05, `OutlineText` in `tests/support/ThoughtTree.Testing` renders the outline text for `Device`, the UI `Phone` (the browser script returns depth, title and edited) and `Texts.TutorialFollowedBy`; an untitled line reads "(untitled)" in both.

**S7 · `Client.App.Specs/Support/Phone.cs:7`, `Client.Specs/Support/Phone.cs:7`**
- What: two helpers named `Phone`: one drives `OutlineScreen` with no form factor, the other a phone-sized browser.
- Fix: `Device` for the application-layer helper (the glossary term, and the type AGENTS.md section 4a uses); `Phone` stays for the browser.
- Effort: S. Protected: yes.
- Done: 2026-12-05, the application-layer helper is `Device`; `Phone` stays for the browser.

## Harness

**H1 · `.github/workflows/checks.yml:42-43`, `eng/branch-check.sh:11-13`**
- What: the browser-install loop is written twice, with `--with-deps` only in CI; `BrowserFixture.cs` is as reusable as `StaticSiteHost.cs` but only the latter is in `eng/reusable-setup.txt`.
- Fix: one `eng/install-browsers.sh` called by both (flag by parameter), listed in `eng/reusable-setup.txt` together with `BrowserFixture.cs` once it no longer names `Phone`.
- Effort: S. Protected: no.
- Done: 2026-12-05, `eng/install-browsers.sh` (arguments go to `playwright install`, `--with-deps` in CI) is called by `checks.yml` and `eng/branch-check.sh` and listed in `eng/reusable-setup.txt`. `BrowserFixture.cs` no longer names `Phone` (it gives a browser context and the site address) and is listed since S7 (2026-12-05).

**H2 · `tests/specify/ThoughtTree.Client.Specs/Support/Phone.cs:21, 79-93`**
- What: two filters for one concern: failed responses are recorded except under `/_framework/dotnet-browser-tools/`, and console errors are recorded except those starting "Failed to load resource" (which hides every failed load, not only the debug tools).
- Fix: drop the console text filter and keep the URL filter, or name both after what they let through.
- Effort: S. Protected: yes.
- Done: 2026-12-05, one filter, by URL: failed responses and console errors from `/_framework/dotnet-browser-tools/` are let through (`IsFromToolsOfDebugBuilds`), every other console error is recorded.

## Overlap with earlier reviews

- S2: known (2026-11-26-clean-code.md, S5). Proposed check: none can tell a topic; one short rule for AGENTS.md section 4a: "Put a scenario in the class named after what its When step does."
- S3: known (2026-11-26-clean-code.md, S7; 2026-11-26-domain-core.md, test-strength/L13). Proposed check: extend the proposed `SpecConventionRules` (2026-11-26-clean-code.md, H4, waiting for the owner in the item "Rest of the clean-code review" of `docs/plan/next-work.md`) so a step text starts with Given, When, Then or And, and no step after the first Then contains "when"; S1 is not checkable and needs no new rule beyond 4a.
- S6: known (2026-11-26-clean-code.md, S4; 2026-11-29-item-10-sweep.md, S5). Proposed rule for AGENTS.md section 4a: "A test text format has one renderer, in `tests/support`; a second project reuses it."
- A1: known in part (2026-11-26-domain-core.md, design/L7). Proposed check: a `TypeDependencyRules` case that no type in `ThoughtTree.Client.App` calls a constructor of a type deriving from `TreeEvent`, so events are built only in the Domain.
- `OutlineScreen.RowsUnder` recurses once per tree level, like `Tree.VisibleOutline`: known (2026-11-26-domain-core.md, design/L12); not repeated as a finding.

## Decisions after the review

- Owner, 2026-12-05: the protected findings S1 to S7, H2 and the spec part of U2 are approved as proposed (worker's card 1 (a), ADR-035); with them the two rules for AGENTS.md section 4a that "Overlap with earlier reviews" proposes for S2 and S6.
- Owner, 2026-12-05 (asked by the worker on item 1): Backspace in the erased title of an existing item at the top level does nothing, as built; D-3's removal of the empty line applies to new empty lines only (D-100 keeps the item).

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: what Escape forgets after an existing line was moved (A10)**
- (a) Keep: moves of an existing line are written at once, Escape restores only the title (D-94 read as "the text edit"). No change. Each move is its own quick-undo step (ADR-067), so three moves take three undos; a new line's moves are still dropped by Escape, so the two kinds of line behave differently.
- (b) Escape also reverts the moves of this editing session, by writing undo events that name them (ADR-059). Escape means "forget everything since the field opened" for both kinds of line. Cost: the screen tracks the session's events; the log keeps the moves and their reverts.
- (c) Keep the moves of an existing line in the screen state until editing ends, as for a new line, and write them then with the title under one action id. Escape drops them without events; one undo step for the whole edit (ADR-067). Risk: until the editing ends the tree's projection differs from what the screen shows, which other views (ADR-041, several views) and later sync would not see.
- **Decided by the owner, 2026-12-05: (b)**. Escape also reverts the moves of the current edit, by writing undo events that name them (ADR-059); the log keeps the moves and their reverts.

**Card B: how the outline exposes the selected row to screen readers (U5)**
- (a) ARIA tree pattern: `role="tree"`, `treeitem` with `aria-level`, `aria-selected` and `aria-expanded` (with D-71's arrows). Matches what the outline is; assistive technologies announce level and selection. Cost: the pattern expects arrow-key navigation and one tab stop for the tree, a keyboard design of its own (open question 21 touches it).
- (b) List of buttons as built, with `aria-pressed` on the selected row's button. Small change; the tap-to-select model maps to a toggle. Risk: "pressed" is announced, not "selected"; levels are announced only through the nested lists.
- (c) List of buttons as built, no ARIA state; the selection is named by a visually hidden text from the resources ("selected"). Works in every screen reader. Risk: extra text per row to keep in two languages; no machine-readable state for the component rules to check.
- **Decided by the owner, 2026-12-05: (a)**. The outline follows the ARIA tree pattern: `tree` and `treeitem` with `aria-level`, `aria-selected` and `aria-expanded`, arrow-key navigation and one tab stop for the tree.

**Card C: primary-constructor parameters in classes (A9)**
- (a) Allow them as built (`OutlineScreen`, `TreeInMemory`): parameters are captured and used without `this.`. Shorter classes. Risk: AGENTS.md section 4b's "every instance member through `this.`" no longer tells a reader where state lives, and no build rule covers the captured parameters.
- (b) Classes take constructor parameters only to assign `readonly` fields, which are then read through `this.`; records keep their positional parameters. One way to read state. Cost: a few lines per class; an architecture rule (Roslyn syntax over `src/`) that a class's primary-constructor parameter is used only in field initialisers.
- (c) Allow captured parameters only in classes with no other fields. Keeps short classes short. Risk: a class switches style when its first field is added, and the rule is harder to state and to check.
- **Decided by the owner, 2026-12-05: (b)**. A class's primary-constructor parameters only assign `readonly` fields, which are read through `this.`; records are exempt; a Roslyn rule checks it.
