namespace ThoughtTree.Domain.Outline;

public sealed record Place(ItemId? Parent, ItemId? After)
{
    public delegate Place? Move(Tree tree, Place place, ItemId movingItem);

    public static Place Of(Tree tree, ItemId item) =>
        new(tree.ParentOf(item), tree.PreviousSibling.TryGetValue(item, out var above) ? above : null);
}
