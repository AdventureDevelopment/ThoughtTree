using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Capture;

internal sealed record CaptureSession(ItemId Inbox, ItemId? ReturnTo)
{
    public ImmutableHashSet<ItemId> Captured { get; private init; } = [];

    public CaptureSession With(ItemId item) => this with { Captured = this.Captured.Add(item) };

    public bool Holds(ItemId item) => this.Captured.Contains(item);
}
