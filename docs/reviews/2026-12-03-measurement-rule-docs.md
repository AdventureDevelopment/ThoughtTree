# Docs review of the measurement rule and the snapshot marks, 2026-12-03

TL;DR: an independent review of the work item "Act on the review" of `docs/reviews/2026-12-03-spike-3-review-fixes.md` (commits `2e95f3f..41808e3`). The item does what its review asked: the section 9 rows name report sections instead of numbers, the report's prose numbers come from its tables, and the why lines of ADR-086, ADR-087 and ADR-088 carry marks with spike, date and report section. What is left is smaller. The new rule for why lines lives only in AGENTS.md, not in the ADR format, and calls its mark a "snapshot", a glossary term for something else. The date in a mark has no defined meaning, and the three dates in use mean three different things. One marked number (ADR-086's 11.6 s) is in no report text. One section 9 row keeps measurements that have no report. 12 findings: 9 touch protected paths (`docs/**`), 3 touch AGENTS.md (G1 also the headers of three ADRs). 4 are known in kind, and card A repeats a known kind. 3 needed an owner decision (cards at the end, decided by the owner: A (b) on 2026-12-03, B (a) and C (a) on 2026-12-04): the why-line number rule and the header line form go into `docs/adr/README.md`, the date in a mark is the date of the report's status line, and a measurement without a report stays in its one place with date and source. Every finding is done (2026-12-04); the ADR edits were approved by the owner edit by edit the same day.

## How the review ran

- One reviewer agent that did not write the change read AGENTS.md, `docs/adr/README.md`, ADR-086, ADR-087 and ADR-088 (each edited in the scope) and the `Accepted` ADRs whose `applies_to` matches the changed files: ADR-049 (`**`, licence, not touched), ADR-063 (`docs/**`, terms) and ADR-065 (`docs/**`, Focus, not touched). No `Accepted` ADR names `AGENTS.md`.
- It read the whole diff of `2e95f3f..41808e3`, the full rows of `docs/architecture.md` section 9 the scope edits (lines 993 to 1011), next-work items 2 and 8, the review files of 2026-11-30 and 2026-12-03, and the report sections every new snapshot mark names (spike 1 report sections 1, 2.1, 2.3, 2.5, 3 and table T10; spike 2 report section 8; spike 3 report section 3).
- Scope: the `docs/` changes and AGENTS.md. The spike code in the scope (`spikes/spike-3/`) was not reviewed (owner, 2026-11-29).
- Yardstick: the prose rules of AGENTS.md section 4b, the queue rule of AGENTS.md section 4, the glossary (ADR-063), and contradictions between the ADRs, `docs/architecture.md` and AGENTS.md.
- Findings were formed first. Then the earlier files in `docs/reviews/` were read, and repeats are marked "known".
- No file other than this one changed. Protected means the fix edits `docs/**`, which needs the owner's review (ADR-035); a fix in an `Accepted` ADR also needs the owner's approval of the edit. AGENTS.md is not protected, but the owner reviews it until the reviewer agent exists (AGENTS.md section 4). Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order

1. Card A, then G1 and G2: where the why-line rule lives and what its mark is called. The ADR fixes below take the word and the form from it.
2. Card B, then E1, E3 and E2: the date in a mark, then the three why lines and ADR-087's header, in one edit per ADR, each approved by the owner.
3. Card C, then A3: measurements without a report.
4. A1, A2, G3: the rows of section 9 and the decision rule of AGENTS.md section 4.
5. Q1, Q2: next-work items 2 and 8.
6. V1: the TL;DR of the 2026-12-03 review file.

## AGENTS.md

**G1 · `AGENTS.md:133`; `docs/adr/ADR-086-local-event-blocks.md:11`, `ADR-087-stored-size-limits.md:15`, `ADR-088-write-acknowledgement.md:9`**
- What: "An ADR why line may keep a number marked as a snapshot …"; the three ADR headers say "its numbers carry snapshot marks". The glossary (`docs/architecture.md` section 12) defines Snapshot as "A saved projection, used to speed up replay", and ADR-086 itself is about replay speed; the row "Snapshots across app updates" sits two rows above the rows that quote these ADRs.
- Why: ADR-063 asks for the glossary's terms in documents. A reader of ADR-086's header first reads "snapshot marks" as something about projection snapshots.
- Fix: a word the glossary does not use, for example "source mark" or "dated mark": "An ADR why line may keep a number with a source mark: spike, date and report section, for example …". The three ADR header lines keep their wording as history or take the new word, with the owner's approval.
- Effort: S. Protected: no for AGENTS.md; yes for the three ADR headers.
- Known (2026-11-26-clean-code, S6: "snapshot" used for something the glossary does not mean).
- **Done 2026-12-04:** "source mark" in AGENTS.md and `docs/adr/README.md` (`44a90c7`, `abc6881`); the three ADR headers approved by the owner 2026-12-04 and applied.

**G2 · `AGENTS.md:133`**
- What: "An ADR why line may **keep** a number …". It reads as a rule for numbers already there. Whether a new ADR, or a why line corrected later, may add a number with a mark is not said.
- Why: card A of the 2026-12-03 review lets why lines show the size of their reason. "Keep" limits that to ADR-086, ADR-087 and ADR-088, and the next agent drafting an ADR will read it either way.
- Fix: "An ADR why line may give a number with a mark …", if the owner meant every why line; otherwise "An ADR why line accepted before 2026-12-03 may keep …".
- Effort: S. Protected: no. The wording is the owner's (card A of the 2026-12-03 review), so the owner confirms which reading holds.
- **Done 2026-12-04** (`abc6881`): "give", after the owner's wording of card A (b), a number needs a mark.

**G3 · `AGENTS.md:58`**
- What: "When you record an owner decision in `docs/architecture.md` section 9: write it in bold with its date, outside the row's open list." The rows also hold owner statements that are not bold: "note (owner, 2026-12-03): (C) needs an asymmetric key exchange …" inside the open list of "Identity and signed events" (line 1011), and "Owner, 2026-11-25: evaluate the beta period's real experience … and decide again …" in "Snapshots across app updates" (line 995).
- Why: the rule does not say what is not a decision. The next agent either bolds every owner sentence or leaves a decision plain, and the bold no longer tells decisions apart.
- Fix: add one sentence: "An owner note or direction that decides nothing stays plain, as `note (owner, <date>)`, and may stand in the open list."
- Effort: S. Protected: no.
- Known in kind (2026-12-03-spike-3-review-fixes, A3; 2026-11-30-spike-3-docs, A1).
- **Done 2026-12-04** (`abc6881`).

## ADRs

**E1 · `docs/adr/ADR-086-local-event-blocks.md:29`**
- What: "read and decrypt 11.6 s with one call each per event against 1.2 s in blocks of 1,000 …; spike 1, 2026-11-25, report section 2.1". Section 2.1 gives the parts, "read 4.5 → 0.28 s, decrypt 7.0 → 0.90 s" (11.5 s), and section 3 says "11.5 → 1.2 s in Chrome (T10)". 11.6 s is the sum of the unrounded T10 cells (4.54 + 7.03 s) and occurs in no report text; T10 sits in `docs/spikes/spike-1/tables.md`. The second mark reads "(about 70 % more, report estimate; spike 1, 2026-11-25, report section 3)": "report" twice in one parenthesis.
- Why: the mark promises that the number is in the named section. A reader who checks finds 11.5 s there, the 2026-12-03 review card A quotes "11.6 s against 1.2 s" as well, and nothing tells which one is right.
- Fix: "11.5 s … against 1.2 s …; spike 1, 2026-11-25, report section 3" (section 3 holds both numbers), or keep 11.6 s and mark it "spike 1, 2026-11-25, table T10". Second mark: "(about 70 % more, an estimate; spike 1, 2026-11-25, report section 3)".
- Effort: S. Protected: yes, an edit of an `Accepted` ADR.
- **Done 2026-12-04:** approved by the owner 2026-12-04 (11.5 s, report section 3, "an estimate") and applied.

**E2 · `docs/adr/ADR-087-stored-size-limits.md:13, 15`**
- What: two header lines record two edits of the same why line on the same day: "Why line corrected by the owner 2026-12-03: QR capacity …" and "Why line marked by the owner 2026-12-03: … "spike 1's layout" named, D1 there." "D1" is a finding id of the 2026-12-03 review; in this repository "D-n" names a UX decision (AGENTS.md sections 1 and 4, "D-119" in next-work item 10).
- Why: "D1 there" makes the reader look for UX decision D-1. The two lines say one thing twice: the why line changed on 2026-12-03, and where the reasons are.
- Fix: one line: "Why line corrected and marked by the owner 2026-12-03: QR capacity of version 15 (card C of `docs/reviews/2026-11-30-spike-3-docs.md`); marks with spike, date and report section, and "spike 1's layout" (card A and finding D1 of `docs/reviews/2026-12-03-spike-3-review-fixes.md`)."
- Effort: S. Protected: yes, an edit of an `Accepted` ADR.
- **Done 2026-12-04:** approved by the owner 2026-12-04 and applied.

**E3 · `docs/adr/ADR-088-write-acknowledgement.md:22`**
- What: "Spike 1 found 0 losses in 940 desktop kills or closes and 20 phone swipe-aways, but only 200 desktop Chromium kills ran with `strict` …; there `strict` cost about 13 % write throughput (spike 1, 2026-11-25, report section 2.3)." The mark stands after the last number. Section 2.3 gives "900 kills (SIGKILL) and 40 orderly closes"; 940 is in the answers table of section 1.
- Why: the reader cannot tell whether the mark covers the whole sentence, and the first number is not in the section it names.
- Fix: "0 losses in 900 desktop kills, 40 closes and 20 phone swipe-aways", so every number of the sentence is in section 2.3.
- Effort: S. Protected: yes, an edit of an `Accepted` ADR.
- **Done 2026-12-04:** approved by the owner 2026-12-04 and applied.

## `docs/architecture.md` section 9

**A1 · `docs/architecture.md:1011`** (row "Identity and signed events")
- What: the open list still names "the algorithm (Ed25519 or ECDSA P-256 through Web Crypto: browser support and replay cost on the phone, spike 3)". The bold decision of 2026-12-03 in the same row checks signatures on arrival, not at replay, so the replay cost no longer separates the algorithms; what still does is browser support (Safari), the cost of the check on arrival and the size of the public key (spike 3 report section 4).
- Why: the open item asks a question the row answers a few sentences later. The identity ADR will be drafted from this list.
- Fix: "the algorithm (Ed25519 or ECDSA P-256 through Web Crypto: browser support with Safari, cost of the check on arrival and key size; spike 3 report section 4)".
- Effort: S. Protected: yes.
- **Done 2026-12-04** (`f6307fc`).

**A2 · `docs/architecture.md:993, 995`**
- What: two rows this item rewrote keep aging wording: "That trigger now reads: a replay from blocks misses 10 s …" ("Local storage engine") and "keep the current rule for now" (bold decision in "Snapshots across app updates").
- Why: AGENTS.md section 4b: no "now" or "for now" in `docs/architecture.md`; name the date or the ADR.
- Fix: "Since 2026-11-25 that trigger reads: …". The second is the owner's quoted decision; its row's last column already names when it is decided again, so "keep the current rule until the decision before v1" says the same without aging. Owner's wording, so the owner confirms.
- Effort: S. Protected: yes.
- Known (2026-11-30-spike-3-docs, R13 and A4). The check is queued: `OpenWordingRules` for the prose of `docs/architecture.md` and the spike reports (next-work item 8).
- **Done 2026-12-04:** the trigger in `f6307fc`; the owner's wording "until the decision before v1" approved by the owner 2026-12-04 and applied.

**A3 · `docs/architecture.md:1003`** (row "Limits of late events and large trees")
- What: the item took spike 2's numbers out of the row, as the rule asks, and kept "(desktop, release build, 100,000 events: such a batch reaching back to the start about 0.5 s, a full replay about 0.36 s …)" and "at least roughly 1 s on the phone and the tablet". These come from the PF6 complexity checks of the Domain core (`tests/secure/ThoughtTree.Domain.Budgets`), not from a report, and the row names no date or run beyond 2026-11-28.
- Why: AGENTS.md section 4b says "Write a measurement once, in its report; everywhere else, the rows of section 9 included, name the report section". For a measurement without a report the rule gives no answer, so the row looks like a miss of the rule it was just brought in line with.
- Fix: as card C.
- Effort: S to M, after card C. Protected: yes.
- **Done 2026-12-04** (`f6307fc`).

## `docs/plan/next-work.md`

**Q1 · `docs/plan/next-work.md:14-15`** (item 2)
- What: "Then the open decision "Identity and signed events" (`docs/architecture.md` section 9) and one `Proposed` ADR, with the glossary entries of G1 …" has no verb. Line 14 runs past the wrap width of the file.
- Why: the reader has to guess what is done with the open decision: settled, drafted or re-read.
- Fix: "Then settle the open decision "Identity and signed events" (`docs/architecture.md` section 9) in one `Proposed` ADR, with the glossary entries of G1 …", wrapped like the other items.
- Effort: S. Protected: yes.
- **Done 2026-12-04** (`35b679a`, item 3 as the queue stands then).

**Q2 · `docs/plan/next-work.md:39-48`** (item 8)
- What: the item lists two entries that are no work: "summaries that keep a renamed term (S4) are covered by the summary rule …" and "S5 … is covered by the helper rule …". It also names R5 twice, from two reviews, with two checks: "a spike harness that writes the figures of a report's section 1 (R4, R5 …)" from the 2026-11-30 review and "`ReportNumberRules` for numbers in report prose that no table of the report holds (R5)" from the 2026-12-03 review. Whether both checks are still wanted, or the second replaces the first, is not said.
- Why: AGENTS.md section 4: the queue only orders work and points to where it is decided. A covered entry is a decision record; it belongs in its review file. Two ids "R5" next to each other read as one finding.
- Fix: drop the two "covered" sentences (the review files already say so). Write the two checks as one entry: "`ReportNumberRules` for hand-written report prose (R5 of the 2026-12-03 review); a harness that writes section 1's figures (R4 and R5 of the 2026-11-30 review), if still wanted after `ReportNumberRules`".
- Effort: S. Protected: yes.
- **Done 2026-12-04** (`35b679a`, item 9 as the queue stands then).

## `docs/reviews/2026-12-03-spike-3-review-fixes.md`

**V1 · `docs/reviews/2026-12-03-spike-3-review-fixes.md:3`**
- What: the TL;DR first says "decided by the owner on 2026-12-03: A (a), B (c), C (a)", then "Outcome, 2026-12-03: card A was changed by the owner to a middle way, replacing (a) (card A)". It now has eleven sentences, the last three of them the outcome history.
- Why: AGENTS.md section 4b: lead with the point. The reader takes "A (a)" as the decision and learns two sentences later that it no longer holds.
- Fix: "3 needed an owner decision (cards at the end, decided by the owner on 2026-12-03: A as a middle way replacing (a), B (c), C (a)). Every finding is done." The history stays in card A.
- Effort: S. Protected: yes.
- **Done 2026-12-04** (`84b4e04`).

## Overlap with earlier reviews

- G1: known (2026-11-26-clean-code, S6, "snapshot" for something the glossary does not mean). Second time, now in prose rules. A check cannot tell a glossary term used in its own sense from one used in another. Proposed AGENTS.md rule, in section 4b: "If you are about to coin a word for a convention, a check or a mark: search the glossary (`docs/architecture.md` section 12) first; if it defines the word, pick another."
- Card A: known (2026-12-03-spike-3-review-fixes, G1: a rule added to AGENTS.md without its scope against ADR why lines; "watch whether it comes back"). It came back as a rule about ADR text that the ADR format does not carry. No check can tell where a rule belongs. Proposed AGENTS.md rule, in section 2, if the owner takes card A (b) or (c): "A rule about how an ADR is written goes into `docs/adr/README.md`; AGENTS.md names it there."
- G3: known in kind (2026-12-03-spike-3-review-fixes, A3; 2026-11-30-spike-3-docs, A1). The AGENTS.md rule from the 2026-12-03 review is in place; G3 sharpens it. No check can tell a decision from a note.
- A2: known (2026-11-30-spike-3-docs, R13, A4). `OpenWordingRules` for the prose of `docs/architecture.md` is queued (next-work item 8); no new check.
- Q2: known in kind (2026-12-03-spike-3-review-fixes, Q1, A2: the queue repeats text of another file). `RepeatedProseRules` is queued and would not catch a "covered" entry. No new check.
- New kind, E1 and E3: a marked number that is not in the section its mark names. Now that why lines carry marks in one form, a check can follow them: `MarkedNumberRules` in the architecture rules reads each `docs/adr/*.md` why line, finds each mark "(spike N, date, report section X)" and fails when a number of the clause before it does not occur in that section of `docs/spikes/spike-N-report.md`. Watch whether it comes back before building it; with `ReportNumberRules` it would share the unit list under `eng/`.
- New kinds, A1, A3, Q1, V1, E2, G2, card B: single wording issues or open questions. No check.

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: where the rule for numbers in ADR why lines lives (G1, G2)**
- (a) In AGENTS.md section 4b only, as on 2026-12-03. Consequence: no edit of `docs/adr/README.md`. Risk: `docs/adr/README.md` says only "`why` gives the reason in one line"; an agent or a person who drafts an ADR from the format, as AGENTS.md section 2 tells them to, does not see that numbers need a mark. The header lines "Why line corrected / marked by the owner <date>: …" stay a form of three ADRs that the format does not describe.
- (b) In `docs/adr/README.md`: the why-line rule (a number needs a mark with spike, date and report section) and the header line for a later edit of a why line ("Why line changed by the owner <date>: what (source)"). AGENTS.md names the README for both. Consequence: one place for the ADR format, and the header form is reusable. Cost: an edit of `docs/adr/README.md` (protected). Risk: it reopens in part card C (c) of the 2026-12-03 review, which the owner did not take for ADR-087's header.
- (c) In `docs/adr/README.md` for the why-line rule only; the header lines stay per ADR, as card C (a) decided. Consequence: the format shows the rule every ADR author needs. Cost: an edit of `docs/adr/README.md`. Risk: later why-line edits find no form and each picks its own wording.
- **Decided by the owner, 2026-12-03: (b)**. `docs/adr/README.md` gets the why-line rule (a number needs a mark with spike, date and report section) and the header line form "Why line corrected/marked by the owner <date>: …"; AGENTS.md names the README for both.

**Card B: what the date in a mark means**
- The three marks use three meanings: spike 1 "2026-11-25" is the last device run (the desktop kills of section 2.3 ran on 2026-11-19); spike 2 "2026-11-29" is the report's status date; spike 3 "2026-12-03" is the day section 3 got the QR capacities (`1f9c25d`), while the report's status line says "Status, 2026-12-02" and was not changed.
- (a) The date of the report's status line. Consequence: one date per report, easy to check. Cost: ADR-087's spike 3 mark becomes 2026-12-02, or the spike 3 status line moves to 2026-12-03 (summary rule of AGENTS.md section 4b). Risk: a status date says when the report was last summed up, not when the number was measured.
- (b) The date the number was measured or computed. Consequence: the mark shows how old the evidence is. Cost: ADR-088's mark becomes a range (desktop 2026-11-19, phone 2026-11-24 to 25), and every mark needs the run dates from the report. Risk: harder to check, and a number computed from older runs has no single date.
- (c) The date the mark was set. Consequence: no lookup. Risk: every mark of 2026-12-03 says 2026-12-03, and the date tells nothing about the evidence.
- **Decided by the owner, 2026-12-04: (a)**. The date in a mark is the date of the report's status line.

**Card C: a measurement without a report (A3)**
- (a) It stays in the one place that records it, with its date and its source (test project or command). AGENTS.md section 4b says so after "Write a measurement once, in its report". Consequence: the row "Limits of late events and large trees" keeps its numbers, gains "(PF6 checks, `tests/secure/ThoughtTree.Domain.Budgets`, 2026-11-28)". Risk: if the number is quoted again elsewhere, there is no report section to point to.
- (b) A short measurement note under `docs/` (for example a section in a budgets report), and the row names its section and conclusion. Consequence: one rule for every measurement. Cost: a new file or section, M. Risk: a report for three numbers, which ages as the Domain changes.
- (c) The row drops the numbers and keeps the conclusion ("a batch reaching back to the start costs more than a full replay; on the phone at least about twice the desktop"). Consequence: no source to keep in step. Risk: the size of the problem, which the owner's assessment of 2026-11-29 rests on, is no longer visible in the row.
- **Decided by the owner, 2026-12-04: (a)**. A measurement without a report stays in the one place that records it, with its date and its source; AGENTS.md section 4b says so.
