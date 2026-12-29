using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class Navigator
{
    private readonly TreeInMemory tree;
    private readonly FeatureLog log;

    public Navigator(TreeInMemory tree, FeatureLog log)
    {
        this.tree = tree;
        this.log = log;
    }

    public CollapsedItems Collapsed { get; private set; } = CollapsedItems.None;

    public ItemId? Below(ItemId? selected, ItemId? root) => this.InOrder(root, order => At(order, selected is { } item ? order.IndexOf(item) + 1 : 0));

    public ItemId? Above(ItemId? selected, ItemId? root) => this.InOrder(root, order => At(order, selected is { } item ? order.IndexOf(item) - 1 : order.Count - 1));

    public ItemId? First(ItemId? root) => this.InOrder(root, order => At(order, 0));

    public ItemId? Last(ItemId? root) => this.InOrder(root, order => At(order, order.Count - 1));

    public Mark MarkOf(ItemId item) => this.Collapsed.MarkOf(this.tree.Tree, item);

    public Place AddHerePlace(ItemId? root, ItemId? selected) => Outline.AddHerePlace.Of(this.tree.Tree, root, selected, this.Collapsed);

    public ItemId? CollapseOrParentOf(ItemId item) => this.MarkOf(item) switch
    {
        Mark.Expanded => this.CollapseTo(item),
        Mark.Dot or Mark.Collapsed => this.tree.Tree.ParentOf(item),
    };

    public ItemId? ExpandOrFirstChildOf(ItemId item) => this.MarkOf(item) switch
    {
        Mark.Collapsed => this.ExpandTo(item),
        Mark.Dot or Mark.Expanded => this.tree.Tree.ChildrenOf(item) is [var first, ..] ? first : null,
    };

    public ItemId? Toggle(ItemId item, ItemId? selected)
    {
        switch (this.MarkOf(item))
        {
            case Mark.Expanded:
                this.CollapseTo(item);
                break;
            case Mark.Collapsed:
                this.ExpandTo(item);
                break;
            case Mark.Dot:
                break;
        }

        return selected is { } selection && this.Hides(item, selection) ? item : selected;
    }

    public void Reveal(Place place)
    {
        if (place.Parent is { } parent)
        {
            this.Expand(parent);
        }
    }

    public void Collapse(IEnumerable<ItemId> items) => this.Collapsed = this.Collapsed.CollapseAll(items);

    public ItemId? CollapseAll(ItemId? selected, ItemId? root)
    {
        var withChildren = this.ItemsInView(root).Where(item => this.tree.Tree.ChildrenOf(item).Count > 0);
        this.Collapsed = this.Collapsed.CollapseAll(withChildren);
        return selected is { } selection ? this.TopLevelItemOf(selection, root) : null;
    }

    public void ExpandAll(ItemId? root) => this.Collapsed = root is null ? CollapsedItems.None : this.Collapsed.ExpandAll(this.ItemsInView(root));

    private static ItemId? At(List<ItemId> order, int index) => index >= 0 && index < order.Count ? order[index] : null;

    private void Expand(ItemId item) => this.Collapsed = this.Collapsed.Expand(item);

    private ItemId CollapseTo(ItemId item)
    {
        this.log.Tell(ItemLines.Collapsed(this.InsideOf(item)));
        this.Collapsed = this.Collapsed.Collapse(item);
        return item;
    }

    private ItemId ExpandTo(ItemId item)
    {
        this.log.Tell(ItemLines.Expanded(this.InsideOf(item)));
        this.Expand(item);
        return item;
    }

    private ItemCount InsideOf(ItemId item) => new(this.tree.Tree.ChildrenOf(item).Count);

    private IEnumerable<ItemId> ItemsInView(ItemId? root) =>
        this.tree.Tree.VisibleOutline().Select(entry => entry.Item.Id).Where(item => this.IsInView(item, root));

    private bool IsInView(ItemId item, ItemId? root) => root is not { } focused || this.tree.Tree.IsInside(item, focused);

    private bool Hides(ItemId item, ItemId inside) => this.Collapsed.ExpansionOf(item) is Expansion.Collapsed && this.tree.Tree.IsInside(inside, item);

    private ItemId TopLevelItemOf(ItemId item, ItemId? root) =>
        this.tree.Tree.ParentOf(item) is { } parent && parent != root ? this.TopLevelItemOf(parent, root) : item;

    private ItemId? InOrder(ItemId? root, Func<List<ItemId>, ItemId?> choose) => choose(this.Collapsed.ShownUnder(this.tree.Tree, root).ToList());
}
