using Fluxor;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public sealed class OutlineScreen : IDragTarget
{
    private readonly TreeInMemory tree;
    private readonly Navigator navigator;
    private readonly FocusTrail focus;
    private readonly ScreenContext context;
    private readonly ShownNodes shownOutline = new();
    private readonly ShownNodes shownBranch = new();

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TreeStart start, FeatureLog log, IEventLogFollower follower, IState<PastExports> exports)
    {
        this.Log = log;
        this.tree = new TreeInMemory(time, ids, follower);
        this.tree.CreateInbox(start.Inbox.ToTitle());
        this.tree.CreateAll(start.Tutorial);
        this.tree.Written += written => log.TellCounted(TreeLines.Of(written.Kind), written.Times.ForTheLog());
        this.focus = new FocusTrail(this.tree);
        this.navigator = new Navigator(this.tree, log);
        this.context = new ScreenContext(this.tree, this.navigator, this.focus, log, exports);
        this.ImportSteps = new ImportSteps(this.context, time, this.DrawAgain);
        this.ExportSteps = new ExportSteps(this.context);
    }

    public event Action? ChangedByItself;

    public MoreMenu More => this.state.More;

    public ItemMenu ItemMenu => this.state.ItemMenu;

    public ExportSheet? ExportSheet => this.state.ExportSheet;

    public ImportSheet? ImportSheet => this.state.ArrivedFile?.Sheet;

    public AppLogSheet? AppLogSheet => this.state.AppLogSheet;

    public ImportRun? Import => this.context.Import;

    public HistoryEntry ShownEntry => this.state.ShownEntry;

    public FocusView? Focus => this.focus.Page(item => this.shownBranch.Show(this.NodesNow().Under(item, ShownNotes.Full)), this.state.Writing, this.state.Paste);

    public ScrollOffset? ScrollToRestore => this.state.ScrollToRestore;

    public MoreEntry? HighlightedMoreEntry => this.state.HighlightedMoreEntry;

    public EventClock? LatestEventClock => this.tree.LatestClock;

    public TreeName TreeName => TreeName.From(this.tree.Tree.Name);

    public CaptureView? Capture => this.state.Capture is { } session ? new CaptureView(this.context.PlainTitleOf(session.Inbox), this.TreeName, this.NodesNow().CapturedUnder(session.Inbox)) : null;

    public ScreenMessage? Message => this.context.Message;

    public ScreenMode Mode => this.state.Mode;

    public IReadOnlyList<OutlineNode> Nodes => this.shownOutline.Show(this.NodesNow().Under(null, ShownNotes.FirstLine));

    public NodeKey? KeyboardNode => this.state.KeyboardNode;

    public KeyboardTarget KeyboardTarget => this.state.KeyboardTarget;

    public NodeKey? TabStop => this.KeyboardNode ?? (this.tree.Tree.ChildrenOf(this.Root) is [var first, ..] ? NodeKey.Of(first) : null);

    internal FeatureLog Log { get; }

    internal ImportSteps ImportSteps { get; }

    internal ExportSteps ExportSteps { get; }

    private ItemId? Root => this.context.Root;

    private ScreenState state => this.context.State;

    public void Tap(NodeKey node) => this.Act(ItemLines.Tap, () => this.state.Edits(node) ? this.state : this.state.End(this.context).Tap(node.ToItem(), this.context));

    public void Open() => this.Act(ItemLines.Edit, () => this.state.Open(this.context));

    public void PressEnter() => this.Act(ItemLines.PressEnter, () => this.state.PressEnter());

    public void ReleaseEnter() => this.context.Enter(this.state.ReleaseEnter(this.context));

    public void SelectBelow() => this.Act(OutlineLines.SelectBelow, () => this.Selecting(this.navigator.Below(this.state.Selected, this.Root)));

    public void SelectAbove() => this.Act(OutlineLines.SelectAbove, () => this.Selecting(this.navigator.Above(this.state.Selected, this.Root)));

    public void SelectFirst() => this.Act(OutlineLines.SelectFirst, () => this.Selecting(this.navigator.First(this.Root)));

    public void SelectLast() => this.Act(OutlineLines.SelectLast, () => this.Selecting(this.navigator.Last(this.Root)));

    public void CollapseOrSelectParent() => this.Act(OutlineLines.CollapseOrSelectParent, () => this.state.Selected is { } item ? this.Selecting(this.navigator.CollapseOrParentOf(item)) : this.state);

    public void ExpandOrSelectFirstChild() => this.Act(OutlineLines.ExpandOrSelectFirstChild, () => this.state.Selected is { } item ? this.Selecting(this.navigator.ExpandOrFirstChildOf(item)) : this.state);

    public void Toggle(NodeKey node)
    {
        var item = this.state.ItemOf(node);
        this.Act(ItemLines.Toggle, () => this.state.End(this.context).Toggle(item, this.context));
    }

    public void OpenMore() => this.Act(MenuLines.OpenMore, () => this.state.End(this.context).OpenMore());

    public void CloseMore() => this.Act(MenuLines.CloseMore, () => this.state.CloseMore());

    public void HighlightNextEntry() => this.Act(MenuLines.HighlightNext, () => this.state.HighlightNextEntry());

    public void HighlightPreviousEntry() => this.Act(MenuLines.HighlightPrevious, () => this.state.HighlightPreviousEntry());

    public void Choose(MoreEntry entry) => this.Act(OutlineLines.Of(entry), () => this.state.End(this.context).Choose(entry, this.context));

    public void AddHere() => this.Act(ItemLines.AddHere, () => this.state.End(this.context).AddHere(this.context));

    public void OpenItemMenu() => this.Act(MenuLines.OpenItemMenu, () => this.state.End(this.context).OpenItemMenu(this.context));

    public void CloseItemMenu() => this.Act(MenuLines.CloseItemMenu, () => this.state.CloseItemMenu());

    public void OpenExport() => this.Act(ExportLines.Open, () => this.state.End(this.context).OpenExport(this.context));

    public void CloseSheet() => this.Act(OutlineLines.CloseSheet, () => this.state.CloseSheet(this.context));

    public async Task FocusSelectedAsync(Func<Task<ScrollOffset>> readOutlineScroll)
    {
        this.Log.Did(FocusLines.Open);
        var outlineScroll = await readOutlineScroll();
        this.ActQuietly(() => this.state.End(this.context).Focus(outlineScroll, this.context));
    }

    public Task GoBackAsync(Func<Task> goBackInTheBrowser)
    {
        this.Log.Did(FocusLines.GoBack);
        return goBackInTheBrowser();
    }

    public void Arrive(NodeKey? page, HistoryEntry entry)
    {
        var before = (this.state.ShownEntry, this.focus.Current?.Item);
        this.ArriveAtEntry(entry);
        switch (page is { } key ? this.tree.Tree.Find(this.state.ItemOf(key)) : null)
        {
            case { } item:
                this.ShowFocusOn(item);
                break;
            case null:
                this.LeavePages(this.focus.Depth);
                break;
        }

        if ((this.state.ShownEntry, this.focus.Current?.Item) != before)
        {
            this.Log.Did(OutlineLines.Arrive);
        }
    }

    public void ScrollRestored() => this.context.Enter(this.state.ScrollRestored());

    public void StartWriting(Writing field)
    {
        if (this.focus.Current is not null)
        {
            this.Log.Did(FocusLines.Write);
            this.context.Enter(this.state.StartWriting(field, this.context));
        }
    }

    public void LeaveWriting(Writing field) => this.context.Enter(this.state.LeaveWriting(field, this.context));

    public TitleEntry WriteTitle(TitleText draft)
    {
        var entry = this.focus.WriteTitle(draft);
        this.ActQuietly(() => entry switch
        {
            TitleEntry.Confirmed => this.state.ConfirmTitle(this.context),
            TitleEntry.Typing => this.state,
        });
        return entry;
    }

    public void CancelTitle() => this.Act(FocusLines.CancelTitle, () => this.state.CancelTitle(this.context));

    public void PasteIntoNote() => this.Act(FocusLines.PasteIntoNote, () => this.state.PasteIntoNote());

    public void WriteNote(NoteText draft) => this.ActQuietly(() => this.state.WriteNote(draft, this.context));

    public void TurnHeadingsIntoItems() => this.Act(FocusLines.TurnHeadingsIntoItems, () => this.state.TurnHeadingsIntoItems(this.context));

    public void KeepAsOneNote() => this.Act(FocusLines.KeepAsOneNote, () => this.state.KeepAsOneNote(this.context));

    public void Type(TitleText draft) => this.ActQuietly(() => this.state.Type(draft, this.context));

    public void Backspace() => this.ActQuietly(() => this.state.Backspace(this.context));

    public void Done() => this.Act(ItemLines.Finish, () => this.state.Done(this.context));

    public void LeavePage() => this.ActQuietly(() => this.state.LeavePage(this.context));

    public void ReturnToPage(KeyboardReturn keyboard) => this.ActQuietly(() => this.state.ReturnToPage(keyboard, this.context));

    public void StartCapture() => this.Act(CaptureLines.Open, this.WithTheCaptureSheet);

    public void CloseCapture() => this.Act(CaptureLines.Close, () => this.state.CloseCapture(this.context));

    public void Enter() => this.Act(ItemLines.Confirm, () => this.state.Enter(this.context));

    public void TabFromTitleField() => this.Act(ItemLines.Tab, () => this.state.TabFromTitleField());

    public void ShiftTabFromTitleField() => this.Act(ItemLines.ShiftTab, () => this.state.ShiftTabFromTitleField());

    public void Leave(NodeKey node) => this.context.Enter(this.state.Leave(node, this.context));

    public void Cancel() => this.Act(ItemLines.Cancel, () => this.state.Cancel(this.context));

    public LiftOutcome Lift(NodeKey row)
    {
        this.ActQuietly(() => this.state.Lift(this.state.ItemOf(row), this.context));
        var outcome = this.Mode switch
        {
            ScreenMode.Dragging => LiftOutcome.Lifted,
            ScreenMode.Browsing or ScreenMode.Editing or ScreenMode.Writing or ScreenMode.Capturing => LiftOutcome.Refused,
        };
        this.Log.Did(ItemLines.Lifted(outcome));
        return outcome;
    }

    public void Hover(DragPosition position) => this.ActQuietly(() => this.state.Hover(position, this.context));

    public void Rest(NodeKey row) => this.ActQuietly(() => this.state.Rest(this.state.ItemOf(row), this.context));

    public void Drop() => this.Act(ItemLines.Drop, () => this.state.Drop(this.context));

    public void Indent() => this.Act(ItemLines.Indent, () => this.state.Indent(this.context));

    public void Outdent() => this.Act(ItemLines.Outdent, () => this.state.Outdent(this.context));

    public void MoveUp() => this.Act(ItemLines.MoveUp, () => this.state.MoveUp(this.context));

    public void MoveDown() => this.Act(ItemLines.MoveDown, () => this.state.MoveDown(this.context));

    public void CancelImport()
    {
        this.Log.Did(ImportLines.Cancel);
        this.context.CancelImport();
    }

    internal void TellThatTheLogWasCopied()
    {
        this.context.CloseSheet();
        this.context.Show(new LogCopiedMessage());
        this.DrawAgain();
    }

    internal void Show(ExportSheet sheet) => this.ActQuietly(() => this.state.Show(sheet));

    internal void Show(AppLogSheet sheet)
    {
        this.ActQuietly(() => this.state.Show(sheet));
        this.DrawAgain();
    }

    internal TreeShape Shape() => TreeShape.Of(this.tree.Tree);

    internal ItemCount ShownRows() => this.focus.Current is null ? this.shownOutline.Rows : this.shownBranch.Rows;

    private void DrawAgain() => this.ChangedByItself?.Invoke();

    private void ArriveAtEntry(HistoryEntry entry)
    {
        switch (SheetHistory.Arrive(this.state.ShownEntry, entry))
        {
            case SheetArrival.CloseCaptureSheet:
                this.ActQuietly(() => this.state.CloseCapture(this.context));
                break;
            case SheetArrival.ClosePageSheet:
                this.context.CloseSheet();
                break;
            case SheetArrival.OpenCaptureSheet:
                this.ActQuietly(this.WithTheCaptureSheet);
                break;
            case SheetArrival.Stay:
                break;
        }
    }

    private void ShowFocusOn(Item item)
    {
        switch (this.focus.PagesAbove(item.Id))
        {
            case null:
                this.context.Enter(this.state.End(this.context));
                this.focus.Open(item.Id, ScrollOffset.Top);
                break;
            case { } count:
                this.LeavePages(count);
                break;
        }
    }

    private void LeavePages(int count)
    {
        if (count == 0)
        {
            return;
        }

        var ended = this.state.End(this.context);
        var left = this.focus.Leave(count);
        this.context.Enter(ended.BackOnPage(left.Item, this.focus.Current is null ? left.ReturnScroll : null));
    }

    private ScreenState WithTheCaptureSheet() => this.tree.Tree.Inbox is { } inbox ? this.state.StartCapture(inbox, this.context) : this.state;

    private void Act(LogLine action, Func<ScreenState> command)
    {
        this.Log.Did(action);
        this.ActQuietly(command);
    }

    private void ActQuietly(Func<ScreenState> command)
    {
        this.context.Show(null);
        this.context.Enter(command());
    }

    private OutlineNodes NodesNow() => new(this.tree.Tree, this.navigator.Collapsed, this.state, this.TabStop);

    private ScreenState Selecting(ItemId? item) => item is { } shown && this.IsInBranch(shown) ? this.state.Select(shown) : this.state;

    private bool IsInBranch(ItemId item) => this.Root is not { } root || this.tree.Tree.IsInside(item, root);
}
