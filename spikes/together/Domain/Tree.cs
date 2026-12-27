using System.Collections.Immutable;

namespace Contributions.Domain;

public sealed record Item(ItemId Id, string Title, ItemId? Parent, bool Archived)
{
    public ImmutableSortedSet<string> Tags { get; init; } = [];

    public string Note { get; init; } = "";
}

/// The pretend tree: a projection of its events, nothing more.
public sealed record Tree
{
    private static readonly ItemId Top = new("");

    public static readonly Tree Empty = new();

    private ImmutableDictionary<ItemId, Item> Items { get; init; } = ImmutableDictionary<ItemId, Item>.Empty;

    private ImmutableDictionary<ItemId, ImmutableList<ItemId>> Children { get; init; } = ImmutableDictionary<ItemId, ImmutableList<ItemId>>.Empty;

    public Item? Find(ItemId id) => this.Items.GetValueOrDefault(id);

    /// After the last one that is not archived.
    public Position EndOf(ItemId? parent) => new(parent, this.ShownFrom(this.Inside(parent), this.Inside(parent).Count - 1));

    public Position PositionOf(ItemId item) => new(this.Find(item)!.Parent, this.Before(item));

    /// Inside the item before this position, after what is in there.
    public Position? Nested(Position at) => at.After is { } after && this.ShownFrom(this.Inside(at.Parent), this.Inside(at.Parent).IndexOf(after)) is { } before ? this.EndOf(before) : null;

    /// Right after the item this position is inside of.
    public Position? MovedOut(Position at, ItemId? top) =>
        at.Parent is not { } parent || parent == top || this.Find(parent) is not { } item ? null : new Position(item.Parent, parent);

    /// The same place as long as what it is named after still stands there; otherwise the nearest one that shows, so that nothing written there is out of sight.
    public Position Settled(Position at)
    {
        if (at.Parent is { } parent && !this.Shows(parent))
        {
            return this.EndOf(null);
        }

        var siblings = this.Inside(at.Parent);
        return at.After is not { } after ? at
            : siblings.IndexOf(after) is >= 0 and var index ? new Position(at.Parent, this.ShownFrom(siblings, index))
            : this.EndOf(at.Parent);
    }

    /// An item is shown when neither it nor anything above it is archived.
    public bool Shows(ItemId id)
    {
        ItemId? next = id;
        while (next is { } current)
        {
            if (this.Find(current) is not { Archived: false } item)
            {
                return false;
            }

            next = item.Parent;
        }

        return true;
    }

    public IEnumerable<ItemId> Above(ItemId item)
    {
        for (var above = this.Find(item)?.Parent; above is { } next; above = this.Find(next)?.Parent)
        {
            yield return next;
        }
    }

    /// The one before it inside the same parent, or nothing for the first one.
    public ItemId? Before(ItemId item) =>
        this.Children[this.Find(item)?.Parent ?? Top] is var siblings && siblings.IndexOf(item) is > 0 and var index ? siblings[index - 1] : null;

    /// Those that no other one of them stands above: what a command needs that takes the branch along.
    public IEnumerable<ItemId> Topmost(IReadOnlySet<ItemId> items) => items.Where(item => this.Shows(item) && !this.Above(item).Any(items.Contains));

    public IEnumerable<(Item Item, int Depth)> Outline() => this.Below(Top, 0);

    public IEnumerable<(Item Item, int Depth)> OutlineOf(ItemId parent) => this.Below(parent, 0);

    public Tree With(IEnumerable<TreeEvent> events) => events.Aggregate(this, (tree, next) => tree.With(next));

    private ImmutableList<ItemId> Inside(ItemId? parent) => this.Children.GetValueOrDefault(parent ?? Top) ?? [];

    private ItemId? ShownFrom(ImmutableList<ItemId> siblings, int index)
    {
        for (; index >= 0; index--)
        {
            if (!this.Items[siblings[index]].Archived)
            {
                return siblings[index];
            }
        }

        return null;
    }

    private Tree With(TreeEvent treeEvent)
    {
        if (treeEvent is Created created)
        {
            return this.Place(new Item(created.Item, created.Title, created.At.Parent, false), created.At);
        }

        if (this.Find(treeEvent.Item) is not { } item)
        {
            return this;
        }

        if (treeEvent is Moved moved)
        {
            var left = item.Parent ?? Top;
            return (this with { Children = this.Children.SetItem(left, this.Children[left].Remove(item.Id)) }).Place(item with { Parent = moved.To.Parent }, moved.To);
        }

        var changed = treeEvent switch
        {
            Renamed renamed => item with { Title = renamed.Title },
            Archived => item with { Archived = true },
            Tagged tagged => item with { Tags = item.Tags.Add(tagged.Tag) },
            Noted noted => item with { Note = noted.Text },
            Untagged untagged => item with { Tags = item.Tags.Remove(untagged.Tag) },
            _ => item,
        };
        return this with { Items = this.Items.SetItem(item.Id, changed) };
    }

    private Tree Place(Item item, Position at)
    {
        var parent = at.Parent ?? Top;
        var siblings = this.Children.GetValueOrDefault(parent) ?? [];
        var index = at.After switch
        {
            null => 0,
            { } last when !siblings.IsEmpty && siblings[^1] == last => siblings.Count,
            { } other => siblings.IndexOf(other) + 1,
        };
        return this with { Items = this.Items.SetItem(item.Id, item), Children = this.Children.SetItem(parent, siblings.Insert(index, item.Id)) };
    }

    private IEnumerable<(Item Item, int Depth)> Below(ItemId parent, int depth)
    {
        foreach (var id in this.Children.GetValueOrDefault(parent) ?? [])
        {
            var item = this.Items[id];
            if (item.Archived)
            {
                continue;
            }

            yield return (item, depth);
            if (this.Children.ContainsKey(id))
            {
                foreach (var below in this.Below(id, depth + 1))
                {
                    yield return below;
                }
            }
        }
    }
}
