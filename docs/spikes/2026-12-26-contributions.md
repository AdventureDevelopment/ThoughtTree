# Commands, views and decorations as contributions, 2026-12-26

## TL;DR

The picture holds: the outline takes the whole tree, Focus, search and a tag filter in one form and names none of them; Tags came last and changed no file of the outline, the row, the bar or another feature. A tick or a typed letter takes under 1 ms, also at 10,000 items (table 2). **Four things break or are missing:** the outline needs a fourth contribution (where the user is); a view needs two more fields than its rows; "new for these items" can be forgotten without any error; and drawing only the rows near the screen with Blazor's `Virtualize` loses the keyboard and typed letters. **Outside the spike:** published here, the real client at `origin/main` (section "The published app") does not start.

Code: `spikes/contributions/`. Picture: `docs/reviews/2026-12-26-client-architecture-draft.md` on `claude/docs-2026-12-25b`, with the owner's refinement of the same day (ticks belong to the outline, decorations for the whole row, one spot wanted twice). Earlier spike: `docs/spikes/2026-12-26-app-store.md`.

## Answers

| Question | Result |
| --- | --- |
| 1 Views as data | Holds. A view is a small record that turns rows into rows; Focus, search and tag filter work one after the other, so search in Focus stays in the branch without either knowing the other. Collapsed rows and the new line come on top, in the outline |
| 2 New line and renaming | Holds. The outline keeps the position, the interaction the text. The line shows only while somebody writes in it, so the two states cannot contradict each other |
| 3 Decorations | Hold as data: a mark at a spot, a part of the title, or the whole row (faded). The row turns them into buttons and a checkbox with names. Circle and star want the same spot; the row's fixed order decides |
| 4 Adding Tags | One new file and two lines in the list at the start; besides that only the pretend Domain, because a tag is stored in the tree (commit 71c7a8b; the filter's fading came later, in the same file). Each of the eight entries can be taken off, the bar and the interaction included |
| 5 Components without Domain | Holds. Components name rows by a key; only the application layer turns it into an item. A component that names a Domain type, or reads one out of a state, does not build |
| 6 Speed | Table 2; rows near the screen: own section |
| 7 Checks | Ten, each with a planted breach that it finds (`Tests/PictureRules.cs`, `harness/planted-domain.sh`). New: a view holds only values, contributors live where no markup exists |

**On paper: filtered, grouped by a parent, sorted, flat.** Filtered, sorted and flat fit: they are other rows, another order, or depth 0 everywhere. Grouping fits only if the group is itself an item (a parent); a heading without an item needs a second kind of row, and then the outline changes. In a flat or sorted list "below this row" and "below this item in the tree" are no longer the same, so a new line has no clear place.

## Size and speed

Table 1: size. Lines counted as in table 1 of the earlier report, handle for the tests included; download AOT, Brotli, KiB. The two apps do different things: this one has no import, message, undo, capture or persist, but Focus, search, tags, star, collapsing and new lines.

| | Earlier, with places | This spike |
| --- | --- | --- |
| Logic, C# | 666 | 994 |
| of it general forms / outline | not counted | 251 / 307 |
| Page, components, entries | 325 | 406 |
| Download, both built and measured on this machine | 4,518 | 4,543 |

Tags takes 71 lines, search 64, Focus 70, Star 51, Archive 27 (their components included).

Table 2: milliseconds with screen, AOT, two panes, median of 3 fresh pages (lowest to highest), headless Chromium, 4 cores. The builds of the earlier spike ran in turn with this one, so the columns compare; the numbers of its own table 5 were taken in another container and are a little lower.

| | Items | Earlier, parts apart | Earlier, with places | Every row drawn | Rows near the screen |
| --- | --- | --- | --- | --- | --- |
| Opening | 1,000 | 1,035 (1,023 to 1,061) | 1,368 (1,307 to 1,390) | 1,143 (1,114 to 1,246) | 1,007 (944 to 1,169) |
| Opening | 10,000 | 2,565 (2,498 to 2,705) | 10,186 (10,094 to 10,854) | 3,222 (3,146 to 3,293) | 1,133 (1,125 to 1,165) |
| Tick | 1,000 | 8.10 (7.75 to 8.70) | 1.65 (1.60 to 1.75) | 0.55 (0.50 to 0.70) | 0.75 (0.70 to 0.85) |
| Tick | 10,000 | 71.40 (69.70 to 73.35) | 12.15 (12.00 to 12.20) | 0.55 (0.50 to 0.70) | 0.75 (0.70 to 0.80) |
| Typed letter | 1,000 | 7.00 (6.65 to 7.00) | 1.50 (1.50 to 1.50) | 0.30 (0.30 to 0.40) | 0.40 (0.40 to 0.45) |
| Typed letter | 10,000 | 72.25 (69.95 to 72.90) | 12.00 (11.70 to 12.05) | 0.25 (0.25 to 0.25) | 0.35 (0.25 to 0.35) |
| All rows but one go | 1,000 | not measured | 268 (261 to 275) | 76 (68 to 93) | 47 (45 to 49) |
| All rows but one go | 10,000 | not measured | 18,051 (17,721 to 18,351) | 520 (507 to 546) | 147 (147 to 154) |
| Selecting begins or ends | 1,000 | – | – | 38.75 (37.45 to 46.60) | 5.60 (5.05 to 5.85) |
| Selecting begins or ends | 10,000 | – | – | 307 (298 to 323) | 6.10 (5.70 to 6.60) |
| Letter in the search field, nearly all rows stay | 1,000 | – | – | 44.25 (43.45 to 47.45) | 6.40 (5.85 to 6.50) |
| Letter in the search field, nearly all rows stay | 10,000 | – | – | 426 (426 to 438) | 20.75 (20.15 to 21.35) |
| New line opens and goes again | 10,000 | – | – | 96.80 (96.45 to 99.15) | 14.20 (14.20 to 14.55) |

Why a tick is fast: the outline listens once for all rows and draws the one row concerned; the rows are worked out again only when tree, views, collapsed items or new line change. What concerns every row (selecting, searching) still costs every drawn row. The times end when Blazor has changed the page, not when the browser has painted it.

## Where the picture breaks or needs more

1. **A fourth contribution: where the user is.** The outline must know which row is current, in which one somebody writes, and whether it has the keyboard. The interaction knows, the outline may not know the interaction, and it is neither command nor view nor decoration. Simplest form: one general question ("where is the user in this pane?") that at most one part answers. The bar can use it too, and then no longer needs the interaction.
2. **A view is more than rows.** It must also say where a new line goes when no row says it (an empty Focus has no row), and that collapsed items open, or a match inside a collapsed item stays hidden. While a search runs, the ▾ on its rows therefore does nothing.
3. **"New for these items" is a message somebody can forget.** A slice may start nothing, so each contributor needs an extra listener for it. If it is missing, the row keeps its old look: no build error, and no test without a browser fails. The message names one pane, so a star, which shows in all panes, says it once per pane. With only the near rows drawn, "ask all of them again" costs about 6 ms (table 2, selecting), so the list of items could go.
4. **The ticks exist twice.** The outline owns them; the bar may not know the outline, so it keeps what was reported last. That bends "each state has one owner". The alternative is a question as in point 1.
5. **Commands need the pane, not only the items**, because Focus, Select and Add here work on one pane.
6. **"One spot, one winner" fits only the spot before the title.** Several tags share the spot after it. While selecting, the circle hides the star, and with it the star's tap.
7. **A highlight cannot be tapped on its own.** It is part of the title, so a tap opens the title. Only marks report taps.
8. **A filter that is switched off by its own decoration can trap the user:** take the last tag away while filtering by it, and no chip is left to tap. A filter needs a visible switch of its own, as search has.
9. **Ancestors are worked out twice:** the view knows which rows are only context, but the decoration "faded" has to find out again.
10. **The order of the list at the start now means three things:** order in the menus, order of the views, order of decorations at a spot. The three filters built here should give the same rows in any order (reasoned, not tried); a flat view would not.
11. **The rule against two states holds only by the letter**, as for the bar before: the display behind the outline reads the tree and the state of every contributor. It is safe because it asks after an event. The rule should say that.
12. **A key counts only in the loop itself.** With the row in a fragment, one row going away rebuilt all later rows, and the caret jumped in the title being written. Only the browser test noticed.

**What the user sees and no decision covers:** a new item that does not match the search disappears on Enter; ticks on rows hidden by a search are still archived; a line whose place gets hidden moves to the end of the list (so no text is lost, also when another device archives the item being renamed). For an item and one below it, both ticked, Archive writes only the upper one.

**Heavier than a dozen features need** (my reading): the general forms and the outline are 558 of the 994 lines, before the first feature. Views earn their place with Focus and search alone. Decorations earn theirs once a third feature wants something on a row. The least worth it is the message "new for these items" with its listeners (point 3); a menu that asks the outline what is ticked would also save point 4.

## Only the rows near the screen

Checked with `harness/near.mjs` at 1,000 items, Chromium only, `Virtualize` of .NET 11.0.1.

| | Every row drawn | `Virtualize` |
| --- | --- | --- |
| Rows of different height (24 and 36 pixels) | Fine | Works; the page grows while scrolling (24,246 to 26,486 pixels) and a row jumps by up to 10 pixels |
| Arrow keys, 33 ms apart | Fine | Fine; faster than the rows are drawn, the keyboard was lost |
| Scrolling away from the row with the keyboard | Stays | Lost; the next arrow key does nothing. It returns when the row is drawn again |
| Scrolling away while writing | Goes on | The field is gone, letters typed then are lost; the text before is kept |
| End key inside the title field | Moves the caret | `Virtualize` listens for End on the whole page and jumps to the end of the list; the field is gone and the letters typed next are lost |
| Screen reader's list | 1,000 entries | 68 entries |
| The browser's own find | Finds | Does not find what is not drawn |

**The simpler way,** all rows in the page and the browser told to skip the far ones (CSS `content-visibility`), kept keyboard, find and list, but saved nothing measurable at opening, and removing 10,000 rows took 2,994 ms instead of 520. It only spares the browser's own work, which these times do not include.

The least that would make `Virtualize` usable: always draw the row with the keyboard, scroll to a row before giving it the keyboard, and keep End and Home from reaching it while somebody writes. Position and number for the screen reader would change on every later row with each new line.

The spike's indentation is an inline style, which the site's rule (ADR-045) blocks. The spacers of `Virtualize` were not blocked here, unlike in `docs/spikes/2026-12-22-large-outline-drawing.md`; I did not look into why.

## The published app

`DisableTransitiveProjectReferences`, which proves point 5 in the build, also leaves the Domain assembly out of `dotnet publish`, with and without AOT. The spike switches it off for publishing only. **The real client has the same setting in `src/Directory.Build.props`: `origin/main`, published in this container with `dotnet publish src/ThoughtTree.Client -c Release`, lacks `ThoughtTree.Domain` and stops with "Could not load file or assembly"; the same with SDK 11.0.100.** I did not look at CI or at the deployed site, so this may be particular to this container.

## Not tried

Persist, so also a reload while a new line is open, where position and text are saved separately; sheets, message, undo, import; a menu or shortcuts beside the bar; a tag with a name of one's own; dragging; notes in rows; a real screen reader, a phone, Firefox, Safari; the real tree; opening a title and typing before the field has the keyboard.
