# Next work

The queue of work items, first item next. It only orders the work and points to where it is decided: the step order in
`docs/architecture.md` section 9 ("Release 1 scope", decision 7, "Order of foundation work"), the open findings in `docs/reviews/`, the open
decisions in `docs/architecture.md` section 9. When an item is done, remove it; add new work you find, with its source
(AGENTS.md section 4).

1. **Slice 2: keep the tree on the device (local store)** (owner, 2026-12-05): step 4 of decision 7.
2. **Slice 3: encrypt local data** (owner, 2026-12-05): steps 3 and 4 of decision 7; needs the payload wrapper of
   step 2a (item 8, "Rest of foundation step 2a") and the padding of step 3 named there.
3. **Spike 2 on Safari** (owner, 2026-11-29): run the device runner on an iPhone or iPad (borrowed device, report
   section 5), since every installed app there runs on WebKit. Before release 1 fixes the stored formats; a result
   outside the decision rule reopens ADR-091.
4. **Spike 3 on the devices** (owner, 2026-11-28; waits for the owner's Safari run): the desktop run (2026-11-30) and
   the phone and the tablet in Chrome and Firefox (2026-12-02) are done (`docs/spikes/spike-3-report.md`). Run the
   device runner (report section 5) in Safari on a borrowed iPhone or iPad, together with item 3; pull request #27,
   which publishes the device site (report section 5), stays open until then. Then settle the open decision "Identity
   and signed events" (`docs/architecture.md` section 9), with the open check of the owner's note of 2026-12-04 there
   (Web Crypto offering ML-KEM or ML-DSA), in one `Proposed` ADR, with the glossary entries of G1
   and the condition of card A (`docs/reviews/2026-11-30-spike-3-docs.md`).
5. **Rest of the clean-code review** (`docs/reviews/2026-11-26-clean-code.md`): its refactoring order is done except
   H1, which waits for "Decide where doc comments stay". Left outside that order, not protected: T4 (one naming form for securing tests), H3 (one
   public type per file), H4 (spec conventions as a rule, with the extension that `docs/reviews/2026-12-05-slice-1-outline.md` proposes for S3); each sets a convention, so the owner answers its questions
   first.
6. **Open findings for the next spec and property change** (`docs/reviews/2026-11-26-domain-core.md`, rows marked "Next
   spec change" and "Next property change"), together with S3 to S7 of `docs/reviews/2026-11-26-clean-code.md` (one
   spec helper, one tree renderer, scenarios in the class of their topic, the snapshot class name, Given/When/Then in
   the INV-11 specs; owner, 2026-11-26). Spec changes need the owner's approval (ADR-035).
7. **Word PF6 for late events** (owner, 2026-11-28; open decision "Limits of late events and large trees" in
   `docs/architecture.md` section 9, direction set): reword PF6 (section 10) after what the approach promises, before
   foundation step 2a closes ("Rest of foundation step 2a"). The size hint, the notice with progress and the suggestion of a tree of its own
   are deferred until late batches show up as a problem (owner, 2026-11-29); no sketch or code before then.
8. **Rest of foundation step 2a**: the payload wrapper and INV-9 to INV-14, INV-13 first (same event id with different
   content), after ADR-091 (accepted 2026-11-29), which changes what "content" means, and the open decision "Identity
   and signed events" (spike 3), which adds a signature to the wrapper. `docs/architecture.md` section 9 ("Release 1
   scope", decision 7) and the invariant catalogue in section 8. Padding of event payloads and content blobs (ADR-087)
   follows in step 3; its tests carry `ADR-087` and `ADR-092`, and ADR-081 needs a tagged test before release 1 (card B
   of `docs/reviews/2026-11-29-doc-pointer-rules.md`).
9. **Bring the Domain in line with ADR-091** (found when ADR-091 was accepted, 2026-11-29): new specs first
   (`tests/specify`; changing existing ones needs the owner's approval, ADR-035), then `item.lifecycle-changed` and
   `tree.lifecycle-changed` in place of `item.deleted` and `item.restored`, and hiding below an archived ancestor; the
   protected test files and the reference model change with it (owner's approval, ADR-035), the INV-5 check with them; with the events, `Log.Delete`, the step texts, the canonical text (`deleted true`) and `RULES.md` take the archive terms, and the reference model's node names of T4 with them (owner, 2026-11-29, card 1 and T4 of `docs/reviews/2026-11-29-item-10-sweep.md`). Content blobs and
   erasure follow with the payload wrapper ("Rest of foundation step 2a").
10. **Checks for the repeat findings** (`docs/reviews/2026-11-29-item-10-sweep.md`, "Overlap with earlier reviews";
   AGENTS.md section 4, a repeat becomes a check): `NameRules` for names of id-typed values (T3).
   From `docs/reviews/2026-11-30-spike-3-docs.md` ("Overlap with earlier reviews"): `OpenWordingRules` for aging
   wording in the prose of `docs/architecture.md` and the spike reports (R13, A4).
   From `docs/reviews/2026-12-03-spike-3-review-fixes.md` ("Overlap with earlier reviews"): `ReportNumberRules` for
   hand-written report prose (R5 there); a harness that writes the figures of a report's section 1 (R4 and R5 of
   the 2026-11-30 review), if still wanted after `ReportNumberRules`; `RepeatedProseRules` for runs of words that
   the queue repeats from another file under `docs/` (Q1, A2).
   From `docs/reviews/2026-12-04-measurement-rule-fixes.md` ("Overlap with earlier reviews"): `AdrHeaderRules` for the
   header lines of `docs/adr/` (F2), `MarkedNumberRules` for marked numbers in why lines (E1).
11. **Decide where doc comments stay** (owner, 2026-11-26, after the clean-code review): the owner wants code readable at
   first glance and finds summaries clutter. Open: summaries in spec classes, secure tests and `src/`; what carries the
   ADR and INV links instead (traits, an attribute, `applies_to`); timing open. The clean-code review's H1 (summary
   check) and S2 (spec summaries) depend on it.
12. **Sketch: archived trees page** (owner, 2026-11-28; ADR-091, "Archive, content and erasure" in
   `docs/architecture.md` section 9): More › Trees › Archived trees…, with restoring a tree (ADR-064), and where a tree is archived: the tree's ⋯ in D-119 has no Archive yet (found by the independent review, 2026-11-29). Before release 1,
   not needed for the first preview deployment.
13. **Sketch: restore view** (ADR-091, "Archive, content and erasure" in
   `docs/architecture.md` section 9; found by the independent review, 2026-11-28): the list of archived items
   with Restore and Erase permanently (ADR-064). Before release 1, not needed for the first preview deployment; the question
   before erasing needs no sketch (owner, 2026-11-28).
14. **Rest of the UI specification harness** (found in slice 1, 2026-12-05; `docs/architecture.md` section 8): the axe
   scan after every step (Deque.AxeCore.Playwright, MPL-2.0, allowed in tests by ADR-050), the keyboard-only rerun,
   WebKit and Firefox in the push gate, the spec host's hooks to load a state and control time (needed from slice 2),
   screenshots from the specs for pull requests (ADR-064, D-46; until then the preview link stands in, ADR-093), the component rules in `Client.Rules`.
15. **The rest of the outline screen** (found in slice 1, 2026-12-05; sketched or decided, left out to keep slice 1
   thin): capture 📥 and the inbox (D-4, D-52, ADR-066), Search, Undo and More in the bottom bar (D-52), the row's ⋯ and
   item menu (D-53, D-58), expand and collapse arrows (D-71), dragging
   (D-88, D-89), the tree's name at the top (D-115), the hand setting (D-52); the keyboard path for moving a line once
   the owner decides it (open question 21 in `docs/ux-concept.md`, deferred 2026-12-05).
16. **Keyboard on the iPhone after Add here** (found in slice 1, 2026-12-05): Safari raises the keyboard only for a
   focus set inside the tap, and the client sets it after rendering; check on the borrowed device with items 3 and 4.
17. **The rest of the tutorial** (found with the tutorial as first data, 2026-12-05; D-143, ADR-074): lessons 2 and 4
   to 8 come with their features, the Welcome's line that thoughts stay on the device and are protected (D-134) with
   slices 2 and 3, the link to "My thoughts" in lesson 9 (D-145) with a second tree; the owner's wording of lessons 1,
   3 and 9 in pull request #29.
