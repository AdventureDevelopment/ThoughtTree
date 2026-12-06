using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record MadeMove(ItemMoved Move, Place Before);
