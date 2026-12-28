# Export with Fluxor: the plan

## For the owner

**What changes.** Two small things you see: the number in the title of the export sheet follows when an import ends in that thought, and Tab stays inside the sheet. Otherwise Export looks and works as today. Inside, it becomes the first feature built like your [draft](https://github.com/AdventureDevelopment/ThoughtTree/blob/claude/docs-2026-12-25b/docs/reviews/2026-12-26-client-architecture-draft.md): in a folder of its own, one line in the list of features, and no other feature knows it. The next feature, Import, then comes beside it instead of being woven in.

**One export.** You choose Export in the menu. The menu hands over the thought. Export says "a sheet is wanted", and the part that looks after sheets shows it. You choose the format and confirm the warning. Export makes the file and gives it to the browser. Only when that worked does it note the export in the tree and say "done"; the message and the log hear that by themselves.

**Built for real, riskiest part first** (your yes of 2026-12-28 covers A and B). The new way has to live beside the old one for a while, and nobody has tried that in the real app. So it is built on a branch of its own, in five pieces, and nothing reaches `main` before it is proven and you say yes.

- **A:** the new library, with messages as its first use.
- **B:** the export sheet with Back, the keyboard and a waiting import. Saving stays old. **Then the work stops and you hear the result.**
- **C:** saving and the log.
- **D:** menu, file formats, the check that blocks.
- **E:** Export complete in its own folder.

After B we know whether old and new can live side by side: Close, Escape and Back work, the keyboard returns to the thought, an arriving import waits and is not lost. Only after C do we know that no file is saved without a confirmed warning, that message and log stay as they are, and that all existing tests pass every time.

Ordinary mistakes on the way are fixed. If one of these cannot be made to work reliably, the plan ends: `main` is untouched, and you get what was found and decide anew. You try B in a preview; the faster build planned for release 1 is not part of it.

**What you decide, and when**

| When | Decision |
| --- | --- |
| After B | Go on with C, D and E? And should Tab stay inside the other three sheets too? |
| Before `main` | May the parts go in, one by one? With them: the architecture rules rewritten from your draft, the rule on folders (ADR-054), and the rules for agents on how a feature gets into the log (`AGENTS.md`) |
| Before the check | What it stops (ADR-097), and which shared files a feature may still change, such as the tutorial |
| Before E | 13 tests of other features mention Export. Move, keep or rewrite them? |
| At the end | Is Export the pattern for the next feature? |

---

The rest is for the workers. Every statement of the draft and where it is carried out: [draft check](2026-12-28-export-with-fluxor-draft-check.md).

## 1. One export: command → events → states → display → components

**Open.** The menu asks the commands and hands `OpenExport` the item it is about. The command (one item, always available) reads from the tree the last format and whether this device has exported before. Its event `ExportOpened` also fills the form "a sheet is wanted, called export". A tap beside it closes it, as today; the form says so only when Import needs the other answer (D-204 (2)), so B leaves it out.

- **Chosen export** (Export's state) keeps what the user chooses: item, format, how far the warning is confirmed.
- **Overlays** puts "export" on top; **History** notices it for Back.
- **Message** goes away: the event is the user's own action.
- **Display** works out title, number and "as last time" from the tree and the chosen export. It keeps them in a cache and works them out again only for another item or after another stored event: each one gives a new immutable `Projector`, so comparing the reference is enough (draft, lines 268 and 308). Drawing after an event that does not concern it costs no counting.
- **Components:** Overlays' smart component fills the page's place "over the page" with the dumb dialog frame, which takes the keyboard and reports ✕, Escape and a tap beside it. The frame offers a place; Export's one smart component, `ExportSheetView`, fills it.

**Choose.** `ChooseFormat`, `ConfirmWarning`, `ExplainWarning` put out `FormatChosen`, `WarningConfirmed`, `WarningExplained`.

**Save.** `SaveExport` is refused while the warning is not confirmed (its button is grey): no event. Otherwise it works out the file and puts out `ExportConfirmed`, which also fills "done with the sheet called export": Overlays closes it, the chosen export is forgotten.

- Export's **listener** hands the file to the browser: the side effect. Its outcome is an event, `FileSaved` or `FileNotSaved`.
- On `FileSaved` it starts the command `RecordExport`: first the tree event `ItemExported`, then the app event `Exported` with number and file name.
- `Exported` and `FileNotSaved` fill the general form "work ended, called ___". **Message** takes it; the wording is display, from words Export registered.

**Close.** ✕, Escape and, where allowed, a tap beside the sheet are Overlays' command. Back is History's: "back, for the top one"; Overlays hears it and closes. The chosen export is forgotten, the keyboard returns to the item. Tab and Shift+Tab stay inside the sheet (D-209); the page behind is out of reach.

A listener is enough. The file travels in the events: two saves cannot mix.

**Nobody gets around the warning** (ADR-019, ADR-041). The listener saves only on `ExportConfirmed`. That event has a private constructor; its one way in takes the chosen export and gives nothing while the warning is not confirmed. Event and state are internal to Client.App, so no component in Client can create or name either. The compiler enforces both. `FileSaved` can come only from an `ExportConfirmed`, and `RecordExport` only from a `FileSaved`, in the same way; otherwise a device could count as having exported and show the short warning next time. `ExportSheetView` needs neither: it reads the public, read-only `ExportDisplay` and draws again after every event, which it hears by the general form of an event. Fluxor's `IStore` and `IFeature` could put back an earlier state, so no component may inject them, a smart one included (architecture rule, from step 1).

**The file's content stays out of the log** (D-205 (4), ADR-051): the log's listener reads only names from forms, and `FeatureLog` takes only lines of fixed words. `LogWordRules` and `AppLogPrivacyProperties`, which runs an export, guard that.

## 2. Where it meets today's code

| What | Owner | From step |
| --- | --- | --- |
| Export sheet open | Overlays | 11 |
| Menus, other sheets, Focus, selected item | `ScreenState`, each until rebuilt | – |
| What Back does | History while an overlay is open, otherwise the screen, until rebuilt | 11 |
| Message, all kinds | Message | 1 |
| Tree | `TreeInMemory`, our tree store | – |

**`Covered`: the old screen asks and keeps no copy.** While Export's sheet is open, the old screen must behave as if a sheet of its own were open: leave the keyboard there, let an import wait. `Covered` is that answer, worked out from Overlays, never stored. It disappears when Overlays own every menu and sheet.

**`End`: finish what is open.** Old commands call it before their own work, to save a title or close a sheet. Behind Export's sheet no user reaches an old command (D-209); `Covered` still answers, by closing it. It disappears with the last old command.

**Back** arrives through `OutlinePage.OnLocationChanged` → `OutlineScreen.Arrive` → `CloseSheet`. There `Covered` answers with the command Back. Nothing old opens over an overlay, so the two never compete.

**Two sources.** The sheet reads one app state, the chosen export, so line 301 of the draft holds, and the tree, which a feature may read directly (line 188). Whether the tree counts as a second state is open (line 361); I rely on "allowed after the event". Were one new and the other old, the sheet would show an old number until the next event. That cannot last: drawing follows the event, after every state has taken it.

**Who tells whom.** A listener tells the screen that an overlay closed: a waiting import may come in, the page draws again.

**Read in the code, to be kept:**

- The menu gives the command first and closes second. Otherwise `ScreenContext.Enter` lets a waiting import in under the export sheet.
- The menu closes on the screen's own state, not on `Covered`, or it would close the new sheet.
- Fluxor 6.11.0 handles a dispatch at once and queues what comes meanwhile: the log knows the tap, `Arrive` sees the sheet closed.
- Fluxor searches the whole assembly. Each feature names its parts, so one taken off hears nothing.
- Fluxor's services are scoped by default, `OutlineScreen` is a singleton: `StoreLifetime.Singleton`.

**How specs wait and see errors.** Today `ExportAsync` returns a task that ends with the save; Fluxor's dispatch returns nothing.

- `Device` runs the save, and the end of a held save, through its existing `OneAfterTheOther`: without a synchronisation context the listener goes on in place. When the call returns, the outcome, the message and all log lines are there. No delay, no other thread. For the specs that await the export, `Device` hands out a task that ends with "work ended", or at once if the command was refused.
- Fluxor reports a listener's error later, on another thread. So our listeners share one small base class over Fluxor's `Effect<TEvent>` that catches the error where it happens and keeps it. `Device` throws it before its action returns; the app hands it to Blazor, which logs it as today.

## 3. How the old log hears Export

The log is a listener that knows only general events and one form: "a command of the user, called ___", with a name such as `export.open`. It hands the name to today's `FeatureLog`, which adds cause and part. So a refused `SaveExport` is logged as today. Back and `RecordExport` are commands that do not fill this form; the log never hears them and needs no exception. That keeps the lines after Back and after saving as `LoggingActionsSpecs` and `LoggingAnExportSpecs` fix them. Until the old log goes, `item.export` still comes from the tree store, `page.arrive` from the screen.

## 4. The pieces and the steps

**Pieces** are the order of the work on the branch, riskiest first. **Steps** are the parts in which it goes into `main` afterwards.

| Piece | Steps | Known afterwards |
| --- | --- | --- |
| A | 1 | Fluxor starts under the security policy; a message lives in it |
| B, then stop | 3 without the message's words, 4, 5, 6, 11; of 7 only that the tree store leaves the screen; the log's listener for the user's commands (`Parts/Logging`) | the sheet, Back, keyboard, waiting import, the old screen beside it; the sheet draws again without naming the state |
| C | 2, 12 | saving, refusal, the message at the end, the log's order; whether the specs stay steady |
| D | rest of 7, 8, 9, 10 | menu and check |
| E | 13, the message's words of 3 | the folder can be taken off |

Every piece is a series of small finished commits, green on their own, so most can go over as they are. The real order into `main` differs from the numbers (design review of D): 11 and 12 come before the rest of 7 and before 8, because the menu offers 11's `OpenExport` and the forms to read and write the tree serve 12's handlers. So 11 goes in with the bridge `StartExport`, and 8 takes it out. Each step has its own run and review. The bridges are named in the design note of A and B.

**Before A** the existing Export, log and waiting-import specs run ten times on `main`'s code, so that a spec that is unsteady already is not blamed on Fluxor. After B and after C they run ten times again, in the application layer and in the browser, with the architecture rules.

**It ends this plan if** a spec cannot be made to pass reliably without a copy of old state, such as "a sheet is open" in the old screen, without changing old commands one by one, or without changing the spec. An ordinary mistake on the way is fixed.

Each step goes into `main` alone: specs first, scenarios unchanged, all rules running. The owner sees a difference only in step 11.

| Step | Goes in | Needed by | Fails if |
| --- | --- | --- | --- |
| 1 | Fluxor, with Message for all six kinds as its first state (it does not start without one) and the component that draws it | at once | a message misses the user's next action |
| 2 | The log's listener writes `show-message` | at once | a line changes its place |
| 3 | The list `Features.cs` and places; the message's words register | at once | whoever offers a place must know who fills it |
| 4 | Overlays, dialog frame, the command that closes; the log hears the user's commands; the listeners' base class | 5, 6, 11 | the frame must know what it shows |
| 5 | `Covered` and its listener | 11 | a waiting import is lost |
| 6 | History and the command Back | 11 | Back leaves a sheet open |
| 7 | Tree store, `ItemCount`, `TitleText` in the small core; its events reach the app store with tree and origin; a general way to read and write (below) | 8 | an event arrives without its tree |
| 8 | The menu asks the commands (number of items, availability); the spot that says which items | after 11 and 12: the next feature's entry | the menu must know who offers |
| 9 | Skill: `Export/Formats` moves out, also used by Import, Focus, tutorial; the port that saves a file becomes general | at once | it needs Export |
| 10 | The check and the two hooks, one script | 11 | a planted breach passes |
| 11 | Export's sheet | the user | closing loses the keyboard |
| 12 | Saving | the user | a log line changes place, cause or part |
| 13 | Export's texts, icon, test ids in its folder | the user | deleting folder and line breaks more than named below |

Nothing in the app needs 4 to 6 before 11; until then only specs use them: the price of "the core first". The draft's architecture tests, with planted breaches: no component injects `IStore` or `IFeature` (1); slices only calculate (1); nobody knows a feature, unmarked components fetch nothing (3, with the list of known breaches); the app starts without Export (13).

**4, no silent command.** Before the log hears commands, a new architecture rule with a planted breach: every command a component can send fills the form "a command of the user" or stands in a list of quiet ones with a reason, as `eng/logged-commands.txt` does for old code. So step 12 can remove `BranchFiles` without losing the guard of `LogLineRules`.

**7, reading and writing.** The tree store gives a command the event log to read, which the draft allows (line 359), the id of this device, and one general way to write: the store gives a stamp, the function handed in returns the event. Client.App builds no Domain event itself (`EventConstructionRules`); it comes from `OutlineCommands`, for Export from `OutlineCommands.Export`. `Projector` makes its list of events readable inside Domain only, in the agreed order; today it is private. With these, Export's folder answers itself what its four members of `TreeInMemory` answer today: last format, exported from this device, what was seen, writing the event. In Domain the three questions leave `Projector` for the folder of the stored event, as extension methods, so the protected specs stay as they are.

**10, the check.** Proposal for the draft's open point: whoever touches a listed feature's folder changes no other existing file; whoever touches none changes the core and says why. It covers `src/` and `tests/`, except the list of features and its counterpart for the specs. It does not cover `docs/` and the lists in `eng/`, such as `approved-primitives.txt` and `approved-log-words.txt`: ordinary features add to them, and the owner reviews them.

- `app.css` is covered: a new style comes first, on its own, as a change of the core. A feature then uses what is there.
- In the specs' `Support` folders, a feature's own helper (`DeviceExport.cs`, `PhoneExport.cs`) belongs to the feature; shared helpers are covered like the core.
- Old files under `src/` that still name Export stand in a list that only gets shorter, and may only lose lines. Shared spec helpers on it, such as `TutorialOnTheDevice.cs`, may be rewritten in steps 11 and 12, since they call what goes; after step 12 none is left on it.

**11** takes out the state `Exporting`, Export's members in `OutlineScreen`, `ScreenState`, `Browsing`, `OutlinePage`, and its menu entry. New behaviour, spec red first: the number that follows (D-208) and Tab inside the sheet (D-209).

**12** takes out `BranchFiles` and `ExportLines`. The four members of `TreeInMemory` go with step 7's reading and writing (piece D), so the store is opened once. `ConfirmingTheWarningSpecs` proves that the command refuses; a new architecture rule with a planted breach, that the links of Export's chain are made only by their one maker, and that no component keeps an event and sends it again; `PrintingAnExportSpecs` gets the event, so its text shows no content.

**Open for the owner, step 13 only.** Without Export, 13 scenarios of other features fail, and two securing test classes (import round trip, privacy of the log). In 12 it is one among several (9 item menu, 2 waiting import, 1 Back in the log); one exports the tutorial. Each group may get its own answer.

- (a) They move unchanged to Export's specs. The rest passes; menu order and movement are secured only while Export exists; the move shows as changed files.
- (b) They stay. The rest passes except these.
- (c) New texts without Export. The rest passes; accepted specs change.

**Outside Export's folder afterwards, and why:**

- `ItemExported` in Domain, its log line, reference model and properties: stored events stay readable without the feature.
- The tutorial's lines: one text with accepted wording (D-197).
- `export` in `eng/log-areas.txt`: the owner's list.
- One line for the specs of Client.App, which cannot see `Features.cs`.

Export's lines go from `eng/untrusted-readers.txt` (9), `eng/logged-commands.txt` (12), `TestIds`, `OutlineTexts` and the icons (13); the files stay. After 9 the browser adapter names no feature.

## 5. Decided or rewritten before `main`

On the branch the draft counts where today's architecture rules differ (owner, 2026-12-28); the design note names each place. Before a step reaches `main`:

- **Step 1:** the draft and D-206 reach `main`. ADR-103 and ADR-104 are rewritten from the draft and accepted; today ADR-103 lets rows offer places and knows an "interaction". ADR-103 settles lines 360 and 361. MIT is approved (ADR-050).
- **Step 3:** ADR-054 gets folders for core and parts.
- **Step 4:** `AGENTS.md` 4b: a feature names its command and hands `FeatureLog` nothing.
- **Step 10:** ADR-097, and one conflict: `AGENTS.md` makes a feature change the tutorial, an existing file under `src/`.

## 6. The owner's principles

Single responsibility cuts states and steps. Open/closed is the goal itself: list, menu, places take a new feature unchanged. Small forms are interface segregation; the port between listener and browser is dependency inversion; any message can stand for another (Liskov). FIRST: specs run on fakes, without a browser. **Open/closed pulls against "no abstraction that nothing needs":** History and the forms have one user until Import. The draft wins.

## 7. What Import uses unchanged

The list, the form of a command, menu, places, dialog frame, Overlays, History, Message, the log's listener, the tree store's events, the skill, the check. It adds an arriving sheet and a saga. Before it, owner and independent reader look at Export, and the owner decides.

## 8. What nobody has tried yet

What A, B and C have to show; AOT, with which `main` does not start (queue); Export's component giving the frame its title, through Blazor's sections; a phone; a screen reader.

Measured from A: download (PF5); tap to picture; per step time, questions, red checks, files changed outside the folder.
