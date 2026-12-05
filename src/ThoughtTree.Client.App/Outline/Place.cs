using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

/// <summary>Where a line stands: under a parent, after a sibling (ADR-004).</summary>
internal sealed record Place(ItemId? Parent, ItemId? After)
{
    public static Place Of(Tree tree, ItemId item)
    {
        var parent = tree.Find(item)!.Parent;
        var siblings = Children(tree, parent).ToList();
        var index = siblings.IndexOf(item);
        return new Place(parent, index > 0 ? siblings[index - 1] : null);
    }

    public Place? Indented(Tree tree, ItemId? self) =>
        this.After is { } above ? new Place(above, LastOf(Siblings(tree, above, self))) : null;

    public Place? Outdented(Tree tree) =>
        this.Parent is { } parent ? new Place(tree.Find(parent)!.Parent, parent) : null;

    public Place? MovedUp(Tree tree, ItemId? self)
    {
        if (this.After is not { } above)
        {
            return null;
        }

        var siblings = Siblings(tree, this.Parent, self);
        var index = siblings.IndexOf(above);
        return this with { After = index > 0 ? siblings[index - 1] : null };
    }

    public Place? MovedDown(Tree tree, ItemId? self)
    {
        var siblings = Siblings(tree, this.Parent, self);
        var index = this.After is { } above ? siblings.IndexOf(above) + 1 : 0;
        return index < siblings.Count ? this with { After = siblings[index] } : null;
    }

    private static IReadOnlyList<ItemId> Children(Tree tree, ItemId? parent) =>
        parent is { } parentId ? tree.ChildrenOf(parentId) : tree.TopLevelOrder;

    private static List<ItemId> Siblings(Tree tree, ItemId? parent, ItemId? self) =>
        Children(tree, parent).Where(sibling => sibling != self).ToList();

    private static ItemId? LastOf(List<ItemId> siblings) => siblings.Count > 0 ? siblings[^1] : null;
}
