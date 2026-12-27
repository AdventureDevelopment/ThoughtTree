# Thinking about ThoughtTree, as events

Our conversations about ThoughtTree, kept the way ThoughtTree would keep them (owner, 2026-12-27).

- `thinking.events.jsonl` is the source: one event per line, with time, action and who it came from. Lines are only added at the end, never changed or removed; a mistake is corrected by a new event.
- `thinking.md` is the tree worked out from it, for importing into the app. Never edit it by hand; run `python3 -I docs/thinking/tree.py`.
- **After each topic that is finished with the owner,** the coordinator adds its events: the question, the answers that were weighed, what was discarded and why. The owner's words are quoted where possible.
- What was suggested by an agent says so in `by`. Placing and tags are a suggestion; the owner places the thoughts in the app.
- Event names follow the ADRs, except what is not decided or built yet: `why` (row "A why on a change" in `docs/architecture.md` section 9) and `by`. Ids are short words, and device and clock are left out.
