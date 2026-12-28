using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal static class ImportLines
{
    private static readonly LogWord Format = LogWord.Of(nameof(Format));

    private static readonly LogWord Into = LogWord.Of(nameof(Into));

    private static readonly LogWord Reason = LogWord.Of(nameof(Reason));

    private static readonly LogWord Size = LogWord.Of(nameof(Size));

    private static readonly LogWord Cancelled = LogWord.Of(nameof(Cancelled));

    private static readonly LogWord Chosen = LogWord.Of(nameof(Chosen));

    private static readonly LogWord Closed = LogWord.Of(nameof(Closed));

    private static readonly LogWord Done = LogWord.Of(nameof(Done));

    private static readonly LogWord Other = LogWord.Of(nameof(Other));

    private static readonly LogWord Refused = LogWord.Of(nameof(Refused));

    private static readonly LogWord TooLarge = LogWord.Of(nameof(TooLarge));

    private static readonly LogWord TooManyItems = LogWord.Of(nameof(TooManyItems));

    private static readonly LogLine ChoiceEnds = LogLine.Of("import.choose.end");

    private static readonly LogLine FetchEnds = LogLine.Of("import.fetch.end");

    private static readonly LogLine ReadingEnds = LogLine.Of("import.read.end");

    private static readonly LogLine AddingEnds = LogLine.Of("import.add.end");

    public static LogLine Choose { get; } = LogLine.Of("import.choose");

    public static LogLine ChooseHeadings { get; } = LogLine.Of("import.choose-headings");

    public static LogLine ShowEncodings { get; } = LogLine.Of("import.show-encodings");

    public static LogLine ReadAgain { get; } = LogLine.Of("import.read-again");

    public static LogLine Add { get; } = LogLine.Of("import.add");

    public static LogLine Cancel { get; } = LogLine.Of("import.cancel");

    public static LogLine Choosing { get; } = LogLine.Of("import.choose.start");

    public static LogLine PickerClosed { get; } = ChoiceEnds.With(LogKeys.Outcome, Closed);

    public static LogLine FileChosen { get; } = ChoiceEnds.With(LogKeys.Outcome, Chosen);

    public static LogLine Fetched { get; } = FetchEnds;

    public static LogLine Reading { get; } = LogLine.Of("import.read.start");

    public static LogLine Fetching(ByteCount size) => LogLine.Of("import.fetch.start").With(Size, size.ForTheLog());

    public static LogLine NotFetched(Refusal refusal) => Refusing(FetchEnds, refusal);

    public static LogLine HasRead(ImportSheet sheet, RecognisedFormat format) =>
        sheet.Match(offer => ReadWith(offer, format), (offer, _) => ReadWith(offer, format), refusal => Refusing(ReadingEnds, refusal));

    public static LogLine Adding(ItemCount items, Mark target) =>
        LogLine.Of("import.add.start").With(LogKeys.Items, items.ForTheLog()).With(Into, WordOf(target));

    public static LogLine Progress(ItemCount done) => LogLine.Of("import.add.progress").With(LogKeys.Items, done.ForTheLog());

    public static LogLine HasAdded(AddOutcome outcome) => AddingEnds.With(LogKeys.Outcome, outcome switch
    {
        AddOutcome.Added => Done,
        AddOutcome.Cancelled => Cancelled,
        AddOutcome.TreeChanged => LogWord.Unknown,
    });

    public static LogLine CancelledIn(ImportStep step) => EndOf(step).With(LogKeys.Outcome, Cancelled);

    private static LogLine EndOf(ImportStep step) => step switch
    {
        ImportStep.Choose => ChoiceEnds,
        ImportStep.Fetch => FetchEnds,
        ImportStep.Read => ReadingEnds,
        ImportStep.Add => AddingEnds,
    };

    private static LogLine ReadWith(ImportOffer offer, RecognisedFormat format) =>
        ReadingEnds.With(LogKeys.Outcome, Done).With(Format, WordOf(format)).With(LogKeys.Items, offer.Plan.Imported.ForTheLog());

    private static LogLine Refusing(LogLine end, Refusal refusal) =>
        end.With(LogKeys.Outcome, Refused).With(Reason, refusal.Match(LogWord.OfCase, (_, _) => TooLarge, _ => TooManyItems));

    private static LogWord WordOf(RecognisedFormat format) => format switch
    {
        RecognisedFormat.Markdown or RecognisedFormat.Opml => LogWord.OfCase(format),
        RecognisedFormat.Neither => Other,
    };

    private static LogWord WordOf(Mark target) => target switch
    {
        Mark.Collapsed or Mark.Expanded => LogWord.OfCase(target),
        Mark.Dot => LogWord.Of("empty"),
    };
}
