# What the four architecture rules say when Export is taken off

Second part of [the proposal on the scenarios](2026-12-29-scenarios-that-name-a-feature.md). Written down from the code, nothing tried unless it says so. The rules stay as they are, and tidying their lists is no answer: each entry names something that still ties Export to the rest.

## What each one says

| Rule and list | Finding | Principle | Change |
| --- | --- | --- | --- |
| `FeatureRules`, `known-breaches.txt`: Export -> Outline, Export -> Formatting | General things stand in older features' folders | Interface segregation | They move to where all may use them (below) |
| `MakerRules`, `only-makers.txt`: six entries, all Export's | A feature's own rule stands in a list for all | Single responsibility, open/closed | The list stands with the feature: a file in its folder, and the rule reads all of them |
| `FeatureChangeRules`: a folder "Export" is left | Eleven test classes for `Formats` lie in Export's folders since `Formats` moved out. And `Domain/Export` stays | Single responsibility | The eleven move, word for word, to folders called `Formats`. `Domain/Export`: open |
| `FeatureNameRules`, `feature-names.txt`: `Projection`, `OutlineCommands`, `TreeLines` | **A feature with a stored event of its own cannot be added, only woven in** | Open/closed, dependency inversion | Open |

## What Export takes from Outline and Formatting

| Taken | Also used by | Belongs |
| --- | --- | --- |
| `OfferedLook`, `ItemMenuEntryLook`, `BarIconShape` | every offered entry | `General`; tried in the first part, green |
| `VisibleCharacters` (for the file name) | Import, Outline | a general helper for text: `General` |
| `NoteLines` (for links in notes) | Focus, Formatting, Import, Outline | beside `MarkdownLines` |
| `PlainTitles`: a title without its marks | Capture, Outline | a skill for titles, as `Formats` is one for files |
| `InlineReader`, `FormatSpan`, `LinkTarget`, `MarkdownFence`, `MarkdownLines`: reading Markdown | Focus, Formats, Import, Outline | the same skill: reading Markdown is no feature |

So the larger finding: **"Formatting" is two things, the skill of reading Markdown and the feature that formats while somebody writes.** The skill comes out, as `Formats` came out of Export in piece D. One knot: `LinkTarget` names `NodeKey`, a type of Outline, which would have to move or be replaced by the item's id.

## The invented feature and the lists

It needed no entry in any list under `eng/` (tried). A real feature will meet some:

- `log-areas.txt`, if its log lines start a new area ("tags.open" instead of "item.tag"). The owner's list, on purpose: it keeps the log's words few and free of content (ADR-051). Right as it is.
- `approved-primitives.txt` and `approved-comments.txt`: exceptions someone has to look at. Right as they are, and a feature can avoid them.
- `only-makers.txt`, if it has a step like Export's confirmed warning. Goes with the change above.
- `feature-names.txt`, if it stores an event. Open, below.

## Can be done without the answer on events

1. The looks move to `General` (first part).
2. The skill of reading Markdown comes out of Formatting; `VisibleCharacters` and `NoteLines` move.
3. The eleven test classes of `Formats` move to folders of that name. The owner decides, since accepted specs move, word for word.
4. The makers' lists stand with their features.

After these, `known-breaches.txt` and `only-makers.txt` should hold nothing of Export, and only what belongs to the stored event stays red: its three names, `Domain/Export`, and the Domain's own tests of the event.

## Cannot be done without it

**Who works out what a stored event means, the core or the feature?** "Exported" is nearly the only event that merely records; tags, relations, themes, views and templates change what one sees of an item. Export's event follows from that answer. Until then these stay as they are:

- `Projection` names `ItemExported` only to do nothing with it. Without that case the event would count as unknown, and the app would warn (ADR-016, INV-10).
- `OutlineCommands.Export` makes the event, `TreeLines` names its log line.
- `Domain/Export` is a folder of a feature that is gone, yet has to stay, because stored events are read for good (ADR-002).

**A price of the decision of this morning, which the owner may not have been told:** with the event in `Domain/Export`, "delete its folder and its line" can never be the whole of it for a feature that stores something. One folder stays, and the folder rule has no word for it. That holds for every such feature, not only for Export.

**A contradiction to settle with it:** line 24 of the [note on the check](2026-12-28-export-with-fluxor-check.md) puts a new event into `Domain/Outline`, in a pull request before the feature, and says that this bends ADR-054. The owner's word of this morning says the feature's folder. Until the question is answered, the next feature with an event of its own should not start.

**Would need the owner in any case:** the reference model and `HistoryGen` name the event; an ADR has to say who works out what.
