# Clean-code review of the bottom bar and expand and collapse (PRs #42 and #43), 2026-12-07

TL;DR: carried out on `review-bottom-bar-expand-collapse` after cards A and B (option (c) each, owner, 2026-12-07); every finding is done, with checks for the seven known kinds, except one step of A10: the Domain's `AddHere` and its four D-95 Domain specs still need deleting. An independent review of `2fc9ce0..0beb68a` on `main`: #42 (reserved slots in the bottom bar and the editing toolbar, bar icons, D-200) and #43 (expand and collapse, ⋯ More with Collapse all and Expand all, D-71, D-79, D-201, and the Enter fix of D-91), reviewed together by owner decision 2026-12-06. The behaviour is well specified, but `OutlineScreen` now holds four concerns in 444 lines (selection, editing, collapsing, the More menu), and the eye stops hardest at three places: the word "branch" now names three different things (the child list, the expand state and the mark), a collapsed item reports `HasChildren` as false, and the UI specs for the bars are copied once per device and language with pixel numbers that repeat the tokens. 31 findings: 10 in the application layer, 8 in the client UI, 2 on terms, 11 in specs and spec helpers. 12 touch a protected path (4 more in part). 7 repeat a kind from earlier reviews and are marked "known", each with a proposed check. 2 need an owner decision (cards A and B at the end).

## How the review ran

- One reviewer agent that did not build the code read AGENTS.md, `docs/adr/README.md` and the Accepted ADRs whose `applies_to` matches the changed files; read for their rules: ADR-013, 032, 033, 035, 041, 042, 054, 063, 064, 065, 093 and 094. It also read the UX decisions the changed specs name (D-52, D-54, D-71, D-79, D-91, D-95, D-197, D-200, D-201) and the glossary in `docs/architecture.md` section 12 ("Branch", "Collapse", "Focus", "Node").
- Scope: every file `git diff 2fc9ce0 0beb68a` changes under `src/` and `tests/`; the whole branch was read as context. The sketches and `docs/` changes of the scope were read for the decisions they state, not reviewed.
- Findings were formed first; then the earlier files in `docs/reviews/` were read, and repeats are marked "known (file, finding id)". Each known kind gets a proposed check in "Overlap with earlier reviews".
- No code was run or changed. "Protected" means the fix edits `tests/specify/**`, `tests/data/**`, the reference model, `docs/**` or an `eng/approved-*` list, which needs the owner's approval (ADR-035).
- Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order (value against risk)

1. U1, U4, U2, U3: rename `HasChildren`, drop the dead `toolbar-gap`, one mark component for the outline and More, the bar drawings in one place (src only, guarded by the UI specs; S each).
2. A3, A4, A9: one way from a node key to its item, the tab stop without building the tree per line, `ItemCount.None` (src only, guarded by the application specs; S).
3. A1 with A5, A6, A8: move the collapsed items and the More menu out of `OutlineScreen` into two small types (src only; M).
4. The checks for the known kinds (section "Overlap with earlier reviews"): scenario names without ADR ids, member order, literals in spec helpers, actions in Then steps (tests/secure and `.editorconfig`; M).
5. S1, S4, S5, S6, S7: names, literals and duplicated scripts in the spec helpers (protected; S to M).
6. S2, S3, S9: the bar specs without copies and without repeated token values, and a spec that collapsing writes no event (protected; M).
7. Cards A and B after the owner's decisions (T1, A10).

## Application layer (`src/ThoughtTree.Client.App`)

**A1 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:13, 21-25, 107-167, 335-374`**
- What: `OutlineScreen` grows from 284 to 444 lines. Next to selection and editing it now keeps the collapsed items (`collapsed`, `BranchOf`, `Collapse`, `Expand`, `IsInside`, `CollapseAll`, `ExpandAll`) and the More menu (`MoreEntries`, `More`, `FocusedMoreEntry`, `OpenMore`, `CloseMore`, `FocusNextMoreEntry`, `FocusPreviousMoreEntry`, `FocusMoreEntryAt`, `Choose`).
- Why: a reader looking for "what happens on ←" scrolls past the menu; each concern added later (inbox, Undo, Search, the row's ⋯) lands in the same class.
- Fix: an immutable `CollapsedItems` (set of `ItemId`, `Collapse`, `Expand`, `ExpandAll`, `StateOf(tree, item)`) and a `MoreMenuState` record (open or closed, focused entry, `Next`, `Previous`); `OutlineScreen` keeps one field of each and the methods that combine them with selection and editing (saving the edited line, moving the selection on collapse).
- Effort: M. Protected: no.
- Status: Done in d2941c0: `CollapsedItems` and `MoreMenuState` (internal records); `OutlineScreen` keeps one field of each and the methods that combine them with selection and editing.

**A2 · `OutlineScreen.cs:124-140, 332-333, 354-361`**
- What: the private `CollapseAll` and `ExpandAll` stand between public methods; the private static `AllNodes` follows a private instance method; `FocusMoreEntryAt` stands between `Collapse` and `Expand`.
- Why: the order of members is how a reader finds the public surface; here it follows the order of writing.
- Fix: public members first, then private ones; static before instance within each group; keep `Collapse` and `Expand` together.
- Effort: S. Protected: no. Known (`2026-12-06-editing-state-and-top-bar-fixes.md`, S2).
- Status: Done in d2941c0 for `OutlineScreen`. Check: `MemberOrderRules` (60d5b8e), which also moved six members in `TitleText`, `Projector`, `Tree` and `TreeBuilder`; an architecture rule rather than StyleCop, so no new package.

**A3 · `OutlineScreen.cs:272, 330, 376`**
- What: two methods turn a `NodeKey` into an `ItemId`: `ItemOf(node)` reads the key as an item id, and `ItemAt(node)` first checks whether the key is the edited line's (`"{item}/{moves}"`). `VisibleOrder` now maps every node through `ItemOf`, so an edited line in the list would yield an id that does not exist; it is only safe because every caller returns early while a line is edited.
- Why: two names one letter apart for one question; the safety of one depends on its callers.
- Fix: one `ItemOf(NodeKey)` that handles the edited line's key (today's `ItemAt`), used everywhere; delete the other.
- Effort: S. Protected: no.
- Status: Done in d2941c0: one `ItemOf(NodeKey)` that handles the edited line's key.

**A4 · `OutlineScreen.cs:35, 330-333`, `src/ThoughtTree.Client/Outline/OutlineLine.razor.cs:51`**
- What: `VisibleOrder` now builds the whole node tree (`this.Nodes`, with titles, states and counts) to list item ids. `TabStop` calls it when nothing is focused, and every `OutlineLine` reads `TabStop` on each render, so a render of n lines builds the node tree n times.
- Why: the tab stop only needs the first top-level line; the cost grows with the square of the tree's length and is invisible at the call site.
- Fix: `TabStop => this.FocusedNode ?? (this.tree.Tree.TopLevelOrder is [var first, ..] ? KeyOf(first) : null)`; let `VisibleOrder` walk item ids with the collapsed set (A1) instead of building nodes.
- Effort: S. Protected: no.
- Status: Done in d2941c0: the tab stop reads the first top-level item; `VisibleOrder` walks item ids with the collapsed items.

**A5 · `OutlineScreen.cs:85-105, 322-328`**
- What: `CollapseOrSelectParent` and `ExpandOrSelectFirstChild` repeat `this.edited is null && this.selected is { } item && this.BranchOf(item) is …`; their fallback passes a chooser to `SelectInOrder` that ignores the order (`_ => …`).
- Why: `SelectInOrder` promises a choice from the visible order; two of its callers do not use it.
- Fix: a private `SelectedWhileBrowsing()` returning `ItemId?`, and `Select(ItemId?)` next to `SelectInOrder` for the parent and the first child.
- Effort: S. Protected: no.
- Status: Done in d2941c0: `SelectedWhileBrowsing()` and `Select(ItemId?)`.

**A6 · `OutlineScreen.cs:21-25, 142-153, 354-359`**
- What: `FocusMoreEntryAt` copies `MoreEntries` into a new list on every arrow key to find an index; `FocusedMoreEntry` keeps its value after More closes; `MoreEntries` is a static of the screen, read by the page.
- Fix: with A1, `MoreMenuState` holds the index; the entries are a static of `MoreEntry`'s own type (`MoreEntries.All`); a closed menu has no focused entry.
- Effort: S. Protected: no.
- Status: Done in d2941c0: `MoreMenuState` holds the index, `MoreEntries.All` the entries; a closed menu has no highlighted entry (scenario "Closing More leaves no entry highlighted", an addition).

**A7 · `OutlineScreen.cs:65-75`, `tests/specify/ThoughtTree.Client.App.Specs/Support/Device.cs:120-122`**
- What: the pair is called `PressEnterOnLine` and `ReleaseEnter`; only the first names the line.
- Fix: `PressEnter` and `ReleaseEnter` (or both with `OnLine`), in the screen and in `Device`.
- Effort: S. Protected: in part (`Device`, spec names unchanged).
- Status: Done in d2941c0: `PressEnter` and `ReleaseEnter`, in the screen and in `Device`.

**A8 · `OutlineScreen.cs:281-284`**
- What: `MoveEditedLine` also expands the new parent (D-201 (4)); nothing in its name or in a called method says so.
- Fix: `this.ShowChildrenOf(place.Parent)` as a named step, or name the rule (`ExpandTargetOf(place)`).
- Effort: S. Protected: no.
- Status: Done in d2941c0: `KeepVisible(place)`.

**A9 · `OutlineScreen.cs:398-421`, `ItemCount.cs:3`**
- What: `NodeOf` asks `ChildrenOf(item)` three times (twice through `BranchOf`, once for the count); the new line gets `default` as its `ItemCount`.
- Fix: read the children once and derive state and count from them; `ItemCount.None` for the new line.
- Effort: S. Protected: no.
- Status: Done in d2941c0: the children are counted once and the mark derived from the count; `ItemCount.None` for the new line.

**A10 · `OutlineScreen.cs:169-176`, `src/ThoughtTree.Domain/Outline/OutlineCommands.cs:30-37`**
- What: D-95 ("Add here" on an expanded item with children adds a first child; on a collapsed one, a line directly below) lives in two places: the Domain's `OutlineCommands.AddHere` decides by children, `OutlineScreen.AddHere` overrides it for collapsed items.
- Why: a reader of `OutlineCommands.AddHere` sees an incomplete rule; a second caller (the inbox, D-7) would have to repeat the override.
- Fix: per card B. Effort: S. Protected: no (a Domain spec would be an addition). Owner decision: card B.
- Status: Done by card B in debe739 and d2941c0: `AddHerePlace` in Client.App makes D-95's choice; the Domain gained `FirstChildOf` and `EndOf`, with five Domain specs; two D-95 scenarios moved to `AddingItemsSpecs`. Open: `OutlineCommands.AddHere` and its four D-95 Domain specs on `main` are still there, unused by `src/`; deleting the specs was refused by this session's permission check, so it waits for the owner or a session allowed to do it.

## Client UI (`src/ThoughtTree.Client`)

**U1 · `src/ThoughtTree.Client/Outline/OutlineLine.razor.cs:41`, `OutlineLine.razor:37`**
- What: `HasChildren => this.Node.Children.Count > 0` is false for a collapsed item, which has children; it decides whether the child list is rendered.
- Fix: `ShowsChildren`.
- Effort: S. Protected: no.
- Status: Done in d2941c0: `ShowsChildren`.

**U2 · `BranchArrow.razor.cs:19-35`, `MoreMenuEntry.razor.cs:30-40`, `BranchMarks.cs:5-11`**
- What: two components switch over their state three times each to pick a text, a CSS class and an SVG path for "closed" and "open"; `BranchArrow` maps `NodeBranch.None` to "Collapse" and the open triangle, arms that never run because a line without children renders the dot.
- Why: the dead arms make a reader wonder when a dot is labelled "Collapse"; the pairs of class and path must stay in step in two files.
- Fix: one `BranchMark` component (or the name card A picks) with a two-value parameter (closed, open) that renders the SVG; `BranchArrow` renders it only for the two states that have one; `MoreMenuEntry` passes closed for Collapse all and open for Expand all.
- Effort: S. Protected: no.
- Status: Done in d2941c0: `NodeMark` renders the dot or the arrow, `MarkDrawing` draws all three marks for the lines and for More.

**U3 · `BarIcon.razor.cs:11-20`, `BranchMarks.cs:9-11`, `BranchArrow.razor:5`, `ToolButton.razor.cs:14`, `TestIds.cs:9`**
- What: SVG drawings live in three forms (path strings in a switch, path constants, a circle with `r="2.6"` in markup); one drawing has three names: type `BarIcon`, enum `BarIconShape`, parameter `Symbol`, CSS class and test id `bar-symbol`.
- Fix: one catalogue of drawings (`Drawings.Plus`, `Drawings.ClosedMark`, `Drawings.Dot`), and one word, "icon" as in D-200: `BarIcon`, `BarIconShape`, parameter `Icon`, class and test id `bar-icon` (test id rename protected, see S5).
- Effort: S. Protected: in part (the test id is read by specs).
- Status: Done in d2941c0: `Drawings` holds every drawing; "icon" throughout (`BarIcon`, parameter `Icon`, class and test id `bar-icon`).

**U4 · `src/ThoughtTree.Client/Outline/OutlinePage.razor:53`, `wwwroot/css/app.css`**
- What: #42 removed the `.toolbar-gap` rule, but the markup still writes `<span class="toolbar-gap">`; the span is D-200's empty ninth slot, while every other free slot is a `ReservedSlot`.
- Fix: `<ReservedSlot For="ReservedFor.Nothing" />`, or a `FreeSlot` component, and drop the class.
- Effort: S. Protected: no.
- Status: Done in d2941c0: `FreeSlot`; `toolbar-gap` is gone.

**U5 · `OutlinePage.razor:25-34`, `wwwroot/css/app.css:227-240, 304-317`**
- What: the More menu and its backdrop are children of the bottom bar, so the slot rule `.bottom-bar > *` (flex share, bar height) applies to them and is undone by `block-size: auto`; Add here is found by `:last-child`, which holds only while the menu renders before it; the menu's width is `calc(4 * var(--touch-target))`.
- Fix: give slots a class (`bar-slot`) and style only those; render the menu and backdrop next to the bar (or in a wrapper that positions them); a token for the menu's width.
- Effort: S to M. Protected: no.
- Status: Done in d2941c0: the menu and backdrop render beside the bar in `.bar-area`, so `.bottom-bar > *` and `:last-child` see only slots and no `bar-slot` class is needed; token `popover-width`.

**U6 · `wwwroot/css/app.css:344-350`**
- What: `.bar-action > .bar-symbol` colours every bar icon in the accent, then `.more-button > .bar-symbol` sets it back to the text colour; D-200 gives the accent only to the ＋.
- Fix: one rule for the ＋ (`.add-here > .bar-icon`), no override.
- Effort: S. Protected: no.
- Status: Done in d2941c0: `.add-here > .bar-icon` only.

**U7 · `MoreMenuEntry.razor.cs:42-48`**
- What: the focused entry calls `FocusAsync` after every render and ignores `firstRender`; `OutlineLine` guards the same move with `holdsFocus`.
- Fix: one way to move the focus once when it changes (a small helper or component used by both).
- Effort: S. Protected: no (yes if the helper needs a new entry in `eng/approved-component-fields.txt`). Known (`2026-12-05-slice-1-outline.md`, U6).
- Status: Done in d2941c0: `KeyboardFocus` moves the focus once, for lines and More entries; `holdsFocus` left `eng/approved-component-fields.txt`. Check: `ComponentRules` (60d5b8e).

**U8 · `OutlineLine.razor.cs:11-12`, `OutlinePage.razor.cs:10-11`, `tests/specify/ThoughtTree.Client.Specs/Support/PhoneBranches.cs:100-127`**
- What: `AriaTrue` and `AriaFalse` are declared in two components; the spec helper writes `"true"` and `"false"`.
- Fix: one `Aria` class in the client with the two values (or a `ToAria()` on the state); the helper reuses it.
- Effort: S. Protected: in part (the helper).
- Status: Done in d2941c0: `Aria.True` and `Aria.False`, reused by the spec helpers.

## Terms

**T1 · `NodeBranch.cs`, `BranchArrow.razor`, `BranchMarks.cs`, `TestIds.cs:23-27`, `wwwroot/css/app.css` (`.branch`, `.branch-mark`, `.closed-triangle`), `tokens.css` (`--mark-branch`), `TutorialTexts.resx`, `OutlineTexts.resx`**
- What: "branch" names three things: the child list (`ul class="branch"`, earlier), the expand state (`NodeBranch { None, Expanded, Collapsed }`) and the drawn sign (`BranchArrow`, `branch-mark`, `branch-dot`, `BranchMarks`). ADR-063 defines a branch as an item with everything below it, so every item has one, and `NodeBranch.None` contradicts it. One state also has two word pairs: `Expanded`/`Collapsed` in code and the button texts, `open`/`closed` in CSS classes, `BranchMarks` and the tutorial ("Tap ▶︎ to open a line").
- Why: ADR-063 asks for one term per concept; the glossary already has "Collapse".
- Fix: per card A. Effort: M. Protected: yes for test ids read by specs and for the glossary; no for the rest.
- Status: Done by card A, option (c), in d2941c0 and 1b9f84c.

**T2 · `OutlineScreen.cs:25, 151-153`, `OutlineScreen.cs:33` (earlier)**
- What: keyboard focus is called `FocusedMoreEntry`, `FocusNextMoreEntry`; the glossary defines "Focus" as making an item the top of the view (ADR-065, D-151), which the screen will gain.
- Why: AGENTS.md section 4b: a word the glossary defines is not coined again.
- Fix: `HighlightedMoreEntry` / `MoveToNextMoreEntry`, or `KeyboardTarget`; the earlier `FocusedNode` the same way when the Focus feature comes.
- Effort: S. Protected: in part (`Device.FocusedInMore`).
- Status: Done in d2941c0: `HighlightedMoreEntry`, `HighlightNextMoreEntry`, `HighlightPreviousMoreEntry`, `Device.HighlightedInMore`; `FocusedNode` waits for the Focus feature.

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `Client.App.Specs/Outline/KeyboardNavigationSpecs.cs:255, 274, 293`, `OpeningMoreSpecs.cs:30`; `Client.Specs/Outline/KeyboardNavigationScreenSpecs.cs:52, 73, 95, 165`, `CollapsingScreenSpecs.cs:107, 229`, `MoreScreenSpecs.cs:60, 201`**
- What: 12 new scenario names carry `ADR_033_`, at the start or between D-ids; the trait already names ADR-033.
- Fix: drop the prefixes, as decided for the earlier ones (card 3 (a), owner, 2026-11-26); the earlier ones on `main` are still there too.
- Effort: S. Protected: yes. Known (`2026-11-26-clean-code.md`, S1 and card 3).
- Status: Done in ac1746d, with the earlier names on `main` (20 in all). Check: `NameRules` fails on `ADR_nnn` in a test name.

**S2 · `Client.Specs/Outline/BarSlotScreenSpecs.cs:84-290`**
- What: 14 scenarios are written out once per device and language (bar height on narrow phone, tablet and landscape, each for the bottom bar and the toolbar; Add here and Done at the thumb's end, six times; the plus of Add here, twice), while the rest of the file passes device and language to private scenario methods. The file has 475 lines.
- Fix: the same pattern for the first part (`BarIsOneTouchTargetHigh(device, bar, height)`, `EndButtonsStayAtTheThumbsEnd(device, locale)`), each `[Scenario]` a one-line call with its own name.
- Effort: M. Protected: yes.
- Status: Done in 8fa770e.

**S3 · `BarSlotScreenSpecs.cs:13-19`, `Support/PhoneBranches.cs:10, 58`**
- What: the specs repeat token values as pixel numbers: `TouchTargetWithDivider = 45`, `CompactTouchTargetWithDivider = 37`, `LargeSymbol = 24`; ADR-033's 24 px is `SmallestTouchTarget` in one class and `MinimumTapArea` in another; a tolerance of `1` sits in `ShouldBe(place.TextStart, 1)`. Other helpers read the token in the page (`pixelsOf('var(--text-size-symbol-large)')`).
- Why: a token change fails these specs although the behaviour is right, or passes them with a stale number.
- Fix: read the token in the page as the other helpers do; one `Accessibility.SmallestTarget = 24` for ADR-033; `SubPixel` or a named tolerance.
- Effort: S. Protected: yes.
- Status: Done in 8fa770e: bar heights and the plus read their tokens in the page; `Accessibility.SmallestTarget`; `WholePixel`.

**S4 · `Support/Phone.cs:11-13, 49`, `Support/PhoneBars.cs:10-18`, `Support/Look.cs:7-34`, `Outline/TutorialScreenSpecs.cs:19-114`, `CollapsingScreenSpecs.cs:130-198`, `BarSlotScreenSpecs.cs:21`, `MoreScreenSpecs.cs:14`**
- What: `"Pixel 7"` is written three times (`Phone.OpenAsync`, `Look.PhoneInPortrait`, `PhoneBars.WidePhone`); device names live in `Phone` and in `Look`; `"en-US"` and `"de-DE"` are written 12 times next to `Phone.English` and `Phone.German`; `"--text-muted"` is a constant in two spec classes; `Look.InGerman` ("phone-light-de") and `Look.ForPullRequestsInGerman` ("phone-german-light") are two lists for the same idea with two naming patterns.
- Fix: one `Devices` class with every device name, the locales next to it; one German look list; the colour token in a shared `Tokens` class.
- Effort: S. Protected: yes. Known kind (`2026-12-06-ui-tab-and-top-bar.md`, S4: literals in spec helpers).
- Status: Done in 8fa770e (`Devices`, `Locales`, `Tokens`, one German look list). Check: `MagicStringRules` over spec helpers (60d5b8e), not over scenario files, where titles and step texts repeat by design.

**S5 · `Support/PhoneBranches.cs`, `Client.App.Specs/Support/DeviceBranches.cs`, `Support/PhoneBars.cs:139`, `BarSlotScreenSpecs.cs:116, 129`**
- What: the partial files named "Branches" also hold all More helpers; `PhoneBars` declares a private record `BarIcon`, the name of the client component it measures (imported in the same file); a tablet is driven as `Phone tablet = await Phone.OpenTabletAsync(...)`.
- Fix: `PhoneMore.cs` and `DeviceMore.cs` for the menu; `IconBox` for the record; name the browser helper after what it drives (`Screen` or `BrowserDevice`), or keep `Phone` and say so in the glossary of the specs.
- Effort: S. Protected: yes.
- Status: Done in d2941c0 and 8fa770e: `DeviceMarks`, `DeviceMore`, `PhoneMarks`, `PhoneMore`, `IconBox`. `Phone` keeps its name; the specs have no glossary to note it in.

**S6 · `Support/PhoneBars.cs:8, 24, 50-137`, `Support/OutlinePageScripts.cs` (`SlotsOfBar`)**
- What: `PhoneBars` reads script results through `JsonElement.GetProperty("width")` and nine more string names, while `PhoneBranches` reads records; `SlotsOfBar` writes `'free for …'` and `'empty'`, which must equal `Phone.FreeFor` and `Phone.EmptySlot`.
- Fix: records for every result; the script returns the reserved action and a kind (button, reserved, empty), and C# builds the expected names.
- Effort: S. Protected: yes. Known (`2026-12-06-ui-tab-and-top-bar.md`, S4).
- Status: Done in 8fa770e. Check: `SpecHelperRules` fails on `EvaluateAsync<JsonElement>` in a spec helper (not on `GetProperty`, which `StaticSiteHost` uses to read a JSON file).

**S7 · `Support/OutlinePageScripts.cs` (`Helpers.isInside`, `MenuEntryBoxes`, `MarkColumn`, `IconColoursOfBar`)**
- What: #42 adds `pixelsOf` to the shared helpers, but three scripts still build their own probe element to read a token; `isInside` writes the tolerance `0.5` four times.
- Fix: `window.outlinePage.pixelsOf` and `colourOf` everywhere; the tolerance passed in from `SubPixel`.
- Effort: S. Protected: yes. Known kind (`2026-12-06-editing-state-and-top-bar-fixes.md`, S1: logic repeated across page scripts).
- Status: Done in 8fa770e: `subPixel`, `pixelsOf`, `colourOf` and `readNodeOfTitle` in the page helpers. Check: `SpecHelperRules` fails on three equal lines in two raw-string scripts of a `*Scripts.cs` file.

**S8 · `Client.App.Specs/Outline/OpeningMoreSpecs.cs:16-27`**
- What: the Then step "More is open with Collapse all focused, and Expand all comes next" calls `device.NextInMore()`, an action, inside the assertion; the scenario also has no Given.
- Fix: split into "When the user opens More / Then Collapse all is focused" and a scenario "going down focuses Expand all", as the next scenario does for going up.
- Effort: S. Protected: yes. Known (`2026-12-05-slice-1-outline.md`, S3).
- Status: Done in d2941c0: two scenarios, each with a Given. Check: `SpecHelperRules` fails on a Then step, or an And after it, that calls an action of a spec helper (a method returning its own helper type, or an async one that neither asserts, records a screenshot nor wraps a step).

**S9 · `Client.App.Specs/Outline/CollapsingSpecs.cs:8`, `ExpandingSpecs.cs:8`, `Client.Specs/Outline/CollapsingScreenSpecs.cs:8`, `MoreScreenSpecs.cs:8`**
- What: four classes carry `ADR-013`, but no scenario checks that collapsing writes nothing into the log; `dotnet test --filter "ADR=ADR-013"` matches tests that do not secure the rule.
- Fix: a scenario "Collapsing and expanding write no event" (the device's log is unchanged); `Device` needs a read of the written events (through `TreeInMemory`); keep the trait only where a scenario secures it.
- Effort: M. Protected: yes (new spec is an addition; the trait change edits specs on `main`).
- Status: Done in 8fa770e: "Collapsing and expanding write no event" (D-79) through `OutlineScreen.LatestEventClock`; the ADR-013 trait stays only on it.

**S10 · `Client.App.Specs/Outline/CollapsingSpecs.cs:36-48`, `Support/DeviceBranches.cs:7-11`**
- What: "When the user taps the dot of 'Ideas'" calls `ToggleArrowOf`, an action the page cannot send: the dot is not a button and has no click handler.
- Fix: state the rule the way the user meets it ("an item without children has no arrow": the node reports no expand state) and drop the When; name the helper `TapArrowOf`, as `Phone.TapArrowOfAsync`.
- Effort: S. Protected: yes.
- Status: Done in d2941c0: "An item without children shows a dot and no arrow", a Given and a Then without a When; `TapArrowOf`.

**S11 · `Support/PhoneBars.cs:87`, `Support/PhoneBranches.cs:138-144`, `OutlinePageScripts.cs` (`MenuEntryBoxes`)**
- What: `EveryBarIconShouldHaveTheTokenSizeAndLineWeightOnOneMiddleAsync` ("on one middle"); "label at the start" is checked as `LabelStart < LabelEnd`, the gaps before and after the label, which the record names as if they were positions.
- Fix: `EveryBarIconShouldMatchThePlusAsync`; `GapBeforeLabel` and `GapAfterLabel`.
- Effort: S. Protected: yes.
- Status: Done in 8fa770e.

## Overlap with earlier reviews

| Finding | Known as | Proposed check from now on |
| --- | --- | --- |
| S1 | `2026-11-26-clean-code.md`, S1 (card 3 decided (a)) | `NameRules`: fail on a `[Scenario]` method name that contains `ADR_\d{3}` |
| A2 | `2026-12-06-editing-state-and-top-bar-fixes.md`, S2 | StyleCop.Analyzers (MIT; approval per ADR-050 not needed for MIT, licence check still runs) with only SA1202 (public before private) and SA1204 (static before instance) at `warning` in `.editorconfig`; or a `MemberOrderRules` architecture rule doing the same |
| S4 | `2026-12-06-ui-tab-and-top-bar.md`, S4 | extend `MagicStringRules` from `src/` to `tests/specify/**` and `tests/support/**` (same literal twice in one file) |
| S6 | `2026-12-06-ui-tab-and-top-bar.md`, S4 | a rule in the architecture rules: no `JsonElement.GetProperty` under `tests/specify/**/Support` |
| S7 | `2026-12-06-editing-state-and-top-bar-fixes.md`, S1 | extend `CloneRules` to the raw string literals of `*Scripts.cs`: three equal lines in two scripts fail |
| S8 | `2026-12-05-slice-1-outline.md`, S3 | `TestPlacementRules`: fail when a step whose text starts with "Then" (or an "And" after it) calls a `Device` method that returns `Device`, or a `Phone` method not named `Should…` |
| U7 | `2026-12-05-slice-1-outline.md`, U6 | `ComponentRules`: `FocusAsync` only in one named helper; no rule fits better, so otherwise one line in AGENTS.md section 4b: "move the focus once, through the focus helper" |

## Decision cards for the owner

**Card A: one word for expanding and collapsing and for the sign before a title (T1)**
- (a) Leave as is: "branch" for the child list, the expand state and the sign; `Expanded`/`Collapsed` in code, open/closed in CSS and the tutorial. No cost; ADR-063's "branch" and `NodeBranch.None` keep contradicting each other, and each new part (Collapse everything inside, D-79) picks a word from three.
- (b) Code follows the glossary's "Collapse", the sign gets "mark" (the word D-201 uses): `NodeBranch` becomes for example `Children { None, Expanded, Collapsed }`, `BranchArrow` becomes `NodeMark`, test ids `node-mark`, `node-arrow`, `node-dot`, CSS classes `collapsed-mark` and `expanded-mark`; the child list keeps `branch`. The user-facing texts stay as they are (Expand/Collapse buttons, open/close in the tutorial). Cost: renames in src and specs (protected), one glossary row "Mark" (protected). Risk: renamed test ids break screenshots' names only, not behaviour.
- (c) As (b), and the user-facing texts use one pair too: either the tutorial says "expand"/"collapse" like the buttons, or the buttons say "Open"/"Close" like the tutorial (D-197 and D-201 wording, the owner's to choose). Cost: (b) plus a text change in both languages and in two tutorial specs. Risk: wording that was read on the phone changes again.

**Owner's decision, 2026-12-07: (c). "Branch" keeps its glossary meaning (an item with everything below it); the sign before a title is a "mark" (D-201's word, glossary row "Mark"). Two independent facts, whether the item has children (from the tree) and whether it is collapsed on this device (device state, ADR-013); the mark is derived from them, with no stored combined state. The app's texts use Expand / Collapse everywhere, the tutorial included, in German the words of the Expand and Collapse buttons (aufklappen / zuklappen).** Carried out: `Expansion` and `ItemCount` on the node, `Mark` derived by `Marks.Of`; test ids `mark`, `mark-arrow`, `mark-dot`; the child list is `ul.children`; the token `mark-branch` keeps its name from D-201.

**Card B: where D-95's rule for a collapsed item lives (A10)**
- (a) Leave as is: the Domain's `OutlineCommands.AddHere` decides by children, `OutlineScreen` overrides it for a collapsed item. No cost; the rule is read in two files, and each new caller (inbox, D-7) must repeat the override.
- (b) The Domain function takes what the view shows as a parameter: `OutlineCommands.AddHere(tree, selected, ChildrenShown)` with a two-value state (`Shown`, `Hidden`); the Domain stays free of device state (ADR-013), because the caller passes it per call. Cost: a Domain spec for the collapsed case (an addition), one state type in the Domain, mutation tests on the change. Risk: the Domain gains a type that only views use.
- (c) The whole D-95 choice moves to Client.App (`OutlineScreen` or a `PlaceForNewLine` helper), the Domain keeps only `Below` and `FirstChildOf`. Cost: the Domain specs of `AddHere` move or are replaced (protected, on `main`). Risk: a Domain rule leaves the Domain, against the direction of `2026-12-05-slice-1-outline.md` A1 (decisions about events in the Domain).

**Owner's decision, 2026-12-07: option (c), named "solution 1" in the owner's answer. "Add here" is a view concept, not a Domain command: the Domain keeps only tree places named after the structure (`Below`, `FirstChildOf`, the end of a parent or the top level); a small type in Client.App/Outline makes D-95's choice from the selection and whether its children are shown, and `OutlineScreen` only calls it. D-95's behaviour stays. The owner approves moving the D-95 `AddHere` scenarios from the Domain specs on `main` to Client.App.Specs (ADR-035).** Carried out: `AddHerePlace`, `OutlineCommands.FirstChildOf` and `EndOf`; A10 names the part still open.
