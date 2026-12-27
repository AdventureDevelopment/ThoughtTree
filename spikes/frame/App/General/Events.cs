using Contributions.Domain;

namespace Contributions.App.General;

public enum PaneId
{
    Left,
    Right,
}

/// How components name a row. They cannot turn it into an item: that is for the application layer.
public readonly record struct RowKey(string Value)
{
    internal ItemId Item => new(this.Value);

    internal static RowKey Of(ItemId item) => new(item.Value);
}

public interface IEvent;

/// The tree's events and the tree they led to; without events, the tree as the app starts.
public sealed record TreeEventsArrived(IReadOnlyList<TreeEvent> Events, Tree Tree) : IEvent;

/// The items a pane shows, scrolled out of sight included, without what is collapsed or not saved yet. Said whenever that changes, to nobody in particular.
public sealed record RowsShown(PaneId Pane, IReadOnlyList<ItemId> Items) : IEvent;

public sealed record RowFocused(PaneId Pane, RowKey Row) : IActivatesPane;

/// The item need not exist yet: a new line chooses its id first, so finishing twice adds it once.
public sealed record TitleOpened(PaneId Pane, RowKey Row, string Text) : IActivatesPane;

public sealed record TitleWritten(PaneId Pane, RowKey Row, string Text) : IEvent;

/// What was written is stored; until then the draft stays.
public sealed record TitleKept(RowKey Row) : IEvent;

public sealed record WritingEnded : IEvent;

/// The browser took the keyboard out of the field. Leaving it saves (D-94).
public sealed record FieldLeft(PaneId Pane) : IEvent;

public enum RowHalf
{
    Upper,
    Lower,
}

/// An item was dragged and dropped there. What that means, and whether it may land there, is up to whoever hears it.
public sealed record ItemDropped(PaneId Pane, RowKey Row, Position At) : IEvent;
