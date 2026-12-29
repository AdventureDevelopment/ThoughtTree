using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Capture;

internal sealed record CapturingLine : LineState
{
    private CapturingLine(EditedLine edited, CaptureSession session, ItemId? selectionBeforeCapture)
        : base(edited)
    {
        this.Session = session;
        this.SelectionBeforeCapture = selectionBeforeCapture;
    }

    public CaptureSession Session { get; private init; }

    public ItemId? SelectionBeforeCapture { get; private init; }

    public override ScreenMode Mode => ScreenMode.Capturing;

    public override CaptureSession? Capture => this.Session;

    public override HistoryEntry ShownEntry => HistoryEntry.CaptureSheet;

    public static CapturingLine Start(CaptureSession session, ItemId? selectionBeforeCapture, ScreenContext context)
    {
        var place = session.FirstPlace(context.Tree.Tree, context.Navigator.Collapsed);
        return new(NewLine.EmptyAt(place, context.Tree), session, selectionBeforeCapture);
    }

    public override ScreenState Close(ScreenContext context)
    {
        var browsing = this.End(context);
        return this.Session.ReturnTo is { } item ? EditingLine.Of(item, context) : browsing;
    }

    public override ScreenState Cancel(ScreenContext context) => this.Close(context);

    public override ScreenState CloseCapture(ScreenContext context) => this.Close(context);

    protected override Browsing BrowsingAfter() => Browsing.With(this.SelectionBeforeCapture);

    protected override LineState WithCreated(ItemId created) => this with { Session = this.Session.WithCaptured(created) };

    protected override Browsing Finish(ScreenContext context)
    {
        if (this.Session.Close(context.Tree.Tree) is { } message)
        {
            context.Show(message);
        }
        else
        {
            context.TellThatTheUserActed();
        }

        return this.BrowsingAfter();
    }

    protected override ScreenState EndEmptyNewLine(ScreenContext context) => this;

    protected override ScreenState Reorder(Place.Move move, ScreenContext context) => this;

    protected override Place? Within(Tree tree, Place place) => place.Parent is { } parent && tree.IsSameOrDescendant(parent, this.Session.Inbox) ? place : null;
}
