# Design note: importing events and writing titles, in a new core

- Sources: `docs/reviews/2026-12-26-client-architecture-draft.md`; ADR-016, 019, 054, 103, 104.
- UX decisions, current: D-91, D-93, D-94, D-100, D-140, D-204, D-205. Sketch: `docs/ux/sketches/importing-events.html`.
- Behaviour: write titles; import an events file after seeing what's new.

## Decided for the trial

- Two new projects; own page with the app's tree and unencrypted files, in previews only.
- Import keeps what Domain lacks: written time, author, why, unknown kinds.
- Event ids come from the file's first line, the line's text and its occurrence; a changed line counts as new.
- The second tap opens a title (D-91); texts, styles and test ids live with the feature; ADR-103, 104 stay Proposed.

## Projects

- `ThoughtTree.Client.Next.App`: plain C#; knows Domain, Fluxor.
- `ThoughtTree.Client.Next`: components, `Adapters/`, `Features.cs`; knows `Next.App`, not Domain.

Neither knows the old client. The builder gets a solution filter without it, and `tokens.css`. Architecture rules by project name (interop, UI without Domain, threads) cover both.

**`Core/`**:

- `IOpenTree`, `TreeListener`, `TreeChanged` (events, new tree, own or arrived).
- `Line`, `LineState`, `LineListener`, `LineDisplay`, `ActiveLine.razor`, `TextField.razor`.
- `IPage` (background, back, drawn, keyboard opened), `IKeyboardFocus` (focus, caret).
- `UserEvent`, `AppEvent`: every event is one; `SheetArrived`, `SheetClosed`.
- `IFeature`: name, states, listeners, what fills which place (`FilledPlace.razor`).

**`Parts/`**: `Overlays/` (`OverlaysState`, `OverlaysDisplay`, `SheetFrame.razor`); `Log/` (`LogListener`, `LogText`, `IClipboard`, `LogButtons.razor`).

**`Outline/`**: `OutlineState`, `OutlineDisplay`, `OutlinePart.razor`, `Row.razor`, `OutlineFeature`. The draft's smart row shell comes once something decorates rows.

**`Import/`**: `EventFile`, `ImportState`, `ImportSaga`, `TakeIn`, `ImportDisplay`, `IChosenFile`, `ImportButton.razor`, `ImportSheet.razor`, `ImportFeature`.

**Several states, one display:** a display listens to events, reads its states once all have taken the event, and hands its smart component one finished value (`OutlineDisplay`: tree, selection, line; `OverlaysDisplay`: sheets, line).

## From tap to tree

Writing: the first tap selects, the second opens the line and sets the focus inside that tap. On Enter, `LineListener` adds `item.created` or `item.title-changed`; a new line opens below.

Importing:

1. `ImportButton`, a native file field, puts out `FileChosen`. `ImportSaga` fetches the text; `EventFile` only reads it, without BOM or carriage returns.
2. `ImportState` becomes Ready, or Refused with the unreadable line. The saga puts out `SheetArrived`; the sheet waits while a line is open.
3. `ImportDisplay` compares with the lines taken in before: new, known, not understood.
4. On confirming, `TakeIn` makes the events on the tree as it is, each item last under its parent. `ImportState` keeps every line.

Each file gets a run number. Closing the sheet cancels; late steps of older runs are ignored.

## Meeting place

`IOpenTree` gives the tree as a value, "add these events", a run of stamps, each after the last (else ids decide the order), item ids, "the tree changed". The app alone owns the tree. Today's app log stays untouched.

Someone else wires it, about 20 lines in six files: the tree's holder gets the door; the old screen takes the holder from outside, gaining no members; one registration; pages found in the second assembly; a reference in each old project. Leaving the old screen saves its title. Project rules change only on the trial branch.

## The log

`LogListener` writes one line per event, by itself: time, `user` or `app` (its kind), area (its folder), name, and of its details only numbers and enum values, never text; `DynamicallyAccessedMembers` on the two base types keeps the properties it reads through trimming and AOT. Users copy or clear the log.

Worked out outside the app: opening, letter and next line from `user.page.tapped`, `user.line.typed` and `user.line.enter-pressed` to `app.page.drawn`; reading from `user.import.file-chosen` to `app.import.file-read`; taking in from `user.import.confirmed` to `app.tree.tree-changed`; a standstill only as a late line after a tap.

The builder reports per step: time, questions about the old client, red checks, outside changes.

## Two pull requests, and the checks

Into a trial branch, not `main`: Core, Parts, Outline, checks; then Import alone.

- `FeatureReferenceRules`: features don't know each other; features and parts, the log included, don't either; the core knows none.
- `ComponentFetchRules`: a component without `FluxorComponent` fetches only its texts.
- `SliceRules`: a slice only calculates; it reaches no listener, tree or port.
- `FeatureChangeRules`: the branch check fetches the branch to compare with. A feature brings its folders and one line in `Features.cs`, nothing else under `src/`. A core change (`Parts/` included) adds no feature and says in `eng/core-changes.txt` what was missing. CODEOWNERS lists both files.

This only proves features with button and sheet. Archive first needs core changes, on their own: menu, message, "these items are meant", "is it available", a place for ⋯.

## State and signs

Import: None, Reading, Ready, Refused; plus lines taken in. At most one line open, one item selected. Nothing stored. Existing types change only in the wiring, which measures their signs. Not chosen: Import first.

## Scenarios

Writing: a second tap opens the title, caret at the end (D-91); Enter saves and opens the next line, the keyboard stays (D-93); a line break counts as Enter; composed text isn't lost or doubled; the caret stays when typing in the middle; an empty new line disappears (D-100); Escape restores the title, leaving or the background saves (D-94); an open line keeps text, place and keyboard when events come in.

Importing: thoughts keep the file's order; a grown file adds only new lines; what isn't understood is kept and counted; an unreadable line refuses the file; equal short names stay apart; closing the sheet changes nothing (D-204); it waits while somebody writes.

Any feature, or the log, can come off.

## Only a phone shows

Android (Chrome, Firefox), iPhone:

1. Second tap: keyboard open?
2. Five Enters: still open, nothing lost?
3. Enter on a half-suggested word: whole?
4. Lowest row: visible while writing?

## For the owner before anything is stored or goes to `main`

- The event format: id, clock and device the same everywhere (INV-13).
- Unencrypted, unsigned files (ADR-019, 006); ADR-054, 103, 104.
- AGENTS.md: "one `app.css`", and each feature handing over its log lines (4b); log names that differ from D-205.
