using System.Collections.Immutable;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public sealed class OutlineScreen
{
    private readonly TreeInMemory tree;
    private readonly LineEditor editor;
    private ItemId? selected;
    private ItemId? enterPressedOn;
    private CollapsedItems collapsed = CollapsedItems.None;
    private MoreMenuState more = MoreMenuState.Closed;
    private readonly FocusTrail focus;
    private ItemMenu itemMenu = ItemMenu.Closed;
    private ScrollOffset? scrollToRestore;
    private CaptureSession? capture;
    private CaptureMessage? message;

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TreeStart start)
    {
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateInbox(start.Inbox.ToTitle());
        this.tree.CreateAll(start.Tutorial);
        this.focus = new FocusTrail(this.tree);
        this.editor = new LineEditor(this.tree, new OutlineScope(created => this.selected = created), this.KeepVisible);
    }

    public MoreMenu More => this.more.Menu;

    public ItemMenu ItemMenu => this.itemMenu;

    public FocusView? Focus => this.focus.Page(item => this.NodesNow().Under(item, ShownNotes.Full));

    public ScrollOffset? ScrollToRestore => this.scrollToRestore;

    public MoreEntry? HighlightedMoreEntry => this.more.Highlighted;

    public EventClock? LatestEventClock => this.tree.LatestClock;

    public TreeName TreeName => TreeName.From(this.tree.Tree.Name);

    public CaptureView? Capture => this.capture is { } session ? new CaptureView(this.TitleOf(session.Inbox), this.TreeName, this.NodesNow().CapturedUnder(session.Inbox)) : null;

    public CaptureMessage? Message => this.message;

    public ScreenMode Mode => (this.capture, this.editor.Line) switch
    {
        ({ }, _) => ScreenMode.Capturing,
        (null, { }) => ScreenMode.Editing,
        (null, null) => this.focus.Writing switch
        {
            Writing.Nothing => ScreenMode.Browsing,
            Writing.Title or Writing.Note => ScreenMode.Writing,
        },
    };

    public IReadOnlyList<OutlineNode> Nodes => this.NodesNow().Under(null, ShownNotes.FirstLine);

    public NodeKey? KeyboardNode => this.editor.Line?.Key ?? (this.selected is { } item ? NodeKey.Of(item) : null);

    public NodeKey? TabStop => this.KeyboardNode ?? (this.tree.Tree.ChildrenOf(this.Root) is [var first, ..] ? NodeKey.Of(first) : null);

    private ItemId? Root => this.focus.Current?.Item;

    public void Tap(NodeKey node)
    {
        if (this.editor.IsEdited(node))
        {
            return;
        }

        this.SaveOpenFields();
        var item = this.editor.ItemOf(node);
        if (this.selected == item)
        {
            this.Open();
        }
        else
        {
            this.selected = item;
        }
    }

    public void Open()
    {
        if (this.SelectedWhileBrowsing() is { } item)
        {
            this.editor.Open(item);
        }
    }

    public void PressEnter() => this.enterPressedOn = this.SelectedWhileBrowsing();

    public void ReleaseEnter()
    {
        var pressedOn = this.enterPressedOn;
        this.enterPressedOn = null;
        if (pressedOn is not null && pressedOn == this.selected)
        {
            this.Open();
        }
    }

    public void SelectBelow() => this.SelectInOrder(order => At(order, this.selected is { } item ? order.IndexOf(item) + 1 : 0));

    public void SelectAbove() => this.SelectInOrder(order => At(order, this.selected is { } item ? order.IndexOf(item) - 1 : order.Count - 1));

    public void SelectFirst() => this.SelectInOrder(order => At(order, 0));

    public void SelectLast() => this.SelectInOrder(order => At(order, order.Count - 1));

    public void CollapseOrSelectParent()
    {
        if (this.SelectedWhileBrowsing() is not { } item)
        {
            return;
        }

        switch (this.MarkOf(item))
        {
            case Mark.Expanded:
                this.Collapse(item);
                break;
            case Mark.Dot or Mark.Collapsed:
                this.Select(this.tree.Tree.ParentOf(item));
                break;
        }
    }

    public void ExpandOrSelectFirstChild()
    {
        if (this.SelectedWhileBrowsing() is not { } item)
        {
            return;
        }

        switch (this.MarkOf(item))
        {
            case Mark.Collapsed:
                this.collapsed = this.collapsed.Expand(item);
                break;
            case Mark.Dot or Mark.Expanded:
                this.Select(this.tree.Tree.ChildrenOf(item) is [var first, ..] ? first : null);
                break;
        }
    }

    public void Toggle(NodeKey node)
    {
        var item = this.editor.ItemOf(node);
        this.SaveOpenFields();
        switch (this.MarkOf(item))
        {
            case Mark.Expanded:
                this.Collapse(item);
                break;
            case Mark.Collapsed:
                this.collapsed = this.collapsed.Expand(item);
                break;
            case Mark.Dot:
                break;
        }
    }

    public void OpenMore()
    {
        this.SaveOpenFields();
        this.more = MoreMenuState.Opened;
    }

    public void CloseMore() => this.more = MoreMenuState.Closed;

    public void HighlightNextMoreEntry() => this.more = this.more.Next();

    public void HighlightPreviousMoreEntry() => this.more = this.more.Previous();

    public void Choose(MoreEntry entry)
    {
        this.CloseMore();
        switch (entry)
        {
            case MoreEntry.CollapseAll:
                this.CollapseAll();
                break;
            case MoreEntry.ExpandAll:
                this.ExpandAll();
                break;
        }
    }

    public void AddHere()
    {
        this.SaveOpenFields();
        this.editor.StartNew(AddHerePlace.Of(this.tree.Tree, this.Root, this.selected, this.collapsed));
    }

    public void OpenItemMenu()
    {
        if (this.SelectedAfterSaving() is not null)
        {
            this.itemMenu = ItemMenu.Open;
        }
    }

    public void CloseItemMenu() => this.itemMenu = ItemMenu.Closed;

    public void FocusSelected(ScrollOffset outlineScroll)
    {
        this.CloseItemMenu();
        if (this.SelectedAfterSaving() is not { } item)
        {
            return;
        }

        var returnScroll = this.focus.Current is null ? outlineScroll : ScrollOffset.Top;
        this.focus.Open(item, returnScroll);
        this.selected = null;
    }

    public void ShowFocus(NodeKey? node)
    {
        switch (node is { } key ? this.tree.Tree.Find(this.editor.ItemOf(key)) : null)
        {
            case { } item:
                this.ShowFocusOn(item);
                break;
            case null:
                this.LeavePages(this.focus.Depth);
                break;
        }
    }

    public void ScrollRestored() => this.scrollToRestore = null;

    public void StartWriting(Writing field)
    {
        if (this.focus.Current is null)
        {
            return;
        }

        this.editor.Save();
        this.selected = null;
        this.focus.StartWriting(field);
    }

    public void LeaveWriting(Writing field) => this.focus.LeaveWriting(field);

    public TitleEntry WriteTitle(TitleText draft) => this.focus.WriteTitle(draft);

    public void CancelTitle() => this.focus.CancelTitle();

    public void PasteIntoNote() => this.focus.PasteIntoNote();

    public void WriteNote(NoteText draft) => this.focus.WriteNote(draft);

    public void TurnHeadingsIntoItems() => this.focus.TurnHeadingsIntoItems();

    public void KeepAsOneNote() => this.focus.KeepAsOneNote();

    public void Type(TitleText draft) => this.editor.Type(draft);

    public void Backspace() => this.editor.Backspace();

    public void Done()
    {
        this.SaveOpenFields();
        this.CloseEndedCapture();
    }

    public void StartCapture()
    {
        if (this.tree.Tree.Inbox is not { } inbox)
        {
            return;
        }

        var returnTo = this.editor.Save();
        this.focus.SaveWriting();
        this.CloseMore();
        this.CloseItemMenu();
        this.message = null;
        this.capture = new CaptureSession(inbox, returnTo);
        this.editor.StartNew(this.capture.FirstPlace(this.tree.Tree, this.collapsed), this.capture);
    }

    public void CloseCapture()
    {
        if (this.capture is null)
        {
            return;
        }

        this.editor.Save();
        this.CloseEndedCapture();
    }

    public void Enter() => this.editor.Enter();

    public void TabFromTitleField() => this.editor.TabFromTitleField();

    public void ShiftTabFromTitleField() => this.editor.ShiftTabFromTitleField();

    public void Leave(NodeKey node)
    {
        this.editor.Leave(node);
        this.CloseEndedCapture();
    }

    public void Cancel()
    {
        this.editor.Cancel();
        this.CloseEndedCapture();
    }

    public void Indent() => this.editor.Indent();

    public void Outdent() => this.editor.Outdent();

    public void MoveUp() => this.editor.MoveUp();

    public void MoveDown() => this.editor.MoveDown();

    private static ItemId? At(List<ItemId> order, int index) => index >= 0 && index < order.Count ? order[index] : null;

    private void ShowFocusOn(Item item)
    {
        switch (this.focus.PagesAbove(item.Id))
        {
            case null:
                this.focus.Show(item);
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

        this.editor.Save();
        var left = this.focus.Leave(count);
        this.selected = left.Item;
        this.CloseItemMenu();
        if (this.focus.Current is null)
        {
            this.scrollToRestore = left.ReturnScroll;
        }
    }

    private void SaveOpenFields()
    {
        this.editor.Save();
        this.focus.SaveWriting();
    }

    private void CloseEndedCapture()
    {
        if (this.editor.Line is not null || this.capture is not { } session)
        {
            return;
        }

        this.capture = null;
        this.message = session.Close(this.tree.Tree);
        if (session.ReturnTo is { } item)
        {
            this.selected = item;
            this.Open();
        }
    }

    private void KeepVisible(Place place)
    {
        if (place.Parent is { } parent)
        {
            this.collapsed = this.collapsed.Expand(parent);
        }
    }

    private TitleText TitleOf(ItemId item) => TitleText.From(this.tree.Tree.Get(item).Title);

    private ItemId? SelectedWhileBrowsing() => this.editor.Line is null ? this.selected : null;

    private OutlineNodes NodesNow() => new(this.tree.Tree, this.collapsed, this.editor.Line, this.SelectedWhileBrowsing(), this.capture);

    private ItemId? SelectedAfterSaving()
    {
        this.SaveOpenFields();
        return this.selected;
    }

    private void Select(ItemId? item)
    {
        if (this.editor.Line is null && item is { } shown && this.IsInBranch(shown))
        {
            this.selected = shown;
        }
    }

    private void SelectInOrder(Func<List<ItemId>, ItemId?> choose) => this.Select(choose(this.VisibleOrder()));

    private List<ItemId> VisibleOrder() => this.collapsed.ShownUnder(this.tree.Tree, this.Root).ToList();

    private bool IsInBranch(ItemId item) => this.Root is not { } root || this.IsInside(item, root);

    private Mark MarkOf(ItemId item) => this.collapsed.MarkOf(this.tree.Tree, item);

    private void Collapse(ItemId item)
    {
        this.collapsed = this.collapsed.Collapse(item);
        if (this.selected is { } selection && this.IsInside(selection, item))
        {
            this.selected = item;
        }
    }

    private void CollapseAll()
    {
        this.editor.Save();
        var withChildren = this.tree.Tree.VisibleOutline().Select(entry => entry.Item.Id).Where(item => this.tree.Tree.ChildrenOf(item).Count > 0);
        this.collapsed = this.collapsed.CollapseAll(withChildren);
        if (this.selected is { } selection)
        {
            this.selected = this.TopLevelItemOf(selection);
        }
    }

    private void ExpandAll()
    {
        this.editor.Save();
        this.collapsed = CollapsedItems.None;
    }

    private ItemId TopLevelItemOf(ItemId item) => this.tree.Tree.ParentOf(item) is { } parent && parent != this.Root ? this.TopLevelItemOf(parent) : item;

    private bool IsInside(ItemId item, ItemId ancestor) => this.tree.Tree.IsInside(item, ancestor);
}
