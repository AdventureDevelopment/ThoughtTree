using Fluxor;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed class ExportDisplay
{
    private readonly IState<ChosenExport> chosen;
    private readonly ITreeReading tree;
    private CountedBranch? cache;

    internal ExportDisplay(IState<ChosenExport> chosen, ITreeReading tree)
    {
        this.chosen = chosen;
        this.tree = tree;
    }

    public ExportSheet? Sheet => this.chosen.Value.Choice is { } choice ? SheetOf(choice, this.Count(choice.Item)) : null;

    private static ExportSheet SheetOf(ExportChoice choice, CountedBranch branch) => new(branch.Subject, branch.Items, choice);

    private CountedBranch Count(ItemId item)
    {
        if (this.cache is not { } counted || !counted.IsOf(item, this.tree.Projector.Tree))
        {
            counted = CountedBranch.Of(item, this.tree.Projector.Tree);
            this.cache = counted;
        }

        return counted;
    }

    private sealed record CountedBranch(Tree Tree, ItemId Item, TitleText Subject, ItemCount Items)
    {
        public static CountedBranch Of(ItemId item, Tree tree) => new(tree, item, BranchExport.SubjectOf(item, tree), BranchExport.Count(item, tree));

        public bool IsOf(ItemId item, Tree tree) => ReferenceEquals(this.Tree, tree) && this.Item == item;
    }
}
