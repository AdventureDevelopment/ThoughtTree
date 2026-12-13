using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal abstract record ScreenState
{
    private protected ScreenState()
    {
    }

    public abstract ScreenMode Mode { get; }

    public abstract KeyboardTarget KeyboardTarget { get; }

    public abstract ItemId? Selected { get; }

    public abstract Writing Writing { get; }

    public virtual EditedLine? Line => null;

    public virtual CaptureSession? Capture => null;

    public virtual MoreMenuState More => MoreMenuState.Closed;

    public virtual ScrollOffset? ScrollToRestore => null;

    public virtual PendingPaste Paste => PendingPaste.None;

    public ItemMenu ItemMenu => this.KeyboardTarget switch
    {
        KeyboardTarget.ItemMenu => ItemMenu.Open,
        KeyboardTarget.Line or KeyboardTarget.Title => ItemMenu.Closed,
    };

    public NodeKey? KeyboardNode => this.Line?.Key ?? (this.Selected is { } item ? NodeKey.Of(item) : null);

    public bool Edits(NodeKey node) => this.Line is { } line && line.Key == node;

    public ItemId ItemOf(NodeKey node) => this.Line is { } line && line.Key == node ? line.Item : node.ToItem();

    public abstract Browsing End(ScreenContext context);

    public ScreenState StartCapture(ItemId inbox, ScreenContext context)
    {
        var session = new CaptureSession(inbox, this.Line?.SavedItem);
        return this.End(context).OpenCaptureSheet(session, context);
    }

    public virtual ScreenState Done(ScreenContext context) => this.End(context);

    public virtual ScreenState Open(ScreenContext context) => this;

    public virtual ScreenState Select(ItemId item) => this;

    public virtual ScreenState PressEnter() => this;

    public virtual ScreenState ReleaseEnter(ScreenContext context) => this;

    public virtual ScreenState ScrollRestored() => this;

    public virtual ScreenState HighlightNextMoreEntry() => this;

    public virtual ScreenState HighlightPreviousMoreEntry() => this;

    public virtual ScreenState CloseMore() => this;

    public virtual ScreenState CloseItemMenu() => this;

    public virtual ScreenState Type(TitleText draft, ScreenContext context) => this;

    public virtual ScreenState Backspace(ScreenContext context) => this;

    public virtual ScreenState Enter(ScreenContext context) => this;

    public virtual ScreenState TabFromTitleField() => this;

    public virtual ScreenState ShiftTabFromTitleField() => this;

    public virtual ScreenState Leave(NodeKey node, ScreenContext context) => this;

    public virtual ScreenState Cancel(ScreenContext context) => this;

    public virtual ScreenState Indent(ScreenContext context) => this;

    public virtual ScreenState Outdent(ScreenContext context) => this;

    public virtual ScreenState MoveUp(ScreenContext context) => this;

    public virtual ScreenState MoveDown(ScreenContext context) => this;

    public virtual ScreenState CloseCapture(ScreenContext context) => this;

    public virtual ScreenState StartWriting(Writing field, ScreenContext context)
    {
        _ = this.End(context);
        return WritingInFocus.Start(field);
    }

    public virtual ScreenState LeaveWriting(Writing field, ScreenContext context) => this;

    public virtual ScreenState ConfirmTitle(ScreenContext context) => this;

    public virtual ScreenState CancelTitle(ScreenContext context)
    {
        context.Focus.CancelTitle();
        return this;
    }

    public virtual ScreenState PasteIntoNote() => this;

    public virtual ScreenState WriteNote(NoteText draft, ScreenContext context)
    {
        context.Focus.WriteNote(draft, PendingPaste.None);
        return this;
    }

    public virtual ScreenState TurnHeadingsIntoItems(ScreenContext context) => this;

    public virtual ScreenState KeepAsOneNote(ScreenContext context) => this;
}
