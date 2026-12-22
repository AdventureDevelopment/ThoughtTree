# Large outlines and large imports: what costs time, 2026-12-22

## TL;DR

Drawing the rows is by far the longest part of a large import; reading and storing are fast (tables 1 and 2). Drawing only the rows near the screen has the shortest wait; portions from top to bottom show rows at once but take longest in total; level by level still freezes for as long as its largest level takes (table 1). An indicator moved only by a CSS `transform` keeps moving while the app stands still, the browser's own progress bar does not (table 3). Very deep nesting ends the browser tab, in the outline and in a note (table 4). **None of this was measured on a phone.**

## How it ran

- Code: scratch copies of the app at 2da3f63, thrown away; built as Release without AOT, as the previews are. Headless Chromium of the session container (4 cores), viewport 390 × 800, main thread slowed 4 times (`Emulation.setCPUThrottlingRate`) unless a table says otherwise. One run each, so small differences mean nothing.
- Drawing: the thoughts were stored before; "Expand all" on one collapsed thought drew them. Two trees: 3 levels (500 groups of 9 at 5,000), and 8 levels (3 inside each). A freeze is the longest time in which no other script ran. A tap is counted from the pointer event to the next picture with the row selected.
- "Unchanged rows not redrawn": rows whose content is the same as before are skipped; as built, every action draws every row again.

## Table 1: drawing, 1,000 / 5,000 thoughts, in seconds

| Way | First rows | Longest freeze | Total | Tap meanwhile | Later tap |
| --- | --- | --- | --- | --- | --- |
| As built | 3.7 / 15.5 | 3.7 / 15.5 | 3.7 / 15.5 | not possible | 1.0 / 3.8 |
| As built, unchanged rows not redrawn | 3.0 / 12.2 | 3.0 / 12.2 | 3.0 / 12.2 | not possible | 0.3 / 0.8 |
| Level by level, 3 levels | 2.7 / 11.2 | 2.5 / 10.6 | 2.7 / 11.2 | 0.5 / 1.5 | 0.2 / 0.9 |
| Level by level, 8 levels | 0.2 / 0.8 | 2.1 / 12.3 | 3.9 / 16.0 | 0.2 / 2.4 | 0.2 / 0.8 |
| Portions of 50 rows, top to bottom | 0.3 / 0.7 | 0.5 / 1.1 | 4.6 / 22.0 | 0.4 / 0.9 | 0.2 / 0.8 |
| Only rows near the screen | 0.7 / 1.6 | 0.7 / 1.6 | 0.7 / 1.6 | no meanwhile | 0.3 / 0.8 |

- The ways below the second row include "unchanged rows not redrawn"; without it, portions took 10.2 s in total at 1,000.
- Rows already shown jump only level by level, when later levels push in between (8 levels: 16,200 and 81,675 pixels). With 3 levels the browser showed nothing before the last level was in.
- Only rows near the screen: after a jump to the middle, the screen was empty for 0.25 s. Blazor's `Virtualize` writes inline styles, which `style-src 'self'` (ADR-045) blocks. The prototype had rows of one height and left out dragging, keyboard and screen readers.
- About 0.8 s of a later tap at 5,000 remains in every way: each action builds all rows of the outline anew before anything is drawn.

## Table 2: reading and storing, in seconds

| Thoughts | File | Read, Markdown | Read, OPML | Store in one step |
| --- | --- | --- | --- | --- |
| 1,000 | 0.1 MB | 0.2 | 0.1 | 0.2 |
| 5,000 | 0.6 MB | 0.7 | 0.3 | 0.8 |
| 20,000 | 2.4 MB | 2.2 | 0.9 | 3.9 |
| 50,000 | 6 MB | 4.3 | 1.2 | 10.5 |
| 50,000 | 20 MB | 5.3 | not measured | 10.7 |

- 20 MB, Markdown: stored in slices of 200 thoughts 12.9 s, longest slice 0.4 s. WebAssembly memory: 131 MB with the file, 271 MB with file, plan and one copy of the tree, 326 MB with a second copy.

## Table 3: an indicator during a freeze of 10.8 s (5,000 rows)

| Indicator | Moved |
| --- | --- |
| Element moved by a CSS animation of `transform` | yes, through the whole freeze, at 60 pictures a second |
| Element moved by a CSS animation of `margin-left` | no |
| The browser's `<progress>` without a value | no |

- Chromium only; Firefox, Safari and a phone are open.

## Table 4: nesting, main thread not slowed

| What | Drawn | Browser tab ended |
| --- | --- | --- |
| Levels of thoughts in the outline | 600 | 1,500 |
| Nested list in a note, opened in Focus | 300 | 1,000 (`- ` repeated on one line) |
| Nested quotes in a note, opened in Focus | 1,000 | 3,000 (`>` repeated on one line) |
