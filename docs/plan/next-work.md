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
  - `waiting: <trigger>`: skipped until the feature named as its trigger is merged; then it becomes `task` or `decision`.
- The device queue holds the checks that need an iPhone or iPad; it is worked on only when the owner says such a device is at hand.

One pull request per item from `main`. The three preview slots of the
Free plan limit the work in progress: read-only jobs (no push) run at any time; a job that will open a pull request
with a preview starts only if a slot is free by the time it pushes; merging frees a slot, starting does not (owner,
2026-12-06).

## Main queue

- **D1: one state type for what the outline screen does** · `task` (owner, 2026-12-12; card A of
  `docs/reviews/2026-12-12-design-baseline.md`, D1; ADR-097, "Restructure first"): the restructuring of `OutlineScreen`
  before the next features (owner, 2026-12-10), with D2 to D5 of that review where they fit and 53-A2 and 53-A4 of
  `docs/reviews/2026-12-09-tutorial-tree-font-and-note-line.md` (card H of the feature-list review). Specs first for
  the two reachable states of D1. Its design note decides records or an enum, whether `StateSwitchRules` is extended,
  card C of the design baseline (`ILineScope`'s three questions), and the owner's question whether `LineEditor`
  becomes "dumb": text and caret only, it reports key events, the modes decide, `ILineScope` goes, one small handler
  per mode so `OutlineScreen` does not grow.
- **The capture sheet's own browser history entry** · `task` (owner, 2026-12-12; card B of the design baseline; D-87):
  the device's back closes the sheet on every page, through `IBrowserPage` with a UI spec, in step with the addresses of
  Focus pages.
- **Focus returns where the user was** · `task` (found writing the full-width spec, now D-198, 2026-12-06; found with
  "Build capture: 📥 and the inbox", 2026-12-08; D-54, D-131; feature-list review, F12): after Done, a tap on the line
  just written selects it, but the focus check of the specs fails; closing the capture sheet reopens the edited line,
  but the caret goes where the browser puts it, not where it was; capturing while writing in Focus does not return to
  the field.
- **Announcements for indent, outdent and move** · `task` (owner, 2026-12-06): live-region announcements when a line is
  indented, outdented or moved.
- **Size of partial types** · `task` (owner, 2026-12-12; card D of the design baseline, D7): `SizeRules` counts a
  partial type whole and covers the spec helpers; `Phone` is split (D7) or listed in `eng/size-limits.txt` with a
  review; `eng/measure/measure_types.py` counts partial types whole.
- **Bring the Domain in line with ADR-091** · `task` (found when ADR-091 was accepted, 2026-11-29; before slice 2,
  card B of the feature-list review): new specs first
  (`tests/specify`; changing existing ones needs the owner's approval, ADR-035), then `item.lifecycle-changed` and
  `tree.lifecycle-changed` in place of `item.deleted` and `item.restored`, and hiding below an archived ancestor; the
  protected test files and the reference model change with it (owner's approval, ADR-035), the INV-5 check with them; with the events, `Log.Delete`, the step texts, the canonical text (`deleted true`) and `RULES.md` take the archive terms, and the reference model's node names of T4 with them (owner, 2026-11-29, card 1 and T4 of `docs/reviews/2026-11-29-item-10-sweep.md`). With it:
  the live children in one query (D6 of the design baseline); the open findings for the next spec and property change
  (`docs/reviews/2026-11-26-domain-core.md`, rows marked "Next spec change" and "Next property change", and S3 to S7 of
  `docs/reviews/2026-11-26-clean-code.md`; owner, 2026-11-26); then the reference model learns the inbox marking:
  `RULES.md` reports `tree.inbox-set` as an unknown event type, its rules (ADR-066, and a marking of an unknown item
  reported as the Domain does) need the owner's approval, then the generators add the marking (found with "Build
  capture: 📥 and the inbox", 2026-12-08). Content blobs and erasure follow with the payload wrapper ("Rest of
  foundation step 2a").
- **Spec host hooks to load a state and control time** · `task` (found in slice 1, 2026-12-05; card J of the
  feature-list review; `docs/architecture.md` section 8): needed by slice 2.
- **The full editing toolbar on small phones** · `decision` · blocks: "Undo", "Notes: `##` moves the rest into the note" (owner, 2026-12-06; D-200): D-54's nine slots
  left of ✓ are about 34 px wide on a 360 px phone; whether the full list shrinks, scrolls or wraps is open. Decide
  before ↩ ↪ `##` `@@` fill their slots.
- **The `\##` escape in titles** · `decision` · blocks: "Undo" (owner, 2026-12-07): the open point of D-11's decision of 2026-12-07, with Undo or Markdown in titles.
- **Undo** · `task` (card D of the feature-list review, F4; ADR-059, ADR-067; D-200): quick undo, the ↩ slot and
  Ctrl+Z, before slice 2.
- **New lessons in an existing tutorial** · `decision` · blocks: "The tutorial through the import format" (owner, 2026-12-06; D-197, ADR-095 Proposed, open decision of the same
  name in `docs/architecture.md` section 9): with "Slice 2: keep the tree on the device (local store)", the owner chooses among the options of ADR-095, before
  release 1 fixes the stored formats; their specs and events follow "The tutorial through the import format".
- **Slice 2: keep the tree on the device (local store)** · `task` (owner, 2026-12-05): step 4 of decision 7; it keeps the collapsed items too, per tree (ADR-013; found with "Expand and collapse", 2026-12-06).
- **Readable export and import** · `task` (owner, 2026-12-12; card C of the feature-list review; decision 3, D-179,
  D-180, ADR-072): before the owner's own tree goes in, so it survives format changes; before search.
- **Use ThoughtTree for ThoughtTree** · `decision` · blocks: "The rest of the outline screen" (owner, 2026-12-07; goal): the owner moves the product work into
  ThoughtTree, starting from `docs/ux/owner-product-tree.md`. After "Readable export and import", check with the owner
  what is still missing (likely search and moving the tree between phone and desktop, ADR-074; decision 3's core list
  names the rest, F14 of the feature-list review) and queue it; each slice before is checked against this goal.
- **The tutorial through the import format** · `task` (owner, 2026-12-08; D-197, D-155; card F of the feature-list
  review): the tutorial comes in through the readable import (for example Markdown headings with their notes, D-155, ADR-072)
  instead of its own indented outline and parser (`TutorialTree`). Found while looking at it: Markdown reaches six
  heading levels, deeper levels come through nested imports (owner; ADR-072 reads them as nested lists); a title that starts with `#` (lesson 3 teaches
  `##`) needs escaping. Before new lessons, whose lesson keys the format then has to carry
  (ADR-095).
- **Sketch the path from capture to details** · `task` (owner, 2026-12-07; card E of the feature-list review): before
  "Notes: `##` moves the rest into the note", think through the flow from capturing a thought to adding its details,
  Focus as a document included (sketches first, ADR-064); the owner's own product tree is the real case (`docs/ux/owner-product-tree.md`). Note (owner,
  2026-12-08): capture (📥 and the inbox) was built before this sketch; what the sketch decides may change it.
- **Wording after D-151** · `task` (found planning the Notes slice, 2026-12-07): D-10, D-56, D-60, D-63, D-72, D-77, D-78,
  D-121 and D-132 in `docs/ux-concept.md` still name "Open" and the detail page that D-151 replaced; bring their wording in line with D-151 (owner review, ADR-035).
- **Notes: `##` moves the rest into the note** · `task` (owner, 2026-12-07; D-11, D-78, D-200): the split when editing the
  title ends, appended on a new line to an existing note, with the confirmation of D-78 (its "Open" button: see
  "Wording after D-151"); the `##` slot of the editing toolbar and of the capture sheet's toolbar (D-75). The confirmation is a message with a button, the first after the capture message (D-203): a sketch first
  (ADR-064, D-99, D-160), after "Sketch the path from capture to details". Needs "The full editing toolbar on small phones" decided before `##` fills its slot. With it, lesson 3 shows its approved `##` line (D-197).
- **Focus: `##` in the note** · `task` (found building "Notes: Focus with its note", 2026-12-07; owner, 2026-12-09;
  D-155; F5 of the feature-list review): the hint "↵ new thought inside" while a `## ` line is typed, the message with
  Undo after it became a thought (its button waits for the sketch of "Notes: `##` moves the rest into the note", D-78,
  D-99, D-160), and the caret moves into the new item's note, so the user goes on writing its details without a tap.
- **Focus as a document** · `task` (owner, 2026-12-08; D-155, D-202): the rest of D-155's document look after its first step
  in D-202: the thoughts inside as headings, deeper thoughts as smaller headings, ● or ▾ marking them as thoughts, and
  their notes written in place, as "Sketch the path from capture to details" draws it.
- **Capture: the rest of the sheet** · `task` (found with "Build capture: 📥 and the inbox", 2026-12-08): the empty
  inbox's sentence (D-129), ready now; switching to another tree's inbox in the sheet (D-5) once there are several
  trees, and `@@` in the sheet's toolbar (D-75) with relations, stay in this item until then.
- **More › Inbox** · `decision` · blocks: nothing (found with "Build capture: 📥 and the inbox", 2026-12-08; ADR-066, D-68, D-122): the inbox's full
  item menu from the global menu, a MUST of ADR-066 the built capture does not meet yet; open the
  item menu of the inbox where it stands (leaving Focus first), or open the inbox in Focus as More › Tags does (D-177),
  which needs ADR-066 changed.
- **The rest of the outline screen** · `task` (found in slice 1, 2026-12-05; sketched or decided, left out to keep slice 1
  thin): Search on the device (decision 3, D-97; after "Readable export and import", card C of the feature-list review), the rest of More (D-52, D-122), the row's ⋯ and
  item menu (D-53, D-58) beyond Focus (built, D-202), dragging
  (D-88, D-89), the hand setting (D-52) with More › Settings, mirrored by 📥 in the capture sheet; the keyboard path for moving a line once
  the owner decides it (open question 21 in `docs/ux-concept.md`, deferred 2026-12-05).
- **Buttons for a selected line** · `decision` · blocks: "The rest of the outline screen" (owner, 2026-12-06): outdent, indent, move up and move down also
  while a line is only selected, not only while editing (D-54; D-91, D-53/D-58, D-88, D-52). Options: in the bottom
  bar while selected, in the ⋯ menu, or as now; a sketch first (ADR-064).
- **Pasting several lines into a title** · `decision` · blocks: nothing (found with the editing state, 2026-12-06): a line break in a title acts as
  Enter (D-93), so a pasted text of several lines becomes one title without its breaks and a new empty line below it;
  decide whether a paste makes one item per line.
- **Keyboards on phones: review the UX question** · `decision` · blocks: nothing (owner, 2026-12-06, pull request #33; D-196): ↑, ↓, Home and End
  keep the browser's default in the tree and may scroll the outline a step; review whether that stays. Tab from the
  title field (found on an Android phone, 2026-12-06): Android hides the on-screen keyboard when the focus leaves the
  field, so a second Tab needs a physical keyboard; phone users tap the toolbar, TalkBack users swipe. Weigh the Tab
  path for keyboard users on tablets and desktops and for accessibility.
- **Archive sketches** · `task` (owner, 2026-11-28; ADR-091, "Archive, content and erasure" in `docs/architecture.md`
  section 9; found by the independent review, 2026-11-28 and 2026-11-29; F12 of the feature-list review): the archived
  trees page (More › Trees › Archived trees…, with restoring a tree, and where a tree is archived: the tree's ⋯ in
  D-119 has no Archive yet) and the restore view (the list of archived items with Restore and Erase permanently)
  (ADR-064). Before release 1, not needed for the first preview deployment; the question before erasing needs no
  sketch (owner, 2026-11-28).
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
- **Slice 3: encrypt local data** · `task` (owner, 2026-12-05): steps 3 and 4 of decision 7; needs the payload wrapper of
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
  WebKit and Firefox in the push gate, the component rules in `Client.Rules`; the screenshots for pull requests are on the preview (ADR-094).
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
  and 4 to 8 come with their features, in the outline of D-197 under the top-level item "Tutorial" (D-199); the
  Welcome's line that thoughts stay on the device and are protected (D-134) with slices 2 and 3, the link to "My
  thoughts" in lesson 9 (D-145) with a second tree; the owner's wording of lessons 1, 3 and 9 in pull request #29.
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

## Device queue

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
