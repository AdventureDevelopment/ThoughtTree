using System.Collections.Immutable;
using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record CollapsedItems
{
    private readonly ImmutableHashSet<ItemId> items;

    private CollapsedItems(ImmutableHashSet<ItemId> items)
    {
        this.items = items;
    }

    public static CollapsedItems None { get; } = new([]);

    public CollapsedItems Collapse(ItemId item) => new(this.items.Add(item));

    public CollapsedItems CollapseAll(IEnumerable<ItemId> items) => new(this.items.Union(items));

    public CollapsedItems Expand(ItemId item) => new(this.items.Remove(item));

    public CollapsedItems ExpandAll(IEnumerable<ItemId> items) => new(this.items.Except(items));

    public Expansion ExpansionOf(ItemId item) => this.items.Contains(item) ? Expansion.Collapsed : Expansion.Expanded;

    public Mark MarkOf(Tree tree, ItemId item) => Marks.Of(new ItemCount(tree.ChildrenOf(item).Count), this.ExpansionOf(item));

    public IEnumerable<ItemId> ShownUnder(Tree tree, ItemId? parent) =>
        tree.ChildrenOf(parent).SelectMany(child => this.ShownChildrenOf(tree, child).Prepend(child));

    private IEnumerable<ItemId> ShownChildrenOf(Tree tree, ItemId item) => this.ExpansionOf(item) switch
    {
        Expansion.Expanded => this.ShownUnder(tree, item),
        Expansion.Collapsed => [],
    };
}
