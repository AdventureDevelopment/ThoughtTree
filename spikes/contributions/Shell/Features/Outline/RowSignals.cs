using Contributions.App.General;

namespace Contributions.Shell.Features.Outline;

/// Lets the outline draw a single row again. The outline listens once for all rows; a listener per row was too slow (earlier spike, table 5).
public sealed class RowSignals
{
    private readonly Dictionary<RowKey, Action> drawn = [];

    public void Add(RowKey row, Action drawAgain) => this.drawn[row] = drawAgain;

    public void Remove(RowKey row, Action drawAgain)
    {
        if (this.drawn.GetValueOrDefault(row) == drawAgain)
        {
            this.drawn.Remove(row);
        }
    }

    public void DrawAgain(IEnumerable<RowKey> rows)
    {
        foreach (var row in rows)
        {
            this.drawn.GetValueOrDefault(row)?.Invoke();
        }
    }
}
