using Contributions.App.General;

namespace Contributions.App.Features.Outline;

/// Keeps the list in the browser and the state of a pane at the same position, one for each list that is drawn.
/// Where the user has scrolled to only the browser knows, so it is read when a page is wanted over the rows or something opens that changes them, while the rows of before still stand there.
public sealed class ListPosition(OutlineDisplay display, PaneId pane)
{
    private readonly OutlineDisplay display = display;
    private readonly PaneId pane = pane;
    private (OpenedName Page, double? Position) known;
    private IReadOnlyList<OpenThing> open = display.OpenOnThePages();

    public ScrolledTo? Read(IEvent happened, Func<double> position)
    {
        var (before, now) = (this.open, this.display.OpenOnThePages());
        this.open = now;
        var isCovered = happened is PageWanted wanted && wanted.Pane == this.pane;
        return isCovered || now.Except(before).Any(one => one.Pane == this.pane) ? new ScrolledTo(this.pane, position()) : null;
    }

    /// Where a list that is new goes.
    public double? GoesTo()
    {
        var (before, now) = (this.known, this.display.ScrollIn(this.pane));
        this.known = now;
        return now != before ? now.Position : null;
    }

    /// Where to scroll after this event; not to where the list itself has just said it stands.
    public double? GoesTo(IEvent happened) => this.GoesTo() is { } goal && happened is not ScrolledTo ? goal : null;
}
