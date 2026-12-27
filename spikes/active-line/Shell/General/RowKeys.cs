using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.Shell.General;

/// The browser takes the keyboard from a field whose row is moved in the page, and that looks like leaving it.
/// So a gap that passes other rows gets a new row and a new field, which takes the keyboard by itself.
public sealed class RowKeys
{
    private IReadOnlyList<Row> before = [];
    private int passed;

    public void Shown(IReadOnlyList<Row>? rows)
    {
        var now = rows ?? [];
        this.passed += Passes(this.before, now) ? 1 : 0;
        this.before = now;
    }

    public object Of(Row row) => row.Kind is RowKind.Gap ? (row.Item, this.passed) : (row.Item, -1);

    private static bool Passes(IReadOnlyList<Row> before, IReadOnlyList<Row> now)
    {
        if (now.FirstOrDefault(row => row.Kind is RowKind.Gap) is not { } gap || !before.Any(row => row.Item == gap.Item))
        {
            return false;
        }

        return !Above(before, gap.Item, now).SetEquals(Above(now, gap.Item, before));
    }

    private static HashSet<ItemId> Above(IReadOnlyList<Row> rows, ItemId gap, IReadOnlyList<Row> alsoIn)
    {
        var others = alsoIn.Select(row => row.Item).ToHashSet();
        return [.. rows.TakeWhile(row => row.Item != gap).Select(row => row.Item).Where(others.Contains)];
    }
}
