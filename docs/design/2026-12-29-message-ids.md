# Design note: message ids

- Sources: owner, 2026-12-29 ("Let's change to the ids for messages"); note [E](2026-12-28-export-with-fluxor-e.md), whose `MessageName` and `MessageWording` it replaces; ADR-032, 041, 051, 063, 089. Measured on a52ad39.
- UX decisions, current, none changes: D-87, 128, 180, 204, 205, 207.
- Behaviour: every message reads as today, in both languages, except one end of a sentence (step 5). The log stays as it is.

## The idea

Three things say which message it is today: its type picks the wording, `MessageName` is the log's word, and a third name is the key of the text. One id replaces them.

- A message is an **id** and its **values**: `exported`, with 3 and the file's name.
- The id names what happened. The log writes it, and never a value.
- The text stands in the feature's own texts under that id: `message.exported.one` and `message.exported.many`, or `message.not-saved` where nothing is counted.
- The message area asks for the text of an id. It knows no feature, event or message type.

**The known solution is .NET's own:** `IStringLocalizer` and resource files. The file without a language is English and is the default: .NET falls back to it when a translation is missing. What .NET lacks is choosing between "1 thought" and "3 thoughts"; that stays in `CountedTexts`.

## A finding: the six message types stay

I wanted to replace them by one general message. Accepted specs speak against it: six classes compare or name the types, such as `new MoveMessage(new TitleText("Ideas"))`, and three read `Imported`, `Into` and `Report` through a helper.

They are right: they ask what happened and with which values, never for the wording. The types also keep the values safe: `new ExportMessage(items, file)` does not compile with a wrong or missing value. So a type stays as the typed way to make a message, but nothing looks up anything by it any more. **No accepted spec changes.**

## Types

| Goes | Comes | Why it is needed |
| --- | --- | --- |
| `MessageName` | `MessageId`, the same type renamed | the one id |
| `MessageWording`, a function per message type | `MessageTexts`: "my messages' texts are in `ExportTexts`", one line per feature | the area must find the feature's texts without knowing the feature |
| `MessageWordings`, a table by type | `TextOfAMessage`: id and values in, `FeatureText` out | the one lookup |
| `OlderWordings` | three such lines, for the texts of the outline, the import and the app log | – |
| `CapturedKeyOf`, `ExportedKeyOf` and ten keys | the ids in the resource files | – |
| – | `MessageValue`: a count or words | the lookup must see what is counted; words never show when printed (ADR-089) |

`ScreenMessage` has two members: `Id` and `Values`. An export gives `exported` and its count and file.

**SOLID:** a new message adds its type and its texts and changes no existing code (open/closed). The feature says what happened, the resource file how it reads (single responsibility).

## All six messages

| Message | Id | Values |
| --- | --- | --- |
| Export | `exported` | count, file name |
| Not saved | `not-saved` | – |
| Capture | `captured` | count, inbox |
| Move | `moved` | target |
| Log copied | `log-copied` | – |
| Import | `imported`, with or without a report | count, target |

Today Import adds ", with an import report". By the owner's word that end goes, and the button "Open the report" takes its place: [note on the button](2026-12-29-button-in-a-message.md). `ReportKept` stays: two accepted scenarios read it.

## The log

- All six words stay, `kind=imported` too: accepted specs read it, so the id is not called `import.added`.
- `LogWordRules` stays as strict: `MessageId.Of` takes only fixed text. The name changes in the rule and its examples, which only this branch has; `main` knows only `LogWord`.
- `eng/approved-log-words.txt`: one word in its comment.

## What finds a mistake

| Mistake | Found by |
| --- | --- |
| Wrong type or number of values when a message is made | the compiler |
| An id without an English text, or with two | a new spec over all message types |
| A text that asks for more or fewer values than the message has, or puts "1,200" formatting on words | the same spec, in every language |
| A missing German text | `Every_resource_file_has_a_language_file…`, unchanged |
| Two values swapped in a sentence | `WordingMessagesSpecs` (one row changes in step 5), `WordingTheExportMessageSpecs` |

The new spec makes one message of each type from sample values; a value without a sample turns it red. It replaces our own `BringingWordsSpecs`. Planted breaches: a missing text, a text too many, a value too many, a value too few.

## Steps, each green

1. `MessageName` becomes `MessageId`.
2. `Values`, `MessageTexts` and the lookup stand beside the old way; the new spec comes, with its planted breaches.
3. Export.
4. Capture, move, log copied.

**Stop here:** nothing visible has changed; only Import still goes the old way.

5. Import, without ", with an import report".
6. The old way goes.

**Stop here:** the ids are complete, but the message no longer mentions a report. The sheet before the import does. Better go on with the button before a release.

It starts from the export branch; the spike changes no message file, only a few lines of `ExportFeature`. The log line of a stored event (`TreeLines`) is another form.

## Rest of the template

- State, events, stored formats: none.
- Guarding specs: the two wording classes, `LoggingMessagesSpecs`, and the nine of the finding.
- Warning signs: `OutlineTexts` (39 public members) and `ImportTexts` (84) have sign 3; both shrink.
- Alternative: one general message without types; see the finding.
- **For the owner:** step 5 now, or together with the button?
