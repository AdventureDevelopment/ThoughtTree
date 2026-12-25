# What the app log costs, 2026-12-25

## TL;DR

Switched off, as users have it, the log costs nothing against main that can be told from the spread (tables 2 and 4). Switched on, a tap takes a little longer; scrolling, an import, typing and a held arrow key do not (tables 1, 2 and 4). The app starts as fast as before (table 5). The first version cost more; two causes were removed, and a third that cost time even with the log off (table 3). What is left of a tap is mostly the write before the work starts, which is there so that the line survives a crash. Since the log asks for the cause of a command when it runs, a tap costs no more than before; the difference lies within the spread (table 6). **None of this was measured on a phone.**

## How it ran

- Published without AOT, as the previews are. Headless Chromium of the session container (4 cores), viewport 390 × 800, two browsers side by side. Main thread slowed 4 times (`Emulation.setCPUThrottlingRate`) unless a table says otherwise.
- Files: `eng/phone-measurement/import_files.py`. An import is timed from the tap on Import to the message; every other time ends with the next picture. 508 rows: a copy of 5,000 thoughts with its first level open.
- "Before" is the app at d44c5f4, "after" the app with the three causes removed, "main" 67f2878.
- Taps in pairs: log on and off in turn within one page, 72 taps each per page, 14 pages, "before" and "after" side by side. Between two pages the times differ more than between on and off, so single pages do not compare.

## Table 1: before, log off and on, in milliseconds, three runs each

| What | Off | On |
| --- | --- | --- |
| Import of 5,000 thoughts | 2,999 / 3,411 / 3,190 | 3,235 / 3,402 / 3,166 |
| Import of 20,000 thoughts | 10,606 / 10,576 / 10,966 | 10,920 / 10,540 / 10,261 |
| Typing 200 characters | 6,995 / 7,963 / 7,487 | 7,721 / 8,265 / 7,331 |
| Arrow key held for 40 steps, 508 rows | 8,281 / 8,661 / 8,831 | 9,379 / 8,874 / 8,536 |
| Longest gap between two pictures while scrolling | 30 / 33 / 26 | 72 / 54 / 68 |

- Not measured again after the change, except scrolling (table 2): the change only takes work away from them.

## Table 2: taps and scrolling, 508 rows, in milliseconds

| What | Before | After |
| --- | --- | --- |
| Tap, on minus off, median of 14 pages (lowest to highest) | 15.5 (4 to 21) | 11 (-5 to 21) |
| Longest gap in four scrolls, log on, lowest to highest run | 62 to 74 (3 runs) | 23 to 29 (12 runs) |
| The same, log off | 23 to 26 (3 runs) | 21 to 31 (12 runs) |
| The same, main | 25 to 26 (3 runs) | 22 to 33 (12 runs) |

- The first 8 of the 12 runs still counted the rows on every action (table 3).

Tap with the log off against main, median of each page:

| | Milliseconds |
| --- | --- |
| Rows still counted on every action: main | 200 / 188 / 186 / 191 / 190 / 181 / 177 / 180 |
| Rows still counted on every action: log off | 204 / 201 / 192 / 189 / 189 / 197 / 197 / 210 |
| After: main | 148 / 143 / 163 / 156 / 152 / 175 / 162 / 146 / 146 / 141 |
| After: log off | 170 / 161 / 160 / 141 / 141 / 146 / 140 / 156 / 160 / 153 |

## Table 3: the parts, in milliseconds, one page, median of 26 taps

| Part | Before | After |
| --- | --- | --- |
| Put the page of up to 100 lines into text | 4.9 | 0.8 |
| Hand it to the browser's storage, with the commit | 3.0 | 2.9 |
| Tell C# what was tapped | 2.3 | 2.0 |
| Find the row's place in the page | 1.2 | 1.1 |
| Tell C# that the tap has passed | 1.4 | 1.0 |
| Ask for the next picture | 0.8 | 0.7 |
| The standstill timer, per tick of 250 ms | not measured | below 0.1 |
| First report of a scroll, once per loading | 52.3 | 4.2 |
| Later reports of a scroll | 3.2 to 3.9 | 2.2 to 8.1 |

- Text: every write formatted all lines of the page anew; now a line keeps its text until its count changes.
- First report of a scroll: it came as a JSON object, whose reading is prepared on first use; the reports now pass plain values. The gap came after the scroll had ended.
- With the log off: every action counted the rows of all nodes. Now only a logged picture counts, and only nodes that are new. Table 2 shows the difference to main before and after; the counting itself was not timed.
- The write stays before the work, and the row is looked up at the tap, because after it the row may have moved.

## Table 4: 20,108 rows, main thread not slowed, in milliseconds, four runs each, a new browser per run

| What | Main | Off | On |
| --- | --- | --- | --- |
| One step of a held arrow key, median of 20 | 582 / 550 / 621 / 502 | 523 / 506 / 726 / 601 | 607 / 468 / 771 / 517 |
| Tap, median of 8 | 424 / 344 / 371 / 365 | 356 / 363 / 376 / 373 | 437 / 371 / 541 / 387 |

- Finding the row grows with the outline: about 9 ms of a tap here (own timing, one page).

## Table 5: the start of the app, before and after the log shows the parts of the opening, in milliseconds, median (lowest to highest)

| What | Before | After |
| --- | --- | --- |
| First picture with the tree, log off, 14 loadings | 2,872 (2,696 to 2,932) | 2,832 (2,736 to 3,088) |
| Dragging ready, log off, 14 loadings | 3,010 (2,827 to 3,084) | 2,987 (2,869 to 3,249) |
| First picture with the tree, log always on, 10 loadings | 3,100 (2,868 to 3,352) | 3,132 (2,800 to 3,776) |
| Dragging ready, log always on, 10 loadings | 3,271 (2,996 to 3,536) | 3,327 (2,987 to 3,999) |

- Reloads with the files in the cache, before and after in turn. "Before" is the app at effc1ef. Starting the whole log earlier made dragging ready later, so only the page's listener starts earlier, and only where the log always runs.

## Table 6: before and after the log asks for the cause, in milliseconds

"Before" is `main` at 609e0d1, "after" the branch `claude/review-app-log` at 9334f93 (card C of `docs/reviews/2026-12-25-app-log.md`). Both published without AOT, SDK 11.0.101, headless Chromium slowed 4 times, viewport 390 × 800, the two side by side.

| What | Before | After |
| --- | --- | --- |
| Tap, on minus off, median of 8 pages (lowest to highest) | 9.7 (7.2 to 16.7) | 8.4 (5.5 to 11.2) |
| Tap with the log off, median of 8 pages | 141 | 142 |
| Arrow key held for 40 steps, log off, 3 runs | 1,872 / 1,919 / 1,905 | 1,928 / 1,928 / 1,907 |
| The same, log on | 1,928 / 2,017 / 1,927 | 1,877 / 1,986 / 1,917 |

- Taps in pairs as for table 2, with fewer of them: 54 counted taps each with the log on and off per page, 616 rows, from the press until the next picture. The log was switched in its sheet, not by the address.
- The held key ran in the tutorial's tree; each value is the median of 5 holds. It is not comparable with table 1, which had 508 rows.
- A typed key was not measured: the log calls nothing in C# for it, before or after.

## What it showed about the log itself

The import of 20,000 thoughts left 16 lines named `import.`, among them how many thoughts were in after each second. The 40 steps of the held key are one line.
