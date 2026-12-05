# Docs review of the measurement rule fixes and the NSA note, 2026-12-04

TL;DR: an independent review of commits `260afaf..91a81a5`: the owner's note on the NSA post-quantum advisory in the row "Identity and signed events" (`docs/architecture.md` section 9) and the work item "Act on the review" of `docs/reviews/2026-12-03-measurement-rule-docs.md`. The item does what its review asked: every finding is applied, the why-line rule and the header line form are in `docs/adr/README.md`, and the three why lines match their report sections apart from one number in ADR-088. The NSA note mostly reads as open questions with a source, but its first clause restates the advisory in the imperative, so it reads like a direction, and its second source has no link or date. What is left: the new format rule covers every number while its form fits only spike reports; the dated header lines of 2026-12-03 were reworded on 2026-12-04, which the format does not describe; and the dates in source marks age when a report's status line moves. 10 findings: 8 touch protected paths (`docs/**`), 2 touch AGENTS.md. 4 are known in kind. 2 needed an owner decision (cards at the end, decided by the owner on 2026-12-04: A (a), B (a)): only measured numbers in a why line need a source mark, in the spike form or as "(test project or command, date)" when no report holds the number; a source mark keeps its date when the report's status line moves, and the date points to that report version in git history. With these two decisions the measurement rule is complete (owner, 2026-12-04).

## Status of the findings (2026-12-05)

- Done: G1, G2 (AGENTS.md sections 2 and 4b point to `docs/adr/README.md`), F1 and R1 (`docs/adr/README.md`, cards A and B), F2 in `docs/adr/README.md` (header line rewording, example ADR-086), N1, N2, N3 (row "Identity and signed events"; N2 with the joint statement's date and a press report, the agencies' own text not found), N4 (next-work item on spike 3), the proposed AGENTS.md rule of N1 (section 4, owner notes); the proposed checks `AdrHeaderRules` and `MarkedNumberRules` are queued (`docs/plan/next-work.md`, "Checks for the repeat findings").
- E1 done 2026-12-05 (ADR-088 why line and header line, approved by the owner). F2's part in ADR-087 rejected by the owner 2026-12-05: the merge sentence stays as history.
- Note added with the owner's approval 2026-12-05: the joint statement concerns AI advances against cryptography, not quantum computing (per press reports).

## How the review ran

- One reviewer agent that did not do the work read AGENTS.md, `docs/adr/README.md`, the changed ADRs (ADR-086, ADR-087, ADR-088), ADR-015 and ADR-073 for the envelope and the algorithms the NSA note touches, and the diff `260afaf..91a81a5` with the whole branch as context.
- Every number in the three changed why lines was checked against the report section its mark names (`docs/spikes/spike-1-report.md` sections 2.3 and 3, spike 2 section 8, spike 3 section 3). Every why line of `docs/adr/` was read against the new rule in `docs/adr/README.md`.
- Findings were formed first; the earlier files in `docs/reviews/` were read afterwards, and repeats are marked "known (file, finding id)".
- No file but this one was changed. "Protected" means the fix edits `docs/**`, which needs the owner's review (ADR-035); an edit of an `Accepted` ADR needs the owner's approval.
- Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order

1. Card A, then F1: which numbers in a why line need a source mark, and the form for a measurement without a report.
2. Card B, then R1: what happens to a source mark when its report's status line moves; before the Safari runs (next-work items 1 and 2) move two status lines.
3. F2, G1, G2: the header line form in `docs/adr/README.md` and the pointers to it in AGENTS.md.
4. E1: ADR-088's "200 … with `strict`", one edit approved by the owner.
5. N1, N2, N3: the NSA note in the row "Identity and signed events", then N4: its open check in the queue.

## AGENTS.md

**G1 · `AGENTS.md:22`**
- What: "A rule about how an ADR is written goes into `docs/adr/README.md`; this file names it there."
- Why: "names it there" reads as "this file names the rule in the README". What is meant is that AGENTS.md points to the README. The eye stops on "there".
- Fix: "A rule about how an ADR is written goes into `docs/adr/README.md`; this file points to it and does not restate it." (The second half also covers G2.)
- Effort: S. Protected: no.

**G2 · `AGENTS.md:21, 134`**
- What: the why-line rule stands twice in AGENTS.md besides `docs/adr/README.md:43`: section 2 "A number in it carries a source mark [docs/adr/README.md]" and section 4b "An ADR why line may give a number with a source mark (`docs/adr/README.md`)". One reads as a duty, the other as a permission.
- Why: line 22 says a rule about how an ADR is written lives in the README and AGENTS.md only points to it. Two wordings of one rule invite the reader to look for a difference; when the README rule changes (card A), three places must follow.
- Fix: keep section 2's pointer; in section 4b replace the sentence by "Numbers in ADR why lines: `docs/adr/README.md`." or drop it.
- Effort: S. Protected: no.
- Known (2026-12-03-measurement-rule-docs, card A: a rule about ADR text kept outside the ADR format).

## `docs/adr/README.md`

**F1 · `docs/adr/README.md:43`**
- What: "A number in a `why` line carries a source mark: spike, the date of the report's status line and the report section that holds the number …". Read literally it covers every number: "GDPR Art. 17" (ADR-091), "open question 14" (ADR-067), "UX decision D-45" (ADR-063). Its form fits only a spike report; a measurement without a report, which AGENTS.md section 4b now allows in "the one place that records it, with its date and its source (test project or command)", has no form if that place is a why line.
- Why: the rule promises a check (`MarkedNumberRules`, proposed in the 2026-12-03 review) that would fail on every article or question number. The next ADR that quotes a PF6 budget figure finds no mark to write.
- Fix: "A measured number in a `why` line carries a source mark …"; the form for a measurement without a report follows card A.
- Effort: S after card A. Protected: yes.

**F2 · `docs/adr/README.md:44`; `docs/adr/ADR-086-local-event-blocks.md:11, 13`; `docs/adr/ADR-088-write-acknowledgement.md:9, 11`; `docs/adr/ADR-087-stored-size-limits.md:13`**
- What: the format names one kind of edit, `Why line corrected / marked / corrected and marked by the owner <date>: what (source)`. The 2026-12-04 lines of ADR-086 and ADR-088 also record an edit of a header line ("'source marks' in the line above"), and the 2026-12-03 lines above them now use "source marks", a word coined on 2026-12-04. ADR-087, which the format gives as its example ("as ADR-087"), has a 2026-12-03 line that ends in a 2026-12-04 sentence ("The two header lines of 2026-12-03 merged into this one …"), outside the form "what (source)"; ADR-086 and ADR-088 record their 2026-12-04 edit in a line of its own.
- Why: `docs/adr/README.md` keeps amended text readable as history; a dated header line that carries a later word no longer says what was written on its date. The example of the form is the one ADR that does not follow it, so the next edit has two models.
- Fix: one sentence in `docs/adr/README.md:44`: "A rewording of an earlier header line is named in the edit line of the day it is made, as ADR-086"; change the example to "(as ADR-086)". ADR-087's merge sentence stays as history or moves into a line of 2026-12-04, with the owner's approval.
- Effort: S. Protected: yes (README and an `Accepted` ADR).
- Known in kind (2026-12-03-measurement-rule-docs, E2; 2026-12-03-spike-3-review-fixes, D1: the header lines of ADR-087).

## ADRs

**E1 · `docs/adr/ADR-088-write-acknowledgement.md:24`**
- What: "… but only 200 desktop Chromium kills ran with `strict` (the rest with the browser default); there `strict` cost about 13 % write throughput (spike 1, 2026-11-25, report section 2.3)". Section 2.3 gives "200 per variant for the mixed workload" and "`relaxed` against `strict` in Chromium", but neither that 200 kills ran with `strict` nor "browser default"; its word is `relaxed`.
- Why: the mark promises every number of the clause in section 2.3. The reader who checks finds 900, 40, 20 and 13 % there, but not "200 with `strict`", and does not know whether "browser default" and `relaxed` are one thing.
- Fix: name the table that holds the split, "(spike 1, 2026-11-25, report section 2.3 and table T5)", if T5 shows it; and write `relaxed` for "the browser default", or "the browser default, `relaxed`".
- Effort: S. Protected: yes, an edit of an `Accepted` ADR.
- Known (2026-12-03-measurement-rule-docs, E1 and E3: a marked number not in the section its mark names).

## `docs/architecture.md` section 9 (row "Identity and signed events")

**N1 · `docs/architecture.md:1001`**
- What: "note (owner, 2026-12-04), after the NSA advisory PP-26-4956 …: move key exchange to post-quantum or hybrid without waiting, and put quantum-resistant signatures first where they are hard to replace later; …". The clause has no subject; inside an owner note it reads as the owner's direction, while it is the advisory's advice. The rest of the note is open questions ("open for the identity ADR", "open check, not verified").
- Why: the identity ADR will be drafted from this list. A reader who takes "move key exchange … without waiting" as a direction would rule out option (C) or require a hybrid exchange, which the note itself leaves open.
- Fix: "… the advisory advises moving key exchange to post-quantum or hybrid without waiting, and putting quantum-resistant signatures first where they are hard to replace later; …".
- Effort: S. Protected: yes.
- Known in kind (2026-12-03-spike-3-review-fixes, A1 and A3; 2026-11-30-spike-3-docs, A1; 2026-12-03-measurement-rule-docs, G3: which kind of statement a part of the row is).

**N2 · `docs/architecture.md:1001`**
- What: the note links the NSA press release of 2026-12-02, not the advisory PP-26-4956 it names, and gives the second source, "a joint statement by CISA and the Office of the National Cyber Director", with neither link nor date.
- Why: the joint statement is the one counterweight in the note ("not an immediate and widespread threat"); without a source it cannot be checked when the identity ADR weighs the two. Whether the summary comes from the advisory or from the press release is not said.
- Fix: add the joint statement's link and date; write "after the NSA advisory PP-26-4956 …, as summarised in its press release ([…])" if the advisory itself was not read.
- Effort: S. Protected: yes.

**N3 · `docs/architecture.md:1001, 1002`**
- What: the note asks about "crypto agility, that is whether a signed event carries an algorithm id". The same row's note of 2026-12-03 and the row "Threat model for members and devices" (line 1002) already say "the algorithms stay replaceable". The question about ML-DSA stands apart from the open item "the algorithm (Ed25519 or ECDSA P-256 through Web Crypto …)" later in the same list.
- Why: two names for one point, and two places for one choice, make the reader ask whether the identity ADR has one open question or two. The algorithm item looks complete while it is not.
- Fix: "open for the identity ADR: how the algorithms stay replaceable (row "Threat model for members and devices"), for example a signed event that carries an algorithm id …"; in the algorithm item: "the algorithm (Ed25519 or ECDSA P-256 through Web Crypto, or a post-quantum one, note of 2026-12-04: …)".
- Effort: S. Protected: yes.

## `docs/plan/next-work.md`

**N4 · `docs/plan/next-work.md:11-15`** (item 2)
- What: the note adds new work, "open check, not verified: whether Web Crypto in the target browsers offers ML-KEM or ML-DSA". No item of the queue names it. Item 2 runs the device runner in Safari and then settles the open decision, the natural place for the check.
- Why: AGENTS.md section 4: when you find new work, add it to the queue with its source. An unqueued check is likely missed when the identity ADR is drafted.
- Fix: in item 2, after "Then settle the open decision …": "with the open check of the owner's note of 2026-12-04 there".
- Effort: S. Protected: yes.

## Spike reports

**R1 · `docs/spikes/spike-3-report.md:5`**
- What: the status line moved from 2026-12-02 to 2026-12-03 so that ADR-087's mark "spike 3, 2026-12-03" holds (`44a90c7`); no measurement changed. Next-work items 1 and 2 will change the status lines of spike 2 and spike 3 after the Safari runs; ADR-087's marks "spike 2, 2026-11-29" and "spike 3, 2026-12-03" then name dates that no status line shows.
- Why: card B of the 2026-12-03 review chose the status-line date for one date per report, easy to check. That holds only while the status line stays; nothing says what the mark does when it moves, and each move would need an edit of an `Accepted` ADR.
- Fix: as card B.
- Effort: S to M, after card B. Protected: yes.

## Overlap with earlier reviews

- G2: known (2026-12-03-measurement-rule-docs, card A). The rule now lives in `docs/adr/README.md`, and AGENTS.md restates it in two wordings. A check cannot tell a restated rule from a pointer. Proposed AGENTS.md rule, folded into G1's fix of line 22: "…; this file points to it and does not restate it."
- F2: known in kind (2026-12-03-measurement-rule-docs, E2; 2026-12-03-spike-3-review-fixes, D1). Third time a header line of an ADR drifts from its form. Proposed check: `AdrHeaderRules` in the architecture rules matches every header line of `docs/adr/*.md` that starts with "Why line" against the form of `docs/adr/README.md` (`Why line (corrected|marked|corrected and marked) by the owner <date>: <what> (<source>).`) and fails on any other.
- E1: known (2026-12-03-measurement-rule-docs, E1 and E3). That review proposed `MarkedNumberRules` and said to watch whether the kind comes back; it came back. Proposed check: build `MarkedNumberRules` as described there (each number of the clause before a mark "(spike N, date, report section X)" must occur in that section of `docs/spikes/spike-N-report.md`, or in a table the mark names), after card A settles which numbers count.
- N1: known in kind (2026-12-03-spike-3-review-fixes, A1 and A3; 2026-11-30-spike-3-docs, A1; 2026-12-03-measurement-rule-docs, G3). No check can tell a direction from a quoted source. Proposed AGENTS.md rule, next to the section 9 rule of section 4: "A note that reports an outside source names the source as the subject ("the advisory advises …"), so it does not read as the owner's direction."
- New kinds, F1, N2, N3, N4, R1, G1, cards A and B: single wording issues or open questions. No check.

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: which numbers in a why line need a source mark, and the form without a report (F1)**
- (a) Measured numbers only; a spike measurement takes "(spike N, date of the status line, report section X)", a measurement without a report takes "(test project or command, date)", as AGENTS.md section 4b says for section 9 rows. Consequence: every measurement can stand in a why line with a mark; ids, article and question numbers need none. Cost: one edit of `docs/adr/README.md`. Risk: two mark forms for one check (`MarkedNumberRules`) to read; a "(test project, date)" mark points at code that changes, so the number cannot be checked against a fixed text.
- (b) Measured numbers only, and only from a report; a measurement without a report goes into a report section first, or the why line gives the conclusion without the number. Consequence: one mark form, every marked number checkable against fixed text. Cost: a report section for each such number before it enters an ADR (M each time). Risk: why lines lose the size of their reason where no report exists, or the report is written only to carry one number.
- (c) Measured numbers only, spike form only; the form without a report is decided when the first such why line is drafted. Consequence: one word in `docs/adr/README.md` now. Risk: the next ADR author finds no form and asks, or picks one.
- **Decided by the owner, 2026-12-04: (a)**. Only measured numbers need a source mark: the spike form, or "(test project or command, date)" when no report holds the number.

**Card B: what a source mark does when its report's status line moves (R1)**
- (a) The mark keeps its date; the date names the version of the report it was read from, and git history holds that version. Consequence: no ADR edit when a report changes. Cost: one sentence in `docs/adr/README.md`. Risk: a reader who checks the mark against the report as it stands finds another date and possibly another number in that section.
- (b) Every mark that names the report is updated with the status line, each edit approved by the owner and recorded under the ADR's header. Consequence: marks always match the report as it stands. Cost: an `Accepted` ADR edit per mark at every status change (ADR-087 holds two marks on reports that change after the Safari runs). Risk: header lines pile up for edits that change no reason.
- (c) A report keeps its status lines as a dated list, appending a new one instead of moving the date; a mark names one of them. Consequence: every mark stays checkable against the report itself. Cost: a change of the status-line form in the spike reports and the summary rule of AGENTS.md section 4b, which the status line follows. Risk: the top of a report grows with each run, and the reader must find the latest status among several.
- **Decided by the owner, 2026-12-04: (a)**. A source mark keeps its date when the report's status line moves; the date points to that report version in git history.
