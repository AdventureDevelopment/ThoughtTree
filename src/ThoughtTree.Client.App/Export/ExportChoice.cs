using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed record ExportChoice(ItemId Item, FormatChoice? LastFormat, ExportWarning Warning)
{
    public ExportWarning Warning { get; private init; } = Warning;

    public FormatChoice Format { get; private init; } = LastFormat ?? FormatChoice.Markdown;

    public ExportChoice With(FormatChoice format) => this with { Format = format };

    public ExportChoice Tick() => this with
    {
        Warning = this.Warning switch
        {
            ExportWarning.FullUnread => ExportWarning.FullRead,
            ExportWarning.FullRead => ExportWarning.FullUnread,
            ExportWarning.Brief => ExportWarning.Brief,
            ExportWarning.BriefExplained => ExportWarning.BriefExplained,
        },
    };

    public ExportChoice Explain() => this with
    {
        Warning = this.Warning switch
        {
            ExportWarning.Brief or ExportWarning.BriefExplained => ExportWarning.BriefExplained,
            ExportWarning.FullUnread => ExportWarning.FullUnread,
            ExportWarning.FullRead => ExportWarning.FullRead,
        },
    };
}
