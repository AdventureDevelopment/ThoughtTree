# Design note: Export with Fluxor, piece E (the folder can be taken off)

- Sources: [plan](../reviews/2026-12-28-export-with-fluxor-plan.md), step 13 and the message's words of 3; notes [A/B](2026-12-28-export-with-fluxor-a-b.md), [C](2026-12-28-export-with-fluxor-c.md), [D](2026-12-28-export-with-fluxor-d.md), [check](2026-12-28-export-with-fluxor-check.md); ADR-019, 041, 051, 054, 063. Measured on c4eaa3b.
- UX decisions, current: D-70, 180, 202, 204, 205, 207 to 209; D-167 is provisional.
- Behaviour, texts, log lines, stored events: as today.

## What moves into Export's folder

| Today outside | Afterwards |
| --- | --- |
| Menu text in `OutlineTexts` | `ExportTexts`, same wording |
| Icon: value of `BarIconShape`, drawing, case in `BarIcon` | `BarIconShape` becomes a value holding its drawing; `BarIconShape.Plus` stays, so no call changes; Export brings its own |
| `TestIds.OpenExport`, `ExportSheet` | `ExportTestIds` |
| Kind in `IScreenMessageVisitor`, `MessageLines` | each message has a `MessageName`, such as "exported" |
| Words in `MessageArea` | Export brings a `MessageWording` |
| Usings in `_Imports.razor`, `Program.cs` | own `_Imports.razor`; unused |

- **Text:** `FeatureText` (texts class, key, values) says which text, without its language; one dumb component shows it. A value may be a text too (Import's report).
- **All six message kinds** go the new way, in steps: new form beside the visitor, Export, the four older kinds (`Outline/OlderWordings`), visitor gone.
- `ScreenMessage` moves to `General`. `ExportMessage` and `NotSavedMessage` keep name and values: accepted specs compare them.
- **The log's word for a tap** (`on=open-export`) comes from `TestIds.All()`. A feature hands over its ids as an explicit list (no reflection: trimming), and `All()` asks the features.
- **Privacy** (ADR-051): `MessageLines.cs` holds only the one conversion from name to log word; `LogWordRules` accepts only fixed text for `MessageName.Of`.
- **The list gets in:** `Program.AddServices` reads the static `Features.All`; it gets a second form that takes the list, so a test composes the real app without one feature.

## What still names Export under `src/`

| Place | Reason |
| --- | --- |
| `Domain/Export`, `Projection.cs`, `OutlineCommands.cs` | the stored event stays readable without the feature |
| `TreeLines.cs` | the log line of that event |
| `TutorialTexts` | accepted wording (D-197). **Without Export the tutorial, in English and German, still teaches "⋯ › Export…", an entry the menu no longer has** |
| `Features.cs` | the one line |

A new source-text rule guards this: the namespace of a listed feature is named outside its folders only in `Features.cs`; exceptions stand in a list with reasons. `FeatureRules` skips root types, adapters and Domain.

In the tests the event is named by `HistoryGen.cs`, `OutlineProperties.cs`, `ReferenceModel.cs`; `BranchGen.cs` only carries the namespace. All stay.

## The delete test

**Before E:** with all three folders gone, Domain does not build (5 errors: `Projection.cs`, `OutlineCommands.cs`); with Domain's kept, Client.App does not (6 errors: `IScreenMessageVisitor.cs`, `MessageLines.cs`).

**After E**, each in a throwaway copy:

1. all three folders and the line: Domain will not build while the event lives in that folder;
2. Domain's folder kept;
3. first the 4 files of `Domain/Export` to `Domain/Outline`, namespace kept, then as 1.

2 and 3 are published and used in the browser (outline, menu, import, Focus), and all tests run. Tests that cannot build are left out in the copy only.

**Export's own tests** go with the folder. **Not these, which test the shared `Formats`:** the spec classes `ReadingDamagedFiles`, `ReadingMarkdownFromElsewhere`, `ReadingOpmlFromElsewhere`, `ReadingOwnFiles`, `RecognisingAFile`, `WritingMarkdown`, `WritingOpml`; `UntrustedFileProperties`, `RoundTripProperties`, `PrintingRules`, `DeepDocumentBudgets`. They are kept and run. So are the Domain's two on the stored event.

**Result (2026-12-28):** 1 does not build, 5 errors as before. 2 and 3 build and work in the browser without an error. One scenario and two securing classes cannot build, 13 scenarios and four architecture tests fail; the other tests pass.

**The four architecture tests:** `known-breaches.txt`, `only-makers.txt` and the new list of names demand that each entry exists: green once Export's entries go. `FeatureChangeRules` stays red while a folder "Export" is left, in Domain or under `tests/`; `folders.txt` may not name it either.

**Taking Export off means** two folders (Client, Client.App), the line and the list entries. `Domain/Export` stays for existing data. Open: how the folder rule then lets it stay.

## Helpers and scenarios

- Helpers that need Export's types move into its spec folders. What others' scenarios call stays in `Support` and knows only the word `export.open`.
- **The 13 scenarios stay, unchanged.** Without Export twelve fail (nine menu, two waiting import, one log); the tutorial's cannot build, nor can two securing classes (import round trip, privacy of the log).
- The 13th to fail is new on this branch: `D_202_In_Focus_the_item_menu_of_an_item_offers_the_same_entries`.
- Also new, not on `main`: `ShowingOfferedCommandsSpecs` gets a planted look; two waiting imports, the arrow keys and two of the spec host go into Export's spec folders.

## Numbers, now → planned

`OutlineTexts` public members 40 → 39, `TestIds` 68 → 66 (sign 3); known breaches 33 → 30. No new state, no new sign.

## Specs, red first

- Before anything: all six `kind=` words; all wordings.
- `StartingWithoutAFeatureSpecs`, over the `…Feature` entries: the app without it starts, and every sheet an offered command opens is drawn. Planted: a feature that needs another's part; one offered whose sheet nothing draws.
- Each message kind has one wording; test ids are unique; a feature's id is a word of the log.
- The rules above, each with a planted breach.

## Commits

1. The specs that fix words and wordings. 2. New form. 3. Export. 4. Older kinds; visitor gone. 5. Icon, menu text, test ids. 6. Usings, source rule, helpers. 7. The app without a feature.

## Decisions for the owner, before `main`

- **Where the stored event lives:** decided (owner, 2026-12-29): (a), it stays in `Domain/Export`, as ADR-054 says. Not chosen: (b) files to `Domain/Outline`, namespace kept; (c) namespace too.
- **Tests of `Formats`:** stay under Export, or move unchanged to `Formats`.
- **`MessageLines.cs` in `eng/approved-log-words.txt`:** it may turn a message's name into a log word.
- **The 13 scenarios:** unchanged; exceptions: [proposal](2026-12-29-scenarios-that-name-a-feature.md).
