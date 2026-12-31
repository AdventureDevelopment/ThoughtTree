using System.Collections.Immutable;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;

namespace ThoughtTree.Domain.Outline;

public sealed record Projector
{
    private const int DefaultCheckpointInterval = 1000;

    private Projector(int checkpointInterval)
    {
        this.CheckpointInterval = checkpointInterval;
        this.Checkpoints = [new Checkpoint(0, Tree.Empty)];
    }

    public static Projector Empty { get; } = new(DefaultCheckpointInterval);

    public Tree Tree { get; private init; } = Tree.Empty;

    public EventClock? HighestClock => this.AppliedInAgreedOrder.IsEmpty ? null : this.AppliedInAgreedOrder[^1].Clock;

    internal int CheckpointCount => this.Checkpoints.Count;

    private int CheckpointInterval { get; init; }

    private ImmutableHashSet<EventId> Ids { get; init; } = [];

    private ImmutableList<DomainEvent> AppliedInAgreedOrder { get; init; } = [];

    private ImmutableList<Checkpoint> Checkpoints { get; init; }

    public Projector Add(DomainEvent domainEvent)
    {
        if (this.Ids.Contains(domainEvent.EventId))
        {
            return this;
        }

        var position = ~this.AppliedInAgreedOrder.BinarySearch(domainEvent, EventKey.AgreedOrder);
        var withEvent = this with
        {
            Ids = this.Ids.Add(domainEvent.EventId),
            AppliedInAgreedOrder = this.AppliedInAgreedOrder.Insert(position, domainEvent),
        };

        return this.Rebuilt(withEvent, position);
    }

    public Projector AddRange(IEnumerable<DomainEvent> events)
    {
        var newEvents = events.DistinctBy(domainEvent => domainEvent.EventId).Where(domainEvent => !this.Ids.Contains(domainEvent.EventId)).Order(EventKey.AgreedOrder).ToList();
        if (newEvents.Count == 0)
        {
            return this;
        }

        var applied = this.AppliedInAgreedOrder;
        foreach (var domainEvent in newEvents)
        {
            applied = applied.Insert(~applied.BinarySearch(domainEvent, EventKey.AgreedOrder), domainEvent);
        }

        var earliestNew = applied.BinarySearch(newEvents[0], EventKey.AgreedOrder);
        var withEvents = this with
        {
            Ids = this.Ids.Union(newEvents.Select(domainEvent => domainEvent.EventId)),
            AppliedInAgreedOrder = applied,
        };

        return this.Rebuilt(withEvents, earliestNew);
    }

    public ExportPoint Seen() => ExportPoint.After(this.AppliedInAgreedOrder);

    public EventLogChange ChangeSince(Projector before)
    {
        var knownCount = before.AppliedInAgreedOrder.Count;
        return this.Continues(before)
            ? new AddedAtTheEnd(this.AppliedInAgreedOrder.GetRange(knownCount, this.AppliedInAgreedOrder.Count - knownCount))
            : new FromTheStart(this.AppliedInAgreedOrder);
    }

    internal static Projector WithCheckpointInterval(int eventsPerCheckpoint) => new(eventsPerCheckpoint);

    private bool Continues(Projector before)
    {
        var knownEvents = before.AppliedInAgreedOrder;
        if (knownEvents.IsEmpty)
        {
            return false;
        }

        return knownEvents.Count <= this.AppliedInAgreedOrder.Count
            && this.AppliedInAgreedOrder[knownEvents.Count - 1].EventId == knownEvents[^1].EventId;
    }

    private Projector Rebuilt(Projector withNewEvents, int earliestNew) =>
        earliestNew == this.AppliedInAgreedOrder.Count
            ? withNewEvents.ApplyFrom(earliestNew, this.Tree)
            : withNewEvents.RewindTo(this.Checkpoints.FindLast(kept => kept.Position <= earliestNew)!);

    private Projector RewindTo(Checkpoint checkpoint) =>
        (this with { Checkpoints = this.Checkpoints.RemoveAll(later => later.Position > checkpoint.Position) })
            .ApplyFrom(checkpoint.Position, checkpoint.Tree);

    private Projector ApplyFrom(int position, Tree tree)
    {
        var checkpoints = this.Checkpoints;
        var builder = tree.ToBuilder();
        for (var next = position; next < this.AppliedInAgreedOrder.Count; next++)
        {
            Projection.Apply(builder, this.AppliedInAgreedOrder[next]);
            var applied = next + 1;
            if (applied % this.CheckpointInterval == 0)
            {
                checkpoints = checkpoints.Add(new Checkpoint(applied, builder.ToImmutable()));
            }
        }

        return this with { Tree = builder.ToImmutable(), Checkpoints = checkpoints };
    }

    private sealed record Checkpoint(int Position, Tree Tree);
}
