namespace Contributions.App.General;

/// What somebody calls the thing they opened. Others only compare it.
public readonly record struct OpenedName(string Value);

/// The general form of "something Back can close was opened". A feature's own event takes this form, so there is no second one to forget. Said again under the same name, it is still the same thing.
public interface IOpened : IEvent
{
    OpenedName Name { get; }

    PaneId Pane { get; }
}

/// The general form of "it was closed", however that came about.
public interface IClosed : IEvent
{
    OpenedName Name { get; }
}

/// Whoever opened this closes it now. The user is then in that pane.
public sealed record BackFor(OpenedName Name, PaneId Pane) : IActivatesPane;

/// Something is wanted over the page. What it shows is registered under PlaceNames.Over(Contents).
public interface IOpensOverlay : IOpened
{
    string Contents { get; }
}

/// The menu of an item is wanted.
public sealed record MenuAsked(PaneId Pane, RowKey Row) : IOpensOverlay
{
    public const string Menu = "menu";

    public OpenedName Name => new(Menu);

    public string Contents => Menu;
}

/// What lies over the page is done.
public sealed record OverlayClosed(OpenedName Name) : IClosed;

/// Whoever has the keyboard instead of the panes, for as long as it says so.
public interface IHoldsKeyboard
{
    bool HoldsIt { get; }
}
