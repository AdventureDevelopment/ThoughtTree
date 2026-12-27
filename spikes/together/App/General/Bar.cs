namespace Contributions.App.General;

/// Whoever fills the place in the bar of a pane at the moment; the usual contents then wait. What it draws is registered under PlaceNames.BarInstead.
public interface IFillsBar
{
    bool In(PaneId pane);
}
