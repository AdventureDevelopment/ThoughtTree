# Decorations as a part of its own, 2026-12-27

## TL;DR

It holds. No contributor announces anything, the outline names no decoration, and only the rows that look different are told. The plain way (work out all again and compare) is too slow: 52 ms for every typed letter at 10,000 items. What works is each contributor giving its looks as a value that can be compared; then a tick and a typed letter cost what they did before (table 1). **It costs** 71 more lines of logic, about 2.7 MB at 10,000 items, and a third more time when all rows but one go. **It gains** that a stale look now shows in a test without a browser. **Two things bend the draft:** the row fetches its looks itself, so it is no longer dumb; and Decorations still asks, but each contributor once per pane and event instead of once per row.

Code: `spikes/decorations/`, a copy of `spikes/contributions/`. Earlier report: `docs/spikes/2026-12-26-contributions.md`.

## Times

Table 1: milliseconds with screen, AOT, two panes, every row drawn, median of 3 fresh pages (lowest to highest), headless Chromium, 4 cores, the three builds in turn. "Plain" is the first form tried, "Compared values" the final one.

| | Items | Earlier form | Plain | Compared values |
| --- | --- | --- | --- | --- |
| Opening | 1,000 | 1,048 (1,043 to 1,067) | 1,055 (1,054 to 1,075) | 1,075 (1,070 to 1,153) |
| Opening | 10,000 | 3,133 (3,105 to 3,138) | 3,217 (3,162 to 3,220) | 3,261 (3,244 to 3,289) |
| Tick | 1,000 | 0.55 (0.50 to 0.55) | 11.65 (11.65 to 11.75) | 0.40 (0.35 to 0.40) |
| Tick | 10,000 | 0.55 (0.50 to 0.55) | 124.55 (123.50 to 129.30) | 0.40 (0.35 to 0.40) |
| Ticking begins or ends | 1,000 | 38.60 (36.70 to 39.85) | 50.40 (49.95 to 51.35) | 45.25 (44.35 to 45.45) |
| Ticking begins or ends | 10,000 | 312 (312 to 315) | 487 (482 to 489) | 397 (394 to 405) |
| The same by a real tap | 1,000 | 47.50 (47.10 to 50.80) | 43.20 (43.10 to 45.10) | 35.50 (34.50 to 38.30) |
| The same by a real tap | 10,000 | 484 (484 to 493) | 465 (454 to 468) | 376 (373 to 377) |
| Typed letter in a title | 1,000 | 0.25 (0.25 to 0.25) | 5.35 (5.30 to 5.40) | 0.25 (0.25 to 0.30) |
| Typed letter in a title | 10,000 | 0.20 (0.20 to 0.25) | 52.35 (50.50 to 52.65) | 0.25 (0.25 to 0.25) |
| Letter in the search field | 1,000 | 36.35 (36.20 to 39.40) | 46.15 (46.05 to 46.35) | 44.75 (44.65 to 45.30) |
| Letter in the search field | 10,000 | 345 (342 to 352) | 445 (445 to 454) | 430 (420 to 433) |
| The same in the real field | 1,000 | 53.00 (52.60 to 58.60) | 47.30 (46.00 to 47.30) | 45.80 (45.00 to 46.40) |
| The same in the real field | 10,000 | 519 (516 to 521) | 476 (473 to 477) | 463 (458 to 468) |
| A tag added or taken away | 1,000 | 2.70 (2.70 to 2.75) | 7.55 (7.50 to 7.60) | 2.80 (2.80 to 2.85) |
| A tag added or taken away | 10,000 | 21.50 (21.40 to 21.80) | 74.80 (74.45 to 75.60) | 21.45 (20.95 to 22.00) |
| All rows but one go | 1,000 | 47 (47 to 54) | 48 (47 to 49) | 52 (52 to 53) |
| All rows but one go | 10,000 | 408 (402 to 416) | 504 (504 to 504) | 543 (525 to 553) |
| Memory after opening, .NET, MB | 1,000 | 16.5 | 16.7 | 16.7 |
| Memory after opening, .NET, MB | 10,000 | 114.2 | 116.7 | 116.8 |

As in the earlier report the event is sent straight to the store. When every row changes, that is unfair to the new form: each told row is then drawn on its own. After a real tap Blazor draws them all in one go, and the new form is the faster one; why the earlier form is slower by a real tap than without one, I did not look into. Changes that arrive from another device take the slower way. Why "all rows but one go" takes longer I did not look into either.

Table 2: two variants of the final form at 10,000 items, in turn with it in a run of their own.

| | Final form | Row with Fluxor's base class | With the contributor added last |
| --- | --- | --- | --- |
| Opening | 3,284 (3,236 to 3,302) | 3,393 (3,361 to 3,408) | 3,254 (3,244 to 3,283) |
| A tag added or taken away | 22.20 (21.80 to 22.90) | 22.10 (21.90 to 22.60) | 36.50 (36.15 to 37.30) |
| Memory after opening, .NET, MB | 116.8 | 126.5 | 116.8 |

Table 3: lines of code, without blank and comment lines, measuring code left out.

| | Earlier form | This form |
| --- | --- | --- |
| Logic, C# | 988 | 1,059 |
| of it general forms / outline / Decorations | 271 / 324 / – | 285 / 319 / 92 |
| Tags / Star / Search | 76 / 56 / 54 | 68 / 45 / 43 |
| Page, components, entries | 433 | 442 |

## Answers

**1. Does it hold?** Yes; all scenarios of the earlier spike pass, in the tests and in the browser. A row signs up with "item X in pane P" and is told its looks at once and after each change; its taps go to Decorations too. The outline's display and its smart component name no look. By the draft's words the row is neither smart nor dumb: it draws what the outline hands it, but fetches its looks through one general form (`IDecorations`). The check "only a place fetches without being smart" now has a second exception. Marking it as smart with Fluxor's base class is affordable (table 2).

**2. How does Decorations find out what changed?** It hears every event and takes from each contributor one small value per pane, such as "faded unless the title has 'book'". Equal to the one before: nothing to do. Different: it works out that pane's rows again and tells those that differ. That alone left a tick at about 17 ms at 10,000 items (one page, 2026-12-27, `harness/measure.mjs`, commit "looks as data"). So a value may also say which items it marks; if only those differ, only their rows are looked at. When the tree changes, the tree's own events name the items. This is no hidden announcement: nobody says that something changed, and the marked items are the data the look is worked out from. It has one gap, see "What breaks", 2.

**3. Every row, or one pane.** Both fit without anything extra: a value covers all items, and there is one per pane. Decorations knows panes by name, not what they show.

**4. A contributor added last** ("under which item does this stand") took one file and one line at the start of the app. Its look depends on another item, so it carries the tree in its value; every change of the tree then costs a look at all rows (table 2), a typed letter still nothing.

| Mistake | Where it shows |
| --- | --- |
| Brings a decoration the form does not have | Build |
| Reads a state or another item without carrying it in its value; changes its own set in place | Check on the code: "looks are data". Also in any test of the behaviour, as an old look |
| Its value never equals itself (carries a fresh list) | Looks right but works out everything at each letter; the same check, and one that asks each contributor twice |
| Its look depends on how many items are marked | Only a test of exactly that; no check finds it |
| Throws | First test that shows a row; it stops the tap and is not kept apart from the others |
| Not signed up at the start | Any test of its behaviour (by reading, not planted) |
| A new look the row has no markup for | Only the browser (by reading; the same in the earlier form) |

All but the first and the last two are planted in `Tests/Mistakes.cs`. In the earlier form a forgotten announcement showed only in the browser; the tests now sign up like a row and see only what they were told.

**5. A typed letter** costs nothing measurable in the final form: eight small questions, all answered as before.

## What breaks or bends

1. **"Tell, don't ask" holds for the rows, not for the contributors.** Decorations asks them, only far less often. To be told, it would need the announcement back.
2. **The marked items are a promise.** A contributor that marks items and also counts them keeps old looks on the other marked rows.
3. **A row is told from two sides,** its title by the outline and its look by Decorations. A rename during a search draws it twice, for a moment with the old highlight on the new title. Nothing in the picture fixes who hears an event first; here it is the outline, because Decorations starts with the first row. The other way round, rows about to go would be drawn once more for nothing.
4. **Decorations does know something about rows:** which ones signed up, though not their order or whether these are all. It keeps one entry per row, beside the outline's own list for drawing single rows.
5. **One item twice in one pane** would not work: the second row takes the first one's entry. No view does that so far.

## Where else the spike asks

- **The row asks the outline** for its title, its standing and the keyboard, and the outline works out which rows to draw again after each event. The same form fits best here: the row would be told both, and the outline's own list of drawn rows would go.
- **The outline asks each view source** after every event. That already is this form: a value per pane, compared with the one before.
- **The bar asks every command** whether it is available, and draws itself after every event, a typed letter included. The form would fit (a command says "one item, shown" as a value), but with six commands there is nothing to gain in time; I would leave it.

## Was the earlier form better?

It is shorter, and a little faster where many rows go at once. It is worse where the owner minded: the outline did two jobs, and each contributor needed a listener that could be forgotten. A middle way was not tried: the outline keeps asking for looks, but compares values instead of hearing announcements.

## Not tried

A phone; Firefox and Safari; only the rows near the screen; a contributor whose looks take long to work out; keeping a contributor that throws apart from the others; the real tree and storage that takes time; Decorations hearing an event before the outline.
