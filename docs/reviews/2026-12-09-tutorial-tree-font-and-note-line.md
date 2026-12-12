# Clean-code review of lesson 3 as a tree, Inter and the note's first line (#49, #51, #52), 2026-12-09

TL;DR: carried out on `ccr-6bc063de-ardpjs` (2026-12-09) after cards A (a), B (c) and C (the owner's direction), all confirmed by the owner 2026-12-09: of #49, #51 and #52 all findings done (U1, U5, T1 and S14 in part), S7 to S10 done by the queue item "Refactor OutlinePage and OutlinePageScripts" (9c76757); of #53 all done except U5 (in part) and 53-S2 (open); 53-A2 and A4 done by the queue item D1 (2026-12-12); 53-A5, U4 and S6 done by the same queue item (9c76757, 283d2d6, ef80e07); of step 7, only the check for U5 is added. TL;DR: an independent review of the production code of #49 (squash commit `1d18d8e`), #51 (`a055b03`) and #52 (`aad13ee`) on `main`, with the specifications and spec helpers that changed with them. The changes are small and well specified; most findings are one idea written two or three ways: the item-menu button twice in one component, three ways to place a part on a title's first line, three names for the note's first line, chords derived twice in `PressedKeys`, and the try-it title copied into four spec files. One finding is a rule matter rather than code: the base font ships while ADR-096 is still `Proposed` and ADR-061 says the opposite. 27 findings: 5 in the application layer, 6 in the Client UI, 2 on terms, 14 in specifications and spec helpers. 5 repeat a kind of an earlier review and are marked "known" with the check that would catch them. 15 touch a protected path (T1 in part). 2 need an owner decision first (cards at the end).

Extended to #53 (owner, 2026-12-09; section "#53: capture and the inbox" at the end): capture and the inbox work and are well specified, but the capture state is threaded through `OutlineScreen` (594 of its 600 lines), "same or inside" is written three times, the editing toolbar and the row's level classes are copied, and every outline assertion now ends in "- Inbox". 23 findings (3 Domain, 5 application layer, 5 Client UI, 10 specs), 9 known kinds, 10 protected, 1 decision card (card C).

## How the review ran

- One reviewer agent that did not build the code read AGENTS.md, `docs/adr/README.md` and the `Accepted` ADRs whose `applies_to` matches the scope, most closely ADR-032, 033, 035, 041, 042, 054, 061, 063, 064 and 065, plus ADR-096 (`Proposed`), the rows D-37, D-42, D-197, D-201 and D-202 of `docs/ux-concept.md` and the glossary of `docs/architecture.md` section 12.
- Scope: `src/**` of the three pull requests (Client.App `Outline/`; Client `Outline/`, `wwwroot/css`, `wwwroot/index.html`, `wwwroot/staticwebapp.config.json`, the tutorial resources) and the changed files under `tests/specify/ThoughtTree.Client.App.Specs` and `tests/specify/ThoughtTree.Client.Specs`. The pull requests' docs, `eng/fonts` and plan changes and `main` were read as context.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards, and repeats are marked "known (file, finding id)" in the section "Overlap with earlier reviews", with the check proposed for each kind.
- Findings on `OutlinePageScripts` and the `Phone` helpers are marked "feeds the queue item": the item "Refactor OutlinePage and OutlinePageScripts" (owner, 2026-12-09; on branch `capture-inbox`, #53) can take them up.
- No code was run or changed. Line numbers are those of `main` at `aad13ee`. "Protected" means the fix edits `tests/specify/**` or `docs/**`, which needs the owner's approval (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more.
- #53 was added on the owner's request of 2026-12-09, after this file was written, by the same reviewer: `src/**` of #53 (squash commit `b210e87`, Domain `Outline/`, Client.App `Capture/` and `Outline/`, Client `Capture/`, `Outline/`, `wwwroot/css`, `Program.cs`, `TestIds.cs`) with its specs and tests, read against ADR-066 and D-68, D-203 as well; its findings carry the prefix "53-", its line numbers are those of `b210e87`, and it has its own refactoring order.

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
- Status: Done in ea6c1e5: one `Create(item, place, title, note)`; the outline passes `Note.Empty`, the tutorial its note.

**A2 · `src/ThoughtTree.Client.App/Outline/TutorialTree.cs:11, 29-40`**
- What: `NoteAt` joins the note lines with `string.Join(NoteLines.Break, ...)` next to `NoteLines.Joined`, which does the same and trims; `IsNoteLine` trims and tests the marker, and the loop trims and cuts it again; a note line's indentation is ignored, so a `> ` line after an item's children is read as an item titled "> …" at its level; `Parse` splits on the literal `'\n'` next to `NoteLines.Break`.
- Why: the rule "a note line belongs to the item directly above it, at that item's level" exists only in the order of two loops; the queue item "The tutorial through an import format" (owner, 2026-12-08) will build on this parser.
- Fix: one `NoteLineText(string line)` that returns the text after the marker or nothing; read note lines only at the item's own level (`LevelOf(line) == level`), and fail on a `> ` line anywhere else; `NoteLines.Joined` and `NoteLines.Break` for the join and the split.
- Effort: S. Protected: no (`Device.FirstStart` already calls `Parse`).
- Status: Done in f2342f5: `NoteLineText`, note lines only at the item's own level, a `FormatException` on any line out of place; `NoteLines.Joined` and `NoteLines.Break`. New scenario `A_note_line_away_from_the_level_of_its_item_fails_the_tutorial` in `TutorialSpecs` (added, not changed).

**A3 · `src/ThoughtTree.Client.App/Outline/NoteText.cs:25-34`, `NoteLines.cs:7`**
- What: `Preview()` takes the first two lines with text and switches on their count (0, 1, more); the `2` exists only to learn whether more text follows the first line.
- Why: the reader has to work out that `Take(2)` and `_ =>` mean "there is more"; D-42 states the rule in those words.
- Fix: `var linesWithText = ...; var firstLine = linesWithText.FirstOrDefault(); var hasMore = linesWithText.Skip(1).Any();` then build the text, or a small `FirstLineWithText()` and `HasTextAfterFirstLine()`; the name follows T1.
- Effort: S. Protected: no.
- Status: Done in ea6c1e5: `FirstLine()` with `firstLine` and `moreFollows`.

**A4 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:193-200, 204-216, 454`**
- What: `OpenItemMenu` and `FocusSelected` now call `SaveOpenFields()` first and then `SelectedWhileBrowsing()`; after the save nothing is edited any more, so "while browsing" always holds. `OpenItemMenu` saves first, `FocusSelected` closes the item menu first and saves second.
- Why: the guard reads as if it could still refuse an edited line; the two orders make the reader look for a reason that is not there.
- Fix: `this.selected` after the save (or a `SelectedAfterSaving()` that saves and returns it), and the same order in both methods.
- Effort: S. Protected: no.
- Status: Done in ea6c1e5: `SelectedAfterSaving()` in both methods.

**A5 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:343-347`, `ShownNotes.cs:3-7`**
- What: `ShownNotes { FirstLine, Full }` decides the note's text in the application layer, while the one-line cut with an ellipsis is decided by the CSS class `note-previews` that `OutlinePage.razor:12` sets on the outline (see U4).
- Why: D-42's two halves ("ends in ' …'", "cut with an ellipsis") live in two layers that do not name each other; Focus's branch uses `ShownNotes.Full` and gets no class, which a reader finds only by comparing two files.
- Fix: carry the mode to the row (`OutlineNode` or a parameter of `OutlineLine`) and let the row choose the note's class, so one value drives both halves.
- Effort: S to M. Protected: no.
- Status: Done in ea6c1e5: `OutlineNode` carries `ShownNotes`, and the row picks the note's class (`note-first-line` for the outline) from it.

## Client UI (`src/ThoughtTree.Client`)

**U1 · `src/ThoughtTree.Client/Outline/OutlineLine.razor:24-30, 56-59`**
- What: the item-menu button is written twice with the same class, test id, tab index, accessible name, `aria-haspopup`, `aria-expanded` and icon: a plain `<button>` with `@onmousedown:stopPropagation` and `@onclick:stopPropagation` on a selected row, a `FocusKeepingButton` on an edited row.
- Why: an attribute changed in one copy (a new aria state, a token) is missed in the other; the two ways to keep the tap from reaching the row are not explained by any name.
- Fix: one component `ItemMenuButton` with `Expanded` and `OnOpen`, built on `FocusKeepingButton` in both states if the selected row allows it, otherwise with a parameter whose name says why the edited row keeps the keyboard.
- Effort: S. Protected: no.
- Status: Done in part in ea6c1e5: one `ItemMenuButton`. It keeps two elements, because a `FocusKeepingButton` on the selected row leaves the keyboard on the line, and the item menu's entry then shows a focus ring (`FocusingScreenSpecs`, D-167 and D-202, failed); the parameter `TapFocus` (`MovesToButton`, `StaysInTitle`) names why, and both share one attribute set.

**U2 · `src/ThoughtTree.Client/Outline/PressedKeys.cs:7-26`, `EditingKey.cs:10-13`, `BrowsingKey.cs`, `OutlineLine.razor.cs:130, 143-144`**
- What: `Browsing` and `Editing` repeat the arms for Alt+Enter and Shift+F10; `EditingKey.Enter` exists only so that Alt+Enter can be derived and is then ignored (`EditingKey.Enter or EditingKey.Other => Task.CompletedTask`); F10 is matched as a string (`(EditingKey.Other, F10)`) while every other key is an enum value; `OnLineKey` opens the item menu with `this.Act(this.Screen.OpenItemMenu)`, `OnTitleKey` with `this.OpenItemMenu()`.
- Why: a new chord is added in two switches; a reader stops at an `Enter` that does nothing in a title and at a key matched by name next to keys matched by enum. Known kind (see overlap table).
- Fix: one private step `Chord(KeyboardEventArgs pressed)` in `PressedKeys` that returns `AltEnter`, `ShiftF10`, `ShiftTab` or nothing, used by both; then `Named` for the plain keys; one call `this.OpenItemMenu()` in both switches.
- Effort: S. Protected: no.
- Status: Done in ea6c1e5: `PressedKeys.WithChord` names Alt+Enter, Shift+F10 and Shift+Tab once for every key enum; `EditingKey.Enter` is gone; both switches call `OpenItemMenu()`. The proposed architecture rule is not added (step 7).

**U3 · `src/ThoughtTree.Client/wwwroot/css/app.css:111, 197, 207, 235-249, 333-338`, `tokens.css:37`**
- What: three ways to put a part on the first line of its title: `--first-line-margin: max(var(--node-padding-block), (var(--node-height) - 1lh) / 2)` for the title and the field, `padding-block-start: calc((var(--node-height) - var(--mark-size)) / 2)` for the marks (with `padding-inline: 0; padding-block-end: 0` on `.mark-arrow` so the shared rule's top padding survives), and `align-self: flex-start; block-size: var(--node-height)` for ⋯.
- Why: D-201 and D-202 state one rule ("on the first line of its title"); three formulas must stay in step when a density (D-42) changes `node-height`, and the eye stops at each.
- Fix: one token next to `--title-start` for the first line's middle (`--first-line-middle: calc(var(--node-height) / 2)`) and each part centred on it in one way; or all parts in a box of `node-height` aligned to its start, as ⋯ is.
- Effort: M (every screenshot set). Protected: no.
- Status: Done in baad9e2: `--first-line-middle` in `tokens.css`; the title's margin, the marks' top padding and ⋯'s box centre on it; the mark-arrow no longer undoes the shared padding. Each formula equals the old one; the UI specs pass, the screenshot sets were not compared pixel by pixel.

**U4 · `src/ThoughtTree.Client/wwwroot/css/app.css:119-130, 146-150`; `OutlinePage.razor:12`**
- What: a row with a note switches from flex to a grid of five columns (`var(--mark-column) minmax(0, max-content) auto minmax(0, 1fr) auto`), and two rules place parts by number (`grid-column: 3`, `grid-column: 5`); the fourth column is an unnamed spacer. The note's one-line cut hangs on the class `note-previews` on the whole outline.
- Why: column numbers say nothing about the part they hold; adding a part (a tag, D-42's theme option) shifts them. See A5 for the class.
- Fix: `grid-template-areas: "mark title count . menu" "note note note note note"` with `grid-area: count`, `menu`, `note`; the cut moves to a row-level class chosen as in A5.
- Effort: S. Protected: no.
- Status: Done in baad9e2 (grid areas `mark title count . menu` and `note`) and ea6c1e5 (the cut is the row's class, A5).

**U5 · `src/ThoughtTree.Client/wwwroot/css/app.css:1-24`, `wwwroot/index.html:10-11`; `eng/fonts/web-fonts.json:6, 13, 20` (context)**
- What: each font file path is written in `web-fonts.json`, in an `@font-face` and, for Inter, in a preload link; the family "Noto Sans Math" is served from `symbols-regular.woff2`; `unicode-range: U+22EF` names ⋯ only by its code point; `font-display: block` stands three times.
- Why: renaming a file touches three places with no check that they agree; "symbols" and "Noto Sans Math" read as two fonts.
- Fix: name the file after its family (`noto-sans-math-regular.woff2`); a spec or architecture rule that every `url(...)` and preload `href` under `wwwroot` names an `output` of `web-fonts.json`.
- Effort: S. Protected: no.
- Status: Done in part in baad9e2: `noto-sans-math-regular.woff2` and `noto-sans-math-OFL.txt` (same bytes); `WebFontRules` checks that every woff2 a page or stylesheet under `wwwroot` names is an output of `eng/fonts/web-fonts.json`. `font-display: block` stays in each `@font-face`, since CSS cannot share a descriptor between them; `U+22EF` stays a code point, since `unicode-range` takes no name.

**U6 · `src/ThoughtTree.Client/Outline/TutorialTexts.resx`, `TutorialTexts.de.resx` (`Outline`)**
- What: the tutorial's tree, its notes (`> `) and its indentation live in one resource value of about 90 lines per language; a note's lines must sit at the item's own indentation, which only the parser (A2) knows.
- Why: the owner approves wording in these files (D-197); a misplaced `> ` or two spaces too few move a line without any message.
- Fix: covered by A2's failing parse; later by the queue item "The tutorial through an import format".
- Effort: S (with A2). Protected: no.
- Status: Done with A2 in f2342f5: a misplaced `> ` line now fails the start.

## Terms

**T1 · `ShownNotes.cs:5` (`FirstLine`), `NoteText.cs:25` (`Preview`), `app.css:146` (`note-previews`), `NoteLines.cs:7` (`Continued`)**
- What: one thing has three names: the first line of the note, the preview and previews; the " …" suffix is `Continued`.
- Why: D-42 says both "the note preview" and "the first line of the note"; code should pick one (AGENTS.md section 4b on CSS names and test ids after one glossary word).
- Fix: one word in all four places, for example `FirstLine` (`ShownNotes.FirstLine`, `NoteText.FirstLine()`, `.note-first-line`, `NoteLines.MoreFollows`); the glossary of `docs/architecture.md` gains the term if the owner wants it there.
- Effort: S. Protected: no for code; the glossary yes.
- Status: Done in part in ea6c1e5: `ShownNotes.FirstLine`, `NoteText.FirstLine()`, `.note-first-line`, `NoteLines.MoreFollows`. The glossary is not changed (`docs/**`; the owner decides whether the term goes there).

**T2 · scenario names and step texts in `Client.Specs/Outline/TutorialScreenSpecs.cs:57, 70, 83, 96, 112, 128, 180, 193, 206, 219, 232, 251`, `OutlineScreenSpecs.cs:283`, `OutlineScreenshotSpecs.cs:212, 219`, `FocusingScreenSpecs.cs:212`**
- What: names and steps say "thought" where they describe, not quote: `The_try_it_thought_of_lesson_3`, `Lesson_3_names_each_way_back_from_Focus_as_a_thought`, `D_42_D_197_The_first_line_of_a_note_under_its_thought`, "When the user taps the try-it thought".
- Why: ADR-063: tests say item, "thought" only when quoting a text the user reads. Known kind (see overlap table).
- Fix: "item" where the text describes (`The_try_it_item_of_lesson_3`), "thought" only inside a quoted title or lesson name.
- Effort: S. Protected: yes.
- Status: Done in 0e641ef and 0b456f2: the try-it steps and the screenshot scenario say "item"; the other named lines of `TutorialScreenSpecs` went with card B.

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `Client.Specs/Focus/FocusingScreenSpecs.cs:237, 257, 277`**
- What: three scenarios whose When step opens the item menu (Shift+F10, the context-menu key, a tap on ⋯ while a title is edited) sit in `FocusingScreenSpecs`, next to the earlier `D_202_Shift_F10_opens_the_item_menu_and_Escape_closes_it` (87).
- Why: AGENTS.md section 4a puts a scenario in the class named after its When step; the application specs already have `OpeningTheItemMenuSpecs`. Known kind (see overlap table).
- Fix: `Outline/OpeningTheItemMenuScreenSpecs` with these four; `OpenWhileEditingIdeasAsync` moves with them (or into `Support/` if Alt+Enter keeps using it).
- Effort: S. Protected: yes.
- Status: Done in 0e641ef: `Outline/OpeningTheItemMenuScreenSpecs` with the four scenarios; the start is `Support/EditedIdeas`. The rule proposed for AGENTS.md is not added.

**S2 · `Client.App.Specs/Focus/FocusingSpecs.cs:80-81`, `Client.App.Specs/Outline/OpeningTheItemMenuSpecs.cs:46-47`**
- What: the Given step says "' and plans' typed"; the code calls `.Type("Ideas and plans")`, which sets the whole draft.
- Why: the step and the code disagree on what the user did; the UI twin (`FocusingScreenSpecs.cs:296-303`) types " and plans" after End.
- Fix: step text "with 'Ideas' being edited to 'Ideas and plans'", or a `Device.TypeAtEnd(" and plans")`.
- Effort: S. Protected: yes.
- Status: Done in 0e641ef: "with 'Ideas' being edited to 'Ideas and plans'".

**S3 · `Client.Specs/Outline/OutlineScreenSpecs.cs:295-315, 317-339`**
- What: the Given steps say "a title of two lines"; the code writes `ExampleTitles.FourLinesLong`, which shows on two lines only because the title is clamped (`--title-lines`).
- Why: the reader of the step expects a two-line title; the reader of the code sees four lines.
- Fix: an `ExampleTitles.TwoLinesOnAPhone` (or rename `FourLinesLong` after what the specs use it for: "longer than two lines"), and the step says "a title cut to two lines".
- Effort: S. Protected: yes.
- Status: Done in 0e641ef: "a title cut to two lines"; `ExampleTitles.FourLinesLong` keeps its name.

**S4 · `Client.App.Specs/Focus/LeavingFocusSpecs.cs:81-93`**
- What: `D_42_The_outline_shows_no_whole_notes` now asserts the first line with " …"; its title still states the old negative rule. The step texts show `\\n` as literal characters ("'This is the note of this thought.\\nWrite on here…'").
- Why: the title no longer states the behaviour the Then asserts; escaped line breaks in a sentence make the reader decode them.
- Fix: `D_42_The_outline_shows_only_the_first_line_of_a_note_of_two_lines_ending_in_an_ellipsis`; step texts "a note of two lines, 'This is the note of this thought.' and '…'".
- Effort: S. Protected: yes (a spec on `main`).
- Status: Done in 0e641ef.

**S5 · `Client.App.Specs/Outline/TutorialSpecs.cs:25-34`**
- What: `D_197_A_note_line_of_the_tutorial_becomes_the_note_of_the_item_above_it_not_an_item` asserts only "not an item"; that it becomes the note is asserted in `FocusingSpecs.cs:61-73` and `TutorialSpecs.cs:37-46`.
- Why: the title promises two behaviours, the scenario checks one.
- Fix: `D_197_A_note_line_of_the_tutorial_is_not_an_item`.
- Effort: S. Protected: yes.
- Status: Done in 0e641ef.

**S6 · `Client.Specs/Outline/TutorialScreenSpecs.cs:96-126`**
- What: the arrow-key lines are checked only in English (96) and the tap lines only in German (112); the other pairs check both languages.
- Why: the reader looks for the missing two and finds no reason; the choice is invisible unless the class says it samples.
- Fix: either both languages for both lines, or one language each with the sampling named in the class (or decided by card B).
- Effort: S. Protected: yes.
- Status: Done by card B in 0b456f2: both scenarios went.

**S7 · `Client.Specs/Support/PhoneFocus.cs:39-58, 139-160` (feeds the queue item)**
- What: `ShouldShowNoteOnOneLineCutWithEllipsisUnderAsync`, `ShouldShowTitleBesideItsMarkAndTheNoteUnderItAsync` and their records `NoteLine`, `NodeWithNote` check the outline's row but sit in the Focus partial.
- Why: the partials of `Phone` are split by screen part; a reader of the row's helpers looks in `PhoneMarks.cs` or `Phone.cs`.
- Fix: a partial `PhoneRows.cs` (or `PhoneNotes.cs`) for the row's title and note, with `ShouldShowNoteUnderAsync`.
- Effort: S. Protected: yes.
- Status: Done in 9c76757 by the queue item: `PhoneRows.cs` holds the row's title and note helpers with `ShouldShowNoteUnderAsync`.

**S8 · `Client.Specs/Support/PhoneFocus.cs:48, 55`, `Phone.cs:29` (feeds the queue item)**
- What: `Phone.PageIds` is one id object for the page scripts; #52 adds two more, built inline with other property names (`dot`, `arrow`, `note`, `branch`); the scripts read `ids.title` from either.
- Why: a script's `ids.title` means the outline's title in one call and Focus's title in another; the reader checks the caller to know which.
- Fix: one ids object per screen part (`RowIds`, `FocusIds`) as named static records next to `PageIds`, passed the same way.
- Effort: S. Protected: yes.
- Status: Done in 9c76757 by the queue item: `OutlineIds` (with `dot`, `arrow`, `note`) and `FocusIds`.

**S9 · `Client.Specs/Support/OutlinePageScripts.cs:118-166, 338-399` (feeds the queue item)**
- What: #49, #51 and #52 add eleven scripts; the file now has 412 lines. Inside: `itemOf(itemOf(found).parentElement) === item` in `TitlesDirectlyUnder`; `PartsOfNodeWithNote` defines `box` and then measures the mark without it; `TextsInAnotherFont` calls `getComputedStyle` twice and accepts any family starting with the name (`Inter` matches `Interstate`); `FontIsLoaded` checks `document.fonts.check` and then the same face again.
- Why: JavaScript in C# strings has no highlighting and no JavaScript check; each of these stops the eye.
- Fix: with the queue item, into `.js` files; `parentItemOf(element)`, `box` for every part, one `familyOf(element)`, one check per question.
- Effort: M (with the queue item). Protected: yes.
- Status: Done in 9c76757 by the queue item: the scripts are functions in `Support/Scripts/*.js`; `parentItemOf`, `box` for every part, one `familyOf`, `fontIsLoaded` checks the loaded face only. `SpecHelperRules`, `CommentRules` and the spec-helper part of `MagicStringRules` read the `.js` files; `SizeRules` stays with C# types.

**S10 · `Client.Specs/Support/Phone.cs:148-153`**
- What: `ShouldShowUnderAsync` throws `InvalidOperationException("No line has the title …")` when the parent is missing and asserts with Shouldly otherwise.
- Why: two failure styles in one assertion helper; "line" where the helpers say title or item.
- Fix: `titles.ShouldNotBeNull($"No item has the title '{parent}'.")`, then `ShouldContain`.
- Effort: S. Protected: yes.
- Status: Done in 9c76757 by the queue item, in all three helpers that threw (`ShouldShowUnderAsync`, `ShouldMarkSelectedLineOnlyByItsTintAsync`, `ShouldTintLineAcrossTheOutlineAsync`).

**S11 · `Client.Specs/Outline/TutorialScreenSpecs.cs:202`, `OutlineScreenshotSpecs.cs:13`, `OutlineScreenSpecs.cs:277`, `Focus/FocusingScreenSpecs.cs:206`**
- What: the tutorial title "Try it: select this thought, then ⋯ › Focus" is a class constant in one file, a local constant in two and a literal in one; the note's first line "This is the note of this thought. …" is repeated in four files of two projects.
- Why: the next wording decision (D-197 changed it three times in three days) edits four protected files.
- Fix: a `TutorialTitles` (and `TutorialNotes`) class in `Client.Specs/Support`, read from `Texts` where the resource can give it.
- Effort: S. Protected: yes.
- Status: Done in 0e641ef: `Support/TutorialTitles`; the application specs build their own tutorials and keep their texts.

**S12 · `Client.App.Specs/Outline/TutorialSpecs.cs:37-46`, `Client.Specs/Outline/TutorialScreenSpecs.cs:193-204`, `OutlineScreenshotSpecs.cs:212-227`**
- What: "the try-it item shows the first line of its note, ending in ' …'" is asserted in an application spec, a UI spec and the screenshot spec; `TutorialScreenSpecs.cs:206-230` checks the same rule on a second item in two languages.
- Why: AGENTS.md section 4a: a UI spec checks each entry point's visible outcome once, and the variations of a rule live in the application specs; four scenarios fail together on one change.
- Fix: keep the application spec and the screenshot spec; drop or merge the UI repeats after card B.
- Effort: S. Protected: yes (deleting specs on `main` needs the owner).
- Status: Done by card B in 0b456f2: the three UI repeats went; the application spec and the screenshot spec stay.

**S13 · `Client.Specs/Outline/OutlineScreenshotSpecs.cs:218-221`**
- What: the step says "When the user taps the try-it thought"; the code calls `SelectAsync`, which taps only if the item is not yet selected.
- Why: the step and the code name different actions.
- Fix: "When the user selects the try-it item", or `TapAsync`.
- Effort: S. Protected: yes.
- Status: Done in 0e641ef: "When the user selects the try-it item".

**S14 · `Client.Specs/Themes/OwnFontScreenSpecs.cs:10, 15-38`; `Client.Specs/Outline/TutorialScreenSpecs.cs:180-251`**
- What: the class is named after a subject ("own font"), its When step is a first start; the base font is not a theme (ADR-096 keeps theme fonts with ADR-061), yet the class lives in `Themes/`. The D ids in names follow no order (`D_197_D_42_…` next to `D_42_D_197_…` in one file).
- Why: the class rule of AGENTS.md section 4a; a reader searching D-42's specs by name prefix misses half.
- Fix: `Starting/FirstStartScreenSpecs` (or the folder the glossary names for start-up); D ids in ascending order in names.
- Effort: S. Protected: yes.
- Status: Done in part in 0e641ef: `Outline/FirstStartScreenSpecs` (no glossary word names a start-up folder, and the other first-start specs sit in `Outline/`). The order of D ids is not changed: most spec names put the main decision first, so ascending order is a convention for the owner to decide.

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

Decision: (a), confirmed by the owner 2026-12-09 in the worker session; carried out in 3d2f9ba.

ADR-061 (`Accepted`) says the base font is the device's system font, the first load downloads no font, and fonts load in the background. #51 ships Inter as the base font, preloads it and counts it in the first load, as ADR-096 says; ADR-096's header still reads `status: Proposed`, and #51's description said it "may merge only once the owner accepts it". `OwnFontScreenSpecs` carries `[Trait("ADR", "ADR-096")]`; ADR-061's verify line ("no font requested before the app is usable") has no test that checks it, so nothing failed.

- (a) The owner sets ADR-096 to `Accepted` and marks the amended rules of ADR-061 inline, as `docs/adr/README.md` asks. Consequence: code and rules agree; a test for ADR-061's verify line then checks only theme fonts. Risk: none beyond the decision itself.
- (b) The owner keeps ADR-096 `Proposed` while the font is tried on the preview, and the queue gets an item to accept or revert it by a named event. Consequence: `main` breaks an `Accepted` constraint until then; a later agent reading ADR-061 may "fix" the code back to the system font. Risk: two agents work against each other.
- (c) Revert #51 until ADR-096 is accepted. Consequence: the tutorial's two-line spec (D-197) fails on CI again, because it rests on Inter (#49 waited for #51). Risk: red CI on `main` or a disabled spec, which ADR-035 forbids.

**Card B: how far the UI specs pin the tutorial's wording (D-197)**

Decision: (c), confirmed by the owner 2026-12-09 in the worker session; carried out in 0b456f2.

`TutorialScreenSpecs` has 20 scenarios; 14 assert an exact sentence of the tutorial in one or two languages. The wording changed on 2026-12-07, 2026-12-08 and twice on 2026-12-09; #52 needed the owner's approval to change two specs on `main` for it (ADR-035), and the try-it title stands in four spec files (S11).

- (a) Keep one scenario per approved sentence, as now. Consequence: every wording decision is a protected spec change the owner approves; the specs prove the exact text in both languages. Risk: churn in protected files; repeats like S12 grow.
- (b) Pin the whole tutorial outline per language in one approved snapshot (`*.verified.txt`, never accepted automatically, ADR-035), and keep scenarios only for structure and behaviour (sections, notes shown, two-line rule, a note opens in Focus). Consequence: one file to review per wording decision; scenario names stop quoting sentences. Risk: a snapshot diff is read less closely than a named scenario.
- (c) Assert structure and behaviour only, and leave the wording to the review of the `.resx` files. Consequence: fewest spec changes. Risk: a wrong or lost sentence passes every check; the German text has no second reader but the owner.

## #53: capture and the inbox

Scope and method: see the last line of "How the review ran". Line numbers are those of `main` at `b210e87`.

### Refactoring order for #53 (value against risk)

1. 53-D3, 53-D1, 53-D2: one "same or inside" walk, a named inbox-last order, the "inbox does not move" rule in one place (Domain, guarded by `InboxProperties`, the Domain specs and the mutation tests; S each).
2. 53-A2, 53-A3, 53-A4, 53-A5: one save on capture, a node view instead of a "builder" property, names that say what they do, one plural rule (src; S each).
3. 53-A1: capture out of `OutlineScreen` into its own type, before the next slice meets the 600-line limit (src; M to L).
4. 53-U1 to 53-U5: one editing toolbar, the row's level classes once, the sheet from its view, no `!` in markup, shared focus styles (src; S to M). 53-U4 and 53-A5 sit in `OutlinePage` and fit the queue item "Refactor OutlinePage and OutlinePageScripts".
5. Card C, then 53-S1 to 53-S10 (protected; S to M). 53-S6 fits the same queue item.

### Domain (`src/ThoughtTree.Domain`)

**53-D1 · `src/ThoughtTree.Domain/Outline/Tree.cs:57, 107-139`, `Place.cs:8`**
- What: `ChildrenOf` now returns `ShownChildrenOf`, the sibling order with the inbox moved last; `ShownAbove` binds `is { } inbox` and never uses it, and builds the whole top-level list to find one neighbour; `Place.Of` takes "after" from this order.
- Why: "shown" is a word of the view inside the Domain, and `ChildrenOf` no longer says that it differs from the stored sibling pointers; a reader of `Place.Of` must know that ADR-066 ("show the inbox last") changed the order every command sees.
- Fix: name the order (`ChildrenInboxLast` or a doc-free name the glossary takes, ADR-066), `ChildrenOf` calls it under that name; `InboxAtTopLevel() is not null`; `ShownAbove` reads the neighbour from the same list through one `Above(list, item)`.
- Effort: S. Protected: no (a glossary entry would be).
- Status: Done in efbc77b: `ChildrenInboxLast` names the order `ChildrenOf` returns; `AboveInboxLast` uses one `Above(siblings, item)` and binds no unused inbox.

**53-D2 · `src/ThoughtTree.Domain/Outline/OutlineCommands.cs:5-35`**
- What: ADR-066's "the inbox is not moved" is a `tree.IsInbox(movingItem)` guard in `Indented`, `Outdented`, `MovedUp` and `MovedDown`, each written into a different condition; `MovedDown` also refuses to pass the inbox, `EndOf` filters it, `Below` turns into `FirstChildOf` for it; `LastOf` narrows its parameter to `List<ItemId>` for the filtered call.
- Why: the next move command (Move to…, D-139) must remember the guard; the reader collects one rule from four expressions.
- Fix: one `Place.Move NotForInbox(Place.Move move)` (or the guard once in the caller that applies a `Place.Move`), the four commands without it; `LastOf(IReadOnlyList<ItemId>)` back.
- Effort: S. Protected: no.
- Status: Done in efbc77b: `NotForInbox` wraps the four moves (`Place.Move` properties, called as before); `MovedDown` alone keeps "nothing passes the inbox". `LastOf` keeps its `List` parameter, which the analyzer CA1859 asks for. Mutation score of the changed Domain code 83 %.

**53-D3 · `src/ThoughtTree.Domain/Outline/Tree.cs:61-72`, `TreeBuilder.cs:52-62`; `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:493-494`**
- What: #53 moves `IsInside` from `OutlineScreen` into `Tree` next to the existing `TreeBuilder.IsSameOrDescendant`: two ancestor walks with two names; `KeepsCaptureInInbox` then writes "same or inside" a third time (`parent == session.Inbox || this.IsInside(parent, session.Inbox)`).
- Why: one question, three spellings; AGENTS.md section 4b names `IsSameOrDescendant(...)` as the model.
- Fix: one `Tree.IsSameOrInside(item, ancestor)` (or `IsSameOrDescendant`, one word for both), `IsInside` built on it if still needed, and the builder's walk shared or named the same.
- Effort: S. Protected: no.
- Status: Done in efbc77b: `Tree.IsSameOrDescendant`, named as `TreeBuilder`'s; `IsInside` builds on it (a Domain spec on `main` calls it); the capture's place rule asks it once.

### Application layer (`src/ThoughtTree.Client.App`)

**53-A1 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:46-48, 301, 307-357, 375-390, 405-407, 491-502, 528-539`**
- What: `OutlineScreen` reaches 594 of the 600 lines `eng/size-limits.txt` allows; capture adds a field read 15 times, so `Done`, `Leave`, Escape, Move up and down, the place rule, `Remember` and the new-line branch each ask "capturing or not".
- Why: every outline rule now has a capture variant in the same method; the next slice fails `SizeRules`. Known kind (see overlap table).
- Fix: as `FocusTrail` did for Focus (card C of `2026-12-07-focus-with-note.md`): `CaptureSession` grows into the type that starts, places and closes a capture and holds the message; `OutlineScreen` forwards and asks it once per method.
- Effort: M to L. Protected: no.
- Status: Done in 6986934, a41bed0 and cebc6be (the last two on the owner's direction of 2026-12-10, in the queue item "Refactor OutlinePage and OutlinePageScripts"): `LineEditor` owns the edited line and takes an `ILineScope` (`OutlineScope`, or `CaptureSession`, which keeps the line in the inbox, blocks Move up and down, keeps an empty line on Backspace and the text on Cancel); `CaptureSession` starts, keeps and closes a capture; `Navigator` holds the collapsed items and the keyboard moves. `OutlineScreen` asks for the capture once, after Done, Leave, Cancel and Close; it has 388 lines, and its entry in `eng/size-limits.txt` is gone.

**53-A2 · `OutlineScreen.cs:319-357`**
- What: `StartCapture` runs `var returnTo = this.SaveEditedLine();` and then `this.SaveOpenFields()`, which saves the edited line again (it finds nothing); `CloseCapture` returns early when nothing is captured, while `Done` checked that already.
- Why: the reader looks for a case in which the second save does something.
- Fix: save once (`SaveOpenFields` returns the saved item, or `this.focus.SaveWriting()` alone after the first save); one guard.
- Effort: S. Protected: no.
- Status: Done in part in 6986934: `StartCapture` saves the edited line once, then only the written note. `CloseCapture` keeps its guard, since the sheet's Close button calls it directly.
- Status: Done by the queue item "D1: one state type for what the outline screen does" (2026-12-12): `StartCapture` ends the current mode once; `CloseCapture` has no guard, only `CapturingLine` answers it.

**53-A3 · `OutlineScreen.cs:69`, `Outline/OutlineNodes.cs:6-78`**
- What: the private property `NodeBuilder` builds a new `OutlineNodes` on every read; "builder" is the name of the in-place tool convention (`TreeBuilder`, `BuilderRules`), and this is not one. Inside, `AddOutlineLineIfPlacedAt` means "the new line, unless capturing" next to `AddNewLineIfPlacedAt`; `CapturedUnder` builds an `OutlineNode` by hand (plain, expanded, no note) next to `NodeOf`; both public methods return a mutable `List<OutlineNode>`.
- Why: three names stop the eye (builder, outline line, new line), and the captured row's state is a second copy of how a node is made.
- Fix: a method `NodesNow()` or the name `NodeView`; one `AddNewLineIfPlacedAt(nodes, place)` that the capture filter skips; `CapturedUnder` through `NodeOf` with the captured filter; return `IReadOnlyList<OutlineNode>`.
- Effort: S. Protected: no.
- Status: Done in 6986934: `NodesNow()`; one `NodesUnder` with a private `Sheet` for the outline and the capture sheet, so `NodeOf` builds a captured line; `IReadOnlyList` returned.

**53-A4 · `OutlineScreen.cs:48, 405-407, 496-502, 528-539`, `Capture/CaptureSession.cs:10-12`**
- What: `MoveOutsideCapture` moves only when not capturing (it reads as "move out of the capture"); `Remember(created)` adds to the capture or selects; `Message` is the capture's confirmation; `CaptureSession.With(item)` adds a captured item.
- Why: each name says less than, or other than, what the member does.
- Fix: `MoveUnlessCapturing`, `KeepCreated` (or two calls at the call site), `CaptureMessage` for the property, `WithCaptured(item)`.
- Effort: S. Protected: no.
- Status: Done in part in 6986934: `MoveUnlessCapturing`, `KeepCreated`, `WithCaptured`. `Message` keeps its name, since the protected helper `DeviceCapture.Message` reads it.
- Status: Done by the queue item "D1: one state type for what the outline screen does" (2026-12-12): `MoveUnlessCapturing` and `KeepCreated` are gone (each mode does its own step); `Message` keeps its name for the same reason.

**53-A5 · `src/ThoughtTree.Client/Outline/OutlinePage.razor.cs:41-47`; `tests/specify/ThoughtTree.Client.Specs/Support/Texts.cs` (`CapturedIntoTheInbox`); `Program.cs:17-19`**
- What: the choice between "one" and "many" captured items is made in the page (`{ Captured.Value: 1 }`) and again in the spec helper (`count == 1`); `Program.cs` builds the inbox title inline (`new TitleText(localizer[OutlineTexts.Inbox].Value)`) next to `TutorialTexts.Tree(...)` for the tutorial.
- Why: a third plural form (another language, ADR-032) changes two places, one protected; the start of a tree is composed in two styles. Fits the queue item (`OutlinePage`).
- Fix: one method on `OutlineTexts` (or `CaptureTexts`) that picks the key from an `ItemCount`, used by the page and the helper; `OutlineTexts.InboxTitle(localizer)` like `TutorialTexts.Tree`.
- Effort: S. Protected: in part (`Texts.cs`).
- Status: Done in 283d2d6 by the queue item: `OutlineTexts.CapturedKeyOf(ItemCount)` for the page and `Texts.CapturedIntoTheInbox`, both texts formatted with (count, inbox); `OutlineTexts.InboxTitle(texts)` in `Program.cs`.

### Client UI (`src/ThoughtTree.Client`)

**53-U1 · `src/ThoughtTree.Client/Capture/CaptureSheet.razor:14-25`, `Outline/OutlinePage.razor:54-66`**
- What: the capture sheet repeats the editing toolbar's D-54 slots (text undo and redo, Outdent, Indent, note, tag, Done) and puts `FreeSlot` where Move up and Move down stand.
- Why: a change to the slots of D-54 (D-200 is open) is made twice and can drift.
- Fix: one `EditingToolbar` component with a parameter for the tools that act (or for the capture variant), used by both.
- Effort: S. Protected: no.
- Status: Done in 6986934: `EditingToolbar` with `ToolbarPlace` (`Outline`, `CaptureSheet`).

**53-U2 · `Capture/CapturedLine.razor.cs:21-25`, `CapturedLine.razor:7-22`; `Outline/OutlineLine.razor.cs:42-46`**
- What: `ChildLevel`, `ChildListClass` (with the literals `"children at-even-level"`, `"children at-odd-level"`) and `ShowsChildren` are copied from `OutlineLine`, and the `li`/`ul` structure with them.
- Why: the indentation by level (D-201) lives in two components; `CloneRules` does not see one-line members. Known kind (see overlap table).
- Fix: a small `TreeLevel` value (level, child level, list class) used by both rows, or `CapturedLine` renders through `OutlineLine` with a read-only state.
- Effort: S. Protected: no.
- Status: Done in 6986934: `ChildList.LevelBelow` and `ChildList.ClassBelow` for both rows.

**53-U3 · `Capture/CaptureSheet.razor.cs:15-31`**
- What: the sheet takes its `View` as a parameter and also injects `OutlineScreen` for the tree name and the commands; `Target` joins inbox and tree name with the literal `" · "` and tests `Length == 0` instead of `IsEmpty()`.
- Why: two sources of state for one component; the order and punctuation of a visible text sit outside the resource files (ADR-032), so a right-to-left language cannot change them. Known kind (see overlap table).
- Fix: `CaptureView` carries the tree name; a resource format "{0} · {1}"; `IsEmpty()`.
- Effort: S. Protected: no.
- Status: Done in 6986934: `CaptureView.Tree`, the resource text `CaptureTarget` "{0} · {1}" in both languages, `TreeName.IsEmpty()`. The sheet injects `OutlineScreen` for its commands only.

**53-U4 · `Outline/OutlinePage.razor:69-71`**
- What: `<CaptureSheet View="this.Screen.Capture!" … />` inside `case ScreenMode.Capturing`, while Focus is reached through `case { } focused` on `this.Screen.Focus`.
- Why: the `!` asks the reader to trust that the mode and the view agree; two patterns for two sheets in one page. Fits the queue item (`OutlinePage`).
- Fix: switch on `this.Screen.Capture` as on `Focus`, or a named property `CaptureView` in the code-behind that the mode guarantees.
- Effort: S. Protected: no.
- Status: Done in 283d2d6 by the queue item: a switch on `this.Screen.Capture`, as on `Focus`.

**53-U5 · `wwwroot/css/app.css` (`.capture-button:focus-visible`, `.capture-close:focus-visible`, `.message-area`, `.message`), `tokens.css:53-56`, `OutlineTexts.cs` (`Close`)**
- What: two new focus rules repeat the outline of the shared focus selector; the message is hidden by a CSS animation of `--message-time`, while `OutlineScreen` keeps the message until the next capture; the class `message`, the area `message-area` and the text key `Close` are generic names for capture parts.
- Why: copied styles drift (known kind); a state the user no longer sees reads as a leak; generic names collide with the next message or close button (AGENTS.md section 4b: names after the glossary word of the part).
- Fix: add both selectors to the shared focus rule; `capture-message`, `CloseCapture`; a comment-free way to tie state and display, for example the page clears the message on the next action.
- Effort: S. Protected: no.
- Status: Done in part in 6986934: the focus rules are shared; `capture-message`, `capture-message-area`, `CloseCapture`. The message's lifetime is behaviour and stays as it is.

### Specifications and spec helpers (`tests/specify`, `tests/secure`), all protected

**53-S1 · `Client.App.Specs/Capture/CapturingSpecs.cs:75, 90, 138`, `Client.App.Specs/Outline/PlacingAroundTheInboxSpecs.cs:26, 41, 56`, `Client.Specs/Capture/CapturingScreenSpecs.cs:92`**
- What: scenarios whose When step closes the sheet (138, Escape at 92), presses Backspace (75, 90), moves or indents (PlacingAroundTheInbox) sit in classes named after a topic.
- Why: AGENTS.md section 4a. Known kind (see overlap table).
- Fix: `ClosingTheCaptureSheetSpecs` and a `ClosingTheCaptureSheetScreenSpecs`; the moves to `MovingSpecs` and `IndentingSpecs`; Backspace with the other Backspace scenarios.
- Effort: S. Protected: yes.
- Status: Done in 0e641ef: the application `PlacingAroundTheInboxSpecs` is gone (which also ends 53-S7's name clash); `ClosingTheCaptureSheetScreenSpecs` holds Escape.

**53-S2 · `CapturingSpecs.cs:37, 52, 145`, `PlacingAroundTheInboxSpecs.cs:18, 33, 48, 63`, `CapturingScreenSpecs.cs:43-90`**
- What: When steps chain commands ("captures 'New' and closes the sheet", "moves the line up and is done"); the UI scenario at 43 opens, types and closes with a Then after each, and its title joins three behaviours with "and".
- Why: one behaviour per scenario; the UI path exception covers one path, not separate commands (owner, 2026-12-08). Known kind (see overlap table).
- Fix: Given steps reach the state, the When does one thing; split the UI scenario into open, capture and close.
- Effort: M. Protected: yes.
- Status: Not done: splitting a chained When step changes what its Then can observe while a line is still edited, so each scenario needs its own Given. Open for this branch or a later one.

**53-S3 · 71 expected outlines in 20 files of `Client.App.Specs` end in `\n- Inbox`**
- What: #53 changed every outline assertion on `main` to end with the inbox line; `Texts.TutorialFollowedBy` adds it for the UI specs.
- Why: each future spec repeats it, and a change of the inbox's title or place edits all of them. Decision: card C.
- Fix: after card C.
- Effort: M. Protected: yes.
- Status: Done with card C: `Device.Outline` without the inbox, `Device.OutlineWithInbox` for the inbox specs; the other expected outlines lost their `
- Inbox`.

**53-S4 · `CapturingSpecs.cs:30, 45, 60, 105`, `CapturingScreenSpecs.cs:43, 92, 161`, `Support/PhoneCapture.cs` (`ShouldShowCapturedThoughtsAsync`)**
- What: names say "thought" where they describe ("A_captured_thought_goes_first_inside_the_inbox").
- Why: ADR-063. Known kind (T2 above).
- Fix: "item".
- Effort: S. Protected: yes.
- Status: Done in 0e641ef.

**53-S5 · `Client.Specs/Support/PhoneCapture.cs:30, 47, 57`**
- What: assertions named `CapturedLineShouldShowTheOutlinesMarkAsync`, `MessageShouldSitAtTheTopAsync`, `CaptureButtonShouldFloatAtTheThumbsCornerAboveAsync` next to `ShouldShow…Async`; missing boxes and viewports throw `InvalidOperationException`.
- Why: two naming patterns for one kind of helper. Known kind (see overlap table).
- Fix: `ShouldShowTheOutlinesMarkOnTheCapturedLineAsync`, `ShouldShowTheMessageAtTheTopAsync`, `ShouldFloatTheCaptureButtonAtTheThumbsCornerAboveAsync`; `ShouldNotBeNull` for the boxes.
- Effort: S. Protected: yes.
- Status: Done in 0e641ef.

**53-S6 · `Client.Specs/Support/OutlinePageScripts.cs` (`MessageTimeOf`), `Phone.cs` (`OpenWithMessageTimeAsync`), `EveryLook.cs` (`OpenWithMessageTimeAsync`, `SaveScreenshotsWithRunningAnimationsAsync`)**
- What: an init script that sets the token `--message-time` by its literal name sits among the page scripts; opening with a message time is a second `Open…` path in two helpers.
- Why: a token name as a literal in a script string; feeds the queue item "Refactor OutlinePage and OutlinePageScripts".
- Fix: the token name from `Support/Tokens.cs`; one `OpenAsync(browser, look, options)` with the message time as an option; the script into the `.js` files of the queue item.
- Effort: S. Protected: yes.
- Status: Done in 9c76757 and ef80e07 by the queue item: `Tokens.MessageTime`, the script in `Support/Scripts/settings.js`, and one open path with `PageSettings` (`Phone.OpenAsync`, `Phone.OpenOnAsync`, `EveryLook.OpenAsync` with the settings); the owner approved the change of `CaptureScreenshotSpecs` and `BarSlotScreenSpecs` on 2026-12-10.

**53-S7 · `Domain.Specs/Outline/PlacingAroundTheInboxSpecs.cs`, `Client.App.Specs/Outline/PlacingAroundTheInboxSpecs.cs`**
- What: two classes of the same name in two projects; the Domain one's steps say "When the end of the top level is looked up" and "the place below the inbox is looked up".
- Why: a filter by class name runs both; "looked up" names a mechanism, not a behaviour (AGENTS.md section 4a: domain language).
- Fix: with 53-S1 the application class goes; the Domain steps "When an item is added at the end of the top level", "When an item is added below the inbox".
- Effort: S. Protected: yes.
- Status: Done in 0e641ef.

**53-S8 · `Client.App.Specs/Support/DeviceCapture.cs:14, 20-25`**
- What: `CapturedMarkOf` and `LeaveTheCaptureLine` both start from `this.screen.Capture?.Lines ?? []`, and a missing sheet ends in `Single` throwing "Sequence contains no elements".
- Why: a spec that fails because the sheet did not open reports a LINQ error.
- Fix: one private `CaptureLines()` that fails with "The capture sheet is not open."
- Effort: S. Protected: yes.
- Status: Done in 0e641ef.

**53-S9 · `tests/secure/ThoughtTree.Domain.Properties/Outline/InboxProperties.cs:33, 47`**
- What: `D_68_…` in property names; D-68 is the inbox decision, ADR-066 the rule the properties secure (`[Trait("ADR", "ADR-066")]` is present).
- Why: fine by the rules; noted only because the securing tests elsewhere name `INV-n`, not `D-n`. No change needed unless the owner wants an invariant id for "the inbox is last".
- Fix: none, or an `INV-n` in the invariant catalogue (owner).
- Effort: S. Protected: yes.
- Status: No change, as the review proposes.

**53-S10 · `Client.App.Specs/Support/Device.cs:20` (`new TitleText("Inbox")`), `Client.Specs/Support/Texts.cs` (`InboxLine`)**
- What: the application specs name the inbox with a literal, the UI specs read it from the resource.
- Why: two sources for one title; harmless, but the reader of an application spec cannot tell that "Inbox" is the app's text.
- Fix: a constant `ExampleTitles.Inbox` (or the resource read through `tests/support`) for both.
- Effort: S. Protected: yes.
- Status: Done in part with card C: the application specs' inbox title is one constant `InboxTitle` in `Device`; the UI specs keep reading it from the resource.

### Overlap with earlier reviews (#53)

| Finding | Known as | Proposed check from now on |
| --- | --- | --- |
| 53-A1 | `2026-12-07-focus-with-note.md`, A1; `2026-12-07-bottom-bar-and-expand-collapse.md`, A1 | `SizeRules` exists and fails at 600; no new check. The next slice should start with 53-A1 rather than raise the limit |
| 53-U2, 53-U5 | `2026-12-07-focus-with-note.md`, U10; `2026-12-06-editing-state-and-top-bar-fixes.md`, U2, U3 | `CloneRules` for three consecutive equal members in two `.razor.cs` files, and for equal declaration blocks in `app.css` |
| 53-U3 | `2026-12-07-focus-with-note.md`, U2 | `ComponentRules`: fail on a component that has a `[Parameter]` of a view type from Client.App and also injects `OutlineScreen` |
| 53-U4 | `2026-12-05-slice-1-outline.md`, A3 (`!`) | `ComponentRules`: fail on the null-forgiving `!` in a `.razor` file |
| 53-S1 | `2026-12-07-focus-with-note.md`, S1 | the AGENTS.md rule proposed above for UI classes; no check can read a When step |
| 53-S2 | `2026-12-07-focus-with-note.md`, S2; `2026-12-05-slice-1-outline.md`, S1 | `SpecHelperRules`: fail on a When step text that joins two verbs with " and " (a list of words to start with: closes, is done, presses, types) |
| 53-S4 | `2026-12-07-focus-with-note.md`, T1; T2 above | as for T2 above |
| 53-S5 | `2026-12-06-editing-state-and-top-bar-fixes.md`, S2 | `NameRules`: a public `Task` method of a spec helper that asserts starts with `Should` |

New kinds: 53-D3 (an architecture rule against two methods in `src/ThoughtTree.Domain` that walk `Parent` in a loop) and 53-A3 ("Builder" in a name under `src/` only for an `internal sealed` builder type, an extension of `BuilderRules`).

**Card C: the inbox line in every outline assertion (53-S3)**

Decision (owner, 2026-12-09, confirmed in the worker session): "There will more things come that hit the tree, like tags and templates. I'd like to only check for the affected parts of the tree when writing specs", "or maybe build a tree that only contains the needed nodes for the feature being build". A spec sets up and asserts only what its feature needs; the inbox, and later tags and templates, shows only in the specs about it; the rule is in AGENTS.md section 4a.

Design, carried out in the commit "spec: outline assertions show only the part of the tree their feature needs": the device keeps the inbox that ADR-066 creates; `Device.Outline` renders the outline without the top-level inbox, `Device.OutlineWithInbox` all of it for the specs about the inbox; every other expected outline dropped its `\n- Inbox`. The UI specs already add the inbox line in one helper (`Texts.TutorialFollowedBy`), so no UI string repeats it; that helper follows the rule when the next UI spec needs a tree without it.

ADR-066 creates the inbox with every tree, so since #53 the application specs' device starts with one, and 71 expected outlines in 20 files end in `\n- Inbox`; the owner approved that change of specs on `main` in #53.

- (a) Keep it: every outline string shows the whole tree. Consequence: the specs show exactly what the user sees. Risk: each new spec repeats the line, and a change of the inbox's title, place or presence (D-68, a theme for it, ADR-066) edits every one of them, all protected.
- (b) `Device.Outline` renders the tree without the inbox, and a second property (`OutlineWithInbox`) serves the inbox specs. Consequence: the 71 strings go back to their earlier form; one helper decides what "the outline" means. Risk: a bug that puts an item into or after the inbox passes every spec that reads `Outline`.
- (c) The device starts without an inbox unless a Given step asks for one (`TreeStart` without an inbox). Consequence: the earlier specs are untouched by later inbox changes. Risk: the specs no longer run on the tree the app creates (ADR-066 "MUST create the inbox when a tree is created"), so an interaction between the inbox and another rule is only seen by the inbox specs.
