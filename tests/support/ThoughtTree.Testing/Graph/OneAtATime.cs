using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Testing.Graph;

public static class OneAtATime
{
    public static Projector TakingOneAtATime(this Projector projector, IEnumerable<DomainEvent> events) =>
        events.Aggregate(projector, (projectorSoFar, domainEvent) => projectorSoFar.Add(domainEvent));
}
