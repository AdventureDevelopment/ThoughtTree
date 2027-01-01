using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Export;

internal sealed record PreparedExport(ItemId Item, ItemCount Items, FormatChoice Format, ExportPoint Seen, ReadableFile File)
{
    public override string ToString() => $"Prepared export of {this.Items.Value} items as {this.Format}";
}
