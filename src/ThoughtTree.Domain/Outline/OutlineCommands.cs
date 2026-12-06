namespace ThoughtTree.Domain.Outline;

/// <summary>Decides where the user's actions on the outline place an item and which events they write (ADR-027, ADR-053).</summary>
public static class OutlineCommands
{
    /// <summary>Makes the item the last child of the item above it (D-2).</summary>
    public static Place? Indented(Tree tree, Place place, ItemId movingItem) =>
        place.After is { } above ? new Place(above, LastOf(SiblingsWithout(tree, above, movingItem))) : null;

    /// <summary>Places the item directly after its former parent (D-3, D-76).</summary>
    public static Place? Outdented(Tree tree, Place place, ItemId movingItem) =>
        place.Parent is { } parent ? new Place(tree.ParentOf(parent), parent) : null;

    /// <summary>Swaps the item with the one above it on its level (D-54).</summary>
    public static Place? MovedUp(Tree tree, Place place, ItemId movingItem)
    {
        if (place.After is not { } above)
        {
            return null;
        }

        var siblings = SiblingsWithout(tree, place.Parent, movingItem);
        var aboveThat = siblings.IndexOf(above) - 1;
        return place with { After = aboveThat >= 0 ? siblings[aboveThat] : null };
    }

    /// <summary>Swaps the item with the one below it on its level (D-54).</summary>
    public static Place? MovedDown(Tree tree, Place place, ItemId movingItem)
    {
        var siblings = SiblingsWithout(tree, place.Parent, movingItem);
        var below = place.After is { } above ? siblings.IndexOf(above) + 1 : 0;
        return below < siblings.Count ? place with { After = siblings[below] } : null;
    }

    /// <summary>The place of a line added with Add here: first child of a selected item with children, else after it, else last at the top level (D-95).</summary>
    public static Place AddHere(Tree tree, ItemId? selected) => selected switch
    {
        null => new Place(null, LastOf(tree.TopLevelOrder)),
        { } item when tree.ChildrenOf(item).Count > 0 => new Place(item, null),
        { } item => Below(tree, item),
    };

    /// <summary>The place of the next line after an item, on its level (D-93).</summary>
    public static Place Below(Tree tree, ItemId item) => new(tree.ParentOf(item), item);

    public static ItemCreated Create(Stamp stamp, ItemId item, Place place, Title title) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, place.Parent, place.After, title);

    public static ItemTitleChanged Rename(Stamp stamp, ItemId item, Title title) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, title);

    public static ItemMoved Move(Stamp stamp, ItemId item, Place place) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, place.Parent, place.After);

    /// <summary>Reverts a move by a new move to the place the item had before, naming the move it reverts (ADR-059).</summary>
    public static ItemMoved MoveBack(Stamp stamp, ItemMoved move, Place before) =>
        Move(stamp, move.ItemId, before) with { Reverts = move.EventId };

    private static ItemId? LastOf(IReadOnlyList<ItemId> items) => items.Count > 0 ? items[^1] : null;

    private static List<ItemId> SiblingsWithout(Tree tree, ItemId? parent, ItemId movingItem) =>
        tree.ChildrenOf(parent).Where(sibling => sibling != movingItem).ToList();
}
