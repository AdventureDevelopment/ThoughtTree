using System.Collections.Immutable;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Capture;

internal sealed class CaptureSession : ILineScope
{
    private ImmutableHashSet<ItemId> captured = [];

    public CaptureSession(ItemId inbox, ItemId? returnTo)
    {
        this.Inbox = inbox;
        this.ReturnTo = returnTo;
    }

    public ItemId Inbox { get; }

    public ItemId? ReturnTo { get; }

    public Place FirstPlace(Tree tree, CollapsedItems collapsed) => AddHerePlace.Of(tree, null, this.Inbox, collapsed);

    public bool Holds(ItemId item) => this.captured.Contains(item);

    public bool Allows(Tree tree, Place place) => place.Parent is { } parent && tree.IsSameOrDescendant(parent, this.Inbox);

    public bool AllowsReordering() => false;

    public bool ClosesEmptyLine() => false;

    public bool KeepsTextOnCancel() => true;

    public void Keep(ItemId created) => this.captured = this.captured.Add(created);

    public CaptureMessage? Close(Tree tree) =>
        this.captured.IsEmpty ? null : new CaptureMessage(new ItemCount(this.captured.Count), TitleText.From(tree.Get(this.Inbox).Title));
}
