using Contributions.Domain;

namespace Contributions.App.General;

public sealed record ViewRow(ItemId Item, int Depth);

public enum FoldsLast
{
    Kept,
    WhileTheViewShows,
}

/// Whose collapsed items these are. Views with the same name share them; those of a search or a filter go when it ends.
public sealed record Folds(string View, FoldsLast Last)
{
    public static readonly Folds OfTheWholeTree = new("", FoldsLast.Kept);

    public Folds Narrowed(string by) => new($"{this.View} > {by}", FoldsLast.WhileTheViewShows);
}

/// The rows a view leads to, in their order. Home is the item whose children stand at depth 0: where a new line goes when no row says it.
public sealed record ViewRows(IReadOnlyList<ViewRow> Rows, ItemId? Home, Folds Folds)
{
    /// What all of them together leave of the whole tree; each works on what the one before it left.
    public static ViewRows Of(Tree tree, IEnumerable<View> views) => views.Aggregate(WholeTree(tree), (rows, view) => view.Of(rows, tree));

    public static ViewRows WholeTree(Tree tree) =>
        new([.. tree.Outline().Select(row => new ViewRow(row.Item.Id, row.Depth))], null, Folds.OfTheWholeTree);

    /// What any filter needs: the wanted rows and whatever stands above them, read from the last row up. It starts with everything open.
    public ViewRows Filtered(string by, Func<ItemId, bool> wanted) => this.OnlyWithAncestors(wanted) with { Folds = this.Folds.Narrowed(by) };

    public ViewRows OnlyWithAncestors(Func<ItemId, bool> wanted)
    {
        var kept = new List<ViewRow>();
        var childDepth = 0;
        foreach (var row in this.Rows.Reverse())
        {
            if (row.Depth < childDepth || wanted(row.Item))
            {
                kept.Add(row);
                childDepth = row.Depth;
            }
        }

        kept.Reverse();
        return this with { Rows = kept };
    }
}

/// The second contribution: which rows there are, in which order. Plain data, equal when it means the same, so its rows can be cached.
public abstract record View
{
    public abstract ViewRows Of(ViewRows rows, Tree tree);
}

/// Whoever has something to say about the rows of a pane; each works on what the one before it left.
public interface IViewSource
{
    View? For(PaneId pane);
}
