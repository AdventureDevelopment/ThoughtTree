using ThoughtTree.Domain.Clock;

namespace ThoughtTree.Domain.Outline;

public abstract record DomainEvent(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId)
{
    public EventId? Reverts { get; init; }

    public sealed override string ToString() => $"{this.GetType().Name} {this.EventId}";
}

public abstract record ItemEvent(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId, ItemId ItemId)
    : DomainEvent(EventId, DeviceId, Clock, ActionId);

public sealed record ItemCreated(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, ItemId? ParentId, ItemId? AfterItemId, Title? Title = null, Note? Note = null)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId);

public sealed record ItemTitleChanged(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, Title? Title)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId);

public sealed record ItemNoteChanged(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, Note? Note)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId);

public sealed record ItemMoved(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, ItemId? ParentId, ItemId? AfterItemId)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId);

public sealed record ItemLifecycleChanged(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId,
    ItemId ItemId, Lifecycle Lifecycle)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId);

public sealed record TreeLifecycleChanged(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId, Lifecycle Lifecycle)
    : DomainEvent(EventId, DeviceId, Clock, ActionId);

public sealed record TreeInboxSet(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId, ItemId ItemId)
    : ItemEvent(EventId, DeviceId, Clock, ActionId, ItemId);
