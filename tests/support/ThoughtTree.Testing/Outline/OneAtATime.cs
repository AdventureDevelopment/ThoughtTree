using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Testing.Outline;

public static class OneAtATime
{
    public static Projector TakingOneAtATime(this Projector projector, IEnumerable<TreeEvent> events) =>
        events.Aggregate(projector, (projectorSoFar, treeEvent) => projectorSoFar.Add(treeEvent));
}
