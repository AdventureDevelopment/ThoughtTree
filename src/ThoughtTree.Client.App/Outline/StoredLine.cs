using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record StoredLine(EditedLine Line, ItemId? Created);
