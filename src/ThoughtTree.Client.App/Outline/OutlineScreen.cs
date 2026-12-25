using System.Runtime.CompilerServices;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Domain.Clock;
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

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TreeStart start, ActionLog log)
    {
        this.Log = log;
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateInbox(start.Inbox.ToTitle());
        this.tree.CreateAll(start.Tutorial);
        this.tree.Written += (treeEvent, times) => log.Lines.AddOrJoin(EventLines.Of(treeEvent), times);
        this.focus = new FocusTrail(this.tree);
        this.navigator = new Navigator(this.tree, log.Lines);
        this.context = new ScreenContext(this.tree, this.navigator, this.focus, log);
        this.ImportSteps = new ImportSteps(this.context, time, this.DrawAgain);
        this.ExportSteps = new ExportSteps(this.context);
        log.CountRowsWith(this.ShownRows);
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

    internal ActionLog Log { get; }

    internal ImportSteps ImportSteps { get; }

    internal ExportSteps ExportSteps { get; }

    private ItemId? Root => this.context.Root;

    private ScreenState state => this.context.State;

    public void Tap(NodeKey node) => this.Act(() => this.state.Edits(node) ? this.state : this.state.End(this.context).Tap(node.ToItem(), this.context));

    public void Open() => this.Act(() => this.state.Open(this.context));

    public void PressEnter() => this.Act(() => this.state.PressEnter());

    public void ReleaseEnter() => this.context.Enter(this.state.ReleaseEnter(this.context));

    public void SelectBelow() => this.Act(() => this.Selecting(this.navigator.Below(this.state.Selected, this.Root)));

    public void SelectAbove() => this.Act(() => this.Selecting(this.navigator.Above(this.state.Selected, this.Root)));

    public void SelectFirst() => this.Act(() => this.Selecting(this.navigator.First(this.Root)));

    public void SelectLast() => this.Act(() => this.Selecting(this.navigator.Last(this.Root)));

    public void CollapseOrSelectParent() => this.Act(() => this.state.Selected is { } item ? this.Selecting(this.navigator.CollapseOrParentOf(item)) : this.state);

    public void ExpandOrSelectFirstChild() => this.Act(() => this.state.Selected is { } item ? this.Selecting(this.navigator.ExpandOrFirstChildOf(item)) : this.state);

    public void Toggle(NodeKey node)
    {
        var item = this.state.ItemOf(node);
        this.Act(() => this.state.End(this.context).Toggle(item, this.context));
    }

    public void OpenMore() => this.Act(() => this.state.End(this.context).OpenMore());

    public void CloseMore() => this.Act(() => this.state.CloseMore());

    public void HighlightNextEntry() => this.Act(() => this.state.HighlightNextEntry());

    public void HighlightPreviousEntry() => this.Act(() => this.state.HighlightPreviousEntry());

    public void Choose(MoreEntry entry) => this.Act(() => this.state.End(this.context).Choose(entry, this.context));

    public void AddHere() => this.Act(() => this.state.End(this.context).AddHere(this.context));

    public void OpenItemMenu() => this.Act(() => this.state.End(this.context).OpenItemMenu(this.context));

    public void CloseItemMenu() => this.Act(() => this.state.CloseItemMenu());

    public void OpenExport() => this.Act(() => this.state.End(this.context).OpenExport(this.context));

    public void Show(ExportSheet sheet) => this.Act(() => this.state.Show(sheet));

    public void Show(ImportSheet sheet) => this.Act(() => this.state.Show(sheet));

    public void Show(AppLogSheet sheet) => this.ActQuietly(() => this.state.Show(sheet));

    public void CloseSheet()
    {
        this.Log.Did();
        this.context.CloseSheet();
    }

    public void FocusSelected(ScrollOffset outlineScroll) => this.ActQuietly(() => this.state.End(this.context).Focus(outlineScroll, this.context));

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
            this.Log.Did();
        }
    }

    public void ScrollRestored() => this.context.Enter(this.state.ScrollRestored());

    public void StartWriting(Writing field)
    {
        if (this.focus.Current is not null)
        {
            this.Log.Did();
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

    public void CancelTitle() => this.Act(() => this.state.CancelTitle(this.context));

    public void PasteIntoNote() => this.Act(() => this.state.PasteIntoNote());

    public void WriteNote(NoteText draft) => this.ActQuietly(() => this.state.WriteNote(draft, this.context));

    public void TurnHeadingsIntoItems() => this.Act(() => this.state.TurnHeadingsIntoItems(this.context));

    public void KeepAsOneNote() => this.Act(() => this.state.KeepAsOneNote(this.context));

    public void Type(TitleText draft) => this.ActQuietly(() => this.state.Type(draft, this.context));

    public void Backspace() => this.ActQuietly(() => this.state.Backspace(this.context));

    public void Done() => this.Act(() => this.state.Done(this.context));

    public void LeavePage() => this.ActQuietly(() => this.state.LeavePage(this.context));

    public void ReturnToPage(KeyboardReturn keyboard) => this.ActQuietly(() => this.state.ReturnToPage(keyboard, this.context));

    public void StartCapture()
    {
        this.Log.Did();
        this.OpenCapture();
    }

    public void CloseCapture() => this.Act(() => this.state.CloseCapture(this.context));

    public void Enter() => this.Act(() => this.state.Enter(this.context));

    public void TabFromTitleField() => this.Act(() => this.state.TabFromTitleField());

    public void ShiftTabFromTitleField() => this.Act(() => this.state.ShiftTabFromTitleField());

    public void Leave(NodeKey node) => this.context.Enter(this.state.Leave(node, this.context));

    public void Cancel() => this.Act(() => this.state.Cancel(this.context));

    public LiftOutcome Lift(NodeKey row)
    {
        this.Act(() => this.state.Lift(this.state.ItemOf(row), this.context));
        return this.Mode switch
        {
            ScreenMode.Dragging => LiftOutcome.Lifted,
            ScreenMode.Browsing or ScreenMode.Editing or ScreenMode.Writing or ScreenMode.Capturing => LiftOutcome.Refused,
        };
    }

    public void Hover(DragPosition position) => this.ActQuietly(() => this.state.Hover(position, this.context));

    public void Rest(NodeKey row) => this.ActQuietly(() => this.state.Rest(this.state.ItemOf(row), this.context));

    public void Drop() => this.Act(() => this.state.Drop(this.context));

    public void Indent() => this.Act(() => this.state.Indent(this.context));

    public void Outdent() => this.Act(() => this.state.Outdent(this.context));

    public void MoveUp() => this.Act(() => this.state.MoveUp(this.context));

    public void MoveDown() => this.Act(() => this.state.MoveDown(this.context));

    public void CancelImport()
    {
        this.Log.Did();
        this.context.CancelImport();
    }

    internal void TellThatTheLogWasCopied()
    {
        this.context.CloseSheet();
        this.context.Show(new LogCopiedMessage());
    }

    internal void TellThatTheLogWasSwitchedOff(LogKeeping keeping)
    {
        if (this.AppLogSheet is { } open)
        {
            this.Show(open with { Keeping = keeping });
            this.DrawAgain();
        }
    }

    internal TreeShape Shape() => TreeShape.Of(this.tree.Tree);

    private ItemCount ShownRows() => this.focus.Current is null ? this.shownOutline.Rows : this.shownBranch.Rows;

    private void DrawAgain() => this.ChangedByItself?.Invoke();

    private void ArriveAtEntry(HistoryEntry entry)
    {
        switch (SheetHistory.Arrive(this.state.ShownEntry, entry))
        {
            case SheetArrival.CloseSheet:
                this.ActQuietly(() => this.state.CloseCapture(this.context));
                break;
            case SheetArrival.CloseFileSheet:
                this.context.CloseSheet();
                break;
            case SheetArrival.OpenSheet:
                this.OpenCapture();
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

    private void OpenCapture()
    {
        if (this.tree.Tree.Inbox is { } inbox)
        {
            this.ActQuietly(() => this.state.StartCapture(inbox, this.context));
        }
    }

    private void Act(Func<ScreenState> command, [CallerMemberName] string name = "")
    {
        this.Log.Did(name);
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
