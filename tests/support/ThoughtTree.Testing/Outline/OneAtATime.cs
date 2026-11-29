using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Testing.Outline;

/// <summary>Feeds a projector one event at a time, the way events arrive on a device (ADR-014).</summary>
public static class OneAtATime
{
    public static Projector TakingOneAtATime(this Projector projector, IEnumerable<TreeEvent> events) =>
        events.Aggregate(projector, (projectorSoFar, treeEvent) => projectorSoFar.Add(treeEvent));
}
