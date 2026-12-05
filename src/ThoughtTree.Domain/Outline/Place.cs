namespace ThoughtTree.Domain.Outline;

/// <summary>Where an item stands: under a parent, after a sibling (ADR-004).</summary>
public sealed record Place(ItemId? Parent, ItemId? After)
{
    /// <summary>The place a command moves an item to from its place, or null where it cannot move; the moving item may be one not yet in the tree.</summary>
    public delegate Place? Move(Tree tree, Place place, ItemId movingItem);

    public static Place Of(Tree tree, ItemId item) =>
        new(tree.ParentOf(item), tree.PreviousSibling.TryGetValue(item, out var above) ? above : null);
}
