using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record PlacedItem(ItemId Item, Place Place, Title Title, Note Note);
