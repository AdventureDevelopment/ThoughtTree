using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal abstract record ScreenState
{
    private protected ScreenState()
    {
    }

    public abstract KeptState Kept { get; }

    public abstract ScreenMode Mode { get; }

    public abstract KeyboardTarget KeyboardTarget { get; }

    public abstract ItemId? Selected { get; }

    public abstract Writing Writing { get; }

    public virtual EditedLine? Line => null;

    public virtual CaptureSession? Capture => null;

    public virtual MoreMenu More => MoreMenu.Closed;

    public virtual MoreEntry? HighlightedMoreEntry => null;

    public virtual ItemMenu ItemMenu => ItemMenu.Closed;

    public virtual ExportSheet? ExportSheet => null;

    public virtual AppLogSheet? AppLogSheet => null;

    public virtual ArrivedFile? ArrivedFile => null;

    public virtual HistoryEntry ShownEntry => HistoryEntry.Page;

    public virtual ScrollOffset? ScrollToRestore => null;

    public virtual PendingPaste Paste => PendingPaste.None;

    public NodeKey? KeyboardNode => this.Line?.Key ?? (this.Selected is { } item ? NodeKey.Of(item) : null);

    public bool Edits(NodeKey node) => this.Line?.ItemAt(node) is not null;

    public ItemId ItemOf(NodeKey node) => this.Line?.ItemAt(node) ?? node.ToItem();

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

    public virtual ScreenState HighlightNextEntry() => this;

    public virtual ScreenState HighlightPreviousEntry() => this;

    public virtual ScreenState CloseMore() => this;

    public virtual ScreenState CloseItemMenu() => this;

    public virtual ScreenState Show(ExportSheet sheet) => this;

    public virtual ScreenState Show(ImportSheet sheet) => this;

    public virtual ScreenState Show(AppLogSheet sheet) => this;

    public virtual bool TakesASheet() => false;

    public virtual ScreenState Open(ArrivedFile file) => this;

    public virtual ScreenState CloseSheet(ScreenContext context) => this;

    public virtual PreparedExport? ConfirmExport(ScreenContext context) => null;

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

    public virtual ScreenState Lift(ItemId item, ScreenContext context) => this;

    public virtual ScreenState Hover(DragPosition position, ScreenContext context) => this;

    public virtual ScreenState Rest(ItemId row, ScreenContext context) => this;

    public virtual ScreenState Drop(ScreenContext context) => this;

    public virtual NodeState StateOf(ItemId item) => this.Selected == item ? NodeState.Selected : NodeState.Plain;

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

    public virtual ScreenState LeavePage(ScreenContext context) => this;

    public virtual ScreenState ReturnToPage(KeyboardReturn keyboard, ScreenContext context) => this;

    public virtual ScreenState WriteNote(NoteText draft, ScreenContext context)
    {
        context.Focus.WriteNote(draft);
        return this;
    }

    public virtual ScreenState TurnHeadingsIntoItems(ScreenContext context) => this;

    public virtual ScreenState KeepAsOneNote(ScreenContext context) => this;
}
