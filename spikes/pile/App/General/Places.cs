namespace Contributions.App.General;

/// "This fills the place called ___": whoever fills a place of a pane at the moment; its usual contents then wait. What it draws is registered under that name.
public interface IFillsPlace
{
    string Place { get; }

    bool In(PaneId pane);
}

public static class Filled
{
    public static bool IsFilled(this IEnumerable<IFillsPlace> fillers, string place, PaneId pane) => fillers.Any(filler => filler.Place == place && filler.In(pane));
}
