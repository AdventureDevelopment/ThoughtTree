# Clean-code review of #85 (Markdown in titles and the notes under rows), 2026-12-21

TL;DR: an independent review of the production code of #85 ("feat: show Markdown formatted in titles and the notes under rows", `561a1e2`), with the specs and spec helpers that changed with it. The App layer reads well in its new parts: a pure `TitleFormatting`, a title reading that keeps brackets as text, `FirstLinkFinder` and `InlinePlainText` as plain visitors, and the item menu as a closed record whose highlight cannot leave its entries. The weight is in how the item menu reaches the screen: the App's entry list is read only by a spec helper while `OutlineLine` hard-codes the entries and their order (D1), the menu is a second concern inside `OutlineLine` (D2), and an open-menu state can hold a closed menu (D3, a known kind). `OutlineNode` carries each formatted value next to its source with nothing tying them (D4); the row look is a forwarding visitor passed down as a cascading interface (D5); the two title fields now share two more parts each (D6). The design note drifted in four places (D8, a known kind), and the toolbar fix moved more keyboard guessing into a timer in JavaScript (D9, a known kind). 33 findings: 9 design, 14 line, 10 in specs and spec helpers (all 10 protected). One decision card (A), four rules cards (R1 to R4).

## How the review ran

- One reviewer session that did not build the code read AGENTS.md, `docs/adr/README.md`, `docs/design/README.md`, the design notes `docs/design/2026-12-20-markdown-titles-and-reading.md` and `docs/design/2026-12-14-markdown.md`, the rows D-42, D-53, D-59, D-70, D-74, D-152, D-167 and D-202 of `docs/ux-concept.md`, and the rules of the `Accepted` ADRs that matter most to the files in scope (ADR-029, 033, 035, 041, 042, 052, 054, 063, 064, 097, 098, 099, 100); nearly every `Accepted` ADR's `applies_to` matches `src/ThoughtTree.Client*/**`, the others were not read whole.
- Scope: the `src/**` changes of #85 and the specs and helpers that changed with it; every type that code touches read whole on `main` (`561a1e2`): in Client.App `MarkdownReader`, `InlineReader`, `NoteLine`, `MarkdownLines`, `FirstLinkFinder`, `InlinePlainText`, `TitleFormatting`, `TitleCommand`, `MarkerCommand`, `ItemMenu`, `ItemMenuEntry`, `ItemMenuOpen`, `MoreMenuOpen`, `MoreHighlight`, `Browsing`, `ScreenState`, `OutlineScreen`, `OutlineNode`, `OutlineNodes`, `TitleText`, `NoteText`, `FocusView`, `Dragging`, `CaptureSession`; in Client `OutlineLine`, `ItemMenuButton`, `FocusPage`, `FormattedInline`, `InlinePieces`, `RowPieces`, `LinkPiece`, `LinkTextPiece`, `LinkAnchor`, `TitleCommandEventArgs`, `EventHandlers`, `IBrowserPage`, `BrowserPage`, `CapturedLine`, `OutlinePage` (the More keys), `app.css` (the changed rules), `browser-page.js`, `page-visibility.js`, `title-field.js`, `ThoughtTree.Client.lib.module.js`; the helpers `Device` (`DeviceFocus`, `DeviceFormatting`, `DeviceMore`, `DeviceRows`, `DeviceTitles`), `NoteMarkup`, `Phone`, `PhoneFocus`, `PhoneNote`, `PhoneRows`, `PageCore`, `OutlinePageScripts`, `focus.js`. The docs, sketch and coordinator changes of #85 were context only.
- Step 1, design: signs 1 to 3 and 7 measured with `python3 -I eng/measure/measure_types.py --at origin/main` (full history fetched); signs 5, 8, 9, 10, 13 and 14 by reading. Step 2, lines. Step 3, AGENTS.md against this work.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards (section "Overlap").
- No code was run or changed. "Protected" means the fix edits `tests/specify/**`, the reference model, `tests/data/**` or `docs/**` (ADR-035; spec changes on `main` listed in the pull request, ADR-099). Effort: S under an hour, M a few hours, L a day or more; "item" is too large for the review's pull request.

### Measurement (`origin/main` at `561a1e2`)

| Type | Lines / limit | Fields not readonly | Public members | Latest in a row | Signs |
| --- | --- | --- | --- | --- | --- |
| `OutlineScreen` | 248 / 400 | 1 | 65 | 1 | 3 (known, see "Overlap") |
| `ScreenState` | 128 / 400 | 0 | 53 | 1 | 3 (one virtual member per command) |
| `Browsing` | 80 / 400 | 0 | 25 | 1 | 3 (at the threshold; one member per command) |
| `InlineReader` | 310 / 400 | 1 | 3 | 3 | 7 (#80, #83, #85; #83 is a pure restructuring, so 2 by the reviewer's count); 77 % of the limit |
| `MarkdownReader`, `NoteLine`, `MarkdownLines` | 59 to 72 | 0 | 6 to 17 | 3 | 7 (as `InlineReader`) |
| `FocusPage` (code-behind) | 169 / 400 | 5 | 5 | 3 | 2 (five `ElementReference`s), 7 (#80, #83, #85) |
| `OutlinePage` (code-behind) | 161 / 400 | 2 | 1 | 6 | 7 (here only the two renamed More calls) |
| `OutlineLine` (code-behind) | 185 / 400 | 4 | 4 | 1 | none by count; 5 by reading (D2) |
| `BrowserPage`, `FormattedInline` | 11 to 87 | 0 or 1 | 2 to 11 | 3 | 7 (one member each per feature) |
| `OutlineNode`, `OutlineNodes`, `ItemMenu`, `ItemMenuEntry`, `ItemMenuOpen`, `TitleText`, `NoteText`, `FocusView`, `FirstLinkFinder`, `InlinePlainText`, `TitleFormatting`, `LinkAnchor`, `RowPieces`, `TitleCommandEventArgs` | 10 to 73 | 0 | 1 to 16 | 1 | none |

Signs by reading: sign 8 in `FocusPage`, three switches over `Writing` that each produce a mark (L10); sign 9 in `RowPieces`, seven of eight members forward (D5); sign 13 in `OutlineNodes.NodeWith`, eight values passed together to fill a nine-value record (D4); sign 14 in `ItemMenuOpen` (D3) and `OutlineNode` (D4); sign 10: by the diff about 28 existing members changed, the note counts about 14 (D8).

## Refactoring order (value against risk)

1. L1 to L14: small `src` fixes, no protected path (S each; Client.App has no mutation tests, so each runs under the App specs of `Outline`, `Focus` and `Formatting` and the UI specs of `Outline` and `Focus`).
2. D3, then D4: the two states that can be built wrong (S each).
3. D5 with L9: the row look as a value, `RowPieces` removed (S to M).
4. D1 with D2, L6 and L8: an item-menu component that renders `Entries` (M).
5. D6: one title-field component, before the queued "Formatting buttons for titles" adds to both fields (M).
6. D9: one keyboard evaluation in `page-visibility.js` (M; the toolbar specs of `WritingTheNoteScreenSpecs` guard it).
7. S1 to S10 (protected; S each).
8. D7 as card A decides; D8 needs no change to the frozen note (ADR-100).

## Status of the findings (worker, 2026-12-21 and 2026-12-22)

- Done: L1 to L14 (L7 in part, below; L5, L10 after the design note's go, owner, 2026-12-22); D1 to D6 (D1, D2, D5, D6 after the go); D9 in part (one evaluation of the keyboard writes both attributes; the rest, the guess as App state behind `IPageVisibility`, decided by the owner on 2026-12-22, waits for the design note's go); S1 to S10 (S2 by renaming the scenario: a note holds no heading lines, D-155).
- L7 in part: the class constant is done; the CSS keeps `.node-note.formatted-note`, whose doubled class outranks the later `.formatted-note h1` rules, so `.node-note` alone would change the look.
- D7 and card A moved to the queue entry "Code fences when pasting and while writing" (owner, 2026-12-22); D8 needs no change (ADR-100).
- Card R3: AGENTS.md section 4a and the review prompt follow it; **no gerund check (owner, 2026-12-22): the clean-code review keeps finding misplaced scenarios.**

## Design findings

**D1 · `ItemMenu.Entries`, `OutlineLine.razor:48-63`, `OutlineLine.razor.cs:97-99, 117-122` · the item menu's entries and order are decided twice**
- What: `ItemMenu.OpenWith` (`ItemMenu.cs:21-22`) builds the entries in D-59's order, Focus then Open link. Only the spec helper reads `Entries` (`Client.App.Specs/Support/DeviceFocus.cs:14`). `OutlineLine.razor` writes a Focus button and then, behind `OffersOpenLink`, an Open link anchor; the order, and which entries exist, live again in markup. `ElementFor` maps the highlighted entry back to one of two element references through `Match`, with `?? this.focusEntry` for a highlight that cannot be missing while the menu shows.
- Why: ADR-041 puts UI decisions in Client.App and keeps components to showing state; the App specs of D-59 pass even if the markup ordered the entries differently. D-167 says the other entries "join with their features": each one adds a third place (entry, markup, element mapping).
- Fix: `OutlineLine` (or D2's component) renders `@foreach (var entry in Menu.Entries)` with one `ItemMenuEntryView` component that asks the entry through `Match` for its look (button or anchor), its icon and text; each view holds its own `ElementReference` and the highlighted one asks `KeyboardFocus` for the focus. `OffersOpenLink`, `OpenLinkAnchor`, `openLinkEntry` and `focusEntry` go.
- Effort: M. Protected: no.

**D2 · `OutlineLine` · the item menu is a second concern inside the row**
- What: nine of `OutlineLine`'s members serve only the popover: `focusEntry`, `openLinkEntry`, `Navigation`, `ShowsItemMenu`, `ItemMenuOfLine`, `OffersOpenLink`, `OpenLinkAnchor`, `OnItemMenuKey`, `CloseItemMenu`, plus the menu arm of `ElementFor` and twenty lines of markup. They use none of the row's fields and the row's members use none of theirs (sign 5). #85 added five of them.
- Why: `OutlineLine` has two reasons to change, the row and the menu; with D-167's entries the menu half grows per feature, and the row's 185 lines grow with it.
- Fix: an `ItemMenuPopover` component (backdrop, menu, entries of D1, the menu keys) placed by `OutlineLine` while `ShowsItemMenu`; it takes the screen's `ItemMenu` and the two callbacks. Do it with D1.
- Effort: M. Protected: no.

**D3 · `ItemMenuOpen` (`ItemMenuOpen.cs:6`), `ItemMenu` · an open-menu state can hold a closed menu**
- What: `ItemMenuOpen(ItemId Selection, ItemMenu Menu)` accepts `ItemMenu.Closed`; then the screen is in the item-menu state with no entries, `KeyboardTarget.ItemMenu` and nothing to focus (D1's `??` exists for this case). The design note lists "Open link without a link" and "a highlight outside the entries" as impossible; a closed menu inside the open state is the same kind and stays representable.
- Why: sign 14.
- Fix: the open case becomes an internal sealed record `ItemMenu.Open` (today the private `OpenMenu`), `ItemMenuOpen(ItemId Selection, ItemMenu.Open Menu)`, `HighlightNext` and `HighlightPrevious` only on `Open`; `ScreenState.ItemMenu` keeps returning `ItemMenu`.
- Effort: S. Protected: no.

**D4 · `OutlineNode`, `OutlineNodes.NodeWith` (`OutlineNodes.cs:29-30`), `FocusView` · a formatted value next to its source, with nothing tying them**
- What: `OutlineNode` takes `Title` and `FormattedTitle`, `Notes` and `FormattedNote` as independent positional values, so a node whose formatted title is not its title can be built (sign 14). `NodeWith` exists only to pass eight values and compute the two formatted ones (sign 13). `FocusView` takes the other road for the same data: `FormattedTitle` and `FormattedNote` are computed properties (`FocusView.cs:16-18`).
- Why: two strategies for one need; the record's public constructor is the place where the guarantee belongs.
- Fix: `OutlineNode` computes `FormattedTitle` from `Title` and `FormattedNote` from a `NoteText` plus `Notes` in its own property initializers (once per instance, as the note's "computed once per node build" asks); `NodeWith` goes and the three call sites construct the node directly. `FocusView` keeps its computed properties.
- Effort: S to M. Protected: no.

**D5 · `RowPieces`, `FormattedInline.InlineLook` (`FormattedInline.razor.cs:13-15`), `OutlineLine.razor:41-43` · the row look as a forwarding visitor in a cascading interface**
- What: `RowPieces` forwards seven of its eight members to `InlinePieces.Instance` and differs only for a link (sign 9). It is cascaded as `IInlineVisitor<ComponentPiece>`, a type any ancestor could cascade for another purpose, and arrives as `InlineLook`, a name that matches neither class.
- Why: a new inline kind is added to `IInlineVisitor`, `InlinePieces` and `RowPieces`; the reader of `FormattedInline` has to find out who supplies an interface-typed cascading value.
- Fix: a `LinkLook` enum (`Followable`, `TextOnly`) cascaded as a value; `InlinePieces.For(LinkLook)` returns one of two instances that differ only in `Visit(Link)`; `RowPieces` goes; `FormattedInline` reads `LinkLook` with a default (L9).
- Effort: S to M. Protected: no.

**D6 · `OutlineLine.razor:8-11`, `FocusPage.razor:11-16`, `OutlineLine.razor.cs:124`, `FocusPage.razor.cs:132` · two title fields with the same parts**
- What: both fields are a `growing-field` with `data-draft`, a `growing-input` textarea with `dir`, `aria-label`, `data-title-field`, `@ontitlecommand` and `@oninput`; #85 added the same `OnTitleCommand` one-liner and an `IBrowserPage` injection to both components.
- Why: the queued "Formatting buttons for titles" and every later title-field behaviour edits two components the same way; a difference between the two fields (FocusPage's reader overlay) is hard to tell from an accident.
- Fix: a `TitleField` component (draft, value, the field's callbacks, an optional reader overlay) that owns `OnTitleCommand`, its `ElementReference` (exposed to the parent for the keyboard focus) and the `IBrowserPage` call.
- Effort: M. Protected: no.

**D7 · `MarkdownLines.CodeFence` (`MarkdownLines.cs:21-22`), `NoteLine.HoldsText`, `BlockReader` · a code fence known only to the line under a row**
- What: D-42 skips a line that holds only a fence. Only `NoteLine.HoldsText` knows the fence; `BlockReader` has no fenced code block, so the reading view (D-74) shows "```" as a paragraph and formats the lines inside it as Markdown, and the line under a row shows the first line inside the fence with its markers formatted.
- Why: two readings of one note disagree about what a fence is; it is a UX decision which one is right.
- Fix: as card A decides.
- Effort: S (a), M (b), S (c). Protected: (a) yes, (b) and (c) no for `src`, yes for the D-row.

**D8 · `docs/design/2026-12-20-markdown-titles-and-reading.md` · four drifts the note does not record**
- What: (1) `TitleFormatting.Toggle` takes a new `TitleCommand` (Bold, Italic) mapped onto `MarkerCommand`, not the `FormattingCommand` the note names. (2) The toolbar fix of 2026-12-21 (`page-visibility.js` `data-hardware-keyboard` and `settleTheKeyboard`, the `@media (pointer: coarse)` rule in `app.css`, two specs in `WritingTheNoteScreenSpecs`) is in no line of the note. (3) The note puts the plain titles of messages in `OutlinePage.razor.cs` and `CaptureSheet.razor.cs`; the build puts them in Client.App (`CaptureSession.Close`, `Dragging.TargetOf`, `OutlineScreen.Capture`), which is better and unrecorded. (4) Sign 10: the note's last count is about 14 existing members; the diff changes about 28 (the three plain-title sites, `ItemMenuButton.AriaExpanded`, `OutlineLine`'s menu members, `FocusPage.PasteQuestionText`, `InlineReader`'s constructor and `Parse`, the two keyboard functions of `page-visibility.js`).
- Why: the note is what the next Markdown step and this review measure against (ADR-097).
- Fix: none to the note, which is frozen (ADR-100); the next note of the feature names these as its starting point.
- Effort: none. Protected: yes.

**D9 · `page-visibility.js:28-40, 69-70`, `app.css` (`@media (pointer: coarse)` before `.note-toolbar`) · more keyboard guessing in a timer**
- **Decided (owner, 2026-12-22): the rest of D9 in this pull request: the keyboard guess becomes App state behind `IPageVisibility`, App specs report it as the port's fake side, no behaviour change (design note, addition of 2026-12-22).**
- What: "hardware keyboard" is inferred as "a text field has the focus on a coarse pointer and no on-screen keyboard showed up 350 ms later"; two functions write the attribute (`lookAtTheKeyboard` removes it, `settleTheKeyboard` sets it), `focusout` now also waits 350 ms, and the CSS hides the toolbar on coarse pointers until one of two root attributes is set. Whether the toolbar shows is decided by timers and CSS, with no C# fake and no App state.
- Why: ADR-041 (UI decisions in Client.App) and ADR-042 (thin interop with a fake); the owner found the flicker only in a screen recording, and the next keyboard case will add a third timer path.
- Fix: one function evaluates the keyboard once and writes both attributes from one result (`none`, `onScreen`, `hardware`); name the inference after what it measures (`data-no-screen-keyboard`), or report it through `IPageVisibility` as a state the toolbar's look reads, with a fake for App specs.
- Effort: M. Protected: no.

## Line findings

**L1 · `src/ThoughtTree.Client.App/Formatting/NoteLine.cs:55-66`**
- What: `HoldsText` slices `this.Text[this.ContentStart()..]`, which `Content()` two lines below returns; it builds `onlyMarkers` and returns its negation.
- Fix: `HoldsOnlyMarkers()` over `this.Content()`, and `RowLine` filters with `!line.HoldsOnlyMarkers()`; or keep `HoldsText` and use `Content()`.
- Effort: S. Protected: no.

**L2 · `src/ThoughtTree.Client.App/Formatting/InlineReader.cs:49-61, 101-107`**
- What: `BracketReading.Typed` does not say what happens to a bracket (it stays text); the entry points `Read`, `ReadTitle` and `Parse` name one input, one reading and one result shape.
- Fix: `BracketReading { Links, AsText }`; `ReadNoteLine`, `ReadTitle`, `ParseWithSpans`.
- Effort: S. Protected: no.

**L3 · `MarkdownReader.cs:11-13`, `TitleText.cs:24`**
- What: `MarkdownReader.Title(title)` returns inline parts, not a title; `MarkdownReader.PlainTitle` and `TitleText.WithoutMarkers` are two names for one thing.
- Fix: `MarkdownReader.TitleParts(title)`; one name for the plain title (`WithoutMarkers`), used in both places.
- Effort: S. Protected: no.

**L4 · `CaptureSession.cs:18`, `Dragging.cs:49`, `OutlineScreen.cs:40, 248`**
- What: `TitleText.From(…Title).WithoutMarkers()` three times for the titles that messages and the capture sheet speak.
- Fix: `TitleText.PlainFrom(Title)` (or `OutlineScreen.PlainTitleOf`), one call per site.
- Effort: S. Protected: no.

**L5 · `ItemMenu.cs:57`, `MoreHighlight.cs:17-21`**
- What: the wrap-around move `(index + step + count) % count` is written in both menus.
- Fix: one small value type (`CyclicIndex` or `Highlight(int index, int count)`) with `Next` and `Previous`, used by both.
- Effort: S. Protected: no.

**L6 · `ItemMenu.cs:17, 49`, `ItemMenuEntry.cs:13, 22, 29`**
- What: an entry answers through `Match` and through the internal `Link`; `LinkToOpen` reads `Link`, the markup reads `Match`.
- Fix: with D1, `LinkToOpen` and `Link` go; until then `LinkToOpen` uses `Match`.
- Effort: S. Protected: no.

**L7 · `OutlineLine.razor.cs:72-76`, `app.css:169-182`**
- What: both arms of `NoteClass` spell `"node-note formatted-note"`; since the two classes always come together, `.node-note.formatted-note` in `app.css` means `.node-note`.
- Fix: a constant for the shared classes plus the modifier; the CSS selectors as `.node-note`.
- Effort: S. Protected: no.

**L8 · `src/ThoughtTree.Client/Focus/LinkAnchor.cs:11-16`, `OutlineLine.razor.cs:99`**
- What: `link.Href(key => FocusAddress.Of(navigation, key))` in both arms; `LinkAnchor.None` exists only so `OpenLinkAnchor` has a value where the markup never reads it.
- Fix: compute the href once and switch only target and rel; `None` goes with D1.
- Effort: S. Protected: no.

**L9 · `src/ThoughtTree.Client/Focus/FormattedInline.razor.cs:13-15`**
- What: a nullable cascading parameter with `?? InlinePieces.Instance` at the use.
- Fix: initialise the parameter to the default; with D5 it becomes a `LinkLook`.
- Effort: S. Protected: no.

**L10 · `src/ThoughtTree.Client/Focus/FocusPage.razor.cs:55-71`**
- What: `WritingNoteMark`, `WritingTitleMark` and `EditorHidden` each switch over `View.Writing` to produce one mark (sign 8 in one component; #85 added the third).
- Fix: a `WritingLook.Of(Writing)` record (as `NodeLook`) with the three marks; one switch.
- Effort: S. Protected: no.

**L11 · `wwwroot/js/title-field.js:4, 19-21`, `wwwroot/js/browser-page.js:35`**
- What: the selection direction is turned into anchor and head in one script and back into a direction in the other, with `'backward'` written in both; the title field's interop lives in two scripts.
- Fix: one module with `selectionOf(field)` and `select(field, anchor, head)`, imported by both.
- Effort: S. Protected: no.

**L12 · `Adapters/BrowserPage.cs:86-87`, `browser-page.js:33`**
- What: an `EditorChange` is spread into six positional numbers and strings across the interop.
- Fix: pass one object `{ from, to, inserted, anchor, head }`.
- Effort: S. Protected: no.

**L13 · `src/ThoughtTree.Client.App/Outline/Browsing.cs:63-64`**
- What: one line reaches `context.Tree.Tree.Get(item).Note`, wraps it in `NoteText`, finds the first link and builds the menu.
- Fix: `ItemMenu.For(NoteText note)` (or a `ScreenContext.NoteOf(item)`), so `OpenItemMenu` reads as "open the menu for this item".
- Effort: S. Protected: no.

**L14 · `src/ThoughtTree.Client.App/Formatting/FirstLinkFinder.cs:38-40`**
- What: `InLine(parts)` reads as "inline" and is called with a line, a cell and the parts of a strong span.
- Fix: `InParts`.
- Effort: S. Protected: no.

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `Client.App.Specs/Outline/ShowingTitlesSpecs.cs:50-75`**
- What: "The message after a drop names the new parent without markers" (When: the user lets go) belongs in `DroppingSpecs`; "A title being edited keeps its markers" (When: the user edits it) in `EditingSpecs` (AGENTS.md section 4a).
- Fix: move both; the moved scenarios are new on `main` with #85, so they are listed as moved, not changed.
- Effort: S. Protected: yes.

**S2 · `Client.App.Specs/Outline/ShowingNoteLinesSpecs.cs:26-38`**
- What: the title promises a list, quote or heading marker dropped; the scenario has a quote and a list only.
- Fix: a heading scenario, or "A quote and a list marker are dropped …".
- Effort: S. Protected: yes.

**S3 · `Client.App.Specs/Support/DeviceRows.cs:7-21`, `Focus/ShowingNotesInsideSpecs.cs:39`**
- What: `NoteLineUnder` returns the markup of a note (also the whole note in the Focus branch), `NoteShownUnder` its plain text, `SavedNoteLineOf` the same plain text read only from the outline; `TitleShownAs` and `FocusTitleShownAs` sit in a file named after rows.
- Fix: `NoteMarkupUnder` and `NoteTextUnder`, one node lookup (`ShownNodeTitled`) for all; the Focus title helper into `DeviceFocus`.
- Effort: S. Protected: yes.

**S4 · `Client.App.Specs/Outline/OpeningTheItemMenuSpecs.cs:38`, `Focus/FocusingSpecs.cs:36`**
- What: `device.ItemMenu.ShouldBe("")` stands for "the item menu is closed"; the step text says closed, the assertion says empty.
- Fix: the helper renders a closed menu as `"closed"`. Both specs are on `main`; list them in the pull request (ADR-099).
- Effort: S. Protected: yes.

**S5 · `Client.App.Specs/Support/DeviceMore.cs:19-25`**
- What: the item-menu helpers `NextInMenu` and `PreviousInMenu` live in the More helper file next to `NextInMore` and `PreviousInMore`, which call the same screen method.
- Fix: move the two into `DeviceFocus` beside `ItemMenu` (or a `DeviceItemMenu` part).
- Effort: S. Protected: yes.

**S6 · `Client.Specs/Support/PhoneFocus.cs:79-82, 201-204`**
- What: `ShouldShowTheTitleOnLinesAsync` measures the title field with the script `LineOfNote` into a record `TitleLines`.
- Fix: rename the script after what it measures (`LinesOf`), one result record for both callers.
- Effort: S. Protected: yes.

**S7 · `Client.Specs/Outline/FormattingTheTitleScreenSpecs.cs:24, 54`**
- What: a selection in a title field is made with `phone.Note.SelectBackAsync`, a helper of the note driver.
- Fix: `SelectBackAsync` into `Phone` (it presses Shift+ArrowLeft in whatever has the focus).
- Effort: S. Protected: yes.

**S8 · `Client.Specs/Support/Phone.cs:191-192`**
- What: `LetTheKeyboardSettleAsync` asserts that `data-hardware-keyboard` is absent, with the attribute as a literal and `new Regex(".*")`; the name says "wait", the body asserts one outcome of the heuristic of D9.
- Fix: a named constant for the attribute in `PageCore`; a name that says the outcome (`WaitUntilNoKeyboardIsAssumedAsync`), revisited with D9.
- Effort: S. Protected: yes.

**S9 · `Client.Specs/Support/PhoneNote.cs:13, 109-110`, `PageCore.cs:20-26`**
- What: a static field between two constants, a double blank line, and a public static method between public and private constants.
- Fix: order constants, static fields, methods as `MemberOrderRules` does in `src/`; remove the blank line.
- Effort: S. Protected: yes.

**S10 · `Client.Specs/Focus/ShowingNotesInsideScreenSpecs.cs:61`, `Outline/ShowingNoteLinesScreenSpecs.cs:31`**
- What: "the link as its text with no link to follow" is asserted as the tag list `"p", "em", "span"`; `span` stands for the link text and the absence of `a` is implied.
- Fix: assert the meaning: no anchor under the row, the link text shown in the link style (its class).
- Effort: S. Protected: yes.

## Decision cards

**Card A · a code fence in a note: what the reading view and the line under a row show (D7)**
- **Decided (owner, 2026-12-21): (b), one grammar for all readings. Moved to the queue entry "Code fences when pasting and while writing" (owner, 2026-12-22), with card B of the design review of `docs/design/2026-12-21-review-85-findings.md` (which other readings learn code fences); this review's pull request stays cleanup only.**
- (a) As built: the row skips a fence line (D-42); the reading view shows "```" as a paragraph and formats the lines inside. Consequence: no code change; a spec pins the reading view's behaviour so it is a decision. Risk: a pasted code block reads as broken in Focus and its first line shows formatted under the row.
- (b) The reader learns fenced code blocks: Focus shows them as code (D-74 gains code blocks), the row shows the first code line as code or skips the block. Consequence: one grammar for both readings; `BlockReader`, `NoteMarkup` and a block component grow. Risk: one more block kind before the table spike lands.
- (c) The row stops skipping fences and shows "```" like any line. Consequence: `CodeFence` goes; D-42's "lines of markers only" loses an example. Risk: rows of pasted code show a bare fence.

## Overlap with earlier reviews

| This review | Earlier | Proposed check |
| --- | --- | --- |
| D3 (an open-menu state that can hold a closed menu) | `2026-12-13-screen-state-sheet-history-and-archive.md`, D3 | none fits a rule; one line for AGENTS.md section 4b: "A state that exists only while something is open holds the open case's type, not the closed record." |
| S1 (scenario in a class not named after its When step) | `2026-12-15-dragging-and-note-editor.md`, S1; `2026-12-09-tutorial-tree-font-and-note-line.md`, S1; `2026-12-07-focus-with-note.md`, S1; `2026-12-05-slice-1-outline.md`, S2 | the `TestPlacementRules` gerund check proposed on 2026-12-15 is not built; build it for command classes only (card R3) |
| D8 (a design note not updated when the build differed) | `2026-12-15-dragging-and-note-editor.md`, D9; `2026-12-13-dragging-normal-mode.md`, D2 | a script in `eng/measure/` that lists the types and files a branch adds under `src/` and `wwwroot/js/` that its design note does not name, run by the design reviewer before merge |
| D9 (keyboard guessing in scripts, no fake) | `2026-12-15-dragging-and-note-editor.md`, D6 | none: no check judges a heuristic; the design note template could ask "what is inferred in JavaScript, and its fake" |
| `OutlineScreen` sign 3 | `2026-12-12-design-baseline.md`, D1; `2026-12-13-screen-state-sheet-history-and-archive.md`, D1 | none: signs warn by design (ADR-097); #85 renamed two members and added none |
| D1 (a UI decision in markup next to the App's own list) | `2026-12-15-dragging-and-note-editor.md`, D1 (whether a command toggles decided in `NoteTool`) | none: no rule can tell an order in markup from layout; the reviewer brief keeps it |

## Rules (AGENTS.md against this work)

What helped: the closed-record rule and `StateSwitchRules` gave `ItemMenu` and `ItemMenuEntry` a shape in which Open link without a link and a highlight outside the entries cannot be built. The rule that a keyboard path is pressed for real in headless Chromium produced the Arrow Down and Ctrl+B specs, and the Ctrl+B spec is what tells the JavaScript enum names and the C# enum apart. The rule to list changed specs on `main` worked: the pull request names both. The design reviewer's round moved the row look from six block components to one cascading value (the note's "Changes while building").

What slowed without catching: the When-step placement rule for display specs (R3); the sketch step for a look that already had a sketch (R4); docs-only pushes that each built a preview (R1). The two owner findings on the preview (title height, toolbar flicker) were caught by no rule and no spec (R2).

**Card R1 · previews built for docs-only pushes into an open feature pull request**
- **Decided (owner, 2026-12-21): keep the rule of 2026-12-20 in `.claude/commands/coordinator.md` (a docs branch without a pull request); nothing else changes.**
- `eng/preview-skip-paths.txt` is applied to the whole pull request's diff against `main` (`preview-build.yml`, lines 17-20), so once a pull request changes `src/`, every later push builds and deploys a preview, also one that only answers the owner in a design note.
- (a) On `synchronize`, compare the push's own range (before to after) with the skip paths; a docs-only push keeps the last preview. Consequence: fewer builds; the build record (`/preview-build.json`) says which commit the preview shows. Risk: a preview older than the pull request's head, which the owner must notice in the record.
- (b) A worker rule: answers in docs wait for the next code push, or go into the pull request's conversation. Consequence: no workflow change. Risk: the owner waits for answers, or answers live outside the repository.
- (c) As built. Consequence: every push is previewed. Risk: build minutes and preview churn.

**Card R2 · bugs only a device shows (the title height, the toolbar flicker)**
- **Decided (owner, 2026-12-21): (c), as built.**
- Both were found by the owner on the preview; the flicker only in a screen recording. #85 then added a watcher spec (`WritingTheNoteScreenSpecs`, a `MutationObserver` in `focus.js`) that records whether the toolbar ever showed at the top.
- (a) Move the watcher into the page helpers as "never shown during a transition", and add a trigger to AGENTS.md section 4: a UI change that shows or hides a part on focus, blur or keyboard gets one watcher spec. Consequence: transitions are covered headless. Risk: headless Chromium has no real on-screen keyboard, so timing on a device can still differ.
- (b) Treat device checks as Confirm tests (ADR-054): the pull request's "How to test the preview" becomes a numbered Confirm list the owner ticks, and a device finding becomes a spec when one can catch it. Consequence: no new rule; the record exists. Risk: the owner remains the check for this class of bug.
- (c) As built. Risk: the next transition bug again needs a recording.

**Card R3 · where a display spec goes (AGENTS.md section 4a: "named after the behaviour its scenarios share" and "in command specs …, put a scenario in the class named after what its When step does")**
- **Decided (owner, 2026-12-21): (a). Command classes follow the When step, display classes (`Showing…`, `Reading…`) follow what the Then step shows; the gerund check runs on command classes only. AGENTS.md section 4a and the clean-code review prompt rewritten.**
- **No gerund check (owner, 2026-12-22, card of the worker's report): the check as proposed flags 108 scenarios placed right; the clean-code review keeps finding misplaced scenarios.**
- `ShowingTitlesSpecs`, `ShowingNoteLinesSpecs` and `ShowingTheTitleSpecs` are display classes whose When steps navigate ("goes back", "focuses it"); by the When-step rule they belong in `LeavingFocusSpecs` and `FocusingSpecs`, by the behaviour rule where they are. S1 is the case the rules agree on; the rest is a judgment each worker makes anew. The proposed gerund check (2026-12-15) would flag every display class.
- (a) One rule: a command class is named after its When step's command, a display class (`Showing…`, `Reading…`) after what its Then step shows; the gerund check runs on command classes only. Consequence: the check can be built. Risk: a list of display gerunds to keep.
- (b) The When-step rule for every class, enforced by the check. Consequence: no judgment. Risk: display scenarios scatter over navigation classes, and "what does a row show" has no one place.
- (c) As built. Risk: S1 recurs, as it has in five reviews.

**Card R4 · a sketch for an approved look in a new place (ADR-064, AGENTS.md section 3 "Never build a new screen or visibly new UI part without first showing an HTML sketch")**
- **Decided (owner, 2026-12-21): (b), as built.**
- The Focus branch's notes reuse the reading view's look (D-74) and got a new sketch of 3,763 lines (`focus-branch-notes.html`); Focus's title was decided by the owner without a sketch (D-202). The owner's look at the sketch decided nothing the reading view's sketch had not.
- (a) A sketch is needed for a new part or a changed look; an approved look placed elsewhere names its source sketch and is checked on the preview. Consequence: less sketch work for reuse. Risk: spacing and density in the new place show only on the preview.
- (b) As built: every visibly new placement is sketched. Consequence: the owner sees it before the specs. Risk: large sketches for small changes.
- ADR-064 is the owner's to change.
