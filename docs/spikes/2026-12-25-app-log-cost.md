# What the app log costs, 2026-12-25

## TL;DR

An import, typing and a held arrow key take as long with the app log on as with it off, within the spread of the runs (table 1). A tap takes a little longer in every run, and the longest gap between two pictures while scrolling is longer, though most pictures come as fast as before (table 1). Off, the log listens to nothing and writes nothing. **None of this was measured on a phone.**

## How it ran

- Code: the app at d44c5f4, published without AOT, as the previews are. Headless Chromium of the session container (4 cores), viewport 390 × 800, main thread slowed 4 times (`Emulation.setCPUThrottlingRate`). Three runs each, off and on in turn, two browsers side by side.
- Files: `eng/phone-measurement/import_files.py`. An import is timed from the tap on Import to the message; every other time ends with the next picture.
- Held key, taps and scrolling: 508 rows on the screen, a copy of 5,000 thoughts with its first level open. 20,000 drawn rows, as the design note first planned, were not measured, because drawing them takes longer than a run may last (`docs/spikes/2026-12-22-large-outline-drawing.md`, table 1).

## Table 1: log off and on, main thread slowed 4 times, in milliseconds, three runs each

| What | Off | On |
| --- | --- | --- |
| Import of 5,000 thoughts | 2,999 / 3,411 / 3,190 | 3,235 / 3,402 / 3,166 |
| Import of 20,000 thoughts | 10,606 / 10,576 / 10,966 | 10,920 / 10,540 / 10,261 |
| Typing 200 characters | 6,995 / 7,963 / 7,487 | 7,721 / 8,265 / 7,331 |
| Arrow key held for 40 steps | 8,281 / 8,661 / 8,831 | 9,379 / 8,874 / 8,536 |
| Tap on a row, median of 9 | 180 / 200 / 200 | 230 / 234 / 219 |
| Longest gap between two pictures while scrolling | 30 / 33 / 26 | 72 / 54 / 68 |
| 95 % of the gaps while scrolling are shorter than | 20 / 20 / 20 | 21 / 23 / 20 |

- A tap reports the part and the row, writes its line before the work starts, and asks for the next picture. Which of these costs most was not examined.
- The longer gap is one picture in a scroll. A likely cause is the write that follows the taps within a second; not examined.

## What it showed about the log itself

The import of 20,000 thoughts left 16 lines named `import.`, among them how many thoughts were in after each second. The 40 steps of the held key are one line.
