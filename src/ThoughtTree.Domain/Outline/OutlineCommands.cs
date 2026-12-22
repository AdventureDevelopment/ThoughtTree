using ThoughtTree.Domain.Export;

namespace ThoughtTree.Domain.Outline;

public static class OutlineCommands
{
    public static Place.Move Indented { get; } = NotForInbox(IndentedPlace);

    public static Place.Move Outdented { get; } = NotForInbox(OutdentedPlace);

    public static Place.Move MovedUp { get; } = NotForInbox(MovedUpPlace);

    public static Place.Move MovedDown { get; } = NotForInbox(MovedDownPlace);

    public static Place FirstChildOf(ItemId item) => new(item, null);

    public static Place EndOf(Tree tree, ItemId? parent) => new(parent, LastOf(tree.ChildrenOf(parent).Where(child => !tree.IsInbox(child)).ToList()));

    public static Place Below(Tree tree, ItemId item) => tree.IsInbox(item) ? FirstChildOf(item) : new(tree.ParentOf(item), item);

    public static bool CanMove(Tree tree, ItemId item) => !tree.IsInbox(item);

    public static Place? LandingPlace(Tree tree, ItemId movingItem, ItemId row, LandingZone zone)
    {
        if (!CanMove(tree, movingItem) || tree.IsSameOrDescendant(row, movingItem))
        {
            return null;
        }

        var place = zone switch
        {
            LandingZone.Above => new Place(tree.ParentOf(row), ItemAbove(tree, row, movingItem)),
            LandingZone.Inside => new Place(row, LastOf(ChildrenWithout(tree, row, movingItem))),
            LandingZone.Below => tree.IsInbox(row) ? null : new Place(tree.ParentOf(row), row),
        };
        return place == Place.Of(tree, movingItem) ? null : place;
    }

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

    public static ItemExported Export(Stamp stamp, ItemId item, ExportFormat format, ExportPoint seen) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, format, seen);

    private static Place.Move NotForInbox(Place.Move move) =>
        (tree, place, movingItem) => CanMove(tree, movingItem) ? move(tree, place, movingItem) : null;

    private static Place? IndentedPlace(Tree tree, Place place, ItemId movingItem) =>
        place.After is { } above ? new Place(above, LastOf(ChildrenWithout(tree, above, movingItem))) : null;

    private static Place? OutdentedPlace(Tree tree, Place place, ItemId movingItem) =>
        place.Parent is { } parent ? new Place(tree.ParentOf(parent), parent) : null;

    private static Place? MovedUpPlace(Tree tree, Place place, ItemId movingItem)
    {
        if (place.After is not { } above)
        {
            return null;
        }

        var siblings = ChildrenWithout(tree, place.Parent, movingItem);
        var aboveThat = siblings.IndexOf(above) - 1;
        return place with { After = aboveThat >= 0 ? siblings[aboveThat] : null };
    }

    private static Place? MovedDownPlace(Tree tree, Place place, ItemId movingItem)
    {
        var siblings = ChildrenWithout(tree, place.Parent, movingItem);
        var below = place.After is { } above ? siblings.IndexOf(above) + 1 : 0;
        var passesNoInbox = below < siblings.Count && !tree.IsInbox(siblings[below]);
        return passesNoInbox ? place with { After = siblings[below] } : null;
    }

    private static ItemId? ItemAbove(Tree tree, ItemId row, ItemId movingItem)
    {
        var siblings = ChildrenWithout(tree, tree.ParentOf(row), movingItem);
        var index = siblings.IndexOf(row);
        return index > 0 ? siblings[index - 1] : null;
    }

    private static ItemId? LastOf(List<ItemId> items) => items.Count > 0 ? items[^1] : null;

    private static List<ItemId> ChildrenWithout(Tree tree, ItemId? parent, ItemId movingItem) =>
        tree.ChildrenOf(parent).Where(sibling => sibling != movingItem).ToList();
}
