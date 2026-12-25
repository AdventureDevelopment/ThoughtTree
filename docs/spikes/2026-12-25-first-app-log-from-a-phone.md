# The first app logs from a phone: what a large import and its opening cost, 2026-12-25

## TL;DR

Opening a thought with thousands directly inside is the longest wait, and it grows in a straight line with the rows (tables 1 and 3). Most of it is Blazor building the rows, above all the small components nested in each row; the browser's layout is a small part, in the container (table 4) and on the phone (table 8). A row without nested components and the AOT build each roughly halve it (table 5). An import adds its thoughts in pieces and the app stays usable, but preparing the import sheet after reading is one block (tables 1 and 6), and a tap during that block closed the sheet, or changed an answer in it, unseen (table 7 and the points below it). The AOT build of release 1 does not build as the repository stands ("How the AOT build was made to work"). **The phone gives only the split between the app and the browser; the parts within the app were measured in a container.**

## How it ran

- **What the logs show:** app logs (D-205) of the owner's Android phone in Firefox, not slowed, from the preview of pull request #95, build effc1ef, and one later log of build f88cf17, both interpreted. Files of `eng/phone-measurement/import_files.py`: `20000-thoughts.md` and `49000-thoughts.md`, imported into an empty thought. One run each; the larger file three times, the first time cancelled, the third time with build f88cf17.
- **What was measured:** the client of effc1ef, published with `eng/deploy/publish-client.sh`, SDK 11.0.101, without AOT unless a table says otherwise. Session container with 4 cores, headless Chromium 159 and Firefox 162, viewport 390 × 800, main thread not slowed, the two browsers side by side. Each value is the median of three runs, with lowest and highest in brackets. Same steps as the owner: collapse all, import into the inbox, open the copy, open the menu, tap a row.
- **What is inferred** says so in the sentence.
- Files of other sizes come from the same script, with other numbers of thoughts; a tenth of a file's thoughts stand directly inside its top thought, without notes.
- Time stamps were added to a scratch copy, in `OutlineScreen.Nodes`, `OutlineLine`, `ActionLog` and `FileImport`; Blazor's `renderBatch` was timed from the page. "Picture" is the next animation frame and the message after it, as in the app log; the final painting is not in it.

## Table 1: what the logs show, in seconds

| Step | 20,000 thoughts | 49,000, cancelled | 49,000 | 49,000, build f88cf17 |
| --- | --- | --- | --- | --- |
| File picker open (the user's time) | 29.1 | 25.8 | 4.9 | 6.9 |
| Fetching the file | 0.05 | 0.08 | 0.03 | 0.05 |
| Reading, until the sheet | 2.45 | 6.42 | 5.99 | 5.43 |
| Standstill at the end of reading, as logged | 1.63 | 4.17 | 4.06 | 3.85 |
| Tap on Import until the next picture | 0.32 | - | 0.68 | 0.64 |
| Adding | 3.04 | - | 8.05 | 8.00 |
| App memory after adding | 115 MB | - | 199 MB | 199 MB |
| Opening the copy | 3.37 | - | 8.41 | 8.61 |
| Rows this added | 2,000 | - | 4,900 | 4,900 |
| Per added row, in milliseconds | 1.68 | - | 1.72 | 1.76 |

- The log counts a standstill up to 0.25 s too short: it subtracts one beat of its timer (`StandstillWatch`).
- Adding stays usable: a thought could be opened during the second import (table 2, single values).
- PF4 (10,000 events visible within 5 s) is met for adding in memory; nothing is stored on the device at this build.

## Table 2: later actions, from the logs

| Rows shown | Opening ⋯ More, in seconds | Longest stutter of a scroll, in seconds |
| --- | --- | --- |
| 108 | 0.05 and 0.07 | 0.033 |
| 2,003 | 0.24 | not logged |
| 5,009 | 0.54 | 0.020 |
| 5,016 (build f88cf17) | 0.54 | not logged |

- Scrolling is smooth also with the most rows; the one longer stutter fell into the end of an import (single values).

| Single values, during an import | Seconds |
| --- | --- |
| Opening a thought with 5 inside, second import (log lines 642.293 to 642.515) | 0.22 |
| Longest stutter of a scroll at the end of an import | 0.183 |

| With 5,009 rows shown, once each | Seconds |
| --- | --- |
| Opening the app log | 0.99 |
| Copying the log, until the sheet is closed | 0.53 |
| Collapsing the 4,900 rows | 0.87 |

## Table 3: opening by number of rows, measured, in milliseconds

| Rows added | Chromium | Firefox |
| --- | --- | --- |
| 500 | 598 (543-625) | 552 (545-595) |
| 1,000 | 994 (944-1,152) | 1,034 (995-1,131) |
| 2,000 | 1,624 (1,585-1,695) | 1,900 (1,837-1,915) |
| 4,000 | 3,360 (3,187-3,369) | 3,754 (3,709-3,877) |

- The time grows with the rows, not faster. The phone took about 1.8 times as long as Firefox here (2,000 rows, table 1 against this table).

## Table 4: the parts of opening 2,000 rows, measured, in milliseconds

| Part | Chromium | Firefox | Share, Firefox |
| --- | --- | --- | --- |
| Our list of all rows (`OutlineNodes`, `ShownNodes`) | 76 | 106 | 6 % |
| Building the rows (`OutlineLine`) | 360 | 436 | 25 % |
| Building the components nested in the rows | 739 | 919 | 53 % |
| Inserting into the page (`renderBatch`) | 171 | 187 | 11 % |
| Layout, until the picture | 118 | 73 | 4 % |
| Whole | 1,507 (1,397-1,569) | 1,739 (1,713-1,803) | |

- A later series than table 3, so its whole differs a little. Shares are of the whole; the medians of the parts do not add up exactly.
- Nested in each row: `FocusKeepingNode`, `NodeMark`, `FocusKeepingButton`, `MarkDrawing`, `FormattedInline`, `DynamicComponent` and the piece it shows.
- Later taps: most of selecting a row is the list of all rows, which every action builds anew:

| Selecting a row, 2,000 rows, Firefox | Milliseconds |
| --- | --- |
| Whole | 145 |
| Of it, the list of all rows | 102 |

- PF2 (display updated within 50 ms after an edit) is therefore likely missed in a large outline too (inferred; no edit was measured).

## Table 5: two ways to make a row cheaper, 2,000 rows, measured, in milliseconds

| What | Browser | As built | Row without nested components | AOT |
| --- | --- | --- | --- | --- |
| Opening | Chromium | 1,507 (1,397-1,569) | 867 (837-883) | 783 (779-784) |
| Opening | Firefox | 1,739 (1,713-1,803) | 940 (878-1,003) | 794 (710-916) |
| Opening ⋯ More | Chromium | 118 (75-166) | 92 (78-123) | 64 (54-134) |
| Opening ⋯ More | Firefox | 120 (112-202) | 142 (109-202) | 66 (61-149) |
| Preparing the sheet, both answers planned | Firefox | 658 (654-795) | 634 (626-721) | 333 (332-335) |

- Both ways draw every row, so the wait still grows with the rows. They were not measured together.
- Opening ⋯ More does not gain from the simpler row: no row is drawn again, only the list is built.

## Table 6: preparing the sheet after reading, 20,000 thoughts, measured, in milliseconds

| Part | Chromium | Firefox | In pieces |
| --- | --- | --- | --- |
| Parsing (`FileReading.InSlicesAsync`) | 371 | 562 | yes |
| All headings as bold lines, for "keep as one note" (`PastedHeadings.AsBoldLines`) | 184 | 380 | no |
| Headings as thoughts (`PastedHeadings.From`) | 11 | 13 | no |
| Both answers planned (`ImportPlanner.PlanInside`, twice) | 468 | 658 | no |
| Planned again after the tap on Import (`FileImport.AddAsync`) | 79 | 158 | no |

- The pieces of an import last 0.05 s (`ImportSlices`); the last four rows are outside them. They run in `FileImport.TakeFile` through `SheetMaker.Visit(ReadDocument.Text)`, and in `AddAsync`.
- They are loops over lines or thoughts, so they can take the step form of `DocumentReading` (inferred). Preparing only the preselected answer would be less work, but the sheet checks both plans against `DocumentBounds`.

## Table 7: a tap during the standstill, 49,000 thoughts, one run each

| Browser | Sheet afterwards | First touch arrives on | Wait named by the log |
| --- | --- | --- | --- |
| Owner's phone, Firefox | closed | not logged | none |
| Container, Chromium | closed | the sheet's backdrop | 0.47 s |
| Container, Firefox | closed | the sheet's backdrop | none |

- The browser holds the tap until the app is free; the sheet is on the page by then, so its backdrop (`SheetFrame.razor`) gets the tap and closes it, and the file is dropped.
- Firefox stamped the held tap when it delivered it, so neither the log's `waited` nor a comparison of time stamps can tell that it began earlier. The tap in the container came from the test driver.
- The capture sheet, export, the app log and both menus have the same kind of backdrop; there it takes a second tap while the app is slow (inferred from the code).
- A rule that would cover both browsers: the whole sheet takes taps only once it has been on screen for a short time; a held tap also changed the answer about headings, in both browsers (one run each) and in the owner's third log. Not built.

## Table 8: app and browser on the phone, build f88cf17, one run each, in seconds

| Action | Until the app was finished | Style and layout, until the picture | Whole |
| --- | --- | --- | --- |
| Opening the copy, 4,900 rows | 8.10 | 0.51 | 8.61 |
| Opening ⋯ More, 5,016 rows | 0.53 | 0.00 | 0.54 |
| Tap on Import | 0.64 | 0.01 | 0.64 |

- The line `app.finished` of this build is the start of the next animation frame, so the first column includes inserting into the page, and the final painting is in neither. While an import adds thoughts, the second column can include a piece of that work.
- For the copy, style and layout are 6 % of the whole, close to the share of Firefox in table 4. The parts within the app are not logged.

## Table 9: opening the app on the phone, build f88cf17, one run

| Since the page was opened | Seconds |
| --- | --- |
| First answer of the server | 0.52 |
| Files fetched, partly from the network, partly from the cache | 2.61 |
| App started | 2.99 |
| Tree shown, 115 rows | 3.70 |

- Not a check of PF8 or PF9: the files came from both sources, and release 1 is to be AOT, with a larger download. PF1 needs a tree of 10,000 items.

## Table 10: the checks of the log itself on the phone

| Check | Result |
| --- | --- |
| Log an import and copy it | works, builds effc1ef and f88cf17 |
| The last lines after the owner ended the browser during an import | kept, next start says `previous=not-closed`, build f88cf17 |
| A reload | next start says `previous=closed`, build f88cf17; once `previous=not-closed`, unexplained, its lines were cleared |
| The device ends the app by itself; closing the tab; how it feels with the log on and off | not checked |

## What this means for the open options

Options of "How a large outline is drawn, and the bounds of an import" (`docs/plan/next-work.md`), no decision; their times are in `2026-12-22-large-outline-drawing.md`, table 1.

- **Level by level:** no help for one thought with thousands directly inside; all its rows are on one level.
- **Portions from top to bottom:** first rows soon, the whole wait not shorter; later taps stay as slow as in table 2.
- **Only the rows near the screen:** removes nearly all of the wait for opening (inferred from table 3), but the wait of a tap only if the list is built for those rows alone.
- **A simpler row, and AOT:** table 5; neither changes what the user sees. The owner left the simpler row out (2026-12-25).
- **Bounds:** the largest file worked on this phone (table 1). Open: files of 20 MB, 100 levels, "Expand all", other phones.

## How to repeat the row without nested components

An experiment, not a proposal for the final code: it breaks the rule on operators in markup, and a title that is one formatted part would show its Markdown. In `OutlineLine.razor`, in the branch of a line that is not edited:

```diff
-<FocusKeepingNode class="@this.NodeClass" ... OnClick="this.Tap">
-    <NodeMark Mark="this.Node.Mark" OnToggle="this.Toggle" />
+<div @onmousedown:preventDefault @onclick="this.Tap" class="@this.NodeClass" ...>
+    @if (this.Node.Mark is Mark.Dot)
+    {
+        <span class="mark-dot" ...><svg class="mark dot-mark" ...><path d="@Drawings.Dot" /></svg></span>
+    }
+    else
+    {
+        <button type="button" class="mark-arrow" ... @onmousedown:preventDefault @onclick="this.Toggle" @onclick:stopPropagation><svg ...><path d="..." /></svg></button>
+    }
...
-<FormattedInline Parts="this.Node.FormattedTitle" />
+@if (this.Node.FormattedTitle.Count == 1) { @this.Node.Title.Text } else { <FormattedInline Parts="this.Node.FormattedTitle" /> }
...
-</FocusKeepingNode>
+</div>
```

"..." stands for the attributes that `NodeMark`, `MarkDrawing` and `FocusKeepingButton` write at effc1ef.

## How the AOT build was made to work

- `dotnet workload install wasm-tools`, then `dotnet publish` with `-p:RunAOTCompilation=true` fails on a clean tree: "Could not load file or assembly 'ThoughtTree.Domain'" while compiling `ThoughtTree.Client.App.dll`. With the workload installed, the interpreted build publishes, but the app fails at its start with the same message.
- Seen: `ThoughtTree.Domain.dll` is in `obj/Release/net11.0/linked`, but not in `obj/Release/net11.0/wasm/for-publish/aot-in`. Client does not reference Domain, and `DisableTransitiveProjectReferences` in `src/Directory.Build.props` keeps it that way. That this setting is the cause is inferred.
- No workflow installs the workload or builds with AOT, so CI does not show it.
- For the measurement only, in the scratch copy: a reference in `ThoughtTree.Client.csproj`, and `-p:RestoreLockedMode=false`, because the lock file does not know it. ADR-027 and ADR-053 forbid this reference, so the real build needs another way.

```xml
<ProjectReference Include="..\ThoughtTree.Domain\ThoughtTree.Domain.csproj" />
```

| | Interpreted | AOT |
| --- | --- | --- |
| `dotnet.native.wasm`, not compressed | 3.2 MB | 22.5 MB |
| Publishing, on this container | 57 s | 4 min |

The compressed download was not compared with PF5.

## Limits

- One phone and one browser; the phone's logs are single runs. The phone splits the time only between the app and the browser (table 8); the parts within the app are inferred from Firefox in the container (table 4).
- The two browsers ran side by side, and the time stamps add a little to every row.
- Rows with notes, writing in a large outline and "Expand all" were not measured.
