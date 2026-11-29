# Next work

The queue of work items, first item next. It only orders the work and points to where it is decided: the step order in
`docs/architecture.md` section 9 ("Release 1 scope", decision 7, "Order of foundation work"), the open findings in `docs/reviews/`, the open
decisions in `docs/architecture.md` section 9. When an item is done, remove it; add new work you find, with its source
(AGENTS.md section 4).

1. **Spike 2 on Safari** (owner, 2026-11-29): run the device runner on an iPhone or iPad (borrowed device, report
   section 5), since every installed app there runs on WebKit. Before release 1 fixes the stored formats; a result
   outside the decision rule reopens ADR-091.
2. **Spike 3: signed events** (owner, 2026-11-28; open decision "Identity and signed events" in `docs/architecture.md`
   section 9). Reuses the harness of spikes 1 and 2. Measure on the owner's phone and tablet (Chrome,
   Firefox, Safari): (1) Web Crypto support for Ed25519 and ECDSA P-256 with a non-extractable private key; (2) replay of
   100,000 events with a signature check per event and per content blob, against spike 1's baseline; (3) signing a sync
   batch of 1,000 events; (4) the pairing code with a single-use, expiring vouching token for the new device, against the QR size of ADR-087.
   The agent builds the spike and a desktop run; the device runs need the owner.
3. **Rest of the clean-code review** (`docs/reviews/2026-11-26-clean-code.md`): its refactoring order is done except
   H1, which waits for "Decide where doc comments stay". Left outside that order, not protected: T4 (one naming form for securing tests), H3 (one
   public type per file), H4 (spec conventions as a rule); each sets a convention, so the owner answers its questions
   first.
4. **Open findings for the next spec and property change** (`docs/reviews/2026-11-26-domain-core.md`, rows marked "Next
   spec change" and "Next property change"), together with S3 to S7 of `docs/reviews/2026-11-26-clean-code.md` (one
   spec helper, one tree renderer, scenarios in the class of their topic, the snapshot class name, Given/When/Then in
   the INV-11 specs; owner, 2026-11-26). Spec changes need the owner's approval (ADR-035).
5. **Word PF6 for late events** (owner, 2026-11-28; open decision "Limits of late events and large trees" in
   `docs/architecture.md` section 9, direction set): reword PF6 (section 10) after what the approach promises, before
   foundation step 2a closes (item 7). The size hint, the notice with progress and the suggestion of a tree of its own
   are deferred until late batches show up as a problem (owner, 2026-11-29); no sketch or code before then.
6. **Act on the review** (`docs/reviews/2026-11-29-blob-buckets-docs.md`; owner, 2026-11-29, card A (b) and card B (b); ADR-092 is folded into
   ADR-087, so the ADR index and every pointer to ADR-092 change with it, owner 2026-11-29):
   its findings B1 to B14 in its order of fixes, before the payload wrapper (item 7), which follows ADR-092; the
   `DocPointerRules` check with `eng/open-wording.txt` and the two proposed AGENTS.md rules from its section "Overlap
   with earlier reviews"; with B14, the stale pointer in line 3 of `docs/spikes/spike-2-report.md`. ADR, README and
   report edits are protected (owner review, ADR-035).
7. **Rest of foundation step 2a**: the payload wrapper and INV-9 to INV-14, INV-13 first (same event id with different
   content), after ADR-091 (accepted 2026-11-29), which changes what "content" means, and the open decision "Identity
   and signed events" (spike 3), which adds a signature to the wrapper; content blobs padded per ADR-092;
   `docs/architecture.md` section 9 ("Release 1 scope", decision 7) and the invariant catalogue in section 8.
8. **Bring the Domain in line with ADR-091** (found when ADR-091 was accepted, 2026-11-29): new specs first
   (`tests/specify`; changing existing ones needs the owner's approval, ADR-035), then `item.lifecycle-changed` and
   `tree.lifecycle-changed` in place of `item.deleted` and `item.restored`, and hiding below an archived ancestor; the
   protected test files and the reference model change with it (owner's approval, ADR-035), the INV-5 check with them; with the events, `Log.Delete`, the step texts, the canonical text (`deleted true`) and `RULES.md` take the archive terms, and the reference model's node names of T4 with them (owner, 2026-11-29, card 1 and T4 of `docs/reviews/2026-11-29-item-10-sweep.md`). Content blobs and
   erasure follow with the payload wrapper (item 7).
9. **Checks for the repeat findings** (`docs/reviews/2026-11-29-item-10-sweep.md`, "Overlap with earlier reviews";
   AGENTS.md section 4, a repeat becomes a check): `NameRules` for names of id-typed values (T3), and the two proposed
   AGENTS.md rules where no check can catch the kind: one tree renderer per purpose (S5), summaries that keep a renamed
   term (S4).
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
