using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public sealed class OutlineScreen
{
    private readonly TreeInMemory tree;
    private readonly Navigator navigator;
    private readonly FocusTrail focus;
    private readonly ScreenContext context;
    private ScreenState state = Browsing.With(null);

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TreeStart start)
    {
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateInbox(start.Inbox.ToTitle());
        this.tree.CreateAll(start.Tutorial);
        this.focus = new FocusTrail(this.tree);
        this.navigator = new Navigator(this.tree);
        this.context = new ScreenContext(this.tree, this.navigator, this.focus);
    }

    public MoreMenu More => this.state.More.Menu;

    public ItemMenu ItemMenu => this.state.ItemMenu;

    public FocusView? Focus => this.focus.Page(item => this.NodesNow().Under(item, ShownNotes.Full), this.state.Writing, this.state.Paste);

    public ScrollOffset? ScrollToRestore => this.state.ScrollToRestore;

    public MoreEntry? HighlightedMoreEntry => this.state.More.Highlighted;

    public EventClock? LatestEventClock => this.tree.LatestClock;

    public TreeName TreeName => TreeName.From(this.tree.Tree.Name);

    public CaptureView? Capture => this.state.Capture is { } session ? new CaptureView(this.TitleOf(session.Inbox), this.TreeName, this.NodesNow().CapturedUnder(session.Inbox)) : null;

    public CaptureMessage? Message => this.context.Message;

    public ScreenMode Mode => this.state.Mode;

    public IReadOnlyList<OutlineNode> Nodes => this.NodesNow().Under(null, ShownNotes.FirstLine);

    public NodeKey? KeyboardNode => this.state.KeyboardNode;

    public KeyboardTarget KeyboardTarget => this.state.KeyboardTarget;

    public NodeKey? TabStop => this.KeyboardNode ?? (this.tree.Tree.ChildrenOf(this.Root) is [var first, ..] ? NodeKey.Of(first) : null);

    private ItemId? Root => this.focus.Current?.Item;

    public void Tap(NodeKey node)
    {
        if (this.state.Edits(node))
        {
            return;
        }

        var browsing = this.state.End(this.context);
        var item = node.ToItem();
        this.state = browsing.Selection == item ? browsing.Open(this.context) : browsing.Select(item);
    }

    public void Open() => this.state = this.state.Open(this.context);

    public void PressEnter() => this.state = this.state.PressEnter();

    public void ReleaseEnter() => this.state = this.state.ReleaseEnter(this.context);

    public void SelectBelow() => this.Select(this.navigator.Below(this.state.Selected, this.Root));

    public void SelectAbove() => this.Select(this.navigator.Above(this.state.Selected, this.Root));

    public void SelectFirst() => this.Select(this.navigator.First(this.Root));

    public void SelectLast() => this.Select(this.navigator.Last(this.Root));

    public void CollapseOrSelectParent()
    {
        if (this.state.Selected is { } item)
        {
            this.Select(this.navigator.CollapseOrParentOf(item));
        }
    }

    public void ExpandOrSelectFirstChild()
    {
        if (this.state.Selected is { } item)
        {
            this.Select(this.navigator.ExpandOrFirstChildOf(item));
        }
    }

    public void Toggle(NodeKey node)
    {
        var item = this.state.ItemOf(node);
        var browsing = this.state.End(this.context);
        this.state = browsing with { Selection = this.navigator.Toggle(item, browsing.Selection) };
    }

    public void OpenMore() => this.state = new MoreMenuOpen(this.state.End(this.context).Selection, MoreMenuState.Opened);

    public void CloseMore() => this.state = this.state.CloseMore();

    public void HighlightNextMoreEntry() => this.state = this.state.HighlightNextMoreEntry();

    public void HighlightPreviousMoreEntry() => this.state = this.state.HighlightPreviousMoreEntry();

    public void Choose(MoreEntry entry)
    {
        var browsing = this.state.End(this.context);
        switch (entry)
        {
            case MoreEntry.CollapseAll:
                this.state = browsing with { Selection = this.navigator.CollapseAll(browsing.Selection, this.Root) };
                break;
            case MoreEntry.ExpandAll:
                this.navigator.ExpandAll();
                this.state = browsing;
                break;
        }
    }

    public void AddHere()
    {
        var browsing = this.state.End(this.context);
        this.state = EditingLine.New(this.navigator.AddHerePlace(this.Root, browsing.Selection), browsing.Selection, this.context);
    }

    public void OpenItemMenu()
    {
        var browsing = this.state.End(this.context);
        this.state = browsing.Selection is { } item ? new ItemMenuOpen(item) : browsing;
    }

    public void CloseItemMenu() => this.state = this.state.CloseItemMenu();

    public void FocusSelected(ScrollOffset outlineScroll)
    {
        var browsing = this.state.End(this.context);
        if (browsing.Selection is not { } item)
        {
            this.state = browsing;
            return;
        }

        var returnScroll = this.focus.Current is null ? outlineScroll : ScrollOffset.Top;
        this.focus.Open(item, returnScroll);
        this.state = new WritingInFocus(Writing.Note, PendingPaste.None);
    }

    public void ShowFocus(NodeKey? node, HistoryEntry entry)
    {
        this.ArriveAt(entry);
        switch (node is { } key ? this.tree.Tree.Find(this.state.ItemOf(key)) : null)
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
        this.state = entry switch
        {
            TitleEntry.Confirmed => this.state.ConfirmTitle(this.context),
            TitleEntry.Typing => this.state,
        };
        return entry;
    }

    public void CancelTitle() => this.state = this.state.CancelTitle(this.context);

    public void PasteIntoNote() => this.state = this.state.PasteIntoNote();

    public void WriteNote(NoteText draft) => this.state = this.state.WriteNote(draft, this.context);

    public void TurnHeadingsIntoItems() => this.state = this.state.TurnHeadingsIntoItems(this.context);

    public void KeepAsOneNote() => this.state = this.state.KeepAsOneNote(this.context);

    public void Type(TitleText draft) => this.state = this.state.Type(draft, this.context);

    public void Backspace() => this.state = this.state.Backspace(this.context);

    public void Done() => this.state = this.state.Done(this.context);

    public void StartCapture()
    {
        if (this.tree.Tree.Inbox is not { } inbox)
        {
            return;
        }

        var returnTo = this.state.Line?.SavedItem;
        var browsing = this.state.End(this.context);
        this.context.Show(null);
        this.state = CapturingLine.Start(new CaptureSession(inbox, returnTo), browsing.Selection, this.context);
    }

    public void CloseCapture() => this.state = this.state.CloseCapture(this.context);

    public void Enter() => this.state = this.state.Enter(this.context);

    public void TabFromTitleField() => this.state = this.state.TabFromTitleField();

    public void ShiftTabFromTitleField() => this.state = this.state.ShiftTabFromTitleField();

    public void Leave(NodeKey node) => this.state = this.state.Leave(node, this.context);

    public void Cancel() => this.state = this.state.Cancel(this.context);

    public void Indent() => this.state = this.state.Indent(this.context);

    public void Outdent() => this.state = this.state.Outdent(this.context);

    public void MoveUp() => this.state = this.state.MoveUp(this.context);

    public void MoveDown() => this.state = this.state.MoveDown(this.context);

    private void ArriveAt(HistoryEntry entry)
    {
        switch (entry, this.state.Capture)
        {
            case (HistoryEntry.Page, { }):
                this.CloseCapture();
                break;
            case (HistoryEntry.Sheet, null):
                this.StartCapture();
                break;
            case (HistoryEntry.Page, null):
            case (HistoryEntry.Sheet, { }):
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
            case 0:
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

        this.state.End(this.context);
        var left = this.focus.Leave(count);
        this.state = new Browsing(left.Item, null, this.focus.Current is null ? left.ReturnScroll : null);
    }

    private TitleText TitleOf(ItemId item) => TitleText.From(this.tree.Tree.Get(item).Title);

    private OutlineNodes NodesNow() => new(this.tree.Tree, this.navigator.Collapsed, this.state);

    private void Select(ItemId? item)
    {
        if (item is { } shown && this.IsInBranch(shown))
        {
            this.state = this.state.Select(shown);
        }
    }

    private bool IsInBranch(ItemId item) => this.Root is not { } root || this.tree.Tree.IsInside(item, root);
}
