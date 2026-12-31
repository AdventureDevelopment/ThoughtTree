# Clean-code review of the first slice of the client framework (#104), 2026-12-31

TL;DR: (first version: design and lines; the comparison with the design note, the rules and the known marks follow)

## How the review ran

- One reviewer that did not build the code, in the order of ADR-107: design, lines, this first version committed; then the design note, the rules, and last the earlier reviews.
- Scope: `git diff 4a712a9^ 4a712a9` (`src/**` and its tests); every type it touches read whole on `main` (`f3fe2cc`), where `src/` and `tests/` are the same as at the merge.
- Not opened before this version: the design notes, the pull request text, the commit messages, the queue. Seen before it: the names of the files in `docs/reviews/`, the first part of `docs/reviews/2026-11-26-clean-code.md` (the style this file follows), and "The client: a framework that carries the features" in `docs/architecture.md`, which sums up the client architecture draft.
- Run on `main`: the build (no warnings), `Domain.Specs`, `Client.App.Specs`, `Domain.Properties` and `Architecture.Rules` (all green); `dotnet stryker` on `Projector.cs`, `EventLogChange.cs` and `PastExports.cs` at `4a712a9` (90.32 %, three survivors); a small console program against Domain for D3 and D4. Not run: the UI specs and the budgets.
- "Protected" means the fix edits `tests/specify/**` or `docs/**`, or weakens or deletes a gate test (ADR-035). Effort: S = under an hour, M = a few hours, L = a day or more, item = too large for this review's pull request.

## Design findings

Warning signs, measured with `eng/measure/measure_types.py --at origin/main` (shallow clone, so the merge counts are lower bounds): `OutlineScreen` signs 1, 3 and 7 (327 of 400 lines, 75 public members); `TreeInMemory`, `ScreenContext` and `Program` sign 7; `Projector`, `EventLogChange`, `PastExports`, `BranchExport`, `Exporting` and `ExportProjection` none. Read by hand: sign 10 fires (D2), sign 14 fires (D1, D3).

| Type | Reasons to change | State that should be impossible |
| --- | --- | --- |
| `Projector` | the order of the log and its checkpoints; what changed since an earlier log; the export point | none in itself; `ChangeSince` takes logs it cannot compare (D3) |
| `EventLogChange` | how a projection is replayed | none; `soFar` and `empty` can be swapped (D4) |
| `PastExports` | what Export remembers | none |
| `ExportProjection`, `FeatureProjections` | none beyond the contract | a projection that is asked but not fed (D1) |
| `TreeInMemory` | writing events; adopting an import; handing out changes; naming the device; recording exports | none |
| `ScreenContext`, `OutlineScreen` | every feature | the same as D1 |

What is good and should stay: `PastExports` is pure, immutable and readable without its history; the replay runs through one abstract member, so no caller asks which kind of change it got; `TreeInMemory.Keep` is the one place where the log moves on, so no write can forget the projections.

**D1 · `OutlineScreen` gets the export projection twice**
- What: `OutlineScreen(…, IHandOutEventLogChanges changes, ExportProjection exports)` (`OutlineScreen.cs:21`) needs `exports` to be one of the projections inside `changes`. Nothing says or checks it. `Device.cs:44-45` and `TutorialOnTheDevice.cs:34-35` each build the pair by hand.
- Why: `new FeatureProjections([])` with a separate `new ExportProjection()` compiles and runs; Export then always shows the full warning and forgets the last format, without an error. The reader has to look into `Features.AddProjection` to see that both are the same object.
- Fix: hand the screen one thing. Either Export's part of the screen is built outside with its projection, or the projections are asked for by type from the one object that feeds them. Until then, one helper in `tests/support` builds the pair for both fixtures.
- Effort: M (the helper alone: S). Protected: yes (`tests/specify/**`).

**D2 · The outline carries Export's projection through (`OutlineScreen`, `ScreenContext`, `Exporting`)**
- What: `ExportProjection` goes from the constructor of `OutlineScreen` through `ScreenContext.Exports` to `Exporting.Of`. Neither of the first two uses it.
- Why: a second feature with a projection changes both constructors, one more property and both test fixtures again. The slice changed seven existing members this way or for the hand-out (the constructors of `OutlineScreen`, `ScreenContext` and `TreeInMemory`, `Adopt`, `Write`, `BranchExport.SheetFor`, `Exporting.Of`), so sign 10 fires, and `OutlineScreen` was already the largest type. "A new feature is new files in its own folder and one line in the list of features" (architecture.md section 5) holds for feeding a projection, not yet for reading it.
- Fix: the next slice lets a feature reach its own state without the outline, for example by opening Export's sheet through a contract that Export itself implements. Do it before a second feature gets a projection.
- Effort: item. Protected: no for the code; the fixtures yes.

**D3 · `Projector.ChangeSince` accepts logs it cannot compare**
- What: `Continues` (`Projector.cs:86-92`) compares only the length and the id of the last known event. That is right when `before` is an earlier state of the same log, because a log only grows. The signature takes any `Projector`, and `FollowingTheEventLogSpecs` specifies a log that is not a later state ("A shorter event log than before").
- Why: measured: before = clocks 1, 5, 7 with an export at 5; after = clocks 1, 6, 7 with the same first and last events. `ChangeSince` answers "AddedAtTheEnd with 0 events", and `PastExports` keeps an export the log does not hold. The shorter log is handled, the equally long one is not, so the spec promises more than the code does. No path of the app reaches this as of 2026-12-31: `TreeInMemory` only adds.
- Fix: card A.
- Effort: S to M. Protected: yes, if the spec changes.

**D4 · Every feature writes the replay protocol itself (`IFeatureProjection`, `EventLogChange.Replay`, `ExportProjection`, `PastExports.After`)**
- What: a feature brings a holder with a mutable property and `Take`, an immutable state with `After`, and a call `Replay(this, Empty, …)`. `soFar` and `empty` have the same type and stand next to each other.
- Why: swapped arguments compile: measured, a count started from the wrong value (100 instead of 1). `PlantedProjection` needs the same three pieces twice. `ExportProjection` holds no decision of its own. What a feature really brings is a start value and a function from state and event to state; a reducer in Fluxor and a projection in Marten ask for exactly these two.
- Fix: card B.
- Effort: M. Protected: yes (`PlantedProjection`, `CollectedClocks`).

**D5 · A projection lives longer than the log it follows**
- What: `ExportProjection` is a singleton (`Features.cs:16`), the log it follows belongs to one `OutlineScreen`. The two are brought together only because a new `TreeInMemory` starts from `Projector.Empty`, whose first change is always `FromTheStart`, and because the constructor of `OutlineScreen` writes the inbox at once.
- Why: the UI spec host already relies on it: it makes `OutlineScreen` anew in each run (`SpecHostProgram.cs:26`) and keeps `ExportProjection`. Between a new tree and its first event a feature still answers for the old tree. With stored trees, or several trees on one device, that gap becomes real, and no spec describes it.
- Fix: say who owns the life of a projection: it is made with the tree it follows, or the tree hands out its whole log when it is opened. Decide it with the slice that opens a stored tree; until then a spec "A new tree starts the reading over" records the behaviour.
- Effort: S for the spec, item for the ownership. Protected: yes (spec added).

**D6 · Reading exports moved to Export, writing them did not (`TreeInMemory`, `Projector`)**
- What: `TreeInMemory.Export` and `Seen`, and `Projector.Seen`, stay in the outline, so both types still import `ThoughtTree.Domain.Export`; `Projection.cs` still names `ItemExported` to skip it. `TreeInMemory.Device` became public so that `BranchExport.SheetFor` can ask `past.HasExportFrom(tree.Device)`.
- Why: a reader who looks for "Export" finds half of it in the outline. Which device this is, is no fact of the tree. `Seen()` goes through the whole log on each export, although a projection could keep the highest clock per device as `PastExports` keeps the last formats.
- Fix: a later slice: Export writes its event through a contract, keeps its export point in a projection, and gets the device id as a value of its own. The skipped event in `Projection.cs` waits for the open point of M8.
- Effort: item. Protected: no.

**D7 · The list of features lists projections (`Features.cs`, `Program.cs:63-64`)**
- What: `AddFeatures` registers `ExportProjection`; Export's other services (`IReadableFiles`, `BranchFiles`) stay in `Program`.
- Why: ADR-105 names the features in one place only. The name `Features` promises that place, and a reader who takes Export out by its line there leaves two lines in `Program`.
- Fix: one method per feature in the list (`AddExport`) that registers all it brings; move Export's two lines there now, the other features with their slices. The adapter line depends on the open question where such an adapter lies.
- Effort: S. Protected: no.

## Line findings: production code

**C1 · `src/ThoughtTree.Domain/Outline/Projector.cs:76-92`**
- What: `known` is a number in `ChangeSince` and a list in `Continues`, ten lines apart. The pattern `known is [.., var last]` is also the check for "before was empty", which decides that an empty log is always followed by `FromTheStart`.
- Why: the eye stops twice: at the changed meaning, and at why an empty log does not "continue". The second matters, because D5 rests on it.
- Fix: `knownEvents` for the list and `knownCount` for the number; a private `HasEvents()` or an early return that shows the empty case.
- Effort: S. Protected: no.

**C2 · `src/ThoughtTree.Domain/Export/PastExports.cs:19`**
- What: call, lambda, type test and conditional in one line of about 170 characters.
- Why: the one rule of the type, "only exports count", stands at the far end of the line.
- Fix: a private static `Apply(PastExports past, TreeEvent treeEvent)` with the condition, and `change.Replay(this, Empty, Apply)`. Card B (b) needs the same method.
- Effort: S. Protected: no.

**C3 · `IHandOutEventLogChanges`, and the verbs around it**
- What: the only one of the 28 interfaces in `src/` whose name is a verb phrase. One step has six verbs on its way: `Keep`, `HandOut`, `Take`, `After`, `Replay`, `With`.
- Why: a reader follows a new event through five files and has to work out each time that it is the same step. `FeatureProjections`, the class behind the contract, does not say that it hands anything out.
- Fix: a noun for the contract (for example `IEventLogFollowers`, with `Follow(change)` on it and on `IFeatureProjection`), matching the spec class `FollowingTheEventLogSpecs`.
- Effort: S. Protected: yes (`PlantedProjection`).

**C4 · `src/ThoughtTree.Domain/Outline/EventLogChange.cs:17, 23`**
- What: two types without a file of their own; their positional parameter `InAgreedOrder` has the name of the inherited property, so the compiler makes no second property and passes the value on. Whether it does is not visible in the code.
- Why: the reader stops to ask whether there are two lists.
- Fix: name the parameter `events`-like after its role with an ordinary constructor, as the base has it. The one-file-two-cases layout is fine for a closed record; keep it.
- Effort: S. Protected: no.

**C5 · `src/ThoughtTree.Client.App/Outline/TreeInMemory.cs:119-124`**
- What: `Keep` hands out a change also when nothing changed (an import that created nothing); every feature is then called with "0 events".
- Why: "Keep … HandOut" reads as "something new"; a later feature that reacts to being called reacts to nothing. Harmless as of 2026-12-31.
- Fix: return early when `next` is the projector it already has.
- Effort: S. Protected: no.

**C6 · `src/ThoughtTree.Client/Features.cs:13-18`**
- What: the projection is a singleton and its interface is registered as transient; the same forwarding in `Program.cs` uses `AddSingleton`. The lambda parameter is `provider` here and `services` there.
- Why: the reader checks whether two objects can arise (they cannot).
- Fix: `AddSingleton<IFeatureProjection>(services => …)`. Check the spec host first, which replaces singletons by transients.
- Effort: S. Protected: no.

## Line findings: specifications and tests

**T1 · `tests/support/ThoughtTree.Testing/Export/ExportsInTheLog.cs`, two `.csproj` files**
- What: extension methods on `Projector` with the names of the two members the slice removed, made visible by a global `Using` in the project files of `Domain.Specs` and `Domain.Properties`. Two callers: `ExportingSpecs.cs:89-110` and `ExportPointProperties.cs:57`.
- Why: `log.HasExportFrom(…)` reads as if the `Projector` still answered the question. Neither the file nor its `using` lines show where the answer comes from, so the tests hide the design change they should show. Production code has no such call.
- Fix: the two scenarios ask `ExportsOfOneTree` or `PastExports`; the extension class and both global usings go.
- Effort: S. Protected: yes (`ExportingSpecs` is on `main`; list it under ADR-099).

**T2 · `ExportsOfOneTree.cs:13-18`, `CollectedClocks.cs:17-21`, `PastExportsProperties.cs:23-28`, `ReplayBudgets.cs:64-76`**
- What: the same loop four times: keep the old log, add, follow `ChangeSince`. `CloneRules` does not see it, because the token sequences differ. The one in `ReplayBudgets` is called `TakingOneAtATime`, like the extension in `tests/support`, which does something else.
- Why: four copies of "how a log is followed" beside the real one in `TreeInMemory.Keep`; they change together.
- Fix: one helper in `tests/support` that follows a log with a state and a replay function; the four callers hand in theirs. Smaller after card B.
- Effort: M. Protected: yes (two of the four).

**T3 · No Domain test notices that `ChangeSince` always starts over**
- What: the mutant that replaces the condition in `Projector.cs:79` by `false` survives `Domain.Specs` and `Domain.Properties`; so does `<` for `<=` in line 90. Both test classes compare only the result, which is the same either way.
- Why: that a change in order hands out only what is new is half of the type's purpose. Only `ReadingDomainEventsSpecs` (Client.App, no mutation tests) states it, and the budgets show it as time.
- Fix: a Domain spec "An event that arrives in order is the only one handed out", which counts the replayed events, and one for a log that did not change. The third survivor, `Projector.cs:95`, is older code of the same kind: rewinding instead of going on gives the same tree.
- Effort: S. Protected: yes (spec added).

**T4 · `tests/specify/ThoughtTree.Domain.Specs/Export/ExportingSpecs.cs:89`; `OpeningTheExportSheetSpecs.cs:28-29, 50-52, 75-77, 100-101, 135-136`**
- What: `log.LatestExportOf(…)?.Format.ShouldBe(…)`: when the value before `?.` is null, nothing is asserted.
- Why: "Then its latest export is OPML" passes for a log that remembers no export; line 89 now guards the moved code. The scenarios of the second file from line 160 on use `ShouldNotBeNull()`, so one file has both forms.
- Fix: `ShouldNotBeNull()` before the member, everywhere.
- Effort: S. Protected: yes (assertion made stronger; list under ADR-099).

**T5 · `tests/specify/ThoughtTree.Client.App.Specs/Outline/ReadingDomainEventsSpecs.cs`, `Support/PlantedProjection.cs`, `Support/Device.cs:57-59`**
- What: the scenarios describe the framework's contract but lie in `Outline`. "Planted" is the word of AGENTS.md section 4 for a breach that a rule has to find. `Device`, the user's device, gets two members about "a feature".
- Why: whoever changes `Framework.Contracts` does not look for its specs under `Outline`; "planted projection" sounds like a deliberate mistake.
- Fix: folder `Framework.Contracts` in the specs; `ReadingFeature` for the helper; one member `Feature` on `Device` that returns it, with `TitlesRead` and `EventsReadLast`.
- Effort: S. Protected: yes.

**T6 · `tests/specify/ThoughtTree.Client.App.Specs/Export/OpeningTheExportSheetSpecs.cs:233`**
- What: the title names the format, the Then step also the short warning.
- Why: one behaviour per scenario, stated by the title.
- Fix: "After an import the sheet still knows the last export", or leave the warning to `D_180_After_one_export_…`.
- Effort: S. Protected: yes.

**T7 · `tests/secure/ThoughtTree.Domain.Properties/Export/PastExportsProperties.cs:18-32, 43-52`**
- What: the name says every event is taken twice; the code repeats three (`Take(3)`, a number without a name), always at the end. `InPieces` walks a chain of `Skip` calls with a counter that is used only modulo the sizes.
- Fix: name the number (`EventsArrivingAgain`) and say "and some of them again"; cut the array with an index and a slice.
- Effort: S. Protected: no.

**T8 · `tests/secure/ThoughtTree.Domain.Properties/Export/PastExportsProperties.cs:36-42`**
- What: one test for the printed text of two types, in the class of one. It prints `FromTheStart` but not `AddedAtTheEnd`, and `PastExports` only while empty, where nothing could leak.
- Fix: a test of its own for `EventLogChange` beside the other Outline properties, with both cases; print `PastExports` with an export in it.
- Effort: S. Protected: no.

**T9 · `tests/secure/ThoughtTree.Domain.Properties/Export/ExportPointProperties.cs:50-59`**
- What: "A device has exported exactly when the log holds an export of it" tests `PastExports`, not the export point, and `PastExportsProperties` checks the same answer on stronger input.
- Fix: delete it together with T1, naming the property that covers it.
- Effort: S. Protected: yes (a gate test; needs human approval).

**T10 · `tests/secure/ThoughtTree.Domain.Budgets/Outline/ReferenceHistories.cs:58-64`**
- What: `WithExports` replaces every twentieth event of `BranchingTree`. That is harmless only because `BranchingTree` has its own `index % 20` and writes an archive at 19.
- Why: change the rhythm there, and `WithExports` silently replaces creates, so the budget measures a log full of reports.
- Fix: one constant for the rhythm, used by both, and the name `ExportsInsteadOfArchives`.
- Effort: S. Protected: no.

**T11 · `tests/specify/ThoughtTree.Domain.Specs/Export/RememberingExportsSpecs.cs:61`**
- What: "does not count for this one" has nothing "this one" could refer to; the Then step names the laptop.
- Fix: "A late export from the phone does not count as one of the laptop".
- Effort: S. Protected: yes.

Scenario classes against what they name: `OpeningTheExportSheetSpecs` (command; the When step opens the sheet) and `ReadingDomainEventsSpecs` (display; the Then step shows what was read) fit. `RememberingExportsSpecs` and `FollowingTheEventLogSpecs` are Domain classes, which the rule leaves out; their names fit.

## Decision cards

**Card A · What `ChangeSince` promises (D3)**
- (a) Only a later state of the same log: the scenario "A shorter event log than before starts the collecting over" and the length check go. Consequence: less code, and one spec on `main` is deleted. Risk: a later caller with another log gets a wrong answer without an error, unless the precondition is in the name (`ChangeSinceEarlier`) or fails loudly.
- (b) Any log: `Continues` compares every known event. Consequence: the promise of the spec holds everywhere. Risk: each written event costs time in proportion to the log, against PF6, unless the comparison stops early where both lists share their nodes.
- (c) The log answers with its change: `Add` and `AddRange` return the new projector together with the change. Consequence: two logs are never compared, and the wrong call cannot be written. Risk: every caller of `Add` and `AddRange` changes, and an import that adds in several steps has to join its changes.
- (d) As it is. Consequence: no work. Risk: the case of the equally long log stays open until a stored or restored log is opened.

**Card B · What a feature brings for its projection (D4)**
- (a) As it is: `Take(EventLogChange)`. Consequence: a feature is free in how it keeps its state. Risk: each feature repeats the holder and the replay call, and can swap start and current state.
- (b) A start value and a function: the contract asks for `Empty` and `Apply(state, event)`; a part in `Framework.Parts` holds the state and starts over. Consequence: a feature cannot get the protocol wrong, and `ExportProjection` has no mutable property. Risk: a generic contract, a second way to read the state, and work that a decision for Fluxor may replace.
- (c) Keep `Take`, but make the two states distinct: `Replay` takes one value that holds both, or two named methods. Consequence: small change, the swap no longer compiles. Risk: the repeated holder stays.
