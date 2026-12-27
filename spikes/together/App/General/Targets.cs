using Contributions.Domain;

namespace Contributions.App.General;

/// What a menu hands a command: the items it is about, and the pane, because views belong to a pane.
public sealed record Target(PaneId Pane, IReadOnlyList<ItemId> Items);

/// The one item the user is on. Null where whoever says it does not show; at most one shows in a pane.
public interface ISelectedItem
{
    ItemId? In(PaneId pane);
}

/// Several items the user has picked out; null while nobody is picking. At most one says it.
public interface IPickedItems
{
    IReadOnlyCollection<ItemId>? In(PaneId pane);
}

/// The items a pane shows, scrolled out of sight included, without what is collapsed or not in the tree yet. Null where whoever says it does not show; at most one shows in a pane.
public interface IShownItems
{
    IReadOnlyList<ItemId>? In(PaneId pane);
}

/// Works out which items a command is about: for the bar, for the menu of an item and for an item that is dragged.
public interface ITargets
{
    Target Of(PaneId pane);

    Target Of(PaneId pane, ItemId item);
}
