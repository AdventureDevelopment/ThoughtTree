using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export.Formats;

public sealed record LeftOutDetail(DetailKind Kind, ItemCount Items)
{
    public override string ToString() => $"Detail of {this.Items.Value} items";
}
