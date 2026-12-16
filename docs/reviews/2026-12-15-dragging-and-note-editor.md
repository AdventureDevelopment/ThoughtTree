# Clean-code review of #75, #76 and #80 (dragging follow-ups, note editor), 2026-12-15

TL;DR: an independent review of the production code of #75 ("refactor: carry out the clean-code review of #74", `6afb114`), #76 ("feat: let the drag lift answer directly and run drag specs on the page clock", `6da1993`) and #80 ("feat: write notes in CodeMirror, formatted as you type and read formatted in Focus", `04ec247`), with the specs and spec helpers that changed with them. The drag code after #75 and #76 reads well: one look per node state, a lift that answers directly, the page clock in the drag specs; what is left there is small (L14, L21). The weight is in #80: the note editor's App layer is sound in its parts (a closed `EditorFormats`, pure `MarkerInsertion`, positions as their own types), but one command enum of three kinds is sorted again in five switches (D1), what an editor report means is decided in a Client event-args class outside the App specs (D2), the reader and the paste know two different heading grammars (D3), the on-screen keyboard heuristic lives in two scripts (D6), and our own editor theme carries literal sizes into the generated sheet that the verify lines leave out, so the editor and the reading view show headings at different sizes (D7). 37 findings: 9 design, 21 line, 7 in specs and spec helpers (all 7 protected). One decision card (A), four rules cards (R1 to R4). Carried out 2026-12-16: all 37 findings done, each marked below with its commit (D2 leaves the fake's `ReportTo`, as marked); the cards decided by the owner on 2026-12-15.

## How the review ran

- One reviewer session that did not build the code read AGENTS.md, `docs/adr/README.md`, `docs/design/README.md`, the design notes `docs/design/2026-12-13-dragging.md` and `docs/design/2026-12-14-markdown.md`, and the rules of the `Accepted` ADRs that matter most to the files in scope (ADR-029, 033, 039, 041, 042, 045, 052, 054, 063, 064, 072, 079, 097, 098); nearly every `Accepted` ADR's `applies_to` matches `src/ThoughtTree.Client*/**`, the others were not read whole.
- Scope: the `src/**` changes of the three pull requests and the specs and helpers that changed with them; every type that code touches read whole on `main` (`04ec247`): in Client.App `Formatting/` (all 31 files), `FocusTrail`, `FocusView`, `KeyboardReturn`, `WritingInFocus`, `PastedHeadings`, `TypedHeading`, `OutlineScreen`, `ScreenState`, `LineState`, `EditedLine`, `Navigator`, `CollapsedItems`, `Dragging`, `Landing`, `DragPosition`, `IDragTarget`, `LiftOutcome`, `ScreenContext`, `ScreenMessage`, `MoveMessage`, `CaptureMessage`, `OutlineNode`, `NodeState`; in Client `NoteEditor`, `PageVisibilityEvents`, `VisibilityReport`, `DragGestures`, `DragLifting`, `IDragGestures`, `INoteEditorView`, `IPageVisibility`, `NoteEditorPlace`, `NoteEditorTexts`, `FocusPage`, `NoteToolbar`, `NoteTool`, `FormattedNote`, `FormattedInline`, `FormattedLink`, `FormattedTable`, `HeadingElement`, `NoteEditEventArgs`, `NoteCommandEventArgs`, `NoteEditKind`, `OutlinePage`, `OutlineLine`, `NodeLook`, `DragReport`, `DragReportEventArgs`, `KeyboardFocus`, `OutlineTexts`, `TestIds`, `drag-gestures.js`, `page-visibility.js`; the bundle's sources `eng/note-editor/src/*.js` as the code behind `wwwroot/js/note-editor.js`; the helpers `Device`, `DeviceFormatting`, `FakeNoteEditor`, `NoteMarkup`, `PhoneFocus`, `PhoneDrag`, `PageCore`, `focus.js`. The docs, sketch, CI and build changes of the three pull requests were context only.
- Step 1, design: signs 1 to 3 and 7 measured with `python3 -I eng/measure/measure_types.py --at origin/main` (full history fetched); signs 8, 10, 13 and 14 by reading. Step 2, lines. Step 3, AGENTS.md against this work.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards (section "Overlap").
- No code was run or changed. "Protected" means the fix edits `tests/specify/**`, the reference model, `tests/data/**` or `docs/**` (ADR-035; spec changes on `main` listed in the pull request, ADR-099). Effort: S under an hour, M a few hours, L a day or more.

### Measurement (`origin/main` at `04ec247`)

| Type | Lines / limit | Fields not readonly | Public members | Latest in a row | Signs |
| --- | --- | --- | --- | --- | --- |
| `OutlineScreen` | 248 / 400 | 1 | 65 | 4 | 3, 7 (known, see "Overlap") |
| `ScreenState` | 128 / 400 | 0 | 53 | 1 | 3 (one virtual member per command) |
| `InlineReader` | 362 / 400 | 1 | 2 | 1 | 1 (D4) |
| `BlockReader` | 163 / 400 | 1 | 1 | 1 | none |
| `NoteEditor` (adapter) | 90 / 400 | 5 | 7 | 1 | 2 (L15) |
| `FocusPage` (code-behind) | 156 / 400 | 5 | 5 | 1 | 2 (five `ElementReference`s, as the note says) |
| `OutlinePage` (code-behind) | 161 / 400 | 2 | 1 | 4 | 7 (#74, #75, #76, #80; #75 is a pure restructuring) |
| `OutlineTexts` | 125 / 400 | 0 | 53 | 1 | 3 (L20) |
| `TestIds` | 76 / 400 | 0 | 37 | 1 | 3 (a constant list) |
| `EditorFormats`, `MarkerInsertion`, `NoteFormatting`, `LineState`, `EditedLine`, `FocusTrail`, `WritingInFocus`, `KeyboardFocus`, `BrowserPage`, `Navigator`, `Dragging`, `Landing`, `DragGestures` | 22 to 144 | 0 to 3 | 2 to 21 | 0 or 1 | none |
| `PhoneFocus` (Client.Specs helper, not counted by `SizeRules`) | 339 | 0 | 34 | - | 1 by its count (S5) |

Signs 8 and 10 by reading: `FormattingCommand` is switched over in five places (D1, sign 8); #80 changed 9 existing members as its note counts, plus `Navigator.CollapseAll`, `Navigator.ExpandAll` and `Browsing.ExpandAll`, which the note does not list (D9).

## Refactoring order (value against risk)

1. L1 to L3, L5 to L8, L10 to L19, L21: small `src` fixes, no protected path (S each; Client.App has no mutation tests, so each runs under the App specs and the UI specs of Focus).
2. D3: one heading grammar, with a new App spec for an indented pasted heading first (S to M).
3. D1 with L20: the command kinds in one place, then the toolbar texts in their own class (M).
4. D2: the meaning of an editor report in Client.App, with App specs through the same entry (M).
5. D6, D7: one keyboard heuristic; the note's look in `app.css` with tokens (M each; the bundle is rebuilt and the sheet regenerated).
6. D4 with L4 and L9: the reader's entry points and `InlineReader` under 80 % (M).
7. D8: the spec-only exports out of the shipped bundle (M; needs the spec host of #71).
8. S1 to S7 (protected; S each, S5 M); D9 and S3 with R2 (protected, docs and spec names).
9. D5 as card A decides.

## Design findings

**D1 · `FormattingCommand`, `NoteFormatting.ApplyAsync`, `EditorFormats.InNote.IsAvailable`, `MarkerInsertion.For`, `NoteTool.Pressed`, `OutlineTexts.KeyOf` · one enum of three kinds, sorted again in five switches**
- What: `FormattingCommand` holds three kinds of button: the editor's typing history (`Undo`, `Redo`), toggles that show as pressed (`Bold` to `Quote`, eight), and actions (`Outdent`, `Indent`, `Table`, `WebLink`, `Divider`). Each switch sorts them again: `NoteFormatting.ApplyAsync` (`NoteFormatting.cs:19-27`) sends history to the editor and the other thirteen to `MarkerInsertion`, whose own switch throws for `Undo` and `Redo` (`MarkerInsertion.cs:31`); `NoteTool.Pressed` (`NoteTool.razor.cs:29-36`) decides in the UI which commands are toggles; `EditorFormats.InNote.IsAvailable` (`EditorFormats.cs:62-68`) lists all fifteen to make two depend on a list line.
- Why: a new button (the `[[` link waits for D-9) edits five switches in three projects' worth of files (sign 8); whether a command toggles is App knowledge the UI should only read (ADR-041); a thrown `ArgumentOutOfRangeException` marks a case the types could rule out.
- Fix: one App mapping from command to kind (`ToolKind { TypingHistory, Toggle, Action }`) beside the enum; `EditorFormats` answers `ToolPress PressOf(command)` (`NotAToggle`, `Pressed`, `NotPressed`) so `NoteTool` maps it to `aria-pressed` without a list; `NoteFormatting.ApplyAsync` switches on the kind; `MarkerInsertion.For` takes only the commands it handles (a second enum, or the kind's guard) so the throw goes.
- Effort: M. Protected: no.
- **Done**, `bc7f592`: `ToolUse` maps each command once to its kind; `NoteToolbarState.PressOf` answers `ToolPress`; `MarkerInsertion.For` takes a `MarkerCommand`, the throw is gone.

**D2 · `NoteEditEventArgs.ApplyTo` (Client), `FakeNoteEditor` (App specs) · what an editor report means is decided in the UI layer, outside the App specs**
- What: `NoteEditEventArgs.ApplyTo` (`Client/Focus/NoteEditEventArgs.cs:21-46`) orders calls on three objects: `Focused` starts writing; `Blurred` stops the formats, leaves writing and returns before the report; `Pasted` tells the view, marks the paste, then writes; every other kind reports text and selection to `NoteFormatting`. The App specs never run this order: `FakeNoteEditor.Show` (`Client.App.Specs/Support/FakeNoteEditor.cs:69-74`) writes the note and reports to `NoteFormatting` itself, after a `ReportTo` call that must come first (`formatting!`).
- Why: ADR-041 keeps use cases in Client.App and components to forwarding input; the sequence (paste before write, no report after blur) is a use case, and it is covered only by UI specs. `DragReportEventArgs` (#75) shows the lighter form: it only maps a report to one call.
- Fix: one App entry, for example `NoteFormatting.Report(NoteReport)` or `OutlineScreen.ReportNote(NoteReport)`, with `NoteReport` a closed record (`Focused`, `Blurred`, `Typed(note, selection)`, `Pasted(note, selection)`, `Moved(selection)`); `NoteEditEventArgs` converts and calls it, and keeps only `editor.Typed`, which belongs to the Client's view. The fake reports through the same entry, so its two-step wiring goes.
- Effort: M. Protected: no for `src`; the fake is a spec helper (protected).
- **Done**, `f0ed624`: the closed record `NoteReport` applies itself in Client.App through `NoteFormatting.Report(screen, report)`; the App spec helpers report through it. Not done: the fake's `ReportTo` stays, since `NoteFormatting` needs the editor at construction.

**D3 · `MarkdownHeading` (`Formatting/MarkdownHeading.cs:15`), `MarkdownLines.Heading` (`Formatting/MarkdownLines.cs:15`), `MarkerInsertion.HeadingMarker` (`MarkerInsertion.cs:7`) · two heading grammars**
- What: the reader takes up to three spaces before `#` and drops closing `#`s (`MarkdownLines.Heading`); the paste question finds headings with `MarkdownHeading.Pasted`, which takes no leading space and keeps closing `#`s in the title. So a pasted `   ## Plans` is not asked about, yet reads as a heading in Focus, and `## Plans ##` becomes the item "Plans ##". `"## "` is spelled in `MarkdownHeading.TypedMarker` and in `MarkerInsertion.HeadingMarker`.
- Why: ADR-072 asks before converting pasted headings and stores no headings in notes written in the app (while the tree feature is on, ADR-079); a heading the reader shows but the paste does not see slips past both. The design note says `MarkdownReader` "uses its heading pattern for paste (D-155) and bold lines (D-185)"; the code has two patterns (drift).
- Fix: one heading pattern in `MarkdownLines` (with its multiline form for `PastedHeadings`), its content group used as the title; `MarkdownHeading` keeps the typed marker only, and `MarkerInsertion` uses it. An App spec for an indented pasted heading first.
- Effort: S to M. Protected: no (a new spec is added, none changed).
- **Done**, `ba0902b`: `MarkdownLines.TitledHeading` is the one heading grammar for reading and paste; three new App specs.

**D4 · `MarkdownReader`, `BlockReader`, `InlineReader`, `NoteLine`, `CursorFormats` · "one Markdown parser" has three entry points, and `InlineReader` is at 91 % of the limit**
- What: `MarkdownReader` (`MarkdownReader.cs:7`) is one line that passes to `BlockReader.Read` (sign 9, middle man). The formats at the cursor do not come from it, as the note says, but from `NoteLine.Spans` through `InlineReader.Parse`; the line's prefix (quote, list, heading) is matched in `NoteLine.ContentStart` (`NoteLine.cs:36-48`) and again in `CursorFormats.At` (`CursorFormats.cs:14-28`). `InlineReader` (362 lines, sign 1) holds four jobs: the character loop, code spans and escapes, links and pictures with their bracket stack, and CommonMark's emphasis resolution with its span recording.
- Why: the next Markdown step (titles, rows, plain text and the first link, all named for `MarkdownReader` in the note) will add to whichever entry is nearest; `InlineReader` cannot take that step's additions under 400 lines.
- Fix: `MarkdownReader` becomes the one entry the note describes (blocks, the formats at a position, later plain text and first link), or it is removed and `BlockReader` named as the entry; `CursorFormats` reads the prefix through `NoteLine`'s one reading of it; `InlineReader` splits out the emphasis resolution (`ProcessEmphasis`, `OpenerFor`, `Wrap` with `InlineRun`, about 90 lines) and the link destination (L2).
- Effort: M. Protected: no.
- **Done**, `500d82f`: `MarkdownReader` reads the blocks and the formats at the cursor (`CursorFormats` folded in), `NoteLine` reads a line's marks once, `InlineReader` hands emphasis to `EmphasisResolver` and the destination to `LinkDestination` (296 lines).

**D5 · `InlineText`, `NoteBlock`, `FormattedLink`, `HeadingElement`, `NoteMarkup` · a kind plus every field of every kind**
- What: both types carry an enum `Element` and the fields of all their kinds, filled by private factories (`InlineText.cs:5-32`, `NoteBlock.cs:5-35`). A link's `Target` is nullable, so `FormattedLink.razor.cs:15, 17` and `NoteMarkup.cs:165` write `Target!`; a picture keeps its address in `Text` (`InlineText.cs:32`), so `Text` means the words for one kind and an address for another; every block has a `Level`, `HeadingLevel.None` for all but headings, and `HeadingElement` clamps it (L18). The design note chose this on purpose: `StateSwitchRules` forbids switching over the cases of a closed record, and the components branch on the kind.
- Why: sign 14 (combinations that should not exist can be represented); the factories keep them out today, the readers of the fields must trust that.
- Fix: as card A decides.
- Effort: M (b, c) or none (a). Protected: no.
- **Done**, `cc7bbd8`, `860e067`: card A (d).

**D6 · `eng/note-editor/src/keyboard.js`, `wwwroot/js/page-visibility.js` · one on-screen keyboard heuristic in two scripts**
- What: both define `keyboardThreshold = 120`, `settleTime = 350`, the same `orientation`, `viewportHeight` and `fullHeights` per orientation, and decide "keyboard up" each their own way (`keyboard.js:1-21`, `page-visibility.js:1-28`). The note's last section says the keyboard memory "moves from `keyboard.js` into `page-visibility.js`"; the heuristic stayed in both (drift).
- Why: a change of the threshold needs two edits, one of them a bundle rebuild; the toolbar's placement and the return after a hide can disagree about the same keyboard. ADR-042 asks for thin interop; this logic has no C# fake and is twice untested by App specs.
- Fix: `page-visibility.js` (already watching every text field) owns the heuristic and sets the page attribute that places the toolbar; `keyboard.js` and its `watchKeyboard` leave the bundle. The CSS scopes the attribute to the note toolbar.
- Effort: M. Protected: no.
- **Done**, `275143f`.

**D7 · `eng/note-editor/src/editor.js:9-37` (the theme), `wwwroot/css/codemirror.css:81-93`, `app.css:681-690` · our own theme's literals land in the sheet the verify lines leave out**
- What: the owner left the generated `codemirror.css` out of the verify lines of ADR-033 and ADR-064 because it is "CodeMirror's published base theme ... its colours overridden by our theme with tokens" (note, "Style sheet and the verify lines"). Our theme in `editor.js` is generated into the same sheet with literal sizes and a font stack (`1.375em`, `1.2em`, `1.05em`, `0.875em`, `2px`, `opacity 0.6`, `ui-monospace, Menlo, Consolas, monospace`) and a physical `borderLeft`. The reading view sets every heading to `--text-size` (`app.css:681-690`), the editor to 1.375, 1.2 and 1.05 em: the same note shows its headings at two sizes as the user taps between reading and writing.
- Why: ADR-064 allows only semantic tokens for sizes and fonts; the exemption covers CodeMirror's sheet, not ours, and the check cannot tell them apart.
- Fix: the theme in `editor.js` keeps only what must be JavaScript; `HighlightStyle.define` names fixed classes (`{ tag, class: "note-heading-1" }`), and `app.css` styles those classes and the `.cm-*` parts with tokens, shared with the reading view (`.formatted-note h1` and the editor's heading class from one rule). A code-font token if none fits.
- Effort: M. Protected: no.
- **Done**, `6ba4bde`: four tokens added (`--font-code`, `--text-size-code`, `--caret-width`, `--marker-opacity`).

**D8 · `eng/note-editor/src/main.js:151-172` (`textOf`, `structureOf`, `readNames`) · spec hooks shipped to every user**
- What: two exports and a name table exist only for UI specs (`Support/Scripts/focus.js:16, 134`); they ship in the 333 kB bundle.
- Why: production code that only tests call is dead code for the user and a surface no check owns; #71 built a spec host with hooks for state and time, which is the place for them.
- Fix: a second entry built from the same sources for the spec host (or the hooks attached by the spec host's own script through a documented view handle), so `note-editor.js` exports only what the app calls.
- Effort: M. Protected: no (spec scripts change with it: yes for those).
- **Done**, `1385ebb`: a second bundle entry `written-note.js` for the spec host.

**D9 · `docs/design/2026-12-14-markdown.md` · three drifts the note does not record**
- What: (1) #80 also changes Collapse all and Expand all on a Focus page (owner, D-79, 2026-12-15): `Navigator.CollapseAll`, `Navigator.ExpandAll(root)`, `CollapsedItems.ExpandAll`, `Browsing.ExpandAll` are not in "Types that change" or sign 10. (2) `INoteEditorView.ShowAsync` takes `Func<NoteText>`, not a note (note line 55). (3) D3 and D6 above.
- Why: the note is the record a later reviewer and the next Markdown step measure against (ADR-097).
- Fix: one line each in the note's last section.
- Effort: S. Protected: yes.
- **Done**, `76dac2d`, with card R2; the note is frozen from this pull request on (ADR-100).

## Line findings

**L1 · `src/ThoughtTree.Client.App/Formatting/InlineReader.cs:20, 77, 80, 206`; `InlineRun.cs:21, 23`**
- What: `OpenBracketAt(isPicture: true)` and `(isPicture: false)`; the bracket stack is a tuple `(int Run, bool IsPicture, int Start, bool Active)`; `InlineRun` stores `CanOpen` and `CanClose` as `bool`.
- Why: AGENTS.md section 4b: no `bool` stored or passed in the application layer, and a call passes no `true` or `false`. `PrimitiveRules` sees only public API, so these pass the check.
- Fix: `OpenLinkBracket()` and `OpenPictureBracket()`; a private record `Bracket(int Run, BracketKind Kind, int Start, BracketState State)`; the two flanking answers as one state (`Opens`, `Closes`, `Both`, `Neither`), the one dimension they form.
- Effort: S. Protected: no.
- **Done**, `500d82f`; the two brackets open through one `Open(kind, bracket)` instead of two methods.

**L2 · `InlineReader.cs:265-309` (`Destination`)**
- What: finds the first `)` with `IndexOf` only to test that the text inside is not empty, then scans again with a depth counter for the real end; `start >= this.text.Length` repeats what `At(start) != '('` already answers.
- Why: two scans of one destination can disagree (`[a](()`), and the reader has to work out which one decides.
- Fix: one scan that returns the address and the end; test the address for empty after it.
- Effort: S. Protected: no.
- **Done**, `500d82f`.

**L3 · `InlineReader.cs:350-365` (`Wrap`)**
- What: `opening.Delimiter == Tilde` three times; `style` and `styled` are parallel ternaries over the same choice.
- Fix: choose once: a small private record (`Used`, `Style`, `Build`) from the delimiter and the counts.
- Effort: S. Protected: no.
- **Done**, `500d82f`.

**L4 · `src/ThoughtTree.Client.App/Formatting/InlineRun.cs:3-35`**
- What: one mutable class for three kinds (a finished inline, literal text, a delimiter run), with public setters `Count` and `Start`, and `IsDelimiter()` inferring the kind from `Delimiter != '\0'`.
- Why: sign 14 inside the reader: a literal with a count, a finished run with a delimiter can be represented.
- Fix: only delimiter runs as their own class (the emphasis resolver of D4 owns it); literal and finished runs as `InlineText` directly.
- Effort: M (with D4). Protected: no.
- **Done**, `500d82f`, with D4.

**L5 · `src/ThoughtTree.Client.App/Formatting/BlockReader.cs:29, 115, 123, 127`**
- What: `System.Text.RegularExpressions.Match` spelled out in a signature; a line's indent computed inline twice, as `NoteLine.Indent` computes it (`NoteLine.cs:12`); `"1"` as a literal for "a list that starts at one".
- Fix: a `using`; `MarkdownLines.IndentOf(line)` used by both; a named constant.
- Effort: S. Protected: no.
- **Done**, `500d82f`.

**L6 · `src/ThoughtTree.Client.App/Formatting/MarkerInsertion.cs:30, 51, 56, 71, 81`**
- What: `ToggleHeading(NoteLine line, int number)` and `ToggleQuote(..., int number)` take a number they never read, to fit `LineEdits.Apply`'s delegate; `ToggleList` infers the list kind from `char.IsDigit(marker[0])`; the cursor offsets `2` (table) and `+ 2` (`](`) are bare.
- Fix: a `LineEdits.Apply` overload for edits without a number; pass the list kind (`BlockElement.BulletList` or `NumberedList`) instead of reading it back from the marker; named constants.
- Effort: S. Protected: no.
- **Done**, `3ac8911`; the list kind is a `ListKind`.

**L7 · `MarkerInsertion.cs:44, 48, 83, 93`, `LineEdits.cs:20`**
- What: `EditorChange.Of(text, TextChange.Between(text, changed), selection)` five times.
- Fix: `EditorChange.Replacing(text, changed, selection)`.
- Effort: S. Protected: no.
- **Done**, `3ac8911`.

**L8 · `src/ThoughtTree.Client.App/Formatting/EditorFormats.cs:13`; `NoteFormatting.cs:11`**
- What: `EditorFormats` holds the selection and the second toolbar row as well as the formats; its row is a property `Row` of type `SecondRow`, read as `Formatting.Formats.Row`.
- Fix: a name for what it holds (the note toolbar's state while writing) and the property named `SecondRow`.
- Effort: S. Protected: no.
- **Done**, `3ac8911`: `NoteToolbarState`, property `SecondRow`.

**L9 · `src/ThoughtTree.Client.App/Focus/FocusTrail.cs:97-122`**
- What: `Save()` and `Store()`: `Store` writes the events and keeps the draft, `Save` stores and then tidies the draft.
- Why: two synonyms for two behaviours; the caller has to open both to pick.
- Fix: `Store()` to `SaveKeepingTheDraft()` (or `Save()` and `SaveAndTidy()`).
- Effort: S. Protected: no.
- **Done**, `4fb0751`: `SaveKeepingTheDraft`.

**L10 · `src/ThoughtTree.Client.App/Outline/LineState.cs:77-82`, `EditedLine.cs` (`ExistingLine.Stored`)**
- What: `LeavePage` reads `CreatedItem` before `Stored` so that `WithCreated` can count it, then sets `Edited`; the order is the point and nothing says so. `ExistingLine.Stored` discards `Save`'s result with `_ =`.
- Fix: `Stored` returns the stored line and the item it created (`StoredLine(EditedLine Line, ItemId? Created)`), so `LeavePage` reads one result.
- Effort: S. Protected: no.
- **Done**, `4fb0751`.

**L11 · `src/ThoughtTree.Client.App/Focus/KeyboardReturn.cs`**
- What: in `Focus/`, used by `LineState` and `ScreenState` in `Outline/` and by the capture sheet's return.
- Fix: move it beside `ScreenState` (`Outline/`), where the page-level commands live.
- Effort: S. Protected: no.
- **Done**, `4fb0751`.

**L12 · `src/ThoughtTree.Client/Adapters/VisibilityReport.cs:21`; `wwwroot/js/page-visibility.js:30-40`**
- What: `Returned(bool keyboardCameBack)`; the script's `keyboardCameBack()` answers `true` when no field was typed in at all.
- Why: the name says the keyboard came back; the value means "usable".
- Fix: the script sends `"Usable"` or `"Closed"` and `KeyboardReturn` is read with `JsonStringEnumConverter`, as `DragReport` is; or the name `keyboardUsable`.
- Effort: S. Protected: no.
- **Done**, `a2542a2`: renamed to `keyboardUsable`.

**L13 · `src/ThoughtTree.Client/Outline/KeyboardFocus.cs:43`; `IPageVisibility.cs:7`; `VisibilityReport.cs:8`**
- What: `LeaveOntoAsync(onto, params ElementReference[] left)`, `WatchAsync(Func<Task> left, ...)`, `left` for "departed".
- Why: in a direction-neutral UI (ADR-033) `left` first reads as a side.
- Fix: `from` (the fields the focus may have left) and `hidden` (the page went to the background).
- Effort: S. Protected: no.
- **Done**, `fd2373b`.

**L14 · `src/ThoughtTree.Client/Outline/OutlinePage.razor.cs:83, 133`**
- What: `RunAndRender` runs the action and does not render (the `EventCallback` renders); #80 adds `ActAndRender` next to it, which does render.
- Fix: `RunAndRender` to `Run`; `ActAndRender` keeps its name.
- Effort: S. Protected: no.
- **Done**, `fd2373b`.

**L15 · `src/ThoughtTree.Client/Adapters/NoteEditor.cs:29-33, 43-46, 75-78`**
- What: five mutable fields (sign 2); `host` and `item` are set together and cleared together.
- Fix: one `NoteEditorPlace? mountedIn` (the record already holds both); `module` goes with L16.
- Effort: S. Protected: no.
- **Done**, `fd2373b`.

**L16 · `NoteEditor.cs:83-94`, `PageVisibilityEvents.cs:42-53`, `DragGestures.cs:38-47`, `BrowserPage.cs`**
- What: four adapters each hold `Import`, `ModulePath`, a lazily imported module and the same guard that logs a `JSException`.
- Fix: one `JavaScriptModule` in `ThoughtTree.Client.Adapters` (path, runtime, logger; `CallAsync`), held by each adapter.
- Effort: S. Protected: no.
- **Done**, `fd2373b`: `JavaScriptModule`.

**L17 · `src/ThoughtTree.Client/Focus/FocusPage.razor.cs:15, 72-78`**
- What: `noteInput` is now the editor's host (`.note-editor`), not an input; the private properties `WritesTheNote` to `PasteQuestionText` follow `DisposeAsync` instead of the other private properties.
- Fix: `noteEditor`; group the properties.
- Effort: S. Protected: no.
- **Done**, `fd2373b`.

**L18 · `src/ThoughtTree.Client/Focus/HeadingElement.cs:21-23`; `Formatting/HeadingLevel.cs`**
- What: `Math.Clamp(level, 1, 6)` because `HeadingLevel` takes any `int` and `None` (0) stands on every block that is no heading; `"h"`, `"dir"`, `"auto"` as literals.
- Fix: `HeadingLevel` guards 1 to 6 where it is built (only `BlockReader` builds it, from one to six `#`); the clamp goes; constants. With card A (b or c), `None` goes too.
- Effort: S. Protected: no.
- **Done**, `cc7bbd8`.

**L19 · `src/ThoughtTree.Client/Focus/FormattedLink.razor:1-9`**
- What: the `<a>` and its content twice, to vary `target` and `rel`.
- Fix: `Target` and `Rel` properties that answer `null` for the same tab (Blazor leaves out a `null` attribute); one `<a>`.
- Effort: S. Protected: no.
- **Done**, `cc7bbd8`: `LinkPiece`.

**L20 · `src/ThoughtTree.Client/Outline/OutlineTexts.cs:73-129`**
- What: the note toolbar's 18 texts and `KeyOf(FormattingCommand)` sit in the outline's texts class (sign 3, 53 public members); the text key `BulletedList` names `FormattingCommand.BulletList`.
- Fix: a texts class of the note editor in `Focus/` (beside `NoteEditorTexts`), with `KeyOf`; one name for the bulleted list.
- Effort: S to M (two resource files move). Protected: no.
- **Done**, `bc7f592`: `NoteToolbarTexts`; `NoteToolbar` stays in `OutlineTexts`, which `FocusPage` also reads.

**L21 · `src/ThoughtTree.Client/wwwroot/js/drag-gestures.js:91, 135, 177-189`**
- What: `over.third` holds a report name (`third === reports.middle`); `offsetY` is first set in `lift`, not in the constructor with the other fields; `'Escape'` is a bare literal.
- Fix: thirds as their own constants mapped to reports where reported; `offsetY` in the constructor; `escapeKey`.
- Effort: S. Protected: no.
- **Done**, `c681cb1`.

## Specifications and spec helpers (`tests/specify`), all protected

**S1 · `Client.App.Specs/Outline/LeavingThePageSpecs.cs:85, 100, 115`, `Focus/LeavingThePageSpecs.cs:89`, `Capture/LeavingThePageSpecs.cs:32`**
- What: scenarios whose When step cancels the typing (`D_94_…` in both `LeavingThePageSpecs`), taps Done (`D_100_…`) or returns to the page (`D_54_Returning_…` in Capture) sit in classes named after leaving the page.
- Why: AGENTS.md section 4a puts a command spec in the class named after its When step. Known kind (see "Overlap").
- Fix: `CancellingSpecs` (exists in Outline; one in Focus), `ReturningToThePageSpecs` (exists in Outline and Focus; one in Capture), and the class of Done.
- Effort: S. Protected: yes.
- **Done**, `a446212`; Done goes to a new `TappingDoneSpecs`.

**S2 · `Client.App.Specs/Outline/LeavingThePageSpecs.cs:31, 49, 67`, `CollapsingSpecs.cs:117`, `ExpandingSpecs.cs:66`**
- What: When steps chain two commands: "the page goes to the background" and "And the user cancels the typing"; "chooses Collapse all and goes back to the outline".
- Why: one behaviour per scenario (section 4a); known kind.
- Fix: the first command into the Given ("… and the page left once", as `D_94_Cancelling_after_the_page_left_…` already does).
- Effort: S. Protected: yes.
- **Done**, `a446212`.

**S3 · `Client.App.Specs/Focus/ReadingTheNoteSpecs.cs:167`, `Client.Specs/Focus/FormattingTheNoteScreenSpecs.cs:232, 302`, `FocusColumnScreenSpecs.cs:37`**
- What: test names carry a design note's decision number (`Decision_2_…`, `D_152_Decision_8_…`, `Decision_8_…`, `D_202_Decision_8_…`).
- Why: every note numbers its decisions from 1, so `Decision_8` names nothing outside `2026-12-14-markdown.md`, and `TestPlacementRules` checks only `D-n`. Decision 8 is recorded in D-152's row.
- Fix: the `D-n` whose row records the decision (`D_152` for decision 8; for decision 2 the row it settles, or the owner's answer as section 4a says). R2 asks whether the rule should change.
- Effort: S. Protected: yes.
- **Done**, `a390410`.

**S4 · `Client.Specs/Focus/ReadingTheNoteScreenSpecs.cs:149, 175, 226`, `FormattingTheNoteScreenSpecs.cs:256, 281, 302`**
- What: in the reading class, a scenario of the editor's styles under the content security policy (no `[Trait("ADR", "ADR-045")]` anywhere in Client.Specs), one of markers while writing, one of Tab into the note; in the formatting class, three of where the capture button and the toolbar sit, while `FocusColumnScreenSpecs` holds the column layout.
- Why: section 4a (class after the behaviour); `dotnet test --filter "ADR=ADR-045"` misses the policy spec.
- Fix: the policy scenario in its own class with the ADR-045 trait; markers and Tab into `WritingTheNoteScreenSpecs`; the three layout scenarios into `FocusColumnScreenSpecs`.
- Effort: S. Protected: yes.
- **Done**, `b6ffe37`: the policy scenario in `NoteEditorStylesScreenSpecs`.

**S5 · `Client.Specs/Support/PhoneFocus.cs` (339 lines)**
- What: the Focus driver also drives the note toolbar, the written and read note, the column layout (five nested records) and the policy check (`RecordPolicyViolationsAsync`, `ShouldHaveOnlyTheStaticStylesAsync`); 34 public members.
- Why: card A of `2026-12-13-dragging-normal-mode.md` (owner, 2026-12-13) set one driver per screen part, each under 400 lines; this one is at 85 % after one feature.
- Fix: a `PhoneNote` driver (toolbar, written and read note, structures) and the policy check on `PageCore` or its own driver; `PhoneFocus` keeps opening and leaving Focus.
- Effort: M. Protected: yes.
- **Done**, `b6ffe37`: `PhoneNote` and `PhoneStyles`.

**S6 · `Client.App.Specs/Support/NoteMarkup.cs:160, 165, 171`**
- What: the test renderer's switches end in `_ => throw`, and the link reads `Target!`.
- Why: a new `InlineElement` fails the build in `src` but only at run time here.
- Fix: drop the `_` arms (exhaustive switch expressions, as in `src`); `Target!` goes with card A (b or c).
- Effort: S. Protected: yes.
- **Done**, `cc7bbd8`; the link's tab is read with `is`, since CS8524 is on in tests, so an exhaustive switch over an enum needs `_` there.

**S7 · `Client.App.Specs/Support/DeviceFormatting.cs:39-53`**
- What: `Marked` computes the selection's start and end with `Math.Min` and `Math.Max`, as `TextRange.From` and `To` do; `LeaveNoteWriting` follows the private `Marked`.
- Fix: keep the helper (`From` and `To` are internal and Client.App grants no `InternalsVisibleTo`), name it after what it renders (`WithSelectionMarks`) and put the public members first.
- Effort: S. Protected: yes.
- **Done**, `3bc318b`.

## Decision cards

**Card A · `InlineText` and `NoteBlock`: a kind with a bag of fields, or closed records (D5)**
- (a) Keep as built: an enum `Element`, every field on every value, private factories. Consequence: the components and the test renderer stay plain switches over the enum, checked for completeness by the build; `Target!`, the address in `Text` and `HeadingLevel.None` stay, and a reader of a field must know which kinds fill it. Risk: a new kind (a link to a thought with its title, a sound note) adds a field every kind carries.
- (b) Closed records with abstract members, as AGENTS.md section 4b asks for states with data, and one renderer interface per tree (`TResult Accept<TResult>(IInlineVisitor<TResult>)`). Consequence: no nullable fields, no reused `Text`; the Razor components render through a visitor written in C# (`RenderFragment` per case), so part of the markup moves out of `.razor` files, against the spirit of `ComponentRules`; `NoteMarkup` becomes a second visitor. Risk: more types (about 15) for a reader that is mostly data.
- (c) Closed records, and `StateSwitchRules` allows a `switch` over their cases in `src/ThoughtTree.Client/**` components only. Consequence: fields as in (b), markup stays in `.razor`. Risk: C# does not check a type-pattern switch for completeness, so a new case renders nothing until a spec notices; an analyzer or a rule that lists every case per switch would be needed.
- **Decided by the owner, 2026-12-15: (d), not listed above.** `InlineText` and `NoteBlock` become closed records in Client.App (an abstract record with a `private protected` constructor, one sealed record per kind), so no kind has a field it does not use: no nullable link target, no picture address in `Text`, no `HeadingLevel.None`. In Client each kind gets its own small `.razor` component holding only its markup, with its typed record as a parameter; one visitor in C# only picks the component per kind and writes no HTML, and Blazor's `DynamicComponent` renders it. A new kind fails the build through an abstract `Accept` over a visitor interface. Parameter names are given with `nameof`, and a UI spec renders every kind once, so a wrong parameter name fails.

## Overlap with earlier reviews

| This review | Earlier | Proposed check |
| --- | --- | --- |
| S1 (scenario in a class not named after its When step) | `2026-12-05-slice-1-outline.md`, S2; `2026-12-07-focus-with-note.md`, S1; `2026-12-09-tutorial-tree-font-and-note-line.md`, S1 | `TestPlacementRules`: in Client.App.Specs and Client.Specs, a class named `<Gerund>…Specs` fails on a scenario whose name (after its `D_n_` prefixes) lacks that gerund's stem; here it flags every S1 case and none of the correct ones |
| S2 (chained When) | `2026-12-09-tutorial-tree-font-and-note-line.md`, 53-S2 | `SpecHelperRules`: in the Domain and App spec projects, fail on an "And the user …" step that follows a When step |
| L16 (one interop guard repeated) | `2026-12-07-focus-with-note.md`, U7 (within one adapter) | `CloneRules`: count statements inside `try` and `catch` blocks, so the eight-line guard reaches the three-statement threshold |
| L9 (two verbs for two kinds of saving) | `2026-12-13-screen-state-sheet-history-and-archive.md`, D2 | none: no check judges synonyms; the reviewer brief keeps it |
| `OutlineScreen` signs 3 and 7 | `2026-12-12-design-baseline.md`, D1; `2026-12-13-screen-state-sheet-history-and-archive.md`, D1 | none: signs warn by design (ADR-097); #80 added two pass-through members, as its note measured |
| S5 (one spec driver grows per feature) | `2026-12-13-dragging-normal-mode.md`, D1 and card A; `2026-12-12-design-baseline.md`, D7 | the queued "Size of partial types": let `SizeRules` cover `Support/` of the spec projects, so `PhoneFocus` warns at 80 % |
| D9 (a design note not updated when the build differed) | `2026-12-13-dragging-normal-mode.md`, D2; `2026-12-13-screen-state-sheet-history-and-archive.md`, D1 | none: no check reads a note against the code |
| D7 (literal sizes past a verify exemption) | new kind | an architecture rule over `eng/note-editor/src/*.js` that fails on a literal length or font family in a theme object; D7's fix makes it unnecessary |
| S3 (a design-note decision in a test name) | new kind | `NameRules`: fail on `Decision_\d` in a test name |

## Rules (AGENTS.md against this work)

What helped: `StateSwitchRules` and the exhaustive switches: no `FormattingCommand`, `SecondRow` or `KeyboardReturn` case is missed anywhere, and D1 is visible only because every switch lists all cases. `ComponentRules`: the new components hold no logic in markup. The design reviewer: three rounds on #80 produced the closed `EditorFormats`, the positions as types and the `Store`/`Save` split before the specs. The page clock (#76) made the drag specs deterministic without new rules.

**Card R1 · the design note's length (ADR-097, `docs/design/README.md` "at most 30 lines")**
- The Markdown note has 78 lines; single lines run to about 2,800 characters, and three later sections were appended. The limit is kept by line breaks, not by length.
- (a) Count words, not lines (for example 600 for the template part), checked by an architecture rule. Consequence: notes of multi-step features need one note per step. Risk: a rule over prose may push writers to cut reasons.
- (b) Drop the length limit and keep the template. Consequence: no check; reviewers read longer notes. Risk: notes grow into specs.
- (c) One note per pull request, older notes frozen and linked. Consequence: each step measured on its own `main`. Risk: decisions spread over several files.
- ADR-097 is the owner's to change.
- **Decided by the owner, 2026-12-15: (c).** One design note per pull request; a merged note is frozen and the next one names it; each note is measured on its own `main`; the 30-line limit stays. Recorded as ADR-100 (amends ADR-097).

**Card R2 · owner decisions recorded twice (design notes and `docs/ux-concept.md`)**
- #80's notes number owner decisions 1 to 13; parts of them are copied into the rows of D-54, D-79, D-94 and D-152, and specs name `Decision_n` (S3). AGENTS.md section 4b says to write a decision's history once.
- (a) A UI decision goes into its D-row (amended or new) when the owner makes it, and the note only names the D-n. Consequence: specs name D-n; one place to read. Risk: rows grow longer (D-152 already holds six owner amendments).
- (b) The note keeps numbered decisions; specs may name `Decision_<note>_<n>`, and `TestPlacementRules` checks it. Consequence: no copying. Risk: two kinds of UI decision ids.
- (c) As built. Risk: the two records drift.
- **Decided by the owner, 2026-12-15: (a), eased by rewriting the row.** A UI decision goes into its D-row when it is made, and the design note only names the D-n. The row states only the rule as it stands, rewritten on each change, with the latest owner date; the history stays in the note and git. Specs name D-n, not `Decision_n`. Rule in AGENTS.md section 4 and `docs/design/README.md`; carried out for #80's decisions 1 to 13.

**Card R3 · the inner loop "seconds, ... including UI specs in headless Chromium" (AGENTS.md section 4, "Before every commit")**
- The same file's table gives 4 to 7 minutes for the UI specs (section 6). A worker on #80 cannot meet both.
- (a) The inner loop runs the UI spec classes of the area (`--filter "FullyQualifiedName~Focus"`), the full UI run before each push. Consequence: the words match the time. Risk: a UI break in another area shows only at the push.
- (b) Keep the words, drop "seconds". Consequence: a slower commit loop, as practised.
- **Decided by the owner, 2026-12-15: (a).** The inner loop before each commit runs the UI spec classes of the area being changed; all UI specs run before each push (AGENTS.md sections 4 and 6, `docs/architecture.md` section 8).

**Card R4 · provenance in AGENTS.md rules**
- About 40 rules end in a source mark such as "(review 2026-12-07, Focus with its note, S4)" or "(owner, 2026-12-06)"; section 4b asks for a decision's history to be written once. The marks lengthen the file the agents read first (214 lines) and do not change what a rule asks.
- (a) Drop the marks; `git log -S` and the reviews hold the source. Consequence: shorter rules. Risk: the reason behind an odd rule is one search away.
- (b) Keep one mark per rule as an id only ("[R-12]"), with a table of sources in `docs/`. Consequence: rules read cleanly and stay traceable. Risk: one more table to keep current.
- (c) As built.
- **Decided by the owner, 2026-12-15: (a).** The source marks are dropped from the rules of AGENTS.md; the rule texts and the ADR ids in brackets stay. No check or doc pointed to a mark.
