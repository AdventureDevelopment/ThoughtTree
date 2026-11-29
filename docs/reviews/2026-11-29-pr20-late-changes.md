# Review of the late changes on PR #20 (`adr/archive-erasure`), 2026-11-29

TL;DR: an independent review of the builder-based projection, the new PF6 growth check, the ADR-090/091 and plan edits after `dc37437`, and the spike 2 report. The projection change is correct as far as review and every test can tell; no builder leaks out of a frozen `Tree`. The new PF6 check is stable but **looser than the old one in absolute terms**, against the commit's claim that it is stricter (ADR-035). The spike report's generated tables match its data and scripts exactly; a few hand-written numbers in the prose do not, and one caveat is missing. 22 findings: 7 projection, 5 PF6 check, 5 docs, 5 spike report. None repeats an earlier finding outright; 2 are known in kind. 4 decision cards at the end.

## How the review ran

- One reviewer agent that did not build the code. Head reviewed: `d4dab75`. Scope: `3d69d88` (projection on builders), `d4dab75` (PF6 against a reference, with its docs edits), `git diff dc37437..HEAD` of `docs/adr`, `docs/architecture.md`, `docs/plan/next-work.md` and `AGENTS.md` (without the merge `a6556b6`), and `docs/spikes/spike-2-report.md` against `docs/spikes/spike-2/data/results/*.json`, `summarise.mjs` and `estimate.mjs`.
- Read first: AGENTS.md, `docs/adr/README.md`, ADR-002, 014, 034, 035, 053, 054, 086, 087, 090, 091, the bet cards of ADR-090 and ADR-091 and the spike 2 brief (as it stood before `44f2ae0`).
- Run: `Domain.Specs` 139 passed, `Domain.Properties` 23 passed (INV-6 and INV-7 compare the projector with a full replay), `Architecture.Rules` 308 passed, `Domain.Budgets` 4 passed four times (Debug once, Release three times; 30 to 34 s test time, 42 s with build). For three Release runs, a temporary local line wrote the growth numbers to a file; the file was restored afterwards (`git status` clean). `node summarise.mjs --print` and `node estimate.mjs --print` give exactly the text between the report's markers.
- Findings were formed first; `docs/reviews/2026-11-26-domain-core.md` and `docs/reviews/2026-11-26-clean-code.md` were read afterwards, and overlaps are marked "known".
- Effort: S = under an hour, M = a few hours, L = a day or more. "Protected" means the fix edits `docs/**`, `tests/specify/**` or other paths that need the owner's review (ADR-035).

## Order of fixes

1. Card B first (B1, B2): decide how strict PF6 must be, then fix the reference; until then the commit message's "not weakened" stands unproven.
2. P2, P3, P4: the duplicate in `Projector.Add`, the builder named `tree`, the two construction paths of `Tree` (src, S each).
3. Card A: record the builder as an exception in AGENTS.md section 4b, or change it.
4. R1 to R5: correct the prose numbers of the spike report and add the two caveats before the owner decides on spike 2 (card D).
5. D1, D2, D4, B4: wording fixes in ADR-090, ADR-091, next-work.md and the missing open decision (protected, S).
6. Card C when ADR-091 is next touched.

## 1. Projection on builders (`3d69d88`)

Correctness: each run starts from `tree.ToBuilder()` of an immutable `Tree` (the last one, or a checkpoint's), and every `Tree` handed out comes from `ToImmutable()`. After `ToImmutable()` the `System.Collections.Immutable` builders copy on write, so later changes in the same run do not reach a frozen checkpoint or the returned tree. `RewindTo` builds from the checkpoint's frozen tree and drops later checkpoints as before. `Projector.Add` gives the same result as `AddRange([event])` (same duplicate check, same insertion point, same rewind choice). No aliasing found. The numbers in the commit message are plausible (one event at a time barely gains, because every `Add` freezes once), but nothing in the repository reproduces them (P7).

**P1 · `src/ThoughtTree.Domain/Outline/TreeBuilder.cs:9`**
- What: `TreeBuilder` is a mutable class in the Domain that holds state.
- Why: AGENTS.md section 4b says "If you are about to add a Domain type that holds state: make it an immutable record"; owner decision 11 of the domain-core review ("`Tree` and `Item` stay immutable persistent values") is kept for `Tree`, but the rule as written is not. The next agent reads the rule and either reverts the speed-up or adds more mutable types citing this one.
- Fix: card A.
- Effort: S. Protected: no (AGENTS.md), but it needs an owner decision.

**P2 · `src/ThoughtTree.Domain/Outline/Projector.cs:28-45, 48-73`**
- What: `Add` repeats the core of `AddRange`: insert into `AppliedInAgreedOrder`, add the id, then "append, or rewind to the last checkpoint at or before the position".
- Why: the rewind rule (owner decision 12 of the domain-core review) now lives in two places that can drift; INV-6/7 properties catch a drift only for the histories the generator makes.
- Fix: one private method, for example `Rebuilt(Projector withEvents, int earliestNew)`, called by both.
- Effort: S. Protected: no. Known in kind (clean-code H5, two replay paths), new instance.

**P3 · `src/ThoughtTree.Domain/Outline/Projection.cs:13, 22, 61, 82`**
- What: the `TreeBuilder` parameter and local are still called `tree`.
- Why: AGENTS.md section 4b, names after the role; `tree.SetItem(...)` reads as a change to an immutable `Tree`, which is exactly what the commit removed.
- Fix: `builder`.
- Effort: S. Protected: no.

**P4 · `src/ThoughtTree.Domain/Outline/Tree.cs:9-44`**
- What: two ways to build a `Tree`: a private parameterless constructor with property initialisers (only for `Empty`) and the internal constructor that sets every property; the `private init` setters are now used by nothing but the initialisers.
- Why: a reader has to check that both paths give the same empty tree.
- Fix: `Empty` through the full constructor; drop the initialisers, the parameterless constructor and the `init` setters (get-only properties).
- Effort: S. Protected: no.

**P5 · `src/ThoughtTree.Domain/Outline/Tree.cs:31-44`**
- What: the sibling pointers, `FirstTopLevel` and `Reports` went from `private` to `internal`, so all Domain code (and the test projects with internals access) can read the linked-list internals.
- Why: only `TreeBuilder` needs them; the next Domain feature may read pointers instead of `ChildrenOf`.
- Fix: let `Tree.ToBuilder()` hand its parts to the builder's constructor and keep the properties private, or nest `TreeBuilder` in `Tree`.
- Effort: S. Protected: no.

**P6 · `src/ThoughtTree.Domain/Outline/Tree.cs:6`, `TreeBuilder.cs:5-8`**
- What: the public `Tree` summary points to the internal `TreeBuilder`; the `TreeBuilder` summary has two sentences.
- Why: AGENTS.md section 4b, one sentence; a public summary should not name an internal type.
- Fix: drop the `see cref` from `Tree`; one sentence for `TreeBuilder` (role plus "PF6"). Known in kind: the open doc-comment decision (next-work item 6) may remove both.
- Effort: S. Protected: no.

**P7 · commit `3d69d88` message**
- What: the timings and allocations at 100,000 events ("740 ms / 336 MB to 364 ms / 34 MB" and so on) come from a local run that the repository cannot repeat; the budgets report only growth.
- Why: a later regression in absolute speed or memory is invisible, and the spike 2 report could use the Domain's replay time (R5).
- Fix: none required; optionally a non-gate benchmark in `tests/secure/ThoughtTree.Domain.Budgets` that prints absolute numbers.
- Effort: S. Protected: no.

## 2. PF6 growth against a reference (`d4dab75`)

Measured here (three Release runs, 24 checks): the workload grew 4.8 to 16.4 times from 1,000 to 10,000 events and 14.0 to 28.9 times from 10,000 to 100,000; the reference grew 7.9 to 15.2 and 10.1 to 22.3 times; the checked quotient was 0.66 to 1.72 against the limit 3. So the check is stable here, runs in the stated time, and the old limit of 25 would indeed have failed three of these 24 checks (26.6, 27.6, 28.9).

**B1 · `tests/secure/ThoughtTree.Domain.Budgets/Outline/ReplayBudgets.cs:14, 63-70`**
- What: the limit is now 3 times the reference's growth. With the reference growing 10 to 22 times per tenfold, a workload may grow 30 to 67 times before the check fails; before, it failed above 25.
- Why: ADR-035 forbids weakening a test. Growth of n^1.5 (32 times per tenfold) or a quadratic part that is not yet dominant at 100,000 now passes where the old check failed. The commit's evidence (95 to 108 times on a fully quadratic step) fails both checks, so it does not show "stricter about quadratic growth than before".
- Fix: card B.
- Effort: S to M. Protected: no (tests/secure), but weakening needs the owner (ADR-035).

**B2 · `tests/secure/ThoughtTree.Domain.Budgets/Outline/ReplayBudgets.cs:91-95`**
- What: the reference fills the dictionary by `SetItem` per entry, which allocates a new path per entry; since `3d69d88` the workloads fill builders, which allocate far less.
- Why: the reference's growth then includes garbage collection the workload no longer pays, which inflates the reference growth and loosens B1 further; the summary says the reference is "the structure the tree is built on", which now holds only for the immutable form.
- Fix: fill an `ImmutableDictionary<ItemId, int>.Builder` and freeze it, as `TreeBuilder` does; re-measure the quotient.
- Effort: S. Protected: no.

**B3 · `docs/architecture.md:818`** (pre-existing)
- What: "replay, search and conflict detection are measured"; the budgets measure four replay and projector workloads, no search and no conflict detection (neither exists yet).
- Fix: "replay and the projector are measured; search and conflict detection join when they are built".
- Effort: S. Protected: yes.

**B4 · commit `d4dab75` body, `docs/architecture.md:1121`**
- What: the body leaves the PF6 row of section 10 unchanged as "open with the new decision 'Limits of late events and large trees'"; no such decision exists in `docs/`, `AGENTS.md` or any commit.
- Why: the reason given for not touching the row points to nothing; whatever limit was meant is not recorded.
- Fix: add the open decision to section 9 (owner review), or record that none is needed.
- Effort: S. Protected: yes.

**B5 · `tests/secure/ThoughtTree.Domain.Budgets/Outline/ReplayBudgets.cs:91`**
- What: `DictionaryOfItemIds` returns an `Action`, but its name is a noun for data.
- Fix: `FillingADictionaryOf(size)` or `ReferenceOfSize(size)`.
- Effort: S. Protected: no.

## 3. Docs after `dc37437`

Checked: amends lists (ADR-091 now covers the tag-merge rule under ADR-082; ADR-067, ADR-083 and D-128 are only referenced, which is right for what the rules say), the format of both ADRs, the terms against the glossary ("archive", "erase", "Remove from this device", "Show the tutorial again"), and each owner decision in the commit messages of `351fedb`, `922ac94` and `9825404` against the ADR text: all four are recorded as decided. AGENTS.md section 6 and architecture.md section 8 match the new check's mechanics (B1 is about its strength, not its description).

**D1 · `docs/adr/ADR-090-release-1-own-device-formats.md:11, 13`**
- What: line 11 says release 1 MUST NOT fix "the sharing code kind"; line 13 now says release 1 MUST give the pairing code no kind field.
- Why: read quickly, the second rule fixes what the first forbids fixing.
- Fix: line 11 "the sharing code's format and kinds"; or merge both into one rule.
- Effort: S. Protected: yes.

**D2 · `docs/adr/ADR-091-archive-content-erasure.md:13, 19`**
- What: line 13 says the restore view lists archived items; line 19 says it does not list the merged tag item, which is archived.
- Fix: line 13 "lists archived items except merged tag items (below)".
- Effort: S. Protected: yes.

**D3 · `docs/adr/ADR-091-archive-content-erasure.md:19, 25`**
- What: erasing is offered for archived items; the merged tag item is archived but not listed anywhere, so its title can be erased only by undoing the merge, archiving the tag again and erasing it, if the merge is still undoable.
- Why: ADR-091's why is the right to have text gone (GDPR Art. 17); a path that depends on undo history may not exist.
- Fix: card C.
- Effort: S (ADR text). Protected: yes.

**D4 · `docs/plan/next-work.md:13-14`**
- What: item 2 (spike 3) "can run alongside spike 2"; spike 2 is built and measured, item 1 is now the decision on it.
- Fix: "reuses spike 1's and spike 2's harness" or drop the sentence.
- Effort: S. Protected: yes.

**D5 · `docs/adr/bets.md` (ADR-091 card), `docs/plan/next-work.md:8-12`**
- What: the bet card's assumption and signal are "spike 2's measurements on the owner's phone and tablet"; next-work item 1 offers the owner to accept an estimate instead.
- Why: if the estimate is accepted, the signal the bet rests on was never collected, and the card says so nowhere.
- Fix: card D.
- Effort: S. Protected: yes.

## 4. Spike 2 report

The generated tables (sections 2 and 3) are exactly what the scripts print from the three JSON files. The estimate is clearly marked as not a measurement, at the top, in section 1 and in section 3; its method (each part scaled by its own spike 1 ratio, read and decrypt estimated two ways, checked against the 4x run) is sound, and the report itself shows where it underestimates and widens the range for it. The recommendation follows the decision rule if the estimate counts for the phone, which the report says and next-work item 1 leaves to the owner.

**R1 · `docs/spikes/spike-2-report.md:12`**
- What: "it makes erasing 3 to 4 times cheaper"; the tables give 3.0 to 4.0 times for a leaf, but 2.6 to 3.5 times for a branch (671/261, 853/306, 2,590/750 ms).
- Fix: "about 2.5 to 4 times".
- Effort: S. Protected: yes.

**R2 · `docs/spikes/spike-2-report.md:126, 130, 13`**
- What: three hand-written numbers do not match the tables: "(3) leaf 12 to 45 ms" (table 12 to 40 ms); "the block follows in 10 to 24 ms" (table 7 to 21 ms); "about 1.5× the time to save" (1.37 to 1.52 times).
- Fix: "12 to 40 ms", "7 to 21 ms", "1.4 to 1.5 times"; or generate these sentences too.
- Effort: S. Protected: yes.

**R3 · `docs/spikes/spike-2-report.md:10, 26-30`**
- What: no word on the spread between runs. In the AOT series, (1) ran 1,049 to 1,140 ms and (2) 1,099 to 1,214 ms; the p95 of (2) is above the median of (3). The "+1 %" of (2) is inside that spread.
- Why: the owner weighs (2) against (3) on a 4-point gap; the reader should know the gap is near the noise on the desktop and clearer only at 4x (+9 % against +13 %).
- Fix: one sentence in section 1 or 4 with the spread per case.
- Effort: S. Protected: yes.

**R4 · `docs/spikes/spike-2-report.md:11, 106-113, 165`**
- What: the replay applies spike 1's throwaway projection (listed under simplifications), but the absolute phone times in section 1 (2.4 to 3.1 s) and "Where the estimate is weakest" do not say so. The Domain's replay of 100,000 events takes 364 ms in native Release after `3d69d88` (its commit message), against the spike's 103 ms "apply" in WebAssembly AOT.
- Why: with the Domain, the absolute times are likely higher (relevant for PF1 and the load budgets) and the percentages for blobs likely lower (larger base). Neither direction is stated.
- Fix: a point under "Where the estimate is weakest": absolute times exclude the Domain's projection; the change between layouts is probably smaller with it.
- Effort: S. Protected: yes.

**R5 · `docs/spikes/spike-2-report.md:11`**
- What: the phone range "(2) +1 to +9 %, (3) +5 to +13 %" takes its upper end from the 4x desktop run, which spike 1 found off by about a factor of two; section 3 explains this, section 1 does not.
- Fix: in section 1, "upper end from the 4x throttled desktop run, a pessimistic stand-in, not a bound".
- Effort: S. Protected: yes.

## Overlap with earlier reviews

- P2: known in kind (clean-code H5, two replay paths applying the same `Apply`); `Add` is a new copy.
- P6: known in kind (open decision on doc comments, next-work item 6; clean-code S2, H1).
- P1 touches owner decision 11 of the domain-core review; design/L4 and L5 (the real cost of the immutable replay) are partly answered by `3d69d88` and stay open for the phone.
- adr-correctness/L12 (record equality of `Tree` by reference) is unchanged by the builder; not repeated.

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: a mutable builder in the Domain (P1)**
- (a) Allow it as a written exception: AGENTS.md section 4b gets "a builder used inside one projection run, never handed out, may be mutable; what it hands out is immutable". Keeps the halved replay time and a tenth of the allocations. Risk: other mutable helpers follow with this as precedent; an architecture rule could limit it to internal types named `*Builder`.
- (b) Keep the rule as is and go back to the per-event copies. Code matches the rule. Cost: replay at 100,000 events about twice as slow and ten times the allocation (commit numbers), on phones where design/L4 and L5 are still open.
- (c) Hide the mutation inside `Tree` (a private nested builder reached only through `Projection`). No mutable Domain type visible to other code. Cost: `Tree` grows by about 180 lines; the rule's wording still needs a note.

**Card B: how strict PF6 must be (B1, B2)**
- (a) Keep the factor 3 against the current reference. Stable (quotient up to 1.72 seen here). Risk: workloads may grow 30 to 67 times per tenfold before failing; n^1.5 passes; ADR-035's "not weakened" is not met in absolute terms.
- (b) Lower the factor to 2 and fill the reference with a builder (B2). Effective limit closer to the old 25. Risk: margin to the 1.72 seen here is small; flaky runs may return in slower containers; needs a re-measurement over, say, 20 runs.
- (c) Fit the growth exponent over all three sizes (log-log slope of workload minus slope of reference), fail above a set slope (for example 0.3). Catches n^1.5 regardless of the reference's level. Cost: M; a new check needs its own evidence that it fails on known bad algorithms.
- (d) Keep both: the new relative check and the old absolute 25 only for 10,000 to 100,000 with more runs. Catches what the old caught when the machine is steady. Risk: the old flakiness (three of 24 checks above 25 here) comes back.

**Card C: erasing the text of a merged tag item (D3)**
- (a) Leave as is: undo the merge, archive the tag, erase it. No new UI. Risk: if the merge is no longer undoable (history pruned, or undo blocked by later changes), its text cannot be erased.
- (b) Erasing the surviving tag also erases every tag item merged into it. One action, no hidden leftovers. Risk: erases more than the user may expect; the question before erasing must say so.
- (c) List merged tag items in the restore view for Erase only (no Restore). Every archived text is reachable. Cost: the restore view gets a second kind of row (sketch, ADR-064).

**Card D: deciding spike 2 on an estimate (D5; already queued as next-work item 1, this card adds the bet-card consequence)**
- (a) Accept the estimate. Decision now. Consequence: ADR-091's bet card changes its assumption and signal to "estimated from spike 1; first real numbers from performance reports" (adding or changing a signal needs the owner, docs/adr/README.md). Risk: Safari has no basis at all; the Domain's projection is not in the numbers (R4).
- (b) Run 3 rounds on the Fairphone 5 in Chrome first (about 10 minutes plus setup). The bet card stays as written. Cost: one device session; Safari still open.
- (c) Run the phone in Chrome and an iPhone or iPad in Safari. Every browser of the plan has a basis. Cost: two device sessions.
