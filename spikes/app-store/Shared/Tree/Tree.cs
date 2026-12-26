using System.Collections.Immutable;

namespace AppStore.Shared.Tree;

public readonly record struct ItemId(string Value);

public readonly record struct ActionId(string Value);

public sealed record Item(ItemId Id, string Title, ItemId? Parent, bool Archived);

public interface IIds
{
    ItemId NextItem();

    ActionId NextAction();
}

/// The pretend tree: a projection of its events, nothing more.
public sealed record Tree
{
    private static readonly ItemId Top = new("");

    public static readonly Tree Empty = new();

    private ImmutableDictionary<ItemId, Item> Items { get; init; } = ImmutableDictionary<ItemId, Item>.Empty;

    private ImmutableDictionary<ItemId, ImmutableList<ItemId>> Children { get; init; } =
        ImmutableDictionary<ItemId, ImmutableList<ItemId>>.Empty;

    public int Version { get; private init; }

    public IEnumerable<string> AllTitles => this.Items.Values.Select(item => item.Title);

    public Item? Find(ItemId id) => this.Items.GetValueOrDefault(id);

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

    public IEnumerable<(Item Item, int Depth)> Outline() => this.Below(Top, 0);

    public Tree With(IEnumerable<TreeEvent> events) => events.Aggregate(this, (tree, next) => tree.With(next));

    private Tree With(TreeEvent treeEvent)
    {
        var tree = this with { Version = this.Version + 1 };
        if (treeEvent is Created created)
        {
            var parent = created.Parent ?? Top;
            var siblings = this.Children.GetValueOrDefault(parent) ?? [];
            return tree with
            {
                Items = this.Items.SetItem(created.Item, new Item(created.Item, created.Title, created.Parent, false)),
                Children = this.Children.SetItem(parent, siblings.Add(created.Item)),
            };
        }

        if (this.Find(treeEvent.Item) is not { } item)
        {
            return tree;
        }

        var changed = treeEvent switch
        {
            Renamed renamed => item with { Title = renamed.Title },
            Archived => item with { Archived = true },
            Unarchived => item with { Archived = false },
            _ => item,
        };
        return tree with { Items = this.Items.SetItem(item.Id, changed) };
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
