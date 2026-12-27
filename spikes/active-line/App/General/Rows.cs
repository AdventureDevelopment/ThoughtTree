using LineSpike.Domain;

namespace LineSpike.App.General;

public enum RowKind
{
    Saved,
    NotSavedYet,
    Gap,
}

public sealed record Row(ItemId Item, int Depth, string Title, RowKind Kind);

/// A place among the rows that is left free: in the row of this item, or, if the tree does not show the item, in a row of its own.
public sealed record Gap(ItemId Item, Position At);

public static class Rows
{
    public static IReadOnlyList<Row> Of(TreeStore store, ItemId? home, Gap? gap) => Of(store, home, gap, _ => true);

    public static IReadOnlyList<Row> Of(TreeStore store, ItemId? home, Gap? gap, Func<ItemId, bool> wanted)
    {
        var unsaved = store.Unsaved.Select(one => one.Item).ToHashSet();
        var rows = Below(store.Tree, home, 0)
            .Where(row => wanted(row.Item.Id))
            .Select(row => new Row(row.Item.Id, row.Depth, row.Item.Title, row.Item.Id == gap?.Item ? RowKind.Gap : unsaved.Contains(row.Item.Id) ? RowKind.NotSavedYet : RowKind.Saved))
            .ToList();
        if (gap is not null && !rows.Exists(row => row.Kind is RowKind.Gap))
        {
            var (index, depth) = PlaceOf(rows, gap.At, home);
            rows.Insert(index, new Row(gap.Item, depth, "", RowKind.Gap));
        }

        return rows;
    }

    /// Where the place is not shown: at the end, so nothing written disappears.
    private static (int Index, int Depth) PlaceOf(List<Row> rows, Position at, ItemId? home)
    {
        if (at.After is null && at.Parent == home)
        {
            return (0, 0);
        }

        var anchor = rows.FindIndex(row => row.Item == (at.After ?? at.Parent));
        if (anchor < 0)
        {
            return (rows.Count, 0);
        }

        var depth = rows[anchor].Depth;
        if (at.After is null)
        {
            return (anchor + 1, depth + 1);
        }

        var next = rows.FindIndex(anchor + 1, row => row.Depth <= depth);
        return (next < 0 ? rows.Count : next, depth);
    }

    private static IEnumerable<(Item Item, int Depth)> Below(Tree tree, ItemId? parent, int depth) =>
        tree.Inside(parent).SelectMany(item => Below(tree, item.Id, depth + 1).Prepend((item, depth)));
}
