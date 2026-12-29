# Design note: "Open the report", the first button in a message

- Sources: owner, 2026-12-29 ("yes, put the button in the plan as last step"); after [message ids](2026-12-29-message-ids.md), which stands without it. ADR-033, 041, 051, 064. Measured on d0974fc.
- UX decisions: D-180 (6) asks for the button; D-204 (7) names the message; D-70 and D-74 say how a link to a thought opens; D-128 (messages at the top), current. **D-204 (7) gets a sentence** once the owner decides.
- **Open for the owner:** does it wait until Import is rebuilt? Today's import message does not say which report; Import itself has to change for it. The steps fit both answers.
- Behaviour: after an import that left something out, the message offers "Open the report". Undo is not part of this.

## How it works

- **Import adds a command to its message**, for the one report of this import, not for the selected thought. Its form is a menu command's: name, look, availability.
- **The message area runs it.** It knows neither the command nor Import: it asks for the look by the command's name, as the menu does, and gives the command on.
- **Tapping is a user action:** the message goes, and the log writes `user.import.open-report`.
- The command is not registered for the item menu, or it would show there for every thought.

## Proposals, each for the owner

**1. What "open" does: like a link to the report.** It opens in Focus, to be read, at its start; Back returns to where the user was. That is what `item:` links do already (D-70, D-74). The item menu's Focus would open it ready to write, with the keyboard up (D-202), wrong for reading. The sketches do not decide it: `import-export.html` shows the button only, `export-import-first-step.html` the report in Focus. Showing it in the outline would expand the copy that D-204 (3) keeps collapsed.

**2. Archived or moved.** The command keeps the report's id, so a moved report is found. An archived one gives no button. Today each takes the message away anyway; it matters with sync.

**3. How long it stays.** Today a message disappears after **4 seconds** (`--message-time`) and lets touches through. Too short to reach a button by keyboard or screen reader (WCAG 2.2.1, ADR-033). Proposed: a message with a button stays until the next action, and the others keep their 4 seconds. The cost: it covers the top of the outline until then.

**4. Keyboard and screen reader.**
- The keyboard stays with the line (D-204); nothing moves to the message by itself. Tab reaches the button, Enter or Space runs it. When the message goes, the keyboard returns to the line.
- `role="status"` reads the words, not reliably that there is a button. So the button stands beside the region, not inside it, and the region's text ends with its words: "Imported 3 thoughts into ‘Ideas’. Open the report". [ASSUMPTION: to try with VoiceOver and TalkBack.]
- The button is never the only way: the report is an ordinary thought.

## A new sketch comes first (ADR-064)

`import-export.html` shows a message at the bottom, with Undo, and is not drawn from the app's own markup. Messages moved to the top on 2026-12-08 (D-128). The new one shows: phone and tablet, light and dark; German, where it wraps; the keyboard on the button; a touch height of `--touch-target` (44 px), taller than today; what it covers.

## What changes

| Type | Change |
| --- | --- |
| `ResultMessage` | may carry one command; most have none |
| `OfferedInAMessage` (new) | a command and the thought it is for; needed because the message must name the thought itself |
| `ReportKept` | from two words to two cases; "in the branch" knows which thought the report is |
| `PreparedBranch` | says which thought it created last; that is the report |
| `OpenTheReport` (new, Import) | the command |
| `IPageWanted` (new, `General`) | "show this thought's page", as `ISheetWanted` for sheets |
| `MessageArea` | draws the button |

## Accepted scenarios

- **None on `main` reads "with an import report".** The words stand in one row of `WordingMessagesSpecs`, which only the export branch has: both texts lose their end. The id `imported-with-report` goes too.
- `D_204_The_message_says_that_a_report_was_kept` reads "1, InTheBranch", a scenario in `ImportingSpecs` "NoReport". Both stay word for word if `ReportKept` keeps these names when printed, without the id.
- The new sketch replaces frame 13a of the accepted one, which shows the old words.

## Import is still an old feature: is it harder?

- **Import now:** the message is made before the branch is in the tree, so the report's id has to come out of the branch. Small, but in old files. **When Import is rebuilt**, it makes its message itself and knows its report anyway.
- **Focus** is no part of its own yet. Only the outline page can open a page, because the browser's address must change with it. So the page has to listen for `IPageWanted`. This is the real work; Focus's rebuild will need it too.

## Steps, each green

1. Sketch. **Stop here:** the owner decides on points 1, 3 and 4.
2. A message may carry a command; the area draws it. Proved with a planted command.
3. A page can be asked for (`IPageWanted`), proved the same way. **Stop here:** nothing visible has changed, and no other message is touched.
4. Import adds its command, now or with its rebuild; D-204 (7), the tutorial check and screenshots follow.

## Rest of the template

- State: none new. Must not exist: a button without a look; the spec over all message types finds it.
- Events, stored formats: none.
- Guarding specs: `ShowingTheImportReportSpecs`, `ImportingSpecs`, `ReadingTheNoteSpecs`.
- Warning signs: measured once the ids are in.
- Alternative: a link in the message's text. Not chosen: no log line, no answer whether the report is there.
