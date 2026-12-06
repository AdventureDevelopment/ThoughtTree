using System.Collections;
using System.Collections.Immutable;

namespace ThoughtTree.Domain.Outline;

/// <summary>The tree as a projection of the event log, immutable (ADR-002); <see cref="TreeBuilder"/> makes the changes.</summary>
public sealed record Tree
{
    internal Tree(
        ImmutableDictionary<ItemId, Item> items,
        ItemId? firstTopLevel,
        ImmutableDictionary<ItemId, ItemId> firstChild,
        ImmutableDictionary<ItemId, ItemId> nextSibling,
        ImmutableDictionary<ItemId, ItemId> previousSibling,
        ImmutableList<Anomaly> reports)
    {
        this.Items = items;
        this.FirstTopLevel = firstTopLevel;
        this.FirstChild = firstChild;
        this.NextSibling = nextSibling;
        this.PreviousSibling = previousSibling;
        this.Reports = reports;
    }

    public static Tree Empty { get; } = new(
        ImmutableDictionary<ItemId, Item>.Empty,
        null,
        ImmutableDictionary<ItemId, ItemId>.Empty,
        ImmutableDictionary<ItemId, ItemId>.Empty,
        ImmutableDictionary<ItemId, ItemId>.Empty,
        []);

    internal ImmutableDictionary<ItemId, Item> Items { get; }

    internal ItemId? FirstTopLevel { get; }

    internal ImmutableDictionary<ItemId, ItemId> FirstChild { get; }

    internal ImmutableDictionary<ItemId, ItemId> NextSibling { get; }

    internal ImmutableDictionary<ItemId, ItemId> PreviousSibling { get; }

    /// <summary>Grouped by item id, those without an item last; agreed order inside a group (model rules 18, 19).</summary>
    public IReadOnlyList<Anomaly> Anomalies => this.Reports;

    internal ImmutableList<Anomaly> Reports { get; }

    /// <summary>Archived items included (INV-5).</summary>
    public IReadOnlyCollection<Item> AllItems => new ItemCollection(this.Items);

    /// <summary>Archived items included.</summary>
    public IReadOnlyList<ItemId> TopLevelOrder => this.ChildrenOf(null);

    /// <summary>Archived items included.</summary>
    /// <summary>Archived items included; the top level for no parent.</summary>
    public IReadOnlyList<ItemId> ChildrenOf(ItemId? parent) => this.SiblingsFrom(this.FirstOf(parent));

    public Item? Find(ItemId id) => this.Items.GetValueOrDefault(id);

    /// <summary>The item with this id, for an id the caller knows to be in the tree.</summary>
    public Item Get(ItemId id) => this.Items.TryGetValue(id, out var item) ? item : throw new KeyNotFoundException($"The tree has no item {id}.");

    public ItemId? ParentOf(ItemId id) => this.Get(id).Parent;

    /// <summary>Items not archived and without an archived ancestor, in outline order.</summary>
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

    /// <summary>The visible titles as an indented outline.</summary>
    public string ToOutline() =>
        string.Join('\n', this.VisibleOutline().Select(entry => new string(' ', entry.Depth.Levels * 2) + "- " + entry.Item.Title));

    public override string ToString() => $"Tree with {this.Items.Count} items";

    internal TreeBuilder ToBuilder() => new(this);

    private static bool IsLive(Item item) => item.Lifecycle switch
    {
        Lifecycle.Live => true,
        Lifecycle.Archived => false,
    };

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
