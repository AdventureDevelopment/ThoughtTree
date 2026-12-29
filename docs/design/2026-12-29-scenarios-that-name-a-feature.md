# Proposal: what the red scenarios say about our structure

Tried on 2026-12-29 on `claude/spike-scenarios`; nothing is built. [Reviewed](../reviews/2026-12-29-what-the-red-tests-say-review.md): holds with changes, carried in below. **The accepted scenarios and rules stay word for word**, except ten menu scenarios, by the owner's word of 2026-12-29 ([the list](2026-12-29-ten-menu-scenarios.md)). The measure is the draft's line 13: delete a feature's folder and its line, and everything else still builds and passes, but for the one test below.

## The two trials today

- **An invented feature "Tags" comes:** own folder, one line, menu entry, sheet, own specs. Red: ten menu scenarios, `FeatureRules` ("Tags -> Outline") and one browser spec: **the next feature with a menu entry is locked out.**
- **Export is taken off:** 13 scenarios are red; the tutorial's and two securing classes do not build.

## What each red one says

| Red | What is wrong | Principle | Change |
| --- | --- | --- | --- |
| Ten menu scenarios (nine accepted, D_202 in Focus is ours) | Each wrote out the whole menu, and our `SpecApp` fetches every feature by reflection | Dependency inversion: whoever puts the app together hands the features in | They check what their title says and run without a feature; one test carries that everything is there |
| Waiting import (two rows), the log's line after Back | The same. The code needs *a sheet*, never Export: `Covered` and Back know only the general form | Liskov: any sheet may stand there | With Export gone, a stand-in with the same command and sheet name takes its place |
| `FeatureRules`: Tags -> Outline | `OfferedLook` and `BarIconShape` are forms for every feature, but stand in Outline's folder. An offered look also carried a link only Outline uses | Interface segregation | They move to `General`, without the named icons; the look loses the link |
| `ReachingTheExportByKeyboard` (ours, new) | Its step asks for the third entry, not for Export | – | It presses Arrow Down until Export has the keyboard |

## The stand-in is an exception

It is left for three places that need any sheet: the two scenarios of the waiting import, in their row "has the export sheet open", and the log's line after Back. While Export exists, its spec folder puts the real one in. A sheet with a neutral name would do, since the code never asks for Export; only the row's name, one Given and the log line looked for ("app.export.open") would change.

- **It hides** what features do to each other. Afterwards a new feature runs only in its own specs and in the browser. One fault nobody found then: a listener that gives a command of the user writes a false log line. A new rule forbids it; no listener does it today.
- **The menu does not stand alone yet.** Focus, Open link and Import are fixed in `ItemMenu`. "No second import is offered" is about Import and goes with it when Import becomes a command of its feature.

## The one test

**"The item menu shows every entry that is built, in the decided order"** (D-59, D-167): the real app with all features. It names a missing entry, one D-167 does not know, and a wrong order. A second one checks the order of commands not available at the moment.

| Tried | Result |
| --- | --- |
| Export taken off | red: "Export is missing" |
| Tags before Export, as D-167 says | green |
| Tags after Export | red; Tags moves its own line |
| "Labels", which D-167 does not know | red; the owner decides first |
| "Archive", which D-167 puts after Import | red; **Archive cannot repair it** |

The last one is a real fault in the code: `ItemMenu` puts Import behind everything offered (open/closed). Import has to become an offered entry before Archive comes.

How a new feature's entry gets into this test: [in the list](2026-12-29-ten-menu-scenarios.md).

## Proof

With these changes:

| Trial | Result |
| --- | --- |
| "Tags" comes | every test green |
| Export goes | red: the one test and two architecture rules ([second note](2026-12-29-what-the-architecture-rules-say.md)); three exceptions below cannot build; the rest green |

15 planted faults (menu order, highlight, wrap, missing or doubled entries, waiting, log line, lost blank line): with Export the scenarios find all 15; without it 12, because the other three need an entry of a feature, and none is left.

## Exceptions, each for the owner

1. **`D_69_The_tutorial_s_text_is_the_document_the_app_writes…`:** "When the user exports it as Markdown". Either it moves word for word into Export's folder, or it stays and goes red with Export. If it moves, a new scenario keeps the tutorial's own promise (tried).
2. **`ImportRoundTripProperties`:** export, import, export again. It needs both features.
3. **`AppLogPrivacyProperties`:** one run through many features; it expects the export's message in the log. A new feature is not in it either, so each needs a privacy run of its own.

**Later:** `D_202_The_export_works_with_the_keyboard_alone` calls Export "the entry above the last". With Archive after Import, D-167 itself contradicts that sentence.

## What only comes with the rebuild

The menu tested alone with planted entries, Open link and Import at their own features, the waiting import at Overlays. Until then the accepted scenarios guard it.

## Open for the owner

**Does an import that arrives wait while another sheet is open?** D-204 does not say. Accepted scenarios make it wait while a title, note or capture is written, while dragging, and behind the item menu, More and the export sheet. The draft (lines 170, 285) says it waits while somebody writes.

## Where it would go

On this branch, then into `main` with step 8 (menu), before the next feature. The nine accepted menu scenarios and those that move are listed in the pull request (ADR-099), with `LogLineRules` and `LogWordRules`, which this branch made wider.
