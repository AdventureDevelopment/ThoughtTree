# Next work

The queue of work items, first item next. It only orders the work and points to where it is decided: the step order in
`docs/architecture.md` section 9 ("Release 1 scope", decision 7, "Order of foundation work"), the open findings in `docs/reviews/`, the open
decisions in `docs/architecture.md` section 9. When an item is done, remove it; add new work you find, with its source
(AGENTS.md section 4).

1. **Accept or change ADR-091** (owner; open decision "Archive, content and erasure" in `docs/architecture.md` section 9).
   Spike 2 is decided (owner, 2026-11-29; `docs/spikes/spike-2-report.md`): content blobs, layout (3), now in the draft.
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
7. **Settle the open parts of "Limits of late events and large trees"** (owner, 2026-11-28; open decision in
   `docs/architecture.md` section 9, direction set): the PF6 wording, before foundation step 2a closes (item 8), and
   whether the notice shares the sketch of the rebuild progress. The threshold of the size hint is set when the hint is
   built, from the spike 2 indication (no dedicated phone run, owner 2026-11-29). The sketches and the code follow.
8. **Rest of foundation step 2a**: the payload wrapper and INV-9 to INV-14, INV-13 first (same event id with different
   content), after the open decisions "Archive, content and erasure" (ADR-091), which changes what "content" means, and "Identity
   and signed events" (spike 3), which adds a signature to the wrapper;
   `docs/architecture.md` section 9 ("Release 1 scope", decision 7) and the invariant catalogue in section 8.
9. **Decide where doc comments stay** (owner, 2026-11-26, after the clean-code review): the owner wants code readable at
   first glance and finds summaries clutter. Open: summaries in spec classes, secure tests and `src/`; what carries the
   ADR and INV links instead (traits, an attribute, `applies_to`); timing open. The clean-code review's H1 (summary
   check) and S2 (spec summaries) depend on it.
10. **One approved sweep over the protected test files** (owner, 2026-11-26): write out the one-letter names in
   `tests/specify/**` and the reference model (the files left in `eng/pending-renames.txt`, AGENTS.md section 4b), and
   turn `Item.Deleted` into the state `Lifecycle { Live, Archived }` (owner, 2026-11-27; the event types are renamed
   with the ADR of the open decision "Archive, content and erasure"), changed through one method per value instead of
   `WithDeleted(bool)` (AGENTS.md section 4b; its line in `eng/approved-primitives.txt` goes with it). In the reference
   model also (owner, 2026-11-26): `sb` written out, `IdOrNone` without `id.Value.Value`, `Quote` without its unreachable
   `null` branch, the `Report` field `Item` named `ItemId`; better names only, no restructuring towards the Domain's
   code, so the referee stays independent (ADR-035). Needs the owner's approval before it starts (ADR-035).
11. **Sketch: archived trees page** (owner, 2026-11-28; open decision "Archive, content and erasure" in
   `docs/architecture.md` section 9): More › Trees › Archived trees…, with restoring a tree (ADR-064). Before release 1,
   not needed for the first preview deployment.
12. **Sketch: restore view** (open decision "Archive, content and erasure" in
   `docs/architecture.md` section 9, ADR-091; found by the independent review, 2026-11-28): the list of archived items
   with Restore and Erase permanently (ADR-064). Before release 1, not needed for the first preview deployment; the question
   before erasing needs no sketch (owner, 2026-11-28).
