using Contributions.Domain;

namespace Contributions.App.General;

public sealed record ViewRow(ItemId Item, int Depth);

/// Whether what the user collapsed stays collapsed. A match inside a collapsed item must show all the same.
public enum Folding
{
    AsTheUserLeftIt,
    AllOpen,
}

/// The rows a view leads to, in their order. Home is the item whose children stand at depth 0: where a new line goes when no row says it.
public sealed record ViewRows(IReadOnlyList<ViewRow> Rows, ItemId? Home, Folding Folding)
{
    public static ViewRows WholeTree(Tree tree) =>
        new([.. tree.Outline().Select(row => new ViewRow(row.Item.Id, row.Depth))], null, Folding.AsTheUserLeftIt);

    /// What any filter needs: the wanted rows and whatever stands above them, read from the last row up.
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
        return this with { Rows = kept, Folding = Folding.AllOpen };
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
