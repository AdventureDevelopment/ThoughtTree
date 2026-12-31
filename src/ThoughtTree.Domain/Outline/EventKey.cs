using ThoughtTree.Domain.Clock;

namespace ThoughtTree.Domain.Outline;

public readonly record struct EventKey(EventClock Clock, EventId EventId)
{
    public static EventKey Of(DomainEvent domainEvent) => new(domainEvent.Clock, domainEvent.EventId);

    public static IComparer<EventKey> Comparer { get; } = Comparer<EventKey>.Create(static (first, second) =>
    {
        var byClock = first.Clock.Value.CompareTo(second.Clock.Value);
        return byClock != 0 ? byClock : string.CompareOrdinal(first.EventId.Value, second.EventId.Value);
    });

    internal static IComparer<DomainEvent> AgreedOrder { get; } = Comparer<DomainEvent>.Create(static (first, second) => Comparer.Compare(Of(first), Of(second)));
}
