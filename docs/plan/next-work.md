# Next work

The queue of work items, first item next. It only orders the work and points to where it is decided: the step order in
`docs/architecture.md` section 9 ("Release 1 scope", decision 7, "Order of foundation work"), the open findings in `docs/reviews/`, the open
decisions in `docs/architecture.md` section 9. When an item is done, remove it; add new work you find, with its source
(AGENTS.md section 4).

1. **Propose a smaller first bucket for content blobs** (owner, 2026-11-29, spike 2 report section 4): padding to
   ADR-087's 512 B makes typed text 310 % larger and a sync batch 53 % larger. Measure stored size and sync bytes for
   first buckets of 128 and 256 B with spike 2's dataset, weigh what finer sizes reveal about text length, then propose
   the change of ADR-087 with status `Proposed`. Before release 1 fixes the stored formats.
2. **Spike 2 on Safari** (owner, 2026-11-29): run the device runner on an iPhone or iPad (borrowed device, report
   section 5), since every installed app there runs on WebKit. Before release 1 fixes the stored formats; a result
   outside the decision rule reopens ADR-091.
3. **Spike 3: signed events** (owner, 2026-11-28; open decision "Identity and signed events" in `docs/architecture.md`
   section 9). Reuses the harness of spikes 1 and 2. Measure on the owner's phone and tablet (Chrome,
   Firefox, Safari): (1) Web Crypto support for Ed25519 and ECDSA P-256 with a non-extractable private key; (2) replay of
   100,000 events with a signature check per event and per content blob, against spike 1's baseline; (3) signing a sync
   batch of 1,000 events; (4) the pairing code with a single-use, expiring vouching token for the new device, against the QR size of ADR-087.
   The agent builds the spike and a desktop run; the device runs need the owner.
4. **Rest of the clean-code review** (`docs/reviews/2026-11-26-clean-code.md`): its refactoring order is done except
   H1, which waits for "Decide where doc comments stay". Left outside that order, not protected: T4 (one naming form for securing tests), H3 (one
   public type per file), H4 (spec conventions as a rule); each sets a convention, so the owner answers its questions
   first.
5. **Open findings for the next spec and property change** (`docs/reviews/2026-11-26-domain-core.md`, rows marked "Next
   spec change" and "Next property change"), together with S3 to S7 of `docs/reviews/2026-11-26-clean-code.md` (one
   spec helper, one tree renderer, scenarios in the class of their topic, the snapshot class name, Given/When/Then in
   the INV-11 specs; owner, 2026-11-26). Spec changes need the owner's approval (ADR-035).
6. **Word PF6 for late events** (owner, 2026-11-28; open decision "Limits of late events and large trees" in
   `docs/architecture.md` section 9, direction set): reword PF6 (section 10) after what the approach promises, before
   foundation step 2a closes (item 7). The size hint, the notice with progress and the suggestion of a tree of its own
   are deferred until late batches show up as a problem (owner, 2026-11-29); no sketch or code before then.
7. **Rest of foundation step 2a**: the payload wrapper and INV-9 to INV-14, INV-13 first (same event id with different
   content), after ADR-091 (accepted 2026-11-29), which changes what "content" means, and the open decision "Identity
   and signed events" (spike 3), which adds a signature to the wrapper;
   `docs/architecture.md` section 9 ("Release 1 scope", decision 7) and the invariant catalogue in section 8.
8. **Bring the Domain in line with ADR-091** (found when ADR-091 was accepted, 2026-11-29): new specs first
   (`tests/specify`; changing existing ones needs the owner's approval, ADR-035), then `item.lifecycle-changed` and
   `tree.lifecycle-changed` in place of `item.deleted` and `item.restored`, and hiding below an archived ancestor; the
   protected test files and the reference model change in item 11, the INV-5 check with them. Content blobs and
   erasure follow with the payload wrapper (item 7).
9. **Reword "delete" where ADR-091 does not reach** (found by the independent review when ADR-091 was accepted,
   2026-11-29): (a) ADRs outside its Amends line still say "deleted": ADR-004 (tombstoned siblings), ADR-023 (`why:`,
   delete conflicts), ADR-066 (the inbox "moved or deleted"), ADR-077 and ADR-084 (relations of deleted items, the
   Relation types branch); the owner decides whether ADR-091 amends them, and whether the inbox and the Relation types
   branch may be archived (ADR-082 now says the Tags branch may not); (b) UX decisions D-68, D-85, D-88, D-138, D-143,
   D-145, D-162, D-167, D-173, D-178, D-180, D-194 and the open questions on managing tags and on the item menu
   length in `docs/ux-concept.md`: the owner decides each wording (archive, erase or remove from this device); (c) then the
   places in `docs/architecture.md` that follow (a) and (b): the inbox and the marked branches that "cannot be moved or
   deleted", the connection map's "no lines to deleted thoughts" (D-173) the inbox spec in "Marker events and older
   apps", and in the decided row "Tags and relation types as items" the relation types moved out or deleted and the
   reference to relations of deleted items.
10. **Decide where doc comments stay** (owner, 2026-11-26, after the clean-code review): the owner wants code readable at
   first glance and finds summaries clutter. Open: summaries in spec classes, secure tests and `src/`; what carries the
   ADR and INV links instead (traits, an attribute, `applies_to`); timing open. The clean-code review's H1 (summary
   check) and S2 (spec summaries) depend on it.
11. **One approved sweep over the protected test files** (owner, 2026-11-26): write out the one-letter names in
   `tests/specify/**` and the reference model (the files left in `eng/pending-renames.txt`, AGENTS.md section 4b), and
   turn `Item.Deleted` into the state `Lifecycle { Live, Archived }` (owner, 2026-11-27; the event types are renamed
   with ADR-091), changed through one method per value instead of
   `WithDeleted(bool)` (AGENTS.md section 4b; its line in `eng/approved-primitives.txt` goes with it). In the reference
   model also (owner, 2026-11-26): `sb` written out, `IdOrNone` without `id.Value.Value`, `Quote` without its unreachable
   `null` branch, the `Report` field `Item` named `ItemId`; better names only, no restructuring towards the Domain's
   code, so the referee stays independent (ADR-035). Needs the owner's approval before it starts (ADR-035).
12. **Sketch: archived trees page** (owner, 2026-11-28; ADR-091, "Archive, content and erasure" in
   `docs/architecture.md` section 9): More › Trees › Archived trees…, with restoring a tree (ADR-064). Before release 1,
   not needed for the first preview deployment.
13. **Sketch: restore view** (ADR-091, "Archive, content and erasure" in
   `docs/architecture.md` section 9; found by the independent review, 2026-11-28): the list of archived items
   with Restore and Erase permanently (ADR-064). Before release 1, not needed for the first preview deployment; the question
   before erasing needs no sketch (owner, 2026-11-28).
