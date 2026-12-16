# Spike: table look while writing a note (2026-12-15)

Disposable build for decision 3 A of `docs/design/2026-12-14-markdown.md`: the owner tries how a Markdown table looks while writing, on the Fairphone 5 (Firefox and Chrome for Android, TalkBack) and the tablet (on-screen and hardware keyboard). Not part of `src/` or the gate; its pull request only builds the preview and is closed, not merged.

Built to the owner decisions of 2026-12-15: decorations on the text, not a block widget (pipes hidden, cells as spans in columns, the delimiter line as a thin rule, the header line bold; the text stays in the editor); the table turns back into its Markdown text as soon as the selection touches any of its lines; cells wrap within their column, with no sideways scroll; CodeMirror's Lezer parser decides what counts as a table; links and formatting in a drawn cell show formatted but can't be clicked (a tap puts the caret there).

- Page: `/spike/note-table.html` on the preview. Pick a sample note at the top; "Reset note" brings back its text. The panel under the note shows the caret's line and column, how many tables are drawn, how long the last drawing took, CSP violations and the user agent.
- `src/table.js`: the table drawing (a ViewPlugin over the visible ranges). `src/markers.js` and `src/editor.js` are copies of `eng/note-editor/src` (pull request #80) with the table plugin added. Inside a drawn table the formatting marks stay hidden; a touched table shows plain Markdown in monospace. A table is drawn only while the editor isn't focused or the selection is outside it.
- Column widths: each column's base width comes from its longest word (2 to 8 characters), and its share of the free space from its longest cell. A right-to-left table (first letter Arabic, Hebrew and similar) gets `dir="rtl"`, so the first column sits on the right. Alignment colons (`:---:`, `---:`) are applied.
- `build.mjs` bundles to `page/note-table.js`; `generate-css.mjs <site>` writes `page/codemirror.css` (headless Chromium). Both are committed, so the preview build needs neither npm nor a browser. `check.mjs <site> [firefox]` takes screenshots at 360 and 800 px, light and dark, before and after a tap on a cell, and writes `results/report.json` (Chromium only on 2026-12-15; this container has no Firefox).

```bash
npm ci --ignore-scripts && node build.mjs
spikes/note-table/preview-site.sh <site>        # from the repository root
node generate-css.mjs <site> && cp page/* <site>/spike/ && node check.mjs <site>
```

## What to try, and what to watch for

| Try | Watch for |
| --- | --- |
| Tap a word in a drawn cell (plain table, then bold, code and a link) | Does the caret land on the word you tapped once the table turns into text, or does it jump? Does the table move under your finger? Does a tap on the link only place the caret? |
| Write in the table, then tap the line above or below it | Does it switch back to the drawn look straight away? Is the switch calm or jumpy, with the on-screen keyboard open and with the hardware keyboard? |
| Arrow keys (tablet keyboard) from the line above into the table and out again | Does it turn into text as the caret enters and back as it leaves? |
| TalkBack on a drawn table | How are the cells read, given that the pipes are gone? Can you tell where one cell ends and the next starts? Is a touched table read as Markdown text? |
| Wide table, phone upright and sideways | No sideways scroll. Are the columns still readable? With 7 columns at phone width, words break inside narrow columns. Is that acceptable, or does a wide table need another look? |
| Right to left | Arabic and Hebrew tables: does the first column sit on the right, is the text right-aligned, does the caret go to the tapped letter? |
| Malformed tables | Only real tables are drawn (missing delimiter line, or fewer delimiter columns than header columns, stays plain text). Missing cells leave the row shorter, extra cells are drawn after the last column, an escaped pipe stays text. |
| Dark mode (system setting) | Rule, cell lines and header contrast. |
| Long note, 80 tables | Scroll fast and write in a table near the end: stutter? Drawing time in the panel (Chromium headless at 360 px: under 1 ms per update). |
