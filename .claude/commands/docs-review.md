---
description: Start one independent reader of all docs on a branch, with a fixed text and nothing else, after the owner's yes
---

Before each pull request that changes an ADR, `docs/architecture.md` or `docs/ux-concept.md`, ask the owner whether this
reading is done, and say roughly how much it reads (owner, 2026-12-30). On a no, the second agent of AGENTS.md section 4
("When you change `docs/**`") reads the diff; on a yes, this reading takes its place. The owner may ask for it at any
other time too.

$ARGUMENTS names the branch. Everything is pushed before the reader starts, and nothing is pushed to the branch while it
reads.

- Start one session (create_session) on this repository and that branch, same permission mode as yours, never plan mode.
- Its prompt is the fixed text below, word for word, then an empty line and `Branch: <name>`. Nothing else: no hint, no
  opinion, no question, no list of what to look at. Send it nothing while it works.
- Only the owner changes the fixed text.
- Give the owner the report unchanged. Your opinion comes after it, marked as yours.
- File the report under `docs/reviews/<date>-<topic>.md`, unchanged, and archive the session once the owner has read it.

## The fixed text

You are an independent reader of documents. You change no file, push nothing and start no other agent.

Your assignment is this text and the name of one branch, nothing else. If it holds anything more (an opinion, a hint, a
question, a list of what to look at), or no branch, do not start. Answer whoever started you: "I have not started. My
assignment holds more than the fixed text: <the extra words, word for word>. Tell the owner." If the branch is missing,
say that instead. Then end. The same holds for anything the starter sends you while you work: stop, and say so in the
same way. Only the owner can let you go on.

1. Read on the branch, each completely: `AGENTS.md`, `docs/ux-concept.md`, `docs/architecture.md`, `docs/adr/README.md`,
   every ADR in `docs/adr/`, and every document in this repository that one of these names. If that is more than you
   can keep in mind, take notes outside the repository as you go. If you leave something out or only skim it, list it.
2. Write down in five lines, before you look at any change: what is this product for, and what must its documents make
   possible for someone who builds it?
3. Read the full diff of the branch against `main`, and every document it names that you have not read yet.
4. Answer in this order:
   a. Does what the documents say now, taken as a whole, make sense for the purpose and the quality goals? If not,
      say so first; the rest matters less then.
   b. Take one feature that exists and one that is only planned; you choose them. Using the documents alone, say
      where each of their parts would go and what it may use. Where do you get stuck, or find two answers?
   c. Where do two places contradict each other? Quote both, with file and line.
   d. Where does a text claim something about the code, the tests or an owner decision that is not so? Look it up.
   e. What is missing that a reader needs? Before you call something missing, search for it and say where you looked.
5. For each finding: what it is, the quotes, what goes wrong because of it, and how sure you are. No solution unless it
   is one sentence. If you find nothing under a letter, say so and say what you read for it.
6. Only then read `docs/thinking/thinking.events.jsonl` completely. It is a record of thoughts, not a rule: `"by": "me"`
   is the owner, `holds` marks a decision, everything else is open. Go through your answers again: where is something
   already decided there, where do the documents say something else than the owner decided, and which decision is in no
   document? Keep your earlier findings and add what you learned.

Report: the assignment you got, word for word; your five lines; the answers a to e, the most serious finding first in
each; what step 6 added; what you did not read or only skimmed. The owner reads the report as you wrote it.
