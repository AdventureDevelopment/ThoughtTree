# The line being written, four ways to wire it, 2026-12-26

## TL;DR

One line, one component and no circle work in all four variants: 26 scenarios each without a browser, 15 each in Chromium. **The variants differ less than expected, because what makes the tangle is not the wiring.** Once the line's rules are a pure value and what differs between outline, Capture and Focus is data, "one direction" (B) is the smallest, and inversion (A) adds eight one-to-one contracts without removing a dependency anybody has. **Three things break whatever the wiring:** the tree has to show what is not saved yet; a field whose row moves in the page loses the keyboard, which looks like leaving it; "somebody writes" is not enough, one has to say whether the new line stands instead of or over the old one.

Code: `spikes/active-line/`. Picture: "The active line" in `docs/reviews/2026-12-26-client-architecture-draft.md` on `claude/docs-2026-12-25b`. Earlier spike: `docs/spikes/2026-12-26-contributions.md`.

## The variants

What all share: the line is a value (`Line`: item, text, place, where it stood before) with one function, "after this key, this line and these tree events". Outline, Capture and Focus differ in four answers: what Enter means, what Escape means, whether the line may move, and which item it cannot leave.

- **A, inversion:** outline, Capture and Focus each own a contract for what they need, the line owns one for its owner; six adapters at the start of the app join them.
- **B, one direction:** the open lines are one state; the three know it, it knows none of them.
- **C, shared code:** each keeps a line in its own state and hears every event of the app.
- **D, a drafted tree** (my addition): as B, but the line is put into a copy of the tree that is only for showing, so the outline draws rows and works out no gap. From outliners and block editors, where a new line is a node of the document at once (Workflowy, ProseMirror; from memory, not looked up); `PreparedBranch` in the import works beside the tree in a similar way.

Table 1. Lines without blank lines, single braces, comments and `using`. "One to one": interfaces, events and place names with exactly one sender and one receiver between two parts, counted by hand.

| | A inversion | B one direction | C shared code | D drafted tree |
| --- | --- | --- | --- | --- |
| Scenarios passed (of 26 / browser, of 15) | 26 / 15 | 26 / 15 | 26 / 15 | 26 / 15 |
| Lines, logic | 208 | 143 | 184 | 158 |
| Lines, components | 64 | 55 | 61 | 55 |
| One to one, of its own | 8: three gap contracts, two Capture events, three place names | 0 | 0; "writing over ended" has one sender and two that act on it | 0 |
| One to one, in what all share | `IHome`, `IWriter` | `IHome`, `IWriter` | `IHome` | `IHome`, `IWriter` |
| Files from tap to saved event | 13 | 8 | 8 | 8 |
| Of these, where the reader has to look up who is behind a contract | 2 | 0 | 0 | 0 |
| A typed letter draws | the field | the field | the field's row | the field |
| A fourth place to write in needs | contract, adapter, owner, place name | one opener name and four answers | state, event, keeper and listener of its own | as B |

D's lines contain its own way of making rows; B's gap arithmetic is in the shared `Rows.cs`, which D does not use. Taken together, B and D are about the same size.

## Who knows whom

From the compiled code (`Tests/Dependencies.cs`; a circle fails the test). On the arrow: the types known. All four also know the shared tree, rows and line.

**A**

```mermaid
flowchart LR
    Start -->|CaptureDisplay<br/>CaptureLineBegan<br/>CaptureLineEnded<br/>ICaptureGap| Capture
    Start -->|ILineOwner<br/>OwnerName<br/>LinesState<br/>OpenedLine<br/>OpenLine| Lines
    Start -->|IHeadingField| Focus
    Start -->|IOutlineGap| Outline
```

**B** (D is the same, plus `DraftedRows` from Outline and Capture to Lines)

```mermaid
flowchart LR
    Capture -->|LinesState<br/>Opener<br/>OpenedLine<br/>OpenLine<br/>LinesChanged| Lines
    Focus -->|LinesState<br/>Opener<br/>OpenedLine<br/>OpenLine| Lines
    Outline -->|LinesState<br/>Opener<br/>OpenedLine<br/>OpenLine| Lines
```

**C**

```mermaid
flowchart LR
    Capture -->|HeldLine<br/>LineWriting<br/>WritingBegan<br/>WritingOverEnded| Writing
    Focus -->|HeldLine<br/>LineWriting<br/>WritingBegan| Writing
    Outline -->|HeldLine<br/>LineWriting<br/>WritingBegan| Writing
```

## The questions

**How is the tangle avoided?** By what the line does not know, not by contracts. It never asks who opened it; the opener hands over four answers and a name that the line only compares. In B that is enough. In A the start of the app has to know all of it instead.

**Does "what finishing means" need a strategy?** Not for titles. Finishing is the same everywhere: an item the tree does not have is created, one it has is renamed if the text changed. A strategy with methods also cannot survive a reload; A had to find its owners again by name.

**Does the outline have to know that somebody is writing?** No, only the gap: in A it knows nothing else, and all scenarios pass. But it must know *its own* gap. When it took any line for its own, the title of the Focus and the line of Capture turned up as extra rows. Focus needs one thing more: whether its title is being written, or the page disappears under the writer when the item is archived elsewhere.

**Is the outline a feature or the core?** In all four variants nothing knows the outline, so here it is a feature like Capture and Focus. The core is smaller: the tree, the line and the function that turns a tree and a gap into rows, which Capture uses too. Commands such as "Add here" from a menu were not built and could change this.

## What breaks

**In every variant**

1. **The tree has to show what is not saved yet.** With events in the tree only once they are saved, as in the earlier spike, exactly two scenarios fail, in all four variants: typing on during a slow save, and a failed save. The next line has nothing to stand under. Here the tree shows an event at once, marks its row, keeps it across a reload and sends it again with the next write. The line then has no "being saved" at all. This changes two sentences of the picture (a command saves first; a failed save keeps the draft) and has to be held against ADR-088: the draft goes away before the save is complete, and the list of unsaved events takes over its job.
2. **A field that moves in the page loses the keyboard.** Backspace past the rows below, or the item archived elsewhere: Blazor moves the row, the browser takes the keyboard away, and that arrives as "left the field", so the line was saved and closed. No test without a browser notices. The list of rows now gives a gap that passes other rows a new row and field. `main` does this per move of its own (`NodeKey.OfMovedLine`), which from reading does not cover a move by another device.
3. **"Somebody is writing" is too little.** A row opened while a heading is written ends the heading; Capture opened over it does not. "Instead" and "over" had to become words of their own. Without them only the browser's report that the field was left keeps two lines from being open.
4. **The Capture button must not take the keyboard**, or the title below is finished before Capture opens and there is nothing to go back to. Because the field below stays in the page, the caret is where it was without anybody storing it.
5. **Sheets that wait and Capture:** the Capture sheet is open as long as it has a line and is not one of the waiting sheets, so it does not hide itself. An open point of the draft is answered that way.

**Special to one variant**

- **A:** Capture's list needs "a line began" and "ended", two events only it hears. The notice that a gap changed has no place in the contract; the outline asks again after every event.
- **B:** none of the scenarios. Returning from Capture is a stack of lines.
- **C:** the same listener three times, and one line at a time is held up only by an event each opener must remember to send; when the outline did not send it, two titles were open. The outline's component runs through its list for every letter, though only one row is drawn.
- **D:** my first version lost the line from the screen when the Focus changed under it, because it asked whether the tree shows the place, not whether the view does.

**The note of the Focus, on paper:** the component and the keeping would fit, the value does not. Enter is a letter there, `## ` creates an item (D-155), and finishing writes another event. That is the one place where "what finishing means" would earn a contract; or the note is a second kind of draft beside the line.

## My opinion

B. It is the smallest, the way from tap to event has no lookup, and a fourth place to write in costs least. Inversion earns its price where a second implementer is in sight; here each contract has one. D is worth another look if other things should be shown before they are true, such as a drag.

## Not tried

The return from the background with the keyboard closed (D-94), and the on-screen keyboard at all; Firefox, Safari, a phone, a screen reader; two panes; collapsed items, so also a line that nests into one; where the keyboard goes when writing ends; search and tags as views; Tab and the toolbar; undo, also of a move and a title together (D-26); a reload while Capture is open (its earlier lines would be missing from the sheet, from reading); an item both unsaved and changed elsewhere; the real tree and the real store. The browser test imitates "the page is hidden" with the browser's event.

This container had SDK 11.0.100 and `global.json` asks for 11.0.101; I installed that one here.
