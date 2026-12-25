using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class PreparedBranch
{
    private readonly PlacesByDepth places;
    private readonly Func<ItemId> newId;
    private readonly Func<EventClock?, Stamp> nextStamp;
    private readonly HashSet<ItemId> withItemsInside = [];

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

    public ItemCount Created { get; private set; } = ItemCount.None;

    public TreeEvent? LastCreated { get; private set; }

    public IEnumerable<ItemId> WithItemsInside => this.withItemsInside;

    public void Add(IReadOnlyList<ReadableItem> items)
    {
        var clock = this.WithBranch.HighestClock;
        var created = new List<TreeEvent>(items.Count);
        foreach (var item in items)
        {
            var stamp = this.nextStamp(clock);
            var id = this.newId();
            var place = this.places.Next(id, item.Depth);
            created.Add(OutlineCommands.Create(stamp, id, place, new Title(item.Title), new Note(item.Note)));
            if (item.Depth > 0 && place.Parent is { } parent)
            {
                this.withItemsInside.Add(parent);
            }

            clock = stamp.Clock;
        }

        this.WithBranch = this.WithBranch.AddRange(created);
        this.Created = new ItemCount(this.Created.Value + created.Count);
        this.LastCreated = created.LastOrDefault() ?? this.LastCreated;
    }

    public override string ToString() => $"Prepared branch with {this.WithBranch.Tree.AllItems.Count} items in the tree";
}
