# Review: what the red tests say

Report of the independent reviewer, 2026-12-29, word for word. N1 is [the note on the scenarios](../design/2026-12-29-scenarios-that-name-a-feature.md), N2 [the note on the rules](../design/2026-12-29-what-the-architecture-rules-say.md), both at f8dfdae; the prototype is 8d331b2 on `claude/spike-scenarios`.

---

**Holds with changes.** Specs naming their features, and the looks leaving Outline, are right. The stand-in hides a finding, the next feature can still be locked out, and part of what is "open" on events can be solved now. N1 = note on scenarios, N2 = note on rules.

**First task, by weight**
1. **The stand-in turns a correct red green** (N1:23; `DeviceSheets.cs:37`, `Device.cs:42`). Without Export the real menu shows "Focus, Open link, Import…" (printed from the composed app), while ten scenarios stay green with "Export". The stand-in carries all 13; without it exactly 13 are red (10 menu, 2 waiting, 1 log). About our code: `ItemMenu.cs:28` fixes Focus, Open link and Import, so the menu cannot be tested alone. Once they are offered too, this way needs a stand-in for each. The ten sentences describe the whole app's menu, so red is right when Export goes. Smallest change: no stand-in for the ten; count them as the fourth, largest exception and put them to the owner. For the three sheet scenarios it is honest: the code needs any sheet.
2. **A feature that is not always available is locked out** (`StartOfTheApp.cs:24`, `OfferedInTheItemMenu.cs:17`). The helper chooses every command on the first item and throws if it is not offered. "Tags" with `IsAvailableFor => false`: 6 of our own scenarios red, and Tags may not repair them. This would hit "Paste below". The trial hid it because its Tags is always available. Change: the helper opens a sheet only for commands that are available.
3. **N2:44-49 leaves too much open.** ADR-078 already says an export "records a fact, not a change". Tried: a general `RecordedFact` in the Domain, `Projection` ignores that kind, and `Export(...)` moves to `Domain/Export` as an extension of `OutlineCommands`. No test touched; Domain specs, Domain properties and application specs green. `FeatureNameRules` reports two of three names as settled; `MakerRules` needs the maker's new name. `TreeLines` stays: it looks up each event type in a fixed list, so a new one throws.
4. **Exceptions 1 and 2 hide a skill** (`BranchExport.cs:24`, `ItemLinks.cs`). Turning a branch into a document exists only inside Export; copying needs it next (ADR-069). Move it to `Formats`: the tutorial's replacement scenario can then go through the tree, which N1:61 skips. The two texts still need Export. It also takes `NoteLines` and the Markdown reader out of Export (N2:20, 22), so splitting Formatting is not needed for Export. Read, not tried.
5. **Maker lists per feature are wrong for one entry** (N2:10; `only-makers.txt:8`). `ReadableFile` is shared, yet only Export may make one. In Export's folder that line would forbid the next feature that saves a file. Settle it first; the other five can move.
6. **`AppLogPrivacyProperties`:** a new feature is not in this run and may not add itself (Diagnostics is another folder). The guard for all is `LogWordRules` and `LogLineRules`; each feature needs a privacy run of its own. The accepted one stays and is reported.
7. **`BarIconShape` in `General` still names Focus, Import, Capture and Open link** (from line 29). Move only the type and `Of`; the named icons stay with their owners.
Good as they are: the log's scenario, `FeatureChangeRules` (code moved, tests did not), the arrow-key step.

**1. Trials.** Same as the worker's.
- Tags: all green, 1,162 browser specs included. Without Export: four rules red, the rest green, 1,047 browser specs included (new). Budgets green in both.
- Faults: 15 of 15 with Export, 14 of 15 without.
- My faults, planted in Tags. It closes others' sheets: old way red; new way red only in two planted-sheet scenarios. It wipes others' messages: old way 19 more red; new way only browser specs (7 in the part I ran).
- **It gives a user command of its own when any sheet closes, so the log gets a false line: old way 5 more red; new way nothing**, all 1,162 browser specs included. Change: a rule, with a planted breach, that no listener gives an `IUserCommand`.

**2. Word for word.** All 1,134 test methods of `main` are there and every scenario body is unchanged (compared by script). Two accepted rules, `LogLineRules` and `LogWordRules`, were already changed on the branch: wider, with one excepted file. List them in the pull request. Four of the branch's own scenarios changed; N1 names one. The only helper that changes what a scenario checks is the stand-in.

**3. Order scenario.** Fits D-167, D-59 and D-70; D-195 (icon) is not checked. Tags before Export passes `feature_changes.py` untouched. Gaps:
- It compares visible English words: "Tags…" is red, although D-204 uses "…" for Export and Import. Compare without "…".
- It sees only what is available at the start: a hidden "Labels" after Export passed. Check all registered commands.
- Archive after Import is impossible, as N1 says.

**4. Contradictions, and what needs the owner**
- N1:77 says no accepted spec changes, but exception 1 and N2's eleven classes move some; ADR-099 wants them listed.
- The plan (line 28 and "Open for the owner") and note E:85 still offer "move, keep or rewrite", against the new rule.
- Not in the notes: ADR-078 lets an import update from files by the export point. With that in `Domain/Export`, Import would have to know Export.
- Owner: may the ten menu scenarios go red when Export is taken off?

**5. Who works out a stored event (laid out only)**
- **Core knows every type** (today): one place for order, conflicts, undo. Price: each feature changes the core first and leaves a part behind.
- **Each feature its own projection** (read models): folder stands alone. Price: conflicts, undo and archiving solved per feature; more replay.
- **Core replays, features register a handler per type:** one replay, core keeps the order. Price: the Domain needs a feature list, state on items is loosely typed, each feature brings its undo.
- **A few general kinds** ("fact recorded", "value set", "link added"): conflicts and undo solved once. Price: ADR-016 wants new event types, so each would belong to a kind; less domain language.
- **In all four:** older apps keep and skip unknown events with a warning (ADR-016). An app without the feature would warn for good, unless the core knows "known, but switched off".

**Not checked:** a real phone, AOT, other browsers, mutation tests, the other maker entries one by one, D-167 with the owner. Nothing changed in the repository.
