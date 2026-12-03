# Docs review of the spike 3 review fixes, 2026-12-03

TL;DR: an independent review of the work item "Act on the review" of `docs/reviews/2026-11-30-spike-3-docs.md` (commits `294d41a..2c3c5f7`). Every finding that the 2026-11-30 review marks done is done, and the report now argues check on arrival against ADR-086 and the threat model draft. What is left is mostly smaller. The row "Identity and signed events" mixes owner decisions and spike status into its open list. Several numbers in the report still come from neither a table nor named cells. The new AGENTS.md rule "write a measurement once" also reads on ADR why lines and section 9 rows, which repeat measurements as a matter of course, and ADR-087's why line, edited in this item, is one of them. 19 findings: 17 touch protected paths (`docs/**`; for R6 and R7 only through the regenerated tables), 2 touch AGENTS.md. 6 are known in kind. 3 needed an owner decision (cards at the end, decided by the owner on 2026-12-03: A (a), B (c), C (a)). Outcome, 2026-12-03: card A was changed by the owner to a middle way, replacing (a) (card A). Every finding is done; the snapshot marks in the why lines of ADR-086, ADR-087 and ADR-088 (with D1's wording) were approved by the owner edit by edit (E1 to E3) and applied the same day.

## How the review ran

- One reviewer agent that did not write the change read AGENTS.md, `docs/adr/README.md`, ADR-086, ADR-087 and the `Accepted` ADRs whose `applies_to` matches the changed files: ADR-049 (`**`, licence, not touched), ADR-063 (`docs/**`, terms) and ADR-065 (`docs/**`, Focus, not touched). No `Accepted` ADR names `AGENTS.md` or `spikes/**` apart from ADR-049.
- It read the whole diff of `294d41a~1..2c3c5f7`, the full spike 3 report, the whole row "Identity and signed events" (`docs/architecture.md:1001`), the trigger of the row "Local storage engine", next-work items 2 and 8, and the full review file of 2026-11-30, checking each "Done" against the files.
- Scope: docs, AGENTS.md, and the generator `spikes/spike-3/harness/summarise.mjs` where a generated table is concerned. Spike code was not reviewed (owner, 2026-11-29).
- Yardstick: the prose rule of AGENTS.md section 4b, the queue rule of AGENTS.md section 4, the reusable-setup rule for the two new AGENTS.md sentences, and contradictions between the ADRs, `architecture.md` and AGENTS.md.
- Findings were formed first. Then the earlier files in `docs/reviews/` were read, and repeats are marked "known".
- Every number in report sections 1, 3 and 4 was checked against the tables of sections 2 and 3. All match, so no finding below is about a wrong number. The QR capacities were not recomputed.
- No file other than this one changed. Protected means the fix edits `docs/**`, which needs the owner's review (ADR-035). AGENTS.md is not protected, but the owner reviews it until the reviewer agent exists (AGENTS.md section 4). Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order

1. Card A (decided: (a)), then G2: the scope of the two new AGENTS.md sentences. The report fixes below are measured against them.
2. Card B (decided: (c)), then A3, A2, A1 and Q1: the open list of the row "Identity and signed events" and next-work item 2, in one edit.
3. Card C (decided: (a)), then D1: ADR-087's why line and header.
4. R2, R3, R1, R4, R9, R8, then R5: the prose of report sections 1, 3 and 4.
5. R6, R7: the generator `summarise.mjs`, then regenerate section 2.
6. R10, R11: the report's status paragraph and section 5.
7. V1: the 2026-11-30 review file.

## Spike 3 report (`docs/spikes/spike-3-report.md`)

**R1 · `docs/spikes/spike-3-report.md:9`**
- What: the bullet is headed "**(1) Support (desktop Chromium 158):**", and from its fourth sentence on it covers the phone and the tablet in Chrome and Firefox.
- Why: the reader takes the heading as the bullet's scope and stops when phone numbers follow.
- Fix: "**(1) Support:**", then "On the desktop (Chromium 158), …".
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`1aaab78`).

**R2 · `docs/spikes/spike-3-report.md:10`**
- What: bullet (2) has thirteen sentences. Its conclusion, in bold ("Checking every signature at each start misses the replay target of 10 s …"), is the sixth. After it come card A's outcome, the signed-but-unchecked blocks, and two Firefox outliers with their round times.
- Why: prose rule of AGENTS.md section 4b: lead with the point and cut what the reader does not need to act. Section 1 answers the brief, and the outliers explain the p95 column of section 2, not the answer.
- Fix: open the bullet with the bold sentence, then the desktop and device numbers. Move the outlier sentence to a footnote under section 2, table 2, next to the p95 it explains.
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`1aaab78`): the bold sentence leads; the outliers sit under the footnote of section 2 and point to the new table 3.

**R3 · `docs/spikes/spike-3-report.md:10`**
- What: "Ed25519 12.8 s, P-256 16.5 s, against 1.56 s and 1.34 s". Read in order, Ed25519 is set against 1.56 s and P-256 against 1.34 s. The two numbers are the two baselines of the sentence before: layout (3) unsigned and spike 1's format.
- Fix: "Ed25519 12.8 s and P-256 16.5 s, against 1.56 s for layout (3) unsigned and 1.34 s for spike 1's format".
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`1aaab78`).

**R4 · `docs/spikes/spike-3-report.md:10, 119`**
- What: after card A (c), the blocks stay as without signatures. The next sentence still reports "blocks that carry the signatures, unchecked: 1.47 s … noise", and line 119 gives their +20 %, without saying what either number is for.
- Why: the reader wonders why a layout the owner did not choose is measured in section 1. These two numbers are the cost of option (b) of card A, which the report keeps open ("rebuilding the blocks with the signatures stays possible", line 144).
- Fix: one clause in front: "Should revocation need blocks with signatures (card A (b), section 4), they cost nothing measurable at replay: …". Line 119 likewise.
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`1aaab78`), in section 1 and section 3.

**R5 · `docs/spikes/spike-3-report.md:10, 111, 144`**
- What: numbers in prose that come from no table of the report and name no cells: "unsigned rounds spread from 3.5 to 4.3 s", "the other two 15.7 and 16.5 s", "the other two 3.4 and 3.7 s" (line 10, from the result files); "372 B in the median and at most 525 B", "2.5 % …, 5.5 % with 64 B more" (line 111, from the `Sizes` output); "spike 1: 11.6 s in Chrome on the phone" (line 144, another report's number without its section).
- Why: AGENTS.md section 4b, the two sentences this item added: "In a report, every number in prose comes from a table of the report or names the cells it is derived from", and "elsewhere name the report section and its conclusion, not its numbers". The item adds the rule and leaves its own report outside it.
- Fix: have the generator write a table of round times per configuration (or the minimum and maximum next to the median), and have `Sizes` write the payload sizes and bucket shares as a table. Point line 144 to the spike 1 report section with its conclusion ("one Web Crypto call per event dominates the replay") and no number.
- Effort: M (two generators). Protected: yes for the report, no for the generators in `spikes/`.
- Known in kind (2026-11-29-pr20-late-changes R1, R2; 2026-11-30-spike-3-docs R4, R5).
- **Done 2026-12-03** (`1aaab78`): `summarise.mjs` writes table 3 (fastest to slowest round), `Sizes` writes the payload sizes as a table; line 144 names spike 1 report section 2.1 and its conclusion. The check `ReportNumberRules` is queued (`docs/plan/next-work.md`, "Checks for the repeat findings").

**R6 · `docs/spikes/spike-3-report.md:36`** (generated by `spikes/spike-3/harness/summarise.mjs`)
- What: "Change in bold: against spike 2's layout (3) unsigned; after the slash, and in the column of layout (3) unsigned: against spike 1's format." The reader has to parse the sentence twice to learn that the column "Layout (3) unsigned" has one percentage and the other columns have two.
- Fix: two percentage columns per algorithm, or one line per baseline: "**Bold:** against layout (3) unsigned. **After the slash**, and the only percentage in the column 'Layout (3) unsigned': against spike 1's format."
- Effort: S. Protected: no for the generator; the regenerated report is under `docs/`.
- Known (2026-11-30-spike-3-docs R9, fixed in part).
- **Done 2026-12-03** (`1aaab78`), one sentence per baseline.

**R7 · `docs/spikes/spike-3-report.md:25-90`** (generated; labels from the result files)
- What: every device row repeats "(phone, on-device runner, no adb)". "adb" is not defined in this report (it is in the spike 1 report, line 12). The tablet is "Samsung tablet" in Chrome and "Samsung Tablet" in Firefox, so the eye stops on two devices that are one.
- Fix: in the generator, give the label as device and browser ("Fairphone 5, Chrome 158"), and say once above table 1 that every device row ran in the on-device runner without a computer (section 5). Normalise the model name, or correct the label in `tablet-samsung-firefox-aot.json`.
- Effort: S. Protected: no for the generator and the result file; the regenerated report is under `docs/`.
- **Done 2026-12-03** (`1aaab78`): labels are device and browser, the AOT build and the on-device runner are said once above table 1; the generator normalises "Tablet", the result file stays as recorded.

**R8 · `docs/spikes/spike-3-report.md:105`**
- What: "The throttling slows Web Crypto as well: a check takes about 4 times as long (section 2, table 1)". Table 1 gives 4.2 times (Ed25519, 270 against 65 µs) and 4.8 times (P-256, 419 against 87 µs).
- Fix: "4 to 5 times as long".
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`1aaab78`).

**R9 · `docs/spikes/spike-3-report.md:119`**
- What: "so the check on arrival costs only the 2.5 % of the envelopes". Next to the time costs of section 1, "costs" reads as time. It means stored size.
- Fix: "so signing adds only the envelopes' 2.5 % to what a device stores".
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`1aaab78`).

**R10 · `docs/spikes/spike-3-report.md:152`**
- What: section 5 opens with "Needed: the phone and the tablet, each in Chrome, Firefox and, on a borrowed iPhone or iPad, Safari". The status paragraph (line 5) and section 1 say Chrome and Firefox are done on both devices.
- Why: the owner reads section 5 to act, and it asks for four runs that are already in the tables.
- Fix: "Left: Safari on a borrowed iPhone or iPad (every iOS browser runs on WebKit); the phone and tablet runs in Chrome and Firefox are done (status)."
- Effort: S. Protected: yes.
- Known in kind (2026-11-29-blob-buckets-docs B9: a status not updated when the text it sums up changed).
- **Done 2026-12-03** (`1aaab78`). The summary rule proposed under "Overlap" is in AGENTS.md section 4b (`aef4198`).

**R11 · `docs/spikes/spike-3-report.md:5`**
- What: "Chrome reports Android 10 in its reduced user agent, and Firefox on the tablet sent a desktop user agent, so its result file records the operating system as 'unknown'."
- Why: no table of the report shows an operating system, so the reader of the status has nothing to act on.
- Fix: drop the sentence, or move it to section 6 under "Simplifications".
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`1aaab78`): moved to section 6, "Simplifications".

## `docs/architecture.md`

**A1 · `docs/architecture.md:1001`**
- What: the spike status sentence ("Spike 3, desktop (2026-11-30) and the owner's phone and tablet … the Safari run is pending") sits inside the open list, between the item "when signatures are checked" and the item "with sharing: whether a tree has an owner …", joined by semicolons.
- Why: the reader cannot tell where the open list resumes. "With sharing:" reads as part of the spike's result.
- Fix: end the open list's own-device part at "when signatures are checked (…)", and put the spike sentence after it as its own sentence. Then start "Open with sharing: …".
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`7de2d73`).

**A2 · `docs/architecture.md:1001`; `docs/plan/next-work.md:16-18`**
- What: "non-repudiation or deniability (owner, 2026-12-03; where the signature sits is answered above: inside the encryption)". The parenthesis records that the owner asked a second question and answered it on the same day. next-work item 2 says the same.
- Why: prose rule of AGENTS.md section 4b: a decision's history once, in its ADR. A reader of the open list only needs the open question. The answer is already in the row ("the signature stays inside the encryption … (ADR-015)").
- Fix: "non-repudiation or deniability (owner, 2026-12-03): …", without the second clause, in the row and the queue.
- Effort: S. Protected: yes.
- **Done 2026-12-03** (`7de2d73`), in the row and the queue.

**A3 · `docs/architecture.md:1001`; `docs/plan/next-work.md:15`**
- What: the open list holds "when signatures are checked (on arrival or at each replay, spike 3; checked on arrival, the signatures stay in the envelopes only and a block rebuild trusts them, owner, 2026-11-30, card A …)". The owner decision is not in bold, and it sits in the list of what is open. The row's last sentence keeps "if signatures are checked at each replay, the replay budget", and next-work item 2 still lists "checking on arrival or at each replay" as open.
- Why: card A (c) of 2026-11-30 decides what a block rebuild trusts on the premise that signatures are checked on arrival. Whether the owner decided the premise as well, the row does not say. In section 9, bold marks owner decisions (2026-11-30-spike-3-docs A1).
- Fix: as card B, decided (c) by the owner, 2026-12-03.
- Effort: S. Protected: yes.
- Known in kind (2026-11-30-spike-3-docs A1: what is bold and what is not in section 9).
- **Done 2026-12-03** (`7de2d73`) as card B (c). The AGENTS.md rule proposed under "Overlap" is in section 4 (`aef4198`).

## `docs/plan/next-work.md`

**Q1 · `docs/plan/next-work.md:14-18`**
- What: item 2 lists the row's open points ("algorithm, checking on arrival or at each replay, vouching token") and repeats the row's 2026-12-03 question with its parenthesis (A2).
- Why: AGENTS.md section 4: the queue "only orders and points to where things are decided; it does not repeat them". A3 and A2 now need the same edit in two places.
- Fix: "Then the open decision 'Identity and signed events' (`docs/architecture.md` section 9) and one `Proposed` ADR, with the glossary entries of G1 (`docs/reviews/2026-11-30-spike-3-docs.md`)."
- Effort: S. Protected: yes.
- Known in kind (2026-11-29-blob-buckets-docs B4; 2026-11-29-doc-pointer-rules D4; 2026-11-30-spike-3-docs A2, Q1).
- **Done 2026-12-03** (`7de2d73`). The check `RepeatedProseRules` is queued (`docs/plan/next-work.md`, "Checks for the repeat findings").

## `docs/adr/ADR-087-stored-size-limits.md`

**D1 · `docs/adr/ADR-087-stored-size-limits.md:7, 29`**
- What: the why line now names two spikes in one parenthesis: "estimated from the spike's layout; version 15 at level M holds 412 bytes … spike 3 report section 3". "The spike's layout" meant spike 1, the only spike the line named before. The header records each earlier change of the ADR with its date (lines 7 to 11), and the owner-approved correction of 2026-12-03 is not among them.
- Why: the reader of the ADR cannot tell which spike's layout is meant, or that the line was corrected and why. The history sits only in card C of the 2026-11-30 review and in commit `2c3c5f7`.
- Fix: "estimated from spike 1's layout". For the header, see card C, decided (a) by the owner, 2026-12-03.
- Effort: S. Protected: yes.
- **Done in part 2026-12-03:** the header line of card C (a) (`93cc23b`). "spike 1's layout" **done 2026-12-03** with the snapshot marks of card A (E2), approved by the owner.

## `docs/reviews/2026-11-30-spike-3-docs.md`

**V1 · `docs/reviews/2026-11-30-spike-3-docs.md:3, 75`**
- What: the TL;DR says "2 needed an owner decision (cards at the end, decided … A (c), B (a))", and the file has three cards (C added 2026-12-03, decided (a)). R7's second "Done" names no commit, while every other "Done" does (`2c3c5f7`).
- Why: the TL;DR is what a reader takes from the file, and it misses the one decision that changed an `Accepted` ADR.
- Fix: "3 needed an owner decision (… A (c), B (a), C (a))"; add `2c3c5f7` to R7.
- Effort: S. Protected: yes.
- Known in kind (as R10).
- **Done 2026-12-03** (`1ea0e04`).

## AGENTS.md

**G1 · `AGENTS.md:132`**
- What: "Write a measurement once, in its report; elsewhere name the report section and its conclusion, not its numbers." ADR why lines carry measurements as their reason: ADR-086 (11.6 s against 1.2 s), ADR-087 (31.5 % against 137.6 %, 154 % against 310 %; and, from this item, 412 and 375 bytes). So do the rows of section 9 (for example "Local storage engine": 15.9 s, 8.1 s, 7.0 s).
- Why: read as written, the rule asks to strip the numbers from every ADR why line and section 9 row, which `docs/adr/README.md` ("`why` gives the reason in one line") does not ask for. Read with an unwritten exception, the next agent does not know where the exception ends. The edit of ADR-087 in this same item adds two numbers from a report to a why line.
- Fix: as card A, decided (a) by the owner, 2026-12-03.
- Effort: S. Protected: no (AGENTS.md; the owner reviews it until the reviewer agent exists).
- **Done 2026-12-03** as card A (a) for AGENTS.md (`aef4198`) and the rows of `docs/architecture.md` section 9 (`a4b654a`). AGENTS.md changed to the owner's middle way the same day (card A). **Done 2026-12-03** for the why lines: snapshot marks in ADR-086, ADR-087 (with D1) and ADR-088, approved by the owner edit by edit.

**G2 · `AGENTS.md:132`**
- What: "… or names the cells it is derived from." Report section 1 names a table ("section 2, table 1") or nothing, never cells. It is unclear whether a table reference is enough or row and column are needed.
- Why: a rule an agent cannot tell it has met is one it meets differently each time.
- Fix: "… or names the table it is derived from (section and table)", or, if cells are meant, "(table, row and column)".
- Effort: S. Protected: no.
- **Done 2026-12-03** (`aef4198`): "names the table it is derived from (section and table)", as report section 1 does.

Checked, no finding: every "Done" and "Already fixed" in the 2026-11-30 review holds in the files (R1 to R16, A1 to A4, Q1, Q2, the placement of G1 and of the two checks in next-work item 8, card C in ADR-087). The 10 s replay target the report cites is the trigger of the row "Local storage engine". The two new AGENTS.md sentences use no term of `eng/domain-terms.txt`, and AGENTS.md is not a file of `eng/reusable-setup.txt`, so the reusable-setup rule is met. They contradict no other rule of AGENTS.md (for G1, see card A). The report says "item", "tree", "device" and "event" as ADR-063 and the glossary use them, and it never says "delete" or "zoom". The `Sizes` label "none (as ADR-087)" and the summarise.mjs header changes are what the 2026-11-30 review asked for.

## Overlap with earlier reviews

- R5: known (2026-11-29-pr20-late-changes R1, R2; 2026-11-30-spike-3-docs R4, R5). This is the third time, and it came back in the item that added the AGENTS.md rule for it. The harness check is placed (next-work item 8: the harness writes section 1's figures). Proposal for a check that also covers hand-written prose: `ReportNumberRules` in the architecture rules reads each `docs/spikes/*-report.md`. Every number with a unit (`ms`, `s`, `µs`, `B`, `kB`, `MB`, `%`) on a line that is not a table row must also occur in a table cell of the same file. Numbers from another report fail, which is the "name the section, not its numbers" rule. The unit list and the report glob go in their own file under `eng/`, listed in `eng/reusable-setup.txt`. Existing hits go into an allowlist that only shrinks, like `eng/pending-renames.txt`.
- Q1, A2: known (2026-11-29-blob-buckets-docs B4; 2026-11-29-doc-pointer-rules D4; 2026-11-30-spike-3-docs A2, Q1). This is the fourth time. The AGENTS.md rules (section 4, section 4b) have not stopped it, so it should become a check. Proposal: `RepeatedProseRules` fails when `docs/plan/next-work.md` shares a run of 12 or more words with another file under `docs/`. Quoted titles of open decisions and next-work items are short and stay below the limit. The file pairs and the run length go in a list file under `eng/`, listed in `eng/reusable-setup.txt`.
- R10, V1: known in kind (2026-11-29-blob-buckets-docs B9, a status column not updated; 2026-11-29-item-10-sweep S4, a summary that keeps a renamed term, with an AGENTS.md rule proposed in next-work item 8). No check can tell a stale summary from a current one. Proposed AGENTS.md rule, in the prose rule of section 4b, to replace the one proposed for S4: "When you change a text that a TL;DR, status line or status column sums up, update the summary in the same edit."
- R6: known (2026-11-30-spike-3-docs R9). The fix was taken in part. No new check.
- A3: known in kind (2026-11-30-spike-3-docs A1). No check can tell an owner decision from a proposal. Proposed AGENTS.md rule, in section 4: "In `docs/architecture.md` section 9, write an owner decision in bold with its date, outside the row's open list."
- New kind, G1: a rule added to AGENTS.md without its scope against ADR why lines. No check. Watch whether it comes back.
- New kinds, R1 to R4, R7 to R9, R11, A1, D1: single wording issues. No check.

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: the scope of "write a measurement once, in its report" (G1)**
- (a) The rule binds every text outside the report, ADR why lines and section 9 rows included. Consequence: one source per number, and nothing drifts when a device run changes a report. Cost: the why lines of ADR-086 and ADR-087 and several section 9 rows are rewritten to name the report section and its conclusion. Each is an edit of an `Accepted` ADR, which the owner approves one by one. Risk: a why line without its numbers no longer shows the size of the reason ("far too slow" instead of "11.6 s against 1.2 s").
- (b) The rule binds every text except ADR why lines, which may quote the numbers they rest on with the report section. AGENTS.md says so in the same sentence. Consequence: ADRs keep their evidence and the section 9 rows lose their numbers. Cost: the section 9 rows are rewritten when next touched. Risk: an ADR's numbers can drift from a report that a later device run changes, and nothing checks it.
- (c) The rule binds new text only. ADR why lines and section 9 rows keep the numbers they have, and new numbers in them are allowed when they name the report section. Consequence: no rewrite. Risk: the rule is unclear at its edge, and the next reviewer finds repeats the rule allows.
- **Decided by the owner, 2026-12-03: (a)**. The rule binds every text outside the report, ADR why lines and the rows of `docs/architecture.md` section 9 included. Each edit of an `Accepted` ADR that follows from it still needs the owner's approval, edit by edit.
- **Changed by the owner, 2026-12-03, to a middle way, replacing (a):** an ADR why line may keep a number marked as a snapshot with spike, date and report section, for example "(spike 1, 2026-11-25, report section 2.1)". The rows of `docs/architecture.md` section 9 and other running texts name the report section and its conclusion, not its numbers. Reports are unchanged: every number in prose comes from a table or names it. The why lines of ADR-086, ADR-087 and ADR-088 keep their numbers and get the snapshot mark, each edit approved by the owner. **Approved by the owner, 2026-12-03: E1 (ADR-086), E2 (ADR-087, with D1) and E3 (ADR-088), each as proposed; applied the same day, recorded in each ADR's header.**

**Card B: is "check signatures on arrival" decided (A3)?**
- (a) Yes: card A (c) of 2026-11-30 decided it, since it rests on it. The row records "**Decided by the owner, 2026-11-30: signatures are checked on arrival, not at replay; they stay in the envelopes only, and a block rebuild trusts them**" outside the open list. The clause "if signatures are checked at each replay, the replay budget" goes, and next-work item 2 no longer lists it. Consequence: the identity ADR takes it as given. Risk: the Safari run, which is still to come, cannot reopen it without a new decision.
- (b) No: card A (c) holds only if the identity ADR chooses checking on arrival. The row says so: "when signatures are checked (on arrival or at each replay, spike 3); if on arrival, the signatures stay in the envelopes only and a block rebuild trusts them (owner, 2026-11-30, card A …)". Consequence: the identity ADR proposes the timing, and the owner decides it with the ADR. Risk: the measured case for checking at each replay (8 to 14.5 times the replay) stays formally open, although nobody argues for it.
- (c) Decided in part: check on arrival is decided for own devices (release 1, S2), and with sharing it is open again, because a later key revocation may ask for re-checks. Consequence: release 1 has its rule, and revocation keeps its question. Cost: the row splits the item between the own-device list and the sharing list. Risk: two places in the row to keep in step.
- **Decided by the owner, 2026-12-03: (c)**. Signatures are checked on arrival on own devices (release 1, S2). With sharing the question is open again, because a key revocation may ask for re-checks.

**Card C: how ADR-087 records the correction of its why line of 2026-12-03 (D1)**
- (a) A header line: "Why line corrected by the owner 2026-12-03: QR capacity of version 15 (spike 3 report section 3; card C of `docs/reviews/2026-11-30-spike-3-docs.md`)". Consequence: the ADR shows its own history, as it does for the changes of 2026-11-25 and 2026-11-29. Cost: a further edit of an `Accepted` ADR, approved by the owner.
- (b) No header line. The correction lives in git history and in card C. Consequence: no further ADR edit. Risk: a reader who compares the why line with an older copy, or with the spike 1 report's 363 bytes, finds no note in the ADR.
- (c) A convention in `docs/adr/README.md`: a factual correction of a why line, approved by the owner, is recorded in the header as "Corrected <date> (what)". Applied to ADR-087 now. Consequence: one form for every later correction. Cost: an edit of `docs/adr/README.md` (protected) and of ADR-087.
- **Decided by the owner, 2026-12-03: (a)**. ADR-087 gets the header line "Why line corrected by the owner 2026-12-03 …" as worded in (a). The owner approved this edit of the `Accepted` ADR with the decision; it is made in the item "Act on the review".
