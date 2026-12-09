using System.Collections;
using System.Collections.Immutable;

namespace ThoughtTree.Domain.Outline;

public sealed record Tree
{
    internal Tree(
        ImmutableDictionary<ItemId, Item> items,
        ItemId? firstTopLevel,
        ImmutableDictionary<ItemId, ItemId> firstChild,
        ImmutableDictionary<ItemId, ItemId> nextSibling,
        ImmutableDictionary<ItemId, ItemId> previousSibling,
        ImmutableList<Anomaly> reports,
        ItemId? inbox)
    {
        this.Items = items;
        this.FirstTopLevel = firstTopLevel;
        this.FirstChild = firstChild;
        this.NextSibling = nextSibling;
        this.PreviousSibling = previousSibling;
        this.Reports = reports;
        this.Inbox = inbox;
    }

    public static Tree Empty { get; } = new(
        ImmutableDictionary<ItemId, Item>.Empty,
        null,
        ImmutableDictionary<ItemId, ItemId>.Empty,
        ImmutableDictionary<ItemId, ItemId>.Empty,
        ImmutableDictionary<ItemId, ItemId>.Empty,
        [],
        null);

    public IReadOnlyList<Anomaly> Anomalies => this.Reports;

    public IReadOnlyCollection<Item> AllItems => new ItemCollection(this.Items);

    public IReadOnlyList<ItemId> TopLevelOrder => this.ChildrenOf(null);

    public Title Name => this.TopLevelOrder.Where(this.IsNotInbox).Select(this.Get).FirstOrDefault(IsLive)?.Title ?? Title.Empty;

    public ItemId? Inbox { get; }

    internal ImmutableDictionary<ItemId, Item> Items { get; }

    internal ItemId? FirstTopLevel { get; }

    internal ImmutableDictionary<ItemId, ItemId> FirstChild { get; }

    internal ImmutableDictionary<ItemId, ItemId> NextSibling { get; }

    internal ImmutableDictionary<ItemId, ItemId> PreviousSibling { get; }

    internal ImmutableList<Anomaly> Reports { get; }

    public IReadOnlyList<ItemId> ChildrenOf(ItemId? parent) => this.ChildrenInboxLast(parent);

    public bool IsInbox(ItemId item) => item == this.Inbox;

    public bool IsInside(ItemId item, ItemId ancestor) => item != ancestor && this.IsSameOrDescendant(item, ancestor);

    public bool IsSameOrDescendant(ItemId candidate, ItemId ancestor)
    {
        for (ItemId? current = candidate; current is { } id; current = this.ParentOf(id))
        {
            if (id == ancestor)
            {
                return true;
            }
        }

        return false;
    }

    public Item? Find(ItemId id) => this.Items.GetValueOrDefault(id);

    public Item Get(ItemId id) => this.Items.TryGetValue(id, out var item) ? item : throw new KeyNotFoundException($"The tree has no item {id}.");

    public ItemId? ParentOf(ItemId id) => this.Get(id).Parent;

    public IReadOnlyList<(Depth Depth, Item Item)> VisibleOutline()
    {
        var result = new List<(Depth, Item)>();
        Walk(this.TopLevelOrder, Depth.TopLevel);
        return result;

        void Walk(IReadOnlyList<ItemId> ids, Depth depth)
        {
            foreach (var id in ids)
            {
                var item = this.Items[id];
                if (IsLive(item))
                {
                    result.Add((depth, item));
                    Walk(this.ChildrenOf(id), depth.Below());
                }
            }
        }
    }

    public string ToOutline() =>
        string.Join('\n', this.VisibleOutline().Select(entry => new string(' ', entry.Depth.Levels * 2) + "- " + entry.Item.Title));

    public override string ToString() => $"Tree with {this.Items.Count} items";

    internal TreeBuilder ToBuilder() => new(this);

    internal ItemId? AboveInboxLast(ItemId item)
    {
        if (this.ParentOf(item) is null && this.InboxAtTopLevel() is not null)
        {
            return Above(this.ChildrenInboxLast(null), item);
        }

        return this.PreviousSibling.TryGetValue(item, out var above) ? above : null;
    }

    private static ItemId? Above(List<ItemId> siblings, ItemId item)
    {
        var index = siblings.IndexOf(item);
        return index > 0 ? siblings[index - 1] : null;
    }

    private static bool IsLive(Item item) => item.Lifecycle switch
    {
        Lifecycle.Live => true,
        Lifecycle.Archived => false,
    };

    private List<ItemId> ChildrenInboxLast(ItemId? parent)
    {
        var children = this.SiblingsFrom(this.FirstOf(parent));
        if (parent is null && this.InboxAtTopLevel() is { } inbox)
        {
            children.Remove(inbox);
            children.Add(inbox);
        }

        return children;
    }

    private bool IsNotInbox(ItemId item) => !this.IsInbox(item);

    private ItemId? InboxAtTopLevel() => this.Inbox is { } inbox && this.Find(inbox) is { Parent: null } ? inbox : null;

    private ItemId? NextOf(ItemId id) => this.NextSibling.TryGetValue(id, out var next) ? next : null;

    private ItemId? FirstOf(ItemId? parent) =>
        parent is { } parentId ? (this.FirstChild.TryGetValue(parentId, out var first) ? first : null) : this.FirstTopLevel;

    private List<ItemId> SiblingsFrom(ItemId? first)
    {
        var siblings = new List<ItemId>();
        for (var current = first; current is { } id; current = this.NextOf(id))
        {
            siblings.Add(id);
        }

        return siblings;
    }

    private sealed class ItemCollection(ImmutableDictionary<ItemId, Item> items) : IReadOnlyCollection<Item>
    {
        private readonly ImmutableDictionary<ItemId, Item> items = items;

        public int Count => this.items.Count;

        public IEnumerator<Item> GetEnumerator() => this.items.Values.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
    }
}
