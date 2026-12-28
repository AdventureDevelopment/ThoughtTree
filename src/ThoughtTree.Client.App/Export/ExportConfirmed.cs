using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed record ExportConfirmed : ISheetDone
{
    private ExportConfirmed(ExportChoice choice, ExportPoint seen, WrittenBranch written)
    {
        this.Item = choice.Item;
        this.Format = choice.Format;
        this.Seen = seen;
        this.Written = written;
    }

    public SheetName Sheet => ExportParts.Sheet;

    public ItemId Item { get; }

    public FormatChoice Format { get; }

    public ExportPoint Seen { get; }

    public WrittenBranch Written { get; }

    public static ExportConfirmed? From(ChosenExport chosen, ITreeReading tree) =>
        chosen.Choice is { } choice && choice.Warning.AllowsTheExport() ? new(choice, tree.Projector.Seen(), BranchExport.Write(choice, tree.Projector.Tree)) : null;

    public override string ToString() => $"Confirmed export of {this.Written.Items.Value} items as {this.Format}";
}
