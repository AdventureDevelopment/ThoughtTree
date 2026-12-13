using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public readonly record struct NodeKey(string Value)
{
    public override string ToString() => this.Value;

    internal static NodeKey Of(ItemId item) => new(item.Value);

    internal static NodeKey OfMovedLine(ItemId item, int moves) => new($"{Of(item)}/{moves}");

    internal ItemId ToItem() => new(this.Value);
}
