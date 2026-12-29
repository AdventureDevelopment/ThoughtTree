using System.Collections.Immutable;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Capture;

internal sealed record CaptureSession(ItemId Inbox, ItemId? ReturnTo)
{
    private ImmutableHashSet<ItemId> Captured { get; init; } = [];

    public Place FirstPlace(Tree tree, CollapsedItems collapsed) => AddHerePlace.Of(tree, null, this.Inbox, collapsed);

    public bool Holds(ItemId item) => this.Captured.Contains(item);

    public CaptureSession WithCaptured(ItemId item) => this with { Captured = this.Captured.Add(item) };

    public CaptureMessage? Close(Tree tree) =>
        this.Captured.IsEmpty ? null : new CaptureMessage(new ItemCount(this.Captured.Count), PlainTitles.Of(tree.Get(this.Inbox).Title));
}
