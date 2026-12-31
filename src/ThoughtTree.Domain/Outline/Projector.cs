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

    private ImmutableList<TreeEvent> AppliedInAgreedOrder { get; init; } = [];

    private ImmutableList<Checkpoint> Checkpoints { get; init; }

    public Projector Add(TreeEvent treeEvent)
    {
        if (this.Ids.Contains(treeEvent.EventId))
        {
            return this;
        }

        var position = ~this.AppliedInAgreedOrder.BinarySearch(treeEvent, EventKey.AgreedOrder);
        var withEvent = this with
        {
            Ids = this.Ids.Add(treeEvent.EventId),
            AppliedInAgreedOrder = this.AppliedInAgreedOrder.Insert(position, treeEvent),
        };

        return this.Rebuilt(withEvent, position);
    }

    public Projector AddRange(IEnumerable<TreeEvent> events)
    {
        var newEvents = events.DistinctBy(treeEvent => treeEvent.EventId).Where(treeEvent => !this.Ids.Contains(treeEvent.EventId)).Order(EventKey.AgreedOrder).ToList();
        if (newEvents.Count == 0)
        {
            return this;
        }

        var applied = this.AppliedInAgreedOrder;
        foreach (var treeEvent in newEvents)
        {
            applied = applied.Insert(~applied.BinarySearch(treeEvent, EventKey.AgreedOrder), treeEvent);
        }

        var earliestNew = applied.BinarySearch(newEvents[0], EventKey.AgreedOrder);
        var withEvents = this with
        {
            Ids = this.Ids.Union(newEvents.Select(treeEvent => treeEvent.EventId)),
            AppliedInAgreedOrder = applied,
        };

        return this.Rebuilt(withEvents, earliestNew);
    }

    public ExportPoint Seen() => ExportPoint.After(this.AppliedInAgreedOrder);

    public ItemExported? LatestExportOf(ItemId item) => this.AppliedInAgreedOrder.OfType<ItemExported>().LastOrDefault(exported => exported.ItemId == item);

    public bool HasExportFrom(DeviceId device) => this.AppliedInAgreedOrder.OfType<ItemExported>().Any(exported => exported.DeviceId == device);

    public StoredEvents StoredSince(Projector before)
    {
        var known = before.AppliedInAgreedOrder.Count;
        return this.Continues(before)
            ? new AddedAtTheEnd(this.AppliedInAgreedOrder.GetRange(known, this.AppliedInAgreedOrder.Count - known))
            : new FromTheStart(this.AppliedInAgreedOrder);
    }

    internal static Projector WithCheckpointInterval(int eventsPerCheckpoint) => new(eventsPerCheckpoint);

    private bool Continues(Projector before) =>
        before.AppliedInAgreedOrder is [.., var last] && this.AppliedInAgreedOrder[before.AppliedInAgreedOrder.Count - 1].EventId == last.EventId;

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
