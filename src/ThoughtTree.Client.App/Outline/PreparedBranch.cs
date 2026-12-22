using ThoughtTree.Client.App.Focus;
using ThoughtTree.Contracts.Export;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class PreparedBranch
{
    private readonly PlacesByDepth places;
    private readonly Func<ItemId> newId;
    private readonly Func<EventClock?, Stamp> nextStamp;

    public PreparedBranch(Projector tree, Place place, Func<ItemId> newId, Func<EventClock?, Stamp> nextStamp)
    {
        this.MadeFrom = tree;
        this.WithBranch = tree;
        this.places = new PlacesByDepth(place);
        this.newId = newId;
        this.nextStamp = nextStamp;
    }

    public Projector MadeFrom { get; }

    public Projector WithBranch { get; private set; }

    public void Add(IReadOnlyList<ReadableItem> items)
    {
        var clock = this.WithBranch.HighestClock;
        var created = new List<TreeEvent>(items.Count);
        foreach (var item in items)
        {
            var stamp = this.nextStamp(clock);
            var id = this.newId();
            created.Add(OutlineCommands.Create(stamp, id, this.places.Next(id, item.Depth), new Title(item.Title), new Note(item.Note)));
            clock = stamp.Clock;
        }

        this.WithBranch = this.WithBranch.AddRange(created);
    }

    public override string ToString() => $"Prepared branch with {this.WithBranch.Tree.AllItems.Count} items in the tree";
}
