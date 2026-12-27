using System.Collections.Immutable;
using Contributions.Domain;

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

/// What had the keyboard is gone from the page, and nobody took it.
public sealed record KeyboardLost(PaneId Pane) : IEvent;

/// A page in the pile of a pane: a way of showing, and the item it is about; without one, the whole tree. What draws it is registered under PlaceNames.Page(Shows).
public sealed record Page(OpenedName Name, string Shows, ItemId? About)
{
    public const string Rows = "rows";

    public static Page AtTheBottom(PaneId pane) => new(new OpenedName($"bottom {pane}"), Rows, null);
}

/// This page is wanted on top of what the pane shows. The panes give it its name.
public sealed record PageWanted(PaneId Pane, string Shows, ItemId About) : IActivatesPane
{
    PaneId? IActivatesPane.Pane => this.Pane;
}

/// Pages came or went, on top or below. The last one shows.
public sealed record PileChanged(PaneId Pane, ImmutableList<Page> Before, ImmutableList<Page> Now) : IEvent;

/// What each pane shows. At most one part says it.
public interface IPages
{
    Page Top(PaneId pane);

    bool Has(OpenedName name);
}

public static class Pages
{
    public static Page TopOf(this IPages? pages, PaneId pane) => pages?.Top(pane) ?? Page.AtTheBottom(pane);
}
