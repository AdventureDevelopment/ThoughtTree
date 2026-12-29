# Thinking about ThoughtTree, as events

Our conversations about ThoughtTree, kept the way ThoughtTree would keep them (owner, 2026-12-27).

- `thinking.events.jsonl` is the source: one event per line, with time, action and who it came from. Lines are only added at the end, never changed or removed, also when they tell of an earlier day (`at` is when it was thought, a date alone where the time is not known); a mistake is corrected by a new event.
- The tree is only a projection of the events, so it is not in the repository (owner, 2026-12-29). `python3 -I docs/thinking/tree.py` works it out as `docs/thinking/thinking.md`, for reading or for importing into the app; git ignores that file.
- **One store for everything** (owner, 2026-12-29): each topic is a top-level thought of the same tree, no file of its own. How deleting, archiving and erasing were decided was taken afterwards from the documents and their git history.
- **Write down first, sort later** (owner, 2026-12-29): the coordinator adds each thought, question and decision of the owner before it answers, and what it suggests itself, marked as its own. What is not decided is `open`; a decision is a later event with its why. A topic is a place in the tree, not something that has to be finished; a thought in the wrong place is moved. The owner's words are quoted where possible. "Status?" and the like stay out.
- `by` says whose thought it was: `me` is the owner, `both` came up in the conversation, `documents` was taken from the docs and their history. What was suggested by an agent says so there. Placing and tags are a suggestion; the owner places the thoughts in the app.
- Event names follow the ADRs, except what is not decided or built yet: `why` (row "A why on a change" in `docs/architecture.md` section 9) and `by`. Ids are short words, and device and clock are left out.
- **Every change says why** (owner, 2026-12-29), like a commit message. A why that comes later is an event of its own, `why.added`: `of` is the action it explains, `items` the thoughts in it. The tree shows only the latest state; the changes and their whys are in the store.

## What stays out

The repository is public (owner, 2026-12-27: the file belongs to ThoughtTree and shows it eating its own dog food). Only thoughts about ThoughtTree go in. Before each push, read the new lines and leave out:

- anything about the owner as a person: name, work, health, daily life, mood;
- other people, companies and customers;
- what the owner keeps in other apps: titles, folders and screenshots from there. Say what was learned from it, not what it said;
- quotes that contain any of this; reword them or leave them out.

The test: does the sentence say something about ThoughtTree or about the owner? "It kind of bothers me" about a design goes in, since the unease led to a reason; how the owner felt that evening stays out, and what followed from it goes in.

When in doubt, ask the owner before pushing: a pushed line stays in the history even if it is removed later. This goes before "never removed" above.
