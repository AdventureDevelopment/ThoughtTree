using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Outline;

internal sealed record MadeMove(ItemMoved Move, Place Before);
