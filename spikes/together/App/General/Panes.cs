namespace Contributions.App.General;

/// An event after which the user is in that pane; without one, where they were.
public interface IActivatesPane : IEvent
{
    PaneId? Pane { get; }
}

/// What the panes tell each pane.
public enum PaneStanding
{
    Waiting,
    Active,
}

/// The browser put the keyboard on something in that pane, or outside the panes, that does not report it itself: a button, a search field.
public sealed record KeyboardWentElsewhere(PaneId? Pane) : IEvent;

/// The browser put the page into the background (D-94).
public sealed record PageHidden : IEvent;

/// What had the keyboard is gone from the page, and nobody took it.
public sealed record KeyboardLost(PaneId Pane) : IEvent;

/// Whoever shows something in a pane at the moment instead of its usual contents. What it draws is registered under PlaceNames.PaneInstead.
public interface IFillsPane
{
    bool In(PaneId pane);
}
