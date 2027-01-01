using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Specs.Graph;

internal static class WrittenEvents
{
    public static ItemCreated Create(Stamp stamp, ItemId item, Place place, Title title) => ItemCommands.Create(stamp, item, place, title);

    public static ItemCreated Create(Stamp stamp, ItemId item, Place place, Title title, Note note) =>
        ItemCommands.Create(stamp, item, place, title, note);

    public static ItemNoteChanged ChangeNote(Stamp stamp, ItemId item, Note note) => ItemCommands.ChangeNote(stamp, item, note);

    public static ItemMoved Move(Stamp stamp, ItemId item, Place place) => ItemCommands.Move(stamp, item, place);

    public static ItemMoved MoveBack(Stamp stamp, ItemMoved move, Place before) => ItemCommands.MoveBack(stamp, move, before);
}
