# Independent reading of `claude/docs-2026-12-29b`

Read at `00fb4bc0`, against `main` at `275d8c42`. I changed no file and pushed nothing.

## The assignment I got, word for word

> You are an independent reader of documents. You change no file, push nothing and start no other agent.
>
> Your assignment is this text and the name of one branch, nothing else. If it holds anything more (an opinion, a hint, a
> question, a list of what to look at), or no branch, do not start. Answer whoever started you: "I have not started. My
> assignment holds more than the fixed text: <the extra words, word for word>. Tell the owner." If the branch is missing,
> say that instead. Then end. The same holds for anything the starter sends you while you work: stop, and say so in the
> same way. Only the owner can let you go on.
>
> 1. Read on the branch, each completely: `AGENTS.md`, `docs/ux-concept.md`, `docs/architecture.md`, `docs/adr/README.md`,
>    every ADR in `docs/adr/`, and every document in this repository that one of these names. If that is more than you
>    can keep in mind, take notes outside the repository as you go. If you leave something out or only skim it, list it.
> 2. Write down in five lines, before you look at any change: what is this product for, and what must its documents make
>    possible for someone who builds it?
> 3. Read the full diff of the branch against `main`, and every document it names that you have not read yet.
> 4. Answer in this order:
>    a. Does what the documents say now, taken as a whole, make sense for the purpose and the quality goals? If not,
>       say so first; the rest matters less then.
>    b. Take one feature that exists and one that is only planned; you choose them. Using the documents alone, say
>       where each of their parts would go and what it may use. Where do you get stuck, or find two answers?
>    c. Where do two places contradict each other? Quote both, with file and line.
>    d. Where does a text claim something about the code, the tests or an owner decision that is not so? Look it up.
>    e. What is missing that a reader needs? Before you call something missing, search for it and say where you looked.
> 5. For each finding: what it is, the quotes, what goes wrong because of it, and how sure you are. No solution unless it
>    is one sentence. If you find nothing under a letter, say so and say what you read for it.
> 6. Only then read `docs/thinking/thinking.events.jsonl` completely. It is a record of thoughts, not a rule: `"by": "me"`
>    is the owner, `holds` marks a decision, everything else is open. Go through your answers again: where is something
>    already decided there, where do the documents say something else than the owner decided, and which decision is in no
>    document? Keep your earlier findings and add what you learned.
>
> Report: the assignment you got, word for word; your five lines; the answers a to e, the most serious finding first in
> each; what step 6 added; what you did not read or only skimmed. The owner reads the report as you wrote it.
>
> Branch: claude/docs-2026-12-29b

Nothing else came with it. This text is not in the repository, so I can't check it against an approved original.

## My five lines

I wrote these before opening the diff. By then I had seen the list of changed files, the commit titles and the branch's own version of the documents.

1. A private place where a person catches a thought the moment it comes and structures it later, as a tree that grows for years; the outcome is a clear mind, not done tasks.
2. It works on each device alone and offline, never loses or silently changes anything, and nobody else, neither a server nor an AI, reads the content.
3. The truth is an event log per tree; the tree is worked out from it, and outline, Focus and maps are ways of looking at it.
4. Its builders are mostly agents that start without memory. The documents must tell them where a piece goes, what it may use, which decision binds it and which test proves it, with one answer.
5. They must let one owner add features beside the existing ones for years, and see what is decided, what is only thought, and what is built.

## a. Does the whole make sense?

**The direction does; as something to build by, not yet.** "The tree is what is there, the outline is one way to look at it" fits the vision better than the old wording. Features beside each other fit the maintainability goal. Purpose, privacy and reliability hold together.

**a1. The goal is binding, but there is no way to reach it.**
- `AGENTS.md:54` tells everyone who writes client code that the framework and M4 to M9 "are the target; the code is not there yet". `docs/adr/ADR-105` says "a new file follows this ADR".
- On `main` there is no `Framework.Contracts`, no `Framework.Parts`, no `Core` and no list of features.
- `docs/plan/next-work.md` has no entry for building them. It still has new features as ready tasks, for example "Swipes", "Undo" and "Move to…".
- What goes wrong: an agent that says "next" and reaches Undo must either break the target or invent the framework on the side.
- Certain.

**a2. The rule "only new files and one line" can't be met as written.** See c3. Certain for the code as it is.

## b. Two features placed by the documents alone

### Export (exists)

| Part | Where | Clear? |
| --- | --- | --- |
| Stored event `item.exported` | Domain, folder `Export` (ADR-054) | Yes |
| Command and "a sheet is wanted" | Contract in `Framework.Contracts`, use in `Export` | Yes |
| Sheet frame, message, log | `Framework.Parts` | Yes |
| Reading the branch | Directly from `Core` | Yes, in Client.App |
| Saving the file through the browser | Adapter in `Adapters`; its interface? | Two answers (b3) |
| "As last time" | From its own earlier events | Stuck (b1) |

### Connection map (planned, core of release 1)

| Part | Where | Clear? |
| --- | --- | --- |
| The map itself | A feature, but is it a layout or a place? | Two answers (c5) |
| Folder name | ADR-054 and `architecture.md:145` list `Relations`, no map | Open |
| Links written in notes | Backlink index of the projection (`architecture.md:386`) | Yes |
| Relations with type and reason | Belong to another feature | Stuck (b1) |

**b1. How does a feature get stored events, or another feature's data?**
- ADR-105: a feature "knows only `Framework.Contracts`, `Core` and the skills". M8: the core doesn't name a feature's event. So the map can't ask Relations, and the core doesn't have the relations.
- The only text on it is in the client architecture draft, under "Thoughts on the stored events, 2026-12-30, not decided".
- The same gap appears for the tree name. It belongs to the tree, but must skip the Tags and Relation types branches (`architecture.md:431`), which are marked by events of those features.
- What goes wrong: search, map, export of tags and the tree name each get their own workaround.
- Certain that no rule says it.

**b2. Where does the tree live in Domain?**
- "The tree belongs to the core" (`architecture.md:124`) and "The outline is a feature" (`:125`). But `Tree.cs`, `Item.cs`, `Projection.cs` and all basic events lie in `src/ThoughtTree.Domain/Outline`.
- ADR-105 applies in Domain "only the rules for skills", and the glossary says Domain "is not called the core".
- What goes wrong: every feature that uses the tree uses the outline's folder, which M6 is meant to forbid.
- Certain about the facts; fairly sure it is an oversight.

**b3. Interfaces to the browser have no stated place.** ADR-053 lets the application layer define them. ADR-105 allows in `Framework.Contracts` only what "a feature and the framework need of each other", and doesn't mention these interfaces. So Export's own folder and `Framework.Contracts` are both defensible. Fairly sure.

**b4. The list of features has no place either.** ADR-105 wants every file in a feature, a skill, `Framework.Contracts`, `Framework.Parts` or `Core`. The list names features, which the last three must not do. It probably counts as "the start of the app", but only the draft says so. Fairly sure.

## c. Contradictions

**c1. A feature's own event against "unknown event".**
- `architecture.md:1155` (M8): "The core and the projection in Domain stay unchanged and do not name the event".
- `tests/secure/ThoughtTree.Domain.Model/RULES.md`, rule 16: "An event of a type the model does not know is skipped and reported as 'unknown event type'". Rule 31 names `item.exported`.
- `architecture.md:585`: "the app shows a warning that the tree contains changes from a newer app version".
- What goes wrong: a projection that doesn't name the event would report it, and the user would be told to update. The code does this today for any event it doesn't name (`Projection.cs:64`). Changing the reference model needs the owner.
- Certain that the texts clash; the effect depends on a design nobody has written.

**c2. Taking a feature out.**
- `architecture.md:1152` (M5): "Everything else builds, passes its specs, and the app starts".
- `docs/reviews/2026-12-26-client-architecture-draft.md:384`: "does not hold to the letter", because the stored event stays; and "'... and passes its specs' is not reached yet".
- What goes wrong: the test for M5 would be written against a sentence already known to be too strong. Certain.

**c3. "Only the list changes" against rules that require shared files.**
- `architecture.md:1151` (M4): "of the existing files only the list of features changes".
- `AGENTS.md:171`: "one `app.css`, no CSS isolation". `AGENTS.md:65`: each feature "brings the tutorial's lines", which lie in the outline's folder. The test ids are one shared file, `TestIds.cs`. A new browser interface needs a file in `Adapters`.
- What goes wrong: a blocking check for M4 would stop nearly every real feature, or get exceptions, which `architecture.md:1160` forbids. Certain.

**c4. Folders for `Text`, `Versioning` and `Crypto`.**
- `architecture.md:145`: "cross-cutting parts (`Clock`, `Text`, `Versioning`, `Crypto`) in their own folders".
- ADR-105 has no such kind of folder. `Crypto` can't be a skill, because a skill must not reach the browser, and `architecture.md:184` describes it as Web Crypto operations. Certain.

**c5. Is the connection map a layout?**
- ADR-106: "each layout (the outline, later maps and others)". `architecture.md:125`: "maps … are others".
- `docs/ux-concept.md:438`: maps as layouts, but "the plain connection map of relations is not one of them". D-168: "a place of its own".
- Focus has the same problem. The draft calls it a view (line 97), a way of showing (line 99) and a page in a pane (line 188).
- What goes wrong: fixed id, stored layout and fallback apply to one reading and not the other. Certain.

**c6. Who writes the log line?**
- `AGENTS.md:175`: "the log listens … and the feature does not know the log".
- `architecture.md:847`: "each feature owns the lines it logs", without saying that this is the old way. Certain.

**c7. Where ADR-105 applies.** The ADR's header includes `src/ThoughtTree.Domain/**`. Its row in the index (`architecture.md:1011`) names only `src/ThoughtTree.Client*/**`. Someone changing Domain who looks in the index misses it. Certain.

**c8. Smaller ones, all certain:**
- "Node": ADR-063 says "how an item appears in the tree"; the glossary says "where it is shown". Already in the queue.
- The tutorial returns with "Show the tutorial again" (D-69, D-119, ADR-091) or "Bring the tutorial back" (D-163, `architecture.md:396`).
- `docs/zettelkasten-claim.md:46` still says missing files are "deleted only after the user confirms"; ADR-091 says archived.

## d. Claims that are not so

**d1. "There are no features yet and nothing to install or try"** (`README.md`). Outline, capture, Focus, import, export and the app log are on `main`, with previews. `AGENTS.md:182` also says "a skeleton without business code". Both files were edited on this branch. A new reader or agent gets a wrong first picture. Certain.

**d2. The list of missing tests has no line for Usability** (`architecture.md:1178`).
- U2 names accessibility tests and U4 pseudo-localisation. I found no axe scan and no pseudo-localisation in `tests/`, and no project `Client.Rules`. The queue confirms the scan, the keyboard-only run and the component rules are missing.
- Under Performance it names only the size budget. The search and import checks of PF3, PF4 and PF7 are missing too; `Domain.Budgets` covers replay, deep documents and long lines.
- What goes wrong: section 1 says section 10 "says which tests are missing", so a reader takes usability as secured. Certain.

**d3. "Private until the first release"** (`architecture.md:49`; also `:353` and ADR-049). GitHub reports the repository as public. `architecture.md:1096` itself says "the repository is public already". This matters for what may be pushed. Certain.

**d4. "Fluxor and Blazor are parts of the framework"** (`architecture.md:119`). Fluxor is not in `Directory.Packages.props` and has no ADR on `main`. The decision stands only in the draft. An agent can't tell whether it may add it. Certain.

**d5. Smaller ones, certain:**
- The test layout in `architecture.md` section 5 shows projects that don't exist, unmarked. It has `ThoughtTree.Performance.Budgets`; the real one is `ThoughtTree.Domain.Budgets`.
- `docs/ux-concept.md:3`: "the decision log reaches D-205"; D-206 is there. `README.md` says D-165.
- The draft (line 429) calls "skill" a working title; ADR-105 has decided it.

**What I checked and found true:** `The_log_knows_no_feature` exists. The tried checks for M4, M6 and M9 are on `claude/export-with-fluxor`. `Projection.cs` names every stored event. No test names INV-9 or INV-10.

## e. What is missing

I searched `docs/`, `AGENTS.md`, `README.md` and `.claude/`.

1. **A queue entry for the framework**, the checks M4 to M9 and the Fluxor ADR. `next-work.md` mentions Fluxor once, as something a hook waits for. Certain.
2. **What to do until the framework exists:** which work may go on in the old way, and which waits. Not found. Certain.
3. **How stored events and results reach features** (b1), and with it how undo, erasing and conflicts work for a feature the core doesn't know. ADR-018 still fixes the list of events that can conflict. Only the draft's undecided thoughts touch this. Certain.
4. **The proposals ADR-103 and ADR-104.** ADR-105 says the numbers are taken by proposals "not on `main`", without saying what or where. They are on `claude/docs-2026-12-25b` (commands, slices and listeners; Fluxor). Certain.
5. **Words M9 depends on:** "smart marker" is explained only in the draft, not in the glossary. Certain.

## What step 6 added

**Decided by the owner, but in no document:**

- **"Foundation first, new features wait"** (`holds`, 2026-12-30T04:09). This answers a1 and e2, and the queue says the opposite. It is the most important finding of this report. Claude noted the mismatch in the store at 05:22, but the queue was not changed.
- **When the foundation is finished:** "An old feature is rebuilt, with all its specs still green" (`holds`, 04:13).
- **When to stop building:** only what this one feature needs, and stop when a mistake repeats (`holds`, 04:18).
- **The rules for this reviewer:** it refuses a wrong assignment, and reads everything named (`holds`, 10:24 to 11:17). `AGENTS.md` still describes only "a second agent that does not know your reasoning".

**Asked for by the owner, not found in the queue:** a check that keeps the contracts pure (05:03) and a search for something ready-made (05:13). Both carry the note "In the queue". M7 and the draft mention them, but `next-work.md` has neither.

**Where documents say more than the owner decided:**

- **`Clock` as a skill.** The owner asked "Are Text, Clock, Versioning and Crypto skills too?" (09:53). I found no answer in the store, yet ADR-105 and `AGENTS.md` name `Clock` as a skill. The owner accepted ADR-105, so this may be settled; c4 stays open for the others.
- **M8 as an owner decision.** The owner decided that each feature handles its own events. That the core "names no event of a feature" is written there as Claude's suggestion (05:22). It follows closely, but the date in M8 presents it as the owner's words. Fairly sure.
- **The date on the FIRST rule.** `AGENTS.md:152` says 2026-12-28; "T for thorough" was decided on 2026-12-30T11:29. Certain.

**Already seen there, still open:**

- b2: "What is left of the outline's folder when the tree moves out of it?" (05:37). No document carries the question.
- b1: the owner decided that the tree, as the outcome, belongs to the core. How other features' outcomes are shared is still open.
- "Formatting is two things" (09:51): reading Markdown, and the buttons, which know Focus and the outline. The draft's table still lists "Formatting" as one skill.

**c6 is confirmed:** the owner limited the old log rule to features that are not rebuilt yet (10:03). `architecture.md:847` was not adapted.

## What I did not read, or only skimmed

- **Read completely:**
  - `AGENTS.md`, `CLAUDE.md`, `README.md`, `architecture.md`, `ux-concept.md`, and all ADRs with their README and bet cards
  - the client architecture draft, `next-work.md`, the three command files and the pull request template
  - `zettelkasten-claim.md`, `information-architecture.md`, `owner-product-tree.md`, `RULES.md`, `docs/design/README.md` and the READMEs of `tests/support`, `tests/confirm` and `docs/thinking`
  - the handover of 25 December and all 826 lines of the event store
- **Skimmed:** the design notes on export and the app log (two), `CODEOWNERS`, and the code and rules on `claude/export-with-fluxor`.
- **Not read:**
  - all other files in `docs/reviews/` and `docs/review/`, all spike reports, and the other design notes and handovers
  - `infra/README.md`, `outliner-comparison.md`, the prototype and its review, and all HTML sketches
  - the spike reports on other branches that the draft links to
- **The diff:** I read the document changes as a word-by-word comparison, with very long table rows cut off; I had read those rows whole in the files. I read the event store as it stands, not as a diff.
- **Not run:** no build and no tests. What I say about tests comes from searching the files.

A contradiction between the main documents and an unread report would not show up here.
