using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed record ExportSheet
{
    private readonly ChosenExport.Open choice;

    internal ExportSheet(TitleText subject, ItemCount items, ChosenExport.Open choice)
    {
        this.Subject = subject;
        this.Items = items;
        this.choice = choice;
    }

    public static SheetName Name => ExportOpened.NameOfTheSheet;

    public TitleText Subject { get; }

    public ItemCount Items { get; }

    public FormatChoice? LastFormat => this.choice.LastFormat;

    public FormatChoice Format => this.choice.Format;

    public ExportWarning Warning => this.choice.Warning;

    public bool MayExport() => this.choice.MayExport();

    public override string ToString() => $"Export of {this.Items.Value} items as {this.Format}, {this.Warning}";
}
