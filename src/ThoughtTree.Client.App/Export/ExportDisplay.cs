using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Export;

public sealed class ExportDisplay
{
    private readonly SheetSteps steps;
    private (Tree Tree, ItemId Item, ItemCount Items)? counted;

    public ExportDisplay(OutlineScreen screen) => this.steps = screen.SheetSteps;

    public ExportSheet? SheetOf(ChosenExport chosen) => chosen.Match<ExportSheet?>(() => null, this.SheetOf);

    private ExportSheet SheetOf(ChosenExport.Open choice)
    {
        var tree = this.steps.Tree.Tree;
        return BranchExport.SheetOf(choice, this.ItemsIn(choice.Item, tree), tree);
    }

    private ItemCount ItemsIn(ItemId item, Tree tree)
    {
        if (this.counted is { } last && ReferenceEquals(last.Tree, tree) && last.Item == item)
        {
            return last.Items;
        }

        var items = BranchExport.Count(item, tree);
        this.counted = (tree, item, items);
        return items;
    }
}
