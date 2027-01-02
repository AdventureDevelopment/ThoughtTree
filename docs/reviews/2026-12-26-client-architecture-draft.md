# Client architecture: draft of the owner's picture

Status: in progress, 2026-12-30. A record of the talk between the owner and the coordinator. Nothing here is decided except where it names a D-n, the glossary or an owner decision with its date; the rules become ADRs of their own; the first two are ADR-105 and ADR-106 (accepted 2026-12-30); it is no work order. Replaced since (owner, 2026-12-28): the plan under "The way there", by Export first, inside the running app, with Fluxor as the base (`claude/export-with-fluxor`, draft #100); with it, under "The goal", that the check holds only for a new core, and the open point how a pull request says that it changes the core: there is no exception, shared code comes first in a pull request of its own. Adapted on 2026-12-30 to what the owner found that day: a framework, the outline as a feature, who handles stored events, small slices. What is marked "thought" is not decided.

TL;DR: It is a framework: it carries the features and calls them. Features contribute commands, views, decorations and shortcuts in the text, and know no other feature. The tree is the structure; the outline, a document and the maps are ways of showing it, each a feature. Each state has one owner. What the screen shows is worked out from the state; it may be cached, but it is no state. The cross-cutting concerns run through all features without knowing one.

## The goal: a feature is added, not woven in

What this architecture is measured by (owner, 2026-12-27): maintainability and extensibility. Clean code, architecture and design patterns exist for it.

- **The rule:** a new feature comes as new files in a folder of its own. Existing files stay as they are, except the one list that names the features.
- If a feature needs a change in the core or in another feature, the core lacks something. That change comes first and on its own, without the feature, and says why.
- Removing a feature is the counter-check: delete its folders in the client and its line in the list, and everything else still builds and passes its specs; its stored events stay readable (owner, 2026-12-30).
- Why it needs a check and not only a sentence: warning sign 10 of `docs/design/README.md` ("the feature edits 3 or more existing members") has existed since 2026-12-10, but it only warns (ADR-097), and it did not stop the growth.

Existing files under `src/` that a feature changed when it was merged (`git diff --diff-filter=MR` of each merge, 2026-12-27):

| Feature | Files changed |
| --- | --- |
| Focus (#47) | 24 |
| Capture (#53) | 25 |
| Dragging (#74) | 23 |
| Formatted titles and notes (#85) | 41 |
| Export (#91) | 47 |
| Import (#92) | 57 |
| App log (#95) | 48 |

- **The check blocks** (owner, 2026-12-27): the branch check compares a pull request with `main` and fails when a feature's pull request changes existing files outside its own folder, other than the list of features. It is a rule of its own beside the warning signs of ADR-097, which go on to warn only; the ADR written from this draft states it and amends ADR-097 where the two meet (sign 10).
- To settle with the check: how a pull request says that it changes the core and not a feature, so that this does not become the way around it.
- It holds for the new core from its first feature. For the old code it cannot hold.

## A framework

What this draft describes is a framework (owner, 2026-12-30): our code calls a library, a framework calls our code. The app asks each feature what it brings, and no feature knows what else is there. Fluxor and Blazor cover a part of it; whether something ready-made exists for the rest is checked first (owner, 2026-12-30).

A feature uses the core directly. It reaches everything else only through contracts (owner, 2026-12-30).

- **The small core** (below) is above all the tree: Export asks it for an item and everything below it.
- **Everything else** is menus, sheets, message, log, Back and the like. Export brings a command and says "a sheet was opened" (corrected on 2027-01-02 after ADR-110, here and below: an app event says what happened); it does not know who shows them, and they do not know Export.

The framework must not become the shared layer under the features (see "Rejected"): what several features could use is no reason to put it here.

## The flow

Command → events → each state takes what concerns it → display is worked out → the components draw it.

- Three words, three meanings:
  - Command: "Archive this!" A wish; it can be refused.
  - Event: "Was archived." A fact; nobody can refuse it any more.
  - Side effect: "Save this to the device." Work outside the stores; it takes time and can fail, and its outcome comes back as an event.
- A command decides what happens; an action is one use of it (glossary, `docs/architecture.md` section 12).
- A command's output is events and no separate result. Two kinds, side by side: tree events last and are synced (ADR-002); app events are short-lived, concern this screen only and never enter the event log.
- An app event is named after what happened ("item ticked", "sheet opened", "copied"), not "state changed".
- Tree events also arrive from other devices, so whoever takes an event must be able to tell the user's own action on this device from what arrived by sync. The tree store knows the difference, since it writes the one and receives the other, and passes it on with the event (tried in the spike).
- A tree event also brings the tree it led to, and so does "rehydrate": when an item is archived, the ones below it go too, and a slice could not know that from the event alone.

## The parts

| Part | What it is | Examples |
| --- | --- | --- |
| Feature | Brings commands; each command says how many items it can handle and whether it is available | Export, Import, Capture, Focus, Archive |
| State | What is true at the moment; exactly one owner per state | see below |
| Listener | Hears events, may have side effects (work outside the stores that takes time and can fail) and may start commands; the outcome comes back as an event | Log, persist, opening the file picker, copying |
| Saga | A listener with several steps that waits in between | Import; later probably sync and pairing |
| Skill (ADR-105, owner, 2026-12-30) | Works only with what it is handed: has no state, knows no feature, no framework and no screen, reaches no browser, storage or network; others use it directly | Formatting, reading and writing Markdown files |
| Display (working title) | Worked out from the state; decides nothing and remembers nothing but a cache (rule 4) | Rows of the outline, "Focus is not offered" |
| Smart component | Connects one feature to its state: takes its display, passes it down, turns taps and keys into commands | The export sheet, the outline of one pane |
| Dumb component | Gets values, draws them and reports what was tapped; knows no store, no command and no feature | What a node looks like, a menu, the frame of a sheet, a button |

Smart and dumb components (owner, 2026-12-26):

- A feature has few smart components, as a rule one; everything below it is dumb.
- A smart component decides nothing either: what is shown is display, what happens is a command.
- An outline's row is two components (owner, 2026-12-27): a thin smart shell that knows its item and gets the look, and a dumb one inside that draws.
- A dumb component is handed its values and reports taps upwards. It fetches nothing itself, except its texts; in C# fetching shows as `[Inject]`.
- A component is dumb unless it is marked as smart (owner, 2026-12-26). The marker is Fluxor's base class `FluxorComponent`, which a component connected to the store needs anyway to redraw. A forgotten marker shows: the component fetches without it, and the test fails.
- Where the keyboard is follows from the state: the panes know which of them is active and tell each, the outline knows its selected item, an open overlay has the keyboard as long as it shows and gives it back when it closes, the display says "this field has the keyboard", and the component is handed that and moves the cursor only when it changes. Tried in the spike with two panes, first with pane and selected item in one state, then in two. The sheet itself takes the keyboard, not its yes button; otherwise the Enter that finishes a title also confirms the sheet.
- A dumb component can be used by several features without tying them together, because it knows none of them.

## Item, node, row

An **item** is the thought in the tree. A **node** is how it appears where it is shown (owner, 2026-12-27); one item can have several. In the outline a node is a **row**, on a map a point. "Row" is said only where the outline is meant.

## The four contributions

Owner, 2026-12-26; tried in a second spike ([report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-contributions/docs/spikes/2026-12-26-contributions.md)), where it held, and again with all parts in one app ([report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-together/docs/spikes/2026-12-27-together.md)): Tags came last and changed only its own files. A feature contributes in up to four ways, and whoever takes a contribution knows its form, not who it comes from or why.

| Contribution | Answers | Taken by |
| --- | --- | --- |
| Command | What can be done with these items? | Menus, bars, shortcuts |
| View | Which items are there, and in which order? | Whoever shows them: the outline as rows, later a map |
| Decoration | What does this item look like? | Decorations, for the nodes |
| Shortcut in the text | What does this mark in a title mean? | The active line |

A fifth contribution is the **layout** (ADR-106, owner, 2026-12-30): it answers "how is the tree shown?". A view says which items there are, a layout what they look like together. Thought, same day: the pane takes it.

**View.** Whoever shows items does not decide which ones; it is told and carries it out. The whole tree, one branch (Focus) and the matches with their ancestors (search, D-12) have the same form as a saved view: a query and a layout (glossary, ADR-062). Only views the user saves are stored as ADR-062 says. The outline itself keeps the selected item and, for each view, what is collapsed. Where a new line stands belongs to the active line (below); the outline leaves the gap for it.

**The outline is a feature** (owner, 2026-12-30): one aspect, one way to look at the projection, the current state of the tree. A document (as in Focus), maps and maybe a history, like the views of git, are others. An outline alone does not fulfil the purpose of the product (vision in [ux-concept.md](../ux-concept.md)). A history differs from the others: it shows the events, not the state they led to.

**The outline is one way of showing, a map is another** (owner, 2026-12-27). A map has no rows, so it stands beside the outline and is not squeezed into it. Two are in the concept: the connection map (one item in the middle and what it is linked to, D-168 to D-174) and the atlas (the whole tree, everything in its place; a dream, D-149).

Tried with a very plain connection map, added last ([report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-together/docs/spikes/2026-12-27-together.md)):

- Ticking, tags, fading, the menu, Back, the panes and the keyboard worked on it at once.
- 13 existing files had to change, mostly because forms said "row" or took it that only one feature shows items. A form that says "at most one" (the selected item) stopped the app when the map came; it has to allow several speakers.
- A decoration names a spot of a node. Whoever draws the node decides where that spot is and which decoration wins it.
- Which item is in the middle is the map's own state, as the selected item is the outline's; the rest is worked out.
- The outline loses its scroll position behind the map, since it lives in the component; it belongs into the outline's state.
- Outline and map share the function that applies the views. Some forty lines about the keyboard are alike and stay apart until a third way of showing comes.
- New with the atlas: a map must not move, so where a place lies is stored. That is content of the tree and not a state of the screen, and it needs events and an ADR of its own when the atlas is built.

**Collapsed belongs to the view** (owner, 2026-12-27, as in MyLifeOrganized): each saved view remembers for itself what is collapsed in it. The view itself is shared across devices (ADR-062); what is collapsed in it stays on the device (ADR-013), a question that may come up again once devices sync (note, owner, 2026-12-27). The whole tree counts as one view and Focus belongs to it, so D-79 stays as it is. A search is a view for a short while and opens whatever has a match inside (owner, 2026-12-27; MyLifeOrganized leaves it collapsed): what it opens or the user collapses in it is gone when it ends, and the tree is as it was before. Tried in the last spike.

**Decoration.** Something about one item that changes neither which items show nor their order: the circle for ticking, a tag, a search hit, a conflict.

- A node has fixed spots and a handful of looks. A decoration names one spot or the whole node ("faded", "highlighted"), and a look; it brings no markup and no style of its own. A new look is a design decision and changes whoever draws nodes.
- Two decorations can want the same spot, as the circle and the star do in MyLifeOrganized. The node decides which one shows, by a fixed order; the contributors do not know of each other.
- Nothing set, nothing shown: no pale, empty flag on every node. What is not set yet is set by a command.
- **Decorations** is a part of its own (owner, 2026-12-27; tried in a spike, [report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-decorations/docs/spikes/2026-12-27-decorations.md)). Contributors sign up with it at the start, the outline does not know it. It works out what each item looks like from the contributors' states, notices by itself when a state has changed, and tells only the nodes that now look different. No contributor announces anything, so none can forget to. The outline or a map says which nodes there are, Decorations what an item looks like, the node draws. It still asks each contributor, once per pane and event; a look that depends on how many items are marked can stay old, and only a test of exactly that finds it.
- The principle behind it is Tell, don't ask, in the owner's words (2026-12-27): don't decide for someone else what it could decide itself. The outline had been going round collecting looks that were none of its business. Reading is not the fault: Archive reads the tree to do its own work, and the bar fetches the finished answer "these items are ticked" when it needs it. VS Code has such a part between its contributors and its file tree too, but there a contributor still has to announce which files changed.
- Anyone may contribute a decoration, so there is one way for something to get onto a node. The circle comes from multi-select (below): empty or full while ticking, and nothing otherwise.
- Each thing answers for its own tap: the circle ticks, the mark expands and collapses, also while ticking. So a decoration that can be tapped says what the tap means, and has a name for a screen reader. The node reports the tap; the contributor hears it.
- A decoration may concern a part of the title, such as the word that was found.

Search contributes two: a view that filters and a decoration that highlights. Tags, when they come, bring a decoration and a shortcut, and nothing else changes.

**Shortcut in the text.** `##` (the note, D-11), `::` (templates, D-108) and `@@` (Tags, D-14). A feature says what it suggests while somebody types, what the title is without its part, and which command its part becomes. The active line knows no mark at all; it hands over the text, and each takes out its own part. What comes from finishing one title is one action.

- `@@name` works anywhere in the line, after `##` too (owner, 2026-12-27): marks that take one word go first, the one that takes the rest goes last. So `Paper beats screens ## at least for first drafts @@writing` gives a title, a note and a tag.
- A mark waits until the user has finished the title (D-94; owner, 2026-12-27). An interruption saves the text as typed, `@@wri` included, and is not finishing. The last spike did it the other way; the line has to tell the two apart.
- `::` works only on a new line, not in the title of an existing item (D-108; owner, 2026-12-27), so the line says whether it began as a new one.
- Whether `@@name` also works while writing a note is open (owner, 2026-12-27: not enough use of notes yet to know). The note editor would then be a second taker of the same contribution.

**Multi-select** is a feature of its own (owner, 2026-12-27), a mode the user switches on (the sort mode of D-88). The outline knows nothing of it; taken off the list at the start, circles and counter are gone and everything else runs on. It brings:

- the state: whether the user is ticking, and which items are ticked. How many there are is worked out, and so is whether "All" reads "None" (all that show are ticked). An item archived elsewhere loses its tick, because multi-select hears the event;
- the circle, as a decoration;
- the commands to begin, to end, and "All";
- the contents of a place in the bar: the counter, "All" and "Done". The bar offers the place and knows nobody; while someone fills it, its usual contents wait.

While the user is ticking nothing is edited and the capture button is gone; expanding and collapsing work as always (D-88; owner, 2026-12-27). Multi-select only says what is: sorting is on (owner, 2026-12-27). Each decides for itself what that means, and none of them knows multi-select:

- the line finishes what is open, its text saved, when sorting begins, and opens nothing while it is on;
- the outline takes a tap on a title differently (D-88): an item with children expands or collapses, for one without it puts out that the item was tapped, which multi-select hears and ticks it;
- Capture hides its button.

Whoever needs it reads whether sorting is on and keeps no copy, so nobody can miss the end; without multi-select it is never on.

Thought through, not tried; the last spike left editing on.

The commands for the ticked items (move, tag, archive) come from their features. Multi-select only says which items it is about now; the bar shows the commands that can handle several and hands them the items. Which commands a bar shows and in which order belongs to the bar (D-88 names a fixed list; if the user could ever choose, as in MyLifeOrganized, that would be a setting of the bar).

"All" ticks what shows, scrolled out of sight included, and nothing inside a collapsed item, as in MyLifeOrganized (owner's screenshots, 2026-12-27). It fetches the items that show when it is tapped, from whoever shows them, and keeps no copy.

**Which items a command is about** is worked out in one small spot without a state, for bar, menu and dragging alike: the ticked ones if the item is among them, otherwise the item alone. So the outline reports only which item was dropped where, and Move gets all ticked ones (D-88). It knows no feature, only the forms "selected item" and "picked items" (tried in the spike of the frame).

Ticked means this item only, not its branch. Whether the branch comes along is the command's decision (archiving and moving take it along), and so is what happens when an item and one below it are both ticked: when moving, the lower one stays inside the upper one (owner, 2026-12-27, as in MyLifeOrganized).

**One place in one node.** The text field stands instead of the title, in the one node in which somebody writes, a new line included. That is no decoration; the node being written in offers a place for it, all others offer none.

**The active line** (owner's idea, 2026-12-26; tried in a spike, [report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-active-line/docs/spikes/2026-12-26-active-line.md)). The line being written is one thing: its text, its place and the moves made while writing, because one key can need both (a space in an empty title nests the line, D-2; Backspace moves it out, D-3). An independent reading the same day showed that text and place in two hands get out of step; this replaces that split. Three layers:

- the line as a state with its rules, tested without a browser;
- one smart component that shows it, the same in the outline, in Capture (D-18: its lines behave exactly like the outline's) and in Focus;
- inside it a dumb text field that gets a text and reports keys.

**One direction** (owner, 2026-12-27): outline, Capture and Focus know the line directly; the line knows none of them. They may, because the line belongs to the small core (below).

- The line never asks who opened it. The opener hands over a name, which the line only compares, and five answers: what Enter means, what Escape means, what Backspace does at the top (D-3 and D-203 differ), whether the line may move, and which item it cannot leave.
- Finishing is the same everywhere: an item the tree does not have is created, one it has is renamed if the text changed.
- The outline needs to know its own gap, not that somebody writes.
- A new line stands instead of the open one, or over it (Capture over a title, then back to it).
- The spike compared this with contracts (dependency inversion), shared code with a line in each feature, and a line drafted into a copy of the tree. All passed the same scenarios; one direction needs the least code and no contract with a single user.
- When a row moves in the page, its field must not lose the keyboard, since that looks like leaving the field; only a test in the browser notices.

Where it comes from: VS Code, whose core knows none of its features and whose [file decorations](https://code.visualstudio.com/api/references/vscode-api#FileDecorationProvider) are a letter, a hint and a colour, worked out only when a file is drawn; and MyLifeOrganized (the owner's screenshots), whose view settings (filter, grouping, sorting, hierarchy) all decide which rows there are. In VS Code, selecting several belongs to the list itself; that it is a feature of its own here, and its circle a decoration, is the owner's idea.

## Outline, active line, overlays, panes, history

Since 2026-12-30 the outline is a feature (above) and no longer one of these parts; what it does stays as described here. Active line, overlays, panes and history remain.

Owner, 2026-12-27. These five take the place of the interaction, which had become a collection of leftovers. Each has one job:

- **Outline:** the rows and what the user does with them, dragging included. It does the mechanics (which row is under the finger, opening a collapsed one while hovering); where something may land and what dropping means is a command.
- **Active line:** what is being written (above).
- **Overlays:** what is open over the page (menus, sheets), and in which order. Only a sheet that arrives by itself, such as an import that is ready, waits while somebody writes; one the user opens does not. An overlay gives the keyboard back to where it was when it closes.
- **Panes:** what stands side by side, what each shows, and which one is active; they tell each pane whether it is active, so nobody has to ask. Each pane has a pile of pages, such as outline, map, Focus; the top one shows (owner, 2026-12-27). In the last spike nobody owned this, and Focus opened from the map showed its heading above a map that stayed. Features only say which page is wanted. The pile says what shows; how a page arrives is presentation, for example a Focus that swipes in from the right over the map (one possible way, note, owner, 2026-12-27). The pile is not tried yet.
- **History:** what Back does next (D-131). Whoever has something open that Back can close says so when asked, in a general form, so History does not know what a Focus or a menu is; History compares after each event, as Decorations does, and keeps only the order in which things opened. An entry goes when it is no longer open, however that came about. The command Back puts out "back, for the top one"; whoever that is hears it, closes itself and restores where the user was. The owner's form (2026-12-27) listened to "opened" and "closed"; the last spike found that both can be forgotten and that comparing states forgets nothing. The price: who does not hear Back blocks it, which a check finds. What lies on what in a pane is the panes' business; History must not keep the same a second time. Like undo it brings a command; undo takes back changes, Back takes back where the user is. All panes share one History (owner, 2026-12-27): Back undoes the last step, also in the other pane, and takes the user there; the browser has one Back too.

VS Code cuts it the same way for panes, for dragging (the list does the mechanics, whoever uses it answers what may land and what a drop does) and for giving the keyboard back (read in its source, 2026-12-27). It has two parts for menus and dialogs; here they are one. History is not taken from there. All were tried together ([report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-together/docs/spikes/2026-12-27-together.md)), first without the active line ([report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-frame/docs/spikes/2026-12-27-frame.md)).

## Forms and the small core

A **form** is like a paper form with blanks: whoever takes it knows the blanks, not who filled them in or why. In the code it is a small interface or record. The four contributions are forms, and so are general events such as "a sheet was opened, called ___" (corrected 2027-01-02).

The word for it is **contract** (owner, 2026-12-30), in full **framework contract**, since it lies in `Framework.Contracts` beside `Framework.Parts` (owner, 2026-12-30), so that nobody takes it for the project `ThoughtTree.Contracts`, which holds what client and server share; where this draft says "form" or "contract", it means that. Contracts are kept pure, and a check looks after it (owner, 2026-12-30). Thought, same day: a contract is what a feature has to know to be part of the app, and nothing more. There are two directions: what it brings (a command) and what it tells ("a sheet was opened", corrected 2027-01-02). What it may use directly, such as the tree, is the core and no contract. Pure means interfaces, messages and small values, no code that does something, and no name of a feature.

The **small core** is what others may know directly. As the last spike suggests:

- the tree with its store (the contract of a command lies in `Framework.Contracts` since 2026-12-30, owner: a feature brings it, it does not use it);
- the active line;
- the views and the function that applies them;
- which look wins a spot;
- which items a command is about.

**The rule** (owner, 2026-12-27): a feature may talk to the core directly. A form is needed only where the core or another feature would otherwise have to know a feature. The cross-cutting parts may talk to the core directly too.

What follows for the forms that had one sender and one receiver in the last spike:

| Form | Now |
| --- | --- |
| "The app goes to the background", browser to line | No form; the browser adapter tells the line through its port |
| "Somebody writes", line to overlays and panes | No form; both read the line |
| "This fills the bar", multi-select to bar | One form with "this fills the pane": this fills the place called ___ |
| "These items are picked", multi-select to "which items a command is about" | Stays; the core must not know a feature |
| "This item was dropped here", outline to Move | Stays, so that Move can be taken off |

New with D-88 is the form "sorting is on": multi-select fills it in; line, outline and Capture read it.

## The stores and their slices

A slice is one state with the way it takes events; it belongs to one owner. A store holds slices. For each event it does this:

1. Hand the event with the current state to every slice.
2. Take back each slice's new state; a slice the event does not concern returns the old one.
3. When all are done, report the change (Fluxor: once per state that changed).

An event that comes in meanwhile waits in a queue, which Fluxor has built in.

The components, the log, persist and the sagas listen to step 3. The store knows no feature: each feature hands in its slices.

- **Tree store:** the tree, built from its events, lasting and synced. `TreeInMemory` is close to it. An event counts as saved only when the local store has it (ADR-088).
- **Stored events** (owner, 2026-12-30): events are handled by their features and by others that have an interest in them, like the cross-cutting concerns. The core works out only the structure, and gives them the tree and the events in the agreed order. The tree belongs to the core. The relations are part of the structure (owner, 2026-12-30), so they lie in the core too and every feature may read them; who builds them from their events is as open as for the tree (below).
- **App store (working title):** every other slice, the current state only, never synced. It is built with Fluxor (below). Corrected on 2027-01-02 after ADR-104: it also keeps what a feature works out from the domain events; it does not listen to the tree store, but the tree hands the event log to the framework through a contract, and the framework passes on what is new. The tree store still knows nothing of it. Some states exist per pane, others once for the app (settings, import), and collapsed per view, so two panes that show the same view share it; Fluxor holds one state per type, so a state per pane is one state with all panes inside, by pane.
- **Order:** commands that change the tree wait for each other and decide when their turn comes, so a second tap on Archive does not archive twice. A command with tree and app events saves the tree event first, so a failed save keeps the draft.

Thoughts on the stored events, 2026-12-30, not decided:

- **Keeping the events and building the tree are two jobs.** An event store keeps them in the agreed order and understands none of them. Building the tree seems to be a feature of its own (owner): it signs up with the event store as Tags would, and its outcome, the tree, lies in the core. So features know the tree, not its builder.
- **There are two ways to take an interest.** Whoever works out what is true (the tree, which items carry a tag) gets the events in the agreed order, and again when the order before them has changed. Whoever reacts to what has just happened (the log, the message, the ticks) hears each event once, when it arrives, and whether it was the user's own. The first belongs to the side of the tree store, the second to the app store, so Fluxor serves only the second. Decided otherwise since (owner, 2026-12-31, ADR-104): Fluxor also keeps what a feature works out from the domain events, and the framework gives it the agreed order; the tree itself stays our own.
- **An event stays with its feature.** The others know what all stored events have in common (name, device, clock, action) and the outcome, not the event. Search needs to know which items carry a tag, not who put it on when.
- **A command such as "create this item" is a contract.** Capture is handed something that carries it out and does not know its type; the feature that builds the tree decides and writes the event. "Tried on paper" has it differently: there Archive puts out the tree events itself.
- **One action with several features** (`Paper beats screens @@writing`): each adds what it wants, the item has its id from the start, and all events are saved together under one `actionId` (ADR-067). The action knows no feature; its usual name is unit of work. Open: what happens when one of them refuses. The text typed must not get lost.

"Device" is no store: ADR-013 names under it settings, the place where the user left off and unfinished work, which are ordinary slices that are persisted.

## The states

| State | Holds |
| --- | --- |
| Tree | The items, from the events |
| Outline | What is collapsed on this device, per view, persisted (not for a search); per pane, the selected item (at most one, not the same as ticked), the scroll position and what is being dragged |
| Multi-select | Whether the user is ticking, and which items are ticked |
| Settings | Language, hand side, sync mode and the like; persisted |
| Panes, once per screen | Per pane the pile of pages (outline, map, Focus on an item), and which pane is active |
| Overlays, once per screen | Which menus and sheets are open, in which order, and which sheets that arrived by themselves wait while somebody writes |
| History | The order in which things were opened that Back can close |
| Active line: once for the app, since one can only write in one place | The open lines: text, place, moves made while writing, and the opener's name and five answers; persisted. Known to outline, Capture and Focus |
| Message | Which message is showing, for example "archived, 3 items"; its wording is display. It goes away at the next action, which the slice notices by itself; only a message that goes away after a time would need a listener with a timer |
| One per feature that needs it | For example the format chosen in the export sheet, or the running import: its phase, file and progress |

Slice or listener: what only remembers is a slice (the message), what does something outside is a listener (persist). Slices and commands only calculate; side effects happen in listeners and sagas alone, as ADR-053 asks of the Domain. A feature brings only the parts it needs.

Worked out and no state of their own, so that two states cannot contradict each other: whether somebody is writing (a line is open), whether a sheet that arrived by itself shows (one waits and nobody writes), and whether the Capture sheet is open (it has a line).

Where a state belongs: can it be worked out, it is display; does one feature need it, it is that feature's state; do several need it, it is a cross-cutting part's state, which they reach through events.

## The cross-cutting concerns

The log, persist, menus and bars, undo. They run through all features and know none of them, and no feature knows them (owner, 2026-12-26). Both know only the events and the form of a command:

- Archive does not ask for a message or a log line; it puts out "was archived", and message and log hear it.
- Export does not ask what is selected; the menu hands the command the items.
- Export does not open its sheet; it puts out "a sheet was opened, called export" (corrected 2027-01-02), and the overlays pass the name on without understanding it.
- App events that concern more than one part are general and have a place of their own; "import: 3,000 read" stays in Import.

Places (owner, 2026-12-26): pages, panes, dialogs and menus offer places and know no feature. Features and parts register what fills them, by name.

- A pane shows something, the outline or a Focus, and does not know which. A Focus page knows its title, its note and a place for the branch below.
- The dialog frame knows that a sheet is on top, its frame, ✕ and Escape. Export registers a sheet called "export" and a command for the menu of an item.
- Nodes offer no places, except the one being written in. The spike tried a place on every row: taps became faster, but opening 10,000 items took 9.2 s instead of 2.3 s ([spike report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-app-store/docs/spikes/2026-12-26-app-store.md), table 5). Hence the decorations.
- Only the start of the app knows all features: a list with one entry each, in the order of the menus. Take one off, and that feature is gone while everything else works.
- Known pattern: plug-ins, and Blazor's own router, which knows none of its pages.
- The price: a place does not show in the code what may fill it, and a wrong name leaves it empty without failing the build.

Menus, bars and shortcuts ask the commands; whether an unavailable command is hidden or greyed out is their rule (D-206).

Persist saves the slices marked for it when the store reports a change and hands them back at the start with an event ("rehydrate"); each slice decides what still fits, by the same rule as while the app runs (a focused item that is gone). Saved state carries a version; slices that belong to a tree are saved per tree; the draft needs the same protection as the tree. "Pick up where you left off" (D-116) is the promise to the user, persist the mechanism.

## Rules that follow

1. A feature never knows another feature. The code breaks this one: Capture, Export, Focus, Formatting, Import and Outline in Client.App refer to each other in a circle.
2. Each state has one owner, and only the owner changes it. It is named after what it remembers, without exception; a name that needs an "and" is two states (owner, 2026-12-27).
3. A state that takes an event changes only itself and starts no command. Only a listener or a saga may start a command because of an event. A listener comes first, a saga only where something has to wait between steps; the import is the only one found so far.
4. What can be worked out is no state. It may be cached (owner, 2026-12-26): a cache belongs to the display, is filled only by working it out, can be thrown away at any time without losing anything, and is never persisted. Nobody changes a cached value; when its state changes, it is worked out again.

## Architecture tests

Owner, 2026-12-26. A check of its own is only for what no spec can notice, because the app works although the rule is broken. The spike has all three, each also tried on a planted breach:

1. No feature knows another, and no feature and no cross-cutting part know each other, in either direction; whoever offers a place knows neither, and the app starts without any one of its features.
2. A component without the smart marker fetches nothing except its texts.
3. A slice only calculates: it reaches no listener, no tree store and no browser.

The code breaks the first rule, so the known breaches go into a list in `eng/`, as `eng/pending-renames.txt` does for names: what is on it may stay for the time being, anything new fails the branch check, and the list only gets shorter. It shows how far the untangling is.

## Tried on paper

- **Writing a title:** typing changes only the active line; finishing compares its text with the text at opening, not with the tree, and writes an event only if it differs, so a rename from another device is not undone; Escape does what the opener said. A new line is not in the tree; the line knows its place, and the rows are worked out from the tree and that gap.
- **Formatting a title:** the draft keeps the markers as typed (D-70); bold is a command on the draft and needs the text selection, which only the browser knows; the formatted title is display. `##` is no formatting: it belongs to finishing (D-11).
- **Archive with three ticked items:** the output is three tree events with one `actionId`. The tree takes the items out of view, multi-select clears the ticks, the message sees the events of the user's own action and shows itself with Undo, the log writes its line. Archive knows none of them.
- **Importing a file:** a saga: wait for the file, read it, wait for the user's yes, prepare the branch beside the tree, hang it in; after each step it stops if the import was cancelled. The progress is the import's own state, the tree changes once at the end, so nothing has to be taken back. If the tree changed meanwhile, the saga prepares again. A sheet that is ready while a title is being written waits its turn and shows afterwards; the overlays know only that a sheet waits, not which feature it belongs to.

## Known solutions behind it

- Redux: state in slices, reducers (here: each state takes from the events what concerns it), selectors (here: display), persist (redux-persist). Its "action" is an event in our words.
- Time travel (Redux): the tree has it, being rebuilt from its events; app events would add it for the app state, useful for finding bugs in tests. It is not undo, which writes new events and leaves the changes of other devices alone (ADR-059).
- Listener (Redux Toolkit), close to Fluxor's effect. Redux [advises](https://redux.js.org/usage/side-effects-approaches) listeners in ordinary `async` code over sagas for most cases, because sagas bring a way of writing of their own, extra events and tests of steps instead of outcomes. Hence: ordinary C#, and tests of what comes out.
- Saga (Redux, and the process manager of event sourcing). A saga is a part of its own with a name and named steps, not a method: the step it is at is state in its feature's slice, so the log, persist and the display can see it. In Fluxor it is one effect per step. Each run has a number, so a late step of a cancelled run does not disturb the next one, and its half-finished work belongs in the slice.
- Smart and dumb components (also container and presentational components).

## Library: Fluxor

Owner decision, 2026-12-26: Fluxor (MIT) for the app store; a proven library weighs more than what our own store does better. The tree store stays our own. The [spike report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-app-store/docs/spikes/2026-12-26-app-store.md) compared both; it recommended our own store. Its ADRs are ADR-104 (accepted 2026-12-31) and ADR-111 (accepted 2027-01-02).

What we have to look after with Fluxor:

1. It reports once per state that changed, so whoever listens may see one state new and another still old. A component does not work out what it shows from two states. An effect may read several, since Fluxor starts effects after all states have taken the event.
2. It finds reducers and effects by their attribute while the app runs; a forgotten one is no build error. The spec of the behaviour finds it, since specs come first; no check of its own (owner, 2026-12-26). If it ever slips through, the spike has a test that finds it by the shape of the method.
3. It does not start with full trimming (`TrimMode=full`); normal trimming with AOT works.
4. Its words differ from ours: its "action" is our command or event, its "feature" is one state, its "effect" is our listener. The code uses its words only where Fluxor asks for them.

Still ours: the architecture tests above, persist, and the words of this draft.

Watch: every typed letter works out every row again; with 10,000 items that is the largest cost by far ([spike report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-app-store/docs/spikes/2026-12-26-app-store.md), table 3). The display has to cache and work out only what changed (rule 4; Redux: memoized selectors).

## The way there

*Replaced on 2026-12-28, see "What the way taught us" below; kept as the record.* A first slice, then the owner decides (owner, 2026-12-27): go on like this, rebuild the old code, or start anew. It is tried **as a new core beside the running app** (owner, 2026-12-27):

- The owner's fear, which this answers: agents work by patterns and use existing solutions again, and here that would be the worst. So what they see is chosen.
- The new core gets a project of its own that does not know the old client; the compiler enforces it. A new project needs a change of ADR-054.
- Whoever builds the new part does not get to see the old client code: the worker's checkout leaves it out. What the old code does reaches them as scenarios, written by another worker, who says what it does and not how.
- The place where old and new are wired together stays tiny and is built by someone else.
- The first slice becomes the pattern: the owner and an independent reader look at it closely before anything else is built on it.
- Nothing new is built in the old part, and the list of what is still old only gets shorter.
- Not tried yet: whether a worker gets by without the old code, and how small the wiring stays.

- The first slice holds **two features: importing events, and writing in the outline** (owner, 2026-12-27), because it needs experience with the UI. Import alone does not test the hard part, writing and the keyboard (independent reader, 2026-12-27), and only a second feature shows that one is added beside the other.
- **Import** is one of the two (owner, 2026-12-27), because it touches more than the others: the only saga, a sheet that waits while somebody writes, progress and cancelling, a file from the browser, many tree events at once, message and log.
- **Importing events comes before importing readable files** (direction, owner, 2026-12-27), because it keeps the history; a readable file brings only the result, and all of it in one moment. It is the same step as merging another device's file (ADR-007): take the events not known yet, skip the known ones. So a file that grew can be imported again. The first file for it is `docs/thinking/thinking.events.jsonl`.
  - To settle in an ADR: a file of events that is not encrypted. ADR-019 forbids exporting the log unencrypted and lets readable files in only with new ids and ordinary events; reading such a file in is not covered.
  - To settle with "Identity and signed events" (`docs/architecture.md` section 9): what is checked, since the file is not signed. The events an agent writes come from a device of its own, "Claude" (owner, 2026-12-27, for the time being). Open with it: the device says who wrote an event down, not whose thought it is; in a conversation the agent also writes down what the owner said. The thinking file keeps that apart in `by`.
  - It needs no guessing of formats and encodings, so it tests the saga less than readable files do; those follow.
- What Import needs from the new parts (app store, overlays, the form of a command, message, log as a listener) is built with it, only as far as Import needs it. The rest of the app stays as it is meanwhile, so for a while both ways stand side by side; how they meet is settled in the design note.
- **It is measured from the start** (owner, 2026-12-27), to see where it stumbles or takes too much time: the app on the phone (from a tap or a letter to what is drawn, reading and taking in a file), and the building (time per step, questions about the old code, red checks, files changed outside the feature's folder). The app only logs events, each with its time; it calculates nothing and is not intelligent about it (owner, 2026-12-27; D-205). How long something took is worked out afterwards, outside the app, from the log the owner copies.
- What the decision looks at: whether the feature came without changes to existing files, whether anything of the old patterns came back, how large the wiring is, and what it cost.
- Decisions, event model, formats and those specs that speak only of behaviour hold either way.

## What the way taught us

Written down on 2026-12-29 at the owner's request. It is about the plan above, tried on 2026-12-27 and given up on 2026-12-28 (`claude/new-core-trial`), and about Export, built since on `claude/export-with-fluxor` (draft #100, not merged). The architecture itself was not what failed.

Why the plan of a new core did not hold:

- **It carried over the structure, not the behaviour.** The step "what the old code does reaches them as scenarios" stood in the plan and was given to nobody. So decisions and specs got lost, although they were what to build on (owner, 2026-12-28).
- **Keeping the old code out of sight also hid what it had learned.** Agents copy what they see; the specs and the architecture rules guard against that better than a blindfold.
- **Everyone checked against the plan, nobody against all the decisions that apply.** The plan named seven of them; the many others for the same screen came to light only when the trial was laid beside them.
- **Two features and a new core were too much at once,** and the owner saw the result too late.

What replaced it, and holds so far:

- **Specs and decisions stay, only the code behind them goes** (owner, 2026-12-28). The feature is rebuilt inside the running app, in small pieces, each with its specs green, and the owner tries it in a preview.
- **Small slices** (owner, 2026-12-30): build a small one, step back, look at what was learned, then take the next small step, guided by the product vision and the quality goals. A whole feature may be too big to get good code out of it.
- **Missing specs come first,** written against the old code; otherwise what no spec covers disappears unnoticed.
- **The first feature has to do something.** The app log only listens; it is the easy result of the architecture, not its driver (owner, 2026-12-28). Export is small and changes no thoughts; Import, with the saga, comes later.
- **Fluxor from the first piece** (owner, 2026-12-28). The first plan for Export (`claude/export-on-its-own`) left it out and drifted away from this draft.
- **What several features use is never changed for one of them:** the new stands beside the old, in a pull request of its own, until the old is gone. The check knows no exception (owner, 2026-12-28); it starts once it is on `main`, so it has not proved itself yet.
- **A red spec or architecture rule is a finding about our code** (owner, 2026-12-29; `AGENTS.md` section 4).

Where this draft and what is built differ, as of 2026-12-29:

- **"Delete its folder and its line, and everything else still builds" does not hold to the letter.** The stored event of an export stays in Export's folder in the Domain (ADR-054; owner, 2026-12-29), and stored events are read for good. Without the folders in the client and with that one kept, the app builds and runs; the tutorial then still teaches Export. Four architecture rules turn red (`docs/design/2026-12-28-export-with-fluxor-e.md` on that branch), and each says that Export is not yet a feature that stands alone:
  - `FeatureRules`: Export still knows Outline and Formatting.
  - `FeatureNameRules`: `Projection`, `OutlineCommands` and `TreeLines` still name Export, because of the stored event.
  - `MakerRules`: what only Export's own types may make stands in a list for all features, so a feature is more than its folder and its line.
  - `FeatureChangeRules`: tests of the shared formats still lie in Export's folders.
- **"... and passes its specs" is not reached yet.** Scenarios of other features still need Export, and an invented next feature turned the menu's scenarios and one architecture rule red: the forms for a menu entry lie in the outline's folder. What that says about our structure is being worked out.
- **The pile of pages was tried** ([report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-pile/docs/spikes/2026-12-27-pile.md)): it fits, and its first part lists what bent or broke, on a real phone too. The points under "Open", and what the text above calls not tried, are older than that report. A mark while switching to another app is weighed with "Tags" (`docs/plan/next-work.md`).

## Rejected

The layered proposal of 2026-12-26 with a shared layer under the features (branch `claude/target-architecture`): it turns the perpendicular axis into a layer (owner, 2026-12-26).

## Open

Only what the architecture needs. Questions on behaviour come up when their feature is built.

To try out:

- While the user is ticking nothing is written, and a mark waits until the title is finished: both as described above, without the line knowing multi-select.
- The pile of pages per pane: Focus from the map and a map from inside a Focus, and that pile and History do not keep the same thing twice.

To settle, since the outline is a feature:

- "History" is Back in this draft and the past of an item in D-85.

Known, and to be kept in mind:

- The keyboard lands in a wrong row when two mistakes meet: a pane is told it is active before the outline has taken the event, and a node reports a keyboard it was told to take. Rule: tell after the event, and report only what the user did.
- "End the writing, then do it" cannot be said in one go: the end is worked out in a listener, so the second event overtakes it.
- Not tried: a phone, the on-screen keyboard, other browsers, the device's own Back button, undo, a reload with an open line.

To measure:

- The split row on a phone with about 3,000 items. The split stays (owner, 2026-12-27); at 10,000 items it costs memory and time on opening (report of the frame, table 1).
- Measured 2027-01-02 (ADR-104; against PF5: "Left by the sheet of Export" in `docs/plan/next-work.md`): the download of the real app with Fluxor and AOT, only to know where it stands against the budget (PF5). It does not reopen the choice of Fluxor (owner, 2026-12-27): the growth is small ([spike report](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/spike-app-store/docs/spikes/2026-12-26-app-store.md), table 2), and what it brings is worth it.

To settle in the ADRs, without a spike:

- Undo is worked out from the event log (ADR-059), so a command may read the log as well as the tree.
- The log listens; the features that are not rebuilt yet still hand over their lines (`AGENTS.md` section 4b), and `LogLineRules` on `main` knows only that way until the first command is built the new way.
- When a component may use several states: a row needs the tree and what is collapsed. Answered 2027-01-02 by ADR-111: never two Fluxor states; the tree is none, so a row may use both.
- Node is how an item appears where it is shown (owner, 2026-12-27); ADR-063 says "in the tree".
- Collapsed is kept per view; ADR-013 names it per tree only.
- A view says more than its rows: where a new line goes when it shows none, and that collapsed items open.
- How a component is marked that needs no state but does something in the browser, such as the note editor. Answered 2027-01-02 by ADR-111: it carries no marker, so it is dumb. How the note editor keeps to that is looked at when Focus is rebuilt (`FocusPage` is in `eng/client-breaches.txt`).
- The names. Selected is the one item the user is on (D-91), ticked are the several chosen ones (D-88); VS Code's "focused" and "selected" would clash with Focus and D-91 (owner, 2026-12-27). Overlays is decided (owner, 2026-12-27). App store, app state and display are working titles; skill (ADR-105) and app event (owner, 2027-01-02, ADR-110) are decided.
