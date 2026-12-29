# Proposal: what the red scenarios say about our structure

Tried on 2026-12-29 in throwaway copies; nothing is built. **The accepted scenarios and rules stay word for word.** The measure is the draft's line 13: delete a feature's folder and its line, and everything else still builds and passes.

## The two trials today

- **An invented feature "Tags" comes:** own folder, one line, menu entry, sheet, own specs. Red: ten menu scenarios, `FeatureRules` ("Tags -> Outline") and one browser spec. Tags may repair none of them: **the next feature with a menu entry is locked out.**
- **Export is taken off:** 13 scenarios are red; the tutorial's and two securing classes do not build.

## What each red one says

| Red | What is wrong | Principle | Change |
| --- | --- | --- | --- |
| Ten menu scenarios (nine accepted, D_202 in Focus is ours) | Our `SpecApp` fetches every feature by reflection, so each spec depends on all of them | Dependency inversion: whoever puts the app together hands the features in | A spec names its features; `Device` holds one sheet called "export", no others |
| Waiting import (two rows), the log's line after Back | The same. The code needs *a sheet*, never Export: `Covered` and Back know only the general form | Liskov: any sheet may stand there | With Export gone, a stand-in with the same command and sheet name takes its place |
| `FeatureRules`: Tags -> Outline | `OfferedLook`, `BarIconShape` and `Drawings` are forms for every feature, but stand in Outline's folder. An offered look also carried a link only Outline uses | Interface segregation | They move to `General`; the look loses the link |
| `ReachingTheExportByKeyboard` (ours, new) | It counts key presses across other features' entries, and an accepted scenario already proves the path | – | Delete it |

The reflection came with 23ba0ef on this branch, to save a line.

## Is the stand-in honest?

While Export exists, its spec folder puts the real one in; the stand-in plays only without it.

- **It hides:** that Export is offered. Export's own specs and the real app prove that.
- **It hides:** what features do to each other. Until now each new feature ran in every application spec; afterwards only in its own and in the browser specs, which run the real app.
- **It shows:** the menu does not stand alone yet. Focus, Open link and Import are fixed in `ItemMenu`; these scenarios need them, and that ends only when the three are rebuilt.

## The real app: one place for the order

New, beside the accepted ones: **"The item menu shows its entries in the decided order"** (D-59, D-167). It compares the real app's menu with D-167's list, entries not built yet included.

| Tried | Result |
| --- | --- |
| Tags before Export, as D-167 says | green, nothing else to change |
| Tags after Export | red; Tags moves its own line |
| "Labels", which D-167 does not know | red; the owner decides first |
| "Archive", which D-167 puts after Import | red; **Archive cannot repair it** |

The last one is a real fault in the code: `ItemMenu` puts Import behind everything offered (open/closed). Import has to become an offered entry before Archive comes. In VS Code each entry names its place; one decided order needs less. D-167 is provisional; if it changes, this list changes with it.

Four browser specs that exist prove the parts together: menu by keyboard, Export by keyboard, import from the menu, Back from a sheet.

## Proof

With these changes in the copy, no accepted scenario file touched:

| Trial | Result |
| --- | --- |
| "Tags" comes | every test green |
| Export goes, with its line and list entries | green except the three exceptions below and the folder rule |

15 planted faults (menu order, highlight, wrap, missing or doubled entries, waiting, log line, lost blank line): the scenarios find all 15 with Export, as before the change, and 14 without it. The 15th is exception 1.

`ReplayBudgets` failed once without Export (2.15, limit 2); four runs of that test alone passed. It failed once yesterday too.

## Exceptions, each for the owner

The texts themselves are about Export.

1. **`D_69_The_tutorial_s_text_is_the_document_the_app_writes…`:** "When the user exports it as Markdown". No stand-in can make that file. Either it moves word for word into Export's folder, or it stays and goes red with Export. If it moves, a new scenario at `Formats` keeps the tutorial's own promise: read and written again, the text is the same (tried; it finds the lost blank line).
2. **`ImportRoundTripProperties`:** export, import, export again. It needs both features.
3. **`AppLogPrivacyProperties`:** one run through many features; it expects the export's message in the log.

**Also red without Export:** the folder rule, because `Domain/Export` stays (owner, 2026-12-29) and tests of `Formats` lie in Export folders. That rule is ours; it takes a stored event's folder for a feature. Not solved.

**Later:** `D_202_The_export_works_with_the_keyboard_alone` calls Export "the entry above the last". With Archive after Import, D-167 itself contradicts that sentence.

## What only comes with the rebuild

The menu's movement stands at the menu with planted entries; "a title is saved first" at writing; Open link and Import at their own feature; the waiting import at Overlays. Until then the accepted scenarios guard all of it.

## Open for the owner

**Does an import that arrives wait while another sheet is open?** D-204 does not say. Accepted scenarios make it wait while a title, note or capture is written, while dragging, and behind the item menu, More and the export sheet. The draft (lines 170, 285) says it waits while somebody writes.

## Where it would go

On this branch, then into `main` with step 8 (menu), before the next feature. No accepted spec, decision or ADR changes.
