# Clean-code review of the blob bucket work item, 2026-11-29

TL;DR: an independent review of `9ef20af..75e458f`: the spike tool `spikes/spike-2/BucketSizes`, ADR-092 and the edits to ADR-087, ADR-091, `architecture.md`, the spike 2 report (section 8) and `next-work.md`. The tool reproduces every number of section 8 when run, and the decision is recorded in all the places that name the blob buckets. 16 findings: 11 in the spike tool, 5 in the docs; 2 are known in kind. 6 touch a protected path (`docs/**`). 2 need an owner decision (cards at the end). The spike tool is disposable and outside the gate, so its findings matter only if it is run again (for example on real notes); T7 and T8 are the ones worth doing even then.

## How the review ran

- One reviewer agent that did not write the change read AGENTS.md, `docs/adr/README.md`, ADR-015, ADR-063, ADR-087, ADR-091 and ADR-092 (the ADRs whose `applies_to` or amendments touch what the scope decides; no Accepted ADR's `applies_to` matches `spikes/**` or `docs/**`), then every changed file in full and the spike 2 report around section 8.
- Ran `DOTNET_ROLL_FORWARD=Major dotnet run --project BucketSizes -c Release` in `spikes/spike-2` (this container has only the .NET 11 runtime). The output matches section 8 number for number; the labels and one merged row differ (T7). Compared the 512 B row with `desktop-chromium-aot.json` (`L1.events`, `L23.events`, `L23.blobs`): equal.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards, and repeats are marked "known in kind".
- No file other than this one changed. "Protected" means the fix edits `docs/**` (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order (value against risk)

1. T8, T7: the tool checks its 512 B row against the measured sizes in the result file and prints the tables exactly as the report shows them, so section 8 is tool output, not an edited copy (spike, S each; the report part protected).
2. R1, R5: remove the open wording ADR-092 settled from ADR-087, ADR-091 and `architecture.md`, and fix the sentence in next-work item 6 (protected, owner's text, S).
3. R4: one sentence in section 8 on what the average in "bits a blob's size reveals" hides (protected, S).
4. T1, T2, T3, T4, T5: the record name, one blob list without nullables, total names after the layouts, one row per variant, the dead bucket (spike, S, no risk).
5. T6, T9, T10, T11: the printed conclusion, constants, the batch slice, the working directory (spike, S, low value).
6. Cards A and B (owner).

## Spike tool (`spikes/spike-2/BucketSizes`), not protected

**T1 · `spikes/spike-2/BucketSizes/Program.cs:120, 39-47`**
- What: the record `Envelope` holds plaintext lengths of one event: the payload with text, the payload without text, the blob and the id length. In the glossary and ADR-015 an envelope is the encrypted container with its plaintext header.
- Why: a reader expects envelope sizes (ciphertext, nonce, tag) and finds plaintext payload lengths; `envelope.BlobLength` reads as "the blob inside the envelope", which ADR-091 rules out.
- Fix: `EventSizes(int IdLength, int PayloadLength, int PayloadWithoutTextLength, int? BlobLength, string EventType)`, lambda parameter `eventSizes`; `Type` becomes `EventType`.
- Effort: S. Protected: no.

**T2 · `Program.cs:49-52, 68-71, 81-82`**
- What: `envelope.BlobLength!.Value` appears seven times, after the list was already filtered to the events that have a blob.
- Why: each `!` makes the reader check again that the filter above holds; the nullable is carried past the point where it is known.
- Fix: build `blobs` once as a list of a small record `BlobSizes(int IdLength, int Length, string EventType)` with `OfType`/`Select` over the non-null lengths; the later lambdas read `blob.Length`.
- Effort: S. Protected: no.

**T3 · `Program.cs:53-56`**
- What: `todayStored`, `eventsStored`, `batchToday`, `batchEvents`: the parts swap places (`todayStored` against `batchToday`), and "today", "events" and the report's "(1)" and "(3)" are three names for two layouts.
- Why: line 69 and line 72 add and compare these four; the reader has to map each to a layout before the sum makes sense.
- Fix: name after the report's layouts: `layout1Stored`, `layout3EventsStored`, `layout1Batch`, `layout3EventsBatch`.
- Effort: S. Protected: no.

**T4 · `Program.cs:66-73`**
- What: one table row is computed and formatted in one loop body; line 72 is a 300-character interpolation with nine values, and `Padded` runs twice per blob (lines 68 and 71).
- Why: which column comes from which value is visible only by counting `|`.
- Fix: `static VariantRow Measure(string name, int[] buckets, ...)` returning a record with the nine values (padded sizes computed once), and one `Format(VariantRow)` line per column group.
- Effort: S. Protected: no.

**T5 · `Program.cs:75, 81`**
- What: the second table pads with `[.. finest, 2048]`. `Padded` already rounds anything above 1024 B up to a multiple of 1024, so `size > finest[^1]` counts the same blobs without the extra 2048; the literal is dead. The name `finest` says "the finest list", but it is the list of table columns.
- Fix: `int[] columnBuckets = [64, 128, 256, 512, 1024];` and `Padded(length, columnBuckets)`.
- Effort: S. Protected: no.

**T6 · `Program.cs:62`**
- What: the tool prints "0 % fit below 256 B, so 512 B stays the first bucket for events": a conclusion fixed in a string whatever the share is, and a share that rounds a small count to 0 %.
- Why: the decision belongs to the owner and the report; a tool that states it reads as if the data decided it. ADR-092's why line ("no event payload is shorter than 256 B") rests on the rounded figure.
- Fix: print the count ("0 of 100,000 below 256 B") and drop the clause after "so".
- Effort: S. Protected: no.

**T7 · `Program.cs:24, 28`; `docs/spikes/spike-2-report.md:209, 213, 225`**
- What: the tool labels the first row "512 (ADR-087 today)" under the header "Blob buckets below 512 B", which contradicts itself; the report shows "none (ADR-087 today)", adds "(for comparison)" to the last row and merges `relation-type.set` and `device.joined` into one row ("9 · 25 to 54 B"). The report's tables are hand-edited copies of the output.
- Why: the earlier review found the generated tables of sections 2 and 3 identical to the script output; section 8 is the first table in the report a rerun does not reproduce as written, so a reader who reruns it cannot diff.
- Fix: put the report's labels into the tool (`"none (ADR-087 today)"`, `"64, 128, 256 (for comparison)"`) and either print the merged row or keep two rows in the report; then paste the output unchanged.
- Effort: S. Protected: yes for the report, no for the tool.
- Known in kind (2026-11-29-pr20-late-changes, R2: hand-written numbers in the spike report that differ from the generated tables).

**T8 · `Program.cs:89, 104`; `docs/spikes/spike-2-report.md:205`**
- What: `Padded` and `Stored` copy the padding rule and the byte count of `interop.js`, held together only by "the same rule as" comments. The report says "for 512 B it gives the numbers of section 2 to the byte (blobs 49,053,360 B stored)", but the tool prints no such number, so the claim cannot be rechecked with the command of section 7.
- Why: the two copies can drift; the only guard is a sentence in the report that the tool does not back.
- Fix: the tool already reads `desktop-chromium-aot.json`; compare its 512 B results with `L1.events`, `L23.events` and `L23.blobs` (`paddedBytes`, `storedBytes`) and throw on a difference, as it does for the dataset checksum on line 34. The two comments can then go.
- Effort: S. Protected: no (the report sentence can stay).

**T9 · `Program.cs:11-12`**
- What: two and three constants per declaration; `SyncBatch` is a count, not a batch.
- Fix: one constant per line; `SyncBatchSize`.
- Effort: S. Protected: no.

**T10 · `Program.cs:50`**
- What: `envelopes.Skip(EventCount - SyncBatch)` assumes the builder produced exactly `EventCount` events.
- Fix: `TakeLast(SyncBatchSize)`.
- Effort: S. Protected: no.

**T11 · `Program.cs:15`**
- What: the default result file `../../docs/...` resolves against the working directory, so the tool runs only from `spikes/spike-2` (as section 7 says); from `BucketSizes` it fails with a file-not-found.
- Fix: resolve against the repository root (walk up from `AppContext.BaseDirectory` to `global.json`), or name the expected directory in the error.
- Effort: S. Protected: no.

Checked, no finding: the tool targets `net10.0` like `Spike2App` and `SpikeCore`; section 7 names the roll-forward for a later runtime, and that works here. Spikes are outside the gate, analyzers and banned API lists, which is why none of the above is caught by a check.

## Docs, all protected

**R1 · `docs/adr/ADR-087-stored-size-limits.md:9, 13`; `docs/adr/ADR-091-archive-content-erasure.md:25`; `docs/architecture.md:999`**
- What: the texts keep the open wording ADR-092 settled and add the amendment next to it: ADR-087 line 13 "content blobs are padded to the same buckets for now; a smaller first bucket for blobs is to be proposed, docs/plan/next-work.md; amended by ADR-092: content blobs start at a bucket of 256 B"; ADR-091 line 25 "padding to the event payload buckets of ADR-087 for now (a smaller first bucket … is to be proposed …; amended by ADR-092 …)"; ADR-087 line 9 and `architecture.md` line 999 "to the event payload buckets for now". The next-work item they point to is gone.
- Why: a rule that says "for now X" and "amended: Y" in one bullet makes the reader work out which holds; an agent following the pointer finds no item. The other amendment notes in `docs/adr/` (ADR-005, ADR-015, ADR-018) state only what holds.
- Fix: in each place keep only the settled wording, for example ADR-091 line 25 "padding per ADR-092 (amended by ADR-092: from a first bucket of 256 B, no longer the event payload buckets)"; ADR-087 line 13 drop "for now; a smaller first bucket for blobs is to be proposed, docs/plan/next-work.md".
- Effort: S. Protected: yes (owner's ADR text).
- Known in kind (2026-11-29-item-10-sweep, H2: a pointer to a work item that is gone).

**R2 · `docs/adr/ADR-092-content-blob-buckets.md:9`**
- What: the rule lists the whole bucket list again (256 B, 512 B, 1 KiB … 16 KiB, multiples of 16 KiB above), which is ADR-087's list with 256 B in front.
- Why: a later change to ADR-087's list has to be made twice, and nothing checks that the two agree.
- Fix: card A.
- Effort: S. Protected: yes.

**R3 · `docs/adr/ADR-092-content-blob-buckets.md:5`**
- What: `applies_to` is Contracts and Client; ADR-087, whose padding rule ADR-092 amends, also applies to `src/ThoughtTree.Domain/**`, and ADR-091's blob rule does too.
- Why: padding is a pure function and could live in the Domain; an agent changing a Domain file would then not find ADR-092 (AGENTS.md section 2: read the ADRs whose `applies_to` match).
- Fix: card B.
- Effort: S. Protected: yes.

**R4 · `docs/spikes/spike-2-report.md:215`; `docs/adr/ADR-092-content-blob-buckets.md:17`**
- What: "bits a blob's size reveals" is the entropy over all blobs, an average. It does not say that the blobs outside the first bucket (10 % at 256 B, 5 % at 512 B) reveal much more each than the average, and those are the long notes.
- Why: ADR-092's why line weighs 0.66 against 0.38 bits; a reader may take the average as the most a size reveals.
- Fix: one sentence after the table: the average is low because most blobs share the first bucket; a blob above it tells its length within a factor of two, as ADR-087 already does for event payloads.
- Effort: S. Protected: yes.

**R5 · `docs/plan/next-work.md:31`**
- What: "…which adds a signature to the wrapper; content blobs padded per ADR-092; `docs/architecture.md` section 9 (…) and the invariant catalogue in section 8." The new clause sits between the reason and the sources, so the sources read as if they belonged to it.
- Fix: end the reason with a full stop, then "Content blobs are padded per ADR-092. Sources: `docs/architecture.md` section 9 …".
- Effort: S. Protected: yes.

Checked, no finding: ADR-092 has the header, amends line, rules, `verify` and `why` of `docs/adr/README.md`; its `verify` filter matches no test yet, which the README allows until release 1, and next-work item 6 carries the work. The architecture index row, the data-model paragraph (line 461) and release 1 decision 4 agree with ADR-092. Section 8's statements on which text lands in which bucket match the second table.

## Overlap with earlier reviews

- T7: known in kind (2026-11-29-pr20-late-changes, R2). No CI check can catch it, since spikes are outside the gate. Proposed AGENTS.md rule (section 4): "When a report shows a tool's output, paste it as printed; change labels in the tool, not in the report."
- R1: known in kind (2026-11-29-item-10-sweep, H2). Proposed check: an `AdrWordingRules` architecture test that fails when an `Accepted` ADR or `docs/architecture.md` points to `docs/plan/next-work.md` for something "to be proposed", or uses a phrase from a listed file `eng/open-wording.txt` ("to be proposed", "for now") in a rule line; the file is listed in `eng/reusable-setup.txt` and holds no domain term. If the owner prefers no check, one AGENTS.md rule: "When an amending ADR is accepted, remove from the amended ADRs and `architecture.md` the open wording it settles."
- New kinds: a glossary term used for another thing in spike code (T1); no check reaches `spikes/`, and one is not worth it for disposable code.

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: how ADR-092 states the bucket list (R2)**
- (a) Keep the full list in ADR-092. Each ADR reads on its own. Risk: a change to ADR-087's list must be made in both, and they can disagree.
- (b) "256 B, then the buckets of ADR-087". One list to change. Risk: a reader needs ADR-087 open to know the blob buckets, and an ADR-087 change silently changes blobs too.
- (c) Move both lists into one place that both ADRs name (ADR-087 holds both, ADR-092 only the decision and why). One place to read and change. Cost: an edit of ADR-087's rule. Risk: ADR-092 has no rule of its own, which the README format may not expect.

**Card B: does ADR-092 apply to the Domain (R3)**
- (a) Leave `applies_to` as Contracts and Client: padding belongs with encryption, which is not in the Domain (ADR-027 keeps it pure, but encryption needs Web Crypto). Risk: if a pure padding function is placed in the Domain later, its authors do not find ADR-092.
- (b) Add `src/ThoughtTree.Domain/**`, as ADR-087 and ADR-091 have. Every place that could pad finds the rule. Risk: Domain authors read a rule they never implement.
- (c) Decide where padding lives (Contracts, next to the envelope) and say so in ADR-092, keeping `applies_to` to that project and the Client. The rule and the code location agree. Cost: an owner decision now on a part of step 3.
