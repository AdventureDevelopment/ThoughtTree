# Design note: message ids

- Sources: owner, 2026-12-29: "Let's change to the ids for messages"; "Leave the older messages, they are outside of our touched code". Note [E](2026-12-28-export-with-fluxor-e.md); ADR-032, 041, 051, 063, 089. Measured on 56f4038.
- Design review, 2026-12-29: "design changes", carried in. The reviewer tried the form in a throwaway copy: the 1,652 specs of the application layer and both wording classes are green. Nothing is built.
- UX decisions, current, none changes: D-87, 89, 128, 180, 203, 204, 205, 207.
- Behaviour: every message reads as today, in both languages, and the log writes the same words.

## The idea

Today a message's type picks its wording, `MessageName` is its word in the log, and a third name is the key of the text. For Export's two messages one id replaces them.

- A message is an **id** and its **values**: `exported`, with 3 and the file's name.
- The id names what happened. The log writes it, never a value.
- The text stands in the feature's own texts under the id: `message.exported.one`, `message.exported.many`, `message.not-saved`.

**The known solution is .NET's own:** `IStringLocalizer` and resource files. The file without a language is English and is the default when a translation is missing. What .NET lacks is choosing between "1 thought" and "3 thoughts"; that stays in `CountedTexts`.

**The ids keep today's words**, not `export.saved`: accepted specs read `kind=exported` and `kind=imported` in the log, and the older messages' words stand in files that stay untouched.

## The form

- `ScreenMessage` stays the base, with its id in `Name`. State, area, log, `ScreenContext` and `WorkEnded` go on holding it and **do not change**.
- `ResultMessage : ScreenMessage` is new and abstract. It adds the values. Export's two messages derive from it.
- `MessageWordings` looks up a `ResultMessage` by its id. For the four older ones it asks `OlderWordings` by type, as today. A line there goes when its feature is rebuilt.
- Capture, move, import and the copied log: none of their files changes. "With an import report" stays in its sentence until Import is rebuilt.

**The price:** until the last of the four is rebuilt, the lookup has two ways, and the area knows the shared base type. In return nothing is translated, and nothing is there only for tests.

## Types

| Type | Purpose, and why it is needed |
| --- | --- |
| `ResultMessage` (new, `General`) | id and values. Only a feature's own type can be made, never a bare one with an unknown id: it is abstract with a closed constructor |
| `MessageValue` (new, `General`) | a count or words: the lookup must see what is counted, and printing shows no words (ADR-089) |
| `MessageWords` (new, `General`) | the words in it; `PrimitiveRules` refuses a bare `string` |
| `MessageTexts` (new, Client) | "the texts of this id are in `ExportTexts`", one line per message; makes the key from the id |
| `MessageWordings` | gains the lookup by id |
| `MessageWording` | stays for the four older ones |
| `ExportedKeyOf` and three constants | go |

`ExportMessage` and `NotSavedMessage` stay as types: accepted specs compare them, and `new ExportMessage(items, file)` does not compile with a wrong value.

**SOLID:** a new message adds its type, its texts and one line in its own feature, and changes nothing else (open/closed).

## The text keys

The key is made from the id, so no constant names it. `ResourceTextRules` sees only literals and does not notice. Instead the new spec covers both directions: every id has its texts, and every key that starts with `message.` belongs to an id.

## What finds a mistake

| Mistake | Found by |
| --- | --- |
| A value of the wrong type | the compiler |
| No text for an id, two features with the same id, a left-over key | the new spec |
| A text that asks for more or fewer values than the message has | the new spec, in every language |
| Two values swapped, wrong words | the example sentences |
| A message without an example | the new spec |
| A new message that takes the older way | the new spec |
| A missing German text | `Every_resource_file_has_a_language_file…`, unchanged |

**The new spec** finds every message type by reflection. The examples are the rows of the wording classes, each with its English and German sentence; `WordingTheExportMessageSpecs` lies in Export's folder, so a feature brings its own. A type without a row fails, which closes the gap that a new message could swap its values unseen.

It names the four older types; the list only gets shorter. Planted breaches: no text, a left-over key, a value too many, one too few, no example, a fifth older message. It replaces our own `BringingWordsSpecs`.

## Specs and helpers

- No accepted scenario changes.
- `PhoneExport` (lines 99 and 102) names two keys that go; it asks `MessageTexts` for the key.
- `MessageOnThePage`, `EndedWork` and `Device.Message` stay: they take a `ScreenMessage`.
- Both wording classes keep their rows word for word and hand them to the new spec.

## Steps, each green

1. The new types and the lookup by id stand beside the old way, with the new spec and its planted breaches.
2. Export's two messages take it; their old keys, constants and wordings go.

It starts from the export branch; the spike changes no message file, only lines of `ExportFeature`.

## Rest of the template

- State, events, stored formats: none.
- Guarding specs: both wording classes, `LoggingMessagesSpecs`, `LoggingAnExportSpecs`, `ShowingTheExportMessageSpecs`.
- Warning signs: none.
- Alternatives: an adapter that translates the four older messages. Not chosen: a second list for the same four, a member only for tests and a new log word. Changing all six: not chosen (owner).
- For the owner: nothing open.
