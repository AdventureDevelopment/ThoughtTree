using ThoughtTree.Domain.Export;

namespace ThoughtTree.Domain.Graph;

public static class ItemCommands
{
    public static Place FirstChildOf(ItemId item) => new(item, null);

    public static Place EndOf(Tree tree, ItemId? parent) =>
        new(parent, tree.ChildrenOf(parent).Where(child => !tree.IsInbox(child)).Select(child => (ItemId?)child).LastOrDefault());

    public static Place Below(Tree tree, ItemId item) => tree.IsInbox(item) ? FirstChildOf(item) : new(tree.ParentOf(item), item);

    public static bool CanMove(Tree tree, ItemId item) => !tree.IsInbox(item);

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
}
