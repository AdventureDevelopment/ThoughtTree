using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Formats;

public sealed record LeftOutDetail(DetailKind Kind, ItemCount Items)
{
    public override string ToString() => $"Detail of {this.Items.Value} items";
}
