# What the four architecture rules say when Export is taken off

Second part of [the proposal on the scenarios](2026-12-29-scenarios-that-name-a-feature.md). Tried on `claude/spike-scenarios` where it says so; the [review](../reviews/2026-12-29-what-the-red-tests-say-review.md) is carried in. The rules stay as they are, and tidying their lists is no answer: each entry names something that still ties Export to the rest.

## What each one says

| Rule and list | Finding | Principle | Change |
| --- | --- | --- | --- |
| `FeatureRules`, `known-breaches.txt`: Export -> Outline, Export -> Formatting | General things stand in older features' folders | Interface segregation | They move to where all may use them (below). Tried: both entries go |
| `MakerRules`, `only-makers.txt`: six entries, all Export's | A feature's own rule stands in a list for all | Single responsibility, open/closed | Each feature names its makers in its own folder; the shared list keeps only shared types. Tried; a second feature that names itself maker of the same type is found |
| `FeatureChangeRules`: a folder "Export" is left | Eleven test classes for `Formats` lie in Export's folders since `Formats` moved out. And `Domain/Export` stays | Single responsibility | The eleven move, word for word, to folders called `Formats` (coordinator, 2026-12-29). Tried. `Domain/Export`: open |
| `FeatureNameRules`, `feature-names.txt`: `Projection`, `OutlineCommands`, `TreeLines` | **A feature with a stored event of its own cannot be added, only woven in** | Open/closed, dependency inversion | For an event that only records, all three go. Tried |

## What Export takes from Outline and Formatting

| Taken | Also used by | Belongs |
| --- | --- | --- |
| `OfferedLook`, `BarIconShape` (type and `Of`) | every offered entry | `General`. Tried |
| Turning a branch into a document | copying needs it next (ADR-069) | a skill of its own, `Documents`. Tried |
| The Markdown reader, with `NoteText`, `NoteLines` and titles without marks | Formats, Documents, Capture, Focus, Import, Outline | a skill of its own, `Markdown`; Formatting keeps the editing. Tried |
| `VisibleCharacters`, for the file name | Import, Outline | `General`. Tried |

`Documents` is not in `Formats`, as the review proposed: `Formats` reads untrusted files, and the accepted `TypeDependencyRules` forbids it to know the tree (ADR-052). With `Markdown` out of Formatting, the entries of Capture, Formats and Import to Formatting go as well, and what reads untrusted files can no longer reach the editing code. No scenario changed.

**`ReadableFile` is shared, and only Export may make one**, since the warning comes first (ADR-019). It stays in the shared list as "guarded"; whoever saves a file names its maker in its folder, for the owner to see. Without any maker it stays guarded. The first feature to name itself is not found by a test: `makers.txt` needs the owner's review (`CODEOWNERS`, proposed).

## The invented feature and the lists

It needed no entry in any list under `eng/` (tried). A real feature will meet some:

- `log-areas.txt`, if its log lines start a new area ("tags.open" instead of "item.tag"). The owner's list, on purpose: it keeps the log's words few and free of content (ADR-051). Right as it is.
- `approved-primitives.txt` and `approved-comments.txt`: exceptions someone has to look at. Right as they are, and a feature can avoid them.
- `feature-names.txt`, if it stores an event: for the line in the log.

## The stored event of an export

ADR-078 says it "records a fact, not a change". So the Domain gets a kind for such events, `RecordedFact`; `Projection` passes over the kind and names no event of a feature, and `Export(...)` stands in `Domain/Export`. Event sourcing knows this: a projection handles the kinds it knows. Tried: no test touched, all green.

- **A forgotten or unknown event is still reported** (ADR-016, INV-10): only events of that kind are passed over.
- **Each feature brings the log line of its event** (tried): through `EventInTheLog` in `General`; `TreeLines` keeps the outline's seven. The accepted `TreeEventWordRules` asked the fixed table and so held the dependency itself. Now it asks the app put together with `Features.All`, as strict as before: one line in it changes, and its project refers to `ThoughtTree.Client`. **The owner has to agree.**
- **A finding, for the next independent look:** the event's line is named by a `CommandName`, though an event is no command. Right would be a type `EventName`. It needs an entry in `eng/approved-log-line-sources.txt`, which lists every file that makes a log line from a name instead of a literal, and `LogLineRules` would have to check its names too.
- **The export point leaves Export with ADR-078's update:** an import that updates a tree asks what the export had seen, so Import would know Export. What a device has seen at a moment is no matter of Export; it would belong beside the clocks. It matters only when that import is built.

## What is left

After the changes tried here, two rules are red when Export is taken off:

- `FeatureChangeRules`: the folder `Domain/Export` and its tests are left, and no feature of that name is.
- `TreeEventWordRules`: nobody brings the line of `ItemExported`.

Both have one cause: the stored event stays (owner, 2026-12-29) and outlives its feature. It is open whether each feature brings its own stored events.

Line 24 of the [note on the check](2026-12-28-export-with-fluxor-check.md) puts new stored events into `Domain/Outline`. That contradicts the owner's decision; for events that only record, the feature's own folder replaces it. For events that change what one sees of an item it is open who works them out, and that is not needed for Export.
