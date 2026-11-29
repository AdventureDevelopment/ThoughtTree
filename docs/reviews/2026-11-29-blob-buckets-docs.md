# Docs review of the blob bucket work item, 2026-11-29

TL;DR: an independent review of the `docs/` changes of `4ad3538` and `75e458f`: ADR-092, its amendment marks in ADR-087 and ADR-091, spike 2 report sections 1 and 8, `docs/architecture.md` and `docs/plan/next-work.md`. The owner's decision (256 B) is recorded in every place that names the blob buckets, and the numbers in ADR-092 and section 1 match the table of section 8. 14 findings, all on protected paths (`docs/**`). The most important: ADR-092 fixes a padding scheme (marker byte 0x80, then zeros) "as event payloads are", but no ADR or `architecture.md` defines one for event payloads. 2 findings are known in kind. 2 needed an owner decision (cards at the end, decided by the owner on 2026-11-29: A (b), B (b)).

## How the review ran

- One reviewer agent that did not write the change read AGENTS.md, `docs/adr/README.md`, ADR-063 (the only Accepted ADR whose `applies_to` matches `docs/**` and covers these files), ADR-087, ADR-091 and ADR-092 in full, ADR-015's padding rule, the whole diff of both commits under `docs/`, and the touched sections of `architecture.md` (data model, envelope, metadata protection, ADR index, open decisions, release 1 scope, glossary) and of the spike 2 report.
- Scope: docs only. The spike code (`spikes/spike-2/BucketSizes`, `e4ccab5`) was not reviewed (owner, 2026-11-29).
- Yardstick: the prose rule of AGENTS.md section 4b, the ADR format and conventions of `docs/adr/README.md`, the glossary terms (ADR-063), and contradictions between the ADRs, `architecture.md` and AGENTS.md.
- Findings were formed first. Then the earlier files in `docs/reviews/` were read and repeats marked "known in kind". The reverted review of this item (`d9069cd`, reverted in `ffcebde`, never in `docs/reviews/`) was read last. Where it found the same thing, the finding says so.
- No file other than this one changed. Every fix edits `docs/**`, which needs the owner's review (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more.

## Order of fixes

1. Card A (decided: (b)), then B1, B2, B4 in one edit of ADR-087 and ADR-092. The padding scheme is a stored format, fixed with release 1.
2. Card B (decided: (b)), then B3: the twice-amended rules of ADR-087 and ADR-091.
3. B8: state in the threat model what a padded blob still tells the server.
4. B5, B6: ADR-092's why line and amends line.
5. B7, B9, B10, B11: small edits in `architecture.md` and `next-work.md`.
6. B12, B13, B14: words in the spike 2 report that the decision made stale.
7. The check for known kinds (section "Overlap with earlier reviews").

## ADRs

**B1 · `docs/adr/ADR-092-content-blob-buckets.md:9`**
- What: blobs are "padded as event payloads are: the plaintext, the marker byte 0x80, then zeros". No ADR says how event payloads are padded: ADR-015 says only "pad the payload to a size bucket", ADR-087 gives only the bucket list, and `architecture.md` (line 546) says the same. The scheme first appears in spike 2 report line 234 ("a reader strips the padding by its marker byte").
- Why: the padding scheme is a stored format, fixed with release 1. ADR-092 fixes it for blobs by pointing to a rule that does not exist, so event payloads have no scheme in writing. An agent implementing envelopes in step 3 does not find it in the ADRs of its path: ADR-092 is about blobs.
- Fix: card A.
- **Settled by card A (b), 2026-11-29**: the scheme is written once, in ADR-087, for event payloads and content blobs.
- **Done 2026-11-29**: ADR-087 holds the scheme for both lists (`dff4efe`).
- Effort: S. Protected: yes.

**B2 · `docs/adr/ADR-092-content-blob-buckets.md:9`**
- What: "the smallest of the buckets … that holds it". With a marker byte, a plaintext of exactly 256 B does not fit 256 B. The spike counts the marker ("padding one more", report line 217); the rule does not say whether "it" is the plaintext or the plaintext plus the marker.
- Why: two devices that read "holds it" differently write different sizes for the same text, and stored test data (`tests/data/formats`) is append-only.
- Fix: "the smallest bucket that holds the plaintext and the marker byte". Do the same in ADR-087 if card A puts the scheme there.
- **After card A (b), 2026-11-29**: the wording goes into ADR-087's scheme, which covers both lists.
- **Done 2026-11-29**: ADR-087 says a bucket holds a plaintext when the plaintext and the marker byte fit (`dff4efe`).
- Effort: S. Protected: yes.

**B3 · `docs/adr/ADR-087-stored-size-limits.md:13`, `docs/adr/ADR-091-archive-content-erasure.md:25`**
- What: both rules now carry two inline marks in a row. ADR-087: "(amended by ADR-091: content blobs are padded to the same buckets for now; a smaller first bucket for blobs is to be proposed, docs/plan/next-work.md; amended by ADR-092: content blobs start at a bucket of 256 B)". ADR-091: "padding to the event payload buckets of ADR-087 for now (a smaller first bucket … is to be proposed as a change of ADR-087; amended by ADR-092: …)". The next-work item they point to was removed in `75e458f`.
- Why: one bullet says "for now X, Y to be proposed" and "amended: Z". The reader has to work out that only Z holds. An agent that follows the pointer finds no item. `docs/adr/README.md` keeps amended text "readable as history until the owner rewrites it", so the README allows this. But it does not say what happens when an amendment itself becomes stale.
- Fix: card B.
- **Settled by card B (b), 2026-11-29**: ADR-092 replaces the open wording inside ADR-091's marks in ADR-087 and ADR-091, keeping the mark's ADR id; the stale next-work pointer goes with it.
- **Done 2026-11-29**: README allows replacing open wording; applied in ADR-087 and ADR-091 (`dff4efe`).
- Effort: S. Protected: yes.
- Known in kind (2026-11-29-item-10-sweep, H2; 2026-11-29-pr20-late-changes, D4: a pointer to a next-work item that is gone). Also in the reverted review (R1).

**B4 · `docs/adr/ADR-092-content-blob-buckets.md:7, 9, 10`**
- What: "event payloads keep ADR-087's buckets" is said three times: in the amends line ("event payloads keep its buckets"), in rule 2 ("MUST keep padding event payloads to the buckets of ADR-087, starting at 512 B"), and in the title of section 8. Rule 1 also repeats ADR-087's list from 512 B up, plus the multiple of 16 KiB above it.
- Why: rule 2 adds no obligation that ADR-087 does not already set. Two written lists of the same buckets can drift, and nothing checks that they agree.
- Fix: drop rule 2 (the amends line already says it). For the repeated list, see card A.
- **Settled by card A (b), 2026-11-29**: both lists live in ADR-087; ADR-092 keeps neither rule 1's list nor rule 2.
- **Done 2026-11-29**: one written list per kind, in ADR-087; ADR-092 superseded by ADR-087 (`dff4efe`).
- Effort: S. Protected: yes.
- The repeated list was also in the reverted review (R2, its card A).

**B5 · `docs/adr/ADR-092-content-blob-buckets.md:18`**
- What: the why line carries six percentages, two entropy values, "layout (3)" and "today's format", and ends with "no event payload is shorter than 256 B". It does not say why that last fact matters.
- Why: "layout (3)" and "today's format" are defined only in the spike report. "Today's format" means text inside events, which ADR-091 has already replaced. The last clause is the reason why event payloads keep 512 B, but it reads as a loose fact. README: "`why` gives the reason in one line, for cases the rules do not cover".
- Fix: "Blobs mostly hold short text: padded from 256 B instead of 512 B, they add 154 % instead of 310 % to the typed text and a sync batch grows by 29 % instead of 53 % (spike 2 report section 8), while every title still pads to the same size; event payloads keep 512 B because none is shorter than 256 B, so a smaller bucket would hide nothing more."
- **After card A (b), 2026-11-29**: stands; the why line stays in ADR-092, or moves into ADR-087 if ADR-092 is folded.
- **Done 2026-11-29**: the why line moved into ADR-087 in this form (`dff4efe`).
- Effort: S. Protected: yes.

**B6 · `docs/adr/ADR-092-content-blob-buckets.md:7`**
- What: "Amends ADR-087 (content blobs get a first bucket of 256 B …) and ADR-091 (content blobs are no longer padded to the event payload buckets)". ADR-087's own rule pads event payloads only. Blobs are padded only through ADR-091's inline mark in ADR-087.
- Why: the reader looks in ADR-087 for the blob rule ADR-092 changes and finds a rule about event payloads.
- **After card A (b), 2026-11-29**: stands if ADR-092 keeps its own file; moot if it is folded into ADR-087.
- Fix: "Amends ADR-091 (content blobs are padded from 256 B, not to ADR-087's event payload buckets) and the mark ADR-091 left in ADR-087".
- **Moot 2026-11-29**: ADR-092 is folded into ADR-087 (status "Superseded by ADR-087"); ADR-087 amends ADR-091 in its place (`dff4efe`).
- Effort: S. Protected: yes.

## `docs/architecture.md`

**B7 · `docs/architecture.md:999`**
- What: "(drafted 2026-11-28; amended by ADR-092 the same day: from 256 B)". The date closest to "the same day" is 2026-11-28. ADR-092 is dated 2026-11-29.
- Fix: "amended by ADR-092 on 2026-11-29: from 256 B".
- **Done 2026-11-29** (`dff4efe`).
- Effort: S. Protected: yes.

**B8 · `docs/architecture.md:546, 618`**
- What: line 546 says payload padding means "the size of an envelope does not reveal the length of titles and notes". Since ADR-091, envelopes hold no titles or notes. Line 618 (Metadata protection) names only envelopes as padded. Neither line names blob padding, or what a blob's size still reveals with 256 B: whether its text fits about 240 bytes or not, and above that its length within a factor of two, paired with its event through the derived blob id (report lines 229, 232).
- Why: ADR-092 trades some privacy (0.38 → 0.66 bits on average) for size. The threat model is where the accepted leaks are listed ("Remaining leak accepted for B"), and the app's protection text (D-135) is checked against it before release. `75e458f` left line 546 unchanged on purpose for its bucket list. Its reason is stale since ADR-091, not since this change.
- Fix: line 546: "… so the size of an envelope says little about which event it holds (ADR-087)". Line 618: "Envelopes and content blobs are padded to size buckets (ADR-087, ADR-092)". Add a line next to the remaining leaks: "A content blob's size tells whether its text is up to about 240 bytes or longer, and above 512 B its length within a factor of two (ADR-092)".
- **Done 2026-11-29**: both lines, and the blob size leak next to the remaining leaks, naming ADR-087 (`dff4efe`).
- Effort: S. Protected: yes. Pre-existing in part (since ADR-091).

**B9 · `docs/architecture.md:998` (status column), `1058`**
- What: the "Size limits" row's status column still reads "Stored numbers decided 2026-11-25 (ADR-087)", and release 1 decision 4 reads "the stored numbers are ADR-087". The description of the row names ADR-092.
- Fix: "(ADR-087, ADR-092)" in both.
- **Done 2026-11-29**: both name ADR-087, which holds the blob buckets since the fold (`dff4efe`).
- Effort: S. Protected: yes.

**B10 · `docs/architecture.md:1222`**
- What: glossary "Padding Bucket: One of the fixed sizes a payload is padded to before encryption". There are now two lists, and a content blob is not a payload in the glossary's sense.
- Why: ADR-063 makes the glossary the source of terms. An agent that looks up the term finds one list.
- Fix: "One of the fixed sizes an event payload (ADR-087) or a content blob (ADR-092) is padded to before encryption".
- **Done 2026-11-29**: "an event payload or a content blob … (ADR-087)" (`dff4efe`).
- Effort: S. Protected: yes.

## `docs/plan/next-work.md`

**B11 · `docs/plan/next-work.md:37`**
- What: "…which adds a signature to the wrapper; content blobs padded per ADR-092; `docs/architecture.md` section 9 (…) and the invariant catalogue in section 8." The new clause sits between the reason and the sources, so the sources read as if they belonged to it. Padding is also foundation step 3 ("Formats and encryption: envelope version 1, padding", `architecture.md` line 1061), not step 2a, which this item is.
- Fix: end the reason with a full stop and drop the clause, or "Padding of content blobs (ADR-092) follows in step 3." on its own after the sources.
- **Done 2026-11-29**: the clause is dropped; "Padding of event payloads and content blobs (ADR-087) follows in step 3." after the sources.
- Effort: S. Protected: yes.
- Also in the reverted review (R5), without the step 3 point.

## Spike 2 report

**B12 · `docs/spikes/spike-2-report.md:209, 215, 228`**
- What: "none (ADR-087 today)", "Today's format (1)", "512 B (today)". "Today" names two different things in one section: the old blob buckets, and layout (1) with text inside events. Since ADR-092, neither is today's.
- Why: the reader of section 8 after the decision reads "today" as the current rule.
- Fix: "none (512 B, as before ADR-092)", "Layout (1), text in events:", "512 B (before ADR-092)".
- **Done 2026-11-29** (`40b75af`).
- Effort: S. Protected: yes.

**B13 · `docs/spikes/spike-2-report.md:229-232`**
- What: the bullet "Context the server has anyway" ends "buckets of 128 and 256 B keep that factor at the short end". That option was not taken. The bullet for the chosen 256 B does not say what a blob of more than 256 B reveals at the short end.
- Fix: "a first bucket of 256 B keeps that factor at the short end; 128 B would too".
- **Done 2026-11-29** (`40b75af`).
- Effort: S. Protected: yes.

**B14 · `docs/spikes/spike-2-report.md:3, 205`**
- What: line 205 says "Brief: owner, 2026-11-29 (section 1)". Section 1 holds the decision, not the brief, which was next-work item 1 and is now removed. Line 3 points to `docs/plan/next-work.md`, item "Spike 2: content blobs and replay speed", which is also gone. `75e458f` names line 3 as left on purpose.
- Why: both pointers lead nowhere. The report is the only place the briefs remain.
- Fix: write the brief out in one line ("measure stored size and sync bytes for first buckets of 128 and 256 B, weigh what finer sizes reveal") and drop the pointer. Line 3: "(former next-work item, owner 2026-11-27)".
- **Done 2026-11-29**, with line 3 (`40b75af`).
- Effort: S. Protected: yes. Line 3 is pre-existing.
- Known in kind (2026-11-29-item-10-sweep, H2).

Checked, no finding: ADR-092 has the header, amends line, rules, `verify` and `why` of `docs/adr/README.md`. Its `verify` filter matches no test yet, which the README allows until release 1. The back-pointer lines in ADR-087 and ADR-091 follow the README. Every number in ADR-092, in section 1 and in section 8's prose matches the table of section 8. The index row, the data-model paragraph (line 461), the "Size limits" description and release 1 decision 4 name 256 B. AGENTS.md does not mention padding. The renumbering in `next-work.md` kept both references to the payload wrapper (item 7) correct.

## Overlap with earlier reviews

- B3, B14: known in kind (2026-11-29-item-10-sweep, H2; 2026-11-29-pr20-late-changes, D4: a pointer to a next-work item that is gone). It has come back three times, so it should become a check: a `DocPointerRules` architecture test that reads `docs/**` and AGENTS.md. It fails on every `next-work.md, item "<title>"` whose title is not a bold item title in `docs/plan/next-work.md`, and on every `item <n>` inside `next-work.md` beyond the last item. It also fails on any phrase from a listed file `eng/open-wording.txt` ("to be proposed", "for now") in a rule line of an `Accepted` ADR. Both files are listed in `eng/reusable-setup.txt` and hold no domain term. The open-wording part would also catch B3 directly. Card B decides whether such a phrase may stay inside an amendment mark. If it may, the check skips text inside `(amended by …)`. **After card B (b), 2026-11-29**: an amending ADR replaces the open wording inside earlier marks, so the check does not skip text inside `(amended by …)`. **Done 2026-11-29**: `DocPointerRules` with `eng/open-wording.txt` (`6ba9e30`); the pointer part reads `docs/**` without `docs/reviews/` (records that quote old pointers), plus AGENTS.md and README.md. Later, 2026-11-29: the pointer part dropped and the class renamed `OpenWordingRules` (card A and P4 of `docs/reviews/2026-11-29-doc-pointer-rules.md`).
- New kind, B12 and B5 ("today", "today's format"): words that age when a decision lands. A check would produce false positives in reports, which may say "today" about their own run. Proposed AGENTS.md rule in section 4b, prose: "In ADRs, `architecture.md` and reports, name the ADR or the date, not 'today', 'now' or 'for now'." **Done 2026-11-29**: in AGENTS.md section 4b.
- New kind, B1 and B4: an ADR that restates or points to another ADR's rule, so the two can drift or the pointer leads to nothing. No check can tell a restatement from a new rule. Proposed AGENTS.md rule in section 2: "An amending ADR states only what it changes and names the rule it relies on by ADR id; check that the rule it names exists." **Done 2026-11-29**: in AGENTS.md section 2.

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: where the bucket lists and the padding scheme are written (B1, B2, B4)**
- (a) ADR-092 keeps its full blob list and the scheme. ADR-087 gets the same scheme for event payloads by a new amendment line from ADR-092. Each ADR reads on its own. Risk: the scheme and the lists from 512 B up are written twice and can drift, with no check.
- (b) ADR-087 holds both lists and the scheme for both. ADR-092 keeps only its decision, why and amends line, or is folded into ADR-087 by the owner's rewrite. One place to read and change. Cost: a rewrite of ADR-087's rule. Risk: ADR-092 has no rule of its own, which the README format does not foresee.
- (c) ADR-092 states "256 B, then the buckets and padding of ADR-087". ADR-087 gets the scheme (marker byte, then zeros, and what "holds" counts). One list, one scheme. Risk: a later change of ADR-087's list changes blobs too without anyone deciding it, and a reader needs ADR-087 open to know the blob buckets.
- **Decided by the owner, 2026-11-29: (b)**. ADR-087 holds both bucket lists (event payloads and content blobs) and the padding scheme; ADR-092 keeps only its decision and why, or is folded into ADR-087. Which of the two is still open. **Folded into ADR-087 by the owner, 2026-11-29** (`053131d`; done in `dff4efe`: ADR-092 has status "Superseded by ADR-087").

**Card B: how a rule reads after its amendment is amended (B3)**
- (a) Keep the README as it is: marks stay as history until the owner rewrites the rule. No change now. Risk: ADR-087 and ADR-091 keep "for now" and "to be proposed" next to the rule that holds, and a stale next-work pointer. Each further amendment adds one more mark.
- (b) An amending ADR may replace the open wording inside an earlier amendment mark, keeping that mark's ADR id. The two bullets read "(amended by ADR-091: content blobs are padded; amended by ADR-092: from a first bucket of 256 B)". Cost: a README change, and owner review of each such edit. Risk: the history of what was open is then only in git.
- (c) The owner rewrites ADR-087's and ADR-091's padding bullets now into their current form and drops the marks, keeping the back-pointer lines. They are clean, and the history is in git and the back-pointer lines. Cost: one owner edit per amended ADR, each time. Risk: a reader no longer sees in the ADR which sentence changed.
- **Decided by the owner, 2026-11-29: (b)**. `docs/adr/README.md` changes so that an amending ADR may replace the open wording inside an earlier amendment mark, keeping that mark's ADR id; what was open before then lives only in git history.
