using System.Collections.Immutable;

namespace Contributions.Domain;

public sealed record Item(ItemId Id, string Title, ItemId? Parent, bool Archived)
{
    public ImmutableSortedSet<string> Tags { get; init; } = [];
}

/// The pretend tree: a projection of its events, nothing more.
public sealed record Tree
{
    private static readonly ItemId Top = new("");

    public static readonly Tree Empty = new();

    private ImmutableDictionary<ItemId, Item> Items { get; init; } = ImmutableDictionary<ItemId, Item>.Empty;

    private ImmutableDictionary<ItemId, ImmutableList<ItemId>> Children { get; init; } = ImmutableDictionary<ItemId, ImmutableList<ItemId>>.Empty;

    public Item? Find(ItemId id) => this.Items.GetValueOrDefault(id);

    public ItemId? LastInside(ItemId? parent) => this.Children.GetValueOrDefault(parent ?? Top) is { Count: > 0 } children ? children[^1] : null;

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

    public Tree With(IEnumerable<TreeEvent> events) => events.Aggregate(this, (tree, next) => tree.With(next));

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
