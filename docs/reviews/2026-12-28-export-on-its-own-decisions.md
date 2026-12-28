# What applies to Export, 2026-12-28

TL;DR: every decision and rule that Export, or what it touches, has to keep when it becomes a feature of its own; for [the plan](2026-12-28-export-on-its-own-plan.md). Read: 207 D-rows and 104 ADRs. They apply: 69 and 58. Without a spec or check: 32 and 19, of which 9 and 11 are about things not built yet. The plan departs in seven points, all named in it; none from a D-row.

- Read whole: the D-rows of `docs/ux-concept.md` (D-1 to D-205 and D-207 here, D-206 on `claude/docs-2026-12-25b`), ADR-001 to ADR-102 here and ADR-103 and ADR-104 (Proposed) there, without their verify commands, `AGENTS.md`, `docs/architecture.md` section 9, `docs/design/README.md`, the design notes of Export, Import and the app log, and the draft of the client architecture. The two clean-code reviews: all but the last few lines of the app log's overlap table. The sketches: their captions and explanations.
- "Secured by" names the spec classes or rules that fail when the point is broken; "none" also where a rule leaves it to a reviewer. Specs of this branch are included.
- "Kept" means the plan changes nothing about it. "Not built" means there is nothing to keep yet; the plan must leave room. "Departs n" is departure n of the plan.
- A second reader that saw neither this list nor the plan made a list of its own; 27 entries here come from it.

## The owner's yes of 2026-12-28

As the coordinator passed it on:

- Export is rebuilt inside the running app; nothing is taken out up front, and the old app log keeps working.
- All specs on `main` stay green the whole time, scenario texts and checks unchanged; helper changes are listed.
- The architecture rules run at every step; new ones come, each with a planted breach.
- The old log's code goes last, piece by piece: Export's first, the other features' one by one, then the log.
- Each step can go to `main` alone or be thrown away; the user notices nothing.

## UX decisions

| Source | What it demands of Export | Secured by | Plan |
| --- | --- | --- | --- |
| D-11 | `\##` in a title keeps its backslash through export and import | `RoundTripProperties` with generated titles such as `\#`; `WritingMarkdownSpecs` for `\##` in a note; none for `\##` in a title | Kept |
| D-16, D-24 | The principles; nothing happens behind the user's back | none | Kept |
| D-30 | Own components, no library | none | Kept |
| D-31, D-32, D-33 | The app's own calm look, from semantic tokens only | grep of ADR-064 | Kept |
| D-43 | Holds at 200 % text size | none for the sheet | Kept |
| D-45, D-57 | Item, note, branch; Focus, never zoom | `NameRules` in part | Kept |
| D-46, D-47, D-48, D-49 | Sketch before new UI, UX checks before the merge | none | Kept: nothing visible is new |
| D-53, D-58, D-59 | Actions open from ⋯ on the row, in one fixed order | `OpeningTheItemMenuSpecs` | Kept |
| D-66 | An open menu covers 📥, one menu at a time | none for Export | Kept |
| D-67 | Example content is thoughts, not tasks | none | Kept |
| D-68 | The inbox has the full item menu | `ExportingSpecs`; More › Inbox not built | Kept |
| D-70 | Titles hold Markdown; Open link stands after Focus, before Export | `OpeningTheItemMenuSpecs`, `MovingInTheItemMenuSpecs` | Kept |
| D-77, D-151 | Rows inside Focus act as in the outline; the page stays | `ExportingSpecs`, `ClosingTheExportSheetScreenSpecs` | Kept |
| D-79 | Collapsed is only a view, so the whole branch goes out | `ExportingSpecs` | Kept |
| D-80 | No sheet hides a message | `ShowingTheExportMessageSpecs` in the state; none on screen | Kept |
| D-85 | An export shows in the thought's history | none | Not built |
| D-87, D-88 | No sheet over capturing, dragging or sorting | none for Export | Kept |
| D-91 | The first tap selects the row, which then shows ⋯ | `KeyboardNavigationSpecs` | Kept |
| D-94, D-100 | Leaving a title saves it, an empty new line disappears, before the menu opens | `OpeningTheItemMenuSpecs` for the title | Kept |
| D-122, D-179 | No Export in More; a tree's export in More › Trees | none | Kept; the tree: not built |
| D-123 | While feedback is on, each menu and sheet ends with its line | none | Not built |
| D-126 | An export may count as a copy for the reminder | none | Not built |
| D-128 | A failed save is a passing message at the top, calm | `ShowingTheExportMessageSpecs`, `ExportingScreenSpecs` | Kept |
| D-131 | Back closes the sheet and returns to place, scroll and selection | `ClosingTheExportSheetSpecs`, `ClosingTheExportSheetScreenSpecs`; scroll: none | Kept |
| D-132, D-133 | Own Back on iPhone; layout mirrors in right-to-left | grep of ADR-033 for CSS | Not built |
| D-135 | The tutorial says that a readable export is not encrypted and the app warns | none | Not built |
| D-140 | User texts say thought | `ReadingTheTutorialSpecs`; the sheet: none | Kept |
| D-143, D-197 | Lesson 4 teaches ⋯ › Export… in its approved wording | `ReadingTheTutorialSpecs` | Kept |
| D-146 | Plain language; later Easy variants as resource sets | none | Kept; variants not built |
| D-148, D-158, D-159, D-160, D-161 | No "honest", German forms, no "I" or "we", calm tone, fixed German terms | none | Kept: no text changes |
| D-162 | "…" after a label with a further step; the title in quotation marks | none for the label | Kept |
| D-163 | Sheets close with ✕, spoken "Close" | `ClosingTheExportSheetScreenSpecs` | Kept |
| D-166 | Focus's own ⋯ holds Export… | none | Not built |
| D-167 | Export… stands in the item menu, before Import… | `OpeningTheItemMenuSpecs` | Kept |
| D-180 (1) | The sheet names the thought and its number; last format preselected, marked | `OpeningTheExportSheetSpecs`, `ExportingScreenSpecs` | Kept; three formats not built |
| D-180 (2) | Full warning with a tick once per device, later one line; the button confirms | `ConfirmingTheWarningSpecs`, `OpeningTheExportSheetSpecs`, `ExportingScreenSpecs` | Kept |
| D-180 (2) | ✕, Escape and Back close the sheet and do nothing else | `ClosingTheExportSheetSpecs`, `ClosingTheExportSheetScreenSpecs` | Kept |
| D-180 (3) | The message names the file, marked UNENCRYPTED; no Undo | `ShowingTheExportMessageSpecs`, `NamingTheFileSpecs` | Kept |
| D-181, D-189 | Export before a format change; "Make a copy first" | none | Not built |
| D-182 | A branch offers readable formats only | none | Kept |
| D-183, D-184 | This tree… holds Export…; history shows exports | none | Not built |
| D-185 | Headings in notes as bold lines; links to thoughts as text | `WritingMarkdownSpecs`, `ExportingSpecs` | Kept |
| D-198 | Rows use the full width; the sheet keeps the reading width of the sketch | none | Kept |
| D-200, D-201 | Icons of one set; the popover's surface; entries a touch target high | `OpeningTheItemMenuScreenSpecs` in part | Kept |
| D-202 | ⋯, Shift+F10 also while editing; rows in Focus have ⋯ | `OpeningTheItemMenuSpecs`, `ExportingScreenSpecs`, `ExportingSpecs` | Kept |
| D-203 | The sheet has its own history entry, as the capture sheet; a reload never opens it | `ClosingTheExportSheetScreenSpecs`; reload: none for Export | Kept |
| D-204 (1) | "Export…" and "Import…" read alike | none | Kept |
| D-204 (8) | An ordinary download on every device | `ExportingScreenSpecs`, Chromium only | Kept |
| D-205 (4) | Each action with who, area, action, cause and part; events and messages by kind; never a title | `LoggingAnExportSpecs`, `LoggingAnExportScreenSpecs`, `AppLogPrivacyProperties` | Kept to the letter: the same words, order, causes and parts, now through an announcement |
| D-206 | An unavailable command is left out of a menu, greyed as a button | `ExportingScreenSpecs` for the button | Kept: Export is always available |
| D-207 | Message goes at the next action; late save; second tap on What this means | `ShowingTheExportMessageSpecs`, `ConfirmingTheWarningSpecs`, `LoggingAnExportSpecs` | Kept |

## Open with the owner, today's behaviour kept, no spec

| What the app does | Decisions |
| --- | --- |
| `user.export.save` is logged although the warning is not ticked and nothing is saved | D-205 (4): each action has a line, a tap that nothing took is logged as without effect. D-180 (2): the button confirms, so it does nothing before the tick. The sheet knows the state when the tap comes, so an announcement could carry it and the listener could tell the two apart. A second fast tap on save, after the first closed the sheet, writes the same line once more and saves nothing; it belongs to the same question |
| A tap beside the sheet closes it | D-180: ✕, Escape and Back close it "as with the capture sheet"; D-203 closes that one by tapping outside too; D-204 (2): such a tap does nothing for the import sheet. It belongs to the shared `SheetFrame` and to the queue entry "A delayed tap closes a sheet that has just opened", not to this work |

## Found beside the plan, nothing decided

- The message also vanishes from the screen after 4 s (`--message-time` in `tokens.css`, shared by all messages); D-207 (1) names only the next action. The rebuild keeps both.
- "Couldn't save the file" does not say that the thoughts are safe or what to do, as D-128 asks.
- The German warning says "du" ("wo nur du hinkommst"); D-158 keeps "du" for the tutorial and what is the user's own.
- "First export on this device" is worked out from the tree's log; with several trees that is no longer the device.

## ADRs

| Source | What it demands of Export | Secured by | Plan |
| --- | --- | --- | --- |
| ADR-001 | Blazor, no JavaScript framework | none | Kept |
| ADR-002, ADR-016, ADR-017 | `item.exported` is an immutable stored event with a fixed name, read by every later version | `ExportingSpecs` (Domain), `EventConstructionRules` | Kept: the event stays in Domain; departs 1 |
| ADR-013 | The sheet is device state, never an event | none | Kept |
| ADR-019 | Readable only after a confirmed warning, never by default, file marked, no history | `ConfirmingTheWarningSpecs`, `NamingTheFileSpecs` | Kept |
| ADR-027 | Domain rules in Domain; no Contracts for readable formats | `TypeDependencyRules`, `ProjectReferenceRules` | Kept |
| ADR-029 | Text is normalised before it is written | none for the file | Kept |
| ADR-030 | No telemetry, no third-party request | `SecurityHeaderRules` | Kept |
| ADR-031, ADR-074 | Unfinished features hide behind release flags | none | Kept: each step is complete |
| ADR-032 | Every text in resource files, English and German | `ResourceTextRules` | Kept |
| ADR-033 | Keyboard, names, live region, logical CSS, test ids from the catalogue | `ExportingScreenSpecs`, `ClosingTheExportSheetScreenSpecs`, grep; `LoggingAnExportScreenSpecs` for the ids in the log | Kept: `TestIds.All()` collects the features' ids, which `PartWords` needs |
| ADR-034, ADR-039 | Time, ids and waiting only through the replaceable providers | banned APIs, `ConcurrencyRules` | Kept |
| ADR-035, ADR-099 | Specs and gates are protected; changes listed for the owner | CODEOWNERS | Kept; the owner reviews the changed gate, step 2 |
| ADR-041 | Use case and state in Client.App; no component can bypass the confirmation | `ConfirmingTheWarningSpecs` | Kept |
| ADR-042 | The download behind an interface with a fake; interop only in `Adapters` | `TypeDependencyRules` | Kept; departs 1 |
| ADR-045 | No policy change for the download | `SecurityHeaderRules`, `ExportingScreenSpecs` | Kept |
| ADR-049, ADR-050 | No dependency without an approved licence | licence check | Kept: none is new |
| ADR-051 | Fixed words and numbers only in the log | `LogWordRules`, `LogLineRules`, `AppLogPrivacyProperties` | Kept; the rule covers announced names too, step 2 |
| ADR-052 | Titles are untrusted; readers of files reach no use case | `NamingTheFileSpecs`, `Readers_of_untrusted_files_use_no_use_case` | Kept; the list follows the move |
| ADR-053 | UI → application → Domain; no ceremony per use case | `TypeDependencyRules`; ceremony: none | Kept |
| ADR-054 | Six projects; feature folders with the same names in each | `ProjectReferenceRules`; folder names: none | Kept |
| ADR-059, ADR-067, ADR-078 | The export event has its own action, is no change and is not undone; the last format is preselected | `ExportingSpecs` (Domain), `ExportPointProperties`, `OpeningTheExportSheetSpecs`; undo not built | Kept |
| ADR-063, ADR-065 | The terms | `NameRules` in part | Kept |
| ADR-064, ADR-093, ADR-094 | Sketch, tokens, screenshots and preview link | `ExportScreenshotSpecs` | Kept |
| ADR-066 | The inbox exports like any branch | `ExportingSpecs` | Kept |
| ADR-068 | Templates stay out of Markdown and OPML | none | Not built |
| ADR-070 | A feedback line at the end of each sheet and menu | none | Not built |
| ADR-071 | No AI | grep | Kept |
| ADR-072, ADR-101 | Headings, nested lists, the marks of the two documents, no ids | `WritingMarkdownSpecs`, `WritingOpmlSpecs`, `RoundTripProperties` | Kept |
| ADR-075 | xUnit v2 and LambdaTale | `TestToolchainRules` | Kept |
| ADR-076 | No loading of code at run time | none | Kept: the list of features is compiled in |
| ADR-077, ADR-082, ADR-083, ADR-084 | Relation notes, tags and types in JSON and Obsidian | none | Not built |
| ADR-080 | Export of a branch from ⋯ and from Focus, in every format | `ExportingSpecs`, `ExportingScreenSpecs` | Kept; Focus's own ⋯ and further formats not built |
| ADR-085 | The update flow exports every tree | none | Not built |
| ADR-087 | A changed bound reaches the export once the owner has set it | none | Not built |
| ADR-088 | A stored event counts as saved only when the store has it | none | Not built (slice 2) |
| ADR-089 | No title in printed output | `PrintingAnExportSpecs`, `PrintingRules` | Kept |
| ADR-091 | Archived thoughts are left out | none | Not built |
| ADR-095 (Proposed) | New lessons reach an existing tutorial | none | Not built |
| ADR-097, ADR-098, ADR-100 | Design note, reviewer, one note per pull request | `DesignNoteRules` for the length | Kept: each step has its own note or says why none |
| ADR-103 (Proposed, yields to the draft) | No feature knows another or the log; one list; places filled by name; commands only decide, side effects in listeners | none | Followed, except departs 1, 3 and 4 |
| ADR-104 (Proposed, yields to the draft) | Fluxor holds the app state | none | Departs 2 |

## AGENTS.md, architecture and the draft

| Source | What it demands of Export | Secured by | Plan |
| --- | --- | --- | --- |
| Draft, "The goal" (owner, 2026-12-27) | New files in its folder and one line in the list; deleting both leaves an app that passes its specs | none | Departs 1 |
| Draft, "The way there" (owner, 2026-12-27) | A new core beside the app, in a project of its own | none | Replaced by the owner's yes of 2026-12-28 to rebuilding inside the app |
| Draft, "The cross-cutting concerns" | The menu hands over the item; Export puts out "a sheet is wanted, called export"; message and log hear events and know no feature | none | Followed: by name, through `Announcements`; the item from the menu; departs 7 for the message's form |
| Draft, "Rules that follow" 2 | Each state has one owner, and only the owner changes it | none | Followed: `ExportDraft` owns format and warning, the core which sheet is open |
| Draft, "The states" | Side effects happen in listeners and sagas alone | none | Departs 3 |
| Draft, "The four contributions" | A command says how many items it can handle and whether it is available | none | Departs 4 |
| Draft, "Smart and dumb components" (owner, 2026-12-26) | A feature has as a rule one smart component, below it dumb ones; marked by Fluxor's base class | none | One smart component: the sheet; the marker waits for Fluxor, departs 2 |
| Draft, "Architecture tests" (owner, 2026-12-26) | No feature knows another; an unmarked component fetches nothing; a state only calculates | none | The first: the border rules; the others wait for Fluxor, departs 2 |
| Draft, "The way there" (owner, 2026-12-27) | Measured from the start; the first slice is looked at before anything is built on it | none | Followed, after step 6 |
| Draft, "Library" (owner, 2026-12-26) | Fluxor for the app store | none | Departs 2 |
| Architecture section 8, App log (owner, 2026-12-25) | Each feature owns the lines it logs; the log's folder refers to no feature | `TypeDependencyRules` | Kept: Export owns the names, the log's folder knows only `Announcements` |
| Architecture section 8, accessibility | Usable at 320 px without sideways scrolling, with reduced motion | none for the sheet | Kept |
| Architecture section 8, tests | End-to-end scenario 6; readable files stored per release | none | Not built |
| Architecture section 10, U3, PF2, PF5, PF6 | A confirmed warning; fast answers, download budget, linear growth | `ConfirmingTheWarningSpecs`; the budgets do not cover Export | Kept, step 2 measures |
| Architecture section 10, M4 (docs branch) | A feature changes only the list of features | none | Departs 1 |
| Draft, "The parts" | Reading and writing Markdown files knows no feature | `Readers_of_untrusted_files_use_no_use_case` | Kept: step 1 |
| Handover (owner, 2026-12-27) | The log is a listener: one line per event, it calculates nothing, no feature knows it | none | Followed; departs 5 where D-205 says more |
| Handover (owner, 2026-12-27) | A hook before the edit, a hook before "done" and the branch check stop an agent that changes files outside the feature | none | Departs 6 |
| Handover (owner, 2026-12-27) | First slice: writing and importing events, then the owner decides | none | Replaced by the yes of 2026-12-28 |
| Handover (owner, 2026-12-27) | A state is named after what it remembers; a name with "and" is two states; a feature introduces itself as `ImportFeature` | none | Followed: `ExportFeature` |
| AGENTS.md 4b, new command | The feature hands its line to `FeatureLog`, before any await | `LogLineRules` | Changes with the gate in step 2, reviewed by the owner: announce, before any await |
| AGENTS.md 4, new rule | A planted breach that passes the rule's own selection of files | none | Kept |
| AGENTS.md 4, reusable setup | No domain term in listed harness files | `ReusableSetupRules` | Kept: feature names stand in `eng/` lists |
| AGENTS.md 4, tutorial | Lines for a changed feature, or one line why none | none | Kept: the user can do nothing new |
| AGENTS.md 4, measuring | Cost of what records the app is measured against `main` | none | Kept, step 2 |
| AGENTS.md 4b, abstractions | Nothing that the change does not need; the known solution first | none | Tension, named in the plan |
| AGENTS.md 4b, closed records | `private protected`, a visitor from four cases on | `StateSwitchRules`, `VisitorRules` | Kept |
| AGENTS.md 4b, components, literals, sizes, focus | Markup only in `.razor`; no literal twice; 400 lines; one focus helper | `ComponentRules`, `MagicStringRules`, `SizeRules` | Kept |

## Where Export is named outside its folders, 2026-12-28

Found by moving `Export/Formats` aside in a throwaway clone, deleting `Export/` and searching for its types.

| Place | Files |
| --- | --- |
| Client.App `Outline/` | `OutlineScreen`, `ScreenState`, `Browsing`, `ItemMenu`, `ItemMenuEntry`, `IItemMenuEntryVisitor`, `IScreenMessageVisitor`, `MessageLines` |
| Client.App `Outline/`, stored event only | `TreeInMemory`, `TreeLines` |
| Client `Outline/` | `OutlinePage.razor` and `.razor.cs`, `MessageArea`, `ItemMenuPopover`, `ItemMenuEntryLook`, `BarIcon`, `BarIconShape`, `Drawings`, `OutlineTexts` with both `.resx`, `TutorialTexts` (the lesson's text) |
| Client, other | `Program`, `TestIds`, `_Imports.razor`, `Adapters/ReadableFiles` with `wwwroot/js/readable-files.js` |
| Domain | `Export/`, `Projector`, `Projection`, `OutlineCommands` |
| `eng/` | `logged-commands.txt`, `log-areas.txt`, `untrusted-readers.txt`; no style names Export |
| Users of `Export/Formats` | Client.App `Import` (15 files), `Focus` (4), `Outline` (3), Client `Adapters` (2), `Import` (1) |
| Scenarios of other features | `OpeningTheItemMenuSpecs`, `MovingInTheItemMenuSpecs` (expect "Export" in the menu), `LoggingActionsSpecs` (Back from the export), `ChoosingAFileSpecs` (a file waits for the export sheet), `ReadingTheTutorialSpecs` (exports the tutorial), `ImportRoundTripProperties`, `AppLogPrivacyProperties`; the reference model and Domain properties for the event |

Export itself uses, outside its folder and Domain: `Outline` (10 files), `Diagnostics` (2), `Capture`, `Focus` and `Formatting` (1 each).
