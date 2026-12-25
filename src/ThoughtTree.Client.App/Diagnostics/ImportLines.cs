using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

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

    private static readonly LogLine Added = LogLine.Named(LogWord.Of("import.add.end"));

    private static readonly LogLine Read = LogLine.Named(LogWord.Of("import.read.end"));

    private static readonly LogLine PickerAnswered = LogLine.Named(LogWord.Of("import.choose.end"));

    public static LogLine Choosing { get; } = LogLine.Named(LogWord.Of("import.choose.start"));

    public static LogLine PickerClosed { get; } = PickerAnswered.With(LogKeys.Outcome, Closed);

    public static LogLine FileChosen { get; } = PickerAnswered.With(LogKeys.Outcome, Chosen);

    public static LogLine Fetched { get; } = LogLine.Named(LogWord.Of("import.fetch.end"));

    public static LogLine ReadingCancelled { get; } = Read.With(LogKeys.Outcome, Cancelled);

    public static LogLine Fetching(ByteCount size) => LogLine.Named(LogWord.Of("import.fetch.start")).With(LogKeys.Size, size);

    public static LogLine Reading(ChosenFileName file) =>
        LogLine.Named(LogWord.Of("import.read.start")).With(LogKeys.Format, Path.GetExtension(file.Text).ToUpperInvariant() switch
        {
            ".OPML" => Opml,
            ".MD" or ".MARKDOWN" => Markdown,
            _ => Other,
        });

    public static LogLine HasRead(ImportSheet sheet) => sheet.Match(ReadWith, (offer, _) => ReadWith(offer), Refusing);

    public static LogLine Refusing(Refusal refusal) => Read.With(LogKeys.Outcome, Refused).With(LogKeys.Reason, refusal.Match(WordOf, (_, _) => TooLarge, _ => TooManyItems));

    public static LogLine Adding(ItemCount items, Mark target, ByteCount? memory) =>
        WithMemory(LogLine.Named(LogWord.Of("import.add.start")).With(LogKeys.Items, items).With(LogKeys.Into, WordOf(target)), memory);

    public static LogLine Progress(ItemCount done) => LogLine.Named(LogWord.Of("import.add.progress")).With(LogKeys.Items, done);

    public static LogLine HasAdded(AddOutcome outcome, ByteCount? memory) => WithMemory(Added.With(LogKeys.Outcome, outcome switch
    {
        AddOutcome.Added => Done,
        AddOutcome.Cancelled => Cancelled,
        AddOutcome.TreeChanged => LogWord.Unknown,
    }), memory);

    private static LogLine WithMemory(LogLine line, ByteCount? memory) => memory is { } used ? line.With(LogKeys.Memory, used) : line;

    private static LogLine ReadWith(ImportOffer offer) => Read.With(LogKeys.Outcome, Done).With(LogKeys.Items, offer.Plan.Imported);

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
