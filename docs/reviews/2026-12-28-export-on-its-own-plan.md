# Export on its own: the plan over all steps

TL;DR: Export is rebuilt inside the running app as a feature that knows neither the app log nor another feature; the user notices nothing. It announces what happened; the log, the sheet and the message hear it. A throwaway trial of the two riskiest points comes first: the sheet drawn from the list, with redraw and keyboard, and the app without Export's line. Five kinds of things stay outside Export's folder: one card for the owner.

- Sources: the owner's yes of 2026-12-28 (its content: first section of the decisions list); the draft of the client architecture and `docs/plan/handover-2026-12-27.md`, both on `claude/docs-2026-12-25b`; `docs/design/2026-12-22-readable-export.md`, `docs/design/2026-12-25-app-log-review.md`. Measured on `main` 8957ed5.
- What applies, with spec and verdict, and where Export is named today: [the decisions list](2026-12-28-export-on-its-own-decisions.md). 207 D-rows and 104 ADRs read; 69 and 58 apply, 32 and 19 of these without a spec or check.
- This is a plan and no design note: each step writes its own note, or says why it needs none (ADR-098, ADR-100).
- No new stored event, format or dependency.

## How it works

**Announcing.** `Announcements`, in the core, has one plain .NET event per form. A feature announces, and whoever listens knows the form and not the feature:

| Form | Announced by Export | Heard by |
| --- | --- | --- |
| Command used, with its name | `export.open`, `export.choose-format`, `export.confirm-warning`, `export.explain-warning`, `export.save` | the log; the message, which goes away |
| A sheet is wanted, with its name | after opening | the page's sheet |
| A sheet is finished, with its name | after a confirmed save | the page's sheet |
| Something ended that has a message | exported, or not saved | the message |

The core announces one itself: a sheet was closed, by ✕, Escape, Back or a tap beside it.

**The log.** One general listener turns "command used" into a line, with today's words. The event brings its fixed name; it does not bring who caused it, because only the browser knows the tap or key: the listener asks for it at that moment, as today (ADR-042, owner, 2026-12-25). So a command announces first, before any await. `item.export` still comes from the tree and `page.show-message` from the core. The other features go on calling the log directly until their turn comes, and `ExportLines` goes.

**The sheet.** The core holds that a sheet is open, its name, and the selected item. Export holds what is in it, `ExportDraft` (item, format, warning), which only Export changes; it is set before the sheet is wanted and emptied when the sheet is finished or closed. The sheet is drawn by Blazor's `DynamicComponent` from the name; the component is Export's one smart component and gets Export's own state, so nothing has to be turned back into its type.

**The message.** `ScreenMessage` gets one case for messages of features, in place of Export's two. It brings its fixed kind (`exported`, `not-saved`), so the core logs it without knowing it. Its text is drawn by a small dumb component of the feature, found by the message's type; Blazor hands it over typed, so no switch names a case and `StateSwitchRules` holds, as with the pieces of a formatted note.

**Redrawing.** A tap in the sheet redraws the sheet, because its handler belongs to the sheet's component. What changes outside it (opened, finished, closed, message) makes the core raise `ChangedByItself`, which `OutlinePage` already answers by drawing again; so the message shows when a late save ends.

**The tree.** Export gets the tree directly, as the draft allows features to use the core. `TreeInMemory` becomes a public class with internal members, made at the start and handed to the screen, instead of being made inside it.

**The menu.** The menu owns the form of a command: a name, and start with this item. It hands over the item, so Export does not ask what is selected.

**The list.** `Features.cs` in Client names each feature in the order of the menu. The entry is one line, `new ExportFeature()`; the class stands in Export's folder and introduces the feature: the command with icon, text and test id, the sheet's component, the message's component and the services. Export's texts, the menu entry's included, stand in its folder; no style is Export's own. `TestIds.All()` collects the test ids of the entries, since `PartWords` knows only that catalogue; otherwise `on=open-export` would become `on=unknown`.

**What "core" means here.** More than the draft's small core, because the app stays: the tree, the forms and `Announcements`, and what the draft gives to overlays, outline and message, which today is the screen's state in `Outline/`. The list in `eng/` names the types Export may use: the tree, the forms, `Announcements`, and the value types for titles and counts.

## Principles

| Class | How it meets the principle that applies |
| --- | --- |
| `Announcements` (new) | Single responsibility: passes on, decides nothing |
| General listener of the log (new) | Single responsibility: an announced name becomes a line. Open for the next feature without a change |
| `ExportDraft` (new) | One owner, one reason to change: what the sheet offers |
| `ExportFeature` and its form (new) | Data only; its one reason to change is a new way to contribute |
| `TreeInMemory` | Changes only in who makes it and who may name it; what it does stays |
| `BranchFiles` | Changes from using the whole screen (75 public members) to the tree, its state, the port and `Announcements`: interface segregation |
| `OutlineScreen`, `ScreenState`, `Browsing`, `ItemMenu`, `ItemMenuEntry`, both visitors, `MessageLines`, `OutlinePage`, `MessageArea`, `ItemMenuPopover`, `ItemMenuEntryLook`, `TestIds`, `Program` | Open/closed: they change in the steps below and not again for the next feature. An extension is not enough, because they name Export and offer no place to add anything |
| The command's form | Dependency inversion: the menu owns it, Export implements it. Liskov: the menu starts every command alike |
| `IReadableFiles` | Dependency inversion as today: Export owns it, the adapter implements it |
| Specs | FIRST: fast and repeatable on fakes, each with its own device; the browser only for wiring; written before the code of their step |

**Where they pull apart.** AGENTS.md asks for no abstraction that nothing needs. `Announcements`, the forms, the general listener and the list are built before a second feature uses them. The reason is the border: without them the core or the log has to name Export. The known solutions are the .NET event, VS Code's contributions and `DynamicComponent`; none is our own.

**What the general listener costs.** The line's name reaches the log as a value and no longer as a constant at the call, so the promise "only fixed words" (ADR-051) moves to a type that is made from a literal only, and `LogLineRules` has to check that type too. A reader finds a line's origin in two steps instead of one.

"One line per event, it calculates nothing" (owner, 2026-12-27) yields to D-205 and its specs where the two differ: held keys are counted, causes and pictures are added, and the forms other than "command used" bring no line of their own.

## The gate

`LogLineRules` and `eng/logged-commands.txt` ask today that a public command reaches the log. Changed, a public command of a listed file reaches the log **or** announces a named command. In addition:

- an announced name is a literal `area.action` with an area of `eng/log-areas.txt`, and no other line or event has it;
- no two commands announce the same name;
- a spec fails when the general listener is not connected.

So an Export command that nobody logs still fails. Planted breaches: a command that announces nothing, one that announces only a sheet, a name put together at run time, a name used twice. The owner reviews the change in the pull request of step 2, with the sentence of AGENTS.md section 4b that it changes.

New rules, each with a planted breach that passes the rule's own selection of files: Export uses only itself, `Formats`, `Formatting`, Domain and the core types listed in `eng/`, never the log or another feature; outside, only listed files name Export. Both read assemblies and source text, because the compiler copies constants. Today's breaches stand on a list that only gets shorter.

## The trial, before step 1

On a throwaway branch, only if the owner says yes; nothing of it is merged. It builds the sheet by name with `ExportDraft`, the message by its type, the menu entry and the list. The log stays on its old path, so the trial says nothing about the new listener; step 2 proves that with the specs.

It must show, in headless Chromium with the existing specs unchanged:

1. Choosing a format and ticking redraw the sheet; the keyboard stays on it and returns to the line afterwards.
2. ✕, Escape, Back and forward behave as before, also in Focus.
3. A save that ends late shows its message without another tap.
4. A sheet drawn from the list still gives the log its causes and parts (`on=`).
5. Without Export's line the app starts and all specs pass, except those that name Export.

It ends the plan if one of these works only when the core names Export or when an existing scenario, step or assertion changes. Then the owner gets the result, not a workaround. If it passes, the steps are built anew from specs. AOT stays open: today's AOT build does not start (queue, "The AOT build works and is checked"), so neither the trial nor a step can prove it.

## Steps

Each is green, can go to `main` alone and can be thrown away. All specs keep their texts and checks; helpers that change are listed in each pull request.

In steps 2 to 5 the core's new place comes first, as a commit of its own without Export, and says why; then Export moves into it. Each step notes its time, the red checks and the files changed outside Export's folder; on the phone the app log gives the time from a tap to what is drawn, compared with `main`.

| Step | What | What the owner sees in the preview |
| --- | --- | --- |
| 1 | `Export/Formats` moves to `Formats/`, since Import, Focus and the tutorial use it; the border rules with their list | No change |
| 2 | `Announcements`, the general listener, the gate; the log's cost against `main` (AGENTS.md section 4) | The same log lines for an export |
| 3 | `ExportDraft`; the sheet by its name | The same sheet, Back and keyboard |
| 4 | The message | The same two messages |
| 5 | The command in the menu; `Features.cs` | The same menu; a second, throwaway preview without the line |
| 6 | The counter-check in CI, as the card decides | No change |

After step 6 an independent reader and the owner look at the pattern, and the owner decides how to go on, before Import or anything else is built on it. Whoever builds a step gets this plan and the forms, not today's `Exporting` or `ExportSteps`, as the pattern.

Meant for Import unchanged, which only Import can show: the list, the command, the sheet by name, the message, `Announcements`, the listener and the rules. It needs more that Export does not: an entry that hides while thoughts are added (D-206), a sheet that waits while somebody writes, the progress band, and the picker that opens only during the tap. Which form these take is not decided here.

## Measured, before -> planned

- Sign 1: `OutlineScreen` 327 of 400 lines -> about 315.
- Sign 3, public members: `OutlineScreen` 75 -> 75, `ScreenState` 64 -> 62, `Browsing` 28 -> 28, `TestIds` 67 -> 65.
- Sign 7, latest changes in a row: `OutlineScreen`, `Browsing`, `TreeInMemory`, `OutlinePage` 5; `ScreenContext` 4; `BranchFiles` 3. The steps add to it.
- Sign 10 fires in steps 2 to 5.
- Sign 14: the sheet's name and `ExportDraft` are two places. Content without an open sheet is possible for a moment and is never drawn; a sheet without content must not occur, because the state is set first. A spec secures that a save after closing does nothing.

"Before" is measured, "planned" is estimated; each step measures again.

## Departures from the owner's draft and decisions

1. **The goal of 2026-12-27** (a feature's folder and one line) is not fully reached: the card below.
2. **Fluxor** (owner, 2026-12-26; ADR-104, Proposed) is not used yet. In plain words: Export's format and warning are a feature's state and would belong into it; until then they stand in an ordinary class of Export, and the forms are ordinary .NET events. Using it now would bring a second unproven thing into the first step, and its download (171 KiB in the spike) for a single state. Adding it later means rewriting that class as a Fluxor state, `Announcements` as its dispatcher, the sheet's base class and the wiring of the specs; the forms, the list, the texts and the scenarios stay. What is missing until then: state that changes only by events, since Export sets `ExportDraft` itself; the store's queue, since a .NET event is heard at once, so the order of the calls is the order of what happens, and specs have to hold it; the marker for smart components, and with it the checks that an unmarked component fetches nothing and that a state only calculates.
3. **Side effects only in listeners** (the draft, "The states"): the download stays in the command, which waits for the port and then announces how it ended. A listener for it would split one short method in two and take away what the specs wait for. The outcome comes back as an event, as the draft wants.
4. **A command says how many items it can handle and whether it is available** (the draft, "The four contributions"): left out until a feature needs it. Export takes one item and is always available.

5. **"One line per event, it calculates nothing"** (handover, 2026-12-27) yields to D-205, as said under "What the general listener costs".
6. **The check that blocks changes outside a feature's folder, and the two hooks** (draft, "The goal"; handover) are not part of this plan. The draft says that the check cannot hold for the old code, and steps 2 to 5 change the core on purpose. Until it is built, the border rules check who names whom, not which files a pull request changes. It is due before Import.
7. **"Something ended that has a message"** says that there is a message, while in the draft Archive only says what happened. A message part that knows no feature could not tell otherwise which events to show.

ADR-103 is rewritten from the draft after a trial (handover); the border rules belong into it then, and until then they name this plan as their source.

No departure: the rule of 2026-12-25 that each feature owns its log lines. Export keeps its names; only the call to the log goes. The new core in a project of its own is replaced by the owner's yes of 2026-12-28.

## Not proven

- The sheet drawn from the list, with redraw and keyboard, and the app without Export's line: the trial.
- That forms made for Export fit Import: only Import shows it.
- AOT, as said above; a real phone; other browsers.

## For the owner

**The trial:** may it be built as described, to be thrown away? Without it the two risky points show in steps 3 and 5.

**The card.** Nothing outside Export's folder but its line should name it. Five kinds of things do. **Which exceptions are accepted?**

| Exception | Keeping it costs | Removing it costs |
| --- | --- | --- |
| The stored event `item.exported` in Domain, `TreeInMemory`, `TreeLines` and the reference model | Four places outside know that there are exports, for good once data is stored (ADR-016) | A general form for facts of features in the event log: a change of the event model before release 1, of ADR-078 and of the reference model |
| The download's adapter and its script, in `Adapters` | Two more files belong to Export; deleting it without them breaks the build | ADR-042 and ADR-054 allow adapters in feature folders; the rule that finds JavaScript interop changes |
| Scenarios of the menu, Import, the log and the tutorial that expect Export | The counter-check leaves out a named list, and could miss a break there | Those steps are rewritten to a neutral entry; the owner approves each (ADR-099) |
| Entries in `eng/`: the area `export`, Export's command file, the border lists | Three lists of checks name Export; a stale entry has to be removed with the feature | The checks read such entries from the feature's folder |
| The tutorial's lines on Export (D-197) | Without Export the tutorial teaches something that is missing; it matters only in the counter-check | The lines come from the feature; the tutorial is no longer one document per language |

Outside this work, with the owner already and today's behaviour kept: the refused save that is logged like a real one, and the tap beside the sheet.
