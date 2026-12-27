using Contributions.App.General;

namespace Contributions.Shell.Core.Writing;

/// The browser takes the keyboard from a field whose row is moved in the page, and that looks like leaving it.
/// So a written row that passes others gets a new row and a new field, which takes the keyboard by itself.
public sealed class FieldRowKeys
{
    private readonly Dictionary<RowKey, int> passed = [];
    private IReadOnlyList<RowKey> before = [];

    public void Shown(IReadOnlyList<RowKey> rows, RowKey? written)
    {
        if (written is { } row && this.before.Contains(row) && !Above(this.before, row, rows).SetEquals(Above(rows, row, this.before)))
        {
            this.passed[row] = this.passed.GetValueOrDefault(row) + 1;
        }

        this.before = rows;
    }

    /// It keeps the new key afterwards, or the field would be made anew once more.
    public object Of(RowKey row) => this.passed.TryGetValue(row, out var times) ? (row, times) : row;

    private static HashSet<RowKey> Above(IReadOnlyList<RowKey> rows, RowKey written, IReadOnlyList<RowKey> alsoIn)
    {
        var others = alsoIn.ToHashSet();
        return [.. rows.TakeWhile(row => row != written).Where(others.Contains)];
    }
}
