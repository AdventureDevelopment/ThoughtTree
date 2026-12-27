# Design note: importing events and writing titles, in a new core

- Sources: `docs/reviews/2026-12-26-client-architecture-draft.md`; ADR-007, 016, 019, 054; ADR-103, 104 (Proposed).
- UX decisions, current: D-91, D-93, D-94, D-100, D-204. Sketch first (ADR-064).
- Behaviour: write titles; pick an events file, see what's new, take it in.

## Projects

- `ThoughtTree.Client.Next.App`: plain C#; knows Domain and Fluxor.
- `ThoughtTree.Client.Next`: `.razor` files, entries, `PageTimes`, `Features.cs`; knows `Next.App`, not Domain.

Neither knows the old client.

**`Core/`**, open to features: `IOpenTree`, `TreeListener`, `TreeChanged`, `ITreeCommand`, `IEntry`, `FilledPlace.razor`; active line: `Line`, `LineState`, `LineListener`, `ActiveLine.razor`, `TextField.razor`.

**`Parts/`**, knowing no feature: `Overlays/`: `OverlaysState`, `OverlaysDisplay`, `SheetFrame.razor`; `Measuring/`: `Measurements`, `IPageTimes`, `PageTimes`, `MeasurementsView.razor`.

**`Outline/`**, feature 1: `OutlineState`, `OutlineDisplay`, `OutlinePart.razor` (smart), `Row.razor` (dumb), `OutlineEntry`.

**`Import/`**, feature 2: `EventFile`, `ImportState`, `ImportSaga`, `TakeIn`, `ImportDisplay`, `IChosenFile`, `ImportButton.razor`, `ImportSheet.razor` (smart), `ImportEntry`.

## From tap to tree

Writing: the first tap selects, the second opens the line and sets the focus inside that tap (D-91). Letters change `LineState`. On Enter, `LineListener` sends `item.created` or `item.title-changed`, and a new line opens below (D-93). `OutlineDisplay` works out the rows.

Importing:

1. `ImportButton`, a native file field, puts out `FileChosen` (Reading). `ImportSaga` reads, `EventFile` makes events through Domain's `OutlineCommands`; then `FileRead` (Ready) or `FileRefused` with the unreadable line.
2. The saga says "a sheet arrived". `ImportDisplay` compares with the lines taken in before: new, known, not understood (tags, links, whys).
3. `TakeIn` adds the new events in one step; `ImportState` keeps every line, understood or not.

Lines name no sibling: items go last. Five go back in time; the clock doesn't (`HybridClock.Next`).

**A file arrives while somebody writes.** Tapping the button saves the title (D-94). If another is open when the file is read, the sheet waits.

## Order tests the pattern

Core; Measuring; Outline; Overlays; Import. If Import changes more than its folders and one line in `Features.cs`, the pattern failed. A third, Archive, needs the same, plus a menu part.

## The check

`FeatureChangeRules` compares these projects and their specs with `main`:

- **Feature:** touches one feature's folders and `Features.cs`, nothing else.
- **Core:** adds no feature file or feature line, and says in `eng/core-changes.txt`, approved by the owner, what was missing.

Texts, test ids and styles live with the feature, against "one `app.css`" (AGENTS.md).

## Measured

**On the phone.** Measuring hears every event through Fluxor; nobody calls it. It lists event names, times and amounts, to copy (ADR-051).

- Opening, letter, Enter, taking in: from the tap or key, noted by a page listener, to the next picture.
- Reading: `FileChosen` to `FileRead`. Taking in: `TakeIn` to `TreeChanged`. Standstill: a timer comes late.
- Not visible: comparing without drawing, the keyboard's arrival, the screen itself. Own cost first.

**While building**, reported per step: time, questions about the old client, red checks and why, files changed outside.

## Meeting place

The app gives, through `IOpenTree`: the tree as a value, "add these events", the next stamp, a new item id, "the tree changed". It alone owns the tree; the new part keeps no copy and gives a page, in previews only. A reload loses the tree and Import's lines.

## State and signs

State: import None, Reading, Ready or Refused, plus lines taken in; at most one line open, one item selected. Types that change: in six app files, signs measured with the wiring. Not chosen: Import first.

## Scenarios

Writing: a second tap opens the title, caret at the end (D-91); Enter saves and opens the next line, the keyboard stays (D-93); a line break counts as Enter; composed text is not lost or doubled; typing in the middle keeps the caret there; an empty new line disappears (D-100); Escape brings the title back; leaving or the background saves (D-94); an open line keeps text, place and keyboard when events come in; leaving the old outline saves its title.

Importing: thoughts keep the file's order; a grown file adds only new lines; what isn't understood is kept and counted, time and author too; a changed known line refuses the file (INV-13); equal short names stay apart; closing the sheet changes nothing (D-204); it waits while somebody writes. Any feature or Measuring can come off.

## Only a phone shows (Android: Chrome, Firefox; iPhone: Safari)

1. Second tap: keyboard open?
2. Five Enters: keyboard stays, no letter lost?
3. Enter on a half-suggested word: whole?
4. Lowest row: visible while writing?
5. Picking a file: title saved?

## Not answered

Storing, encryption, large trees, Back, undo, nesting (D-2, D-3), Focus, Capture, pasted lines.

## Decisions for the owner

1. **Projects (ADR-054 allows six).** (a) Two: fits the layer rules; more to maintain. (b) One: smaller; screens could reach Domain, against ADR-053. (c) Old projects: no ADR change; builders see old code.
2. **Where it lives.** (a) Own page, same tree: 20 lines in six files, tried; you compare old and new; the old screen stays untested. (b) Own page, own tree: files can't disturb the app's tree; the join stays untested. (c) In the old screen: daily use; about 25 files, 200–400 lines (guessed); two owners of the open line.
3. **Unencrypted, unsigned file (ADR-019 silent; ADR-006 wants `ISyncTransport`; signing decided).** (a) Preview only, nothing stored: ADR before storing. (b) ADR now: clear, ahead of the identity ADR. (c) Encrypted files only: no trial now. Risk in (a), (b): a file can claim any author and time; the largest clock stops the tree's.
4. **Domain lacks written time, author, why, unknown types.** (a) Import keeps the lines: Domain unchanged; the tree doesn't have them. (b) Domain gets them: usable everywhere; shapes fixed before their ADRs; the app log fails on them until changed.
5. **The files lack event ids and share item names.** New ids each time would double everything. (a) Derive ids from first line and line number: files stay; a changed first line makes everything new. (b) Write ids into the files: sturdier; rewrites append-only files.
6. **Opening a title.** (a) Second tap (D-91). (b) First tap: faster; accidental keyboard; changes D-91.
