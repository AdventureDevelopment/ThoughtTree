using System.Collections.Immutable;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public sealed class OutlineScreen
{
    private readonly TreeInMemory tree;
    private ItemId? selected;
    private EditedLine? edited;
    private ItemId? enterPressedOn;
    private FieldExit nextFieldExit = FieldExit.EndsEditing;
    private CollapsedItems collapsed = CollapsedItems.None;
    private MoreMenuState more = MoreMenuState.Closed;
    private readonly FocusTrail focus;
    private ItemMenu itemMenu = ItemMenu.Closed;
    private ScrollOffset? scrollToRestore;

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TutorialTree tutorial)
    {
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateAll(tutorial);
        this.focus = new FocusTrail(this.tree);
    }

    public MoreMenu More => this.more.Menu;

    public ItemMenu ItemMenu => this.itemMenu;

    public FocusView? Focus => this.focus.Page(item => this.NodesUnder(item, ShownNotes.Full));

    public ScrollOffset? ScrollToRestore => this.scrollToRestore;

    public MoreEntry? HighlightedMoreEntry => this.more.Highlighted;

    public EventClock? LatestEventClock => this.tree.LatestClock;

    public TreeName TreeName => TreeName.From(this.tree.Tree.Name);

    public ScreenMode Mode => this.edited switch
    {
        { } => ScreenMode.Editing,
        null => this.focus.Writing switch
        {
            Writing.Nothing => ScreenMode.Browsing,
            Writing.Title or Writing.Note => ScreenMode.Writing,
        },
    };

    public IReadOnlyList<OutlineNode> Nodes => this.NodesUnder(null, ShownNotes.FirstLine);

    public NodeKey? KeyboardNode => this.edited?.Key ?? (this.selected is { } item ? NodeKey.Of(item) : null);

    public NodeKey? TabStop => this.KeyboardNode ?? (this.tree.Tree.ChildrenOf(this.Root) is [var first, ..] ? NodeKey.Of(first) : null);

    private ItemId? Root => this.focus.Current?.Item;

    public void Tap(NodeKey node)
    {
        if (this.IsEdited(node))
        {
            return;
        }

        this.SaveOpenFields();
        var item = this.ItemOf(node);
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
            var title = TitleText.From(this.tree.Tree.Get(item).Title);
            this.edited = new ExistingLine(item, title, title, []);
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
        var item = this.ItemOf(node);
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
        this.edited = this.NewLineAt(AddHerePlace.Of(this.tree.Tree, this.Root, this.selected, this.collapsed));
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
        switch (node is { } key ? this.tree.Tree.Find(this.ItemOf(key)) : null)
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

        this.SaveEditedLine();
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

    public void Type(TitleText draft)
    {
        if (this.edited is not { } line)
        {
            return;
        }

        var typed = TypedTitle.Of(draft);
        switch (typed.Entry)
        {
            case TitleEntry.Confirmed:
                this.edited = line with { Draft = typed.Text };
                this.Enter();
                break;
            case TitleEntry.Typing:
                this.TypeInto(line, draft);
                break;
        }
    }

    public void Backspace()
    {
        if (this.edited is not { } line || !line.Draft.IsEmpty())
        {
            return;
        }

        if (this.PlaceAfter(line, OutlineCommands.Outdented) is not null)
        {
            this.Outdent();
        }
        else if (line is NewLine)
        {
            this.edited = null;
        }
    }

    public void Done() => this.SaveOpenFields();

    public void Enter()
    {
        if (this.SaveEditedLine() is { } saved)
        {
            this.edited = this.NewLineAt(OutlineCommands.Below(this.tree.Tree, saved));
        }
    }

    public void TabFromTitleField() => this.nextFieldExit = FieldExit.KeepsEditing;

    public void ShiftTabFromTitleField() => this.nextFieldExit = FieldExit.EndsEditing;

    public void Leave(NodeKey node)
    {
        var exit = this.nextFieldExit;
        this.nextFieldExit = FieldExit.EndsEditing;
        var endsEditing = exit switch
        {
            FieldExit.EndsEditing => this.IsEdited(node),
            FieldExit.KeepsEditing => false,
        };
        if (endsEditing)
        {
            this.SaveEditedLine();
        }
    }

    public void Cancel()
    {
        if (this.edited is ExistingLine { MadeMoves.IsEmpty: false } line)
        {
            this.tree.MoveBack(line.MadeMoves);
        }

        this.edited = null;
    }

    public void Indent() => this.MoveEditedLine(OutlineCommands.Indented);

    public void Outdent() => this.MoveEditedLine(OutlineCommands.Outdented);

    public void MoveUp() => this.MoveEditedLine(OutlineCommands.MovedUp);

    public void MoveDown() => this.MoveEditedLine(OutlineCommands.MovedDown);

    private static NoteText NoteOf(Item item, ShownNotes notes) => notes switch
    {
        ShownNotes.FirstLine => NoteText.From(item.Note).FirstLine(),
        ShownNotes.Full => NoteText.From(item.Note),
    };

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

        this.SaveEditedLine();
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
        this.SaveEditedLine();
        this.focus.SaveWriting();
    }

    private void TypeInto(EditedLine line, TitleText draft)
    {
        var nests = line.Draft.IsEmpty() && draft == TitleText.Space && this.PlaceAfter(line, OutlineCommands.Indented) is not null;
        if (nests)
        {
            this.Indent();
        }
        else
        {
            this.edited = line with { Draft = draft };
        }
    }

    private void MoveEditedLine(Place.Move move)
    {
        if (this.edited is not { } line || this.PlaceAfter(line, move) is not { } place)
        {
            return;
        }

        this.KeepVisible(place);
        switch (line)
        {
            case NewLine newLine:
                this.edited = newLine with { Place = place, Moves = line.Moves + 1 };
                break;
            case ExistingLine existing:
                var before = existing.PlaceIn(this.tree.Tree);
                this.edited = existing.After(new MadeMove(this.tree.Move(existing.Item, place), before));
                break;
        }
    }

    private void KeepVisible(Place place)
    {
        if (place.Parent is { } parent)
        {
            this.collapsed = this.collapsed.Expand(parent);
        }
    }

    private Place? PlaceAfter(EditedLine line, Place.Move move) => move(this.tree.Tree, line.PlaceIn(this.tree.Tree), line.Item);

    private ItemId? SaveEditedLine()
    {
        var line = this.edited;
        this.edited = null;
        switch (line)
        {
            case NewLine newLine when !newLine.Draft.IsEmpty():
                this.tree.Create(newLine.Item, newLine.Place, newLine.Draft.ToTitle(), Note.Empty);
                this.selected = newLine.Item;
                return newLine.Item;
            case ExistingLine existing:
                if (existing.Draft != existing.Original)
                {
                    this.tree.Rename(existing.Item, existing.Draft.ToTitle());
                }

                return existing.Item;
            default:
                return null;
        }
    }

    private ItemId? SelectedWhileBrowsing() => this.edited is null ? this.selected : null;

    private ItemId? SelectedAfterSaving()
    {
        this.SaveOpenFields();
        return this.selected;
    }

    private void Select(ItemId? item)
    {
        if (this.edited is null && item is { } shown && this.IsInBranch(shown))
        {
            this.selected = shown;
        }
    }

    private void SelectInOrder(Func<List<ItemId>, ItemId?> choose) => this.Select(choose(this.VisibleOrder()));

    private List<ItemId> VisibleOrder() => this.VisibleUnder(this.Root).ToList();

    private bool IsInBranch(ItemId item) => this.Root is not { } root || this.IsInside(item, root);

    private IEnumerable<ItemId> VisibleUnder(ItemId? parent) =>
        this.tree.Tree.ChildrenOf(parent).SelectMany(child => this.ShownChildrenOf(child).Prepend(child));

    private IEnumerable<ItemId> ShownChildrenOf(ItemId item) => this.collapsed.ExpansionOf(item) switch
    {
        Expansion.Expanded => this.VisibleUnder(item),
        Expansion.Collapsed => [],
    };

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
        this.SaveEditedLine();
        var withChildren = this.tree.Tree.VisibleOutline().Select(entry => entry.Item.Id).Where(item => this.tree.Tree.ChildrenOf(item).Count > 0);
        this.collapsed = this.collapsed.CollapseAll(withChildren);
        if (this.selected is { } selection)
        {
            this.selected = this.TopLevelItemOf(selection);
        }
    }

    private void ExpandAll()
    {
        this.SaveEditedLine();
        this.collapsed = CollapsedItems.None;
    }

    private ItemId TopLevelItemOf(ItemId item) => this.tree.Tree.ParentOf(item) is { } parent && parent != this.Root ? this.TopLevelItemOf(parent) : item;

    private bool IsInside(ItemId item, ItemId ancestor)
    {
        for (var parent = this.tree.Tree.ParentOf(item); parent is { } current; parent = this.tree.Tree.ParentOf(current))
        {
            if (current == ancestor)
            {
                return true;
            }
        }

        return false;
    }

    private ItemId ItemOf(NodeKey node) => this.edited is { } line && line.Key == node ? line.Item : node.ToItem();

    private bool ShowsSelected(ItemId item) => this.edited is null && this.selected == item;

    private bool IsEdited(NodeKey node) => this.edited is { } line && line.Key == node;

    private NewLine NewLineAt(Place place) => new(this.tree.NewItemId(), place, TitleText.Empty);

    private List<OutlineNode> NodesUnder(ItemId? parent, ShownNotes notes)
    {
        var current = this.tree.Tree;
        var nodes = new List<OutlineNode>();
        this.AddNewLineIfPlacedAt(nodes, new Place(parent, null), notes);
        foreach (var child in current.ChildrenOf(parent))
        {
            nodes.Add(this.NodeOf(current.Get(child), notes));
            this.AddNewLineIfPlacedAt(nodes, new Place(parent, child), notes);
        }

        return nodes;
    }

    private OutlineNode NodeOf(Item item, ShownNotes notes)
    {
        var inside = new ItemCount(this.tree.Tree.ChildrenOf(item.Id).Count);
        var expansion = this.collapsed.ExpansionOf(item.Id);
        IReadOnlyList<OutlineNode> children = Marks.Of(inside, expansion) switch
        {
            Mark.Collapsed => [],
            Mark.Dot or Mark.Expanded => this.NodesUnder(item.Id, notes),
        };
        var (key, title, state) = this.edited is ExistingLine line && line.Item == item.Id
            ? (line.Key, line.Draft, NodeState.Editing)
            : (NodeKey.Of(item.Id), TitleText.From(item.Title), this.ShowsSelected(item.Id) ? NodeState.Selected : NodeState.Plain);
        return new OutlineNode(key, title, NoteOf(item, notes), notes, state, inside, expansion, children);
    }

    private void AddNewLineIfPlacedAt(List<OutlineNode> nodes, Place place, ShownNotes notes)
    {
        if (this.edited is NewLine line && line.Place == place)
        {
            nodes.Add(new OutlineNode(line.Key, line.Draft, NoteText.Empty, notes, NodeState.Editing, ItemCount.None, Expansion.Expanded, []));
        }
    }

    private abstract record EditedLine(ItemId Item, TitleText Draft)
    {
        public int Moves { get; init; }

        public NodeKey Key => new($"{NodeKey.Of(this.Item)}/{this.Moves}");

        public abstract Place PlaceIn(Tree tree);
    }

    private sealed record NewLine(ItemId Item, Place Place, TitleText Draft) : EditedLine(Item, Draft)
    {
        public override Place PlaceIn(Tree tree) => this.Place;
    }

    private sealed record ExistingLine(ItemId Item, TitleText Original, TitleText Draft, ImmutableList<MadeMove> MadeMoves) : EditedLine(Item, Draft)
    {
        public override Place PlaceIn(Tree tree) => Place.Of(tree, this.Item);

        public ExistingLine After(MadeMove made) => this with { MadeMoves = this.MadeMoves.Add(made), Moves = this.Moves + 1 };
    }
}
