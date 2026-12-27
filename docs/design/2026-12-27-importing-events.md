# Design note: importing events and writing titles, in a new core

- Sources: `docs/reviews/2026-12-26-client-architecture-draft.md`; ADR-016, 019, 054, 103, 104.
- UX decisions, current: D-91, D-93, D-94, D-100, D-140, D-204, D-205. Sketch: `docs/ux/sketches/importing-events.html`.
- Behaviour: write titles; take in an events file after seeing what is new.

## Decided for the trial (coordinator)

- Two new projects.
- Own page with the app's tree and unencrypted files, both in previews only.
- Import keeps what Domain lacks: written time, author, why, unknown kinds.
- Event ids come from the file's first line, the line's text and its occurrence; a changed line comes in as new.
- The second tap opens a title (D-91).
- Texts, styles and test ids live with the feature.
- ADR-103, 104 stay Proposed.

## Projects

- `ThoughtTree.Client.Next.App`: plain C#; knows Domain and Fluxor.
- `ThoughtTree.Client.Next`: components, entries, `Adapters/`, `Features.cs`; knows `Next.App`, not Domain.

Neither knows the old client. The builder gets a solution filter without the old projects, and `tokens.css`. Architecture rules by project name (interop, UI without Domain, threads) cover both.

**`Core/`**, open to features:

- `IOpenTree`, `TreeListener`, `TreeChanged` (events, new tree, own or arrived).
- `Line`, `LineState`, `LineListener`, `LineDisplay`, `ActiveLine.razor`, `TextField.razor`.
- `SheetArrived`, `SheetClosed`: events others may hear.
- `IPage` (background and back, drawn, keyboard opened), `IKeyboardFocus` (focus, caret).
- `IEntry`: a name, states and listeners, what fills which place, and how its events read in the log. `FilledPlace.razor` draws a place.

**`Parts/`**, knowing no feature: `Overlays/` (`OverlaysState`, `OverlaysDisplay`, `SheetFrame.razor`); `Log/` (`LogListener`, `LogText`, `IClipboard`, `LogButtons.razor`).

**`Outline/`**: `OutlineState`, `OutlineDisplay`, `OutlinePart.razor`, `Row.razor`, `OutlineEntry`.

**`Import/`**: `EventFile`, `ImportState`, `ImportSaga`, `TakeIn`, `ImportDisplay`, `IChosenFile`, `ImportButton.razor`, `ImportSheet.razor`, `ImportEntry`.

**Several states, one display:** a display listens to events, reads its states once all have taken the event, and hands its smart component one finished value: `OutlineDisplay` from tree, selection and line, `OverlaysDisplay` from sheets and line.

## From tap to tree

Writing: the first tap selects, the second opens the line and sets the focus inside that tap. On Enter, `LineListener` adds `item.created` or `item.title-changed` through `IOpenTree`; a new line opens below.

Importing:

1. `ImportButton`, a native file field, puts out `FileChosen`. `ImportSaga` fetches the text; `EventFile` only reads it, without BOM and Windows line endings.
2. `ImportState` becomes Ready, or Refused with the unreadable line. The saga puts out `SheetArrived`; the sheet waits while a line is open.
3. `ImportDisplay` compares with the lines taken in before: new, known, not understood.
4. On the button, `TakeIn` makes the events on the tree as it is, each item last under its parent. `ImportState` keeps every line.

Each file gets a run number. Closing the sheet cancels; late steps of an older run are ignored.

## Meeting place

`IOpenTree` gives the tree as a value, "add these events", a run of stamps, each after the last (else the ids decide the order), new item ids, and "the tree changed". The app alone owns the tree. The new part writes nothing to today's app log.

Someone else wires it, six files, about 20 lines: the tree's holder gets the door; the old screen takes the holder from outside and gains no members; one registration at the start; pages found in the second assembly; a reference in each old project. Leaving the old screen saves its open title. ADR-054 stays; the project rules change on the trial branch only.

## The log

`LogListener` writes one line per event, as in D-205: time, `user.area.action` or `app.area.action`, plain details. It works out nothing. Users copy or clear it.

Worked out outside the app: opening from `user.page.tap`, a letter from `user.line.type`, the next line from `user.line.enter`, each to `app.page.drawn`; reading from `user.import.choose` to `app.import.read`; taking in from `user.import.take-in` to `app.tree.changed`; a standstill only as a tap whose next line comes late.

The builder reports per step: time, questions about the old client, red checks and why, files changed outside.

## Two pull requests, and the checks

Into a trial branch, not `main`: Core, Parts, Outline and the checks; then Import alone.

- `FeatureReferenceRules`: no feature knows another; core and parts know no feature.
- `FeatureChangeRules`: the branch check fetches the branch the trial compares with. A feature brings its folders and one line in `Features.cs`, nothing else under `src/`. A core change (`Parts/` included) adds no feature and says in `eng/core-changes.txt` what was missing. CODEOWNERS lists the rule and that file.

This only shows that a feature with button and sheet can be added. Archive needs core changes first, on their own: menu and message, "these items are meant", "is it available", a place for ⋯ in the row.

## State and signs

Import: None, Reading, Ready, Refused; plus lines taken in. At most one line open, one item selected. Nothing stored. Existing types change only in the wiring; it measures their signs. Not chosen: Import first.

## Scenarios

Writing: a second tap opens the title, caret at the end (D-91); Enter saves and opens the next line, the keyboard stays (D-93); a line break counts as Enter; composed text is neither lost nor doubled; the caret stays when typing in the middle; an empty new line disappears (D-100); Escape brings the title back; leaving or the background saves (D-94); an open line keeps text, place and keyboard when events come in.

Importing: thoughts keep the file's order; a grown file adds only new lines; what isn't understood is kept and counted; an unreadable line refuses the file; equal short names stay apart; closing the sheet changes nothing (D-204); it waits while somebody writes.

Any feature and the log can come off.

## Only a phone shows

Android (Chrome, Firefox), iPhone:

1. Second tap: keyboard open?
2. Five Enters: does it stay, nothing lost?
3. Enter on a half-suggested word: whole?
4. Lowest row: visible while writing?

## For the owner before anything is stored or goes to `main`

- The event format: id, clock and device the same on every device (INV-13).
- Unencrypted, unsigned files (ADR-019, 006).
- ADR-054, 103, 104.
- The rule "one `app.css`".
