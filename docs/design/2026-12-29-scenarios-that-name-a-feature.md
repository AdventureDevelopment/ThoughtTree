# Proposal: what the red scenarios say about our structure

Tried on 2026-12-29 in throwaway copies and on `claude/spike-scenarios`; nothing is built. [Reviewed](../reviews/2026-12-29-what-the-red-tests-say-review.md): holds with changes, carried in below. **The accepted scenarios and rules stay word for word.** The measure is the draft's line 13: delete a feature's folder and its line, and everything else still builds and passes.

## The two trials today

- **An invented feature "Tags" comes:** own folder, one line, menu entry, sheet, own specs. Red: ten menu scenarios, `FeatureRules` ("Tags -> Outline") and one browser spec: **the next feature with a menu entry is locked out.**
- **Export is taken off:** 13 scenarios are red; the tutorial's and two securing classes do not build.

## What each red one says

| Red | What is wrong | Principle | Change |
| --- | --- | --- | --- |
| Ten menu scenarios (nine accepted, D_202 in Focus is ours) | Our `SpecApp` fetches every feature by reflection, so each spec depends on all of them | Dependency inversion: whoever puts the app together hands the features in | A spec names its features; `Device` holds one sheet called "export", no others |
| Waiting import (two rows), the log's line after Back | The same. The code needs *a sheet*, never Export: `Covered` and Back know only the general form | Liskov: any sheet may stand there | With Export gone, a stand-in with the same command and sheet name takes its place |
| `FeatureRules`: Tags -> Outline | `OfferedLook` and `BarIconShape` are forms for every feature, but stand in Outline's folder. An offered look also carried a link only Outline uses | Interface segregation | They move to `General`, without the named icons; the look loses the link |
| `ReachingTheExportByKeyboard` (ours, new) | Its step asks for the third entry, not for Export | – | It presses Arrow Down until Export has the keyboard |

## The stand-in is an exception

The accepted words force its name ("[Focus], Export, Import"). While Export exists, its spec folder puts the real one in; the stand-in plays only without it.

- **It hides:** that Export is offered. For the three sheet scenarios that does not matter: the code needs any sheet. For the ten menu scenarios it turns a correct red green, because without Export the real menu shows no Export. **Whether these ten may go red is with the owner.**
- **It hides:** what features do to each other. Afterwards a new feature runs only in its own specs and in the browser. One fault nobody found then: a listener that gives a command of the user writes a false log line. A new rule forbids it; no listener does it today.
- **It shows:** the menu does not stand alone yet. Focus, Open link and Import are fixed in `ItemMenu`; these scenarios need them, and that ends only when the three are rebuilt.

## The real app: one place for the order

New, beside the accepted ones: **"The item menu shows its entries in the decided order"** (D-59, D-167). It compares the real app's menu with D-167's list, entries not built yet included, "…" left out, and also commands that are not available at the moment.

| Tried | Result |
| --- | --- |
| Tags before Export, as D-167 says | green, nothing else to change |
| Tags after Export | red; Tags moves its own line |
| "Labels", which D-167 does not know | red; the owner decides first |
| "Archive", which D-167 puts after Import | red; **Archive cannot repair it** |

The last one is a real fault in the code: `ItemMenu` puts Import behind everything offered (open/closed). Import has to become an offered entry before Archive comes. D-167 is provisional; if it changes, this list changes with it.

## Proof

With these changes, no accepted scenario file touched:

| Trial | Result |
| --- | --- |
| "Tags" comes | every test green |
| Export goes | red: four architecture rules ([second note](2026-12-29-what-the-architecture-rules-say.md)); three exceptions below cannot build; the rest green |

15 planted faults (menu order, highlight, wrap, missing or doubled entries, waiting, log line, lost blank line): the scenarios find all 15 with Export, as before the change, and 14 without it. The 15th is exception 1.

`ReplayBudgets`, which measures time, failed once beside other load.

## Exceptions, each for the owner

The texts themselves are about Export.

1. **`D_69_The_tutorial_s_text_is_the_document_the_app_writes…`:** "When the user exports it as Markdown". No stand-in can make that file. Either it moves word for word into Export's folder, or it stays and goes red with Export. If it moves, a new scenario keeps the tutorial's own promise: its tree, written as a document, is its text (tried).
2. **`ImportRoundTripProperties`:** export, import, export again. It needs both features.
3. **`AppLogPrivacyProperties`:** one run through many features; it expects the export's message in the log. A new feature is not in it either, so each needs a privacy run of its own.

**Later:** `D_202_The_export_works_with_the_keyboard_alone` calls Export "the entry above the last". With Archive after Import, D-167 itself contradicts that sentence.

## What only comes with the rebuild

The menu tested alone with planted entries, Open link and Import at their own features, the waiting import at Overlays. Until then the accepted scenarios guard it.

## Open for the owner

**Does an import that arrives wait while another sheet is open?** D-204 does not say. Accepted scenarios make it wait while a title, note or capture is written, while dragging, and behind the item menu, More and the export sheet. The draft (lines 170, 285) says it waits while somebody writes.

## Where it would go

On this branch, then into `main` with step 8 (menu), before the next feature. No accepted scenario changes its words. Those that move are listed in the pull request (ADR-099), with `LogLineRules` and `LogWordRules`, which this branch made wider.
