using System.Text.Json.Serialization;

namespace LineSpike.Domain;

public readonly record struct ItemId(string Value);

/// After nothing: as the first one inside the parent.
public sealed record Position(ItemId? Parent, ItemId? After);

[JsonDerivedType(typeof(Created), "created")]
[JsonDerivedType(typeof(Renamed), "renamed")]
[JsonDerivedType(typeof(Moved), "moved")]
[JsonDerivedType(typeof(Archived), "archived")]
public abstract record TreeEvent(ItemId Item);

public sealed record Created(ItemId Item, string Title, Position At) : TreeEvent(Item);

public sealed record Renamed(ItemId Item, string Title) : TreeEvent(Item);

public sealed record Moved(ItemId Item, Position At) : TreeEvent(Item);

public sealed record Archived(ItemId Item) : TreeEvent(Item);
