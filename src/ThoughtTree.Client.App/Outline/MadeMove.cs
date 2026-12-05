using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

/// <summary>A move written while a line was edited, with the place the item had before it, so Escape can revert it (ADR-059, D-94).</summary>
internal sealed record MadeMove(ItemMoved Move, Place Before);
