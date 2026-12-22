using ThoughtTree.Client.App.Capture;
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
    private readonly TimeProvider time;

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TreeStart start)
    {
        this.time = time;
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateInbox(start.Inbox.ToTitle());
        this.tree.CreateAll(start.Tutorial);
        this.focus = new FocusTrail(this.tree);
        this.navigator = new Navigator(this.tree);
        this.context = new ScreenContext(this.tree, this.navigator, this.focus);
    }

    public event Action? ChangedByItself;

    public MoreMenu More => this.state.More;

    public ItemMenu ItemMenu => this.state.ItemMenu;

    public ExportSheet? ExportSheet => this.state.ExportSheet;

    public ImportSheet? ImportSheet => this.state.ArrivedFile?.Sheet;

    public ImportRun? Import => this.context.Import;

    public HistoryEntry ShownEntry => this.state.ShownEntry;

    public FocusView? Focus => this.focus.Page(item => this.shownBranch.Show(this.NodesNow().Under(item, ShownNotes.Full)), this.state.Writing, this.state.Paste);

    public ScrollOffset? ScrollToRestore => this.state.ScrollToRestore;

    public MoreEntry? HighlightedMoreEntry => this.state.HighlightedMoreEntry;

    public EventClock? LatestEventClock => this.tree.LatestClock;

    public TreeName TreeName => TreeName.From(this.tree.Tree.Name);

    public CaptureView? Capture => this.state.Capture is { } session ? new CaptureView(this.PlainTitleOf(session.Inbox), this.TreeName, this.NodesNow().CapturedUnder(session.Inbox)) : null;

    public ScreenMessage? Message => this.context.Message;

    public ScreenMode Mode => this.state.Mode;

    public IReadOnlyList<OutlineNode> Nodes => this.shownOutline.Show(this.NodesNow().Under(null, ShownNotes.FirstLine));

    public NodeKey? KeyboardNode => this.state.KeyboardNode;

    public KeyboardTarget KeyboardTarget => this.state.KeyboardTarget;

    public NodeKey? TabStop => this.KeyboardNode ?? (this.tree.Tree.ChildrenOf(this.Root) is [var first, ..] ? NodeKey.Of(first) : null);

    private ItemId? Root => this.context.Root;

    private ScreenState state
    {
        get;
        set => field = this.WithTheWaitingFile(value);
    } = Browsing.With(null);

    public void Tap(NodeKey node) => this.Act(() => this.state.Edits(node) ? this.state : this.state.End(this.context).Tap(node.ToItem(), this.context));

    public void Open() => this.Act(() => this.state.Open(this.context));

    public void PressEnter() => this.Act(() => this.state.PressEnter());

    public void ReleaseEnter() => this.state = this.state.ReleaseEnter(this.context);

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

    public void CloseSheet() => this.Act(() => this.state.CloseSheet(this.context));

    public void FocusSelected(ScrollOffset outlineScroll) => this.Act(() => this.state.End(this.context).Focus(outlineScroll, this.context));

    public void Arrive(NodeKey? page, HistoryEntry entry)
    {
        this.ArriveAt(entry);
        switch (page is { } key ? this.tree.Tree.Find(this.state.ItemOf(key)) : null)
        {
            case { } item:
                this.ShowFocusOn(item);
                break;
            case null:
                this.LeavePages(this.focus.Depth);
                break;
        }
    }

    public void ScrollRestored() => this.state = this.state.ScrollRestored();

    public void StartWriting(Writing field)
    {
        if (this.focus.Current is not null)
        {
            this.state = this.state.StartWriting(field, this.context);
        }
    }

    public void LeaveWriting(Writing field) => this.state = this.state.LeaveWriting(field, this.context);

    public TitleEntry WriteTitle(TitleText draft)
    {
        var entry = this.focus.WriteTitle(draft);
        this.Act(() => entry switch
        {
            TitleEntry.Confirmed => this.state.ConfirmTitle(this.context),
            TitleEntry.Typing => this.state,
        });
        return entry;
    }

    public void CancelTitle() => this.Act(() => this.state.CancelTitle(this.context));

    public void PasteIntoNote() => this.Act(() => this.state.PasteIntoNote());

    public void WriteNote(NoteText draft) => this.Act(() => this.state.WriteNote(draft, this.context));

    public void TurnHeadingsIntoItems() => this.Act(() => this.state.TurnHeadingsIntoItems(this.context));

    public void KeepAsOneNote() => this.Act(() => this.state.KeepAsOneNote(this.context));

    public void Type(TitleText draft) => this.Act(() => this.state.Type(draft, this.context));

    public void Backspace() => this.Act(() => this.state.Backspace(this.context));

    public void Done() => this.Act(() => this.state.Done(this.context));

    public void LeavePage() => this.Act(() => this.state.LeavePage(this.context));

    public void ReturnToPage(KeyboardReturn keyboard) => this.Act(() => this.state.ReturnToPage(keyboard, this.context));

    public void StartCapture()
    {
        if (this.tree.Tree.Inbox is { } inbox)
        {
            this.Act(() => this.state.StartCapture(inbox, this.context));
        }
    }

    public void CloseCapture() => this.Act(() => this.state.CloseCapture(this.context));

    public void Enter() => this.Act(() => this.state.Enter(this.context));

    public void TabFromTitleField() => this.Act(() => this.state.TabFromTitleField());

    public void ShiftTabFromTitleField() => this.Act(() => this.state.ShiftTabFromTitleField());

    public void Leave(NodeKey node) => this.state = this.state.Leave(node, this.context);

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

    public void Hover(DragPosition position) => this.Act(() => this.state.Hover(position, this.context));

    public void Rest(NodeKey row) => this.Act(() => this.state.Rest(this.state.ItemOf(row), this.context));

    public void Drop() => this.Act(() => this.state.Drop(this.context));

    public void Indent() => this.Act(() => this.state.Indent(this.context));

    public void Outdent() => this.Act(() => this.state.Outdent(this.context));

    public void MoveUp() => this.Act(() => this.state.MoveUp(this.context));

    public void MoveDown() => this.Act(() => this.state.MoveDown(this.context));

    public void CancelImport()
    {
        this.context.Import?.Cancel();
        this.context.EndRequest();
    }

    internal PreparedExport? ConfirmExport()
    {
        var prepared = this.state.ConfirmExport(this.context);
        if (prepared is not null)
        {
            this.CloseSheet();
        }

        return prepared;
    }

    internal void FinishExport(PreparedExport prepared, SaveOutcome outcome) => this.context.Show(BranchExport.Finish(prepared, outcome, this.tree));

    internal ImportRun? RequestImport()
    {
        if (this.context.Import?.AddsItems() ?? false)
        {
            return null;
        }

        this.context.Show(null);
        this.state = this.state.ArrivedFile is null ? this.state.End(this.context) : this.state;
        if ((this.state.ArrivedFile?.Target ?? this.state.Selected) is not { } target)
        {
            return null;
        }

        var request = new ImportRun(target, ImportPhase.Choosing, this.time);
        this.context.Begin(request);
        return request;
    }

    internal ImportPlace PlaceIn(ItemId target) => ImportPlace.For(target, this.context);

    internal TitleText PlainTitleOf(ItemId item) => TitleText.PlainFrom(this.tree.Tree.Get(item).Title);

    internal void Arrive(ImportRun request, ArrivedFile file)
    {
        if (request.IsCancelled())
        {
            return;
        }

        this.context.Keep(file);
        this.state = this.WithTheWaitingFile(this.state);
        this.ChangedByItself?.Invoke();
    }

    internal void EndImport(ImportRun run)
    {
        if (ReferenceEquals(this.context.Import, run))
        {
            this.context.EndImport();
        }

        this.ChangedByItself?.Invoke();
    }

    internal ArrivedFile? OpenFile() => this.state.ArrivedFile;

    internal ArrivedFile? ConfirmImport()
    {
        if (this.state.ArrivedFile is not { } file || !file.Sheet.MayImport())
        {
            return null;
        }

        this.CloseSheet();
        return file;
    }

    internal ImportRun BeginAdding(ItemId target)
    {
        var run = new ImportRun(target, ImportPhase.Adding, this.time);
        this.context.Begin(run);
        return run;
    }

    internal PreparedBranch Prepare(ImportPlace place) => this.tree.Prepare(place.Place);

    internal AdoptOutcome Adopt(PreparedBranch branch, ImportPlace place, ImportMessage message)
    {
        if (this.PlaceIn(this.context.Import!.Target) != place || this.tree.Adopt(branch) is AdoptOutcome.TreeChanged)
        {
            return AdoptOutcome.TreeChanged;
        }

        this.context.Show(message);
        this.ChangedByItself?.Invoke();
        return AdoptOutcome.Adopted;
    }

    private ScreenState WithTheWaitingFile(ScreenState next)
    {
        if (this.context.WaitingFile is not { } file || !next.TakesASheet())
        {
            return next;
        }

        this.context.EndImport();
        return next.Open(file);
    }

    private void ArriveAt(HistoryEntry entry)
    {
        switch (SheetHistory.Arrive(this.state.ShownEntry, entry))
        {
            case SheetArrival.CloseSheet:
                this.CloseCapture();
                break;
            case SheetArrival.CloseFileSheet:
                this.CloseSheet();
                break;
            case SheetArrival.OpenSheet:
                this.StartCapture();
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
                this.state = this.state.End(this.context);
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
        this.state = ended.BackOnPage(left.Item, this.focus.Current is null ? left.ReturnScroll : null);
    }

    private void Act(Func<ScreenState> command)
    {
        this.context.Show(null);
        this.state = command();
    }

    private OutlineNodes NodesNow() => new(this.tree.Tree, this.navigator.Collapsed, this.state, this.TabStop);

    private ScreenState Selecting(ItemId? item) => item is { } shown && this.IsInBranch(shown) ? this.state.Select(shown) : this.state;

    private bool IsInBranch(ItemId item) => this.Root is not { } root || this.tree.Tree.IsInside(item, root);
}
