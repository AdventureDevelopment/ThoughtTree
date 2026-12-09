# Clean-code review of lesson 3 as a tree, Inter and the note's first line (#49, #51, #52), 2026-12-09

TL;DR: an independent review of the production code of #49 (squash commit `1d18d8e`), #51 (`a055b03`) and #52 (`aad13ee`) on `main`, with the specifications and spec helpers that changed with them. The changes are small and well specified; most findings are one idea written two or three ways: the item-menu button twice in one component, three ways to place a part on a title's first line, three names for the note's first line, chords derived twice in `PressedKeys`, and the try-it title copied into four spec files. One finding is a rule matter rather than code: the base font ships while ADR-096 is still `Proposed` and ADR-061 says the opposite. 27 findings: 5 in the application layer, 6 in the Client UI, 2 on terms, 14 in specifications and spec helpers. 5 repeat a kind of an earlier review and are marked "known" with the check that would catch them. 15 touch a protected path (T1 in part). 2 need an owner decision first (cards at the end).

## How the review ran

- One reviewer agent that did not build the code read AGENTS.md, `docs/adr/README.md` and the `Accepted` ADRs whose `applies_to` matches the scope, most closely ADR-032, 033, 035, 041, 042, 054, 061, 063, 064 and 065, plus ADR-096 (`Proposed`), the rows D-37, D-42, D-197, D-201 and D-202 of `docs/ux-concept.md` and the glossary of `docs/architecture.md` section 12.
- Scope: `src/**` of the three pull requests (Client.App `Outline/`; Client `Outline/`, `wwwroot/css`, `wwwroot/index.html`, `wwwroot/staticwebapp.config.json`, the tutorial resources) and the changed files under `tests/specify/ThoughtTree.Client.App.Specs` and `tests/specify/ThoughtTree.Client.Specs`. The pull requests' docs, `eng/fonts` and plan changes and `main` were read as context.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards, and repeats are marked "known (file, finding id)" in the section "Overlap with earlier reviews", with the check proposed for each kind.
- Findings on `OutlinePageScripts` and the `Phone` helpers are marked "feeds the queue item": the item "Refactor OutlinePage and OutlinePageScripts" (owner, 2026-12-09; on branch `capture-inbox`, #53) can take them up.
- No code was run or changed. Line numbers are those of `main` at `aad13ee`. "Protected" means the fix edits `tests/specify/**` or `docs/**`, which needs the owner's approval (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order (value against risk)

1. Card A first: the shipped base font against the `Accepted` ADR-061 is a rule matter that no refactoring changes.
2. A1, A2, A3, A4: one create with a note, one note joiner and a level for note lines, a readable first line, no "while browsing" after a save (src only, guarded by the application specs; S each).
3. U1, U2, T1: one item-menu button, one chord step in `PressedKeys`, one name for the note's first line (src only, guarded by the UI specs; S each).
4. U3, U4, U5: name the first-line alignment once in the tokens, named grid areas, the cut of the first line next to its decision; one place for the font files (src only; M, check every screenshot set).
5. S7 to S10 with the queue item "Refactor OutlinePage and OutlinePageScripts": the page scripts, the id objects and the helpers by concern (protected; M).
6. Card B, then S1 to S6 and S11 to S14: scenario classes, step texts that say what the code does, one copy of the tutorial titles, overlapping UI specs (protected; S to M).
7. The checks for the known kinds (section "Overlap with earlier reviews"; tests/secure; M).

## Application layer (`src/ThoughtTree.Client.App`)

**A1 · `src/ThoughtTree.Client.App/Outline/TreeInMemory.cs:26-27, 65, 71-72`**
- What: #49 adds the private `CreateWithNote` next to the public `Create`; both are one `Write` of `OutlineCommands.Create`, one without and one with a note.
- Why: two methods for one command; a reader compares them to find the difference, and the next parameter (tags) would add a third.
- Fix: one `Create(ItemId item, Place place, Title title, Note note)` (callers without a note pass `Note.Empty` or the command's default), and `CreateUnder` calls it.
- Effort: S. Protected: no.

**A2 · `src/ThoughtTree.Client.App/Outline/TutorialTree.cs:11, 29-40`**
- What: `NoteAt` joins the note lines with `string.Join(NoteLines.Break, ...)` next to `NoteLines.Joined`, which does the same and trims; `IsNoteLine` trims and tests the marker, and the loop trims and cuts it again; a note line's indentation is ignored, so a `> ` line after an item's children is read as an item titled "> …" at its level; `Parse` splits on the literal `'\n'` next to `NoteLines.Break`.
- Why: the rule "a note line belongs to the item directly above it, at that item's level" exists only in the order of two loops; the queue item "The tutorial through an import format" (owner, 2026-12-08) will build on this parser.
- Fix: one `NoteLineText(string line)` that returns the text after the marker or nothing; read note lines only at the item's own level (`LevelOf(line) == level`), and fail on a `> ` line anywhere else; `NoteLines.Joined` and `NoteLines.Break` for the join and the split.
- Effort: S. Protected: no (`Device.FirstStart` already calls `Parse`).

**A3 · `src/ThoughtTree.Client.App/Outline/NoteText.cs:25-34`, `NoteLines.cs:7`**
- What: `Preview()` takes the first two lines with text and switches on their count (0, 1, more); the `2` exists only to learn whether more text follows the first line.
- Why: the reader has to work out that `Take(2)` and `_ =>` mean "there is more"; D-42 states the rule in those words.
- Fix: `var linesWithText = ...; var firstLine = linesWithText.FirstOrDefault(); var hasMore = linesWithText.Skip(1).Any();` then build the text, or a small `FirstLineWithText()` and `HasTextAfterFirstLine()`; the name follows T1.
- Effort: S. Protected: no.

**A4 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:193-200, 204-216, 454`**
- What: `OpenItemMenu` and `FocusSelected` now call `SaveOpenFields()` first and then `SelectedWhileBrowsing()`; after the save nothing is edited any more, so "while browsing" always holds. `OpenItemMenu` saves first, `FocusSelected` closes the item menu first and saves second.
- Why: the guard reads as if it could still refuse an edited line; the two orders make the reader look for a reason that is not there.
- Fix: `this.selected` after the save (or a `SelectedAfterSaving()` that saves and returns it), and the same order in both methods.
- Effort: S. Protected: no.

**A5 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:343-347`, `ShownNotes.cs:3-7`**
- What: `ShownNotes { FirstLine, Full }` decides the note's text in the application layer, while the one-line cut with an ellipsis is decided by the CSS class `note-previews` that `OutlinePage.razor:12` sets on the outline (see U4).
- Why: D-42's two halves ("ends in ' …'", "cut with an ellipsis") live in two layers that do not name each other; Focus's branch uses `ShownNotes.Full` and gets no class, which a reader finds only by comparing two files.
- Fix: carry the mode to the row (`OutlineNode` or a parameter of `OutlineLine`) and let the row choose the note's class, so one value drives both halves.
- Effort: S to M. Protected: no.

## Client UI (`src/ThoughtTree.Client`)

**U1 · `src/ThoughtTree.Client/Outline/OutlineLine.razor:24-30, 56-59`**
- What: the item-menu button is written twice with the same class, test id, tab index, accessible name, `aria-haspopup`, `aria-expanded` and icon: a plain `<button>` with `@onmousedown:stopPropagation` and `@onclick:stopPropagation` on a selected row, a `FocusKeepingButton` on an edited row.
- Why: an attribute changed in one copy (a new aria state, a token) is missed in the other; the two ways to keep the tap from reaching the row are not explained by any name.
- Fix: one component `ItemMenuButton` with `Expanded` and `OnOpen`, built on `FocusKeepingButton` in both states if the selected row allows it, otherwise with a parameter whose name says why the edited row keeps the keyboard.
- Effort: S. Protected: no.

**U2 · `src/ThoughtTree.Client/Outline/PressedKeys.cs:7-26`, `EditingKey.cs:10-13`, `BrowsingKey.cs`, `OutlineLine.razor.cs:130, 143-144`**
- What: `Browsing` and `Editing` repeat the arms for Alt+Enter and Shift+F10; `EditingKey.Enter` exists only so that Alt+Enter can be derived and is then ignored (`EditingKey.Enter or EditingKey.Other => Task.CompletedTask`); F10 is matched as a string (`(EditingKey.Other, F10)`) while every other key is an enum value; `OnLineKey` opens the item menu with `this.Act(this.Screen.OpenItemMenu)`, `OnTitleKey` with `this.OpenItemMenu()`.
- Why: a new chord is added in two switches; a reader stops at an `Enter` that does nothing in a title and at a key matched by name next to keys matched by enum. Known kind (see overlap table).
- Fix: one private step `Chord(KeyboardEventArgs pressed)` in `PressedKeys` that returns `AltEnter`, `ShiftF10`, `ShiftTab` or nothing, used by both; then `Named` for the plain keys; one call `this.OpenItemMenu()` in both switches.
- Effort: S. Protected: no.

**U3 · `src/ThoughtTree.Client/wwwroot/css/app.css:111, 197, 207, 235-249, 333-338`, `tokens.css:37`**
- What: three ways to put a part on the first line of its title: `--first-line-margin: max(var(--node-padding-block), (var(--node-height) - 1lh) / 2)` for the title and the field, `padding-block-start: calc((var(--node-height) - var(--mark-size)) / 2)` for the marks (with `padding-inline: 0; padding-block-end: 0` on `.mark-arrow` so the shared rule's top padding survives), and `align-self: flex-start; block-size: var(--node-height)` for ⋯.
- Why: D-201 and D-202 state one rule ("on the first line of its title"); three formulas must stay in step when a density (D-42) changes `node-height`, and the eye stops at each.
- Fix: one token next to `--title-start` for the first line's middle (`--first-line-middle: calc(var(--node-height) / 2)`) and each part centred on it in one way; or all parts in a box of `node-height` aligned to its start, as ⋯ is.
- Effort: M (every screenshot set). Protected: no.

**U4 · `src/ThoughtTree.Client/wwwroot/css/app.css:119-130, 146-150`; `OutlinePage.razor:12`**
- What: a row with a note switches from flex to a grid of five columns (`var(--mark-column) minmax(0, max-content) auto minmax(0, 1fr) auto`), and two rules place parts by number (`grid-column: 3`, `grid-column: 5`); the fourth column is an unnamed spacer. The note's one-line cut hangs on the class `note-previews` on the whole outline.
- Why: column numbers say nothing about the part they hold; adding a part (a tag, D-42's theme option) shifts them. See A5 for the class.
- Fix: `grid-template-areas: "mark title count . menu" "note note note note note"` with `grid-area: count`, `menu`, `note`; the cut moves to a row-level class chosen as in A5.
- Effort: S. Protected: no.

**U5 · `src/ThoughtTree.Client/wwwroot/css/app.css:1-24`, `wwwroot/index.html:10-11`; `eng/fonts/web-fonts.json:6, 13, 20` (context)**
- What: each font file path is written in `web-fonts.json`, in an `@font-face` and, for Inter, in a preload link; the family "Noto Sans Math" is served from `symbols-regular.woff2`; `unicode-range: U+22EF` names ⋯ only by its code point; `font-display: block` stands three times.
- Why: renaming a file touches three places with no check that they agree; "symbols" and "Noto Sans Math" read as two fonts.
- Fix: name the file after its family (`noto-sans-math-regular.woff2`); a spec or architecture rule that every `url(...)` and preload `href` under `wwwroot` names an `output` of `web-fonts.json`.
- Effort: S. Protected: no.

**U6 · `src/ThoughtTree.Client/Outline/TutorialTexts.resx`, `TutorialTexts.de.resx` (`Outline`)**
- What: the tutorial's tree, its notes (`> `) and its indentation live in one resource value of about 90 lines per language; a note's lines must sit at the item's own indentation, which only the parser (A2) knows.
- Why: the owner approves wording in these files (D-197); a misplaced `> ` or two spaces too few move a line without any message.
- Fix: covered by A2's failing parse; later by the queue item "The tutorial through an import format".
- Effort: S (with A2). Protected: no.

## Terms

**T1 · `ShownNotes.cs:5` (`FirstLine`), `NoteText.cs:25` (`Preview`), `app.css:146` (`note-previews`), `NoteLines.cs:7` (`Continued`)**
- What: one thing has three names: the first line of the note, the preview and previews; the " …" suffix is `Continued`.
- Why: D-42 says both "the note preview" and "the first line of the note"; code should pick one (AGENTS.md section 4b on CSS names and test ids after one glossary word).
- Fix: one word in all four places, for example `FirstLine` (`ShownNotes.FirstLine`, `NoteText.FirstLine()`, `.note-first-line`, `NoteLines.MoreFollows`); the glossary of `docs/architecture.md` gains the term if the owner wants it there.
- Effort: S. Protected: no for code; the glossary yes.

**T2 · scenario names and step texts in `Client.Specs/Outline/TutorialScreenSpecs.cs:57, 70, 83, 96, 112, 128, 180, 193, 206, 219, 232, 251`, `OutlineScreenSpecs.cs:283`, `OutlineScreenshotSpecs.cs:212, 219`, `FocusingScreenSpecs.cs:212`**
- What: names and steps say "thought" where they describe, not quote: `The_try_it_thought_of_lesson_3`, `Lesson_3_names_each_way_back_from_Focus_as_a_thought`, `D_42_D_197_The_first_line_of_a_note_under_its_thought`, "When the user taps the try-it thought".
- Why: ADR-063: tests say item, "thought" only when quoting a text the user reads. Known kind (see overlap table).
- Fix: "item" where the text describes (`The_try_it_item_of_lesson_3`), "thought" only inside a quoted title or lesson name.
- Effort: S. Protected: yes.

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `Client.Specs/Focus/FocusingScreenSpecs.cs:237, 257, 277`**
- What: three scenarios whose When step opens the item menu (Shift+F10, the context-menu key, a tap on ⋯ while a title is edited) sit in `FocusingScreenSpecs`, next to the earlier `D_202_Shift_F10_opens_the_item_menu_and_Escape_closes_it` (87).
- Why: AGENTS.md section 4a puts a scenario in the class named after its When step; the application specs already have `OpeningTheItemMenuSpecs`. Known kind (see overlap table).
- Fix: `Outline/OpeningTheItemMenuScreenSpecs` with these four; `OpenWhileEditingIdeasAsync` moves with them (or into `Support/` if Alt+Enter keeps using it).
- Effort: S. Protected: yes.

**S2 · `Client.App.Specs/Focus/FocusingSpecs.cs:80-81`, `Client.App.Specs/Outline/OpeningTheItemMenuSpecs.cs:46-47`**
- What: the Given step says "' and plans' typed"; the code calls `.Type("Ideas and plans")`, which sets the whole draft.
- Why: the step and the code disagree on what the user did; the UI twin (`FocusingScreenSpecs.cs:296-303`) types " and plans" after End.
- Fix: step text "with 'Ideas' being edited to 'Ideas and plans'", or a `Device.TypeAtEnd(" and plans")`.
- Effort: S. Protected: yes.

**S3 · `Client.Specs/Outline/OutlineScreenSpecs.cs:295-315, 317-339`**
- What: the Given steps say "a title of two lines"; the code writes `ExampleTitles.FourLinesLong`, which shows on two lines only because the title is clamped (`--title-lines`).
- Why: the reader of the step expects a two-line title; the reader of the code sees four lines.
- Fix: an `ExampleTitles.TwoLinesOnAPhone` (or rename `FourLinesLong` after what the specs use it for: "longer than two lines"), and the step says "a title cut to two lines".
- Effort: S. Protected: yes.

**S4 · `Client.App.Specs/Focus/LeavingFocusSpecs.cs:81-93`**
- What: `D_42_The_outline_shows_no_whole_notes` now asserts the first line with " …"; its title still states the old negative rule. The step texts show `\\n` as literal characters ("'This is the note of this thought.\\nWrite on here…'").
- Why: the title no longer states the behaviour the Then asserts; escaped line breaks in a sentence make the reader decode them.
- Fix: `D_42_The_outline_shows_only_the_first_line_of_a_note_of_two_lines_ending_in_an_ellipsis`; step texts "a note of two lines, 'This is the note of this thought.' and '…'".
- Effort: S. Protected: yes (a spec on `main`).

**S5 · `Client.App.Specs/Outline/TutorialSpecs.cs:25-34`**
- What: `D_197_A_note_line_of_the_tutorial_becomes_the_note_of_the_item_above_it_not_an_item` asserts only "not an item"; that it becomes the note is asserted in `FocusingSpecs.cs:61-73` and `TutorialSpecs.cs:37-46`.
- Why: the title promises two behaviours, the scenario checks one.
- Fix: `D_197_A_note_line_of_the_tutorial_is_not_an_item`.
- Effort: S. Protected: yes.

**S6 · `Client.Specs/Outline/TutorialScreenSpecs.cs:96-126`**
- What: the arrow-key lines are checked only in English (96) and the tap lines only in German (112); the other pairs check both languages.
- Why: the reader looks for the missing two and finds no reason; the choice is invisible unless the class says it samples.
- Fix: either both languages for both lines, or one language each with the sampling named in the class (or decided by card B).
- Effort: S. Protected: yes.

**S7 · `Client.Specs/Support/PhoneFocus.cs:39-58, 136-160` (feeds the queue item)**
- What: `ShouldShowNoteOnOneLineCutWithEllipsisUnderAsync`, `ShouldShowTitleBesideItsMarkAndTheNoteUnderItAsync` and their records `NoteLine`, `NodeWithNote` check the outline's row but sit in the Focus partial.
- Why: the partials of `Phone` are split by screen part; a reader of the row's helpers looks in `PhoneMarks.cs` or `Phone.cs`.
- Fix: a partial `PhoneRows.cs` (or `PhoneNotes.cs`) for the row's title and note, with `ShouldShowNoteUnderAsync`.
- Effort: S. Protected: yes.

**S8 · `Client.Specs/Support/PhoneFocus.cs:48, 55`, `Phone.cs:29` (feeds the queue item)**
- What: `Phone.PageIds` is one id object for the page scripts; #52 adds two more, built inline with other property names (`dot`, `arrow`, `note`, `branch`); the scripts read `ids.title` from either.
- Why: a script's `ids.title` means the outline's title in one call and Focus's title in another; the reader checks the caller to know which.
- Fix: one ids object per screen part (`RowIds`, `FocusIds`) as named static records next to `PageIds`, passed the same way.
- Effort: S. Protected: yes.

**S9 · `Client.Specs/Support/OutlinePageScripts.cs:118-166, 338-399` (feeds the queue item)**
- What: #49, #51 and #52 add eleven scripts; the file now has 412 lines. Inside: `itemOf(itemOf(found).parentElement) === item` in `TitlesDirectlyUnder`; `PartsOfNodeWithNote` defines `box` and then measures the mark without it; `TextsInAnotherFont` calls `getComputedStyle` twice and accepts any family starting with the name (`Inter` matches `Interstate`); `FontIsLoaded` checks `document.fonts.check` and then the same face again.
- Why: JavaScript in C# strings has no highlighting and no JavaScript check; each of these stops the eye.
- Fix: with the queue item, into `.js` files; `parentItemOf(element)`, `box` for every part, one `familyOf(element)`, one check per question.
- Effort: M (with the queue item). Protected: yes.

**S10 · `Client.Specs/Support/Phone.cs:148-153`**
- What: `ShouldShowUnderAsync` throws `InvalidOperationException("No line has the title …")` when the parent is missing and asserts with Shouldly otherwise.
- Why: two failure styles in one assertion helper; "line" where the helpers say title or item.
- Fix: `titles.ShouldNotBeNull($"No item has the title '{parent}'.")`, then `ShouldContain`.
- Effort: S. Protected: yes.

**S11 · `Client.Specs/Outline/TutorialScreenSpecs.cs:202`, `OutlineScreenshotSpecs.cs:13`, `OutlineScreenSpecs.cs:277`, `Focus/FocusingScreenSpecs.cs:206`**
- What: the tutorial title "Try it: select this thought, then ⋯ › Focus" is a class constant in one file, a local constant in two and a literal in one; the note's first line "This is the note of this thought. …" is repeated in four files of two projects.
- Why: the next wording decision (D-197 changed it three times in three days) edits four protected files.
- Fix: a `TutorialTitles` (and `TutorialNotes`) class in `Client.Specs/Support`, read from `Texts` where the resource can give it.
- Effort: S. Protected: yes.

**S12 · `Client.App.Specs/Outline/TutorialSpecs.cs:37-46`, `Client.Specs/Outline/TutorialScreenSpecs.cs:193-204`, `OutlineScreenshotSpecs.cs:212-227`**
- What: "the try-it item shows the first line of its note, ending in ' …'" is asserted in an application spec, a UI spec and the screenshot spec; `TutorialScreenSpecs.cs:206-230` checks the same rule on a second item in two languages.
- Why: AGENTS.md section 4a: a UI spec checks each entry point's visible outcome once, and the variations of a rule live in the application specs; four scenarios fail together on one change.
- Fix: keep the application spec and the screenshot spec; drop or merge the UI repeats after card B.
- Effort: S. Protected: yes (deleting specs on `main` needs the owner).

**S13 · `Client.Specs/Outline/OutlineScreenshotSpecs.cs:218-221`**
- What: the step says "When the user taps the try-it thought"; the code calls `SelectAsync`, which taps only if the item is not yet selected.
- Why: the step and the code name different actions.
- Fix: "When the user selects the try-it item", or `TapAsync`.
- Effort: S. Protected: yes.

**S14 · `Client.Specs/Themes/OwnFontScreenSpecs.cs:10, 15-38`; `Client.Specs/Outline/TutorialScreenSpecs.cs:180-251`**
- What: the class is named after a subject ("own font"), its When step is a first start; the base font is not a theme (ADR-096 keeps theme fonts with ADR-061), yet the class lives in `Themes/`. The D ids in names follow no order (`D_197_D_42_…` next to `D_42_D_197_…` in one file).
- Why: the class rule of AGENTS.md section 4a; a reader searching D-42's specs by name prefix misses half.
- Fix: `Starting/FirstStartScreenSpecs` (or the folder the glossary names for start-up); D ids in ascending order in names.
- Effort: S. Protected: yes.

## Overlap with earlier reviews

| Finding | Known as | Proposed check from now on |
| --- | --- | --- |
| U2 | `2026-12-06-editing-state-and-top-bar-fixes.md`, U4; `2026-12-06-ui-tab-and-top-bar.md`, U2 | an architecture rule: in `PressedKeys`, a value of a key enum that is not a browser key name (listed per enum, for example `ShiftTab`, `AltEnter`, `ShiftF10`) is produced in one method only |
| T2 | `2026-12-07-focus-with-note.md`, T1 | extend `NameRules` to step texts: a word of `eng/user-facing-words.txt` outside a quoted part (`'…'`) of a step fails; scenario method names keep the exemption the owner chose there, so add one line to the reviewer brief instead |
| S1 | `2026-12-07-focus-with-note.md`, S1; `2026-12-05-slice-1-outline.md`, S2 | no check fits; the reviewer brief already holds the line. One short rule for AGENTS.md section 4a: "When a UI spec's When step has a class in the application specs, use that class's name with `Screen`" (for example `OpeningTheItemMenuSpecs`, `OpeningTheItemMenuScreenSpecs`) |
| S9 | `2026-12-07-bottom-bar-and-expand-collapse.md`, S6, S7; `2026-12-06-editing-state-and-top-bar-fixes.md`, S1 | the queue item moves the scripts into `.js` files; then `SizeRules` (or a JavaScript linter in the branch check) can cover them |
| U1 | `2026-12-07-focus-with-note.md`, U10 (copied markup and styles) | extend `CloneRules` to `.razor` files: an element with five or more equal attributes in two places of one component fails |

New kinds that a check could catch before they repeat: S2, S3 and S13 (a step that says one thing while the code does another; no check can read a step's meaning, so one line in the reviewer brief: "read each Given and When step against the helper it calls"); S11 (`MagicStringRules` across the files of one spec project for a literal longer than 20 characters that is not a step text); S14, D ids out of order (`NameRules`: the `D_n` prefixes of a test name in ascending order); U5 (a spec or architecture rule that every font `url` and preload `href` under `wwwroot` is an `output` of `eng/fonts/web-fonts.json`).

## Decision cards for the owner

**Card A: Inter ships while ADR-096 is `Proposed` (#51)**

ADR-061 (`Accepted`) says the base font is the device's system font, the first load downloads no font, and fonts load in the background. #51 ships Inter as the base font, preloads it and counts it in the first load, as ADR-096 says; ADR-096's header still reads `status: Proposed`, and #51's description said it "may merge only once the owner accepts it". `OwnFontScreenSpecs` carries `[Trait("ADR", "ADR-096")]`; ADR-061's verify line ("no font requested before the app is usable") has no test that checks it, so nothing failed.

- (a) The owner sets ADR-096 to `Accepted` and marks the amended rules of ADR-061 inline, as `docs/adr/README.md` asks. Consequence: code and rules agree; a test for ADR-061's verify line then checks only theme fonts. Risk: none beyond the decision itself.
- (b) The owner keeps ADR-096 `Proposed` while the font is tried on the preview, and the queue gets an item to accept or revert it by a named event. Consequence: `main` breaks an `Accepted` constraint until then; a later agent reading ADR-061 may "fix" the code back to the system font. Risk: two agents work against each other.
- (c) Revert #51 until ADR-096 is accepted. Consequence: the tutorial's two-line spec (D-197) fails on CI again, because it rests on Inter (#49 waited for #51). Risk: red CI on `main` or a disabled spec, which ADR-035 forbids.

**Card B: how far the UI specs pin the tutorial's wording (D-197)**

`TutorialScreenSpecs` has 20 scenarios; 14 assert an exact sentence of the tutorial in one or two languages. The wording changed on 2026-12-07, 2026-12-08 and twice on 2026-12-09; #52 needed the owner's approval to change two specs on `main` for it (ADR-035), and the try-it title stands in four spec files (S11).

- (a) Keep one scenario per approved sentence, as now. Consequence: every wording decision is a protected spec change the owner approves; the specs prove the exact text in both languages. Risk: churn in protected files; repeats like S12 grow.
- (b) Pin the whole tutorial outline per language in one approved snapshot (`*.verified.txt`, never accepted automatically, ADR-035), and keep scenarios only for structure and behaviour (sections, notes shown, two-line rule, a note opens in Focus). Consequence: one file to review per wording decision; scenario names stop quoting sentences. Risk: a snapshot diff is read less closely than a named scenario.
- (c) Assert structure and behaviour only, and leave the wording to the review of the `.resx` files. Consequence: fewest spec changes. Risk: a wrong or lost sentence passes every check; the German text has no second reader but the owner.
