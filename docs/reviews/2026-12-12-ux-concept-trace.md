# Trace of the UX concept, 2026-12-12

TL;DR: of the 203 decisions in `docs/ux-concept.md`, 78 are built, 36 queued, 62 deliberately later, 13 superseded and 14 lost (section 5). The lost ones form eleven ideas (L1 to L11), two of them large: Markdown in titles and notes, which the owner named among the things always wanted, and the three-column layout for tablet and desktop, which release 1 needs and nobody tracks. 48 of the 62 "later" decisions are release 1 core features recorded in decision 3 of `docs/architecture.md` section 9 that still have no queue entry; the list the feature-list review proposed for them (F14) was never written. Six contradictions, eleven untracked open questions, nine cards for the owner, one of them on restructuring the concept. The owner decided all nine on 2026-12-12 (section 6).

## How the review ran

- One read-only reviewer that wrote none of the decisions read AGENTS.md, `docs/ux-concept.md` whole (principles, terms, topics, journeys, open questions, D-1 to D-203), `docs/plan/next-work.md` (main queue, device queue, markers), `docs/architecture.md` section 9 ("Release 1 scope" decisions 3 to 7, the open decisions), the ADR index, `docs/ux/information-architecture.md`, `docs/reviews/2026-12-12-feature-list.md`, and `src/` and `tests/specify/**` for what is built.
- Base: `main` at `988b7aa`, which holds pull request #63 and its queue entry "D-30: component library and tree component" (`decision`).
- "Built" means a spec in `tests/specify/**` names the decision in a scenario name, or the code or a process plainly shows it (named in the appendix). "Queued" means a queue entry names it or clearly covers it. "Later" means a place records it as later: decision 3 ("In (core)" without a queue entry, "may slip", "Out"), an ADR or an open question with a trigger. "Lost" means decided or planned, and none of these.
- A decision row counts once, by its main idea; a lost part of a built or later row shows up in the L list without changing the count.
- No code and no existing file was changed.

## 2. The UX concept on one page

**What ThoughtTree is.** A thought trap: catch a thought the moment it comes, place it later, let it grow into a project, a topic or a vision. Thoughts, never tasks.

**The ten principles.** (1) Capture first, structure later. (2) Create in the tree, go deeper in Focus. (3) Stay in the flow. (4) Effort fits the distance: drag near, search far. (5) Calm: no badges, no warning colours, no pushing. (6) Several dimensions: tree, tags, relations. (7) Saved at once. (8) Start simple. (9) Nothing behind the user's back: show what arrived and what clashed. (10) Your own thinking: no AI on thoughts.

**What the owner always wanted.** Themes per branch; the inbox at hand everywhere; Markdown and emojis; Focus.

**Screens and flows**

- Outline (phone): lines typed in place. Tap selects, second tap edits; Enter adds the next line, a leading space nests, Backspace moves out. ▶/▽ expand and collapse. Bottom bar: ⋯ More, ↩ Undo, 🔍 Search, ＋ Add here; 📥 floats at the thumb's corner. While typing, a toolbar above the keyboard: text undo and redo, outdent, indent, move up and down, `##`, `@@`, ✓.
- Capture: 📥 opens a light sheet onto the inbox from anywhere, even while typing; its lines behave like the outline; closing never loses text; a calm message at the top says how many thoughts went in.
- Inbox: an ordinary item, always last, with its own theme; no pressure to empty it.
- Moving: drag nearby, Move to… with a search-first target picker for far places; after a move you stay, and the next thought can go "↳ Below" the last one in one tap. Sort mode for sorting sessions.
- Focus: a thought as a page: title as heading, tags, a line with 🕘 History, ↗ Links, ↙ Linked from and ⋯, the note, then the thoughts inside as headings, like a document. Back returns to where you were.
- Item menu ⋯: Focus, Map, Move to…, Link to…, Copy, Paste below, Sort, Tags, Theme, Views, History, Export…, Import…, Archive.
- Search: filters the tree in place, inside the open tree or the focused branch; "Changed recently"; saved views live in search.
- Trees: the name at the top is the first thought's title and opens the tree list; More › Trees manages trees; More › This tree… holds the tree's theme and features.
- Wide screens: three columns (navigation, outline, details of the selected thought) with draggable dividers; same bar and 📥.
- Connections: relations with a type and an optional reason; links typed with `[[`; a connection map around one thought; tags and relation types are thoughts in their own branches.
- Devices: pair by QR code; exchange an encrypted file as a guided round trip; conflicts are shown calmly and resolved with a tap; a quiet reminder to make a copy.
- Export and import: readable (Obsidian, Markdown, OPML, JSON) with a clear warning that it is not encrypted.
- Settings, feedback (offered where annoyed, only after a yes), the tutorial (nine lessons, also in Easy language, with a privacy branch).

**Key decisions by topic**

- Undo: like git revert; quick undo through your own actions on this device, unlimited; every change revertible from the item's history (D-25 to D-29).
- Look: own calm look, Paper theme, semantic tokens, Inter; a theme per tree and per branch, tinted in the outline and filling the screen in Focus (D-31 to D-37, D-92).
- States: messages in three levels (passing, lasting, asking), no red, no blame; no offline indicator in release 1; archive asks nothing, erase asks once (D-99, D-128, D-130).
- Back: device back and ← follow history, never one level up the tree (D-131).
- Words: "thought" in the app, calm tone, no "I" or "we", "du" in German, fixed German terms (D-140, D-158 to D-163).
- Process: sketch first, design note, spec, screenshots on the preview, owner tries it (D-46 to D-49, ADR-064, ADR-097).

**Where it stands.** Section 5 counts it; the appendix lists every D-n by class.

## 3. Lost ideas

**L1 · Markdown in titles and notes (D-61, D-62, D-70, D-74, D-152)**
What was decided: titles take inline Markdown, notes are Markdown formatted as you type, with a note toolbar (bold, italic, heading, list, link, table, `[[`), shown formatted when reading; pasted HTML becomes Markdown, "Paste as plain text" for the exception. One of the four things the owner "always wanted".
Why lost: titles and notes are plain `textarea`s (`FocusPage.razor`, `OutlineLine.razor`); no queue entry; decision 3 does not name it; the queue mentions it only as the trigger of "The `\##` escape in titles". D-61 also added the editor criterion to the D-30 spike, which never ran.
Proposed handling: `decision` (card A), then a `task` per part. Size L.

**L2 · Tablet and desktop layout (D-150, D-156, D-157, D-192; open question 14's navigation state)**
What was decided: three columns on wide screens (navigation, outline, details), draggable dividers remembered per device, the bar under the middle column, a keyboard shortcut for each bar button, the navigation column listing places only.
Why lost: release 1 includes tablet and desktop (decision 3, ADR-074), the sketch exists (`wide-three-columns.html`), but no queue entry, no open decision and no spec; the built screen is the phone layout at every width.
Proposed handling: `decision` (card B). Size L.

**L3 · After a move: stay, confirm, place the next below (D-7, D-91)**
What was decided: after a move the user stays; a message names the target with Undo and Go there; the app remembers the last placed thought, and the next one goes "↳ Below …" in one tap. Journey B's key moment.
Why lost: "The rest of the outline screen" names Move to… only as part of the item menu; neither the message nor "↳ Below" nor the remembered place is named anywhere.
Proposed handling: name D-7 and D-91's "↳ Below" in "The rest of the outline screen" next to Move to…, after "Undo" (card E). Size M.

**L4 · Swipes (D-72, D-151, D-132, D-133)**
What was decided: a swipe on a row towards the start of the line does Focus; on iPhone and iPad an edge swipe goes back; both mirror in right-to-left text.
Why lost: no gesture beyond the tap is built or queued; "The rest of the outline screen" names dragging only.
Proposed handling: `task` in "The rest of the outline screen", the iPhone part also in the device queue (card E). Size M.

**L5 · Opening where the user left off (D-4)**
What was decided: on opening, the app shows the place last worked on (device state, ADR-013); per tree once there are several (D-116, later).
Why lost: "Slice 2: keep the tree on the device (local store)" names the collapsed items, not the last place, Focus or scroll position.
Proposed handling: add to the slice 2 entry (card E). Size S.

**L6 · Focus's breadcrumb and its own ⋯ (D-77, D-166)**
What was decided: a breadcrumb above the heading jumps to any level; the focused thought's ⋯ at the end of the 🕘 ↗ ↙ line opens its item menu (Move to…, Theme, Archive, Export… of the focused thought).
Why lost: `FocusPage.razor` shows the tree name, no breadcrumb and no ⋯; "Focus as a document" names neither.
Proposed handling: add to "Focus as a document" (card E). Size S to M.

**L7 · "Back to selection" (D-52)**
What was decided: no button; a label naming the selected thought appears above the bar while it is scrolled out of sight, and scrolls back on tap.
Why lost: not built, in no entry.
Proposed handling: add to "The rest of the outline screen" (card E). Size S.

**L8 · Back at the start of the history (D-131)**
What was decided: at the very start of the history, back does nothing and a passing message says "You're at the start"; the app does not close by accident.
Why lost: pull request #63 gave the capture sheet its history entry; no text or spec for the start exists, and no entry names it.
Proposed handling: add to "Focus returns where the user was", which already deals with back (card E). Size S.

**L9 · The beta format-change prompt (D-181, ADR-085)**
What was decided: before release 1, an update that changes the stored format is announced by a banner, offers an export of every tree first, and an import afterwards.
Why lost: no entry. It matters from the moment slice 2 stores trees and the owner's own tree goes in (card C of the feature-list review), while the ADR-091 events, the payload wrapper and encryption still change the format; decision 7 only says the preview data is not migrated.
Proposed handling: `decision` (card G). Size M.

**L10 · Two checks the concept asks for (topic 4, D-43)**
What was decided: a unit test checks the contrast of every text and background pair of the tokens in light and dark (topic 4; `docs/architecture.md` section 8); every layout holds at 200 % text size (D-43, WCAG 1.4.4).
Why lost: `Support/Contrast.cs` checks only the bars' non-text contrast (`PhoneBars`); nothing checks 200 % text; "Rest of the UI specification harness" names neither.
Proposed handling: add both to "Rest of the UI specification harness" (card F). Size S each.

**L11 · Easy language checked by the target group (D-146)**
What was decided: the Easy-language tutorial is checked by people from the target group before release.
Why lost: the tutorial in Easy language is core (decision 3), but the check is in neither the quality bar (decision 5) nor "Done" (decision 6), and no entry names it.
Proposed handling: `decision` (card F). Size S for the record, plus the outside check.

D-30 itself is not counted as lost: pull request #63 queued it as `decision`. It was lost from 2026-11-13 to 2026-12-12.

## 4. Contradictions and untracked open questions

**C1 · "Wording after D-151" names too few rows**
The entry lists D-10, D-56, D-60, D-63, D-72, D-77, D-78, D-121 and D-132. D-14 (tag picker "in the detail view"), D-18 ("a button opens the full detail view"), D-64 and D-65 ("detail page"), D-85 ("🕘 in the strip"), D-114 ("the detail page's strip") and the sketch table's `detail-page.html` row also name what D-151 replaced. Handling: widen the entry; no decision needed. Size S.

**C2 · Two conflict flows**
D-22 and D-23 (journey D) describe a Conflict View, a resolve view with context, writing a new version, and "Later"; D-127 and D-165 describe More › Conflicts, keeping one version with a tap and "Keep as it is". D-127 does not say it revises D-22 and D-23. Handling: `waiting: conflicts`, decided with card H. Size S.

**C3 · The component library section still says "chosen by a spike"**
The section and D-30 stand as written while the outline is built from own components; the queue entry "D-30: component library and tree component" decides it. Handling: after that decision, mark the section and D-30. Size S.

**C4 · The concept's status line and open questions are stale**
The status line says "D-1 to D-201" (the log reaches D-203) and "complete for release 1 (2026-11-15)"; open questions 6, 7, 13, 14, 17 and 18 are answered or closed but still listed; "Worked out in detail now" ages. Handling: card I. Size S.

**C5 · Rows superseded without a mark**
D-34 ("whether the choice is synced is still open", closed by D-36) and D-53 (Export and Switch tree in More, changed by D-115, D-122 and D-179) read as current. Handling: card I. Size S.

**C6 · Release 1 core features have no queue home**
Decision 3's core list (themes, tags, relations, the connection map, history, conflicts, pairing and the file round trip, several trees, settings, feedback, the export reminder, the performance report, user-controlled updates, Easy language) holds 48 of the 62 "later" decisions (appendix). The feature-list review proposed a list "Release 1 features not queued yet" (F14); card C there was decided, the list was not written. Handling: card C. Size S.

**U1 · Keyboard path for moving a line (open question 21)**
"The rest of the outline screen" waits "once the owner decides it", but no `decision` entry asks the owner. Handling: `decision` · blocks: nothing. Size S.

**U2 · Shape of the item menu (open question 20, G6)**
Deferred "until the owner has tried the simplest form"; the built form has one entry, and no trigger is recorded. Handling: `waiting: the item menu's further entries`, then `decision`. Size S.

**U3 · "Collapse everything inside" and a quicker place for Collapse all (D-79)**
Left "open for topic 6", nowhere else. Handling: `waiting: the item menu's further entries`. Size S.

**U4 · Provisional decisions without a check**
D-55 ("revisit if space feels tight"), D-89 (its assumptions), D-103 (variant a "to be tried"), D-167 ("until the owner has tried it"), D-172 ("to be checked in UI testing") and D-185 ("until the owner tries an export") name a check, no trigger. Handling: each a `waiting: <its feature>` line in its feature's entry. Size S.

**U5 · Tag names with spaces and tag colours (open questions 2 and 5)**
Handling: `waiting: tags`. Size S.

**U6 · The conflict marker's colour (topic 4, "[ASSUMPTION: calm violet, to be confirmed]")**
Handling: `waiting: conflicts`. Size S.

**U7 · What "Changed recently" is for (D-104, "still open")**
Handling: `waiting: search`, then `decision`. Size S.

**U8 · A review of dormant thoughts (comparison idea 39)**
Named in the status line as postponed, "not yet an open question", nowhere else. Handling: an open question in the concept, or dropped (card I). Size S.

**U9 · App shortcuts on the home-screen icon (journey A remark)**
"New idea" from a long press on the icon (Android and Windows), "an option to consider". Handling: `decision` · blocks: nothing. Size S.

**U10 · The start address "item plus view" (D-40)**
D-40 says the app accepts it "from the start"; views may slip to 1.x (decision 3), and the Android home-screen spike never ran. Handling: `decision` whether the address part comes with Focus's addresses or with views. Size S.

**U11 · Staying in the filtered view after linking (journey C step 4, "[ASSUMPTION]")**
Handling: `waiting: relations`. Size S.

Process steps the concept asked for that never happened: the D-30 spike (queued since #63); the contrast and 200 % checks (L10); the Easy-language check (L11); the Android home-screen spike of D-40 (U10). The sketches of the pages D-164 and D-183 name are due with their features (later).

## 5. Counts

| Class | Decisions | Share |
| --- | --- | --- |
| Built | 78 | 38 % |
| Queued | 36 | 18 % |
| Later (recorded) | 62 | 31 % |
| Superseded | 13 | 6 % |
| Lost | 14 | 7 % |
| All | 203 | 100 % |

Of the 62 "later" decisions, 48 belong to release 1 core features without a queue entry (C6), 13 to features that may slip to 1.x or are out (decision 3), and 1 to right-to-left, parked on 2026-11-17 (appendix). The 14 lost decisions make up L1, L2, L3, L4, L9 and L10 and the Focus ⋯ of L6; L5, L7, L8 and L11 are lost parts of rows counted elsewhere.

## 6. Cards for the owner

**Card A · Markdown in titles and notes (L1)**
- (a) Release 1 core: an entry after "Focus as a document", with D-30's editor criterion answered first. The owner's wish arrives in release 1; the note becomes a rich editor, the largest UI piece so far, with download size (PF5), accessibility and right-to-left risks.
- (b) May slip to 1.x behind a release flag (as views and templates do). Release 1 ships plain text; titles and notes stored as Markdown text stay valid later, so no format changes; the tutorial's lesson 3 and D-155's document look are built without formatting first.
- (c) Rendering only: Markdown shown formatted when reading, written as plain Markdown, no toolbar. Smaller; drops D-61's formatting as you type and D-152's toolbar.

**Decision (owner, 2026-12-12):** (a). Entry "Markdown in titles and notes" after "Focus as a document" in `docs/plan/next-work.md`; its design note decides the note editor first, which the D-30 evaluation left open.

**Card B · Tablet and desktop layout (L2)**
- (a) Release 1: an entry after "Use ThoughtTree for ThoughtTree", sketch done (`wide-three-columns.html`), design note first (ADR-097). Large; touches navigation state in Client.App.
- (b) Release 1 ships the phone layout, centred at a reading width on wide screens; three columns in 1.x. Small now; tablet and desktop users get one column; decision 3 and ADR-074 need a note.
- (c) Decide after the owner has used the preview on the tablet and desktop for a while. No cost now; navigation state may be built in a way that three columns change later.

**Decision (owner, 2026-12-12):** (a). Entry "Tablet and desktop: three columns" after "Use ThoughtTree for ThoughtTree", design note first.

**Card C · Release 1 core features without a queue entry (C6)**
- (a) A list "Release 1 features not queued yet" in `docs/plan/next-work.md`, one line per feature with its D-n range, as F14 proposed. Visible, unordered; the checkpoint "Use ThoughtTree for ThoughtTree" picks from it.
- (b) One `waiting:` entry per feature in the main queue. Each has a trigger; the queue grows by about twelve entries.
- (c) Leave it to the checkpoint. No change; features stay visible only in decision 3 and this review.

**Decision (owner, 2026-12-12):** (b). Thirteen `waiting:` entries at the end of the main queue, one per feature with its D-n (themes, tags, relations and links, the connection map, item history, conflicts, exchange and pairing, several trees, This tree… settings, feedback, the export reminder, removing everything from the device, the tutorial in Easy language); the checkpoint "Use ThoughtTree for ThoughtTree" picks from them.

**Card D · Restructure the UX concept so it stays readable**
- (a) Keep one file; put a one-page summary like section 1 at the top, add a status column to the decision log (built, queued, later, superseded), and mark superseded rows. Least change; the file stays as long; the status column needs care with every merge.
- (b) A current-state concept plus an archive: `docs/ux-concept.md` becomes prose per area (capture and inbox, outline, Focus, search, trees and devices, look, connections, words, process) stating what holds now, each paragraph naming its D-n; the full log moves to `docs/ux/decision-log.md` unchanged. Readable; the move is one large docs change for the owner's review; `TestPlacementRules` checks that a D-n in a test name has a row, so it must read the moved log.
- (c) One file per area under `docs/ux/`, each with its principles, its current decisions and its own short log. Fits how features are built; the principles and terms need one home all files point to; specs and the queue keep naming D-n, so ids must stay unique across files.

**Decision (owner, 2026-12-12):** none of (a) to (c): `docs/ux-concept.md` stays as it is and is kept current through review. Each design note lists the D-n of its feature with their status (template in `docs/design/README.md`), and the design reviewer flags stale or replaced rows (`.claude/commands/design-review.md`, check f); a full trace like this one runs at "Use ThoughtTree for ThoughtTree" and before release 1 (two queue entries). No change to ADR-097 is needed: its rules point to the template and leave the reviewer's checks open. Note (owner, 2026-12-12): Markdown was never lost to the owner; D-30 (the tree libraries) is the example of an idea that slipped.

**Card E · The small lost ideas (L3 to L8)**
- (a) Add each to the entry named in its handling. No new entries; the entries grow.
- (b) One entry "Lost outline and Focus details" with all six. One place; mixes outline, Focus and back, and one pull request touches three areas.
- (c) Record them as later in the concept (a line under each row). No work now; they stay out of the queue.

**Decision (owner, 2026-12-12):** (a), with one exception: L4 (swipes) must land before "Use ThoughtTree for ThoughtTree", and "The rest of the outline screen" comes after it, so the swipes are their own entry "Swipes: a row to Focus, back from the edge" before the checkpoint, the iPhone and iPad check in the device queue. L7 is in "The rest of the outline screen", L3 in "Move to… with the target picker", L5 in slice 2, L6 in "Focus as a document", L8 in "Focus returns where the user was". Further decision (owner, 2026-12-12): moving leaves "The rest of the outline screen" as two entries of their own before "Use ThoughtTree for ThoughtTree", "Move to… with the target picker" (D-9, D-58), which waits on no decision, and "Dragging" (D-88, D-89), which waits on "Buttons for a selected line"; "Keyboard path for moving a line" and "Buttons for a selected line" stay decisions.

**Card F · The checks (L10, L11)**
- (a) Contrast and 200 % into "Rest of the UI specification harness"; the Easy-language check into decision 6 ("Done") of release 1. Smallest change; the Easy check needs people outside the project, so it needs a date.
- (b) Each its own `task` entry, the Easy check in the device queue's style as an owner check. Visible on its own; three more entries.
- (c) Drop the 200 % check and the Easy check from release 1. Less work; D-43 and D-146 need a note, and WCAG 1.4.4 stays untested.

**Decision (owner, 2026-12-12):** the contrast test of every token pair and the 200 % text check (D-43) go into "Rest of the UI specification harness"; the Easy-language check by readers of the target group (D-146) is nice to have, not required for release 1 (D-146 amended).

**Card G · The beta format-change prompt (L9)**
- (a) `waiting: Slice 2`, built before the owner's own tree goes in. Protects the owner's tree against format changes the queue already plans; M before own use.
- (b) Before release 1 only, after the formats are near final; until then the readable export (card C of the feature-list review) is the owner's way to carry a tree over. Less work now; the owner exports and imports by hand at each format change.
- (c) Not for previews at all: decision 7's "the preview data is not migrated" stands, and D-181 applies only to public betas. No work; the owner's own tree depends on the readable export alone.

**Decision (owner, 2026-12-12):** (c). Not for previews; decision 7 stands (the preview data is not migrated); the owner's own tree relies on the readable export. Per-PR previews get no prompt and their data is not migrated (decision 7). D-181 stays unmarked and ADR-085 applies as written: a mark limiting D-181 to public betas would have narrowed that constraint (owner, 2026-12-13: "Ask again after we have persistence"); the queue entry "The format-change prompt in the test environment" asks again after slice 2.

**Card H · Which conflict flow stands (C2)**
- (a) D-127 and D-165 replace D-22 and D-23; those rows are marked as history. Simple flow; no "write a new version" and no context view.
- (b) Both: the quick keep of D-127 and, from it, the full resolve view of D-23 with context and a new version. Fuller; more UI to sketch and build.
- (c) Decide when conflicts are built (`waiting: conflicts`). No work now; the two flows stay side by side in the concept.

**Decision (owner, 2026-12-12):** (c). Decided when conflicts are built; both flows stay side by side, which D-22 and D-127 now say, and the queue entry "Conflicts" names it.

**Card I · Stale parts of the concept (C4, C5, U8)**
- (a) One docs pass: status line, closed open questions removed or marked, D-34 and D-53 marked, comparison idea 39 recorded as an open question or dropped. Small; needs the owner's review (`docs/**`).
- (b) Fold it into card D's restructuring. One review for both; stays stale until then.
- (c) Leave it. No work; readers keep meeting closed questions.

**Decision (owner, 2026-12-12):** (a), in this pull request: the status line and the closed open questions 6, 7, 14 and 17, 14 and 17 each with its open part (C4; 13 and 18 already said so), D-34 and D-53 marked (C5), the review of dormant thoughts recorded as open question 22 (U8), "Wording after D-151" widened with D-14, D-18, D-64, D-65, D-85, D-114 (C1; the sketch row of `detail-page.html` already names D-151, so it is left out), and a `decision` entry "Keyboard path for moving a line" for open question 21, which blocks "The rest of the outline screen" (U1).

## Appendix: every decision by class

**Built (78).** Specs name D-2, D-3, D-4, D-18, D-37, D-42, D-46, D-52, D-54, D-68, D-69, D-71, D-73, D-75, D-76, D-77, D-79, D-87, D-91, D-93, D-94, D-95, D-100, D-102, D-115 (with D-199), D-128, D-131, D-134, D-151, D-155, D-163, D-167, D-196, D-197, D-198, D-200, D-201, D-202, D-203 in scenario names (for example `IndentingSpecs`, `CapturingSpecs`, `CollapsingSpecs`, `LeavingFocusSpecs`, `PastingSpecs`, `BarSlotScreenSpecs`). Shown by code or process: D-1 (capture into the inbox), D-8 and D-130 (no badges, no offline indicator), D-16, D-24, D-142 (principles; ADR-071), D-31 to D-33 (`tokens.css`), D-45 and D-57 (ADR-063, ADR-065), D-47 to D-51 (sketches, ADR-064, the template's UI checklist, preview per pull request), D-53 and D-58 (⋯ on the selected row), D-55 (bars stay), D-67, D-80, D-83, D-86, D-106, D-132 (← Back in Focus), D-137 to D-140, D-143, D-145, D-148 (tutorial texts), D-158 to D-162 (texts and resources), D-194.

**Queued (36).** D-5, D-129 ("Capture: the rest of the sheet"); D-6, D-9, D-88, D-89, D-99, D-122, D-188, D-195 ("The rest of the outline screen", "Archive sketches"); D-11, D-78 ("Notes: `##` moves the rest into the note"); D-12, D-97, D-98, D-101, D-103, D-104, D-105, D-186 (Search in "The rest of the outline screen"); D-25 to D-29, D-96 ("Undo"); D-30 ("D-30: component library and tree component"); D-82 ("The inbox's theme 'Inbox'"); D-135, D-136, D-141, D-144, D-147 ("The rest of the tutorial"); D-153 ("Focus: `##` in the note"); D-179, D-180 ("Readable export and import").

**Later (62).** Release 1 core without an entry (decision 3): themes D-34 to D-36, D-65, D-92; tags D-14, D-15, D-90, D-177, D-178; relations and links D-13, D-114, D-121, D-154, D-175, D-176, D-190, D-191; the connection map D-168 to D-174; history D-85; conflicts D-22, D-23, D-127, D-165; exchange and pairing D-19 to D-21, D-182, D-187, D-193; several trees D-116, D-117, D-119, D-164; tree settings D-183 to D-185; feedback D-123, D-124; the export reminder D-126; reset D-189; Easy language D-146; right-to-left D-133 (parked 2026-11-17). May slip or out: views D-39, D-40, D-41, D-125; templates D-107 to D-113; copy and paste D-120; importing a tree into another D-84.

**Superseded (13).** D-10 (by D-18, D-151), D-17 (D-52), D-38 (D-39), D-44 (D-45), D-56, D-59, D-60, D-63, D-64, D-66 (D-151, D-166, D-167, D-178), D-81 (D-84), D-118 (D-164), D-149 (D-150).

**Lost (14).** D-7 (L3), D-43 (L10), D-61, D-62, D-70, D-74, D-152 (L1), D-72 (L4), D-150, D-156, D-157, D-192 (L2), D-166 (L6), D-181 (L9).
