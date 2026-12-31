using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Outline;

internal sealed record StoredLine(EditedLine Line, ItemId? Created);
