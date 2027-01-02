# Next work

The queue of work items in order; its markers (below) say which item is next. Items have no numbers; refer to an item by its bold title in quotes (owner, 2026-12-06). It only orders the work and points to where it is decided: the step order in
`docs/architecture.md` section 9 ("Release 1 scope", decision 7, "Order of foundation work"), the open findings in `docs/reviews/`, the open
decisions in `docs/architecture.md` section 9. When an item is done, remove it; add new work you find, with its source
(AGENTS.md section 4).

Two queues (owner, 2026-12-12; cards A, G and I of `docs/reviews/2026-12-12-feature-list.md`):

- The main queue is one list in order. Each item carries one marker after its title:
  - `task`: work for one worker session; "next" is the first `task` item.
  - `decision`: the owner decides, no worker starts; the coordinator puts it to the owner as a card. It names the
    items it blocks as "blocks: <item titles>", or "blocks: nothing" (owner, 2026-12-12). A worker that stops for an owner decision keeps its item and marks it `decision`.
  - `waiting: <trigger>`: skipped until its trigger has happened, mostly a feature that is merged; then it becomes `task` or `decision`.
- Foundation first (owner, 2026-12-30): new features and additions to existing ones wait until "The client framework, in small slices" is done, also
  where their marker names another trigger; fixes of existing behaviour go on.
- The device queue holds the checks that need a real device, most of them an iPhone or iPad; it is worked on only when the owner says that device is at hand.

One pull request per item from `main`. The three preview slots of the
Free plan limit the work in progress: read-only jobs (no push) run at any time; a job that will open a pull request
with a preview starts only if a slot is free by the time it pushes; merging frees a slot, starting does not (owner,
2026-12-06).

## Main queue

- **Third slice: the sheet of Export** · `decision` · blocks: "The client framework, in small slices" (the owner decides each next slice; ADR-104,
  ADR-106): Fluxor keeps the sheet's state too, changed by app events. Measure the first download again with
  `Fluxor.Blazor.Web`, then bring the 171 KiB in the reasons of ADR-104 up to date (owner, 2026-12-31: not before). To reuse from draft #100 (`claude/export-with-fluxor`): a new store
  in each run of the spec host (`AppStoreInEachRun`, `SpecRun.Part`); what happens when a listener fails (`Listener`, `WaitingListener`,
  `ListenerErrors`, `ShowingAListenersErrorSpecs`); a change arrives together with the changed tree (`HearingAChangedTreeSpecs`; no spec on
  `main` shows it); the checks on components (`SmartComponent`, `AppStoreRules`) and on names (`FeatureNameRules`); the app without one of
  its features (`StartingWithoutAFeatureSpecs`, `PlantedNeighbour`, `PlantedSheet`). Found building the Fluxor slice (2026-12-31): the
  order in `TreeInMemory.Keep`, first the tree and then the event log, can be swapped without a red spec; `FeatureStateRules` checks that a
  rule handed to `Keep` is pure, but not the state it asks: in Client.App no ban on I/O holds, as it does in Domain; without its line in
  the list of features, the app does not start, because the outline asks for Export's state (M5).
- **The form of a command** · `waiting: "Third slice: the sheet of Export"` · blocks: "The client framework, in small slices" (owner, 2027-01-02:
  the slice right after the sheet, with a second command, and a plan the owner sees first; M4, M5; ADR-105, D-206; glossary, "Command"):
  a command brings its name, its text and icon, whether it can be done with these items, and what it does, in place of today's pieces in the
  screen state, the log lines, the menu, the texts and the test ids. Its contract lies in `Framework.Contracts` (owner, 2026-12-30); the text
  stays in Client, which alone has languages. Sources: `docs/reviews/2026-12-26-client-architecture-draft.md` and draft #100 (`IItemCommand`,
  `OfferedLook`), which built it for Export alone. To settle in the plan: which second command (Import opens its picker during the tap, Focus
  hands over the scroll position, Open link is a link); how keys belong to it; how old and new commands stand side by side; what happens when
  one is refused. Until then the whole menu of an item fails without Export's line in the list of features.
- **Tab stays inside the open export sheet** · `waiting: "Third slice: the sheet of Export"` (owner, 2026-12-28): decided with draft #100 and
  built only there; its row D-209 stands only on `claude/export-with-fluxor` and comes to `docs/ux-concept.md` with this item. Found by the
  third slice's worker, 2027-01-02.
- **Types named after the graph** · `decision` · blocks: nothing (coordinator's suggestion, 2026-12-31; the owner does not know yet): `TreeBuilder`
  as `GraphBuilder`; `Projector` apart into the event log and what builds the graph; `Tree` also holds the tree's name, its inbox and whether it
  is archived, so it is more than a rename.
- **The check on the graph also sees copied constants and type arguments of interfaces** · `task` (found building the check, 2026-12-31, and by the
  review of #111; ADR-109): `The_graph_knows_no_feature` misses two uses of a feature when a type of `Graph` uses nothing else of it. The compiler copies a
  constant or an enum value; the log has a check of its source files for this. And a feature's type that is only the type argument of an
  implemented interface (`class X : IMarker<ItemExported>`, no member names it) is not seen.
- **The client framework, in small slices** · `decision` · blocks: every item that waits for it (owner, 2026-12-30;
  `docs/architecture.md` section 5; ADR-105, ADR-106; `docs/reviews/2026-12-26-client-architecture-draft.md`): build a
  small slice, step back, look at what was learned, then the next. Done when an old feature is rebuilt on the framework
  with all its specs green. Building stops when more is built than this feature needs, or when a mistake repeats. The
  first slice is merged (#104, 2026-12-31): Export gets its domain events through a contract. The second is
  merged (#108, 2026-12-31; ADR-104, `docs/design/2026-12-31-fluxor-keeps-exports.md`): Fluxor keeps what Export works out from them. Export cannot be taken out yet, because the projection, the log lines and the outline still name it
  (M5, M8). The owner decides each next slice. An
  event the core does not name counts as unknown today, and changing that touches the reference model (ADR-035). The checks for M4 to M9
  come with the slices. For M4, what every feature changes today has to give way: the test ids go into
  each feature's folder (owner, 2026-12-30), the styles are "Split `app.css` by feature", and the
  tutorial's lines and the adapter of a browser interface that only one feature needs, with its line in `Program`, are
  open.
  No library covers what Fluxor and Blazor don't; the patterns to look at when a contract is shaped are in
  `docs/reviews/2026-12-30-search-for-a-ready-made-framework.md`. Open for the owner when the first state is saved: our
  own code or Fluxor.Persist (same report, last section).
  Still to settle, from the review of the first slice (`docs/reviews/2026-12-31-export-domain-events.md`; that the framework keeps
  the state and that a failing feature costs the others no event is settled by ADR-104): a state per tree, since Fluxor keeps one per type (before
  the second tree); that the contract between the tree and the framework (`IEventLogFollower`) leaves `Framework.Contracts` once the tree
  has a folder of its own in the client, not only `Graph` in Domain (ADR-104, ADR-105). Before the tree is kept in the local
  store: how a feature's state gets the older events at the start, when the tree begins from a snapshot and replays
  only the newer ones.
- **Take the rest of the architecture draft into ADRs** · `waiting: each part's slice, named below` (owner, 2027-01-02: take over as much as is
  reasonable; `docs/reviews/2026-12-26-client-architecture-draft.md`): a draft binds nobody, so
  each slice brings the rules it needs as a proposed ADR, and the coordinator removes the line here. An ADR that is rewritten is compared
  with its old version first, and the owner sees what dropped out.
  - with "The form of a command": a command only decides and its output is events; it is handed its items; commands that change the tree
    wait for each other; tree events are saved before app events ("The flow", "The stores and their slices", "Order"); places and the
    list of features ("The cross-cutting concerns")
  - when Import is rebuilt: listeners and sagas, side effects only there, one saga with named steps and a run number; the old rule "one
    effect per step" needs a new wording, since features no longer touch Fluxor's effects (ADR-104)
  - when the message and the app log are rebuilt: they hear events and no feature knows them
  - when the outline is rebuilt: a row is a thin smart shell and a dumb inside, decorations, views, "item, node, row", the cached display,
    the keyboard as part of the state
  - with the second pane or "Tablet and desktop: three columns": panes, overlays and History (Back)
  - with "Slice 2: keep the tree on the device (local store)": storing the screen's state (persist)
  - with the first map: a second layout beside the outline (ADR-106)
  - with the check for M4: a pull request with a feature changes no file outside its folder
- **What the user sees when a feature fails** · `waiting: the first feature after Export whose state shows something the user relies on, such as tags` (owner,
  2026-12-31, with ADR-104): in the Fluxor slice the action goes on, the feature stands still, and the error is only in the browser's console and the
  app log. Draft #100 showed Blazor's error bar. The owner decides before that feature is built.
- **Split `app.css` by feature** · `waiting: the first feature on the framework with styles of its own` (owner, 2026-12-30, for the first slice
  that shows something; the sheet of Export uses only shared styles, so it waits on: coordinator, 2027-01-02; M4
  and M5 in `docs/architecture.md` section 10); then `decision`. The trial says it can be split:
  `docs/spikes/2026-12-30-app-css-by-feature.md`, "Consequences and risks"; its code is on `claude/spike-css-by-feature`.
  The options: a plain `.css` file per feature that the build joins, Blazor's CSS isolation, or SCSS with one line per
  feature in a shared list (looked up on 2026-12-30, not tried; the licence of a compiler is not checked, ADR-050).
  `AGENTS.md` section 4b ("one `app.css`, no CSS isolation") holds until then.
- **A check keeps the framework's contracts pure** · `task` (owner,
  2026-12-30; M7 in `docs/architecture.md` section 10, ADR-105): no name of a feature and no code that does something.
- **How a large outline is drawn, and the bounds of an import** · `decision` · blocks: nothing (owner, 2026-12-22; D-204, D-180): level by level, in portions from top to bottom, or only the rows near the screen; the import was measured on the owner's phone with the app log (D-205): `docs/spikes/2026-12-25-first-app-log-from-a-phone.md`, with what it means for each option in "What this means for the open options"; a simpler row is left out (owner, 2026-12-25). It applies to every large tree, not only to imports. Every import arrives fully collapsed (owner, 2026-12-23; D-204), which removes most of the drawing at import; what remains are "Expand all" and a thought with thousands directly inside. Earlier results, one of them on a real device without times: `docs/spikes/2026-12-22-large-outline-drawing.md`, tables 1, 5 and 6. The bounds are provisional until then: 20 MB and 50,000 thoughts (`DocumentBounds`), 100 levels (`Depth.Deepest`); once the owner has set them, the export respects them too, and what it says over a bound needs a frame (owner, 2026-12-22). The files for the phone: `eng/phone-measurement/import_files.py`. How many levels the outline takes is decided here too; note (owner, 2026-12-22): rather allow many more than the provisional 100 and work with the way they are drawn (only the rows near the screen, rows not nested in each other, loading on demand). To find out first: where the crash of table 4 comes from (nested components, nested elements or our own recursion) and what a phone can take. A sketch comes before anything is built. Measured on the phone with the architecture spike, which draws every row (2026-12-28): with 3,000 thoughts, opening and coming back from the map take over a second in Chrome and Firefox; `docs/spikes/2026-12-27-pile.md` on the branch `claude/spike-pile`, section 6. Still to measure on the phone: "Expand all" of a large outline and scrolling through it (goal 6, PF1, PF2; owner, 2026-12-22), files of 20 MB, and 100 levels. How deep levels look is "How deeply nested thoughts are shown".
- **How deeply nested thoughts are shown** · `decision` · blocks: nothing (owner, 2026-12-23, a screenshot from the phone of `deep-150-levels.opml` in the preview of #92; D-198, ADR-064): each level moves in by one fixed step (`--indent-step`) without a limit, so on the phone titles wrap to one or two letters a line from about level 14, the page scrolls sideways and the dividers end halfway. That breaks D-198 (dividers across the full width) and `docs/architecture.md` section 8 (usable at 320 pixels width without horizontal scrolling). It comes from the outline, not from the import; Focus on a deep thought helps meanwhile. Options for the sketch, none chosen: smaller steps from a certain level on; a left edge that moves along, with the levels above as a path; a view that moves sideways or into a branch at depth (owner's note, 2026-12-22); sideways scrolling with a minimum title width, which breaks the rule of section 8. The sketch considers deep lists in notes too, which get too narrow on a phone after about 13 levels and stay as they are for the time being (owner, 2026-12-22; frame 15f of `docs/ux/sketches/export-import-first-step.html`). How the rows are drawn, how many levels are allowed, and the owner's direction on that, are in "How a large outline is drawn, and the bounds of an import".
- **An older message may stay after a tap that does nothing** · `task` (found while the scenarios of #103 were written,
  2026-12-30; read in the code, not tried): a tap on "Export unencrypted" before the tick, and Cancel of an import, seem
  to leave the export's message standing; D-207 (1) lets it go at the next action. First a scenario that shows it.
- **Left by the clean-code review of #104** · `waiting: the next clean-code review` (`docs/reviews/2026-12-31-clean-code-first-slice.md`; owner,
  2026-12-31: what is wrong is fixed at once, the rest waits here; that review ran before ADR-108, so this is the only large one that leaves an
  entry). Done with #106: C1, T1, T3, T6 to T10. Done with the Fluxor slice: D4, C2, C3, C5, C6, T5, the spec of D5
  and N2; of T2 three of the four loops (`FollowedExports`), of D1 the pair both fixtures built by hand (`FeaturesInSpecs`). D3 and N1 are in
  "Slice 2: keep the tree on the device (local store)", T4 in "Export specs that also pass without a sheet or an export". Left: who owns the
  life of a feature's state once a stored tree is opened (D5), D2 (the outline carries Export's state through), D6 (writing exports stays with
  the tree), the rest of D1 (the screen still gets the event log's follower and the state one by one) and of D7 (Export's
  file services stay in `Program`), the fourth loop of T2 (`CollectedClocks`), C4 (two constructors), T11 (a step text), N3 (count sign 10
  over all types together).
- **Left by the review of #108** · `waiting: the next clean-code review` (ADR-108; owner, 2026-12-31): the check that Fluxor started at
  once (`FeatureStates`) can be removed with all specs green; `FeatureStateRules` checks the form of the rule given to `Keep`, not what
  `After` does (see "Third slice: the sheet of Export"); "no full trimming" and "only the package `Fluxor` in Client.App" of ADR-104 have no
  check; after a failure a feature takes everything since then again and reports an error at every later event until it recovers, which can
  fill the app log.
- **Left by the review of #111** · `waiting: the next clean-code review` (ADR-108, ADR-109): `eng/graph-uses.txt` is not in `.github/CODEOWNERS`, so a
  new exception needs no owner's review; neither is `eng/untrusted-readers.txt`, which the owner decided on 2026-12-24
  (`docs/reviews/2026-12-24-readable-export-and-import.md`, card B). `A_use_of_a_feature_is_found_and_a_stale_line_too` stays green when
  `OutermostTypeOf(used)` becomes `used`, because no nested type is planted on the used side; the same test checks two behaviours.
- **Left by the review of #112** · `waiting: the next clean-code review` (ADR-108): the delegate `Place.Move` lies in `Graph`, but only the
  outline and Capture's line use it; in `Domain.Specs/Export/ExportingSpecs.cs` the helper calls
  `ItemExported.Of` directly, while the other specs of written events go through `WrittenEvents`, and another line writes out what `Log.Replay()`
  does; `Domain.Budgets/Export/ExportHistories.cs` finds the archive events by position (`EventsPerCycle - 1`), so that constant and
  `ItemNumber` of `ReferenceHistories` had to be opened up; in `MovingByOneStepSpecs`, there before, "moves 'Travel' up and 'Ideas' down"
  has two actions in one When. No spec checks which
  action an export belongs to (`ItemExported.Of` with another action id stays green; found by the coordinator, there before).
- **Shorten the paragraph on `bool` in AGENTS.md** · `task` (owner, 2026-12-31, card R2 of
  `docs/reviews/2026-12-31-clean-code-first-slice.md`): the rule and one example stay, the details go into the messages of `PrimitiveRules`,
  `StateSwitchRules` and `VisitorRules`, which have to say them first. Only this paragraph, and no new rule.
- **Export specs that also pass without a sheet or an export** · `task` (finding 8 of
  `docs/reviews/2026-12-31-export-domain-events.md`, and the same form found in two more classes): lines with `?.` before a `Should…` call in
  `OpeningTheExportSheetSpecs` and `ConfirmingTheWarningSpecs` check nothing when the value is missing. Make them
  fail then; the change to specs on `main` is listed in the pull request (ADR-099). Tried on the branch of #104,
  2026-12-31: with `!.` instead, all of them pass, so none hides a mistake there. An architecture rule with a planted
  breach finds the form from then on.
- **A delayed tap closes a sheet that has just opened** · `task` (owner, 2026-12-25; found in the app
  log of an import of 49,000 thoughts on the owner's phone): at the end of reading a large file the screen stands
  still (`docs/spikes/2026-12-25-first-app-log-from-a-phone.md`, tables 1 and 7). A tap made meanwhile is delivered once the import sheet is open, hits the area beside it and
  closes it at once; the file is dropped before anyone has seen the sheet, and to the user the progress band just
  vanishes. Reproduced twice out of twice in the preview of #95, headless Chromium slowed 4 times (coordinator,
  2026-12-25). A tap beside the import sheet does nothing: D-204 (2)
  (owner, 2026-12-25). A delayed tap can also change the answer about headings unseen, or hit
  Import or ✕ (third log of the owner, 2026-12-25; the answer reproduced in Chromium and Firefox), so the whole sheet
  has to be safe from it, for example by taking taps only a short time after it is on screen, while Escape and Back
  work at once. The time stamp of the touch cannot tell a delayed tap: Firefox stamps it on delivery. Check the other
  sheets and the menus, which open on the user's own tap, for the same; a tap beside the capture sheet closes it by
  decision (D-87, D-203). A UI spec taps while the screen stands still, on the place where the sheet will be, since no
  spec did so and only a real phone showed it (owner, 2026-12-25). With it, the app log names the chosen answer when
  the import starts. The standstill itself is "Prepare the import sheet in steps".
- **Prepare the import sheet in steps** · `task` (owner, 2026-12-25;
  `docs/spikes/2026-12-25-first-app-log-from-a-phone.md`, tables 1 and 6; D-204, ADR-039): after a large file is read,
  the screen stands still while `SheetMaker` prepares the sheet, because both answers to the headings question are
  planned in one block, and the text for "Keep as one note" is made there too; after the tap on Import the plan is
  made again in one block. Wanted: the progress band keeps moving and taps are answered, in pieces of the length the
  rest of the import has (`ImportSlices`). To settle in the work: whether both answers have to be ready before the
  sheet shows, since the sheet checks both against `DocumentBounds`. Measured again with the same files.
- **The AOT build works and is checked** · `task` (owner, 2026-12-25;
  `docs/spikes/2026-12-25-first-app-log-from-a-phone.md`, table 5 and "How the AOT build was made to work"; ADR-027,
  ADR-053): release 1 is built with AOT, but with the workload `wasm-tools` installed the publish leaves out
  `ThoughtTree.Domain.dll`, and the app does not start. Repair it without a reference from Client to Domain, which
  ADR-027 and ADR-053 forbid; if there is no other way, the worker stops for the owner. Once it is
  repaired, previews and the test site use it too (`docs/architecture.md` section 9, "Blazor AOT compilation and
  spike"), in the same pull request, so its own
  preview shows it on the phone. A preview that starts the app then shows a break, so whether a separate regular check
  is still needed is settled in the work. The specs stay on the quicker build at first. Measure how much longer a
  preview takes. Compare the compressed download with PF5; the runtime file grows several times over.
- **The keyboard import spec fails now and then** · `task` (found by the worker of #97, 2026-12-25; ADR-035): `ImportingScreenSpecs`,
  D-204 "The import works with the keyboard alone", waits in vain for the file picker, only in full runs, on `main`
  (609e0d1) too; the cause is unknown. A focus into the menu that comes late, or a picker script that loads some seconds
  late, gives the same picture when delayed on purpose; something left on the shared page is not ruled out. Find the
  cause, and whether a fast typist can meet it in the app, before changing the spec.
- **Dragging is ready when the outline is** · `task` (found by the worker of #97, 2026-12-25; on `main` too, seen only with
  `drag-gestures.js` delayed in Chromium): (1) when the outline is replaced while that script is still loading,
  `DragGestures` disposes a reference still in use and rendering crashes (`ObjectDisposedException`); (2) a hold before
  the script has loaded is ignored.
- **Holding a row while a title is being edited lifts it** · `task` (owner, 2026-12-25, seen in the app log of the
  owner's phone in the preview of #97; D-88): the hold is refused while a title is being edited, also with the keyboard
  hidden, and letting go counts as a tap that ends the editing and selects the held row. Wanted: the hold ends the
  editing and lifts the row, so it can be dragged at once. The inbox stays put.
- **When steps say one thing** · `task` (owner, 2026-12-25; card R2 of `docs/reviews/2026-12-25-app-log.md`): the specs on `main` get the wording of the three sentences on When steps in AGENTS.md section 4a, in three pull requests one after the other: first the 47 scenarios where only texts change; then the 35 where code moves; then the 41 where the titled step comes first (the Then step looks at the result, some checks change; the nine single cases are split into pairs or scenarios). Source: the list `docs/reviews/2026-12-25-when-steps.md` on the branch `claude/when-steps-list` (c27a7e2), to be compared with `main` first; "and is done" is dropped (owner, 2026-12-25).
- **Swipes: a row to Focus, back from the edge** · `waiting: "The client framework, in small slices"` (owner, 2026-12-12; L4 of
  `docs/reviews/2026-12-12-ux-concept-trace.md`, card E; D-72, D-151, D-132, D-133): a swipe on a row towards the start
  of the line opens it in Focus; on iPhone and iPad a swipe from the edge goes back; both mirror in right-to-left text.
  Before "Use ThoughtTree for ThoughtTree" (owner, 2026-12-12); the iPhone and iPad check is in the device queue. (owner, 2026-12-22: the owner reached for it trying the app)
- **Notes: `##` moves the rest into the note** · `waiting: "The client framework, in small slices"` (owner, 2026-12-07; D-11, D-78, D-200): the split when editing the
  title ends, appended on a new line to an existing note, with the message of D-78
  (no button; none after `##` in Focus's title); the `##` slot of the editing toolbar and of the capture sheet's toolbar (D-75); `\##` keeps `##` in the title (D-11). The message is drawn in section 5 of
  `docs/ux/sketches/capture-to-details.html`. The `##` button stands in the first row of the editing toolbar (D-200); the worker stops for the owner's decision, on the preview, at which width the toolbar switches from one row to two (D-200; owner, 2026-12-22). With it, lesson 3 shows its approved `##` line (D-197). (owner, 2026-12-22: the owner reached for it trying the app)
- **Focus as a document** · `waiting: "The client framework, in small slices"` (owner, 2026-12-08; D-155, D-202; owner, 2026-12-22: it carries the details step of the path from capture to details; its look is accepted in the capture-to-details sketch): the rest of D-155's document look after its first step
  in D-202: the thoughts inside as headings, deeper thoughts as smaller headings, ● or ▾ marking them as thoughts, and
  their notes written in place, as section 4 of `docs/ux/sketches/capture-to-details.html` draws it (D-155), plus the four-arrow move icon on every heading, which section 4 does not draw (D-155, D-88; owner, 2026-12-22). With it, the breadcrumb above
  the heading that jumps to any level (D-77) and the focused thought's ⋯ at the end of the 🕘 ↗ ↙ line, which opens its
  item menu (D-166; L6 of `docs/reviews/2026-12-12-ux-concept-trace.md`, card E).
- **Undo** · `waiting: "The client framework, in small slices"` (card D of the feature-list review, F4; ADR-059, ADR-067; D-200): quick undo, the ↩ slot and
  Ctrl+Z, before slice 2. With it, the message after a drop gets Undo (D-89; `docs/design/2026-12-13-dragging.md`), and so does the message after an import (D-204; owner, 2026-12-22).
- **Focus returns where the user was** · `task` (found writing the full-width spec, now D-198, 2026-12-06; found with
  "Build capture: 📥 and the inbox", 2026-12-08; D-54, D-131; feature-list review, F12): after Done, a tap on the line
  just written selects it, but the focus check of the specs fails; closing the capture sheet reopens the edited line,
  but the caret goes where the browser puts it, not where it was; capturing while writing in Focus does not return to
  the field. With it, back at the very start of the history does nothing and a passing message says "You're at the
  start", so the app does not close by accident (D-131; L8 of `docs/reviews/2026-12-12-ux-concept-trace.md`, card E).
- **Move to… with the target picker** · `waiting: "The client framework, in small slices"` (owner, 2026-12-12; moved out of "The rest of the outline screen", card E
  of `docs/reviews/2026-12-12-ux-concept-trace.md`; D-6, D-9, D-58, D-7, D-91): Move to… in the item menu with the search-first target picker; after "Undo",
  so after a move the user stays, a message names the target with Undo and Go there, and the next thought goes
  "↳ Below" the last placed one in one tap (L3). With the picker comes the link to a thought (`[[`) in the note
  toolbar's second row (owner, 2026-12-14; D-152). The picker's search follows the matching rules of the search on the
  device (D-12); whichever of the two comes first builds them. Waits on no decision: neither "Keyboard path for moving
  a line" nor "Buttons for a selected line" changes Move to…. Move to… is also the accessible alternative to dragging,
  which was built without it (D-6, ADR-033; `docs/design/2026-12-13-dragging.md`). Before "Use ThoughtTree for ThoughtTree".
- **Say in ADR-091 why erasing exists** · `decision` · blocks: nothing (owner, 2026-12-27; found while reading
  "Deletion? User Data? Git repo?" (`docs/thinking/README.md`) in the app): the right to erasure in the EU (GDPR Art. 17) is the reason that erasing user
  data has to be real. ADR-091 names it only in half a sentence of its `why`, and "Archive, content and erasure" in
  `docs/architecture.md` section 9 only as the source of the word "erase", so it reads as a side effect that can be weighed.
  The owner decides the wording, and whether it becomes a rule of its own.
- **Archiving a thought whose file is missing doesn't ask any more** · `decision` · blocks: nothing (owner, 2026-12-27):
  the app only asks where there is no way back (owner, 2026-12-27; D-160 rule 5, D-99), and archiving has one: Undo. The
  question in ADR-078, D-180 and D-194 comes from when such a thought was deleted; ADR-091 replaced only the word. If the
  owner decides for it: amend ADR-078, D-180 and D-194; "Archive 1 thought whose file is missing…" then acts at once,
  with a message and Undo. Where code exists by then, the next clean-code review carries it out (owner, 2026-12-27).
- **What a node is, in ADR-063 too** · `decision` · blocks: nothing (owner, 2026-12-27; found again by the reader of the docs pull
  request, 2026-12-29): the glossary says "how an item appears where it is shown", one item can have several nodes;
  ADR-063 still says "how an item appears in the tree, its line and place". The owner amends ADR-063, or the glossary goes back.
- **Archive sketches** · `task` (owner, 2026-11-28; ADR-091, "Archive, content and erasure" in `docs/architecture.md`
  section 9; found by the independent review, 2026-11-28 and 2026-11-29; F12 of the feature-list review): the archived
  trees page (More › Trees › Archived trees…, with restoring a tree, and where a tree is archived: the tree's ⋯ in
  D-119 has no Archive yet) and the restore view (the list of archived items with Restore and Erase permanently)
  (ADR-064). Before release 1, not needed for the first preview deployment; the question before erasing needs no
  sketch (owner, 2026-11-28).
- **Archive and restore commands** · `waiting: "The client framework, in small slices"` (found with "Bring the Domain in line with ADR-091", 2026-12-13;
  `docs/design/2026-12-12-adr-091-domain.md`, "Not in this change"; ADR-091, ADR-066): the Domain commands that archive
  and restore an item and a tree, refusing to archive the inbox; their entry points wait for "Archive sketches" and
  "Undo".
- **Search on the device** · `waiting: "The client framework, in small slices"` (owner, 2026-12-22: split out of "The rest of the outline screen" with the journey review; decision 3, D-12, D-97, D-129; journey C of `docs/ux-concept.md`): search filters the outline in place, over the whole tree or the focused branch, with the matching rules of `docs/architecture.md` section 8. The target picker of "Move to… with the target picker" uses the same matching rules; whichever comes first builds them.
- **Code fences when pasting and while writing** · `task` (owner, 2026-12-22: a fix of existing behaviour, before Paste as Markdown; card A of `docs/reviews/2026-12-21-markdown-titles-and-reading.md` and card B of the design review of `docs/design/2026-12-21-review-85-findings.md`, both moved here by the owner, 2026-12-22; D-61, D-74, D-155, D-70): all three readings of a note use one grammar for code fences (D-70, CommonMark). Left: the reading view and the line under a row learn fenced code blocks (D-74, with a sketch first, ADR-064; a draft sketch is at `fe2a8eb` on `claude/review-85`, `docs/ux/sketches/code-block.html`), and the note editor's live formatting and toolbar state (D-61) know fences; both treat lines inside a fence as Markdown (2026-12-24), and a `## ` line typed inside a fence in Focus becomes a thought (`TypedHeading`). The headings question when pasting (D-155) skips them since #92, with `MarkdownFence`, the grammar the other two take over.
- **Notes on shared and public devices** · `decision` · blocks: "Slice 2: keep the tree on the device (local store)" (owner, 2026-12-22): research and options for the open decision of that name in `docs/architecture.md` section 9 (lock secrets in browsers, WebAuthn PRF support, session-only storage, the question at first use), then the owner decides; a sketch first for any new UI (ADR-064).
- **Identity and signed events** · `task` (owner, 2026-12-12; card I of the feature-list review): settle the open
  decision of that name (`docs/architecture.md` section 9) from the Chrome and Firefox results of spike 3
  (`docs/spikes/spike-3-report.md`), with the open check of the owner's note of 2026-12-04 there (Web Crypto offering
  ML-KEM or ML-DSA), in one `Proposed` ADR, with the glossary entries of G1 and the condition of card A
  (`docs/reviews/2026-11-30-spike-3-docs.md`), and the condition that a Safari result of the device queue reopens it.
- **Word PF6 for late events** · `task` (owner, 2026-11-28; open decision "Limits of late events and large trees" in
  `docs/architecture.md` section 9, direction set): reword PF6 (section 10) after what the approach promises, before
  foundation step 2a closes ("Rest of foundation step 2a"). The size hint, the notice with progress and the suggestion of a tree of its own
  are deferred until late batches show up as a problem (owner, 2026-11-29); no sketch or code before then.
- **Rest of foundation step 2a** · `task`: the payload wrapper and INV-9 to INV-14, INV-13 first (same event id with different
  content), after "Bring the Domain in line with ADR-091", which changes what "content" means, and "Identity
  and signed events", which adds a signature to the wrapper. `docs/architecture.md` section 9 ("Release 1
  scope", decision 7) and the invariant catalogue in section 8. Padding of event payloads and content blobs (ADR-087)
  follows in step 3; its tests carry `ADR-087` and `ADR-092`, and ADR-081 needs a tagged test before release 1 (card B
  of `docs/reviews/2026-11-29-doc-pointer-rules.md`).
- **Slice 2: keep the tree on the device (local store)** · `waiting: "The client framework, in small slices" and "Rest of foundation step 2a"` (owner, 2026-12-05; that it waits for the framework: owner, 2026-12-30): to settle first (owner, 2026-12-31): what `Projector.ChangeSince` promises once two logs can share events and each lack some, a stored one and a newer one (card A of `docs/reviews/2026-12-31-clean-code-first-slice.md`). Step 4 of decision 7; it keeps the collapsed items too, per tree (ADR-013; found with "Expand and collapse", 2026-12-06), and the place last worked on, so the app opens there: Focus and the scroll position (D-4; L5 of `docs/reviews/2026-12-12-ux-concept-trace.md`, card E); its UI specs load the stored state through the spec host, whose loaded state and reset grow with it (`tests/support/README.md`); the spec helpers wait only for the next animation frame after each tap and key, so slice 2 adds a real idle signal that also waits for pending storage writes (review of the spec host pull request, 2026-12-13); it writes the stored-format version with each tree and shows a tree of another format as "not readable" (ADR-085), and stores events only after the payload wrapper of "Rest of foundation step 2a", so the stored format changes once less; until then a phone that drops the page while the file picker of an import is open loses the tree; from when real notes may be stored is open (see "Notes on shared and public devices") (owner, 2026-12-22).
- **Paste as Markdown** · `waiting: "The client framework, in small slices"` (owner, 2026-12-14, step 4 of `docs/design/2026-12-14-markdown.md`; D-61, D-62, ADR-052): pasted HTML becomes
  Markdown, "Paste as plain text" and Ctrl+Shift+V; copying gives Markdown as plain text and HTML (D-61). Release 1 core. Includes the owner's decision on headings, put as a card before its design note (owner, 2026-12-20): which
  heading levels become thoughts (D-155's minimal form of 2026-12-07 converts only `## `), whether a note may hold headings
  at all (D-155 'notes hold no headings' against D-152's heading button with levels 1 to 3 and the focus-branch-notes
  sketch), and what the H button does.
- **Table look while writing a note** · `waiting: "The client framework, in small slices"` (owner, 2026-12-14; D-152; owner, 2026-12-20: go for the spike #81,
  decision 3 A of `docs/design/2026-12-14-markdown.md`, decorations on the text):
  a table formatted while the cursor is outside it, its Markdown text while inside (sketch frame 6 of
  `markdown-titles-and-notes.html` shows the text lines of D-152). The spike code is on branch `claude/note-table-spike`
  (`spikes/note-table/`).
- **Sort mode: tick several items, then move, tag or archive them together** · `waiting: "The client framework, in small slices"` (renamed by the owner, 2026-12-20; owner, 2026-12-20: delayed, nice to have; owner, 2026-12-13: step 2 of
  "Dragging", whose normal mode was built with `docs/design/2026-12-13-dragging.md`; D-88): the sort mode of D-88, with its band, checkboxes, grips and action bar;
  a design note and a sketch first (ADR-097, ADR-064). Before "Use ThoughtTree for ThoughtTree". Open for
  the sketch (owner, 2026-12-28, after trying the architecture spike of #98 on the phone): the owner expected the circle
  for ticking on the right, D-88 puts it at the start of the row and the grip on the hand side. The sketch shows three
  ways: circle at the start and grip on the hand side (D-88); both on the hand side; circle on the hand side and no
  grip, a row is held to drag it. D-88 stays as it is until the owner has decided on the sketch.
- **Emoji picker in titles and notes** · `waiting: "The client framework, in small slices"` (owner, 2026-12-14: typed emojis are enough for now): after the Markdown
  steps.
- **Buttons for a selected line** · `decision` · blocks: "The rest of the outline screen" (owner, 2026-12-06): outdent, indent, move up and move down also
  while a line is only selected, not only while editing (D-54; D-91, D-53/D-58, D-88, D-52). Options: in the bottom
  bar while selected, in the ⋯ menu, or as now; a sketch first (ADR-064).
- **Formatting buttons for titles** · `decision` · blocks: nothing (owner, 2026-12-20; D-54, D-70, D-152, D-200, D-202): a title is formatted only with typed markers or Ctrl+B and Ctrl+I; no toolbar offers bold or italic for a title, in the outline or in Focus, and D-202 does not say what shows while Focus's title is edited. Options: a B/I button in the editing toolbar (its place there is open: the two-row layout of D-200 has no empty slot), the note toolbar for the title too, or as now; a sketch first (ADR-064).
- **Announcements for indent, outdent and move** · `waiting: "The client framework, in small slices"` (owner, 2026-12-06): live-region announcements when a line is
  indented, outdented or moved.
- **Size of partial types** · `task` (owner, 2026-12-12; card D of the design baseline, D7): `SizeRules` counts a
  partial type whole and covers the spec helpers; `eng/measure/measure_types.py` counts partial types whole. `Phone` is
  split into drivers per screen part (card A of `docs/reviews/2026-12-13-dragging-normal-mode.md`), so it needs no entry
  in `eng/size-limits.txt`.
- **The deployment check waits for Azure** · `task` (owner, 2026-12-25; found in run 51715170386 of #95):
  `eng/deploy/check-headers.sh` asks the new address once, right after the upload, and gives up on the first
  404. Azure answered 404 at first; about 15 minutes later 27 of 30 requests still got 404, about 45 minutes after the
  upload none (coordinator, 2026-12-25). The run failed, so the `index` job was skipped and the preview is missing
  from the overview. Wanted: retry for a limited time and go on only after several good answers in a row; a wrong
  header or an open sign-in route still fails at once. A 404 is also the good answer of the sign-in routes, so they
  count only once the start page answers. The script runs through `eng/deploy/upload-site.sh` for previews, the
  overview, the test site and production. Decide whether the overview is also rebuilt when the upload succeeded but
  the check did not.
- **Load spec trees instead of typing them** · `task` (measurement of the spec host pull request, 2026-12-13: typing long
  titles takes about 109 s in four UI spec classes): Given steps get their tree through the spec host's load; step texts
  stay unchanged.
- **New lessons in an existing tutorial** · `decision` · blocks: nothing (owner, 2026-12-06; D-197, ADR-095 Proposed, open decision of the same
  name in `docs/architecture.md` section 9): with "Slice 2: keep the tree on the device (local store)", the owner chooses among the options of ADR-095, before
  release 1 fixes the stored formats; the tutorial's text is ThoughtTree's own document since the clean-code review of export and import; that format has no place for a lesson key yet, so a lesson key on each lesson (ADR-095, question 1, option (a)) would need one.
- **The format-change prompt in the test environment** · `waiting: "Slice 2: keep the tree on the device (local store)"`
  (owner, 2026-12-13; card G and L9 of `docs/reviews/2026-12-12-ux-concept-trace.md`; D-181, ADR-085): once slice 2 stores data, the coordinator asks the owner
  whether the test environment gets the prompt of D-181 before testers or the owner's own tree use it; per-PR previews
  get none (decision 7).
- **Readable export and import: the formats with ids** · `decision` · blocks: nothing (owner, 2026-12-22;
  ADR-078, ADR-080, D-180, D-194; `docs/zettelkasten-claim.md`): the Obsidian form (folders, or flat files with `up`) and
  JSON, "Update from these files", and a branch as a zip of files. Among the readable imports "Update from these files" is the bridge between devices (ADR-078), since an import as a copy makes a new copy each time (owner, 2026-12-22). Before a zip library is chosen, its licence is checked
  against ADR-050; one outside the approved list goes to the owner as a card. Open: updates from a file create conflicts (ADR-078), while "Conflicts" waits for "Exchange and pairing"; what does an update show until then? (coordinator, 2026-12-24)
- **Export and import a whole tree** · `waiting: "Several trees"` (owner, 2026-12-22; D-179, D-180, D-182, ADR-019,
  ADR-078): "Export…" in More › Trees and "＋ Import a tree…", with the event `tree.exported`.
- **Import from MLO** · `waiting: "The client framework, in small slices"` (owner, 2026-12-22; comparison with MLO Web's announcement of 2026-12-19): people coming from MLO bring their outline; check which export formats current MLO offers (the MLO user's guide of 2018, Windows desktop, names MLO XML, tab-delimited text, Excel XML and MindManager XML, no OPML); the route follows from that (ADR-078, ADR-080) (owner, 2026-12-22).
- **Trace the UX concept at the checkpoint** · `task` (owner, 2026-12-12; card D of
  `docs/reviews/2026-12-12-ux-concept-trace.md`): a full trace of `docs/ux-concept.md` to code, queue and later, as that
  review ran, by a reviewer that wrote none of the decisions; its cards go to the owner with "Use ThoughtTree for
  ThoughtTree".
- **Use ThoughtTree for ThoughtTree** · `decision` · blocks: "The rest of the outline screen" (owner, 2026-12-07; goal): the owner moves the product work into
  ThoughtTree, starting from `docs/ux/owner-product-tree.md`. Export and import of a branch are built (#91, #92); check with the owner
  what is still missing (likely search and moving the tree between phone and desktop, ADR-074; the `waiting:` entries
  of the release 1 features at the end of this queue and decision 3's core list name the rest) and queue it; each slice before is checked against this goal.
- **Tablet and desktop: three columns** · `waiting: "The client framework, in small slices"` (owner, 2026-12-12; L2 and card B of
  `docs/reviews/2026-12-12-ux-concept-trace.md`; D-150, D-156, D-157, D-192, ADR-074; sketch `wide-three-columns.html`):
  three columns on wide screens (navigation, outline, details of the selected thought), draggable dividers remembered
  per device, the bar under the middle column, a keyboard shortcut for each bar button, the navigation column listing
  places only; it replaces D-202's centred Focus column of 2026-12-15 (sketch `focus-centred.html`). Design note first (ADR-097); it touches navigation state in Client.App (open question 14 of `docs/ux-concept.md`).
- **Wording after D-151** · `task` (found planning the Notes slice, 2026-12-07; widened by C1 of
  `docs/reviews/2026-12-12-ux-concept-trace.md`, card I): D-10, D-14, D-18, D-56, D-60, D-63, D-64, D-65, D-72, D-77,
  D-85, D-114, D-121 and D-132 in `docs/ux-concept.md` still name "Open", the detail view, the detail page or its strip that D-151 replaced; bring their wording in line with D-151 (owner review, ADR-035).
- **Focus: `##` in the note** · `waiting: "The client framework, in small slices"` (found building "Notes: Focus with its note", 2026-12-07; owner, 2026-12-09;
  D-155; F5 of the feature-list review): the message with Undo after a `## ` line became a thought (its Undo button
  needs a sketch, D-99, D-160); no hint while the line is typed (D-155). The caret stays in the focused thought's note (D-202; owner, 2026-12-22).
- **Capture: the rest of the sheet** · `waiting: "The client framework, in small slices"` (found with "Build capture: 📥 and the inbox", 2026-12-08): the empty
  inbox's sentence (D-129), ready now; switching to another tree's inbox in the sheet (D-5) once there are several
  trees, and `@@` in the sheet's toolbar (D-75) with relations, stay in this item until then.
- **More › Inbox** · `decision` · blocks: nothing (found with "Build capture: 📥 and the inbox", 2026-12-08; ADR-066, D-68, D-122): the inbox's full
  item menu from the global menu, a MUST of ADR-066 the built capture does not meet yet; open the
  item menu of the inbox where it stands (leaving Focus first), or open the inbox in Focus as More › Tags does (D-177),
  which needs ADR-066 changed.
- **Keyboard path for moving a line** · `decision` · blocks: "The rest of the outline screen" (found in slice 1, deferred by the owner
  2026-12-05; U1 of `docs/reviews/2026-12-12-ux-concept-trace.md`, card I): the options of open question 21 in
  `docs/ux-concept.md`; Tab reaches the editing toolbar's Move up and Move down since D-196.
- **The rest of the outline screen** · `waiting: "The client framework, in small slices"` (found in slice 1, 2026-12-05; sketched or decided, left out to keep slice 1
  thin): the rest of More (D-52, D-122), the row's ⋯ and
  item menu (D-53, D-58) beyond Focus (built, D-202) and Move to… ("Move to… with the target picker"), the hand setting (D-52) with More › Settings, mirrored by 📥 in the capture sheet; the keyboard path for moving a line once
  the owner decides it ("Keyboard path for moving a line"); the label "Back to selection" above the bar while the
  selected thought is scrolled out of sight (D-52; L7 of `docs/reviews/2026-12-12-ux-concept-trace.md`, card E).
  Moving by Move to… and by dragging are entries of their own (owner, 2026-12-12), and so is "Search on the device" (owner, 2026-12-22).
- **Pasting several lines into a title** · `decision` · blocks: nothing (found with the editing state, 2026-12-06): a line break in a title acts as
  Enter (D-93), so a pasted text of several lines becomes one title without its breaks and a new empty line below it;
  decide whether a paste makes one item per line.
- **Keyboards on phones: review the UX question** · `decision` · blocks: nothing (owner, 2026-12-06, pull request #33; D-196): ↑, ↓, Home and End
  keep the browser's default in the tree and may scroll the outline a step; review whether that stays. Tab from the
  title field (found on an Android phone, 2026-12-06): Android hides the on-screen keyboard when the focus leaves the
  field, so a second Tab needs a physical keyboard; phone users tap the toolbar, TalkBack users swipe. Weigh the Tab
  path for keyboard users on tablets and desktops and for accessibility.
- **Slice 3: encrypt local data** · `waiting: "Slice 2: keep the tree on the device (local store)"` (owner, 2026-12-05): steps 3 and 4 of decision 7; needs the payload wrapper of
  step 2a ("Rest of foundation step 2a") and the padding of step 3 named there.
- **Checks for the repeat findings** · `task` (`docs/reviews/2026-11-29-item-10-sweep.md`, "Overlap with earlier reviews";
  AGENTS.md section 4, a repeat becomes a check): `NameRules` for names of id-typed values (T3).
  From `docs/reviews/2026-12-06-editing-state-and-top-bar-fixes.md` ("Overlap with earlier reviews", S3): `CloneRules`
  for runs of two or more statements that repeat in three or more step lambdas of one test project.
  From `docs/reviews/2026-11-30-spike-3-docs.md` ("Overlap with earlier reviews"): `OpenWordingRules` for aging
  wording in the prose of `docs/architecture.md` and the spike reports (R13, A4).
  From `docs/reviews/2026-12-03-spike-3-review-fixes.md` ("Overlap with earlier reviews"): `ReportNumberRules` for
  hand-written report prose (R5 there); a harness that writes the figures of a report's section 1 (R4 and R5 of
  the 2026-11-30 review), if still wanted after `ReportNumberRules`; `RepeatedProseRules` for runs of words that
  the queue repeats from another file under `docs/` (Q1, A2).
  From `docs/reviews/2026-12-04-measurement-rule-fixes.md` ("Overlap with earlier reviews"): `AdrHeaderRules` for the
  header lines of `docs/adr/` (F2), `MarkedNumberRules` for marked numbers in why lines (E1).
  From `docs/reviews/2026-12-09-tutorial-tree-font-and-note-line.md` (card H of the feature-list review): 53-U5,
  53-S2, and the two checks of its "Overlap with earlier reviews" (`CloneRules` for `.razor.cs` and `app.css`,
  `SpecHelperRules` for When steps that join two verbs).
- **Rest of the UI specification harness** · `task` (found in slice 1, 2026-12-05; `docs/architecture.md` section 8): the axe
  scan after every step (Deque.AxeCore.Playwright, MPL-2.0, allowed in tests by ADR-050), the keyboard-only rerun,
  WebKit and Firefox in the push gate, the component rules in `Client.Rules`; the screenshots for pull requests are on the preview (ADR-094);
  a test of the contrast of every text and background pair of the tokens, light and dark (topic 4 of
  `docs/ux-concept.md`), and a check that every layout holds at 200 % text size (D-43, WCAG 1.4.4) (L10 and card F of
  `docs/reviews/2026-12-12-ux-concept-trace.md`).
  Find out why `NoteEditorStylesScreenSpecs` ("no policy violation occurred") failed once on `claude/import-measuring` (`ec477f5`).
- **Rest of the clean-code review** · `decision` · blocks: nothing (`docs/reviews/2026-11-26-clean-code.md`): its refactoring order is done. Left outside that order, not protected: T4 (one naming form for securing tests), H3 (one
  public type per file), H4 (spec conventions as a rule, with the extensions that `docs/reviews/2026-12-05-slice-1-outline.md` proposes for S3 and `docs/reviews/2026-12-06-editing-state-and-top-bar-fixes.md` for S4); each sets a convention, so the owner answers its questions
  first.
- **Screenshots that show what a pull request tests** · `decision` · blocks: nothing (owner, 2026-12-06; extends ADR-094).
  Options: caption each screenshot with its scenario name and D-n; take them at a scenario's Then step,
  the specs the pull request changes first; on top of the second, a frame around the element under test (by test id).
- **Inter italic and the heading's optical size** · `decision` · blocks: nothing (found with "Inter as the base font", 2026-12-08; D-37, ADR-096): the
  app sets some text in italic, which the browser slants from the upright Inter; and Inter's optical size for large
  text (the Focus heading) needs the variable font. The owner decides whether either is worth the extra download.
- **German texts** · `decision` · blocks: nothing (found building "Notes: Focus with its note" and with "Lesson 3 as a tree", 2026-12-07;
  D-160 rule 7, D-161; F12 of the feature-list review): the owner checks the German texts of the item menu, Focus and
  the paste question; the item menu's name is decided ("Aktionen", card B of `docs/reviews/2026-12-07-focus-with-note.md`);
  lesson 3 says "␣ Leerzeichen" in one line and "␣ Leertaste" in the next, and the owner picks one term.
- **Check the More popover outdoors** · `decision` · blocks: nothing (owner, 2026-12-06): look at the More popover (P5, D-201) in bright daylight
  on the owner's phone; if its edge is too weak, fall back to variant P2, a soft shadow in addition to the border (D-201, "Not chosen").
- **The rest of the tutorial** · `waiting: each lesson's feature` (found with the tutorial as first data, 2026-12-05; D-143, D-197, ADR-074): lessons 2
  and 5 to 9 come with their features, in the outline of D-197 under the top-level item "Tutorial" (D-199); the
  Welcome's line that thoughts stay on the device and are protected (D-134) with slices 2 and 3, the link to "My
  thoughts" in lesson 10 (D-145) with a second tree; the owner's wording of lessons 1, 3 and 10 (then 9) in pull request #29.
- **The inbox's theme "Inbox"** · `waiting: themes` (owner, 2026-12-08, found with "Build capture: 📥 and the inbox"; ADR-066, D-68,
  D-82): a new inbox starts with the predefined theme "Inbox" by `theme.set`, a MUST of ADR-066 the built inbox does not
  meet yet.
- **Tree list from the name at the top** · `waiting: a second tree` (D-115, D-117, D-199; found with the top bar, 2026-12-06): the name shows without
  "▾" while the device holds one tree; tapping it opens the list of the device's trees with "＋ New tree" once there
  is a second tree.
- **"Untitled" for a tree without visible items** · `waiting: archiving in the UI` (found with D-199, 2026-12-06; `docs/architecture.md` section 5,
  "Tree name"): the top bar shows an empty name when no top-level item is visible; show "Untitled" with a spec once
  archiving lets a spec reach that state.
- **Arrow keys in right-to-left reading** · `waiting: a right-to-left language` (owner, 2026-12-06; D-201): with the first right-to-left language,
  ← and → swap for expanding, collapsing and moving to parent or child (ADR-033).
- **Themes** · `waiting: the owner's answer to "Use ThoughtTree for ThoughtTree"` (owner, 2026-12-12; release 1 core without an entry until then, C6 and card C of `docs/reviews/2026-12-12-ux-concept-trace.md`; decision 3; ADR-060; D-34 to D-36, D-65, D-92).
- **Tags** · `waiting: the owner's answer to "Use ThoughtTree for ThoughtTree"` (owner, 2026-12-12; card C of the same review; decision 3; ADR-082; D-14, D-15, D-90, D-177, D-178;
  open questions 2 and 5 of `docs/ux-concept.md`). First the ADR of the row "A why on a change" in
  `docs/architecture.md` section 9 (owner, 2026-12-27). Its design note weighs one case of D-94 (owner, 2026-12-29;
  `docs/spikes/2026-12-27-pile.md` on `claude/spike-pile`, section 6, step 2): back from another app, editing ends by itself
  where the browser does not reopen the keyboard, and in the spike the half-typed mark became a tag (cause not confirmed). The goal is that `@@wri` then stays as text, since switching to another
  app is no decision to create a tag. If building and maintaining that is out of proportion, the tag that appears is
  accepted as an annoyance. The outcome goes into D-94.
- **Relations and links** · `waiting: the owner's answer to "Use ThoughtTree for ThoughtTree"` (owner, 2026-12-12; card C of the same review; decision 3; ADR-024, ADR-077, ADR-083,
  ADR-084; D-13, D-114, D-121, D-154, D-175, D-176, D-190, D-191).
- **The connection map** · `waiting: "Relations and links"` (owner, 2026-12-12; card C of the same review; decision 3; D-168 to D-174).
- **Item history** · `waiting: "Undo"` (owner, 2026-12-12; card C of the same review; decision 3; ADR-059, ADR-067; D-85).
- **Line-level merge of note conflicts** · `waiting: "Exchange and pairing"` (owner, 2026-12-22; comparison with MLO Web's announcement of 2026-12-19): then a `decision` that blocks nothing: whether edits to different lines of one note on two devices merge automatically instead of showing a conflict (ADR-009, ADR-018).
- **Conflicts** · `waiting: "Exchange and pairing"` (owner, 2026-12-12; card C of the same review; decision 3; ADR-018; D-22, D-23, D-127, D-165): which of the two flows
  stands, or both, is decided when conflicts are built (card H of the same review, owner, 2026-12-12).
- **Focus and an open line take in changes from outside** · `waiting: "Exchange and pairing"` (found by a reader of the client, 2026-12-27, with a trial page in headless Chromium): when events come from outside the outline, Focus goes on showing the old title and note, and leaving it writes them back, which undoes the change without a word; a selected item that was archived leaves no row to reach by keyboard, and the text of an open line goes into the archived item. Nothing comes from outside before the exchange.
- **Exchange and pairing** · `waiting: "Slice 3: encrypt local data"` (owner, 2026-12-12; card C of the same review; decision 3; ADR-007; D-19 to D-21, D-182, D-187,
  D-193).
- **Several trees** · `waiting: "Slice 2: keep the tree on the device (local store)"` (owner, 2026-12-12; card C of the same review; decision 3; D-116, D-117, D-119,
  D-164).
- **This tree… settings** · `waiting: "The client framework, in small slices"` (owner, 2026-12-12; card C of the same review; decision 3; ADR-079; D-183 to D-185). With the switch "Headings become thoughts", "Keep as one note" changes from bold lines to real headings, for pasting and importing in the same pull request (owner, 2026-12-22; ADR-102).
- **Feedback** · `waiting: the owner's answer to "Use ThoughtTree for ThoughtTree"` (owner, 2026-12-12; card C of the same review; decision 3; ADR-051, ADR-070; D-123, D-124). With it: whether agents may read the lines of an app log in a report (ADR-051 allows only the JSON block; coordinator, 2026-12-24). And the performance report (ADR-051, D-188, release 1 core), sent the same way: numbers only. The app log (D-205) already gives platform, browser, screen class, build, AOT or interpreted, the shape of the tree, memory, the parts of the opening and the times of actions, imports, typing and scrolling; missing are, for example, search, sync, the storage engine and the switches, and the JSON block itself. The tutorial says to copy the app log and "pass it on" (lesson 10, D-197); once the app can send feedback, that line names the recipient (coordinator, 2026-12-25).
- **The export reminder** · `waiting: "Slice 2: keep the tree on the device (local store)"` (owner, 2026-12-12; card C of the same review; decision 3; D-126): before slice 2 nothing stays on the device to count days from (coordinator, 2026-12-24). Then a `decision` first: "Which copies reset the export reminder" in `docs/architecture.md` section 9.
- **Remove everything from this device** · `waiting: "Slice 2: keep the tree on the device (local store)"` (owner, 2026-12-12; card C of the same review; decision 3;
  D-189): also the app log and its switch, which one store per device holds (D-205, ADR-088).
- **Turn a nested list into thoughts** · `waiting: "Undo"` (owner, 2026-12-22: later, moved up when the owner needs it; D-153, ADR-067): on request, the lines of a list in a note become thoughts inside the current one, nesting and order kept, text under a line as its note; the rest of the note stays. A sketch first. Open: all lists of a note or a chosen one, checklists and numbered lists, no room below the depth limit.
- **Long formatted notes: slow typing and raw formatting at the end** · `task` (owner, 2026-12-23: far down, moved up if it bothers the owner in daily use; ADR-052, ADR-072): a thought per heading keeps notes short, and "Headings become thoughts" will split long ones; long notes remain after "Keep as one note" and for long texts without headings.
  - Typing at the end of a long note is slow. Median time per key, formatted notes: about 1,700 characters 0.14 s, 10,000 0.4 s, 25,000 0.7 s, 49,000 1.1 s (0.2 s not slowed); 60,000 plain 0.2 s. Opening in Focus, same order: 1.3, 2.4, 4.0, 5.9 and 1.0 s. Scrolling stayed smooth. Source: the coordinator's Playwright script on the preview of #92 at `b2257b4`, 2026-12-23; headless Chromium slowed 4 times, no phone, one run each of 4 to 16 keys, the three longer formatted notes at the same time. Cause not examined; `main` before #92 not measured.
  - A note of 20,000 characters or more opens in Focus with raw Markdown in lines at its end until a scroll or tap; no text is lost (seen at 20,000 and 49,000, not at 1,700).
  - A link with a blocked scheme (`javascript:`) is styled like a link in the note editor, although a tap does nothing; ADR-052 asks for plain text.
- **The tutorial in Easy language** · `waiting: "The client framework, in small slices"` (owner, 2026-12-12; card C of the same review; decision 3; ADR-032; D-146).
- **Trace the UX concept before release 1** · `waiting: the last of the release 1 feature entries above` (owner, 2026-12-12; card D of
  `docs/reviews/2026-12-12-ux-concept-trace.md`): a full trace as in "Trace the UX concept at the checkpoint", before
  release 1 fixes the stored formats.

- **A hook that checks how the coordinator writes to the owner** · `waiting: draft #100 (Export with Fluxor)` (owner, 2026-12-27; `.claude/commands/coordinator.md`, "How you write to me"): a hook at the end of a turn refuses a message of the coordinator that has no marker in its first line. The same hook reminds the coordinator of the event store (owner, 2026-12-29; `docs/thinking/README.md`): after a message of the owner there is a new event, or the answer says that there is nothing to record. To try once the hooks that come with it are shown to run in a newly created cloud session.

## Device queue

- **The app log on a phone** (owner, 2026-12-24; D-205, `docs/design/2026-12-24-app-log.md`), on the owner's phone.
  Done: `docs/spikes/2026-12-25-first-app-log-from-a-phone.md`, table 10. Still open: whether the last lines survive
  when the device itself ends the app; whether closing the tab counts as a normal close; whether taps and scrolling
  feel slower with the log on (`docs/spikes/2026-12-25-app-log-cost.md`, table 2).
- **Spike 2 on Safari** (owner, 2026-11-29): run the device runner on an iPhone or iPad (borrowed device, report
  section 5), since every installed app there runs on WebKit. Before release 1 fixes the stored formats; a result
  outside the decision rule reopens ADR-091.
- **Spike 3 on the devices** (owner, 2026-11-28): the desktop run (2026-11-30) and
  the phone and the tablet in Chrome and Firefox (2026-12-02) are done (`docs/spikes/spike-3-report.md`). Run the
  device runner (report section 5) in Safari on an iPhone or iPad, together with "Spike 2 on Safari"; pull request #27,
  which publishes the device site (report section 5), stays open until then. A result outside the decision rule
  reopens "Identity and signed events" (card I of `docs/reviews/2026-12-12-feature-list.md`).
- **Keyboard on the iPhone after Add here** (found in slice 1, 2026-12-05): Safari raises the keyboard only for a
  focus set inside the tap, and the client sets it after rendering; the same holds for Focus opening with the keyboard up (D-202; found 2026-12-07); check with "Spike 2 on Safari" and "Spike 3 on the devices".
- **Swipe back from the edge on iPhone and iPad** (owner, 2026-12-12; L4 of `docs/reviews/2026-12-12-ux-concept-trace.md`):
  check the edge swipe of "Swipes: a row to Focus, back from the edge" on an installed app (D-151, D-132), with "Spike 2
  on Safari".
