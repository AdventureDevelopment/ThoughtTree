using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Core;

/// Where the line somebody writes in stands among rows. The outline and Capture use it.
public static class Gap
{
    /// Null where the place does not show. The row then stands in at the end, so nothing written disappears.
    public static (int Index, int Depth)? PlaceOf(IReadOnlyList<ViewRow> rows, Position at, ItemId? home)
    {
        if (at.After is null && at.Parent == home)
        {
            return (0, 0);
        }

        var place = Find(rows, 0, row => row.Item == (at.After ?? at.Parent));
        if (place == rows.Count)
        {
            return null;
        }

        var depth = rows[place].Depth;
        return at.After is null ? (place + 1, depth + 1) : (Find(rows, place + 1, row => row.Depth <= depth), depth);
    }

    private static int Find(IReadOnlyList<ViewRow> rows, int from, Func<ViewRow, bool> wanted)
    {
        var index = from;
        while (index < rows.Count && !wanted(rows[index]))
        {
            index++;
        }

        return index;
    }
}
