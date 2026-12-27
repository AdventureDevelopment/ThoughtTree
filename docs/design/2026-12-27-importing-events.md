# Design note: importing events and writing titles, in a new core

- Sources: `docs/reviews/2026-12-26-client-architecture-draft.md`; ADR-002, 007, 016, 019, 027, 053, 054; ADR-103, 104 (Proposed).
- UX decisions, current: D-91, D-93, D-94, D-100, D-204. A sketch comes first (ADR-064).
- Behaviour: write titles, Enter starts the next; pick a file of events, see what would come in, take it in.
- Left out: nesting (D-2, D-3), collapsing, notes, undo, messages, log.

## Projects

- `ThoughtTree.Client.Next.App` (A): plain C#; knows Domain and Fluxor.
- `ThoughtTree.Client.Next` (R): Razor; knows (A), Fluxor, not Domain.

Neither knows the old client. Each has a spec project.

**`Core/`**, which features may know:

- `ITreeLog` (A): where events are kept.
- `TreeStore`, `TreeChanged` (A): adds events, tells the new tree.
- `ITreeCommand` (A): what features change the tree with.
- `Line`, `LineState`, `LineListener` (A), `ActiveLine.razor`, `TextField.razor` (R): the active line; the opener's five answers wait for a second opener.
- `IEntry` (A), `FilledPlace.razor` (R): what fills a place.

**`Parts/Overlays/`**, for the waiting sheet: `OverlaysState`, `OverlaysDisplay` (A), `SheetFrame.razor` (R).

**`Outline/`**, feature 1: `OutlineState` (selected item), `OutlineDisplay` (rows, gap for the new line) (A); `OutlinePart.razor` (smart), `Row.razor` (dumb), `OutlineEntry` (R).

**`Import/`**, feature 2: `EventFile`, `ImportState`, `ImportSaga`, `TakeIn`, `ImportDisplay`, `IChosenFile` (A); `ImportButton.razor`, `ImportSheet.razor` (smart), `ImportEntry` (R).

`Features.cs` (R) lists the features.

## From tap to tree

Writing:

1. The first tap selects, the second opens the line (D-91). Letters change only `LineState`.
2. Enter: `LineListener` hands the store `item.created`, or `item.title-changed` if the text changed since opening. A new line opens below (D-93).
3. The store puts out `TreeChanged`; `OutlineDisplay` works out the rows.

Importing:

1. `ImportButton`, a native file field, opens the picker inside the tap: `FileChosen`.
2. `ImportState` becomes Reading, with a run number. `ImportSaga` reads; `EventFile` turns lines into events through Domain's `OutlineCommands`.
3. `FileRead` makes it Ready; `FileRefused` names the unreadable line, and nothing comes in.
4. The saga puts out "a sheet arrived, called import". `ImportDisplay` compares file and log: new thoughts, other changes, already known, not understood yet (tags, links, whys; kept).
5. The button starts `TakeIn`: it adds what the log lacks, in one step.

`EventFile` fills gaps. No line names a sibling: items go last under their parent. Five lines go back in time; the clock doesn't (`HybridClock.Next`). Ids: card 5.

**A file arrives while somebody writes.** Tapping the button leaves the field and saves the title (D-94). If another title is open once the file is read, the sheet waits for it.

## Order tests the pattern

Core; Outline, the riskiest on a phone; Overlays; Import, with only its own files and one line in `Features.cs`. If Import must change a file of Outline or Core, the pattern failed. Import's pull request gets its own note (ADR-100). A third, Archive, would add `Archive/` and one line, after a menu part.

## The check

`FeatureChangeRules` compares the branch with `main`, in these projects and their specs:

- **Feature:** touches one feature's folders and `Features.cs`; any other change fails.
- **Core:** adds no file to a feature, leaves `Features.cs` alone, and says in a new line of `eng/core-changes.txt`, which the owner approves, what the core lacked.

So texts, test ids and styles live with the feature, against "one `app.css`" (`AGENTS.md`).

## Meeting place

Needs: `ITreeLog` (read, add, hear of others' events), new ids, device id, `TimeProvider`. Gives: one component, one registration call.

## State and signs

- State: import None, Reading, Ready or Refused; at most one line open, one item selected. Computed: rows, counts, waiting.
- Types that change: `Program`. Warning signs: none.
- Alternative: Import first; needs a throwaway display.

## Scenarios

Writing: the second tap opens the title (D-91); Enter saves and starts the next (D-93); the keyboard stays; an empty new line disappears (D-100); Escape brings the title back; leaving saves (D-94).

Importing: thoughts arrive in the file's order; a grown file brings only new lines; what isn't understood is kept and counted; time and author stay; a known line that differs refuses the file (INV-13); files with equal short names stay apart; closing the sheet changes nothing (D-204).

Both: a sheet waits while somebody writes; either feature can be taken off.

## Only a phone shows

In Chrome and Firefox for Android:

1. Tap a title twice: keyboard open?
2. Write five thoughts with Enter: keyboard stays, no letter lost?
3. Enter on a half-suggested word: one word, one line?
4. Write in the lowest row: visible?
5. Pick a file while writing: title saved?

## Not answered

Storing, failed saves, encryption, large trees, Back, the line in Focus and Capture, reading kept tags later.

## Decisions for the owner

1. **Projects (ADR-054 allows six).** (a) Two: the compiler keeps screen and Domain apart; more to maintain. (b) One: smaller; only a test guards that border. (c) Old projects: no ADR change; builders see old code.
2. **Where it lives.** (a) Own screen, own tree: the meeting place is a way in and one call; you try both features; the join stays untested. (b) Wired into the old screen: you try it in daily use; needs adapters for tree, selection, keyboard; faults harder to place.
3. **Unencrypted, unsigned file (ADR-019 silent; ADR-006 wants `ISyncTransport`; signing decided 2026-11-28).** (a) Preview only, nothing stored: ADR before storing. (b) ADR now: clear, but ahead of the identity ADR. (c) Encrypted files only: no trial now. Risk in (a), (b): a file can claim any author and time.
4. **Domain lacks written time, author, why, unknown types.** (a) Keep each line beside its event in the new core: Domain unchanged; the tree doesn't show them. (b) Add them to Domain: usable everywhere; shapes fixed before their ADRs.
5. **The files lack event ids and share item names.** (a) Derive ids from first line and line number: files stay; a changed first line makes everything new. (b) Write ids into the files: sturdier; rewrites append-only files.
6. **Opening a title.** (a) Second tap (D-91). (b) First tap: faster; keyboard by accident, D-91 changes.
