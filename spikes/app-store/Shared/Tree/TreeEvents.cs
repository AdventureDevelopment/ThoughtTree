using System.Text.Json.Serialization;

namespace AppStore.Shared.Tree;

[JsonDerivedType(typeof(Created), "created")]
[JsonDerivedType(typeof(Renamed), "renamed")]
[JsonDerivedType(typeof(Archived), "archived")]
[JsonDerivedType(typeof(Unarchived), "unarchived")]
public abstract record TreeEvent(ActionId Action, ItemId Item);

public sealed record Created(ActionId Action, ItemId Item, string Title, ItemId? Parent) : TreeEvent(Action, Item);

public sealed record Renamed(ActionId Action, ItemId Item, string Title) : TreeEvent(Action, Item);

public sealed record Archived(ActionId Action, ItemId Item) : TreeEvent(Action, Item);

public sealed record Unarchived(ActionId Action, ItemId Item) : TreeEvent(Action, Item);
