# Review of the feature list in the work queue, 2026-12-12

TL;DR: the queue of `docs/plan/next-work.md` (main at `8e1f56d`) holds 48 entries of three kinds mixed in one list: work for an agent (about 32), decisions only the owner can make (about 12) and checks the owner runs on a borrowed or outdoor device (4). One entry is done, four wait for features that are not queued, the open findings of the latest clean-code review are not queued, and Undo, which three entries wait for, has no entry of its own. Almost every next feature lands in `OutlineScreen` (395 of 400 lines) or the Focus types, so the restructuring should start there. 14 findings, 10 cards for the owner, a proposed queue below. The owner decided all 10 cards on 2026-12-12 (marked at each card); `docs/plan/next-work.md` is rewritten from the proposed queue and these decisions.

## How the review ran

- One read-only reviewer that wrote none of the entries read AGENTS.md, ADR-097, `docs/design/README.md`, `docs/plan/next-work.md`, `docs/architecture.md` section 9 ("Release 1 scope" with decisions 3, 4 and 7, and the open decisions table), the D-n rows the entries name (D-11, D-46, D-54, D-78, D-87, D-93, D-115, D-117, D-122, D-131, D-151, D-155, D-160, D-161, D-177, D-196 to D-203), ADR-059, ADR-066, ADR-074, ADR-091 and ADR-095, and `docs/reviews/2026-12-09-tutorial-tree-font-and-note-line.md`.
- Each entry's source was checked against `main`: the git log, `src/` (events in `Domain/Outline/Events.cs`, type lengths, the texts) and the D-n rows the entry quotes.
- Design areas were taken from the types each entry will change, by reading `src/`; the numbers are line counts on `main`, not the measurement of the design baseline review, which runs in parallel.
- No code and no existing file was changed; the queue is not rewritten here.

## Design areas

| Area | Types on `main` | Entries that land there |
| --- | --- | --- |
| O: outline screen | Client.App `OutlineScreen` (395 of 400 lines), `LineEditor`, `Navigator`; Client `OutlinePage`, `OutlineLine` | toolbar on small phones, Notes `##`, capture (3 entries), More › Inbox, buttons for a selected line, announcements, rest of the outline screen, tree list, "Untitled", Focus after Done, pasting several lines, `\##` escape |
| F: Focus | Client.App `FocusTrail`, `PastedHeadings`, `TextChange`; Client `FocusPage` | Focus hint and message, keep writing after `##`, Focus as a document, Focus German texts |
| D: Domain and reference model | `Events`, `Projector`, `Projection`, `Tree`, `TreeBuilder`, `tests/secure/ThoughtTree.Domain.Model` | ADR-091 alignment, inbox marking in the reference model, open spec and property findings, step 2a, PF6 wording |
| P: persistence (new) | none yet; ports in Client.App, adapter in Client | slice 2, slice 3, new lessons in an existing tutorial |
| T: tutorial | `TutorialTree`, tutorial resources | tutorial through an import format, new lessons, rest of the tutorial, the German space word |
| H: harness, checks, docs | `tests/secure/ThoughtTree.Architecture.Rules`, spec hosts, CI, `docs/` | rest of the UI spec harness, checks for repeat findings, rest of the clean-code review, screenshots, wording after D-151 |

## Findings

**F1 · "Next clean-code review includes #49 (lesson 3 as a tree) and #51 (Inter base font)"**
What: done. `docs/reviews/2026-12-09-tutorial-tree-font-and-note-line.md` reviews #49, #51, #52 and #53, carried out in #58.
Proposal: remove the entry (card G).

**F2 · open findings of the 2026-12-09 review are in no entry**
What: that review leaves 53-A2, 53-A4, 53-U5 (in part) and 53-S2 open, and proposes checks in its "Overlap with earlier reviews" (`CloneRules` for `.razor.cs` and `app.css`, `SpecHelperRules` for When steps that join two verbs); "Checks for the repeat findings" does not list them. 53-A2 and 53-A4 sit in `OutlineScreen`.
Why: AGENTS.md section 4 lets no "Act on the review" item into the queue, so these get lost unless the restructuring or the checks entry takes them.
Proposal: 53-A2 and 53-A4 go into "Restructure where the next features land" (area O); 53-U5, 53-S2 and the two checks into "Checks for the repeat findings" (card H).

**F3 · three kinds of entries in one list**
What: owner decisions ("The full editing toolbar on small phones", "One German word for the space key", "Focus: German texts", "Inter italic and the heading's optical size", "Buttons for a selected line", "Screenshots that show what a pull request tests", "Keyboards on phones: review the UX question", "Pasting several lines into a title", "More › Inbox" (its card), "The `\##` escape in titles", "New lessons in an existing tutorial", "Check the More popover outdoors") and device checks ("Spike 2 on Safari", "Spike 3 on the devices", "Keyboard on the iPhone after Add here") sit between agent work.
Why: the coordinator starts one worker per entry; a worker on a decision entry can only write a card, and the owner sees the decisions scattered over the list.
Proposal: three lists: agent work in order, owner decisions with what each blocks, device checks for one session with the borrowed device (card A).

**F4 · Undo has no entry, three entries wait for it**
What: quick undo (ADR-059, ADR-067; ↩ slot of D-200) is one clause of "The rest of the outline screen". "Focus: the hint and the message with Undo" (D-155), "The `\##` escape in titles" (D-11's decision of 2026-12-07) and D-78's later quick undo wait for it; D-160 rule 5 ("a message with Undo is enough") assumes it. `ActionId` and `Reverts` exist in the Domain events; no undo command or bar button does.
Proposal: Undo as its own entry, size M to L, area O and D (card D).

**F5 · "Focus: the hint and the message with Undo" asks for what is not built**
What: the message offers Undo (D-155), but no undo exists and D-78 decided the first build of the `##` message without Undo; the entry also waits for the sketch of the Notes `##` message.
Proposal: build it without Undo as D-78 does, or after the Undo entry (card D); merge it with "Focus: after `##`, keep writing in the new item's note", which changes the same path in `FocusTrail` and `PastedHeadings` (area F).

**F6 · the Notes `##` cluster waits for two owner inputs**
What: "Notes: `##` moves the rest into the note" needs "The full editing toolbar on small phones" decided and a sketch of its message (D-78, D-203); "Capture: the rest of the sheet" holds the `##` and `@@` slots of the sheet; "Sketch the path from capture to details" waits until the owner has tried `##`, and "Focus as a document" waits for that sketch.
Why: the first feature after the restructuring is blocked unless the owner answers the toolbar card and sees the sketch while the reviews and the restructuring run.
Proposal: put the toolbar decision and the message sketch at the top of the owner list; take the `##` and `@@` slots out of "Capture: the rest of the sheet" and into the Notes `##` entry and a later `@@` entry; the order of `##` and the sketch is card E.

**F7 · ADR-091 events change after slice 2 would store them**
What: `Events.cs` still has `ItemDeleted` and `ItemRestored`; "Bring the Domain in line with ADR-091" replaces them with `item.lifecycle-changed`, and "The reference model learns the inbox marking" changes the reference model. Both are queued after "Slice 2: keep the tree on the device (local store)", which stores the log, and "Use ThoughtTree for ThoughtTree", where the owner's own tree goes in.
Why: ADR-085 lets formats change before release 1 and preview data is not migrated (decision 7, 2026-12-05), so a later event change drops the owner's stored tree.
Proposal: card B; "Open findings for the next spec and property change" joins whichever Domain spec change comes first, since both need the owner's approval of protected specs (ADR-035).

**F8 · the spec host's hooks are needed by slice 2 but sit in a list of harness work**
What: "Rest of the UI specification harness" says the hooks to load a state and control time are "needed from slice 2"; the entry is queued far after slice 2 and also holds the axe scan, the keyboard-only rerun, WebKit and Firefox and `Client.Rules`.
Proposal: split the hooks out, before slice 2 or as its first pull request; the rest stays harness work (card J).

**F9 · four entries wait for features that are not queued**
What: "The inbox's theme 'Inbox'" waits for themes (ADR-060), which have no entry; "Tree list from the name at the top" needs a second tree; "'Untitled' for a tree without visible items" needs archiving in the UI (and the two archive sketches); "Arrow keys in right-to-left reading" needs a right-to-left language, which release 1 does not have (English and German, decision 3; "Right-to-left interface" parked 2026-11-17).
Proposal: move each to a list "waiting for" with its trigger, or into the open item of the feature it waits for (card G).

**F10 · device checks are one session**
What: "Spike 2 on Safari", "Spike 3 on the devices" and "Keyboard on the iPhone after Add here" all need the borrowed iPhone or iPad; "Check the More popover outdoors" needs only the owner's phone.
Why: through spike 3 and the open decision "Identity and signed events", the borrowed device blocks "Rest of foundation step 2a", "Slice 3: encrypt local data" and the final formats of release 1; it is the longest chain in the queue.
Proposal: one device session; card I for the critical path.

**F11 · entries too large for one pull request**
What: "The rest of the outline screen" holds Search (an in-memory index, section 8), Undo, the rest of More, the item menu, dragging (D-88, D-89), the hand setting and a keyboard path still undecided (open question 21); "Checks for the repeat findings" holds eight checks over code and docs; "Rest of the UI specification harness" holds five parts; "Bring the Domain in line with ADR-091" changes events, the reference model, step texts and the canonical text.
Proposal: one entry per feature or check, each S to M; ADR-091 in two pull requests (events and projection; reference model and texts) (card J).

**F12 · small entries that belong together**
What: "One German word for the space key" and "Focus: German texts" are one pass of the owner over German texts (D-161); "Sketch: archived trees page" and "Sketch: restore view" are one archive sketch session (ADR-091, ADR-064); "Focus after Done on the last written line" and "Capture: back where the user was" both restore the focus and caret after a state ends (D-131, through `KeyboardFocus`, area O).
Proposal: merge each pair (card A covers the German texts; the others need no owner decision unless the owner wants them apart).

**F13 · "The tutorial through an import format" pulls the readable import forward**
What: the entry replaces `TutorialTree`'s outline and parser with a Markdown import (ADR-072) before "New lessons in an existing tutorial"; the readable import itself (decision 3, D-179, D-180) is not queued, and the entry already finds two open format points (more than six heading levels, a title starting with `#`).
Why: it is the first piece of the import, built for one user, the tutorial; its value is one parser instead of two.
Proposal: card F.

**F14 · release 1 core features have no entries**
What: of decision 3's core list, the queue holds the outline, Focus, the inbox and the tutorial; Undo (F4), search, several trees, tags, relations, the connection map, themes, history, conflicts, pairing and the file round trip, readable export and import, settings and feedback have none. "Use ThoughtTree for ThoughtTree" names search and moving the tree between devices as likely next.
Why: the order of decision 7 step 5 is "refined later"; without entries the restructuring after the reviews can only look at the entries it sees, all in areas O and F.
Proposal: card C (when the owner's own use starts) decides which of these come first; until then a short list "Release 1 features not queued yet" pointing at decision 3 keeps them visible without ordering them.

## Proposed queue

Agent work, first item next. Size: S (a day of agent work, one small pull request), M (one pull request), L (needs a split or several pull requests).

| # | Entry | Source | Why here | Depends on | Size | Area |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Two read-only reviews: the feature list and the code base | owner, 2026-12-10; ADR-097 | running | none | M | all |
| 2 | Restructure `OutlineScreen` where the next features land, with 53-A2 and 53-A4 | owner, 2026-12-10; ADR-097; F2 | entries 3, 4, 6, 9 and 10 land in area O, at 395 of 400 lines | 1, the owner's cards | M | O |
| 3 | Focus returns where the user was: after Done, and after the capture sheet closes | "Focus after Done …", "Capture: back where the user was"; D-131, D-87 | fixes, no owner input, area O after 2 | 2 | M | O |
| 4 | Announcements for indent, outdent and move | owner, 2026-12-06 | ready, small, accessibility is core | 2 | S | O |
| 5 | Bring the Domain in line with ADR-091, with the open spec and property findings; then the reference model learns the inbox marking | ADR-091; ADR-066; `2026-11-26-domain-core.md`; F7 | before slice 2 stores events (card B) | owner approval of specs (ADR-035) | L, two pull requests | D |
| 6 | Spec host hooks to load a state and control time | "Rest of the UI specification harness"; F8 | slice 2 needs them | none | M | H |
| 7 | Slice 2: keep the tree on the device (local store), with collapsed items per tree | owner, 2026-12-05; ADR-013 | step 4 of decision 7; the owner's own use starts after it (card C) | 5, 6; stored-format cards (ADR-097) | L | P |
| 8 | Checkpoint: Use ThoughtTree for ThoughtTree | owner, 2026-12-07 | owner's goal; picks the next slices from F14 | 7 | owner | none |
| 9 | Undo: quick undo, the ↩ slot, Ctrl+Z | ADR-059, ADR-067, D-200; F4 | three entries wait for it (card D) | 5 | M to L | O, D |
| 10 | Notes: `##` moves the rest into the note | owner, 2026-12-07; D-11, D-78, D-200 | first Notes feature; the owner tries it before the sketch of 12 | toolbar decision, message sketch | M | O |
| 11 | Focus: `##` in the note shows the hint, then the message, and the caret moves into the new item's note | D-155, owner 2026-12-09; F5 | same path as 10 in Focus | 10; 9 if the message offers Undo (card D) | M | F |
| 12 | Sketch the path from capture to details, then Focus as a document | owner, 2026-12-07 and 2026-12-08; D-155, D-202 | after the owner tried 10 and 11 (card E) | 10, 11 | sketch, then L | F |
| 13 | Capture: the empty inbox's sentence (D-129) | "Capture: the rest of the sheet" | the part ready without other features | none | S | O |
| 14 | The tutorial through an import format, then new lessons in an existing tutorial | owner, 2026-12-08; D-197; ADR-095 | card F; ADR-095 is decided with slice 2 | 7; ADR-095 decided | L | T, P |
| 15 | Search on the device | decision 3; D-97; "The rest of the outline screen" | likely after the checkpoint (8) | 8 | L | O, new |
| 16 | The rest of the outline screen, one entry each: the rest of More, the item menu entries, dragging, the hand setting | D-52, D-53, D-58, D-88, D-89, D-122 | after the checkpoint picks its order | 8 | M each | O |
| 17 | Archive sketches: archived trees page and restore view | ADR-091; F12 | before release 1; then "Untitled" | 5 | sketch | O |
| 18 | Word PF6 for late events | owner, 2026-11-28 | docs only, before step 2a closes | none | S | H |
| 19 | Rest of foundation step 2a, then slice 3: encrypt local data | decision 7; ADR-087, ADR-091 | blocked by identity (card I) | device session, identity ADR | L | D, P |
| 20 | Checks for the repeat findings, one entry per check, with those of 2026-12-09 | AGENTS.md section 4; F2 | harness, any time between features | none | S each | H |
| 21 | The rest of the UI specification harness: axe scan, keyboard-only rerun, WebKit and Firefox, `Client.Rules` | architecture.md section 8 | harness | none | M each | H |
| 22 | Wording after D-151 | found 2026-12-07 | docs only; the D-78 wording is needed by 10 | owner review (ADR-035) | S | H |
| 23 | Rest of the clean-code review (T4, H3, H4) | `2026-11-26-clean-code.md` | after the owner answers its questions | owner | S each | H |
| 24 | The rest of the tutorial | D-143, D-197, ADR-074 | lessons come with their features | each feature | S each | T |

Owner decisions, with what each blocks: the full editing toolbar on small phones (blocks 10); the message sketch of Notes `##` (blocks 10, 11); German texts, the space key word included (blocks nothing, before release 1); Inter italic and optical size; buttons for a selected line (blocks part of 16); screenshots that show what a pull request tests; keyboards on phones; pasting several lines into a title; More › Inbox (its card); the `\##` escape (with 9); new lessons in an existing tutorial (ADR-095; blocks 14).

Device checks, one session: Spike 2 on Safari, Spike 3 on the devices, keyboard on the iPhone after Add here (borrowed iPhone or iPad; blocks 19); the More popover outdoors (the owner's phone).

Waiting for (card G): the inbox's theme (themes); the tree list from the name (a second tree); "Untitled" (archiving in the UI); arrow keys in right-to-left reading (a right-to-left language).

## Cards for the owner

**Card A · one list or three (F3, F10, F12)**
- (a) Three lists in `docs/plan/next-work.md`: agent work in order, owner decisions with what each blocks, device checks. The coordinator starts workers only from the first; the owner sees the decisions in one place. Risk: a decision list that nobody orders goes stale.
- (b) Owner decisions move to `docs/architecture.md` section 9 (open decisions) or the open questions of `docs/ux-concept.md`; the queue keeps agent work and points there. One home per decision; risk: `docs/**` needs the owner's review for every move.
- (c) As it is, one list. No change; workers keep meeting entries they can only turn into cards.
- **Decision (owner, 2026-12-12):** two queues: the device checks in a list of their own, worked on when an iPhone or iPad is at hand; the main queue stays one list, and each entry carries a marker, `decision` or `task` (with card G's `waiting`); each `decision` entry names the entries it blocks (confirmed by the owner the same day). None of (a) to (c) as written.

**Card B · ADR-091 alignment and the inbox marking before or after slice 2 (F7)**
- (a) Before slice 2: the stored events match ADR-091 from the first stored tree. Slice 2 starts later, after an L-sized Domain change that needs the owner's approval of protected specs.
- (b) After slice 2, as queued: slice 2 comes sooner. Every tree stored before the change is lost when the events change (ADR-085, preview not migrated), the owner's own included.
- (c) Slice 2 as queued, but "Use ThoughtTree for ThoughtTree" starts only after the alignment. Slice 2 sooner, no loss of the owner's real tree; risk: the owner tries slice 2 with data that will go.
- **Decision (owner, 2026-12-12):** (a), the alignment with ADR-091, with the inbox marking in the reference model, before slice 2.

**Card C · when the owner's own tree goes in (F7, F14)**
- (a) After slice 2: real use and feedback early. Format changes until release 1 (ADR-091 events, the payload wrapper of step 2a, encryption) can drop the tree, unless a readable export comes first.
- (b) After slice 2 plus a readable export (Markdown or JSON, decision 3): the tree survives format changes by export and import. Pulls export (and import back) before search; the import is L.
- (c) After slice 3 and step 2a: the stored formats are near final. Real use waits for the device session (card I), the longest chain in the queue.
- **Decision (owner, 2026-12-12):** (b), the owner's own tree after slice 2 plus a readable export and import; the export comes before search.

**Card D · Undo (F4, F5)**
- (a) Undo as its own entry right after slice 2: the Focus message and D-78 can offer Undo when built; the `\##` escape can be decided with it. Notes `##` comes one entry later.
- (b) Undo stays in "The rest of the outline screen": Notes and Focus messages ship without Undo, as D-78 decided for its first build, and get it later. D-155's message and D-160 rule 5 hold only after that.
- (c) Undo before slice 2: everything after it can offer Undo. Slice 2 and the owner's own use come later.
- **Decision (owner, 2026-12-12):** (c), Undo as its own entry before slice 2.

**Card E · Notes `##` before or after the sketch of the path from capture to details (F6)**
- (a) `##` first, as queued: the owner tries it on the phone before the sketch, as the entry says. What the sketch decides may change `##`, its message or capture.
- (b) The sketch first: `##`, the Focus items and capture follow one flow. The sketch is drawn without the experience of `##` on the phone.
- **Decision (owner, 2026-12-12):** (b), the sketch of the path from capture to details (Focus as a document) before Notes `##`.

**Card F · the tutorial through an import format (F13)**
- (a) Build it before new lessons, as queued: one parser instead of two, the first piece of the readable import. L; the import's open format points (heading levels, escaping `#`) get decided for the tutorial first.
- (b) Keep `TutorialTree` until the readable import is built, then switch: no early import. New lessons are built on `TutorialTree` and its lesson keys move later.
- (c) Drop it: the tutorial keeps its own format. No coupling to the import; two parsers stay.
- **Decision (owner, 2026-12-12):** (a), the tutorial through the readable import format before new lessons.

**Card G · drop the done entry and park entries that wait for unqueued features (F1, F9)**
- (a) Remove "Next clean-code review includes #49 and #51" and move the four waiting entries (inbox theme, tree list, "Untitled", right-to-left arrow keys) to a list "Waiting for" with their trigger. The queue shows only startable work; risk: a waiting entry is missed when its feature lands.
- (b) Remove the done entry and record the four as open points in the ADR or D-n row of the feature they wait for (ADR-060, ADR-010, ADR-091, D-133). One home each; `docs/**` needs the owner's review.
- (c) Remove only the done entry; the four stay where they are.
- **Decision (owner, 2026-12-12):** remove the done entry (its review was carried out in #58); the four waiting entries stay in the main queue with a third marker, `waiting: <trigger>`, and the coordinator skips them until the feature they wait for is merged.

**Card H · the open findings of the 2026-12-09 review (F2)**
- (a) 53-A2 and 53-A4 into the restructuring of `OutlineScreen`; 53-U5, 53-S2 and the two proposed checks into "Checks for the repeat findings". Nothing new in the queue; the restructuring grows.
- (b) One entry for them, as a design finding moved to the queue by the owner (AGENTS.md section 4 allows only that). Visible on its own; one more entry.
- (c) Leave them as recorded in the review. Nothing queued; they are found again in the next review.
- **Decision (owner, 2026-12-12):** (a).

**Card I · the borrowed iPhone or iPad on the critical path (F10)**
- (a) Keep waiting for a borrowed device; one session runs spike 2, spike 3 and the keyboard check. No cost; step 2a, slice 3 and the final formats wait for the date.
- (b) The one-month cloud device plan named in the open decision "Safari (iPhone and iPad) support" as fallback. Costs money; the spikes' device runner has to run there, and the keyboard check needs a real touch keyboard.
- (c) Settle "Identity and signed events" from the Chrome and Firefox results with a condition that a Safari result reopens it. Step 2a can start; risk: a Safari result outside the decision rule reopens identity and the wrapper.
- **Decision (owner, 2026-12-12):** (c), settle "Identity and signed events" from the Chrome and Firefox results with a condition that a Safari result reopens it; step 2a can start; the device checks go to the device queue (card A).

**Card J · split the large entries (F8, F11)**
- (a) One entry per feature or check: Undo, Search, the rest of More, the item menu, dragging, the hand setting; each check; each harness part, the spec host hooks before slice 2; ADR-091 in two pull requests. The queue grows by about 15 entries, each one pull request.
- (b) Keep the bundles; each worker takes the next part and leaves the rest in the entry. Short queue; the order inside a bundle is the worker's choice.
- (c) Split only what has a dependency: the spec host hooks before slice 2 and Undo (card D); the rest stays bundled.
- **Decision (owner, 2026-12-12):** (c), split only what blocks: the spec host hooks before slice 2 as their own entry, and Undo (card D); the other bundles stay.
