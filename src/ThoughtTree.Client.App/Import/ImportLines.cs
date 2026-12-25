using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal static class ImportLines
{
    private static readonly LogWord Cancelled = LogWord.Of(nameof(Cancelled));

    private static readonly LogWord Chosen = LogWord.Of(nameof(Chosen));

    private static readonly LogWord Closed = LogWord.Of(nameof(Closed));

    private static readonly LogWord Done = LogWord.Of(nameof(Done));

    private static readonly LogWord Markdown = LogWord.Of(nameof(Markdown));

    private static readonly LogWord Opml = LogWord.Of(nameof(Opml));

    private static readonly LogWord Other = LogWord.Of(nameof(Other));

    private static readonly LogWord Refused = LogWord.Of(nameof(Refused));

    private static readonly LogWord TooLarge = LogWord.Of(nameof(TooLarge));

    private static readonly LogWord TooManyItems = LogWord.Of(nameof(TooManyItems));

    private static readonly LogWord Collapsed = LogWord.Of(nameof(Collapsed));

    private static readonly LogWord Expanded = LogWord.Of(nameof(Expanded));

    private static readonly LogWord Empty = LogWord.Of(nameof(Empty));

    private static readonly LogLine ChoiceEnds = LogLine.Named(LogWord.Of("import.choose.end"));

    private static readonly LogLine FetchEnds = LogLine.Named(LogWord.Of("import.fetch.end"));

    private static readonly LogLine ReadingEnds = LogLine.Named(LogWord.Of("import.read.end"));

    private static readonly LogLine AddingEnds = LogLine.Named(LogWord.Of("import.add.end"));

    public static LogLine Choosing { get; } = LogLine.Named(LogWord.Of("import.choose.start"));

    public static LogLine PickerClosed { get; } = ChoiceEnds.With(LogKeys.Outcome, Closed);

    public static LogLine FileChosen { get; } = ChoiceEnds.With(LogKeys.Outcome, Chosen);

    public static LogLine Fetched { get; } = FetchEnds;

    public static LogLine Reading { get; } = LogLine.Named(LogWord.Of("import.read.start"));

    public static LogLine Fetching(ByteCount size) => LogLine.Named(LogWord.Of("import.fetch.start")).With(LogKeys.Size, size);

    public static LogLine NotFetched(Refusal refusal) => Refusing(FetchEnds, refusal);

    public static LogLine HasRead(ImportSheet sheet, RecognisedFormat format) =>
        sheet.Match(offer => ReadWith(offer, format), (offer, _) => ReadWith(offer, format), refusal => Refusing(ReadingEnds, refusal));

    public static LogLine Adding(ItemCount items, Mark target) =>
        LogLine.Named(LogWord.Of("import.add.start")).With(LogKeys.Items, items).With(LogKeys.Into, WordOf(target));

    public static LogLine Progress(ItemCount done) => LogLine.Named(LogWord.Of("import.add.progress")).With(LogKeys.Items, done);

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
        ReadingEnds.With(LogKeys.Outcome, Done).With(LogKeys.Format, WordOf(format)).With(LogKeys.Items, offer.Plan.Imported);

    private static LogLine Refusing(LogLine end, Refusal refusal) =>
        end.With(LogKeys.Outcome, Refused).With(LogKeys.Reason, refusal.Match(WordOf, (_, _) => TooLarge, _ => TooManyItems));

    private static LogWord WordOf(RecognisedFormat format) => format switch
    {
        RecognisedFormat.Markdown => Markdown,
        RecognisedFormat.Opml => Opml,
        RecognisedFormat.Neither => Other,
    };

    private static LogWord WordOf(Mark target) => target switch
    {
        Mark.Collapsed => Collapsed,
        Mark.Expanded => Expanded,
        Mark.Dot => Empty,
    };

    private static LogWord WordOf(RefusalReason reason) => reason switch
    {
        RefusalReason.NeitherFormat => LogWord.Of(nameof(RefusalReason.NeitherFormat)),
        RefusalReason.Empty => Empty,
        RefusalReason.NothingReadable => LogWord.Of(nameof(RefusalReason.NothingReadable)),
        RefusalReason.NewerVersion => LogWord.Of(nameof(RefusalReason.NewerVersion)),
        RefusalReason.NotHandedOver => LogWord.Of(nameof(RefusalReason.NotHandedOver)),
    };
}
