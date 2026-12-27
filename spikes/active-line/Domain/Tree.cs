using System.Collections.Immutable;

namespace LineSpike.Domain;

public sealed record Item(ItemId Id, string Title, ItemId? Parent, bool Archived);

/// The pretend tree: a projection of its events, nothing more.
public sealed record Tree
{
    private static readonly ItemId Top = new("");

    public static readonly Tree Empty = new();

    private ImmutableDictionary<ItemId, Item> Items { get; init; } = ImmutableDictionary<ItemId, Item>.Empty;

    private ImmutableDictionary<ItemId, ImmutableList<ItemId>> Children { get; init; } = ImmutableDictionary<ItemId, ImmutableList<ItemId>>.Empty;

    public Item? Find(ItemId id) => this.Items.GetValueOrDefault(id);

    public bool Shows(ItemId? id) => id is not { } item || (this.Find(item) is { Archived: false } found && this.Shows(found.Parent));

    /// Whether somebody who looks only at what is inside home sees what is inside this parent.
    public bool ShowsInside(ItemId? home, ItemId? parent) =>
        parent == home || (parent is { } item && this.Find(item) is { Archived: false } found && this.ShowsInside(home, found.Parent));

    public IEnumerable<Item> Inside(ItemId? parent) =>
        this.Inside(parent ?? Top).Select(id => this.Items[id]).Where(item => !item.Archived);

    public Position EndOf(ItemId? parent) => new(parent, this.Inside(parent).LastOrDefault()?.Id);

    public Position PositionOf(ItemId id)
    {
        var parent = this.Items[id].Parent;
        var siblings = this.Inside(parent ?? Top);
        var index = siblings.IndexOf(id);
        return new Position(parent, index > 0 ? siblings[index - 1] : null);
    }

    /// Inside the item before this position, after what is in there.
    public Position? Nested(Position at)
    {
        var siblings = this.Inside(at.Parent ?? Top);
        for (var index = at.After is { } after ? siblings.IndexOf(after) : -1; index >= 0; index--)
        {
            if (!this.Items[siblings[index]].Archived)
            {
                return this.EndOf(siblings[index]);
            }
        }

        return null;
    }

    /// Right after the item this position is inside of.
    public Position? MovedOut(Position at, ItemId? top) =>
        at.Parent is not { } parent || parent == top || this.Find(parent) is not { } item ? null : new Position(item.Parent, parent);

    /// This tree as if the item stood there, for showing only: no event says it.
    public Tree Drafted(ItemId id, Position at) =>
        (this.Find(id) is { } item ? this.Lift(id).Changed(item with { Archived = false }) : this.Changed(new Item(id, "", null, false))).Put(id, at);

    public Tree With(IEnumerable<TreeEvent> events) => events.Aggregate(this, (tree, next) => tree.With(next));

    private Tree With(TreeEvent happened) => happened switch
    {
        Created created when this.Find(created.Item) is not null => this,
        Created created => (this with { Items = this.Items.SetItem(created.Item, new Item(created.Item, created.Title, null, false)) }).Put(created.Item, created.At),
        _ when this.Find(happened.Item) is not { } => this,
        Renamed renamed => this.Changed(this.Items[renamed.Item] with { Title = renamed.Title }),
        Archived archived => this.Changed(this.Items[archived.Item] with { Archived = true }),
        Moved moved => this.Lift(moved.Item).Put(moved.Item, moved.At),
        _ => this,
    };

    private ImmutableList<ItemId> Inside(ItemId parent) => this.Children.GetValueOrDefault(parent) ?? [];

    private Tree Changed(Item item) => this with { Items = this.Items.SetItem(item.Id, item) };

    private Tree Lift(ItemId id)
    {
        var parent = this.Items[id].Parent ?? Top;
        return this with { Children = this.Children.SetItem(parent, this.Inside(parent).Remove(id)) };
    }

    private Tree Put(ItemId id, Position at)
    {
        var siblings = this.Inside(at.Parent ?? Top);
        var after = at.After is { } before ? siblings.IndexOf(before) : -1;
        var index = at.After is not null && after < 0 ? siblings.Count : after + 1;
        return this.Changed(this.Items[id] with { Parent = at.Parent }) with { Children = this.Children.SetItem(at.Parent ?? Top, siblings.Insert(index, id)) };
    }
}
