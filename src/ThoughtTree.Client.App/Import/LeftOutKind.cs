using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record LeftOutKind(DetailKind Kind, ItemCount Items)
{
    public override string ToString() => $"Detail of {this.Items.Value} items";
}
