# Design note: Export with Fluxor, piece D (menu, file formats, tree store)

- Sources: [plan](../reviews/2026-12-28-export-with-fluxor-plan.md), rest of step 7, 8, 9; notes [A/B](2026-12-28-export-with-fluxor-a-b.md), [C](2026-12-28-export-with-fluxor-c.md); ADR-019, 027, 041, 052, 054, 101. Measured on d4f09ba. Nothing here depends on step 10, the check.
- UX decisions, current: D-58, 59, 70, 167, 180, 202, 204, 208. D-88 (several items) is not built. D-206 has no row here, only on `claude/docs-2026-12-25b`.
- Behaviour, stored events, formats, texts: as today.

## Domain and tree store

| Change | Needed for |
| --- | --- |
| `Seen`, `LatestExportOf`, `HasExportFrom` leave `Projector` for `Domain/Export/ExportHistory`, as extension methods with the same names | the next feature's question goes into its own folder, not into `Projector` |
| `Projector`'s list of events: private → **internal**, not public as the plan says | those methods are in the same assembly |
| `General/ITreeStore`: `Projector`, `Device`, one `Write` that takes a function from stamp to event. `TreeInMemory` implements it; its four export members go | Export knows a form instead of the store |
| `TreeWritten`, an app event with the tree and what was written; `Outline/TreeLog` writes its log line | the sheet is drawn after every change of the tree, not only after a message (D-208) |

- **Why internal:** a public list would give Client.App every title ever typed, archived and overwritten ones too: the log that ADR-019 forbids to export unencrypted. ADR-027 stays: no I/O in Domain, Client cannot reach it.
- **Origin:** `TreeWritten` means written on this device; events from sync get a name of their own.
- **`Write` is wider than `Export(...)` was.** `EventConstructionRules` still forbids Client.App to build an event itself. `MakerRules` learns methods: only `RecordingAnExport` calls `OutlineCommands.Export`, so nobody else causes the short warning.
- No stored event, format, invariant, reference model or protected test changes.

## The menu

- Form `General/IItemCommand`: its `CommandName`, whether it handles one item or several, whether it is available for these items, and the user command it gives. Export brings `ExportAnItem`: one item, always available.
- `PartsRegistry.Offers` registers it. `Parts/Menus/ItemCommands` answers, in the order of `Features.cs`, which fit; the old screen asks through a form in `General`.
- `General/ItemsInQuestion`: the one spot that says which items a command is about; today the selected one, later the ticked ones (D-88).
- `ItemMenuEntry.Export` becomes `Offered`, holding the command. Icon, text key and test id come from a look that `ExportFeature` registers under the command's name; the values stay in `OutlineTexts` and `TestIds` until E. A command without a look fails at the start.

| Entry | Order | Shows | From |
| --- | --- | --- | --- |
| Focus | 1 | always | old, until Focus is rebuilt |
| Open link | 2 | note holds a link | old, until Formatting is rebuilt |
| Offered: Export… | 3 | available and right number of items | asked |
| Import… | 4 | no import is being added | old, until Import is rebuilt |

An unavailable command is left out, as Import is today. Highlight, keys, focus and the return to the line are untouched: they know entries, not features. For several items a command that takes one is left out; no user gets there yet, only specs.

**Bridges of B:** `StartExport` goes. Its order stays (command first, then the menu closes, or a waiting import slips under the sheet), now for any command: `OutlineScreen.Give(IUserCommand)`. The store's four members go. `End` on `Covered` stays.

## The formats

- `Export/Formats` → `Formats`, 22 files, only namespaces change. Used by Export, Import, Focus, tutorial. `eng/untrusted-readers.txt` names the new place; those readers may use no more than today (ADR-052).
- `Files` (new): `IReadableFiles`, `ReadableFile`, `ReadableFileName`, `SaveOutcome`. The browser adapter then names no feature. `ReadableFileName.Of(title, format)` with its UNENCRYPTED mark stays Export's, as an extension with the same call. Not in `Formats`, or the untrusted readers could reach the port.
- `ItemCount`, `TitleText` → `General`. Their ties to log and Formatting become extension methods there.
- The other new namespaces are project-wide usings in the tests. **18 test files, 10 under `tests/specify`, change one line, `using …Export.Formats;`.** No scenario changes.
- Guards: `ImportRoundTripProperties`, `RoundTripProperties`, `UntrustedFileProperties`, `ReadingTheTutorialSpecs`, Focus's specs for pasted headings.

## Numbers, now → planned

| | Now | Planned |
| --- | --- | --- |
| `OutlineScreen` lines / public members | 333 / 74 | 330 / 74 |
| `TreeInMemory` lines | 118 | 115 |
| `Projector` lines | 103 | 100 |
| Known breaches | 33 | 33 |

**Warning sign 1 does not end in D**; it ends below 320. The note for C hoped for the item menu; that was wrong: its members are about 10 lines, and by the plan they stay the screen's. Rebuilding an old sheet or Focus ends it. Signs 3 and 7 stay.

**Breaches:** Focus → Export and Import → Export go. Formats → Formatting comes, until now hidden inside Export. General → Outline comes, because `FeatureRules` will look at `General` too, which it skips today; it ends with the messages in E. `Formats` and `Files` may be used by all, as `Layout` is, and may know nobody else.

## Commits, each green on its own

1. Domain: the three questions move.
2. `ITreeStore`; Export uses it; the four members go.
3. `TreeWritten`, `TreeLog`.
4. `ItemCount`, `TitleText` to `General`; `FeatureRules` looks there.
5. `Formats`.
6. `Files`.
7. Form, registry, `ItemCommands`, with specs.
8. The menu asks; `StartExport` goes.

1 to 6 change no behaviour; none depends on a later one.

## Specs

New: `OfferingCommandsSpecs` (order, availability, one or several, by planted features); a written event reaches the app store with its tree. `PrintingAnExportSpecs` then also covers `TreeWritten`. Helpers: `DeviceFocus`, `DeviceExport` and `TutorialOnTheDevice` choose the menu's entry.

## Alternative

The menu as an overlay of its own: saves about 10 lines, touches every row's keyboard; later, by the plan.

Decisions for the owner: none.
