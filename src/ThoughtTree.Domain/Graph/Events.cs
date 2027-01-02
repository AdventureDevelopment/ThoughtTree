using ThoughtTree.Domain.Clock;

namespace ThoughtTree.Domain.Graph;

public abstract record DomainEvent(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId)
{
    public EventId? Reverts { get; init; }

    public sealed override string ToString() => $"{this.GetType().Name} {this.EventId}";
}

public abstract record ItemEvent(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId, ItemId ItemId)
    : DomainEvent(EventId, DeviceId, Clock, ActionId);

public sealed record ItemCreated(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, ItemId? ParentId, ItemId? AfterItemId, Title? Title = null, Note? Note = null)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId)
{
    public static ItemCreated Of(Stamp stamp, ItemId item, Place place, Title title) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, place.Parent, place.After, title);

    public static ItemCreated Of(Stamp stamp, ItemId item, Place place, Title title, Note note) =>
        Of(stamp, item, place, title) with { Note = note };
}

public sealed record ItemTitleChanged(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, Title? Title)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId)
{
    public static ItemTitleChanged Of(Stamp stamp, ItemId item, Title title) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, title);
}

public sealed record ItemNoteChanged(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, Note? Note)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId)
{
    public static ItemNoteChanged Of(Stamp stamp, ItemId item, Note note) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, note);
}

public sealed record ItemMoved(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, ItemId? ParentId, ItemId? AfterItemId)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId)
{
    public static ItemMoved Of(Stamp stamp, ItemId item, Place place) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item, place.Parent, place.After);

    public ItemMoved BackTo(Stamp stamp, Place before) =>
        Of(stamp, this.ItemId, before) with { Reverts = this.EventId };
}

public sealed record ItemLifecycleChanged(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, Lifecycle Lifecycle)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId);

public sealed record TreeLifecycleChanged(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId, Lifecycle Lifecycle)
    : DomainEvent(EventId, DeviceId, Clock, ActionId);

public sealed record TreeInboxSet(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId, ItemId ItemId)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId)
{
    public static TreeInboxSet Of(Stamp stamp, ItemId item) =>
        new(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, item);
}
