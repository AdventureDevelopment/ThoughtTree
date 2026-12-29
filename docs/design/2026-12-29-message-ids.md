# Design note: message ids

- Sources: owner, 2026-12-29: "Let's change to the ids for messages"; "Leave the older messages, they are outside of our touched code". Note [E](2026-12-28-export-with-fluxor-e.md), whose `MessageWording` this replaces; ADR-032, 041, 051, 063, 089. Measured on 506b55c.
- **The adapter is a suggestion the owner has not confirmed.** Tried in a throwaway copy, nothing is built.
- UX decisions, current, none changes: D-87, 128, 180, 204, 205, 207.
- Behaviour: every message reads as today, in both languages.

## The idea

Today a message's type picks its wording, `MessageName` is its word in the log, and a third name is the key of the text. One id replaces them.

- A message is an **id** and its **values**: `exported`, with 3 and the file's name.
- The id names what happened. The log writes it, never a value.
- The text stands in the feature's own texts under the id: `message.exported.one`, `message.exported.many`, `message.not-saved`.
- The message area, its state and the log know an id and values. They know no feature, no event, no type of message.

**The known solution is .NET's own:** `IStringLocalizer` and resource files. The file without a language is English and is the default when a translation is missing. What .NET lacks is choosing between "1 thought" and "3 thoughts"; that stays in `CountedTexts`.

## The four older messages: an adapter

Capture, move, import and the copied log stay as they are. **None of their files changes**, neither code nor texts.

- They go on giving their `ScreenMessage` to `ScreenContext.Show`. There one line changes: it hands on the translated message.
- `Outline/OlderMessages` translates: one line per message, saying its values. When a feature is rebuilt, its line goes.
- `OlderWordings`, which exists, says which old key belongs to which id.

**Dependencies:** the translator lies in `Outline`, because all four pass there. `Outline` knows Capture and Import already, so **`known-breaches.txt` gains no entry** (`FeatureRules` run, green). Nothing in `General` or `Parts` knows the translator.

**What remains only for the older ones:** `ScreenMessage`, and `WorkEnded`, which carries the translated message. Both go with the last of the four. A rule lets only these four derive from `ScreenMessage`, so no new one takes the old way.

**`MessageName` becomes the id as it is.** Renaming it `MessageId` would change four of the older files, so the name waits until they are rebuilt. In return the id stands in one place, and `LogWordRules` and its list stay untouched.

## "With an import report" meanwhile

The import message knows only that there is a report. The translator gives such a message the id `imported-with-report`; its text is today's, glued together as today.

- The log then writes `kind=imported-with-report` instead of `imported`: a fact, no content (ADR-051). No accepted spec covers this case.
- It is for the meantime. With the [button](2026-12-29-button-in-a-message.md) Import has one id again, as the owner decided.

## What the accepted specs say

Six classes compare what shows with a typed message, such as `new CaptureMessage(…)`; three read the import's values. They ask what happened and with which values, and that is right.

- So the translated message keeps the original inside. The spec helper `Device.Message` hands that out; state and area cannot see it. **No scenario changes:** all 1,652 of the application layer are green in the trial.
- `ExportMessage` and `NotSavedMessage` stay as types for the same reason. They also keep values safe: `new ExportMessage(items, file)` does not compile with a wrong or missing value.

## Types

| Type | Purpose, and why it is needed |
| --- | --- |
| `ResultMessage` (new, `General`) | id and values; what state, area and log know |
| `MessageValue` (new, `General`) | a count or words; the lookup must see what is counted, and printing shows no words (ADR-089) |
| `MessageWords` (new) | the words in it; `PrimitiveRules` refused a bare `string` |
| `MessageText` (new, Client) | "the text of this id is in `ExportTexts`", one line per message |
| `OlderMessage`, `OlderMessages` (new, `Outline`) | the adapter |
| `MessageWording` | goes |
| `MessageWordings` | looks up by id instead of type |
| `ExportedKeyOf` and three keys | go; the ids are the keys |

**SOLID:** a new message adds its type, its text and one line in its feature, and changes nothing else (open/closed). The adapter turns the dependency around: the old side knows the new form, never the reverse.

## What finds a mistake

| Mistake | Found by |
| --- | --- |
| Wrong type or number of values | the compiler |
| An id without an English text, or with two | a new spec over all messages, the older four included |
| A text that asks for more or fewer values than its message has | the same spec, in every language |
| An older message without a translation | the same spec |
| A missing German text | `Every_resource_file_has_a_language_file…`, unchanged |
| Values swapped in a sentence | `WordingMessagesSpecs`, `WordingTheExportMessageSpecs` |

It replaces our own `BringingWordsSpecs`. Planted breaches: a missing text, one too many, a value too many, one too few, a missing translation.

## Steps, each green

1. The new types and the lookup by id stand beside the old way; the new spec with its planted breaches.
2. State, area and log take ids. Export gives them itself, the older four through the adapter.
3. The old way and its types go.

**Stop here:** finished without the button.

It starts from the export branch; the spike changes no message file, only lines of `ExportFeature`.

## Rest of the template

- State, events, stored formats: none.
- Guarding specs: the two wording classes, `LoggingMessagesSpecs`, and the nine classes above.
- Warning signs: `ScreenContext` has sign 7 already (one line changes); the others none.
- Alternative: change all six. Not chosen (owner).
- **For the owner:** the adapter, and the log's word `imported-with-report`.
