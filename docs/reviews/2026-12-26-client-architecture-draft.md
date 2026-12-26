# Client architecture: draft of the owner's picture

Status: in progress, 2026-12-26. A record of the talk between the owner and the coordinator. Nothing here is decided except where it names a D-n or the glossary; it is no ADR and no work order, and no code follows from it yet.

TL;DR: Features bring commands and know no other feature. Each state has one owner. What the screen shows is worked out and never stored. The cross-cutting concerns run through all features without knowing one.

## The flow

Command → events → each state takes what concerns it → display is worked out → the components draw it.

- A command decides what happens; an action is one use of it (glossary, `docs/architecture.md` section 12).
- A command's output is events and no separate result. Two kinds, side by side: tree events last and are synced (ADR-002); interaction events are short-lived, concern this screen only and never enter the event log.
- An interaction event is named after what happened ("item ticked", "sheet opened", "copied"), not "interaction state changed".
- Tree events also arrive from other devices, so whoever takes an event must be able to tell the user's own action on this device from what arrived by sync.

## The parts

| Part | What it is | Examples |
| --- | --- | --- |
| Feature | Brings commands; each command says how many items it can handle and whether it is available | Export, Import, Capture, Focus, Archive |
| State | What is true at the moment; exactly one owner per state | see below |
| Skill (working title) | Has no state and knows no feature and no screen; others use it | Formatting, reading and writing Markdown files |
| Display (working title) | Worked out from the state; remembers nothing and decides nothing | Rows of the outline, "Focus is not offered" |

## The states

| State | Holds |
| --- | --- |
| Tree | The items, from the events |
| Device | What is collapsed on this device |
| Interaction | Where am I; which items is it about (none, one, several); what am I doing (browsing, writing, sorting, dragging); what lies on top (nothing, menu, sheet) |
| Writing | The draft of the title or note being written, and whether the toolbar's second row is open; shared by outline, capture and Focus |
| Message | Which message is showing, for example "archived, 3 items"; its wording is display |
| One per feature that needs it | For example the format chosen in the export sheet |

Where something belongs: can it be worked out, it is display; does one feature need it, it is that feature's state; do several need it, it is interaction.

## The cross-cutting concerns

The log, menus and bars, undo. They run through all features and know none of them. Menus, bars and shortcuts ask the commands; whether an unavailable command is hidden or greyed out is their rule (D-206).

## Rules that follow

1. A feature never knows another feature. The code breaks this one: Capture, Export, Focus, Formatting, Import and Outline in Client.App refer to each other in a circle. An architecture rule can check it.
2. Each state has one owner, and only the owner changes it.
3. Whoever notices an event changes only their own state and starts no new command.
4. What can be worked out is not stored.

## Tried on paper

- **Writing a title:** typing changes only the draft; finishing compares it with the tree and writes an event only if it differs; Escape drops the draft. A new line is in the draft only, so the display works out the rows from the tree and the writing.
- **Formatting a title:** the draft keeps the markers as typed (D-70); bold is a command on the draft and needs the text selection, which only the browser knows; the formatted title is display. `##` is no formatting: it belongs to finishing (D-11).

- **Archive with three ticked items:** the output is three tree events with one `actionId`. The tree takes the items out of view, the interaction clears the ticks, the message sees the events of the user's own action and shows itself with Undo, the log writes its line. Archive knows none of them.

## Known solutions behind it

- Redux: state in slices, reducers (here: each state takes from the events what concerns it), selectors (here: display). Its "action" is an event in our words. No library is planned.
- Time travel (Redux): the tree has it, being rebuilt from its events; interaction events would add it for the interaction, useful for finding bugs in tests. It is not undo, which writes new events and leaves the changes of other devices alone (ADR-059).
- Smart and dumb components: dumb components know only the display.

## Rejected

The layered proposal of 2026-12-26 with a shared layer under the features (branch `claude/target-architecture`): it turns the perpendicular axis into a layer (owner, 2026-12-26).

## Open

- The names. The owner leans towards interaction state and interaction event, because the word carries no older meaning here; "View" is a saved perspective in the glossary, and "Screen" is used up by types that mean different things. Display and skill are working titles.
- How an event shows whether it comes from the user's own action here or arrived by sync.
- Where a running import belongs: it is not the tree yet and goes on when its sheet is closed.
- Whether undo takes back everything done while writing one title, such as a move with Tab, in one step.
- Whether this fits several panes side by side (ADR-041); on hold.
