using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed record ExportSheet
{
    internal ExportSheet(TitleText subject, ItemCount items, ExportChoice choice)
    {
        this.Subject = subject;
        this.Items = items;
        this.LastFormat = choice.LastFormat;
        this.Format = choice.Format;
        this.Warning = choice.Warning;
    }

    public TitleText Subject { get; }

    public ItemCount Items { get; }

    public FormatChoice? LastFormat { get; }

    public FormatChoice Format { get; }

    public ExportWarning Warning { get; }

    public bool MayExport() => this.Warning.AllowsTheExport();

    public override string ToString() => $"Export of {this.Items.Value} items as {this.Format}, {this.Warning}";
}
