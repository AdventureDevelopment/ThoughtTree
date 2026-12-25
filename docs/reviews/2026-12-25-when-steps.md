# When steps to adapt, 2026-12-25

Working list for the owner, on the branch `claude/when-steps-list`; the branch is not merged.

## TL;DR

- Read: all 798 scenarios of `tests/specify/**` on `main` (`609e0d1`), each by its title and its steps.
- To change: **82 scenarios in 32 files**.
- Group 1, preparation moves into Given: **35**.
- Group 2, one action over several taps gets one name: **47**.
- Group 3, the owner has to say: **41** more, in 24 files (16 of them not among the 32).
- Only texts change in 47 of the 82; code moves too in 35.
- Joined steps that are fine as they are: 47.

Per feature folder (group 1 / group 2 / group 3):

- Capture: 5 / 6 / 0
- Diagnostics: 2 / 1 / 1
- Export: 1 / 3 / 2
- Focus: 12 / 5 / 10
- Import: 0 / 3 / 21
- Outline: 15 / 29 / 7
- Clock, SpecHost and all Domain specs: none

Per project (groups 1 and 2 / group 3):

- Client.App.Specs: 47 / 25
- Client.Specs (browser): 35 / 16

Left out of all counts, because they are decided and carried out elsewhere: the seven app log steps at `AppLogScreenSpecs.cs` lines 25, 61, 88, 167, 196, 217 and `SwitchingTheLogSpecs.cs` line 21 (they are part of the 798 read).

**Two points to know first**

- "And is done" goes away in 19 steps of group 2. On 2026-12-05 the owner approved the opposite: every When step that ends the edit says "and is done", so that the text tells what the code does (S1 of `docs/reviews/2026-12-05-slice-1-outline.md`). The new sentence 2 replaces that for adding (its example shows it); this list reads it the same way for indenting, moving and renaming.
- 32 of the 41 unclear ones ask the same question: what happens to an action that comes **after** the titled step and only shows or completes its result ("and expands all")? Sentence 1 speaks only of what comes before.

## One large refactoring, or step by step

Facts for both:

- The 82 scenarios need about 120 new step texts. No title and no assertion changes in groups 1 and 2.
- `tests/specify/**` is protected: the owner reviews the latest push, and the pull request lists every changed spec of `main` with how it changed (AGENTS.md section 3).
- No check finds the old wording: `SpecHelperRules` knows only ", and the user" and ", and then".
- Where the When step changes, the class may no longer fit the rule "a command class holds the scenarios whose When step does that command": `LeavingFocusSpecs:77` would then focus, `AddingItemsSpecs:121` would press Escape. Card R1 of `docs/reviews/2026-12-25-app-log.md` asks about that rule and is open.

One large refactoring:

- One review of 32 files, up to 48 with group 3; the list in the description has 82 to 123 entries.
- 47 entries are one or two changed lines of text each; 35 need a look at the code of two steps.
- Afterwards all specs read alike, and new ones copy the right wording.
- Risk: in a review of this length a step whose code no longer does what its text says is easy to miss; the tests stay green either way.
- Risk: the branch conflicts with every open branch that touches the same files.
- It can be cut by feature folder or by group (texts only first); each part is then a review of its own.

Step by step, when someone works on a spec:

- Each review stays small, next to the feature that causes it.
- The feature's pull request then mixes new behaviour with reworded specs, and lists both.
- Both wordings stand side by side for an unknown time, and new specs may copy the old one.
- Files nobody works on keep the old wording: of the 32 files, 10 were changed by the last seven commits on `main` that touch specs, 22 were not.
- Someone has to notice the old wording each time; the list on this branch gets old as lines move.

Overlap with open branches (2026-12-25):

- `claude/swipes`: no spec changed yet, only docs. Its design note announces new specs, and names the specs in Focus and Outline as the guard, above all `DraggingScreenSpecs` (5 scenarios here). A refactoring before its build has no conflict with it; one at the same time does.
- `claude/review-app-log`: only its review file. Its findings S1, S2 and S6 will change or move specs in Diagnostics, where this list has `KeepingTheLogSpecs:37` and `:150`, `AppLogScreenSpecs:286` and, in group 3, `LoggingThePageSpecs:102`.
- `claude/docs-2026-12-25` (#96): AGENTS.md and docs, no spec.

## How to read the list

- `Class:line` is the line of the scenario's method.
- "Texts only": the code of the steps stays. "Code moves": a call moves from the When to the Given code, or a helper changes.
- In a scenario with several When steps, only the steps that change are shown.
- Given is shown only where it changes.

## Shared Given steps

Several scenarios get the same Given; a shared helper is possible:

- "The item 'Ideas' being edited as 'Thoughts'": `RenamingSpecs:13`, `RenamingSpecs:32`, `EditingSpecs:47`. `KeyboardNavigationSpecs:223` has this Given already.
- A note with a typed heading and the rest pasted below: `ReadingTheNoteScreenSpecs:32`, `:68`, `:217`. The same four calls stand in all three; one helper with the pasted text as its parameter.
- "Collapsed with Collapse all in More": `OutlineScreenshotSpecs:140`; `MoreScreenSpecs:43` has it already.
- The capture sheet with 'Call Anna' typed: `CaptureScreenshotSpecs:38`, `ClosingTheCaptureSheetSpecs:106`; `ClosingTheCaptureSheetSpecs:13` and `ClosingTheCaptureSheetScreenSpecs:14` have it already.

## Capture

### Capture, group 1: preparation moves into Given (5)

**The sheet shows only the items captured since it was opened in their order** (`CapturingSpecs:45`, code moves)
- Given now: the inbox with the child 'Old'
- Given new: the inbox with the child 'Old', and the capture sheet with 'First' captured
- When now: the user captures 'First', presses Enter and types 'Second'
- When new: the user types 'Second'

**Closing the sheet returns to the line that was edited** (`ClosingTheCaptureSheetSpecs:106`, code moves)
- Given now: the capture sheet opened while 'Ideas' was being edited
- Given new: the capture sheet opened while 'Ideas' was being edited, with 'Call Anna' typed
- When now: the user captures 'Call Anna' and closes the sheet
- When new: the user closes the sheet

**The capture sheet is saved as screenshots on phone and tablet in light and dark** (`CaptureScreenshotSpecs:13`, code moves)
- Given now: the app open on phone and tablet, in light and dark
- Given new: the app open on phone and tablet, in light and dark, and the capture sheet with 'Call Anna' captured
- When now: the user taps the capture button, captures 'Call Anna' and types 'Buy tickets'
- When new: the user types 'Buy tickets'

**The message after capturing is saved as screenshots on phone and tablet in light and dark** (`CaptureScreenshotSpecs:38`, code moves)
- Given now: the app open on phone and tablet, in light and dark, with messages shown for an hour
- Given new: the app open on phone and tablet, in light and dark, with messages shown for an hour, and the capture sheet with 'Call Anna' typed
- When now: the user captures 'Call Anna' and closes the sheet
- When new: the user closes the sheet

**On a Focus page the capture sheet stays open while the user types** (`CapturingScreenSpecs:157`, code moves)
- Given now: Focus on 'Ideas'
- Given new: Focus on 'Ideas' with the capture sheet open
- When now: the user taps the capture button and types 'Call Anna'
- When new: the user types 'Call Anna'

### Capture, group 2: one action gets one name (6)

**A captured item goes first inside the inbox** (`CapturingSpecs:30`, texts only)
- When now: the user captures 'New' and closes the sheet
- When new: the user captures 'New' with the capture sheet

**A space typed first in the sheet nests the line under the item captured before** (`CapturingSpecs:60`, texts only)
- When now: the user types a space first, then 'Tickets'
- When new: the user types 'Tickets' with a space first

**A captured item shows the mark of the outline** (`CapturingSpecs:75`, texts only)
- When now: the user captures 'Trip' and, nested under it, 'Tickets'
- When new: the user captures 'Trip' with 'Tickets' nested under it

**While a line is typed the capture button floats above the editing toolbar** (`CapturingScreenSpecs:27`, texts only)
- When now: the user taps Add here and types 'Ideas'
- When new: the user types 'Ideas' on a new line with Add here

**The capture button opens the sheet and closing it puts the items first into the inbox** (`CapturingScreenSpecs:43`, texts only)
- When now: the user types 'Call Anna', presses Enter and types 'Buy tickets'
- When new: the user writes 'Call Anna' and 'Buy tickets' on two lines

**A captured item is drawn with the mark of the outline and no check** (`CapturingScreenSpecs:133`, texts only)
- When now: the user types 'Call Anna' and presses Enter
- When new: the user captures 'Call Anna' with Enter

## Diagnostics

### Diagnostics, group 1: preparation moves into Given (2)

**After a loading that ended without being closed the next one says so** (`KeepingTheLogSpecs:37`, texts only)
- Given now: a preview in which an import was started
- Given new: a preview in which an import was started, and that the device ended
- When now: the device ends the app and it is loaded again
- When new: it is loaded again

**Where the browser stops keeping the log one line and the sheet say so** (`AppLogScreenSpecs:286`, code moves)
- Given now: a preview in a browser that no longer stores anything
- Given new: a preview in a browser that no longer stores anything, whose log was opened and closed once
- When now: the user opens the log a second time
- When new: the user opens the log again
- Note: the first opening and the closing are in the When code, though the text does not say so

### Diagnostics, group 2: one action gets one name (1)

**After a write that failed nothing more is written** (`KeepingTheLogSpecs:150`, texts only)
- When now: the page reports a turn, More is closed and a second passes
- When new: the user goes on working for a second
- Note: the turn of the device and closing More stay in the code only

## Export

### Export, group 1: preparation moves into Given (1)

**Choosing OPML downloads an OPML file** (`ExportingScreenSpecs:87`, code moves)
- Given now: the export of 'Draft' open on a phone, with the warning ticked
- Given new: the export of 'Draft' open on a phone, with the warning ticked and OPML chosen
- When now: the user chooses OPML and taps Export unencrypted
- When new: the user taps Export unencrypted

### Export, group 2: one action gets one name (3)

**The first export asks for a tick then downloads the file and names it** (`ExportingScreenSpecs:17`, texts only)
- When now: the user ticks the warning and taps Export unencrypted
- When new: the user exports 'Ideas' with the warning ticked

**The export works with the keyboard alone** (`ExportingScreenSpecs:114`, texts only)
- When now: the user opens the item menu with Shift+F10 and chooses Export, the entry above the last
- When new: the user chooses Export in the item menu with the keys
- When now: the user tabs past Close and the format, ticks with Space, tabs on and presses Enter
- When new: the user exports with the keys, the warning ticked
- Note: the names of the keys then stand only in the code

**On a small phone in landscape the whole sheet can be reached** (`ExportingScreenSpecs:149`, texts only)
- When now: the user ticks the warning and taps Export unencrypted at the sheet's end
- When new: the user exports from the sheet's end, the warning ticked

## Focus

### Focus, group 1: preparation moves into Given (12)

**The second toolbar row starts closed each time writing starts** (`FormattingTheNoteSpecs:307`, code moves)
- Given now: Focus on 'Ideas' while writing the note with the second toolbar row opened
- Given new: Focus on 'Ideas' with the second toolbar row opened and the note left
- When now: the user leaves the note and starts writing it again
- When new: the user starts writing the note again

**A note saved with Done keeps its lines after going back** (`LeavingFocusSpecs:77`, code moves)
- Given now: Focus on 'Ideas' with two lines typed in its note and Done tapped
- Given new: 'Ideas' with two lines typed in its note in Focus, Done tapped, and the outline shown again by going back
- When now: the user goes back and focuses 'Ideas' again
- When new: the user focuses 'Ideas' again

**Enter in the title saves it and ends writing** (`WritingTheTitleSpecs:12`, code moves)
- Given now: Focus on 'Ideas' with its title being written
- Given new: Focus on 'Ideas' with its title changed to 'Ideas and plans'
- When now: the user changes it to 'Ideas and plans' and presses Enter
- When new: the user presses Enter
- Note: `WriteTitle` gets text and Enter in one call; the call splits, or `Device` gets an Enter for the title

**An erased title keeps the item with an empty title** (`WritingTheTitleSpecs:53`, code moves)
- Given now: Focus on 'Ideas' with 'Draft' inside and its title being written
- Given new: Focus on 'Ideas' with 'Draft' inside and its title erased
- When now: the user erases the title and taps Done
- When new: the user taps Done

**Focus with its note is saved as screenshots on phone and tablet in light and dark** (`FocusScreenshotSpecs:38`, code moves)
- Given now: the app open on phone and tablet, in light and dark, with 'Ideas' and its children 'Draft' and 'Sketch' after the tutorial
- Given new: the app open on phone and tablet, in light and dark, with Focus on 'Ideas' and its children 'Draft' and 'Sketch' inside
- When now: the user focuses 'Ideas' and writes two lines in its note
- When new: the user writes two lines in its note

**Ctrl B and Ctrl I format the selected words and the toolbar shows them pressed** (`FormattingTheNoteScreenSpecs:14`, code moves)
- Given now: the app open on a phone with Focus on 'Ideas' and 'We keep what we connect' typed in its note
- Given new: the app open on a phone with Focus on 'Ideas', 'We keep what we connect' typed in its note and 'connect' selected with Shift and the arrow key
- When now: the user selects 'connect' with Shift and the arrow key and presses Ctrl+B
- When new: the user presses Ctrl+B

**Ctrl K turns the selected words into a web link** (`FormattingTheNoteScreenSpecs:50`, code moves)
- Given now: the app open on a phone with Focus on 'Ideas' and 'See the talk' typed in its note
- Given new: the app open on a phone with Focus on 'Ideas', 'See the talk' typed in its note and 'the talk' selected
- When now: the user selects 'the talk', presses Ctrl+K and types an address
- When new: the user links the words to an address with Ctrl+K
- Note: Ctrl+K and typing the address get one name

**Ctrl K on a selected address makes a link whose address stays visible off the cursor line** (`FormattingTheNoteScreenSpecs:77`, code moves)
- Given now: the app open on a phone with Focus on 'Ideas' and 'https://example.org' typed in its note
- Given new: the app open on a phone with Focus on 'Ideas', 'https://example.org' typed in its note and selected
- When now: the user selects the address and presses Ctrl+K
- When new: the user presses Ctrl+K
- When now: the user goes to the line's end, presses Enter and types 'Next'
- When new: the user writes 'Next' on a new line below

**The note reads with real headings lists and links for screen readers** (`ReadingTheNoteScreenSpecs:32`, code moves)
- Given now: the app open on a phone with Focus on 'Ideas'
- Given new: the app open on a phone with Focus on 'Ideas' and a heading, a nested list, a numbered list and a link written in its note
- When now: the user types a heading, pastes a nested list, a numbered list and a link below it, and taps Done
- When new: the user taps Done

**Screen readers reach the read note by swipe and by touch and never the hidden editor** (`ReadingTheNoteScreenSpecs:68`, code moves)
- Given now: the app open on a phone with Focus on 'Ideas'
- Given new: the app open on a phone with Focus on 'Ideas' and a heading and a list with a link written in its note
- When now: the user writes a heading and a list with a link, and taps Done
- When new: the user taps Done

**The reading view shows every kind of block and text format** (`ReadingTheNoteScreenSpecs:217`, code moves)
- Given now: the app open on a phone with Focus on 'Ideas'
- Given new: the app open on a phone with Focus on 'Ideas' and every kind of block and text format written in its note
- When now: the user types a heading, pastes every other kind of block and text format below it, and taps Done
- When new: the user taps Done

**Enter in the title saves it without a line break and moves the focus to Back** (`WritingTheTitleScreenSpecs:13`, code moves)
- Given now: the app open on a phone with Focus on 'Ideas' after the tutorial
- Given new: the app open on a phone with Focus on 'Ideas' after the tutorial and ' and plans' typed into its title
- When now: the user taps the title, adds ' and plans' and presses Enter
- When new: the user presses Enter

### Focus, group 2: one action gets one name (5)

**Add here in Focus without a selection adds at the end of the branch** (`AddingInFocusSpecs:11`, texts only)
- When now: the user taps Add here and writes 'Sketch'
- When new: the user adds 'Sketch' with Add here

**A heading typed in the note becomes the first item inside with the text below as its note** (`TypingAHeadingSpecs:13`, texts only)
- When now: the user types '## Where it sticks' on a line between the two and presses Enter
- When new: the user types the line '## Where it sticks' between the two

**A line without the heading marker stays in the note** (`TypingAHeadingSpecs:34`, texts only)
- When now: the user types '#hashtag' and presses Enter
- When new: the user types the line '#hashtag'
- Note: Enter then stands only in the code

**A heading marker without a title stays in the note** (`TypingAHeadingSpecs:53`, texts only)
- When now: the user types '## ' and presses Enter
- When new: the user types the line '## '
- Note: Enter then stands only in the code

**On a tablet the toolbar shows one row aligned and centred with the note column** (`FocusColumnScreenSpecs:124`, texts only)
- When now: the user opens Focus on 'Ideas' and writes its note
- When new: the user opens Focus on 'Ideas'
- Note: the code only opens Focus, it writes nothing; Focus opens with the note ready to write

## Import

### Import, group 1: preparation moves into Given (0)

None.

### Import, group 2: one action gets one name (3)

**A file chosen from the item menu comes in as a copy** (`ImportingScreenSpecs:19`, texts only)
- When now: the user chooses Import… for 'Ideas' and picks a file
- When new: the user chooses a file with Import… for 'Ideas'

**The import works with the keyboard alone** (`ImportingScreenSpecs:67`, texts only)
- When now: the user opens the item menu with Shift+F10, chooses its last entry with Enter and picks a file
- When new: the user chooses a file with Import… in the item menu with the keys
- When now: the user tabs past Close to Import and presses Enter
- When new: the user imports it with the keys
- Note: the names of the keys then stand only in the code

**The browser converts an encoding the file names** (`ImportingScreenSpecs:136`, texts only)
- When now: the user chooses an OPML file in windows-1252 and imports it
- When new: the user imports an OPML file in windows-1252

## Outline

### Outline, group 1: preparation moves into Given (15)

**An empty new line is not saved and disappears** (`AddingItemsSpecs:106`, code moves)
- Given now: a tree with the item 'Ideas'
- Given new: a tree with the item 'Ideas' and an empty new line
- When now: the user adds here and is done without typing
- When new: the user taps Done

**Escape on a new line drops it** (`AddingItemsSpecs:121`, code moves)
- Given now: a tree with the item 'Ideas'
- Given new: the item 'Ideas' and 'Travel' typed on a new line
- When now: the user adds here, types 'Travel' and presses Escape
- When new: the user presses Escape

**Escape after moving an item brings it back to its place with its title** (`CancellingSpecs:14`, code moves)
- Given now: 'Ideas' with the child 'Draft', then 'Reading' and 'Travel', with 'Travel' being edited
- Given new: 'Ideas' with the child 'Draft', then 'Reading' and 'Travel', with 'Travel' being edited, moved up, indented and typed over with 'Trips'
- When now: the user moves it up, indents it, types 'Trips' and presses Escape
- When new: the user presses Escape

**Escape after Backspace moved an erased item out brings it back** (`CancellingSpecs:29`, code moves)
- Given now: 'Ideas' with the child 'Draft', with 'Draft' being edited and its title erased
- Given new: 'Ideas' with the child 'Draft', with 'Draft' being edited, its title erased and the line moved out with Backspace
- When now: the user presses Backspace and then Escape
- When new: the user presses Escape

**Escape on a moved new line leaves the tree as it was** (`CancellingSpecs:44`, code moves)
- Given now: the items 'Ideas' and 'Reading', and a new line being edited below 'Reading'
- Given new: the items 'Ideas' and 'Reading', and 'Travel' typed on a new line that was moved up from below 'Reading'
- When now: the user moves it up, types 'Travel' and presses Escape
- When new: the user presses Escape

**Leaving the field of the edited line saves it** (`EditingSpecs:47`, code moves)
- Given now: the item 'Ideas' being edited
- Given new: the item 'Ideas' being edited as 'Thoughts'
- When now: the user types 'Thoughts' and the field loses the focus
- When new: the field loses the focus

**A line stays edited when the field at its old place loses the focus** (`EditingSpecs:62`, code moves)
- Given now: the item 'Ideas' and a new line typed 'Draft' below it
- Given new: the item 'Ideas' and a new line typed 'Draft' below it, just indented
- When now: the user indents and the field at the line's old place loses the focus
- When new: the field at the line's old place loses the focus
- Note: the helper `IndentAndLeaveTheOldField` splits into two, and `Device` has to remember the old field between the steps

**Leaving the previous line after Enter keeps the new line being edited** (`EditingSpecs:77`, code moves)
- Given now: the items 'Ideas' and 'Reading', with 'Ideas' being edited
- Given new: the items 'Ideas' and 'Reading', with 'Ideas' being edited and Enter pressed
- When now: the user presses Enter and the field of 'Ideas' then loses the focus
- When new: the field of 'Ideas' then loses the focus

**Leaving a new line just saved by Enter keeps the next line being edited** (`EditingSpecs:92`, code moves)
- Given now: a new line typed 'Ideas'
- Given new: a new line typed 'Ideas' and Enter pressed
- When now: the user presses Enter and the field of 'Ideas' then loses the focus
- When new: the field of 'Ideas' then loses the focus

**The outline is one tab stop on the selected line or else the first** (`KeyboardNavigationSpecs:165`, code moves)
- When now: the user notes the tab stop and then taps 'Ready'
- When new: the user taps 'Ready'
- Note: noting the tab stop is no action of the user; it moves into the Given code, whose text stays

**Leaving the title saves the new title** (`RenamingSpecs:13`, code moves)
- Given now: the item 'Ideas' being edited
- Given new: the item 'Ideas' being edited as 'Thoughts'
- When now: the user types 'Thoughts' and is done
- When new: the user taps Done

**Escape cancels the edit and brings back the previous title** (`RenamingSpecs:32`, code moves)
- Given now: the item 'Ideas' being edited
- Given new: the item 'Ideas' being edited as 'Thoughts'
- When now: the user types 'Thoughts' and presses Escape
- When new: the user presses Escape

**An item whose title is erased stays as untitled** (`RenamingSpecs:47`, code moves)
- Given now: 'Ideas' with the child 'Draft', and 'Ideas' being edited
- Given new: 'Ideas' with the child 'Draft', and 'Ideas' being edited with its title erased
- When now: the user erases the title and is done
- When new: the user taps Done

**Holding a row with the finger leaves the long press to the browser** (`DraggingScreenSpecs:148`, code moves)
- Given now: the app open on a phone with 'Ideas' and its child 'Draft', then 'Reading' and 'Travel'
- Given new: the app open on a phone with 'Ideas' and its child 'Draft', then 'Reading' and 'Travel', with 'Travel' held
- When now: the user holds 'Travel' / And the browser signals its long press on 'Travel'
- When new: the browser signals its long press on 'Travel'
- Note: the When step "holds 'Travel'" goes away, its "And" step becomes the When

**Collapsed lines and More open are saved as screenshots on phone and tablet in light and dark** (`OutlineScreenshotSpecs:140`, code moves)
- Given now: the app open on phone and tablet, in light and dark, with 'Ideas' and its children 'Draft' and 'Sketch' after the tutorial
- Given new: the app open on phone and tablet, in light and dark, with 'Ideas' and its children 'Draft' and 'Sketch' after the tutorial, collapsed with Collapse all in More
- When now: the user chooses Collapse all in More and then taps More again
- When new: the user taps More

### Outline, group 2: one action gets one name (29)

**Adding here with nothing selected puts the new item at the end of the tree** (`AddingItemsSpecs:12`, texts only)
- When now: the user adds here, types 'Travel' and is done
- When new: the user adds 'Travel' with Add here

**Adding here on a selected item without children puts the new item directly below it** (`AddingItemsSpecs:27`, texts only)
- When now: the user adds here, types 'Travel' and is done
- When new: the user adds 'Travel' with Add here

**Adding here on a selected item with children puts the new item first inside it** (`AddingItemsSpecs:42`, texts only)
- When now: the user adds here, types 'Sketch' and is done
- When new: the user adds 'Sketch' with Add here

**Adding here on a selected collapsed item puts the new item directly below it** (`AddingItemsSpecs:136`, texts only)
- When now: the user adds here, types 'Travel' and is done
- When new: the user adds 'Travel' with Add here

**Adding here on a selected child without children puts the new item directly below it under the same parent** (`AddingItemsSpecs:151`, texts only)
- When now: the user adds here, types 'Sketch' and is done
- When new: the user adds 'Sketch' with Add here

**Adding here in an empty tree puts the new item first at the top level** (`AddingItemsSpecs:166`, texts only)
- When now: the user adds here in an empty tree, types 'Ideas' and is done
- When new: the user adds 'Ideas' with Add here in an empty tree

**Adding here on the selected inbox puts the new item first inside it** (`AddingItemsSpecs:179`, texts only)
- When now: the user adds here, types 'New' and is done
- When new: the user adds 'New' with Add here

**Indenting makes the item the last child of the item above it** (`IndentingSpecs:12`, texts only)
- When now: the user indents and is done
- When new: the user indents 'Sketch'

**Outdenting places the item directly after its former parent** (`IndentingSpecs:57`, texts only)
- When now: the user outdents and is done
- When new: the user outdents 'Draft'

**An item takes its children along when it is indented** (`IndentingSpecs:87`, texts only)
- When now: the user indents and is done
- When new: the user indents 'Reading'

**The inbox stays at the top level when its line is indented** (`IndentingSpecs:118`, texts only)
- When now: the user indents the line and is done
- When new: the user indents the inbox

**Moving up swaps the item with the one above it** (`MovingSpecs:12`, texts only)
- When now: the user moves it up and is done
- When new: the user moves 'Travel' up

**Moving down swaps the item with the one below it** (`MovingSpecs:27`, texts only)
- When now: the user moves it down and is done
- When new: the user moves 'Ideas' down

**An item moves only among the items of its level and takes its children along** (`MovingSpecs:42`, texts only)
- When now: the user moves it down twice and is done
- When new: the user moves 'Ideas' down twice

**The inbox stays last when its line is moved up** (`MovingSpecs:73`, texts only)
- When now: the user moves the line up and is done
- When new: the user moves the inbox up

**The item above the inbox cannot move below it** (`MovingSpecs:89`, texts only)
- When now: the user moves the line down and is done
- When new: the user moves 'Ideas' down

**The tutorial items are ordinary items the user can rename** (`TutorialSpecs:82`, texts only)
- When now: the user opens 'Welcome' for editing, types 'Hello' and is done
- When new: the user renames 'Welcome' to 'Hello'

**Adding here after a first start puts the new item after the tutorial** (`TutorialSpecs:97`, texts only)
- When now: the user adds here, types 'Travel' and is done
- When new: the user adds 'Travel' with Add here

**Renaming the first top level item renames the tree at the top** (`TutorialSpecs:124`, texts only)
- When now: the user opens 'Tutorial' for editing, types 'Learning' and is done
- When new: the user renames 'Tutorial' to 'Learning'

**With a mouse press and hold lifts a row and Escape puts it back** (`DraggingScreenSpecs:171`, texts only)
- When now: the user presses Escape and releases the mouse
- When new: the user puts 'Travel' back with Escape
- Note: releasing the mouse then stands only in the code

**Resting on a collapsed row opens it and letting go outside moves nothing** (`DraggingScreenSpecs:208`, texts only)
- When now: the user drags outside the outline and lets go
- When new: the user drops 'Travel' outside the outline

**Dragging to the bottom edge scrolls the outline** (`DraggingScreenSpecs:248`, texts only)
- When now: the user holds the first thought and drags it to the bottom edge of the outline
- When new: the user drags the first thought to the bottom edge of the outline
- When now: the user presses Escape and lifts the finger
- When new: the user ends the drag with Escape

**After a reload the first hold drags a row down** (`DraggingScreenSpecs:278`, code moves)
- When now: the user holds the thought that can grow into structure / And drags it down in steps to the bottom of the thought four rows below / And lets go
- When new: the user drags the thought that can grow into structure in steps to the bottom of the thought four rows below
- Note: three steps (When, And, And) become one, so their code joins; "in steps" keeps how the finger moves

**Move up of the editing toolbar moves the line by keyboard** (`KeyboardNavigationScreenSpecs:244`, texts only)
- When now: the user tabs to Move up and presses Enter
- When new: the user uses Move up with the keys

**Collapse all in More leaves only the top level lines** (`MoreScreenSpecs:14`, texts only)
- When now: the user taps More and chooses Collapse all
- When new: the user chooses Collapse all in More

**Expand all in More shows every line** (`MoreScreenSpecs:43`, texts only)
- When now: the user taps More and chooses Expand all
- When new: the user chooses Expand all in More

**More opens by keyboard the arrow keys move between its entries and Escape closes it** (`MoreScreenSpecs:73`, texts only)
- When now: the user tabs to More and presses Enter
- When new: the user opens More with the keys

**Shift F10 opens the item menu and Escape closes it** (`OpeningTheItemMenuScreenSpecs:15`, texts only)
- When now: the user presses Shift+F10 and Enter
- When new: the user chooses Focus in the item menu with the keys

**Adding here after the tutorial opens a line and Enter starts the next** (`OutlineScreenSpecs:14`, texts only)
- When now: the user taps Add here, types 'Ideas', presses Enter and types 'Reading'
- When new: the user writes the lines 'Ideas' and 'Reading' with Add here and Enter

## Group 3: the owner has to say

### Question 1a: Import, then "and expands all" (16)

- The title is about the import. "Expands all" comes after it and only shows the lines.
- Sentence 1 speaks of what comes before, not after.
- Way A: the import goes into Given, "When the user expands all". One scenario on `main` already reads so (`ListingDeepItemsSpecs:51`). The helper `ImportFileAndExpandAllAsync` splits (code moves). The titled step then stands in Given.
- Way B: one name, "imports …, everything expanded" (texts only). The titled step stays in When.
- The Then steps stay as they are in both ways.

**The rest of a long note goes into numbered items first inside** (`DividingLongTextsSpecs:16`)
- Given now: 'Ideas'
- When now: the user imports an item with a note of three long paragraphs and an item inside, and expands all
- Way A, Given: 'Ideas' after the import of an item with a note of three long paragraphs and an item inside
- Way A, When: the user expands all
- Way B, When: the user imports an item with a note of three long paragraphs and an item inside, everything expanded

**The rest of a long title is the next title before the rest of the note** (`DividingLongTextsSpecs:34`)
- Given now: 'Ideas'
- When now: the user imports an item whose title and note are both too long, and expands all
- Way A, Given: 'Ideas' after the import of an item whose title and note are both too long
- Way A, When: the user expands all
- Way B, When: the user imports an item whose title and note are both too long, everything expanded

**A note without an empty line is cut at** (`DividingLongTextsSpecs:55`)
- Given now: 'Ideas'
- When now: the user imports a note that must be cut at {cut}, and expands all
- Way A, Given: 'Ideas' after the import of a note that must be cut at {cut}
- Way A, When: the user expands all
- Way B, When: the user imports a note that must be cut at {cut}, everything expanded

**A code block or table is not cut** (`DividingLongTextsSpecs:77`)
- Given now: 'Ideas'
- When now: the user imports a note whose limit falls into a block, and expands all
- Way A, Given: 'Ideas' after the import of a note whose limit falls into a block
- Way A, When: the user expands all
- Way B, When: the user imports a note whose limit falls into a block, everything expanded

**A text without any gap is cut at the limit but never inside an emoji** (`DividingLongTextsSpecs:93`)
- Given now: 'Ideas'
- When now: the user imports a title without spaces that has an emoji of five characters at the limit, and expands all
- Way A, Given: 'Ideas' after the import of a title without spaces that has an emoji of five characters at the limit
- Way A, When: the user expands all
- Way B, When: the user imports a title without spaces that has an emoji of five characters at the limit, everything expanded

**A long title leaves room for the number of its note** (`DividingLongTextsSpecs:109`)
- Given now: 'Ideas'
- When now: the user imports an item with a title of 1,000 characters and a note that is too long, and expands all
- Way A, Given: 'Ideas' after the import of an item with a title of 1,000 characters and a note that is too long
- Way A, When: the user expands all
- Way B, When: the user imports an item with a title of 1,000 characters and a note that is too long, everything expanded

**Headings become items inside one named after the file** (`ImportingSpecs:89`)
- Given now: 'Ideas'
- When now: the user imports a file with text before its first heading and two headings at the top, and expands all
- Way A, Given: 'Ideas' after the import of a file with text before its first heading and two headings at the top
- Way A, When: the user expands all
- Way B, When: the user imports a file with text before its first heading and two headings at the top, everything expanded

**A file with one heading at the top needs no item named after it** (`ImportingSpecs:107`)
- Given now: 'Ideas'
- When now: the user imports a file with one heading at the top and one inside it, and expands all
- Way A, Given: 'Ideas' after the import of a file with one heading at the top and one inside it
- Way A, When: the user expands all
- Way B, When: the user imports a file with one heading at the top and one inside it, everything expanded

**Items below level 100 become a nested list in the note of the last that fits** (`ListingDeepItemsSpecs:15`)
- Given now: 'Ideas'
- When now: the user imports a chain of 102 steps, the 99th and the 101st with a note, and expands all
- Way A, Given: 'Ideas' after the import of a chain of 102 steps, the 99th and the 101st with a note
- Way A, When: the user expands all
- Way B, When: the user imports a chain of 102 steps, the 99th and the 101st with a note, everything expanded

**A listed title that looks like structure stays a title** (`ListingDeepItemsSpecs:75`)
- Given now: 'Ideas'
- When now: the user imports a chain whose 100th title is '{title}', and expands all
- Way A, Given: 'Ideas' after the import of a chain whose 100th title is '{title}'
- Way A, When: the user expands all
- Way B, When: the user imports a chain whose 100th title is '{title}', everything expanded

**A list too long or too deep for one note goes on in an item right after** (`ListingDeepItemsSpecs:90`)
- Given now: 'Ideas'
- When now: the user imports a chain of 210 steps, and expands all
- Way A, Given: 'Ideas' after the import of a chain of 210 steps
- Way A, When: the user expands all
- Way B, When: the user imports a chain of 210 steps, everything expanded

**On the last level the rest of a long title and the report stand right after** (`ListingDeepItemsSpecs:113`)
- Given now: a chain of 98 steps in 'Ideas', all expanded, so that one level is left below the last
- When now: the user imports an item with a title that is too long, and an item inside it, into the last step, and expands all
- Way A, Given: a chain of 98 steps in 'Ideas', all expanded, so that one level is left below the last after the import of an item with a title that is too long, and an item inside it, into the last step
- Way A, When: the user expands all
- Way B, When: the user imports an item with a title that is too long, and an item inside it, into the last step, everything expanded

**What was left out is kept in a report at the end of the branch** (`ShowingTheImportReportSpecs:13`)
- Given now: 'Ideas' with 'Draft' inside
- When now: the user imports a file with details ThoughtTree has no place for, and expands all
- Way A, Given: 'Ideas' with 'Draft' inside after the import of a file with details ThoughtTree has no place for
- Way A, When: the user expands all
- Way B, When: the user imports a file with details ThoughtTree has no place for, everything expanded

**A damaged file brings what was read and the report says that the rest is missing** (`ShowingTheImportReportSpecs:31`)
- Given now: 'Ideas'
- When now: the user imports a file that breaks off in its fourth item, with two items at the top, and expands all
- Way A, Given: 'Ideas' after the import of a file that breaks off in its fourth item, with two items at the top
- Way A, When: the user expands all
- Way B, When: the user imports a file that breaks off in its fourth item, with two items at the top, everything expanded

**The report names at most 50 kinds** (`ShowingTheImportReportSpecs:49`)
- Given now: 'Ideas'
- When now: the user imports a file with 53 kinds of details, and expands all
- Way A, Given: 'Ideas' after the import of a file with 53 kinds of details
- Way A, When: the user expands all
- Way B, When: the user imports a file with 53 kinds of details, everything expanded

**Names from the file are shortened and shown as plain text in the report** (`ShowingTheImportReportSpecs:65`)
- Given now: 'Ideas'
- When now: the user imports a file named with Markdown signs, with a kind of detail of 60 letters, and expands all
- Way A, Given: 'Ideas' after the import of a file named with Markdown signs, with a kind of detail of 60 letters
- Way A, When: the user expands all
- Way B, When: the user imports a file named with Markdown signs, with a kind of detail of 60 letters, everything expanded

### Question 1b: A look back at the result (3)

- Same question as before: the second action only shows what the titled one did.
- Way A: the titled step goes into Given (code moves). Way B: one name for both (texts only).

**Going back saves the note being written** (`LeavingFocusSpecs:92`)
- Given now: Focus on 'Ideas' with 'First thoughts' typed in its note
- When now: the user goes back and focuses 'Ideas' again
- Way A, Given: 'Ideas' with 'First thoughts' typed in its note in Focus, and the outline shown again by going back
- Way A, When: the user focuses 'Ideas' again
- Way B, When: the user leaves Focus on 'Ideas' and returns to it

**Cancel drops a file that waits for the user** (`CancellingAnImportSpecs:42`)
- Given now: a file that waits while the user types
- When now: the user cancels it and ends typing
- Way A, Given: a file that waited while the user typed, and that the user cancelled
- Way A, When: the user ends typing
- Way B, When: the user cancels the waiting file while typing
- Way B hides that the typing ends, which is when a sheet would open.

**The browsers back returns to the outline and keeps the note** (`LeavingFocusScreenSpecs:42`)
- Given now: the app open on a phone with Focus on 'Ideas' after the tutorial and 'First thoughts' typed in its note
- When now: the user goes back with the browser and focuses 'Ideas' again
- Way A, Given: the app open on a phone with 'Ideas' after the tutorial, 'First thoughts' typed in its note in Focus, and the outline shown again with the browser's back
- Way A, When: the user focuses 'Ideas' again
- Way B, When: the user leaves Focus on 'Ideas' with the browser's back and returns to it
- Its title also says "returns to the outline", which only a wait inside the When code checks. A path fits too: "goes back", Then the outline shows 'Ideas' selected, "focuses 'Ideas' again", Then the note. That adds an assertion.

### Question 1c: A key or tap, then typing or an arrow key to show the caret or focus (10)

- The title is about the first action. What is typed after it proves where the caret or the keyboard is.
- Sentence 1 does not say where it goes; sentence 2 does not fit well, because these are two different things.
- Way A: the first action goes into Given (code moves); the titled step then stands in Given.
- Way B: one name for both (texts only).
- Way C, for all: the Then step checks the caret itself and nothing is typed. That changes the assertions.

**Focus in the rows item menu shows the item with its note ready to write and its branch** (`FocusingScreenSpecs:15`)
- Given now: the app open on a phone with 'Ideas' and its child 'Draft' after the tutorial, and 'Ideas' selected
- When now: the user chooses Focus and types 'First thoughts'
- Way B, When: the user writes 'First thoughts' in the note that Focus opens
- Second When of a path, so way A does not fit: Given is already behind it.

**Alt Enter on the selected row opens Focus with the caret at the end of the note** (`FocusingScreenSpecs:55`)
- Given now: the app open on a phone with 'Ideas' after the tutorial, its note 'First', and 'Ideas' selected again
- When now: the user presses Alt+Enter and types ' thoughts'
- Way A, Given: the app open on a phone with 'Ideas' after the tutorial, its note 'First', and Focus opened on it with Alt+Enter
- Way A, When: the user types ' thoughts'
- Way B, When: the user goes on writing the note of 'Ideas' with Alt+Enter

**A tap on the reading note starts writing where the user tapped** (`ReadingTheNoteScreenSpecs:137`)
- Given now: the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose note says 'First thoughts' and is read
- When now: the user taps the note at its start and types 'My '
- Way A, Given: the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose read note 'First thoughts' was tapped at its start
- Way A, When: the user types 'My '
- Way B, When: the user writes 'My ' where they tapped, at the start of the note

**A screen reader activating the read note starts writing at its end** (`ReadingTheNoteScreenSpecs:190`)
- Given now: the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose note says 'First' and is read
- When now: a screen reader activates the read note and the user types ' thoughts'
- Way A, Given: the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose read note 'First' was activated by a screen reader
- Way A, When: the user types ' thoughts'
- Way B, When: the user goes on writing the note through a screen reader

**A heading typed in the note and confirmed with Enter becomes the first item inside** (`TypingAHeadingScreenSpecs:13`)
- Given now: the app open on a phone with Focus on 'Ideas', its child 'Draft', and the note 'We keep what we connect.'
- When now: the user types '## Where it sticks' on a new line, presses Enter and types 'More'
- Way A, Given: the app open on a phone with Focus on 'Ideas', its child 'Draft', and the note 'We keep what we connect.' with the line '## Where it sticks' typed below it
- Way A, When: the user types 'More'
- Way B, When: the user types the lines '## Where it sticks' and 'More' below the note

**Tab from the title reaches the note and starts writing it** (`WritingTheNoteScreenSpecs:66`)
- Given now: the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose note says 'First' and is read, with the keyboard on the title
- When now: the user presses Tab and types ' thoughts'
- Way A, Given: the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose note says 'First', reached with Tab from the title
- Way A, When: the user types ' thoughts'
- Way B, When: the user goes on writing the note with Tab from the title

**The keyboard stays with the line after every menu and sheet** (`ImportingScreenSpecs:307`)
- Given now: the app open on a phone with 'Ideas' selected
- When now: the user opens and leaves the item menu with the keyboard and presses the down arrow
- When now: the user opens an import sheet for 'Draft', closes it with Escape and presses the up arrow
- Way B, When: the user goes down after closing the item menu with the keyboard (second step: When the user goes up after closing an import sheet for 'Draft' with Escape)
- A path of two When steps, each "opens, closes, presses an arrow key". The titled step is the closing; the arrow key shows where the keyboard is. The second one cannot go into Given without a second scenario.

**Enter on a selected line opens its title for editing with the caret at the end** (`KeyboardNavigationScreenSpecs:116`)
- Given now: the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' selected
- When now: the user presses Enter and types ' later'
- Way A, Given: the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' opened for editing with Enter
- Way A, When: the user types ' later'
- Way B, When: the user goes on writing the title of 'Ideas' with Enter

**Enter at the end of a long title starts the next line and adds no line break** (`OutlineScreenSpecs:177`)
- Given now: the app open on a phone with the tutorial
- When now: the user taps Add here, types a title of four lines' length, presses Enter and types 'Reading'
- Way A, Given: the app open on a phone with the tutorial, a title of four lines' length typed with Add here, and Enter pressed
- Way A, When: the user types 'Reading'
- Way B, When: the user writes a title of four lines' length and 'Reading' on two lines with Add here and Enter
- A third wording fits sentence 1 best (long title in Given, "When the user presses Enter"), but the Then step names 'Reading' and would change.

**Enter after editing a line leaves only the new line marked as selected** (`OutlineScreenSpecs:197`)
- Given now: the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' being edited
- When now: the user presses Enter and types 'Draft'
- Way A, Given: the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' edited and Enter pressed
- Way A, When: the user types 'Draft'
- Way B, When: the user writes 'Draft' on the next line with Enter
- "When the user presses Enter" alone fits the title best, but the Then steps name 'Draft' and would change.

### Question 1d: The titled step first, then typing and Done (3)

- Here the titled step is followed by finishing the line. Without Done the outline would show the line as being edited, and the Then step would change.
- Way A: the titled step goes into Given (code moves). Way B: one name for both (texts only).

**Indenting a new line before typing nests it under the line above** (`IndentingSpecs:27`)
- Given now: a tree with the item 'Ideas', and a new line being edited below it
- When now: the user indents, types 'Draft' and is done
- Way A, Given: a tree with the item 'Ideas', and an empty new line below it, indented
- Way A, When: the user writes 'Draft' on it
- Way B, When: the user writes 'Draft' on the new line, indented first

**Backspace in the erased title of a nested item moves it after its former parent** (`KeyShortcutSpecs:91`)
- Given now: 'Ideas' with the child 'Draft', with 'Draft' being edited and its title erased
- When now: the user presses Backspace, types 'Draft' and is done
- Way A, Given: 'Ideas' with the child 'Draft', with 'Draft' being edited, its title erased and Backspace pressed
- Way A, When: the user writes 'Draft' as its title again
- Way B, When: the user moves the line out with Backspace and titles it 'Draft' again
- Way B still joins two actions.

**A new line moves up before it is typed** (`MovingSpecs:57`)
- Given now: the items 'Ideas' and 'Reading', and a new line being edited below 'Reading'
- When now: the user moves it up, types 'Travel' and is done
- Way A, Given: the items 'Ideas' and 'Reading', and an empty new line below 'Reading', moved up
- Way A, When: the user writes 'Travel' on it
- Way B, When: the user writes 'Travel' on the new line, moved up first

### Question 2: Preparation in the middle of a path (4)

- The preparation belongs to a later When of a UI path, so it cannot go into Given.
- The question: split the scenario, or allow "When …, Then …" for the preparation too?

**Ctrl Z undoes typing in the note and Ctrl Y and Ctrl Shift Z redo it** (`FormattingTheNoteScreenSpecs:144`)
- Given now: the app open on a phone with Focus on 'Ideas', 'First' typed in its note and Ctrl+B pressed after it
- When now: the user presses Ctrl+Z and then Ctrl+Shift+Z
- The third When, "presses Ctrl+Z and then Ctrl+Shift+Z": Ctrl+Z only prepares the redo. Proposed: "When the user presses Ctrl+Z again", "Then the bold markers are gone again", "When the user presses Ctrl+Shift+Z". That adds an assertion.

**The choice of an encoding is saved as screenshots** (`ImportScreenshotSpecs:73`)
- Given now: the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft'
- When now: the user chooses a file that does not say its encoding, and opens the choices
- The When code saves a first screenshot between choosing the file and opening the choices. With the file in Given, the Given step would save a screenshot. Proposed: two When steps with a Then each, as in `AppLogScreenshotSpecs:13` ("When the user chooses a file that does not say its encoding", "When the user opens the choices"). That adds a Then step.

**The report and the message are saved as screenshots** (`ImportScreenshotSpecs:113`)
- Given now: the app open on phone and tablet, in light and dark, with 'Ideas'
- When now: the user imports a damaged file with details without a place, expands the copy and opens the report in Focus
- The same: a screenshot of the message is saved between the import and opening the report. Proposed: "When the user imports a damaged file with details without a place", Then screenshot, "When the user opens the report in Focus", Then screenshot. That adds a Then step; expanding the copy still has to go into one of the two.

**A second tap opens the title and Escape brings back the previous title** (`OutlineScreenSpecs:40`)
- Given now: the app open on a phone with the tutorial and the items 'Ideas' and 'Reading'
- When now: the user taps 'Ideas' twice and types ' and plans'
- The first When, "taps 'Ideas' twice and types ' and plans'": the first tap prepares the second, and the typing prepares Escape. Proposed: 'Ideas' selected in Given, "When the user taps 'Ideas' again", Then its title is being edited, "When the user cancels typing ' and plans' with Escape". The first Then names ' and plans' and would be checked before the typing, so its assertion changes.

### Question 3: The title compares two moments (3)

- The When code notes the first moment, acts, and notes the second. No step is only preparation.
- The question: split into two scenarios, each with its own title, or leave as it is?

**Ticking the warning allows the export and a second tick takes it back** (`ConfirmingTheWarningSpecs:32`)
- Given now: the first export of 'Ideas' open
- When now: the user ticks the warning and then ticks it again
- Proposed as two scenarios: "When the user ticks the warning", Then the export is allowed; Given the warning ticked, "When the user ticks it again", Then it is not. Title and Then step change.

**The sheet and the message print no title** (`PrintingAnExportSpecs:11`)
- Given now: 'Secret' with the export of it open
- When now: the sheet, and after the export its message, are printed
- The When code prints the sheet, exports, and prints the message. Proposed as two scenarios, one for the sheet and one for the message with the export in Given. Title and Then step change.

**The chosen file the sheet and the message print no words of the user** (`PrintingAnImportSpecs:13`)
- Given now: the sheet of a file with headings, notes and left out properties, in another encoding
- When now: the sheet, the file and the message are printed
- The same with an import, which the text of the When step does not name. Proposed the same way. Title and Then step change.

### Question 4: Single cases (2)

- Each has its own reason.

**Tree events of one kind in a row are one line with their number** (`LoggingThePageSpecs:102`)
- Given now: a preview
- When now: the user writes three thoughts and moves one of them
- "Writes three thoughts and moves one of them". Finding S1 of `docs/reviews/2026-12-25-app-log.md` says that the scenario does not test its title and needs another action and another assertion. The wording follows from that fix.

**A press on an item inside reaches it when the note toolbar is about to appear** (`ShowingNotesInsideScreenSpecs:42`)
- Given now: the app open on a phone with Focus on 'Ideas', its note left, and 'Draft' inside
- When now: the user, having just tapped into the note, presses 'Draft' until the toolbar would appear, and lets go
- "Having just tapped into the note" is preparation and would go into Given. But the helper stops the page's clock from that tap until the press; two steps would cut this time in half and may no longer show the fault the scenario is there for. Proposed as one name: "When the user presses 'Draft' just as the note toolbar would appear" (texts only; the tap into the note then stands only in the code).

## Joined steps that are fine (47)

One action, and what the on-screen keyboard or its focus does by itself (9):

- Returning without the on screen keyboard closes the sheet with the captured item (`ReturningToThePageSpecs:14`)
- Returning without the on screen keyboard ends writing the note (`ReturningToThePageSpecs:13`)
- Returning with a usable keyboard goes on writing the note (`ReturningToThePageSpecs:32`)
- Returning while reading the note changes nothing (`ReturningToThePageSpecs:47`)
- Returning without the on screen keyboard ends writing the title (`ReturningToThePageSpecs:66`)
- Returning while the paste question is open keeps the question (`ReturningToThePageSpecs:85`)
- Returning without the on screen keyboard ends typing the title (`ReturningToThePageSpecs:13`)
- Returning with a usable keyboard goes on typing the title (`ReturningToThePageSpecs:32`)
- On a phone the note toolbar never shows at the top when writing starts (`WritingTheNoteScreenSpecs:98`)

Switching away and back is one action (4):

- Back in the app without the on screen keyboard the note is read (`LeavingThePageScreenSpecs:12`)
- Back in the app with a hardware keyboard the note is still written (`LeavingThePageScreenSpecs:43`)
- Back in the app without the on screen keyboard the Focus title is saved and the keyboard focus is on Back (`LeavingThePageScreenSpecs:69`)
- Back in the app without the on screen keyboard the typed title is saved and typing ends (`LeavingThePageScreenSpecs:12`)

One key press and what the browser does with the focus (3):

- After Tab the title field loses the focus and the line stays edited (`KeyboardNavigationSpecs:189`)
- Shift Tab from the title field saves the line and gives the focus to it (`KeyboardNavigationSpecs:223`)
- Shift Tab after a Tab that did not leave the title field still saves the line (`KeyboardNavigationSpecs:243`)

Pressing and letting go is one key press (1):

- Enter pressed and released on the selected line edits its title (`KeyboardNavigationSpecs:112`)

The title names both keys or both commands (5):

- Down selects the next visible line and Up the one before (`KeyboardNavigationSpecs:14`)
- Right selects the first child and Left the parent (`KeyboardNavigationSpecs:48`)
- Move up and Indent of the editing toolbar nest the line under the one above (`OutlineScreenSpecs:71`)
- Outdent and Move down of the editing toolbar move the line back (`OutlineScreenSpecs:95`)
- Moving up and down swaps the item with its neighbour on the same level (`OutlineCommandSpecs:79`)

The title is about all of them together (6):

- Collapsing and expanding write no event (`CollapsingSpecs:148`)
- Everything a line shows of the screen makes it a new one (`KeepingUnchangedLinesSpecs:28`)
- The arrow keys stay inside the focused branch (`MovingInFocusSpecs:12`)
- Leaving and returning the keyboard turning the device and an error are logged (`LoggingThePageSpecs:33`)
- A tree a caller holds does not change when the projector goes on (`TreeVersionSpecs:12`)
- A new event counts on by one when the log is equal or ahead (`EventOrderSpecs:27`)

One action, and when or how fast it happens (6):

- When the app was finished stands before the picture (`LoggingActionsSpecs:27`)
- An action before the kept log is read is logged like any other (`LoggingTheOpeningSpecs:90`)
- An edit made while the file is being saved is not in it (`ExportingSpecs:103`)
- A second tap while the file is being saved exports nothing more (`ExportingSpecs:127`)
- On a phone the note toolbar never shows at the top when writing ends (`WritingTheNoteScreenSpecs:122`)
- Moving the finger before the hold scrolls and lifts nothing (`DraggingScreenSpecs:87`)

Two devices or files side by side, compared (4):

- A number sign inside a pasted code block is no heading (`AnsweringThePasteQuestionSpecs:88`)
- A file of a newer format version is told apart (`ReadingOwnFilesSpecs:39`)
- Letters that are not UTF 8 are told without a name (`RecognisingAFileSpecs:102`)
- Two kept projectors of one history are independent versions (`TreeVersionSpecs:46`)

"twice" is one named action (opening the title) (4):

- The edited line is a tinted row with the caret in the accent colour and no box around the title (`OutlineScreenSpecs:121`)
- A long title shows two lines at most also while it is edited (`OutlineScreenSpecs:147`)
- A line being edited with the editing toolbar is saved as screenshots on phone and tablet in light and dark (`OutlineScreenshotSpecs:90`)
- A long title being edited on two lines is saved as screenshots on phone and tablet in light and dark (`OutlineScreenshotSpecs:117`)

One named action with details (4):

- The editor brings no styles of its own into the page and the static sheet holds all it needs (`NoteEditorStylesScreenSpecs:15`)
- While writing the markers show only on the line with the cursor (`WritingTheNoteScreenSpecs:40`)
- Reading and writing see the same structure in every sample note (`ReadingTheNoteScreenSpecs:164`)
- The arrow can be tapped over the full height of its row and at least 24 pixels wide (`CollapsingScreenSpecs:106`)

The scenario tests the order of steps itself (1):

- Steps of a scenario run in the order written (`ToolchainSpecs:10`)

## Check of the list

- A text search for "and", "then", "after", "before", "again", a comma or an "And" step inside When steps finds 242 scenarios.
- 171 of them are in groups 1 to 3, in the fine list, or among the seven app log steps.
- The other 71 join no actions: the word stands in what is acted on ("a table of two columns and a divider"), or "again" follows a complete Given.
- 6 listed scenarios were found by reading only: `AppLogScreenSpecs:286`, `WritingTheNoteScreenSpecs:122`, `OutlineScreenSpecs:121`, `OutlineScreenSpecs:147`, `OutlineScreenshotSpecs:90`, `OutlineScreenshotSpecs:117`.
