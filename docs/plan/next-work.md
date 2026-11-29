# Next work

The queue of work items, first item next. It only orders the work and points to where it is decided: the step order in
`docs/architecture.md` section 9 ("Release 1 scope", decision 7, "Order of foundation work"), the open findings in `docs/reviews/`, the open
decisions in `docs/architecture.md` section 9. When an item is done, remove it; add new work you find, with its source
(AGENTS.md section 4).

1. **Act on the review** `docs/reviews/2026-11-29-item-10-sweep.md` (owner decisions 2026-11-29): its refactoring
   order steps 1 to 4 (C1, C2, C4, T1, C5, H2, the rule H1 against a `_` arm over a state), the line for card 2 in
   AGENTS.md section 4b, card 3 (a PF6 reference that allocates about as much as the workload, re-measured), H3 with
   the owner (ADR-075), then the protected S1 to S4 and T3 to T5 with the owner's approval (ADR-035). Card 1 is part
   of item 9.
2. **Propose a smaller first bucket for content blobs** (owner, 2026-11-29, spike 2 report section 4): padding to
   ADR-087's 512 B makes typed text 310 % larger and a sync batch 53 % larger. Measure stored size and sync bytes for
   first buckets of 128 and 256 B with spike 2's dataset, weigh what finer sizes reveal about text length, then propose
   the change of ADR-087 with status `Proposed`. Before release 1 fixes the stored formats.
3. **Spike 2 on Safari** (owner, 2026-11-29): run the device runner on an iPhone or iPad (borrowed device, report
   section 5), since every installed app there runs on WebKit. Before release 1 fixes the stored formats; a result
   outside the decision rule reopens ADR-091.
4. **Spike 3: signed events** (owner, 2026-11-28; open decision "Identity and signed events" in `docs/architecture.md`
   section 9). Reuses the harness of spikes 1 and 2. Measure on the owner's phone and tablet (Chrome,
   Firefox, Safari): (1) Web Crypto support for Ed25519 and ECDSA P-256 with a non-extractable private key; (2) replay of
   100,000 events with a signature check per event and per content blob, against spike 1's baseline; (3) signing a sync
   batch of 1,000 events; (4) the pairing code with a single-use, expiring vouching token for the new device, against the QR size of ADR-087.
   The agent builds the spike and a desktop run; the device runs need the owner.
5. **Rest of the clean-code review** (`docs/reviews/2026-11-26-clean-code.md`): its refactoring order is done except
   H1, which waits for "Decide where doc comments stay". Left outside that order, not protected: T4 (one naming form for securing tests), H3 (one
   public type per file), H4 (spec conventions as a rule); each sets a convention, so the owner answers its questions
   first.
6. **Open findings for the next spec and property change** (`docs/reviews/2026-11-26-domain-core.md`, rows marked "Next
   spec change" and "Next property change"), together with S3 to S7 of `docs/reviews/2026-11-26-clean-code.md` (one
   spec helper, one tree renderer, scenarios in the class of their topic, the snapshot class name, Given/When/Then in
   the INV-11 specs; owner, 2026-11-26). Spec changes need the owner's approval (ADR-035).
7. **Word PF6 for late events** (owner, 2026-11-28; open decision "Limits of late events and large trees" in
   `docs/architecture.md` section 9, direction set): reword PF6 (section 10) after what the approach promises, before
   foundation step 2a closes (item 8). The size hint, the notice with progress and the suggestion of a tree of its own
   are deferred until late batches show up as a problem (owner, 2026-11-29); no sketch or code before then.
8. **Rest of foundation step 2a**: the payload wrapper and INV-9 to INV-14, INV-13 first (same event id with different
   content), after ADR-091 (accepted 2026-11-29), which changes what "content" means, and the open decision "Identity
   and signed events" (spike 3), which adds a signature to the wrapper;
   `docs/architecture.md` section 9 ("Release 1 scope", decision 7) and the invariant catalogue in section 8.
9. **Bring the Domain in line with ADR-091** (found when ADR-091 was accepted, 2026-11-29): new specs first
   (`tests/specify`; changing existing ones needs the owner's approval, ADR-035), then `item.lifecycle-changed` and
   `tree.lifecycle-changed` in place of `item.deleted` and `item.restored`, and hiding below an archived ancestor; the
   protected test files and the reference model change with it (owner's approval, ADR-035), the INV-5 check with them; with the events, `Log.Delete`, the step texts, the canonical text (`deleted true`) and `RULES.md` take the archive terms (owner, 2026-11-29, card 1 of `docs/reviews/2026-11-29-item-10-sweep.md`). Content blobs and
   erasure follow with the payload wrapper (item 8).
10. **Decide where doc comments stay** (owner, 2026-11-26, after the clean-code review): the owner wants code readable at
   first glance and finds summaries clutter. Open: summaries in spec classes, secure tests and `src/`; what carries the
   ADR and INV links instead (traits, an attribute, `applies_to`); timing open. The clean-code review's H1 (summary
   check) and S2 (spec summaries) depend on it.
11. **Sketch: archived trees page** (owner, 2026-11-28; ADR-091, "Archive, content and erasure" in
   `docs/architecture.md` section 9): More › Trees › Archived trees…, with restoring a tree (ADR-064), and where a tree is archived: the tree's ⋯ in D-119 has no Archive yet (found by the independent review, 2026-11-29). Before release 1,
   not needed for the first preview deployment.
12. **Sketch: restore view** (ADR-091, "Archive, content and erasure" in
   `docs/architecture.md` section 9; found by the independent review, 2026-11-28): the list of archived items
   with Restore and Erase permanently (ADR-064). Before release 1, not needed for the first preview deployment; the question
   before erasing needs no sketch (owner, 2026-11-28).
