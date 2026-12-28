# Design note: Export with Fluxor, piece D (menu, file formats, tree store)

- Sources: [plan](../reviews/2026-12-28-export-with-fluxor-plan.md), rest of step 7, 8, 9; notes [A/B](2026-12-28-export-with-fluxor-a-b.md), [C](2026-12-28-export-with-fluxor-c.md); ADR-019, 027, 041, 052, 054, 101. Measured on d4f09ba. Step 10, the check, is apart.
- UX decisions, current: D-58, 59, 70, 167, 180, 202, 204, 205, 207 to 209. D-88 (several items) is not built. D-206 has no row here, only on `claude/docs-2026-12-25b`.
- Behaviour, stored events, formats, texts: as today.

## Domain and tree store

| Change | Needed for |
| --- | --- |
| `Seen`, `LatestExportOf`, `HasExportFrom` leave `Projector` for `Domain/Export/ExportHistory`, extension methods with the same names | the next feature's question has its own folder |
| `Projector`'s list of events: private → **internal**, not public | those methods are in the same assembly |
| Two internal forms in `General`: `ITreeReading` (`Projector`, `Device`), `ITreeWriting` (`Write`, a function from stamp to event). `TreeInMemory` fills both; its four export members go | only `RecordingAnExport` can write; three others read |
| `TreeWritten`, an app event with tree and what was written; `Outline/TreeLog` writes its log line | the sheet is drawn after every change of the tree (D-208) |

- **Why internal:** a public list would give Client.App every title ever typed: the log that ADR-019 forbids to export unencrypted.
- **`Written` stays.** `OutlineScreen` sends `TreeWritten` from where it logs today, after the start tree; the tree store does not know the app store.
- **Origin:** written on this device; sync gets its own event.
- **`Write`** throws unless the event carries the stamp's id and clock; `Projector` ignores a known id unseen. `MakerRules` learns methods: only `RecordingAnExport` calls `OutlineCommands.Export`.
- Both forms are registered in `AddAppStore`, so the spec host makes them anew in each run.
- Invariants, reference model, protected tests: unchanged.

## The menu

- Form `General/IItemCommand`: its `CommandName`, whether it handles one item or several, whether it is available for these items, and its user command. Export brings `ExportAnItem`: one item, always available.
- `PartsRegistry.Offers` registers it. `Parts/Menus/ItemCommands` answers, in the order of `Features.cs`, which fit; the old screen asks through a form in `General`.
- `General/ItemsInQuestion`: the one spot that says which items a command is about; today the selected one, later the ticked ones (D-88).
- `ItemMenuEntry.Export` becomes `Offered`, holding the command. Its look (icon, text key, test id) is Client's: `ExportFeature` registers an `OfferedLook` through the new public `PartsRegistry.Brings`. `OfferedLooks` in Client throws when a command has no look; `Program` makes it before the first page. Spec: `ShowingOfferedCommandsSpecs` in `Client.Specs`.

| Entry | Order | Shows | From |
| --- | --- | --- | --- |
| Focus | 1 | always | old, until Focus is rebuilt |
| Open link | 2 | note holds a link | old, until Formatting is rebuilt |
| Offered: Export… | 3 | available and right number of items | asked |
| Import… | 4 | no import is being added | old, until Import is rebuilt |

Highlight, keys and focus are untouched: they know entries, not features. For several items a command that takes one is left out; only specs get there yet.

**Bridges of B:** `StartExport` goes. Its order stays (command first, then the menu closes, or a waiting import slips under the sheet), for any command: `OutlineScreen.Give`, quiet in `eng/logged-commands.txt`. `End` on `Covered` stays.

## The formats

- `Export/Formats` → `Formats`, 22 files, only namespaces change. Used by Export, Import, Focus, tutorial. `eng/untrusted-readers.txt` names the new place; those readers may use no more than today (ADR-052).
- `Files` (new): `IReadableFiles`, `ReadableFile`, `ReadableFileName`, `SaveOutcome`. The adapter then names no feature. `ReadableFileName.Of(title, format)` with its UNENCRYPTED mark stays Export's, as an extension with the same call. Not in `Formats`: the untrusted readers must not reach the port.
- `ItemCount`, `TitleText` → `General`. As extensions, `ForTheLog` goes to `Outline`, `WithoutMarkers` and `PlainFrom` to Formatting.
- The other new namespaces are project-wide usings in the tests. **18 test files, 10 under `tests/specify`, change one line, `using …Export.Formats;`.** No scenario changes.
- Guards: round trip and untrusted file properties, tutorial specs, Focus's pasted headings.

## Numbers, now → planned

| | Now | Planned |
| --- | --- | --- |
| `OutlineScreen` lines / public members | 333 / 74 | 330 / 74 |
| `TreeInMemory` lines | 118 | 115 |
| `Projector` lines | 103 | 100 |
| Known breaches | 33 | 33 |

**Warning sign 1 does not end in D**; it ends below 320. The note for C was wrong: the item menu's members are only about 10 lines, and they stay. Rebuilding an old sheet or Focus ends it. Signs 3 and 7 stay.

**Breaches:** Focus → Export and Import → Export go. Formats → Formatting comes, until now hidden inside Export. General → Outline comes, because `FeatureRules` will look at `General` too; it means `ScreenMessage` only, until E. All may use `Formats` and `Files`, as they use `Layout`.

## Commits, each green on its own

1. Domain: the three questions move.
2. The two forms; Export uses them; the four members go.
3. `TreeWritten`, `TreeLog`.
4. `ItemCount`, `TitleText`; `FeatureRules` looks at `General`.
5. `Formats`.
6. `Files`.
7. Form, registry, `ItemCommands`.
8. The menu asks; `StartExport` goes.

**Into `main`:** 1, 3 to 6 any time after step 4. 2 needs step 12's handlers, 7 and 8 step 11's `OpenExport`; `StartExport` bridges meanwhile. Plan corrected.

## Specs

- Before 8, green on the old menu first: the entries inside Focus; real arrow keys and Enter on "Export…".
- New: `OfferingCommandsSpecs` (order, availability, one or several, by planted features); a written event reaches the app store with its tree; `Write` refuses a wrong stamp.
- Helpers: `DeviceExport.OpenExportOfTheSelection` and `TutorialOnTheDevice` go through the menu: open it only if closed, do nothing if none opens.

Alternative: the menu as an overlay of its own; later, by the plan. Decisions for the owner: none.
