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

/// Whether the user of this device did it.
public enum Origin
{
    Here,
    Elsewhere,
}

/// The tree's events and the tree they led to; without events, the tree as the app starts.
public sealed record TreeEventsArrived(IReadOnlyList<TreeEvent> Events, Tree Tree, Origin From) : IEvent;

public sealed record RowFocused(PaneId Pane, RowKey Row) : IActivatesPane
{
    PaneId? IActivatesPane.Pane => this.Pane;
}

public enum RowHalf
{
    Upper,
    Lower,
}

/// An item was dragged and dropped there. What that means, and whether it may land there, is up to whoever hears it.
public sealed record ItemDropped(PaneId Pane, RowKey Row, Position At) : IEvent;
