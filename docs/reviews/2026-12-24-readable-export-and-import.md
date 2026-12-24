# Clean-code review of #91 and #92 (readable export and import), 2026-12-24

TL;DR: an independent review of the production code of #91 (export a thought with its branch, `2da3f63`) and #92 (import a file into a thought, `54903e5`), with the specs and tests that changed with it. The formats are well guarded: round-trip properties, arbitrary bytes and cut files hold, nothing recurses, the import is one action on an immutable copy, and the Domain grew only by one event and its export point. The weight is in Client.App: `OutlineScreen` took on the arrival of a file and is again over 80 % of its size limit (D1, a known kind), and several import states can say something that is not so (D2 to D4). Four behaviours were found wrong by running or reading the code: choosing another encoding forgets "Keep as one note" (L1), the "too large" text can say 0 MB (D4), reading ThoughtTree's own Markdown costs depth squared per line (D6), and the progress band speaks every step to a screen reader (L2). The two owner questions: the tutorial can come in through the heading reader that exists, with exactly the same tree and less code (card A); no server code uses the readable formats, and no rule is broken by where they are (card B). 37 findings: 9 design, 21 line, 7 in specs and tests (all 7 protected). Two decision cards (A, B; decided by the owner, 2026-12-24), four rules cards (R1 to R4), all decided by the owner on 2026-12-24. Carried out; what differs is in "Outcome".

## How the review ran

- One reviewer session that did not build the code read AGENTS.md, `docs/adr/README.md`, `docs/design/README.md`, the design notes `docs/design/2026-12-22-readable-export.md` and `docs/design/2026-12-22-readable-import.md`, the rows D-155, D-197 and D-204 of `docs/ux-concept.md`, whole ADR-007, 015, 019, 027, 030, 032, 054, 072, 078, 080, 095, 101 and 102, and the rules of ADR-013, 016, 029, 031, 033, 034, 035, 039, 041, 042, 045, 052, 053, 063, 064, 067, 071, 074, 079, 082, 084, 087, 089, 090, 091 and 097 to 100. The other `Accepted` ADRs whose `applies_to` matches were not read.
- Scope: the `src/**` changes of both pull requests, the specs and tests that changed with them, and the types that code touches, read on `main` (`54903e5`). Specs of `Client.Specs` were read by title and step, their helpers whole. Docs, sketches and scripts were context.
- Step 1, design: signs 1 to 3 and 7 with `python3 -I eng/measure/measure_types.py --at origin/main` (shallow clone, so sign 7 counts the fetched history only), the others by reading. Step 2, lines. Step 3, AGENTS.md against this work.
- Findings were formed first; the earlier files in `docs/reviews/` were searched for repeats afterwards (section "Overlap").
- No file of the repository but this one was changed. Throwaway console programs outside the repository ran the public code of `main`, and a throwaway worktree held a prototype for card A; a finding that rests on them says "run". Of the repository's own tests only `ThoughtTree.Architecture.Rules` ran: 517 passed; the 6 cases of `BannedApiRules` that start `dotnet` in the repository failed, because the container has SDK 11.0.100 and `global.json` asks for 11.0.101.
- "Protected" means the fix edits `tests/specify/**`, the reference model, `tests/data/**` or `docs/**` (ADR-035; spec changes on `main` are listed in the pull request, ADR-099). Effort: S under an hour, M a few hours, L a day or more; "item" is too large for the review's pull request.
- Already decided, no finding: the menu entry quoted in ADR-080 becomes "Import…" (owner, 2026-12-24).

### Measurement (`origin/main` at `54903e5`)

| Type | Lines / limit | Fields not readonly | Public members | Latest in a row | Signs |
| --- | --- | --- | --- | --- | --- |
| `OutlineScreen` | 346 / 400 | 0 | 75 | 2 | 1, 3 |
| `ScreenState` | 146 / 400 | 0 | 62 | 2 | 3 (one virtual member per command) |
| `Browsing` | 86 / 400 | 0 | 28 | 2 | 3 (one member per command) |
| `MarkdownItemReader` | 107 / 400 | 5 | 3 | 2 | 2 (D6) |
| `ImportTexts` | 168 / 400 | 0 | 83 | 1 | 3 (a list of constants) |
| `DeepList` | 176 / 400 | 3 | 1 | 1 | none |
| `OpmlReader` | 169 / 400 | 2 | 2 | 1 | none |
| `ImportSheetWords` | 162 / 400 | 0 | 8 | 1 | none |
| `FileImport` | 134 / 400 | 0 | 4 | 1 | none |
| `OutlinePage` (code-behind) | 203 / 400 | 2 | 1 | 2 | none by count (L13) |
| `Device` (`DeviceImport`) | 155 / 400 | 1 | 31 | 1 | 3 |
| `Phone` | 394 / 400 | 1 | 68 | 0 | 1, 3 (unchanged) |

No other type in scope shows sign 1, 2, 3 or 7. By reading: sign 6 in `OutlineScreen` (D1); sign 8 none; sign 10 as the notes say, much of it one more function argument (R3); sign 14 in `ImportRun`, `ImportSheet` and `Refusal` (D2 to D4).

Drift from the design notes: `OutlineScreen` was planned at 292 lines, and the note records the difference itself (D1); "no pattern may take quadratic time" holds for the patterns, not for the item reader (D6); "the one place of these numbers" holds for code, not for texts (L20). The rest was built as the notes say.

## Owner question 1: the tutorial from Markdown, without its own parser

Answer: yes. The reader that turns pasted headings into thoughts (`HeadingSections` in Contracts, `PastedHeadings` and `PlacesByDepth` in Client.App) reads the tutorial as it is, and the change removes code. Evidence, all run:

| Check | English | German |
| --- | --- | --- |
| Items, items with a note, levels used | 72, 2, 6 | 72, 2, 6 |
| Lines of the resource text, indented (as on `main`) and as headings | 79, 79 | 79, 79 |
| Lines as ThoughtTree's own document | 157 | 157 |
| Same titles, notes and depths, read as headings | yes | yes |
| Same titles, notes and depths, read as ThoughtTree's own document | yes | yes |
| Prototype in `OutlineScreen`: same outline, ids and notes as `main` | yes | yes |

- **Code:** in the prototype `TutorialTree` and `TutorialItem` go, `TreeStart` carries the text, and `TreeInMemory.CreateAll` walks the headings through `PlacesByDepth`, so `CreateUnder` and its recursion go. Five C# files of `src/` change, 15 lines added and 71 removed. It compiles. One text per language stays in the resource files (ADR-032).
- **Six levels:** the tutorial uses all six heading levels, so nothing needs a nested list. A seventh `#` is no heading: such a line silently becomes text in the note above it (run). Only ThoughtTree's own document form reads deeper levels as thoughts (ADR-072, ADR-101).
- **`#` in a title:** a title that starts with `##` needs no escape; `### ## makes a heading` gives "## makes a heading" (run). Only a title whose last word is `#` signs loses them; a closing `##` after it keeps them: `### Title ## ##` gives "Title ##" (run). The approved line "Type ## in a title, …" (D-197) reads as it is.
- **What is lost:** the parser fails on a line out of place; the heading reader takes any text. The spec that fixes the whole tree in every language takes over that check. The scenario `A_note_line_away_from_the_level_of_its_item_fails_the_tutorial` has no equivalent and would be deleted.
- **The tests lean on the parser too:** `Device.FirstStart` (14 calls in 6 spec classes), `Phone.OpenWithTreeAsync` (9 calls in 2 classes, through `LoadedState` of the spec host) and `Texts` in Client.Specs use the indented form as their way to write a tree. They change to headings, or that small parser moves to `tests/support` as a test text format.
- **Lesson keys (ADR-095, Proposed):** none of the forms holds a key for a lesson; that stays open whichever way card A goes.
- **Size:** S in `src/`, M with the specs. As two commits (the spec that fixes the tree, then the change) it fits the review's pull request if card A picks (a); (b) is larger.

The owner decided on 2026-12-12 (card F of `docs/reviews/2026-12-12-feature-list.md`) that the tutorial comes through the readable import before new lessons; card A asks only in which form and when.

## Owner question 2: do the readers belong in Contracts?

Answer: they stand where `docs/architecture.md` section 5 and ADR-027 put them, so no rule is broken; but no server code uses them, and ADR-015 and ADR-030 leave the server nothing it could use them on. Evidence:

- **Users:** in `src/`, 21 files of Client.App and 3 of Client name `ThoughtTree.Contracts`. `ThoughtTree.Server` and `ThoughtTree.Server.Core` have the project reference and no line of code that uses it.
- **Contracts holds nothing else yet:** its 22 source files are `Export/` (16) and `Formatting/` (6). After a move it is an empty project until the envelope, the pairing code or the sync file of ADR-007 arrives.
- **No half move:** `Export/` is built on `Formatting/` (`MarkdownLines`, `MarkdownFence`, `HeadingLines`, `HeadingSections`), and Contracts may not reference Client.App. The note editor uses the same helpers; #91 moved `MarkdownLines` out of Client.App so that files and notes keep one grammar. Writers and readers share the marks of a format, so they stay together as well.
- **What the border costs:** Contracts knows no Domain or App type, so the same three values (depth, title, note) are written out as `ReadableItem`, `NewItem`, `PlacedItem` and, with a level, `HeadingSection`, and are converted in `BranchExport`, `ImportSheets`, `ImportSource.AsStored` and `PreparedBranch`. `LeftOutDetail` has its twin in `LeftOutKind`.
- **What a move costs:** the 22 files, 8 C# files of `Contracts.Specs`, 4 of `Contracts.Properties` and `LongLineBudgets` change place or namespace. `PrimitiveRules` checks Client.App and not Contracts, so the public `string` and `int` members get own types, a line in `eng/approved-primitives.txt`, or become internal with access for the test projects.
- **What stays shared:** nothing of this code. The encrypted sync file (ADR-007), the envelope, the pairing code and the API data stay in Contracts.

The owner decides in card B, because `docs/architecture.md` section 5, ADR-027 ("envelope, export format, API data") and the table in AGENTS.md section 5 name the readable formats as part of Contracts.

## Refactoring order (value against risk)

1. L1, D4, L2: the three behaviours a user can meet (S each, with a spec first).
2. D6: the item reader's cost, with a growth check beside `LongLineBudgets` (S to M).
3. L3 to L21: small `src` fixes, no protected path (S each).
4. D3, then D2: the sheet and the run without states that contradict each other (S to M).
5. D1: the arrival of a file out of `OutlineScreen` (M), before the next feature adds to it.
6. D8, D5: one comparison for a node, one name for "not there yet" (M each).
7. S1 to S7 (protected; S, S2 M).
8. Card A and card B as decided. If card B moves the code, do it before D5 and D7, as its own commit.

## Design findings

**D1 · `OutlineScreen` · the arrival of a file is one more concern in the screen**
- What: `RequestImport`, `OpenFile`, `Arrive(request, file)`, `ConfirmImport`, `CancelImport`, `WithTheWaitingFile`, `Show(ImportSheet)`, `ImportSheet`, `Import`, `Steps`, `ChangedByItself` and `DrawAgain` serve only the import; `FileImport` uses only them, rows, menus, capture and the toolbars use none of them (sign 6). The type is at 346 of 400 lines (sign 1). `ImportSteps` was made to stop this and holds the other half, so one import reads across `FileImport`, `ImportSteps`, `ScreenContext` and `OutlineScreen`.
- Why: the next feature with a sheet or a file reaches the size limit; the rule "one request at a time" can be read nowhere in one piece.
- Fix: let `ScreenContext` hold the current `ScreenState`; then request, arrival, confirmation and cancelling move into `ImportSteps`, and `ConfirmExport` and `FinishExport` can follow the same way. `OutlineScreen` keeps what the page binds to.
- Effort: M. Protected: no.

**D2 · `ImportRun` · one mutable class for four phases, and a phase that is not so**
- What: `File`, `Done` and `Total` exist in every phase, though `Choosing` has no file and only `Adding` counts. `FileImport.ReadAgainAsync` starts a run in `ImportPhase.Choosing` and never leaves it while the file is read again: run on a long file, the phase stays `Choosing` and the band stays away. That the band stays hidden under the open sheet may be wanted; that it follows from a wrong phase cannot be seen. The private enums `Going { On, Cancelled }` and `Taking { AMoment, Longer }` stand for two flags (card R2).
- Why: sign 14; a reader of `ShowsItself` cannot know that `Choosing` also means "reading again".
- Fix: a phase `ReadingAgain` with its own arm in `ShowsItself` and `AddsItems`; the count as one value that only adding sets (`Progress(Done, Total)`).
- Effort: S. Protected: no.

**D3 · `ImportSheet` (`ReadySheet`, `QuestionSheet`), `HeadingQuestion` · the chosen plan is kept twice**
- What: `QuestionSheet` holds `Offer.Plan` and `Question.Chosen`, which picks a plan as well; `Choose` has to set both, and `ChosenPlan` reads one while the sheet shows the other. `UnfoldEncodings`, `ReadAgain` and `MayImport` are the same three lines in both records.
- Why: a sheet that shows one plan and imports the other can be built (sign 14).
- Fix: one base case for a sheet with an offer, holding the three shared members; the question gives the plan, and the offer is made from it (`OfferOf(plan)`) instead of stored beside it.
- Effort: S to M. Protected: no.

**D4 · `Refusal`, `ImportSheetWords.cs:165-166`, `ReadableDocument.cs:9-12` · a size that only one reason has, and bounds the UI reads past the rule**
- What: `Refusal(RefusalReason, ByteCount)` carries a size for all seven reasons, 0 for six of them. A file over the bound that reaches the reader is refused by `BeyondDevice(DocumentBound.Bytes)` with that 0 (run), so the text would say 0 MB; only the size check in `ChosenFileReport` keeps the app from getting there. `ImportSheetWords` takes the bounds from `ThoughtTree.Contracts.Export.DocumentBounds`, though ADR-053 lets the UI reference the application layer only. `Ui_uses_neither_adapters_nor_contracts` does not see it: the bounds are constants, the compiler writes their values into the caller, and the rule reads assemblies.
- Why: sign 14, and a rule the code passes only by accident.
- Fix: a closed record `Refusal` with `TooLarge(size, most)` and `TooManyItems(most)` carrying their numbers, made in Client.App; `ImportSheetWords` then needs no `using` of Contracts. Let the rule also read `using ThoughtTree.Contracts` in Client files outside `Adapters/`.
- Effort: S to M. Protected: no.

**D5 · `ReadableDocument`, `DocumentVersion`, `MarkdownDocument`, `OpmlDocument`, `OpmlReader`, `FileReading.InSlicesAsync` · `null` means "not there yet"**
- What: reading is an `IEnumerable<ReadDocument?>` that yields `null` for each step and one answer at the end. Nothing in a signature says so; ten members named `Reading…` pass it on, `OpmlReader` has two of the same name, and `ReadableDocument.Result` and two test helpers each unwrap it with `OfType<ReadDocument>().Single()`.
- Why: the eye stops at every `yield return null`, and a reader that ended without an answer would be taken as a cancelled one (`InSlicesAsync` returns `null` for both).
- Fix: a small type `DocumentReading` with `GoOn()` (one step, answers whether there is more) and `Result`; the readers implement the step, and one method reads to the end.
- Effort: M. Protected: the two helpers yes.

**D6 · `MarkdownItemReader.ListedDepthOf` (`MarkdownItemReader.cs:63-75`) · each line of a deep thought costs its depth squared**
- What: for every line that is no heading, the loop goes from the deepest open list up to level 7 and builds the indent of each level as a new string. Run on desktop .NET (own Markdown file, 2,000 note lines in the deepest thought):

| Depth of the branch | Time | Allocated |
| --- | --- | --- |
| 100 | 51 ms | 128 MB |
| 200 | 241 ms | 522 MB |
| 400 | 591 ms | 2,201 MB |
| 800 | 1,509 ms | 9,794 MB |

- Why: a file is untrusted input (ADR-052), and short lines keep such a file far below the 20 MB bound while the time grows with the square of its depth. Reading runs in steps, so the page lives and Cancel works, but the file never gets in. `LongLineBudgets` checks patterns only. The class also has five changing fields (sign 2).
- Fix: count the leading spaces once; the level follows from them, and one comparison with `deepestList` answers. Add a growth check over depth beside `LongLineBudgets`.
- Effort: S to M. Protected: no.

**D7 · `ReadDocument`, `ChosenFile`, `FileEncoding`, `ImportSheet`, `ItemMenuEntry`, `ScreenMessage` · two ways to ask a closed record**
- What: `ReadDocument` takes a visitor (`Accept`), as `NoteBlock` does; the other five take one function per case. A signature with four functions stands five times in `ChosenFile.cs`; #92 changed the five-function `TextOf` in every message record for one new message. Callers read `Match(() => null, _ => null, guess => guess)`. `ReadDocument` adds a third way, `NeedsDecoding()` and `NamedEncoding`, for one case.
- Why: a new case edits every existing one (sign 10), and unnamed functions in a row can be swapped where their types agree (`ItemMenuEntry.Match`).
- Fix: as card R3 decides.
- Effort: M. Protected: three specs call `TextOf`.

**D8 · `OutlineNode`, `OutlineNodes.StoredNode`, `ShownNodes` · equality written by hand, member by member**
- What: the constructor takes ten values, and `ReadsTheSameAs` compares nine of them in a list. A value added to the node and forgotten there leaves an old row on the screen, since `OutlineLine.ShouldRender` trusts the reference; no check would fail. `OutlineNode` is a record, but its generated equality also covers the lazily filled `FormattedTitle` and `FormattedNote` and the list reference of `Children`, so it is not usable for this and invites the mistake. `StoredNode` passes seven values on (sign 13).
- Why: #92 made drawing depend on this comparison.
- Fix: put the nine values into one inner record whose generated equality is the comparison; `OutlineNode` becomes that value plus children, and a class instead of a record.
- Effort: M. Protected: no.

**D9 · `ImportSheets`, `ImportSheets.SheetMaker` · a class whose nested class does all the work**
- What: `ImportSheets` has one method that builds a `SheetMaker`; the nested class reaches back through `this.sheets.steps`, `this.sheets.planner` and `this.sheets.texts`. `ImportSheets` differs from `ImportSheet` by one letter.
- Fix: one class `SheetMaker`, made per file with the three collaborators and the place.
- Effort: S. Protected: no.

## Line findings

**L1 · `src/ThoughtTree.Client.App/Import/FileImport.cs:51-64`, `ImportSheets.cs:84`**
- What: the user answers "Keep as one note", then picks another encoding: the sheet comes back with "Turn headings into thoughts" chosen (run). `SheetMaker.Asking` always starts with `TurnIntoItems`.
- Why: the import then does what the user had declined, unless they look again.
- Fix: pass the choice of the sheet that is read again; a spec in `ReadingOtherEncodingsSpecs`.
- Effort: S. Protected: only the new spec.

**L2 · `src/ThoughtTree.Client/Import/ImportProgressBand.razor:3-5`**
- What: the band is one `role="status"` that holds the count, which changes after each slice of 50 ms, and the Cancel button. Read, not tried with a screen reader: each change is an announcement.
- Why: ADR-033 asks to announce a change, not to speak over the user's work.
- Fix: announce once that the file is being read or added; the count and the button stand outside the live region.
- Effort: S. Protected: no.

**L3 · `src/ThoughtTree.Contracts/Export/MarkdownDocument.cs:46-82`**
- What: `ReadingItems` and `ReadingText` are the same loop with the same bound check around another reader.
- Fix: one loop that takes the reader's line method and count (or D5's type).
- Effort: S. Protected: no.

**L4 · `src/ThoughtTree.Client.App/Import/ImportSource.cs:9, 25`**
- What: `Read { get; } = new(Items.Count)` keeps the first count through every later `with`, which only a reader who knows how `with` copies fields understands. `AsStored` normalises `Lead`, which is empty by then: `InsideOneTopItem` returns no source with a lead.
- Fix: pass the count read as a value of its own; drop the line for `Lead`.
- Effort: S. Protected: no.

**L5 · `src/ThoughtTree.Client.App/Import/ImportPlanner.cs:19, 26`, `ImportReport.cs:29`**
- What: `ImportReport.On` gives the report depth 1, and the planner replaces it at once. The expression for the levels left below the target stands twice.
- Fix: a method for the levels left; the report gets its depth as an argument.
- Effort: S. Protected: no.

**L6 · `Import/` · "report" and "read" with several meanings**
- What: `ImportRun.Report` is progress, `ImportReport` the thought with the report, `ImportMessage.Report` whether there is one, `TextDivider.Report` a note for it, `ChosenFileReport` the answer of the script. `ImportRun.Read(name)` starts reading, `ImportPlan.Read` and `ImportSource.Read` count thoughts, `ReadFile` is a record.
- Fix: `ImportRun.Progress`, `StartReading`; `ItemsRead`; `TextDivider.Remember`; "report" only for the thought.
- Effort: S. Protected: no.

**L7 · `src/ThoughtTree.Client/Export/ExportTexts.cs:43, 45`, `Outline/OutlineTexts.cs:82`, `Import/CountedTexts.cs`**
- What: `Value == 1 ? one : many` stands four times although `OneOrMany` exists; `OneOrMany` lives in `Import/` and is not only about imports.
- Fix: move `CountedTexts` beside the shared texts and use it in all four places.
- Effort: S. Protected: no.

**L8 · `src/ThoughtTree.Client.App/Import/FileTitle.cs:17-18`, `Export/ReadableFileName.cs`**
- What: `IsVisible` and `IsHidden` name the same four Unicode categories; one of them keeps the zero-width joiner, the other drops it, so a family emoji in a file name falls apart in the title of an import.
- Fix: one helper for "characters that do not show", joiner kept.
- Effort: S. Protected: no.

**L9 · `src/ThoughtTree.Client.App/Import/SampleWords.cs:13`, `FileReading.cs:10`**
- What: the separator `" | "` is written once as bytes and once as text; if they differ, the sample words run together.
- Fix: `SampleWords` owns both and splits what it joined.
- Effort: S. Protected: no.

**L10 · `src/ThoughtTree.Contracts/Export/FileText.cs:16, 20`**
- What: `Utf8Names` holds "utf-16"; the control characters leave out `\u001B`. Both have a reason (a name that cannot be true for these bytes; an encoding that uses the escape character) and neither can be seen.
- Fix: `NamesThatDoNotHelp`, or two lists; a named constant for the escape character.
- Effort: S. Protected: no.

**L11 · `src/ThoughtTree.Contracts/Export/OpmlReader.cs:65`, `DocumentVersion.cs:11`**
- What: `DocumentVersion.Reading(version, this.ReadingItems, this.ReadingItems)` passes the same method twice, since OPML reads both kinds the same way.
- Fix: `DocumentVersion.IsNewer(version)` as a question; Markdown and OPML each decide.
- Effort: S. Protected: no.

**L12 · `src/ThoughtTree.Client.App/Import/FileReading.cs:44-56`**
- What: `ReadAsAsync` decodes the sample words in all twelve encodings again on every choice, though the sheet already holds them; an encoding the browser does not know falls back to UTF-8 without a word.
- Fix: hand the known choices over when reading again; name the fallback.
- Effort: S. Protected: no.

**L13 · `src/ThoughtTree.Client/Outline/OutlinePage.razor.cs:20-58, 79, 113-129`**
- What: 13 injected services, two of them only for message texts; `Export.ExportTexts.NotSaved` and `Import.ImportTexts.WithReport` need the namespace because the properties hide the types. Every feature with a message adds a service and a method here.
- Fix: a component for the message area that owns the texts and `MessageText`.
- Effort: S to M. Protected: no.

**L14 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:72-76, 130, 264-272, 298`**
- What: `Arrive(page, entry)` is an arrival in the browser's history, `Arrive(request, file)` one of a file, `ArriveAt` a third. Setting `state` runs `WithTheWaitingFile`, which can end the import; `Arrive(request, file)` calls it itself and then assigns, so it runs twice.
- Fix: `ArriveAtEntry` and `TakeFile`; the setter plain, and one method that enters a state and lets a waiting file in. With D1.
- Effort: S. Protected: no.

**L15 · `src/ThoughtTree.Client.App/Outline/ScreenContext.cs:34, 49-56`, `OutlineScreen.cs:231-235, 252`**
- What: `this.Import?.AddsItems() ?? false` stands twice; `CancelImport` cancels a run that `EndRequest` then cancels again; `ImportEntries()` hands `ItemMenu.For` a list of one or none to say yes or no.
- Fix: `ScreenContext.IsAddingItems()`; one `CancelImport` in the context; `ItemMenu.For` gets a state.
- Effort: S. Protected: no.

**L16 · `src/ThoughtTree.Client.App/Outline/OutlineScreen.cs:348`, `Import/ImportSteps.cs:26`**
- What: the same `PlainTitleOf` twice; `ItemLinks` has a third for an item that may be missing.
- Fix: one method on `ScreenContext`.
- Effort: S. Protected: no.

**L17 · `src/ThoughtTree.Client/Outline/ItemMenuPopover.razor.cs:38-43`**
- What: `ChooseFile` starts the picker, then closes the menu, then waits. The order matters, because a browser opens a picker only during the tap, and nothing says so; `RequestImport` has closed the menu already.
- Fix: a name that says it (`OpenPickerDuringTheTap`), or the one-line comment AGENTS.md section 4b allows for behaviour outside our code.
- Effort: S. Protected: no.

**L18 · `MarkdownDocument.Read`, `OpmlDocument.Read`, `ReadableDocument.Result`, `Title.Length()`, `Note.Length()`**
- What: no code of the app calls them; only tests do (`Result` serves the two `Read`s).
- Why: AGENTS.md section 4b, name what needs a member.
- Fix: the tests read through `ReadableDocument.Reading`, as the app does; measure with `TextLength.Of`.
- Effort: S. Protected: yes (specs call them).

**L19 · `Contracts/Export/MarkdownEscapes.cs:23-37`, `Client.App/Import/DeepList.cs:67-80`, `Contracts/Formatting/HeadingLines.cs:9-17`, `Export/MarkdownDocument.cs:7, 38`, `FileText.cs:13`**
- What: walking lines with an open fence and closing it at the end is written in two places, walking them alone in a third; the line break has a constant in `MarkdownDocument` and one in `HeadingSectionReader`; the byte order mark is taken away in `FileText` and again in `MarkdownDocument`.
- Fix: `MarkdownFence.Closing(lines)`; one constant in `MarkdownLines`; the mark only in the one entry, `ReadableDocument`.
- Effort: S. Protected: no.

**L20 · `Import/ImportTexts.resx`, `ReportTexts.resx` and their German files**
- What: 50,000 characters, 1,000 characters and 100 levels are written into the texts, while `Note.Longest`, `Title.Longest` and `Depth.Deepest` hold them in code. ADR-087 allows a maximum to rise; the texts would then be wrong in two languages.
- Fix: pass the numbers as values, as the bounds are passed.
- Effort: S. Protected: no.

**L21 · `Client/Export/SheetFrame`, `Import/ImportSheetView.razor.cs:38-42`, `ImportSheetWords.cs:40, 111, 133`**
- What: `SheetFrame` serves both sheets, lives in `Export/` and takes the word for Close from `ExportTexts`. The view and its words each unpack the offer and the guessed encoding from the sheet; the spec helper does it a third time.
- Fix: a folder for the shared sheet with its own text; `Offer` and `Guess` as members of the sheet and the encoding (with R3).
- Effort: S. Protected: no.

## Specifications and tests, all protected

**S1 · scenarios in a class not named after their When step (AGENTS.md section 4a)**
- What: `ChoosingAFileSpecs`: "Back closes the sheet and going forward opens nothing" and "A second file no longer arrives once its sheet is gone" close the sheet, "Reading a large file … can be cancelled" cancels. `ImportingSpecs`: "No second import is offered …" opens the item menu. `ExportingSpecs`: "An export that could not be saved does not count as one" ends with opening the sheet and looks at it. `ReadingOtherEncodingsSpecs`: "Closing the sheet ends reading again" shows no reading. `ImportingScreenSpecs`: "Escape and the device's Back close the sheet …" closes it.
- Fix: `ClosingTheImportSheetSpecs` and its screen class, as the export has them; the others to `CancellingAnImportSpecs`, `OpeningTheItemMenuSpecs` and `OpeningTheExportSheetSpecs`.
- Effort: S.

**S2 · OPML written by hand in 13 test files**
- What: `<opml><body>` stands 34 times in the tests, with a builder of its own in `ImportingSpecs.Items`, `DividingLongTextsSpecs.Opml`, `ListingDeepItemsSpecs.Chain`, `ImportSamples.Large` and `ImportSamples.Deep`.
- Why: AGENTS.md section 4b, a helper that a second project needs goes to `tests/support`.
- Fix: one builder there (a wide tree, a chain, one item); the raw text stays in the specs about reading a foreign or damaged file.
- Effort: M.

**S3 · `Client.Specs/Support/PhoneExport.cs`, `PhoneImport.cs`**
- What: both open the item menu of a title, find the sheet, find its buttons by text and check that it has the keyboard or is gone.
- Fix: a `PhoneSheet` with the test id and the texts; the two drivers keep what differs.
- Effort: S.

**S4 · When steps with two actions**
- What: `ChoosingAFileSpecs`: "When the file arrives, and the user then ends it ({end})" with codes such as `CloseCapture` in the step text; `ShowingTheImportSheetSpecs`: a file of 340 MB "and then one the device does not hand over"; `ListingDeepItemsSpecs`: "chooses a file … and imports it". In `ChoosingAFileSpecs.LeaveTheSheetAsync` "goes Back" is the `default` arm, so a typo in a row tests Back.
- Fix: one action per When; the way in and out as a pair of functions with a readable name.
- Effort: S.

**S5 · `ImportingSpecs`, `ListingDeepItemsSpecs`, `ShowingTheImportReportSpecs` · `TextOf(_ => "", _ => "", _ => "", () => "", message => …)`**
- What: three specs unpack the import message with four empty functions.
- Fix: `Device.ImportMessage`.
- Effort: S.

**S6 · `Contracts.Specs/Export/ReadingOwnFilesSpecs.cs:59-83`**
- What: "An OPML file that breaks off is damaged" and "An entity in an OPML file is never expanded" say less than `ReadingDamagedFilesSpecs` (cut files, an unknown entity) and `ReadingOpmlFromElsewhereSpecs` (document type), which #92 added.
- Fix: move the entity a file defines and uses itself into `ReadingDamagedFilesSpecs`; drop the first.
- Effort: S.

**S7 · `Client.App.Specs/Outline/KeepingUnchangedLinesSpecs.cs`**
- What: "Everything a line shows of the screen makes it a new one" tries the menu, its closing and editing; the keyboard leaving and coming back is covered only by a UI spec, and nothing covers a value that is added later (D8).
- Fix: with D8 the generated equality covers this; else a scenario per value in `ReadsTheSameAs`.
- Effort: S.

## Decision cards

**Card A · the form in which the tutorial's text is kept (question 1)**
- (a) Markdown headings, read by the reader that pasted headings use. Consequence: the tutorial's parser and its item type go; the same tree in both languages; the spec helpers that write trees indented change to headings or keep that small parser in `tests/support`. One scenario on `main` is deleted. Risk: a seventh level becomes note text without an error, and the tutorial already uses all six; only the spec that fixes the tree notices.
- (b) ThoughtTree's own document (property block, headings, lists below level six), read by `MarkdownDocument`. Consequence: any depth, and the tutorial is a file the app could have exported. The text grows from 79 to 157 lines, and the start of the app has to deal with every case of `ReadDocument`. Risk: a note without a blank line before and after it loses its first and last line silently (run); translators have to keep that.
- (c) Keep `TutorialTree`. Consequence: no change; an error on a line out of place stays; the decision of 2026-12-12 (card F) is taken back. Risk: two ways to write a tree as text, and lesson keys (ADR-095) are added to a format only the tutorial has.
- **Decided by the owner, 2026-12-24: (b), in this review's pull request as commits of its own.**
- For (a) or (b), also when: in this review's pull request as commits of their own, or as the queued entry "The tutorial through the import format" by itself. In this pull request: one owner review, a larger diff with changed spec helpers. By itself: one more pull request, this one stays without tutorial changes.

**Card B · where the readable formats live (question 2)**
- (a) They stay in Contracts. Consequence: no change to documents or code; everything ThoughtTree reads and writes stands in one project. Risk: the server ships code it never runs; the conversions between Contracts and Client.App types stay and grow with JSON and the Obsidian form.
- (b) They move to Client.App, with `Formatting/`. Consequence: the owner changes `docs/architecture.md` section 5 (project table, building blocks, where tests live) and ADR-027's bracket "envelope, export format, API data"; AGENTS.md section 5 follows; `ReadableItem`, `NewItem` and the twins for details can become one type each. Contracts is empty until the first shared format. Risk: a move of 22 source files and their tests; readers of untrusted files then stand beside use cases, separated by folder only.
- **Decided by the owner, 2026-12-24: (b).** Encryption stays where `docs/architecture.md` section 5 has it.
- (c) A project of their own for the readable formats, referenced by Client.App only. Consequence: the server no longer gets them and they stay apart from use cases; ADR-054 (six projects), ADR-027 and `docs/architecture.md` change. Risk: a seventh project; the conversions stay; whether the border is "real" in the sense of ADR-054 (the server does not deploy it) is the owner's to say.

## Outcome

Carried out on 2026-12-24 in the refactoring order, with these differences:

- **Card A:** the tutorial's tree is fixed by a spec per language. A second spec exports the tutorial and compares the file with its text, so a note without its blank lines fails. `IndentedTree` in `tests/support` keeps the small indented form as a test text format, because changing the 23 calls that write a tree that way would touch 8 spec classes; no scenario changed for it. `MarkdownDocument.Read` stays (L18), since the tutorial uses it.
- **Card B:** the formats stand in `ThoughtTree.Client.App.Export.Formats`, `Formatting/` joined the folder of that name. The types are internal, with access for their test projects, except what the UI and the adapters name (`DocumentBounds`, `LeftOutDetail`, `DetailKind`). `NewItem` and `LeftOutKind` are gone. `TypeDependencyRules` fails when one of them uses a use case directly (`eng/untrusted-readers.txt`). ADR-078, ADR-080 and ADR-101 no longer name Contracts in `applies_to` (owner, 2026-12-24). `eng/untrusted-readers.txt` needs no owner review (owner, 2026-12-24).
- **D5, L3, L11, L19** came after the move, as the order asks; **D9** went with D3, **L14 to L16** with D1.
- **L6:** `ChosenFileReport` keeps its name, as the other answers of scripts do (`DragReport`, `VisibilityReport`).
- **L16:** `ItemLinks` keeps its own title lookup, because it knows only the tree and answers for an item that is missing.
- **S2, S4:** the places the findings name are changed. `ArrivingCollapsedSpecs` still writes two small OPML trees by hand. When steps that join two actions in other words ("and expands all", "and imports it") stay; the check does not look for them.
- **S7:** no scenario of its own; the generated equality of D8 covers it.
- **Not from this review:** the pull request also fixes a tap lost when the note toolbar appears in Focus (D-152, D-202), found by a UI spec that failed once on #93. That the rows move when the toolbar appears stays as it is (owner, 2026-12-24; D-152).
- **The checks proposed under "Overlap"** for L7 and S4 are built (owner, 2026-12-24): `ResourceTextRules` finds a count compared with 1 to choose a text, `SpecHelperRules` a When step that joins two actions with ", and the user" or ", and then".

## Overlap with earlier reviews

| This review | Earlier | Proposed check |
| --- | --- | --- |
| D1 (`OutlineScreen` over 80 % of the limit) | `2026-12-12-design-baseline.md`, D1; `2026-12-13-screen-state-sheet-history-and-archive.md`, D1 | none: signs warn by design (ADR-097); the design note named it before the merge |
| D2, D3, D4 (states that contradict each other) | `2026-12-21-markdown-titles-and-reading.md`, D3; `2026-12-13-screen-state-sheet-history-and-archive.md`, D3 | none fits; the design reviewer's sign 14 stays |
| L7 (one or many) | `2026-12-09-tutorial-tree-font-and-note-line.md` (the choice between "one" and "many" made in two places) | a rule in `ResourceTextRules`: a comparison of a count with 1 outside `CountedTexts` fails |
| R1 (`Empty` without a caller) | `2026-12-06-editing-state-and-top-bar-fixes.md`, card A | see card R1 |
| S1 (scenario in the wrong class) | `2026-12-21-markdown-titles-and-reading.md`, S1 and card R3, and the reviews it names | none (owner, 2026-12-22: no gerund check) |
| S4 (two actions in one When) | `2026-12-15-dragging-and-note-editor.md`, S2 | extend `SpecHelperRules`: a When step with ", and the user" or ", and then" in its text fails |

## Rules (AGENTS.md against this work)

What helped: closed records with a visitor made a new kind of file fail the build where it was not handled; the design note caught the size of `OutlineScreen` and led to `ImportSteps`; the rule on printed output has specs for every new type; the habit of proving a budget with a workload that fails it makes `LongLineBudgets` trustworthy. What slowed without catching: the wrapper rule (R1) and the rule on flags for private fields (R2). What was missed: D6 lay just outside the budget's pattern checks, and the constants of D4 outside what an assembly rule can see.

**Card R1 · `Empty` on every type that wraps a string (AGENTS.md section 4b, `StringWrapperRules`)**
- #91 and #92 added `ReadableFileName`, `ChosenFileName`, `DetailKind` and `EncodingName`, each with an `Empty` that nothing in `src/` or `tests/` uses. The rule was decided on 2026-12-06 and stands against "name what needs it in the current change".
- (a) Ask only for the guard and `""` for the default value; `Empty` where something uses it. Consequence: four unused members go, the rule gets shorter. Risk: a later caller writes `new("")` once before someone adds `Empty`.
- **Decided by the owner, 2026-12-24: (b), as it is.**
- (b) As it is. Consequence: all wrappers look the same. Risk: unused members in each new one.

**Card R2 · a flag in a private field (AGENTS.md section 4b, "store or pass a `bool`")**
- The text covers every stored flag, `PrimitiveRules` only public ones. `ImportRun` follows the text with `Going` and `Taking`, `DeepList` keeps `isListOpen`; both are in Client.App and merged together.
- (a) The rule speaks of public members and parameters only, as the check does. Consequence: `ImportRun` can say `isCancelled`; the text gets shorter. Risk: two private flags that exclude each other are found only by a reviewer.
- **Decided by the owner, 2026-12-24: (b).** `PrimitiveRules` fails on any `bool` field; the three there were became states.
- (b) The check covers private fields as well. Consequence: text and check agree. Risk: enums with one reader, as here.
- (c) As it is. Risk: each worker decides anew.

**Card R3 · how callers ask a closed record (D7)**
- AGENTS.md section 4b asks for "abstract members instead of a switch" and says no more, so both ways were built.
- **Decided by the owner, 2026-12-24: (a).** `VisitorRules` checks it; D7 is carried out with it.
- (a) Up to three cases functions, from four on a visitor, replacing that half sentence. Consequence: `ChosenFile`, `ItemMenuEntry` and `ScreenMessage` change; a new case edits one interface and its visitors. Risk: more small classes.
- (b) Functions everywhere. Consequence: `ReadDocument` and `NoteBlock` change; short callers. Risk: signatures with eight functions.
- (c) As it is. Risk: a third way appears, as `NeedsDecoding` did.

**Card R4 · "at most 30 lines" for a design note (ADR-097, ADR-100)**
- The notes of #91 and #92 keep to 30 lines with 2,094 and 2,857 words (`wc`); the note before them had 1,509. The length limit no longer limits the reading, and the owner reads on a phone.
- **Decided by the owner, 2026-12-24: (a), 1,000 words.** `DesignNoteRules` checks notes dated after that day.
- (a) A limit in words instead of lines, for example 1,000, with details in the specs. Consequence: ADR-097, ADR-100 and `docs/design/README.md` change. Risk: a decision not in the note is found only in the diff.
- (b) Two parts: what the owner decides on (behaviour, events, formats, cards), then the part for the design reviewer without a limit. Consequence: the owner reads the first part only. Risk: something that matters stands in the second.
- (c) As it is.
