# Export with Fluxor: the draft, line by line

TL;DR: each statement of the owner's draft (`docs/reviews/2026-12-26-client-architecture-draft.md`, state f0d74cf; on `main`, everything from line 332 on stands 30 lines lower), in its order, and where [the plan](2026-12-28-export-with-fluxor-plan.md) carries it out. "Something else" means that the statement is about another part or feature. One point waits for the owner: line 13, only about scenarios of other features.

"§" is a section of the plan, "step" and "piece" those of its section 4.

## The goal

| Line | Statement | Where |
| --- | --- | --- |
| 11 | A feature is new files in its folder and one line in the list | §4: from step 11 Export has its folder and line; complete in step 13 |
| 12 | A change of the core comes first, on its own, and says why | Steps 1 to 10 come before the feature |
| 13 | Delete folder and line, the rest builds and passes its specs | Step 13. The code follows; 13 scenarios and two securing test classes name Export: [proposal](../design/2026-12-29-scenarios-that-name-a-feature.md) |
| 14 | It needs a check, not a sentence | Step 10 |
| 28 | The check blocks; it stands beside the warning signs of ADR-097 | Step 10; the ADR is the owner's |
| 29 | To settle: how a pull request says that it changes the core | Step 10, a proposal |
| 30 | It holds from the first feature, not for old code | Step 10, before Export is on the list; old files that name Export may only lose lines |

## The flow

| Line | Statement | Where |
| --- | --- | --- |
| 34 | Command → events → states → display → components | §1 |
| 37 | A command is a wish and can be refused | §1, Save |
| 38 | An event is a fact | §1, all events are named in the past |
| 39 | A side effect's outcome comes back as an event | §1, `FileSaved`, `FileNotSaved` |
| 40 | An action is one use of a command | §1, "the user's own action" |
| 41 | A command puts out events only; tree events and app events side by side | §1, `RecordExport` |
| 42 | An app event is named after what happened | §1 |
| 43 | The tree store passes on whether an event is this device's own | Step 7: it goes with the events; only own ones exist until sync |
| 44 | A tree event brings the tree it led to | Step 7 |

## The parts

| Line | Statement | Where |
| --- | --- | --- |
| 50 | A command says how many items it handles and whether it is available | §1 Open; step 8 |
| 51 | Exactly one owner per state | §2, table |
| 52 | A listener hears events, has side effects, may start commands | §1 Save; §3 the log |
| 53 | A saga waits between several steps | §1: a listener is enough; line 267 names the import as the only saga |
| 54 | A skill has no state and knows no feature | Step 9 |
| 55 | Display decides nothing | §1 Open |
| 56, 57, 61 | One smart component per feature, dumb ones below | §1 Open |
| 62 | A smart component decides nothing | §1: display shows, commands act |
| 63 | An outline's row is two components | Something else: the outline |
| 64 | A dumb component fetches only its texts | §1; checked from step 3 |
| 65 | The smart marker is `FluxorComponent` | §1 Open; checked from step 3 |
| 66 | The keyboard follows from the state; an open overlay has it and gives it back; the sheet itself takes it | §1 Open, §2 `Covered`; `SheetFrame` takes it today; Tab stays inside it (D-209) |
| 67 | A dumb component serves several features | §1: the dialog frame |

## Item, node, row; the four contributions

| Line | Statement | Where |
| --- | --- | --- |
| 71 | Item, node, row | Something else: Export shows no node; its number counts items |
| 75, 77, 79 | Whoever takes a contribution knows its form; commands go to menus | Step 8 |
| 80 to 82, 84 to 111 | Views, map, collapsed, decorations | Something else: Export contributes a command only |
| 113 to 118 | Shortcut in the text | Something else: writing |
| 120 to 135 | Multi-select, sorting | Something else: a feature of its own |
| 137 | The menu hands a command the items; order belongs to the bar | §1 Open; the menu keeps today's order |
| 139 | "All" ticks what shows | Something else: multi-select |
| 141 | Which items a command is about: one spot without a state | Step 8; "picked items" comes with multi-select |
| 143 | The command decides whether the branch comes along | §1: Export takes the branch, as today |
| 145 to 160 | The active line | Something else: writing |
| 162 | Where it comes from | Something else: background |

## Outline, active line, overlays, panes, history

| Line | Statement | Where |
| --- | --- | --- |
| 168, 169 | Outline, active line | Something else: not rebuilt here |
| 170 | Overlays: what is open over the page, in which order | §1, §2; menus and old sheets stay the screen's until rebuilt (line 328) |
| 170 | A sheet the user opens does not wait; one that arrives by itself does | Export's is opened by the user; the arriving one is Import's, §7 |
| 170 | An overlay gives the keyboard back | §2 |
| 171 | Panes | Something else: one pane today |
| 172 | Whoever has something open says so; History compares after each event, keeps the order | §1 Open, step 6 |
| 172 | Back puts out "back, for the top one"; whoever it is closes itself | §1 Close |
| 172 | One History | §2: new things in it from the start, old ones when rebuilt (line 328) |
| 174 | Comparison with VS Code | Something else: background |

## Forms and the small core

| Line | Statement | Where |
| --- | --- | --- |
| 178 | A form is known by its blanks, not by who fills it | §1: "a sheet is wanted", "done with the sheet", "work ended" |
| 180 to 186 | The small core | Steps 4, 7, 8: form of a command, tree store, which items; the rest is something else |
| 188 | A feature may talk to the core directly | §1: Export's commands and display read the tree |
| 192 to 200 | Forms of line, bar, multi-select, Move | Something else: not Export's |

## The stores and their slices

| Line | Statement | Where |
| --- | --- | --- |
| 204 to 208 | A slice belongs to one owner; each event goes to every slice | Fluxor, step 1 |
| 210 | Events that come meanwhile wait | §2, read in Fluxor's code |
| 212 | Components, log and others listen after the change; the store knows no feature | §2, §3, steps 1 and 2 |
| 214 | Tree store, close to `TreeInMemory`; saved only when the local store has it | §2, step 7; there is no local store yet |
| 215 | The app store listens to the tree store, never the other way round; Fluxor | Steps 1 and 7 |
| 215 | One state holds all panes | Something else: one pane today |
| 216 | Commands that change the tree wait for each other; tree event first | §1, `RecordExport` |
| 218 | "Device" is no store | Something else: persist |

## The states

| Line | Statement | Where |
| --- | --- | --- |
| 224 | Tree | §2 |
| 225 to 228, 231 | Outline, multi-select, settings, panes, active line | Something else |
| 229, 230 | Overlays, History | §1, steps 4 and 6 |
| 232 | Message: which one shows, wording is display, goes at the next action by itself | §1, step 1 |
| 233 | One state per feature that needs it | §1, chosen export |
| 235 | Slices and commands only calculate; side effects in listeners | §1 Save; checked from step 1 |
| 237 | What is worked out is no state | §2 `Covered`; §1 Display |
| 239 | Where a state belongs | §1: format and warning are Export's; the open sheet is Overlays' |

## The cross-cutting concerns

| Line | Statement | Where |
| --- | --- | --- |
| 243 | They know no feature, no feature knows them; both know events and the form of a command | §1, §3; checked from step 3 |
| 245 | A feature asks for no message and no log line | §1 Save, §3 |
| 246 | Export does not ask what is selected | §1 Open |
| 247 | "A sheet is wanted, called export" | §1 Open |
| 248 | General events have a place of their own; the rest stays in the feature | §1: the three forms are general, `FormatChosen` and the like are Export's |
| 250, 253 | Places filled by name; the dialog frame knows ✕ and Escape; Export registers a sheet and a command | §1 Open, steps 3, 4, 11 |
| 252 | A pane does not know what it shows | Something else: panes |
| 254 | Nodes offer no places | Something else: Export adds none |
| 255 | Only the start knows all features: one list | Step 3, `Features.cs`; tested without Export in step 13 |
| 256 | Known pattern | Something else: background |
| 257 | The price: a wrong name leaves a place empty | The specs of step 11 open the sheet by its place |
| 259 | Whether an unavailable command is hidden or greyed is the menu's rule | Step 8; Export is always available |
| 261 | Persist | Something else: a reload never opens the export sheet (D-203) |

## Rules, tests, paper

| Line | Statement | Where |
| --- | --- | --- |
| 265 | No feature knows another | Steps 9 to 13; known breaches listed from step 3 |
| 266 | One owner, named after what it remembers | §1, §2: chosen export, what the user chooses in the sheet |
| 267 | A state starts no command; a listener before a saga | §1 Save |
| 268 | What can be worked out is no state | §1 Display, with its cache; hence D-208 in step 11 |
| 274 to 276 | The three architecture tests, each with a planted breach | Steps 1 and 3; "starts without any one feature" for Export in step 13 |
| 278 | Known breaches in a list that only gets shorter | Step 3 |
| 282, 283, 285 | Writing, formatting, importing | Something else |
| 284 | The message sees the events of the user's own action | §1 Open, step 1 |

## Known solutions, Fluxor

| Line | Statement | Where |
| --- | --- | --- |
| 289 to 291, 293 | Redux's words, ordinary C# in listeners | §1; background |
| 292 | How a saga is built | Something else: Import |
| 297 | Fluxor for the app store, the tree store our own | Step 1; §2 |
| 301 | It reports once per state; no component works from two states; an effect may read several | §2 "Two sources": one app state and the tree, drawn after the event |
| 302 | A forgotten attribute shows in the spec | Specs first, §4 |
| 303 | No full trimming | Step 1 changes nothing about trimming |
| 304 | Fluxor's words only where it asks for them | §1 uses the draft's words |
| 306 | Ours: tests, persist, words | Steps 1 and 3 |
| 308 | The display has to cache and work out only what changed | §1 Display, for Export's number; the rows are something else |

## The way there

| Line | Statement | Where |
| --- | --- | --- |
| 312, 315 to 317, 320 | A new core beside the app, in a project of its own, built without seeing the old code | Something else: replaced by the owner's word of 2026-12-28 to rebuild inside the running app |
| 314 | Agents copy what they see | §4: old code of Export goes in the step that replaces it |
| 318 | The first slice is looked at closely before anything is built on it | §4: the stop after B; §7: after step 13, before Import |
| 319 | Nothing new in the old part; the list of the old only gets shorter | Step 3, known breaches |
| 322 to 327 | Writing and importing events first | Something else: the owner starts with Export (2026-12-28) |
| 328 | Shared parts are built only as far as needed; both ways stand side by side; how they meet is settled in the note | §2 |
| 329 | Measured from the start | §8, last line |
| 330 | What the decision looks at | §8, last line |
| 331 | Decisions and specs hold | §4: all scenarios unchanged; step 13 asks about 13 |
| 335 | Rejected: a shared layer under the features | Not used |

## Open

| Line | Statement | Where |
| --- | --- | --- |
| 343, 344 | Ticking, the pile of pages | Something else |
| 348 | Tell after the event, report only what the user did | §2: components draw after the event |
| 349 | "End the writing, then do it" cannot be said in one go | §2: old code ends the writing before the menu opens, as today |
| 350 | Not tried: phone, on-screen keyboard, Back button | Piece B for Back in the browser and in the preview; §8 |
| 354 | The split row | Something else: the outline |
| 355 | The download with Fluxor, only to know | §5 step 1; §8, last line |
| 361 | When a component may use several states | §2 "Two sources"; settled with ADR-103 before step 1 |
| 359 | A command may read the log as well as the tree | Step 7; undo itself is something else |
| 362 to 365 | Node, collapsed, views, note editor | Something else |
| 360 | The log listens; `AGENTS.md` 4b still has features hand over lines | §3; settled with ADR-103 before step 1, `AGENTS.md` 4b before step 4 |
| 366 | Names | §1 uses them; overlays is decided |
