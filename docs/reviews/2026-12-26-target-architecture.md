# How the app is built: the target

**Status:** proposal for the owner, 2026-12-26. Checked on paper only; nothing was built. Step 2 is the first real trial.

**Today** the screen and the features know each other. Adding Import changed 46 existing files in the client. The target opens this circle in small steps. The app behaves the same.

## The parts

```mermaid
graph TD
  T[App top] --> C[Capture]
  T --> F[Focus]
  T --> E[Export]
  T --> I[Import]
  C --> O[Outline]
  F --> O
  E --> O
  I --> O
  O --> S[Shared services]
  S --> D[Domain]
```

An arrow means "knows". Each part may also know the parts further down.

- **App top:** the page and the menus. Only it knows all features.
- **Features:** each owns its commands, its sheet and its texts.
- **Outline:** the ground floor: the tree, and what is open on the screen.
- **Shared services:** the cross-cutting concerns: app log, text, file formats, and the screen frame (sheets, messages, Back).
- **Domain:** the rules of the tree. Not changed here.

## Who may know whom

1. A part knows only parts below it.
2. Features never know each other. What several need becomes a shared part below them.
3. A lower part only reports that something happened. The top then calls the feature.

## Adding a feature

1. Write it in its own folders.
2. Register it at the top: page, menu, texts.
3. Add its icon, styles and test ids to the central lists.

A small feature (one sheet, one message, one menu entry) then changes about 15 existing files; today it is about 23 (estimates). None of the 15 is in Outline. Undo and Search will still change Outline.

## What holds it

- A test checks the order of the parts in every build.
- A list holds today's wrong references, about 70. It may only get shorter; a new line needs the owner's review.
- A test finds messages without a text.

## Steps, one pull request each

1. Add the order test and the list.
2. One common sheet, tried with Export.
3. Import and the app log use it too.
4. Import keeps its own running job.
5. Move shared text code down.
6. Features own their messages.
7. Create the app top; untangle Capture.
8. Untangle Focus.
9. Split the page.
10. Move the menus to the top. The circle in the application layer is gone.
11. Move the drawing of text to its own place.
12. Move keys and icons to theirs. The circle in the screen layer is gone.

The app works after every step.

## Signs that it fails

- The list gets no shorter over two of the steps 2 to 12.
- A step changes how the app behaves.
- After step 10, a new sheet still needs changes in Outline.

We check with the owner after steps 2, 6 and 10.

## Decisions for the owner

1. **Is Outline the ground floor, or a feature like the others?**
   - A: Ground floor. Fewer changes; Outline stays the largest part.
   - B: A feature. Cleaner, but the core of the screen is rebuilt, not moved.
   - Recommendation: A. ADR-054 gets one sentence.
2. **May each feature own its messages, such as "Exported"?**
   - A: Yes. A forgotten text is found by a test, no longer by the compiler.
   - B: No, one central list. Part of the circle stays.
   - Recommendation: A. One rule in AGENTS.md section 4b gets an exception.
3. **When do we take the steps?**
   - A: 1 to 6 now; each of 7 to 12 before the first feature that needs it.
   - B: All twelve now. Features wait longer.
   - C: Each step only with a feature. The circle stays longest.
   - Recommendation: A.

## Appendix for engineers

Base: dd16b27, read only. **Nothing was compiled, run or built.** Marks: **(m)** measured, **(r)** read, **(i)** inferred. `A/` = `src/ThoughtTree.Client.App/`, `C/` = `src/ThoughtTree.Client/`. *New* marks names that do not exist yet.

The measurements match type names in source text. They give false hits, and they miss types that are used without being named. The compiled check of step 1 gives the real numbers.

### 1. Where this design comes from

Three designs were compared: the smallest change, the most extendable one, and the safest path. The safest path is the base.

- From the smallest change: the order also holds from Client into Client.App; a port for the open page; focus after More decided by `KeyboardTarget`.
- From the extendable one: `LeavePage` and `ReturnToPage` become abstract; the own-type rule for `As<T>`.

Two reviews then tried to refute the result. The changes they caused are built in below.

### 2. Types per part

**Client.App, lowest first**

- **`Diagnostics`** (log): unchanged, with its port `ILoggedScreen`.
- **`Layout`** (screen frame; *new* in A/, the folder already exists in C/)
  - `HistoryEntry`, `HistoryStep`, `SheetHistory`, `SheetArrival`, `KeyboardTarget`, `ScrollOffset`, `ScreenMessage`
  - *new* `IMessageReader<TResult>`
- **`Formatting`** (text)
  - as it is, without `NoteReport`, `NoteFormatting`, `FormattingLines`
  - plus `TitleText`, `NoteText`, `NoteLines`, `VisibleCharacters`, `ItemCount`, `TypedTitle`, `TitleEntry`, `TextChange`, `NodeKey`
- **`Export.Formats`** (file formats): as it is, plus `PastedHeadings`.
- **`Outline`** (ground floor)
  - `TreeInMemory`, `PreparedBranch`, `Navigator`, `PlacesByDepth`, `ScreenContext`, `ScreenState`, `Browsing`, `LineState`, `EditingLine`, `Dragging`, `OutlineNodes`, `MoveMessage`
  - `OutlineScreen`, reduced to the outline's own commands
  - *new* `SheetState`, *new* `IOpenPage`
- **Features** (none uses another)
  - `Capture`: as it is, plus *new* `Capturing` (open, close, build `CaptureView`).
  - `Focus`: as it is, plus `NoteReport`, `NoteFormatting`, `FormattingLines`, *new* `FocusWriting`.
  - `Export`: as it is; `ExportSteps` merges into `BranchFiles`.
  - `Import`: as it is; `ImportSteps` holds the running job and the waiting file.
- **`Composition`** (*new*; "App top" on the page)
  - *new* `AppComposition`: first items at the start, and `Arrive`
  - `ItemMenu`, `ItemMenuEntry` with its visitor, `ItemMenuOpen`, `ImportEntryState`, `MoreMenu`, `MoreEntry`, `MoreEntries`, `MoreMenuOpen`, `MenuLines`
  - `ReadingAppLog`, `LogCopiedMessage`, `LogOnScreen`, `TreeStart`, `Tutorial`, `TutorialReader`

**Client, lowest first**

- **`Layout`**: `SheetFrame`, `SheetTexts`, `KeyboardFocus`, `PressedKeys` with all its key enums (`BrowsingKey` included), `KeyboardHold`, `BarIcon`, `BarIconShape`, `Drawings`, `FocusKeepingButton`, *new* `IWordsFor<TMessage>`.
- **`Diagnostics`**: as it is.
- **`Formatting`** (*new* in C/): about 24 pieces from `C/Focus` that draw formatted text, and `FocusAddress`. `FocusAddress` uses `NodeKey` (r), so `C/Layout` would be too low for it. `PicturePiece` uses one text of `OutlineTexts` (r); that text moves along.
- **`Outline`, `Capture`, `Focus`, `Export`, `Import`**: the rest.
- **`Composition`**: *new* `AppPage` (route, history, visibility, sheets, message, progress band), `MessageArea`, *new* `MessageWords`, `ItemMenuPopover` and the menu looks, `EventHandlers`, `TutorialTexts`.

**Names**

- `Composition` is the folder. `docs/architecture.md` uses "composition root" for the wiring in Client. Settle the word with decision 1.
- `docs/architecture.md` section 5 already allows cross-cutting folders and names one of them `Text` (r). Renaming `Formatting` to `Text` would fit and is optional.

### 3. Allowed references

*New* `eng/folder-order.txt`:

```
Client.App: Diagnostics < Layout < Formatting < Export.Formats < Outline < {Capture, Focus, Export, Import} < Composition
Client:     Layout < Diagnostics < Formatting < Outline < {Capture, Focus, Export, Import} < Composition
```

1. A folder uses only folders further left. Folders in braces do not use each other.
2. A Client folder may use the Client.App folder of the same name and everything left of that one. `C/Layout` may also use `A/Layout`.
3. Outside the order: `Program`, `TestIds`, `Adapters` (the existing layer rules cover them) and the ports directly in `C/`. Through such a port a low folder can still reach a higher type: `KeyboardFocus` uses `IBrowserPage`, which uses `EditorChange` (r). Accepted.
4. A folder missing from the file fails.
5. There is no format for exceptions. Something several features need gets its own place in the order, below them.

**The rule "a lower part reports, the top calls the feature"** exists today: rows open Focus through `OnFocusSelected` (r). No test can see whether code sits in the right place. The order test sees only the direction.

**Checks**

| Check | How |
|---|---|
| Order | Generalise `TypeDependencyRules.The_log_knows_no_feature` and its source-text twin. The twin is needed because the compiler copies constants |
| Breaches | *New* `eng/pending-folder-breaches.txt` (file > folder), for both projects. Fails on an unlisted breach and on a stale line. A planned move may rename a line |
| Protection of both files | `.github/CODEOWNERS`, like `eng/approved-primitives.txt`. Without it, anybody could add a line and pass |
| Words | `MessageWords` in `C/Composition` holds the one list that registers `IWordsFor<>`. A test compares that list with every sealed `ScreenMessage`. Scanning classes alone would miss a forgotten registration |
| Own state only | Source text: the type in `As<T>()` is declared in the caller's folder |
| Log | A public class of a feature folder that uses `ScreenContext`, a `...Steps` class or a `...Lines` class must be in `eng/logged-commands.txt`. Partial: a class that uses none of them is not seen |

- `Outline` is in `eng/domain-terms.txt` (r). So folder names stand only in the two data files, never in the rule's code.
- A strict order between folders cannot contain a circle. That does not cover the ports directly in `C/`.

**Does the order hold?**

- Today Client.App has 49 raw file-to-folder pairs against the order, about 46 without false hits (m). Client adds about 26 raw pairs (m, by a reviewer). Expect a list of about 70 lines.
- After all file moves, Client.App keeps 34 pairs by name (m), plus `OutlineNodes` to Capture, which no name search sees (r).
- Most are the screen classes, sheet states and visitors. The others, with their step:

| Reference | Solved in |
|---|---|
| `TreeInMemory.CreateAll(Tutorial)` | 7: it takes a list of `ReadableItem` |
| `OutlineNodes` asks `state.Capture` for its session | 7: `Capturing` passes in which items to list. Whether the new line shows in the outline follows from `ScreenMode.Capturing`, which only that state has (r) |
| `Writing` in `Browsing`, `Dragging`, `LineState`, `ScreenMode` | 8 |
| `ItemMenu` in `NodeReading`, `OutlineNode`, `OutlineNodes`, `OutlineLine`, `ItemMenuButton` | 10 |
| `MoreEntry` in `OutlineLines` | 10: the log line map is split |
| `ImportProgressBand` in `FocusPage` | 9: `FocusPage` gets a content slot between header and main |

### 4. How a feature plugs into the screen

```csharp
// A/Outline
internal abstract record SheetState : ScreenState
{
    private protected SheetState(ItemId? selection) => this.Selection = selection;

    public ItemId? Selection { get; }

    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Sheet;

    public override ItemId? Selected => this.Selection;

    public override HistoryEntry ShownEntry => HistoryEntry.PageSheet;

    public override Browsing End(ScreenContext context) => Browsing.With(this.Selection);

    public override ScreenState CloseSheet(ScreenContext context) => this.End(context);
}

// in ScreenState: replaces one getter and one Show overload per feature
public TState? As<TState>()
    where TState : ScreenState => this as TState;

// in ScreenState until step 8: no longer abstract, so SheetState does not name Focus
public virtual Writing Writing => Writing.Nothing;

// in ScreenContext: today OutlineScreen.ActQuietly
public void Act(Func<ScreenState> command)
{
    this.Show(null);
    this.Enter(command());
}

// A/Export
internal sealed record Exporting(ItemId Item, ExportSheet Sheet) : SheetState(Item);

// in BranchFiles, from step 10; until then OpenExport stays on OutlineScreen
public void Open()
{
    this.context.Log.Did(ExportLines.Open);
    this.context.Act(() => this.Over(this.context.State.End(this.context)));
}

// A/Layout
public interface IMessageReader<TResult>
{
    public TResult Read<TMessage>(TMessage message)
        where TMessage : ScreenMessage;
}

// in ScreenMessage
internal abstract LogWord Kind { get; }

public abstract TResult Accept<TResult>(IMessageReader<TResult> reader);

// in ExportMessage:  public override TResult Accept<TResult>(IMessageReader<TResult> reader) => reader.Read(this);
// C/Export:          ExportMessageWords : IWordsFor<ExportMessage>, IWordsFor<NotSavedMessage>
// C/Composition:     MessageWords : IMessageReader<string>, asks for IWordsFor<TMessage>
```

- **Logging:** each command calls `Log.Did` itself, as `BranchFiles` does today. `LogLineRules` accepts that (r), so no gate rule changes. An `Act` that logs on the context would count as silent and turn the check red.
- **Building features:** `ScreenContext` is internal, so a public constructor cannot take it. Features keep taking the public `OutlineScreen` and read an internal context from it, as `FileImport` reads `ImportSteps` today (r). That reference points down, so it may stay. `Program` keeps registering features.
- **Drawing:** `AppPage` places each sheet and passes the callbacks, as `OutlinePage` does today. Then Blazor redraws the page after an awaited command, for example for the message "exported". No new "changed" event is needed. `OutlineScreen.ChangedByItself` stays for work that ends outside a tap.
- **Message type:** the generic `Accept` returns no public `string`, so `eng/approved-primitives.txt` needs no new line.
- **`SheetState` fits only sheets opened while browsing.** A picker opened from the note toolbar needs its own way back.

**Item menu (step 10)**

- A row redraws only when its node object changes (r, `OutlineLine.ShouldRender`).
- Opening and closing still redraw the row, because its keyboard state changes (r). Moving the highlight would not, if the menu left the node.
- So: `NodeKeyboard` gets a value for "in the menu". The row uses it for `aria-expanded` and to show a content slot. The popover in that slot reads the open menu from its own service, not from a parameter. It handles its own keys, so Blazor redraws it (i).
- Opening by key (ContextMenu, Shift+F10) goes up through a callback, like `OnFocusSelected`.
- `ItemMenuEntry` keeps its visitor. In `Composition` it may name every feature, and the compiler still finds a forgotten entry.

**Import's job (step 4)**

- `ImportSteps` holds the job and the waiting file, and listens to *new* `ScreenContext.Entered`.
- Order: the state is set; then the event; the waiting file is cleared; then its sheet opens. The nested `Enter` finds no waiting file and ends there.
- `Importing.CloseSheet` ends the request, `End` does not (r). So the state must reach `ImportSteps`. That is a weakness (section 8).
- Until step 10, `OutlineScreen` still creates `ImportSteps` and hands `ImportEntryState` to the menu. That reference is a breach already today.

**What features need of each other**

| Need | Solution |
|---|---|
| Capture and Import add items | Both use Outline |
| Focus and Import turn headings into items | `PastedHeadings` in `Export.Formats` |
| Export or Import from a Focus page | The item menu in `Composition` |
| Swipe on a row opens Focus | The page attaches the gesture; the top opens Focus |
| Undo | The Undo feature changes the tree and returns what it changed; the top shows the item. `ScreenMessage` then needs an optional action |
| Undo while the changed note is open | `FocusTrail` keeps its own copy and would write the old text back on the next save (r, effect i). Focus must listen to `TreeInMemory.Written`. Exchange between devices needs the same |
| Target picker (Move to, Sort, links) | A shared part between Outline and the features. It returns only a place. Added to the order file with "Move to" |
| Last placed item, for Capture (D-7) | Kept in Outline, later on the device. Built with "Move to" |
| Search, tag chips | Part of Outline, plus new values for Back (D-131) |
| Start with a stored tree | Loading is asynchronous, `OutlineScreen` fills the tree in its constructor (r). `AppComposition` needs a start in two parts. Built with slice 2 |

### 5. Steps

One pull request each, behaviour unchanged. Files are under `src/`, tests in brackets.

| # | Step | Files | When | Guarding specs to check or add first |
|---|---|---|---|---|
| 1 | Order file, check, breach list for both projects, CODEOWNERS | 0 (about 4) (i) | After decision 1 | none |
| 2 | History types and `ScrollOffset` to `A/Layout`; `SheetState`, `As<T>`, `Act`; **Export only** (trial) | about 20 (5 or 6) (i) | Before or with "A delayed tap closes a sheet" | Add: the message "exported" shows on the page after saving, unless `ExportingScreenSpecs` covers it |
| 3 | `Importing` and `ReadingAppLog` the same way | about 8 (i) | Right after 2 | `ClosingTheImportSheetSpecs` |
| 4 | Import's job and waiting file to `ImportSteps` | about 10 (2) (i) | Before "Prepare the import sheet in steps" | `ChoosingAFileSpecs`, `CancellingAnImportSpecs` cover the waiting file (r) |
| 5 | Text types to `Formatting`; note reports to Focus; `PastedHeadings` to `Export.Formats`; `PlacesByDepth` to Outline | about 94 (18) without `PlacesByDepth` (m), nearly all one `using` line | After "When steps say one thing" and Swipes are merged | none; the compiler finds errors |
| 6 | Messages carry their log word; words live with the feature; visitor and `MessageLines` go | about 23 (0 to 2) (i) | Before "Notes: `##`" | One check per message in both languages |
| 7 | `AppComposition`; tutorial start; Capture's commands and words to Capture | about 20 (4) (i) | Before step 8 | Capture and history specs |
| 8 | `FocusWriting`, `IOpenPage`; Focus members leave `ScreenState`; `LeavePage` and `ReturnToPage` become abstract; Focus's words to Focus | about 27 (14), more with the words | Before "Focus as a document". A short design note is worth it, though the rule does not ask for one | Focus specs |
| 9 | Split `OutlinePage` into `AppPage` and the outline; slot for the progress band | about 12 (i) | Before "Undo" | UI specs in three browsers |
| 10 | Menus and the log's sheet to `Composition`; list for Client.App is empty | about 38 (12) (m) | Before "Move to" | Add: the file picker opens during the tap; focus after choosing in More. Arrow keys in the menu are covered (r) |
| 11 | Text drawing and `FocusAddress` to `C/Formatting` | about 45 (2) (m) | Any time after 5 | none |
| 12 | Keys, icons and buttons to `C/Layout`; list for Client is empty | about 29 (0) (m) | With "Focus returns where the user was" | Keyboard UI specs |

- **Order against the queue:** steps 1 to 4 need nothing from step 5 (i). So they can go first, and the large rename waits for open branches.
- **If we pause after 6:** a new sheet or menu entry would still be wired in `C/Outline` and add breaches. So 7 to 10 come first. Swipes, `##` in notes and similar work are not blocked.
- **Trial gate after step 2.** Stop and rethink if a spec needs more than changes in `using` lines and `Support/`, if redrawing needs a workaround, or if `As<T>` is wanted for another folder's state.
- Every step that moves commands also changes `eng/logged-commands.txt`. Changed specs are listed in the pull request (ADR-099).

**What a small feature still edits in src: about 15 (i).** It has one sheet, one message and one menu entry.

- `Program`, `AppPage` (two files), `MessageWords`
- `ItemMenuEntry`, its visitor, `ItemMenu`, `ItemMenuEntryLook`, `ItemMenuPopover`
- `BarIconShape`, `BarIcon`, `Drawings`, `app.css`
- `TestIds`, `_Imports.razor`

Today the same feature edits about 23 (i). The additional ones are `OutlineScreen`, `ScreenState`, `Browsing`, `MessageLines`, the message visitor, and `OutlineTexts` with its two language files.

Import was much larger. It changed 57 existing source files (m): 26 in Client.App, 20 in Client, 8 in Contracts, 3 in Domain. Do not compare 57 or 46 with 15.

### 6. Rejected

| Idea | Why not |
|---|---|
| Screen core as its own part, Outline as a feature (decision 1 B) | `ScreenState.End` returns `Browsing`, and about 20 members are line editing and dragging. This is a rebuild, not a series of moves. Reopen with "Three columns" |
| One generic command `Act<TState>` for everything | Makes type tests the general way and touches every command |
| Menu entries or sheet views registered by type | Trades a compile error for a test. Saves few files |
| Central message list in Outline | Features' words stay on the ground floor. **Fallback if decision 2 is B** |
| Message carries a text key, the Client looks it up | Would need no words interface. But singular, plural and the extra sentence of `ImportMessage` move into the application layer (r). Compare once more at step 6 |
| One new "changed" event for all redraws | Callbacks from the page do it today. Raised at the wrong moment, it loses messages |
| Own state `SheetOpen<TSheet>` for all sheets | Import closes differently |
| Separate parts for the tree in memory, long work, gestures | One user or none today. Reopen with slice 2 and Swipes |

### 7. Rules touched (only the owner changes ADRs)

- **ADR-054**, "MUST organise folders by feature": needs a sentence. Proposal: "Folders are features, listed concern folders, or `Composition`; `eng/folder-order.txt` orders them, and a folder uses only earlier ones." The ban on "Shared" and "Common" names projects only and stays.
- **AGENTS.md 4b, visitor from four values on:** exempt a set whose cases belong to different features, if a check proves completeness. Used for messages only.
- **AGENTS.md 4b, closed records:** `As<T>` passes `StateSwitchRules` (r) but is a type test under another name. Allow it for the caller's own state only.
- **ADR-097:** a restructuring before a feature "changes only the types the feature will change". The same ADR mentions "a pure restructuring" and gives it no such limit (r). The owner should say whether the limit covers steps without a feature. The rule to check guarding specs first applies in any case.
- **ADR-053:** no port per feature. `IOpenPage` exists only for the direction of the reference. `IWordsFor<T>` per message comes close to the forbidden ceremony; see section 6.
- **ADR-041:** state stays in Client.App. State per view is neither solved nor made harder.
- **ADR-051, ADR-052:** the lists `logged-commands.txt` and `untrusted-readers.txt` follow the moves. The line for `Outline.ItemCount` goes away.

### 8. Known weaknesses

- Outline stays large, with two subjects: the tree and the page.
- `HistoryEntry.CaptureSheet`, `ScreenMode.Capturing` and `KeyboardTarget.ItemMenu` are feature words in low parts. The check cannot see words.
- `Importing` and `WritingInFocus` will hold a reference to an object that changes.
- Between steps 2 and 3, sheets work in two ways.
- Missing words for a message turn the branch check red, no longer the build.
- **Not covered: Domain.** `Outline` and `Export` refer to each other there too (r).
- **Not covered: search matching.** `docs/architecture.md` section 5 puts it in Domain, while the Markdown grammar is in Client.App. The owner has to settle this before Search and "Move to".

### 9. Behaviours that must survive (r)

- The file picker opens during the tap, before the menu closes.
- Closing the import sheet ends its request. Ending it through another command does not.
- The waiting file enters as soon as the new state allows a sheet.
- After a More entry, focus returns to the button unless a sheet is open. Decide this by `KeyboardTarget`. One small difference: if a waiting import file opens on that same choice, today's code moves the focus to the button first. Keep that or list it.
- A message set after a sheet closed still shows.
- `PartWords` reads all of `TestIds`, so that list stays one class.
