namespace ThoughtTree.Domain.Outline;

public static class OutlineCommands
{
    public static Place? Indented(Tree tree, Place place, ItemId movingItem) =>
        place.After is { } above && !tree.IsInbox(movingItem) ? new Place(above, LastOf(SiblingsWithout(tree, above, movingItem))) : null;

    public static Place? Outdented(Tree tree, Place place, ItemId movingItem) =>
        place.Parent is { } parent && !tree.IsInbox(movingItem) ? new Place(tree.ParentOf(parent), parent) : null;

    public static Place? MovedUp(Tree tree, Place place, ItemId movingItem)
    {
        if (place.After is not { } above || tree.IsInbox(movingItem))
        {
            return null;
        }

        var siblings = SiblingsWithout(tree, place.Parent, movingItem);
        var aboveThat = siblings.IndexOf(above) - 1;
        return place with { After = aboveThat >= 0 ? siblings[aboveThat] : null };
    }

    public static Place? MovedDown(Tree tree, Place place, ItemId movingItem)
    {
        var siblings = SiblingsWithout(tree, place.Parent, movingItem);
        var below = place.After is { } above ? siblings.IndexOf(above) + 1 : 0;
        var canPass = below < siblings.Count && !tree.IsInbox(siblings[below]) && !tree.IsInbox(movingItem);
        return canPass ? place with { After = siblings[below] } : null;
    }

    public static Place FirstChildOf(ItemId item) => new(item, null);

    public static Place EndOf(Tree tree, ItemId? parent) => new(parent, LastOf(tree.ChildrenOf(parent).Where(child => !tree.IsInbox(child)).ToList()));

    public static Place Below(Tree tree, ItemId item) => tree.IsInbox(item) ? FirstChildOf(item) : new(tree.ParentOf(item), item);

    public static ItemCreated Create(Stamp stamp, ItemId item, Place place, Title title) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, place.Parent, place.After, title);

    public static ItemCreated Create(Stamp stamp, ItemId item, Place place, Title title, Note note) =>
        Create(stamp, item, place, title) with { Note = note };

    public static ItemNoteChanged ChangeNote(Stamp stamp, ItemId item, Note note) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, note);

    public static ItemTitleChanged Rename(Stamp stamp, ItemId item, Title title) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, title);

    public static TreeInboxSet MarkInbox(Stamp stamp, ItemId item) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item);

    public static ItemMoved Move(Stamp stamp, ItemId item, Place place) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, place.Parent, place.After);

    public static ItemMoved MoveBack(Stamp stamp, ItemMoved move, Place before) =>
        Move(stamp, move.ItemId, before) with { Reverts = move.EventId };

    private static ItemId? LastOf(List<ItemId> items) => items.Count > 0 ? items[^1] : null;

    private static List<ItemId> SiblingsWithout(Tree tree, ItemId? parent, ItemId movingItem) =>
        tree.ChildrenOf(parent).Where(sibling => sibling != movingItem).ToList();
}
