using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed record ExportSheet
{
    internal ExportSheet(TitleText subject, ItemCount items, FormatChoice? lastFormat, ExportWarning warning)
    {
        this.Subject = subject;
        this.Items = items;
        this.LastFormat = lastFormat;
        this.Format = lastFormat ?? FormatChoice.Markdown;
        this.Warning = warning;
    }

    public TitleText Subject { get; }

    public ItemCount Items { get; }

    public FormatChoice? LastFormat { get; }

    public FormatChoice Format { get; private init; }

    public ExportWarning Warning { get; private init; }

    public ExportSheet Choose(FormatChoice format) => this with { Format = format };

    public ExportSheet Tick() => this with
    {
        Warning = this.Warning switch
        {
            ExportWarning.FullUnread => ExportWarning.FullRead,
            ExportWarning.FullRead => ExportWarning.FullUnread,
            ExportWarning.Brief => ExportWarning.Brief,
            ExportWarning.BriefExplained => ExportWarning.BriefExplained,
        },
    };

    public ExportSheet Explain() => this with
    {
        Warning = this.Warning switch
        {
            ExportWarning.Brief or ExportWarning.BriefExplained => ExportWarning.BriefExplained,
            ExportWarning.FullUnread => ExportWarning.FullUnread,
            ExportWarning.FullRead => ExportWarning.FullRead,
        },
    };

    public bool MayExport() => this.Warning switch
    {
        ExportWarning.FullUnread => false,
        ExportWarning.FullRead or ExportWarning.Brief or ExportWarning.BriefExplained => true,
    };

    public override string ToString() => $"Export of {this.Items.Value} items as {this.Format}, {this.Warning}";
}
