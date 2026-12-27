using Fluxor;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Outline;

public sealed class OutlineDisplay(IOpenTree openTree, IState<SelectedItems> selectedItems, IState<OpenLine> openLine) : Display<OutlineShown>
{
    private static readonly PaneName Pane = PaneName.Main;

    private readonly IOpenTree openTree = openTree;

    private readonly IState<SelectedItems> selectedItems = selectedItems;

    private readonly IState<OpenLine> openLine = openLine;

    private (Sources Sources, OutlineShown Shown)? last;

    protected override OutlineShown WorkOut()
    {
        var line = this.openLine.Value.Line;
        var sources = new Sources(this.openTree.Tree, this.selectedItems.Value.In(Pane), line?.Item, line?.Place);
        if (this.last is not { } known || known.Sources != sources)
        {
            this.last = (sources, new OutlineShown(new RowTitle(sources.Tree.Name.Text), RowsUnder(sources, null, RowLevel.Top)));
        }

        return this.last.Value.Shown;
    }

    private static List<RowShown> RowsUnder(Sources sources, ItemId? parent, RowLevel level) =>
        [.. sources.ItemsUnder(parent).Select(item => RowOf(sources, item, level))];

    private static RowShown RowOf(Sources sources, ItemId item, RowLevel level)
    {
        var state = sources.StateOf(item);
        return new RowShown(
            new RowKey(item.Value),
            level,
            new RowTitle(sources.Tree.Find(item)?.Title.Text ?? ""),
            state,
            WhenTapped(state, item),
            RowsUnder(sources, item, level.Below()));
    }

    private static UserEvent WhenTapped(RowState state, ItemId item) => state switch
    {
        RowState.Plain => new ItemSelected(Pane, item),
        RowState.Selected or RowState.Writing => new TitleChosen(Pane, item),
    };

    private sealed record Sources(Tree Tree, ItemId? Selected, ItemId? Written, Place? Gap)
    {
        public RowState StateOf(ItemId item) =>
            item == this.Written ? RowState.Writing
            : item == this.Selected && this.Written is null ? RowState.Selected
            : RowState.Plain;

        public List<ItemId> ItemsUnder(ItemId? parent)
        {
            var items = this.Tree.ChildrenOf(parent).ToList();
            if (this.Written is { } written && this.Tree.Find(written) is null && this.Gap is { } gap && gap.Parent == parent)
            {
                items.Insert(this.IndexOfGap(items, gap), written);
            }

            return items;
        }

        private int IndexOfGap(List<ItemId> items, Place gap)
        {
            if (gap.After is not { } above)
            {
                return 0;
            }

            var index = items.IndexOf(above);
            return index >= 0 ? index + 1 : items.FindLastIndex(item => !this.Tree.IsInbox(item)) + 1;
        }
    }
}
