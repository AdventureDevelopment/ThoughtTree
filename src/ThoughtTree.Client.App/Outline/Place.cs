using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

/// <summary>Where a line stands: under a parent, after a sibling (ADR-004).</summary>
internal sealed record Place(ItemId? Parent, ItemId? After)
{
    /// <summary>The place a line moves to, or null where it cannot move; the moving item is left out of its siblings.</summary>
    public delegate Place? Move(Tree tree, Place place, ItemId movingItem);

    public static Place Of(Tree tree, ItemId item)
    {
        var parent = tree.Find(item)!.Parent;
        var siblings = Children(tree, parent).ToList();
        var index = siblings.IndexOf(item);
        return new Place(parent, index > 0 ? siblings[index - 1] : null);
    }

    public static Place? Indented(Tree tree, Place place, ItemId movingItem) =>
        place.After is { } above ? new Place(above, LastOf(Siblings(tree, above, movingItem))) : null;

    public static Place? Outdented(Tree tree, Place place, ItemId movingItem) =>
        place.Parent is { } parent ? new Place(tree.Find(parent)!.Parent, parent) : null;

    public static Place? MovedUp(Tree tree, Place place, ItemId movingItem)
    {
        if (place.After is not { } above)
        {
            return null;
        }

        var siblings = Siblings(tree, place.Parent, movingItem);
        var index = siblings.IndexOf(above);
        return place with { After = index > 0 ? siblings[index - 1] : null };
    }

    public static Place? MovedDown(Tree tree, Place place, ItemId movingItem)
    {
        var siblings = Siblings(tree, place.Parent, movingItem);
        var index = place.After is { } above ? siblings.IndexOf(above) + 1 : 0;
        return index < siblings.Count ? place with { After = siblings[index] } : null;
    }

    private static IReadOnlyList<ItemId> Children(Tree tree, ItemId? parent) =>
        parent is { } parentId ? tree.ChildrenOf(parentId) : tree.TopLevelOrder;

    private static List<ItemId> Siblings(Tree tree, ItemId? parent, ItemId movingItem) =>
        Children(tree, parent).Where(sibling => sibling != movingItem).ToList();

    private static ItemId? LastOf(List<ItemId> siblings) => siblings.Count > 0 ? siblings[^1] : null;
}
