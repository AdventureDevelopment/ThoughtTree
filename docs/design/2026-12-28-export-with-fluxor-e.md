# Design note: Export with Fluxor, piece E (the folder can be taken off)

- Sources: [plan](../reviews/2026-12-28-export-with-fluxor-plan.md), step 13 and the message's words of 3; notes [A/B](2026-12-28-export-with-fluxor-a-b.md), [C](2026-12-28-export-with-fluxor-c.md), [D](2026-12-28-export-with-fluxor-d.md), [check](2026-12-28-export-with-fluxor-check.md); ADR-019, 041, 051, 054, 063. Measured on c4eaa3b.
- UX decisions, current: D-70, 180, 202, 204, 205, 207 to 209; D-167 is provisional.
- Behaviour, texts, log lines, stored events: as today.

## The delete test before E

Throwaway copy, Export's folders under `src/` and its line deleted, nothing else.

| Deleted | Result |
| --- | --- |
| All three folders | `Domain` does not build: 5 errors in `Projection.cs` and `OutlineCommands.cs` |
| Without the one in Domain | `Client.App` does not build: 6 errors in `IScreenMessageVisitor.cs` and `MessageLines.cs`; Client is not reached |

Nothing to publish or start. Only the test projects of Contracts build, and with Domain the reference model.

## What moves

| Today outside the folder | Afterwards |
| --- | --- |
| Menu text in `OutlineTexts`, English and German | `ExportTexts`, same wording |
| Icon: value of `BarIconShape`, drawing, case in `BarIcon` | `BarIconShape` becomes a value holding its drawing. `BarIconShape.Plus` stays, so no call changes; the switch goes; Export brings its own |
| `TestIds.OpenExport`, `ExportSheet` | `ExportTestIds` |
| Message kind in `IScreenMessageVisitor` and `MessageLines` | each message has a `MessageName`, such as "exported" |
| Message words in `MessageArea` | Export brings a `MessageWording` |
| Usings in `_Imports.razor` | `_Imports.razor` in Export's folder |
| Using in `Program.cs` | goes, unused |

- **Text:** `FeatureText` (texts class, key, values) says which text, without its language; one dumb component shows it. A value may be a text too (Import's report). `AppStoreRules` allows that component the localizer factory: still "nothing except its texts".
- **All six message kinds go the new way**, and the visitor goes. The words of the four older kinds stand together in `Outline/OlderWordings`, until their features are rebuilt.
- `ScreenMessage` moves to `General`. `ExportMessage` and `NotSavedMessage` keep name and values: accepted specs compare them.
- **The log's word for a tap** (`on=open-export`) comes from the catalogue `TestIds.All()`. Moved, it would silently become "unknown". So a feature that has test ids says so in a small form, and `All()` asks the features in the list.
- **Privacy** (ADR-051): `MessageLines` turns a name into a log word, so it enters `eng/approved-log-words.txt`, which needs the owner's review before `main`. In return `LogWordRules` accepts only fixed text for `MessageName.Of`.

## What still names Export, and why

| Place | Reason |
| --- | --- |
| `Domain/Export`; `Projection.cs`; `OutlineCommands.Export` | the stored event stays readable without the feature; moving it would change the reference model and accepted specs |
| `TreeLines.cs` | the log line of that stored event |
| `TutorialTexts` | accepted wording (D-197); it would mention an entry that is gone |
| `Features.cs` | the one line |
| `eng/log-areas.txt`, `known-breaches.txt`, `only-makers.txt` | lists of rules. The last two demand that each entry still exists, so **two architecture tests will fail in the delete test** |

**So the exact test, with Domain's folder, will not build after E either.** I run it both ways and report both.

## The tests

- Helpers that need Export's types move into its spec folders: `PhoneExport`, `Texts.OfExport`, most of `DeviceExport`.
- What other features' scenarios call stays in `Support` and knows Export only by the word `export.open`: opening it from the menu, closing the top sheet, naming the menu entry. So those scenarios build without Export and fail by name.
- **The owner's 13 scenarios stay, unchanged.** I expect twelve to build and fail (nine menu, two waiting import, one log; a waiting one may pass, as nothing covers the file). The tutorial's cannot build, nor can the two securing classes.
- Six more name Export, all new on this branch: the menu inside Focus (builds, fails); two waiting imports, the arrow keys, two of the spec host (cannot build). The arrow-key one and `ShowingOfferedCommandsSpecs` change one constant's name; neither is on `main`.

**In the delete test** I run, counted apart:

1. build, publish, use in the browser: outline, menu, import, Focus;
2. tests with Export's own folders under `tests/` deleted: what does not build, by file;
3. for the rest to run at all, exactly those scenarios are left out, in the copy only, each named; then every failure by name and reason.

## Numbers, now → planned

| | Now | Planned |
| --- | --- | --- |
| `OutlineTexts` public members (sign 3) | 40 | 39 |
| `TestIds` public members (sign 3) | 68 | 66 |
| `MessageArea` members that know a kind | 6 | 0 |
| Known breaches | 33 | 30 |

`Outline → Export`, `General → Outline` and `Parts.Message → Outline` go. Export still knows Outline and Formatting until they are rebuilt. No new state, no new sign.

## Specs, red first

- `StartingWithoutAFeatureSpecs`: for each feature in the list, the app without it starts, everything registered can be made, and the menu offers the rest. Planted breach: a feature that needs what only another one brings.
- Every message kind has exactly one wording; planted: one without.
- A feature's test id is a word of the log; planted: an unknown one stays "unknown".
- `MessageName.Of` with an open text is found.

## Commits, each green on its own

1. `ScreenMessage` and `MessageName` in `General`; `MessageLines` reads the name.
2. `FeatureText`, `MessageWording`; the visitor goes.
3. Icon, menu text, test ids.
4. Usings; spec helpers.
5. The app without a feature.

Then the delete test again, and ten runs of the Export, menu, log and waiting-import specs.

- Alternative: a visitor case "from a feature"; not chosen, every message would be asked for its kind.
- Decisions for the owner: none new. The 13 scenarios stay open; this test shows what they cost.
