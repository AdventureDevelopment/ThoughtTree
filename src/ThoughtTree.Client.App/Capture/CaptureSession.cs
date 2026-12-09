using System.Collections.Immutable;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Capture;

internal sealed record CaptureSession(ItemId Inbox, ItemId? ReturnTo)
{
    public ImmutableHashSet<ItemId> Captured { get; private init; } = [];

    public CaptureSession WithCaptured(ItemId item) => this with { Captured = this.Captured.Add(item) };

    public bool Holds(ItemId item) => this.Captured.Contains(item);

    public bool KeepsInInbox(Tree tree, Place place) => place.Parent is { } parent && tree.IsSameOrDescendant(parent, this.Inbox);

    public CaptureMessage? MessageIn(Tree tree) =>
        this.Captured.IsEmpty ? null : new CaptureMessage(new ItemCount(this.Captured.Count), TitleText.From(tree.Get(this.Inbox).Title));
}
