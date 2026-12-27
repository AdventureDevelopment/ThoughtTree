namespace Contributions.App.General;

/// "Sorting is on" (D-88). Whoever it concerns reads it when it matters and keeps no copy; without anybody who says it, it is never on.
public interface ISorting
{
    bool In(PaneId pane);
}

public static class Sorting
{
    public static bool IsOnIn(this IEnumerable<ISorting> sorting, PaneId pane) => sorting.Any(one => one.In(pane));

    /// For whoever knows no panes: the line, and Capture, which is there once.
    public static bool IsOn(this IEnumerable<ISorting> sorting) => Enum.GetValues<PaneId>().Any(sorting.IsOnIn);
}

/// While sorting is on, an item with nothing inside was tapped on its title. What that means is up to whoever hears it.
public sealed record ItemTapped(PaneId Pane, RowKey Item) : IEvent;
