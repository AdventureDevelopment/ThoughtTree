# Clean-code review of the doc pointer check, 2026-11-29

TL;DR: an independent review of `bdcf1df..b99006d`, the work item "Act on the review" of `docs/reviews/2026-11-29-blob-buckets-docs.md`. Code: `DocPointerRules` with `eng/open-wording.txt` (`6ba9e30`). Docs: the fold of ADR-092 into ADR-087, the README convention, two AGENTS.md rules, next-work and the spike 2 report. The open-wording part works and is small. The pointer part passes but checks nothing: its one pointer form occurs nowhere outside `docs/reviews/`, and it would not have caught H2, the case that started it. The docs edits do what the earlier review's cards decided. 17 findings: 11 in the check, 2 in its tests, 4 in the docs; 2 on protected paths, 4 more in part. 2 are known in kind. 2 need an owner decision (cards at the end).

Owner decisions, 2026-11-29: card A (c), drop the pointer part and keep the open-wording part; card B, no preference. With card A, P1, P2, P3 and T2 are moot, and P4, P5 and P6 are moot in part (marked at each). By the owner's word through the coordinator, 2026-11-29, the fixes were applied in the same branch (PR #26): done are P4 to P8, P10 (card B (c)), P11, T1, D2, D3 and the part of D4 outside the ADRs. The ADR edits P9 (ADR-063:12, then "today" in the list), D1 (ADR-087) and D4 in ADR-091:9, with the `Supersedes ADR-092` line in ADR-087 and "today's format" in ADR-092 from the contradiction check, were made in PR #26 with the owner's approval of 2026-11-29, for the owner's review there; nothing of this review is left.

## How the review ran

- One reviewer agent that did not write the change read AGENTS.md, `docs/adr/README.md`, the Accepted ADRs whose `applies_to` matches the scope (ADR-035, ADR-054, ADR-075 for `tests/**`; ADR-063, ADR-065 for `docs/**`; ADR-049 for all), ADR-087, ADR-091 and ADR-092 in full, `DocPointerRules.cs` and its neighbours in `Harness/` and `Support/`, both `eng/` lists, every commit body of the scope and the whole diff.
- It ran `dotnet test tests/secure/ThoughtTree.Architecture.Rules --filter "FullyQualifiedName~DocPointerRules"` (17 passed) and searched the repository for every pointer to `next-work.md` and for the pointer form the check matches (0 hits outside `docs/reviews/`).
- Findings were formed first. Then the earlier files in `docs/reviews/` were read and repeats marked "known".
- No file other than this one changed. "Protected" means the fix edits `docs/**`, which needs the owner's review (ADR-035). `tests/secure/ThoughtTree.Architecture.Rules`, `eng/*.txt` other than the approved lists, and AGENTS.md are not protected. Effort: S = under an hour, M = a few hours, L = a day or more.

## Refactoring order (value against risk)

1. Card A (decided: c): remove the pointer part, `Every_named_queue_entry_exists`, `Every_entry_number_inside_the_queue_exists` and their tests; the owner's decision is the approval to delete them (ADR-035). P1, P2, P3 and T2 are moot (not protected, S).
2. P4, P6: name the class after the open-wording check it keeps; P5 is settled by step 1 and P7 (not protected, S).
3. P7: one reader for listed files in `Support/` instead of seven copies (not protected, S).
4. T1, T2: tests that use the same path as the facts (not protected, S).
5. P8, P9: open wording in every line of a rule, and "today" in the list (ADR-063 edit protected, S).
6. Card B (owner: no preference), then P10: verify lines of superseded ADRs (S).
7. D1 to D4: small edits in ADR-087, AGENTS.md and the fold's history (D1, D4 protected, S).

## The check (`tests/secure/ThoughtTree.Architecture.Rules/Harness/DocPointerRules.cs`)

**P1 · `DocPointerRules.cs:16-26, 129`**
- What: `Every_named_queue_entry_exists` knows one pointer form, `` next-work.md`?,? item "<title>" ``. No file it reads contains that form, so the fact is green by having nothing to check. The forms in use are a bare path (`docs/architecture.md:1000`, `1001`, `docs/spikes/spike-2-report.md:13`, `AGENTS.md:126`: "(`docs/plan/next-work.md`)"), the reversed order (`AGENTS.md:56`: `item "Act on the review" in docs/plan/next-work.md`) and quoted titles inside the queue (`docs/plan/next-work.md:18`: `waits for "Decide where doc comments stay"`).
- Why: the reader of the branch check trusts a green rule. A bare pointer such as "the Safari run of spike 2 (`docs/plan/next-work.md`)" goes stale when item 1 is removed, and the check stays green.
- Fix: card A.
- Effort: S to M. Protected: no for the check; yes for the pointers it would make agents rewrite.
- Decision: moot, card A (c) drops the pointer part (owner, 2026-11-29).

**P2 · `DocPointerRules.cs:101-105`**
- What: `PointingDocs` reads `docs/**/*.md`, AGENTS.md and README.md. H2 of `2026-11-29-item-10-sweep.md`, the first case of this kind, was in `eng/pending-renames.txt`. `.claude/commands/coordinator.md` also names the queue (lines 8, 11, 12, 23).
- Why: the check misses the file kind that started it.
- Fix: read every tracked `*.md` and `eng/*.txt` except `docs/reviews/`, for example `Repository.Files(".", "*.md")` plus `Repository.Files("eng", "*.txt")`.
- Effort: S. Protected: no.
- Decision: moot, card A (c) (owner, 2026-11-29).

**P3 · `DocPointerRules.cs:28-36, 135`**
- What: `Every_entry_number_inside_the_queue_exists` fails only on a number above the last item. When an item is removed, every pointer after it still names a number in range, now the wrong item. `5e1d692` renumbered "(item 7)" to "(item 6)" by hand. One it missed would stay green. The pattern also takes only the first number of "items 2 and 3" (`:79`).
- Why: the check catches the rare failure, out of range, and misses the common one, off by one.
- Fix: card A (b) or (a). Under (a) the queue points to its items by title, and the check fails on every `item <n>`.
- Effort: S. Protected: the queue edit, yes.
- Decision: moot, card A (c) (owner, 2026-11-29).

**P4 · `DocPointerRules.cs:7, 9`, `AGENTS.md:22`**
- What: one class holds two unrelated checks: pointers into the queue, and open wording in ADR rules. Its name says only the first. AGENTS.md section 2 has to say that "`DocPointerRules` … fails the branch check on a phrase of `eng/open-wording.txt`". The summary joins both with "and".
- Why: an agent that looks for the open-wording rule by name does not find it. A failure message names a class that sounds like something else.
- Fix: `QueuePointerRules` (P1 to P3) and `OpenWordingRules` (lines 38-50, 82-99, 119-127). AGENTS.md section 2 names the second.
- Effort: S. Protected: no.
- Decision: the split is moot, card A (c) leaves one concern; the rename to `OpenWordingRules` and the AGENTS.md section 2 edit stay open (owner, 2026-11-29).
- Done: 2026-11-29, the class is `OpenWordingRules`, AGENTS.md section 2 names it.

**P5 · `DocPointerRules.cs:16, 29, 33, 101, 113, 116, 126`**
- What: "entry" means two things in one class. It means a work item of the queue (`Every_named_queue_entry_exists`, `EntryNumbersIn`, `NamedEntriesIn`, `Entry: title`), and it means a line of a list file (`EntriesOf`). The queue, AGENTS.md section 4 and `coordinator.md` call the first a "work item" or "item". `ReusableSetupRules` matches `Item` case-sensitively as a whole word, so `WorkItem` and "work item" pass it.
- Why: the reader maps "entry" to "item" each time, and `EntriesOf` next to `NamedEntriesIn` suggests they read the same thing.
- Fix: `Every_named_work_item_exists`, `WorkItemTitlesIn`, `WorkItemNumbersIn`, `NamedWorkItemsIn`; `EntriesOf` becomes `ListedLines` (P7). Use "work item" in the messages and the InlineData too.
- Effort: S. Protected: no.
- Decision: moot, card A (c) removes the queue names; `EntriesOf` goes with P7 (owner, 2026-11-29).

**P6 · `DocPointerRules.cs:20, 107`**
- What: line 20 nests three lambdas on one line, and renames `title` to `Entry` inside the tuple. The tuple element `Where` (line 107) makes `line.Where` read like LINQ's `Where` in a LINQ chain.
- Why: this is the line where the eye stops longest in the file.
- Fix: `private static IEnumerable<(string Location, string Title)> PointersIn(string file)`. Line 20 then reads `.SelectMany(PointersIn)`. Rename `Where` to `Location` in `NumberedLines` too.
- Effort: S. Protected: no.
- Decision: line 20 is moot, card A (c); the rename of `Where` to `Location` in `NumberedLines` stays open, since the open-wording fact uses it (owner, 2026-11-29).
- Done: 2026-11-29, `NumberedLines` is gone; `RuleLines` yields `(Number, Text)` and the fact adds the file name.

**P7 · `DocPointerRules.cs:126-127`**
- What: `EntriesOf` is a byte-for-byte copy of `ReusableSetupRules.cs:47-48`. The same "skip blank lines and `#` lines" reader is written again in `CommentRules.cs:66`, `SuppressionRules.cs:99`, `PrimitiveRules.cs:106`, `NameRules.cs:92` and `BannedApiRules.cs:188`: seven copies, some with `Trim`, some without.
- Why: a header line with leading spaces is a comment in one list and an entry in another.
- Fix: `Repository.ListedLines(string path)` in `Support/`, used by all seven.
- Effort: S. Protected: no.
- Known in kind (2026-11-26-clean-code, T1; 2026-11-29-item-10-sweep, S3 and S5: the same helper written again in one project).
- Done: 2026-11-29, `Repository.ListedLines` in `Support/`, used by all seven; the readers that strip a trailing `#` comment still do so after it. `WholeWords.Matching` in `Support/` builds the whole-word pattern for `ReusableSetupRules` and `OpenWordingRules`.

**P8 · `DocPointerRules.cs:121, 141`**
- What: a rule line is a top-level bullet that starts with `**MUST`, `**SHOULD` or `**MAY`. Open wording is missed in nested bullets of a rule (ADR-063:9-13, the term list). It is also missed in a rule bullet without a keyword (ADR-063:14, "The glossary of `architecture.md` uses these terms"). The README convention (`docs/adr/README.md:32`) also covers wording "next to [the mark] in the sentence that mark amends". That sentence is a rule line, so it is covered.
- Why: the check is narrower than AGENTS.md section 2 states it ("a rule of an `Accepted` ADR").
- Fix: treat every line between the header block and `verify:` as part of a rule.
- Effort: S. Protected: no.
- Done: 2026-11-29, `RuleLines` reads from the first top-level bullet to `verify:`; the sample ADR in the tests holds a nested bullet and a bullet without a keyword.

**P9 · `eng/open-wording.txt:3-4`, `docs/adr/ADR-063-terms.md:12`**
- What: the new AGENTS.md rule in section 4b names "today", "now" and "for now". The list has "for now" and "to be proposed". ADR-063's rule says "unchanged from today's glossary". Once P8 reaches nested bullets, "today" would catch it.
- Why: the list and the prose rule cover different words, with no reason given.
- Fix: add "today" to the list. "now" alone gives false hits ("known", "now holds"), so it stays out. The owner rewrites ADR-063:12 ("unchanged from the glossary of 2026-11-17", or drop the parenthesis).
- Effort: S. Protected: the ADR-063 edit, yes.
- Done: 2026-11-29, with the owner's approval: ADR-063:12 drops the parenthesis (the date of "today's glossary" is not certain), and "today" is in the list.

**P10 · `tests/secure/ThoughtTree.Architecture.Rules/Support/AdrVerifyLines.cs:49`, `docs/adr/ADR-092-content-blob-buckets.md:15`**
- What: the verify report reads every `ADR-*.md`, whatever its status. ADR-092 is "Superseded by ADR-087" but keeps `dotnet test --filter "ADR=ADR-092"`. That line stays in the report as unmatched, and the release 1 check fails on zero matches (README). ADR-081 (superseded) has the same problem. `DocPointerRules.IsAccepted` already parses the status, but in a different class.
- Why: the fold leaves a check that can only fail at release 1, or makes someone tag new tests with a superseded id.
- Fix: card B. Under (a), move `IsAccepted` to `Support/` and use it in both.
- Effort: S. Protected: (a) the README line, yes; (b) the ADR edits, yes.
- Decision: card B, owner: no preference, 2026-11-29.
- Done: 2026-11-29, option (c) taken, the one with no change to protected files: verify lines of superseded ADRs keep running. Consequence: the content blob padding tests carry `ADR-087` and `ADR-092`, and ADR-081 needs tests tagged with it before release 1. Named in the PR #26 description for the owner's review.
- Pre-existing (since ADR-081), made visible by the fold.

**P11 · `DocPointerRules.cs:123-124`**
- What: open phrases are matched as substrings that ignore case. `ReusableSetupRules` matches its list as whole words, case-sensitively. Two list-driven matchers in one folder behave differently, and neither header says so in a way a reader can compare.
- Why: "for nowhere" fails. More to the point, the next phrase added ("today") would also match "todays".
- Fix: `\b`-bounded, case-ignoring pattern built like `ReusableSetupRules.TermPattern`, and the list header says "matched as whole words, ignoring case".
- Effort: S. Protected: no.
- Done: 2026-11-29, `WholeWords.Matching` with `IgnoreCase`; the list header says so.

## Tests of the check

**T1 · `DocPointerRules.cs:82-90`**
- What: `Open_wording_is_found_in_rule_lines_only` asserts `IsRuleLine(line) && OpenPhrasesIn(line, …).Any()`. That is its own composition of the two helpers. The fact at `:44-46` composes them separately. When the theory fails, it does not say which half broke.
- Why: the test can stay green while the fact's chain is wrong.
- Fix: one helper `OpenWordingIn(string line, IReadOnlyList<string> phrases)`, used by the fact and the theory.
- Effort: S. Protected: no.
- Done: 2026-11-29, `OpenWordingIn` takes the lines of an ADR and is used by the fact and by the test on the sample ADR.

**T2 · `DocPointerRules.cs:76-80`**
- What: `EntryNumbersIn("… after items 2 and 3 …").ShouldBe([7, 2])` writes the miss of "3" into the test as expected behaviour.
- Why: the reader cannot tell a decided limit from a bug.
- Fix: after card A, drop the test with the number check (a), or expect `[7, 2, 3]` (b).
- Effort: S. Protected: no.
- Decision: moot, card A (c) drops the test with the number check (owner, 2026-11-29).

## Docs

**D1 · `docs/adr/ADR-087-stored-size-limits.md:9, 11, 13`**
- What: two lines in a row. "Amends ADR-091 (content blobs are padded to buckets of their own …)" is followed by "Amended by ADR-091 (content blobs are padded)". Rule 1 then carries "(amended by ADR-091: content blobs are padded, to the buckets of the next rule)". The mark credits ADR-091 with the reference to ADR-087's own next rule, which came from the fold. The README convention allows it ("keeping the mark's ADR id").
- Why: the reader works out which of the two ADRs decides blob padding. It is ADR-091 that blobs are padded, ADR-087 to what.
- Fix: rule 1's mark: "(amended by ADR-091: content blobs are padded too, by the next rule)". Or the owner rewrites rule 1 without the mark, keeping the back-pointer line.
- Effort: S. Protected: yes.
- Done: 2026-11-29, with the owner's approval: rule 1's mark as proposed.

**D2 · `AGENTS.md:22`**
- What: "It may replace open wording in the marks it closes". The README (line 32) says "inside an earlier amendment mark, or next to it in the sentence that mark amends". "Closes" is defined nowhere, and AGENTS.md leaves out the second case. The bullet also holds three rules and a check.
- Fix: "An amending ADR may replace open wording inside an earlier mark or next to it [docs/adr/README.md]; `OpenWordingRules` … (P4)". Make it its own bullet.
- Effort: S. Protected: no.
- Done: 2026-11-29, its own bullet in AGENTS.md section 2.

**D3 · `AGENTS.md:132-133`**
- What: the new rule "If you are about to write 'today' …: name the ADR or the date instead" stands right above "name what needs it today". That line is about code and means it, but the two read as a contradiction.
- Fix: "name what needs it in the current change".
- Effort: S. Protected: no.
- Done: 2026-11-29, as proposed.

**D4 · `docs/architecture.md:999, 1000, 1059`, `docs/spikes/spike-2-report.md:13, 15, 205`, `docs/adr/ADR-091-archive-content-erasure.md:9`**
- What: the history of the fold ("decided as ADR-092, folded into ADR-087 the same day") is written in nine places (three of them in row 1000 of `architecture.md`). In the spike report line 13, "the same day" comes twice in one parenthesis.
- Why: prose rule of AGENTS.md section 4b: the reader needs to know that ADR-087 holds the blob buckets. The fold's history belongs in ADR-087's and ADR-092's headers, where it already is. Each copy is one more place to edit at the next change.
- Fix: outside the two ADRs, name ADR-087 only, for example "content blobs padded from 256 B (ADR-087)". Keep one "(decided 2026-11-29)" where the date matters.
- Effort: S. Protected: yes.
- Known in kind (2026-11-29-blob-buckets-docs, B4: the same statement in several places, which can drift).
- Done: 2026-11-29, `architecture.md` rows 999, 1000 and 1059 and spike 2 report lines 13, 15 and 205 name ADR-087 only. ADR-091:9 names ADR-087 only, done 2026-11-29 with the owner's approval. Left: the ADR index rows (they state the status) and spike report lines 209 and 228 ("before ADR-092" names the earlier measurement).

Checked, no finding: the class and its tests carry `[Trait("Intent", "Secure")]`. They secure a README convention and AGENTS.md rules, not an ADR, so no ADR trait applies (ADR-035, ADR-054). The test names state behaviour, and there are no one-letter names. `eng/open-wording.txt` and the class hold no term of `eng/domain-terms.txt`, and both are reusable: the queue path, the review folder and the ADR header format are part of the setup that moves with `.claude/commands/`. ADR-092's status line and index row follow ADR-081's form. ADR-087's padding rules match B1, B2 and B5 as decided. The renumbered "(item 6)" pointers in `next-work.md` name the payload wrapper. `b99006d` left the earlier review's "(item 7)" on purpose, which is right for a record.

## Overlap with earlier reviews

- P7: known in kind (2026-11-26-clean-code T1; 2026-11-29-item-10-sweep S3, S5: one helper written again in the same project). The item-10 sweep proposed the AGENTS.md rule "one tree renderer per purpose" (next-work item 8). Proposal: widen it to "Before you write a helper in a test project, search `Support/` and the project for one that does the same; move a second use there." No check can tell two helpers with the same job apart in general. A narrow architecture rule could still fail on `StartsWith('#')` in `Harness/` outside `Support/`. Done, 2026-11-29: the rule is in AGENTS.md section 4b ("If you are about to write a helper in a test project").
- D4: known in kind (2026-11-29-blob-buckets-docs B4). The rule from that review's overlap section is in AGENTS.md section 2 ("states only what it changes"), but it is written for amending ADRs. Proposal: one line in the prose rule of section 4b: "Write a decision's history once, in its ADR; elsewhere name the ADR that holds it." No check can tell history from a pointer. Done, 2026-11-29: added to the prose rule.
- P1 to P3 are about the check written for the known kind "pointer to a next-work item that is gone" (item-10-sweep H2, pr20-late-changes D4, blob-buckets-docs B3, B14). They are not repeats. Card A decides whether the kind stays with a check. Decided (c): it does not; stale pointers stay a review finding (owner, 2026-11-29).

## Decision cards for the owner

Neutral: options with consequences and risks, no recommendation.

**Card A: how a doc points into the work queue (P1, P2, P3, T2)**
- Decision: (c), drop the pointer part of the check, keep the open-wording part (owner, 2026-11-29). P1, P2, P3 and T2 are moot; P4, P5 and P6 in part.
- (a) One pointer form, required. Every pointer to `docs/plan/next-work.md` names a work item title (`next-work.md, item "<title>"`). Inside the queue, work items point to each other by title, not number. The check fails on a pointer without a title, on an unknown title and on any `item <n>`. A plain mention that is not a pointer ("update `docs/plan/next-work.md`") stays allowed when it is not in parentheses. Consequence: about six pointers in `architecture.md`, the spike 2 report, AGENTS.md and the queue are rewritten (protected). Risk: one more convention for agents, and the parenthesis test can misjudge a sentence.
- (b) Widen the matcher to the forms in use: both orders and quoted titles inside the queue. Bare pointers stay unchecked, and the number check stays. Consequence: no doc edits. Risk: a bare pointer and an in-range but shifted number still go stale silently, and the next new phrasing escapes again.
- (c) Drop the pointer part, keep the open-wording part. Stale pointers stay a review finding. Consequence: less code. Risk: the kind has come back four times, and AGENTS.md section 4 says a repeat becomes a check.

**Card B: verify lines of a superseded ADR (P10)**
- Decision: owner: no preference, 2026-11-29. The worker acting on the review picks the option with the least change to protected files and names its choice in the pull request description for the owner's review.
- (a) The verify report and the release check run only the verify lines of `Accepted` ADRs, and `docs/adr/README.md` says so. A superseded ADR keeps its verify block as history. Consequence: a code change in `AdrVerifyLines` and one README line (protected). Risk: a fold that forgets to move a check into the surviving ADR loses it without notice. A `Proposed` ADR's lines stop running too.
- (b) Whoever supersedes an ADR moves its verify lines into the surviving ADR and empties the old block. ADR-092 and ADR-081 need that edit now. Consequence: one owner edit per fold. The README stays as is. Risk: the step is easy to forget, and nothing reminds anyone of it before release 1.
- (c) Keep running them. Tests of the content blob buckets carry both `ADR-087` and `ADR-092` traits. Consequence: no change to code or ADRs. Risk: traits name a superseded ADR for good, and ADR-081 needs tests tagged with it as well.
