namespace Contributions.App.General;

/// What somebody calls the thing they opened. Others only compare it.
public readonly record struct OpenedName(string Value);

/// Without a pane it belongs to the whole page.
public sealed record OpenThing(OpenedName Name, PaneId? Pane);

/// Whoever has something open that Back can close. It is worked out from a state, so nobody has to say that something was opened or closed.
public interface IOpenThings
{
    IEnumerable<OpenThing> Open { get; }
}

/// Whoever opened this closes it now. The user is then in that pane.
public sealed record BackFor(OpenedName Name, PaneId? Pane) : IActivatesPane;

public enum WantedBy
{
    User,
    Itself,
}

/// Something is wanted over the page. What it shows is registered under PlaceNames.Over(Contents). One that comes by itself waits while somebody writes.
public interface IOpensOverlay : IEvent
{
    OpenedName Name { get; }

    PaneId Pane { get; }

    string Contents { get; }

    WantedBy By { get; }
}

/// The menu of an item is wanted.
public sealed record MenuAsked(PaneId Pane, RowKey Row) : IOpensOverlay
{
    public const string Menu = "menu";

    public OpenedName Name => new(Menu);

    public string Contents => Menu;

    public WantedBy By => WantedBy.User;
}

/// What lies over the page is done.
public sealed record OverlayClosed(OpenedName Name) : IEvent;

/// Whether something lies over the page and has the keyboard. At most one part says it.
public interface ILiesOver
{
    bool Lies { get; }
}

/// Whether somebody is writing. At most one part says it.
public interface ISomebodyWrites
{
    bool Writes { get; }
}
