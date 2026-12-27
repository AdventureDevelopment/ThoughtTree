# Design note: importing events and writing titles, in a new core

- Sources: `docs/reviews/2026-12-26-client-architecture-draft.md`; ADR-007, 016, 019, 054; ADR-103, 104 (Proposed).
- UX decisions, current: D-91, D-93, D-94, D-100, D-204. A sketch comes first (ADR-064).
- Behaviour: write titles; pick an events file, see what would come in, take it in.
- Left out: nesting (D-2, D-3), collapsing, notes, undo.

## Projects

- `ThoughtTree.Client.Next.App`: plain C#; knows Domain and Fluxor.
- `ThoughtTree.Client.Next`: `.razor` files, entries, `PageTimes`, `Features.cs`; knows `Next.App`, not Domain.

Neither knows the old client; each has specs.

**`Core/`**, which features may know: `ITreeLog`, `TreeStore`, `TreeChanged`, `ITreeCommand`, `IEntry`, `FilledPlace.razor`; the active line: `Line`, `LineState`, `LineListener`, `ActiveLine.razor`, `TextField.razor`. The opener's five answers wait for a second opener.

**`Parts/`**, which know no feature: `Overlays/`: `OverlaysState`, `OverlaysDisplay`, `SheetFrame.razor`; `Measuring/`: `Measurements`, `IPageTimes`, `PageTimes`, `MeasurementsView.razor`.

**`Outline/`**, feature 1: `OutlineState` (selected item), `OutlineDisplay` (rows, gap for the new line), `OutlinePart.razor` (smart), `Row.razor` (dumb), `OutlineEntry`.

**`Import/`**, feature 2: `EventFile`, `ImportState`, `ImportSaga`, `TakeIn`, `ImportDisplay`, `IChosenFile`, `ImportButton.razor`, `ImportSheet.razor` (smart), `ImportEntry`.

`Features.cs` lists features and parts.

## From tap to tree

Writing: the first tap selects, the second opens the line (D-91). Letters change only `LineState`. On Enter, `LineListener` hands the store `item.created`, or `item.title-changed` if the text changed since opening; a new line opens below (D-93). `TreeChanged` follows; `OutlineDisplay` works out the rows.

Importing:

1. `ImportButton`, a native file field, opens the picker inside the tap; `FileChosen` follows. `ImportState` becomes Reading, with a run number. `ImportSaga` reads; `EventFile` makes events through Domain's `OutlineCommands`. Then `FileRead` (Ready), or `FileRefused` with the unreadable line.
2. The saga puts out "a sheet arrived". `ImportDisplay` compares file and log: new thoughts, other changes, already known, not understood (tags, links, whys; kept).
3. `TakeIn` adds what the log lacks, in one step.

Lines name no sibling: items go last under their parent. Five go back in time; the clock doesn't (`HybridClock.Next`).

**A file arrives while somebody writes.** The tap on the button saves the title (D-94). If another is open once the file is read, the sheet waits for it.

## Order tests the pattern

Core; Measuring; Outline; Overlays; Import, with only its own files and one line in `Features.cs`. If it must change another file, the pattern failed. A third, Archive, would add `Archive/` and one line, after a menu part.

## The check

`FeatureChangeRules` compares these projects and their specs with `main`:

- **Feature:** touches one feature's folders and `Features.cs`; any other change fails.
- **Core:** adds no file to a feature, no feature to `Features.cs`, and says in `eng/core-changes.txt`, which the owner approves, what was missing.

So texts, test ids and styles live with the feature, against "one `app.css`" (`AGENTS.md`).

## Measured

**On the phone.** Measuring, a part, hears every event through Fluxor; nobody calls it. It lists event names, times, and numbers of events and thoughts, to copy (ADR-051).

- Tap to open title, letter, Enter, drawing after taking in: a page listener notes the tap or key; the browser's next picture counts as drawn.
- Reading: `FileChosen` to `FileRead`. Taking in: `TakeIn` to `TreeChanged`. Standstill: a timer comes late.
- Not visible from outside: comparing without drawing the sheet, the keyboard's arrival, the screen itself.
- First its own cost, on against off.

**While building**, the worker's report says per step: time, questions about the old client, red checks and why, files changed outside the folder.

## Meeting place

Needs: `ITreeLog` (read, add, hear of others' events), new ids, device id, `TimeProvider`. Gives: one component, one registration call.

## State and signs

State: import None, Reading, Ready or Refused; at most one line open, one item selected. Types that change: `Program`; no warning signs. Not chosen: Import first, with a throwaway display.

## Scenarios

Writing: the second tap opens the title (D-91); Enter saves and starts the next (D-93); the keyboard stays; an empty new line disappears (D-100); Escape brings the title back; leaving saves (D-94).

Importing: thoughts arrive in the file's order; a grown file brings only new lines; what isn't understood is kept and counted; time and author stay; a known line that differs refuses the file (INV-13); equal short names stay apart; closing the sheet changes nothing (D-204).

Both: a sheet waits while somebody writes; any feature or Measuring can come off.

## Only a phone shows (Chrome, Firefox for Android)

1. Second tap on a title: keyboard open?
2. Five thoughts with Enter: keyboard stays, no letter lost?
3. Enter on a half-suggested word: one word, one line?
4. Lowest row while writing: visible?
5. Pick a file while writing: title saved?

## Not answered

Storing, encryption, large trees, Back, Focus, Capture, reading kept tags later.

## Decisions for the owner

1. **Projects (ADR-054 allows six).** (a) Two: the compiler keeps screen and Domain apart; more to maintain. (b) One: smaller; only a test guards that border. (c) Old projects: no ADR change; builders see old code.
2. **Where it lives.** (a) Own screen, own tree: the meeting place is a way in and one call; you try both features; the join stays untested. (b) Wired into the old screen: daily use; adapters for tree, selection, keyboard; faults harder to place.
3. **Unencrypted, unsigned file (ADR-019 silent; ADR-006 wants `ISyncTransport`; signing decided 2026-11-28).** (a) Preview only, nothing stored: ADR before storing. (b) ADR now: clear, ahead of the identity ADR. (c) Encrypted files only: no trial now. Risk in (a), (b): a file can claim any author and time.
4. **Domain lacks written time, author, why, unknown types.** (a) Keep each line beside its event in the new core: Domain unchanged; the tree doesn't show them. (b) Add them to Domain: usable everywhere; shapes fixed before their ADRs.
5. **The files lack event ids and share item names.** (a) Derive ids from first line and line number: files stay; a changed first line makes everything new. (b) Write ids into the files: sturdier; rewrites append-only files.
6. **Opening a title.** (a) Second tap (D-91). (b) First tap: faster; keyboard by accident, D-91 changes.
