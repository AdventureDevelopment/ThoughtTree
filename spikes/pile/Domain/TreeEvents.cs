namespace Contributions.Domain;

public readonly record struct ItemId(string Value);

public readonly record struct ActionId(string Value);

/// After nothing: as the first one inside the parent.
public sealed record Position(ItemId? Parent, ItemId? After);

public abstract record TreeEvent(ActionId Action, ItemId Item);

public sealed record Created(ActionId Action, ItemId Item, string Title, Position At) : TreeEvent(Action, Item);

public sealed record Renamed(ActionId Action, ItemId Item, string Title) : TreeEvent(Action, Item);

public sealed record Moved(ActionId Action, ItemId Item, Position To) : TreeEvent(Action, Item);

public sealed record Archived(ActionId Action, ItemId Item) : TreeEvent(Action, Item);

public sealed record Tagged(ActionId Action, ItemId Item, string Tag) : TreeEvent(Action, Item);

public sealed record Untagged(ActionId Action, ItemId Item, string Tag) : TreeEvent(Action, Item);

public sealed record Noted(ActionId Action, ItemId Item, string Text) : TreeEvent(Action, Item);
