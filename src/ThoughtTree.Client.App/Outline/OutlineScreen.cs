using System.Collections.Immutable;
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

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TutorialTree tutorial)
    {
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateAll(tutorial);
    }

    public MoreMenu More => this.more.Menu;

    public MoreEntry? HighlightedMoreEntry => this.more.Highlighted;

    public EventClock? LatestEventClock => this.tree.LatestClock;

    public TreeName TreeName => TreeName.From(this.tree.Tree.Name);

    public ScreenMode Mode => this.edited is null ? ScreenMode.Browsing : ScreenMode.Editing;

    public IReadOnlyList<OutlineNode> Nodes => this.NodesUnder(null);

    public NodeKey? FocusedNode => this.edited?.Key ?? (this.selected is { } item ? KeyOf(item) : null);

    public NodeKey? TabStop => this.FocusedNode ?? (this.tree.Tree.TopLevelOrder is [var first, ..] ? KeyOf(first) : null);

    public void Tap(NodeKey node)
    {
        if (this.IsEdited(node))
        {
            return;
        }

        this.SaveEditedLine();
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
        this.SaveEditedLine();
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
        this.SaveEditedLine();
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
        this.SaveEditedLine();
        this.edited = this.NewLineAt(AddHerePlace.Of(this.tree.Tree, this.selected, this.collapsed));
    }

    public void Type(TitleText draft)
    {
        if (this.edited is not { } line)
        {
            return;
        }

        var withoutLineBreaks = draft.WithoutLineBreaks();
        if (withoutLineBreaks != draft)
        {
            this.edited = line with { Draft = withoutLineBreaks };
            this.Enter();
            return;
        }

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

    public void Done() => this.SaveEditedLine();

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

    private static NodeKey KeyOf(ItemId item) => new(item.Value);

    private static ItemId? At(List<ItemId> order, int index) => index >= 0 && index < order.Count ? order[index] : null;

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
                this.tree.Create(newLine.Item, newLine.Place, newLine.Draft.ToTitle());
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

    private void Select(ItemId? item)
    {
        if (this.edited is null && item is not null)
        {
            this.selected = item;
        }
    }

    private void SelectInOrder(Func<List<ItemId>, ItemId?> choose) => this.Select(choose(this.VisibleOrder()));

    private List<ItemId> VisibleOrder() => this.VisibleUnder(null).ToList();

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

    private ItemId TopLevelItemOf(ItemId item) => this.tree.Tree.ParentOf(item) is { } parent ? this.TopLevelItemOf(parent) : item;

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

    private ItemId ItemOf(NodeKey node) => this.edited is { } line && line.Key == node ? line.Item : new(node.Value);

    private bool ShowsSelected(ItemId item) => this.edited is null && this.selected == item;

    private bool IsEdited(NodeKey node) => this.edited is { } line && line.Key == node;

    private NewLine NewLineAt(Place place) => new(this.tree.NewItemId(), place, TitleText.Empty);

    private List<OutlineNode> NodesUnder(ItemId? parent)
    {
        var current = this.tree.Tree;
        var nodes = new List<OutlineNode>();
        this.AddNewLineIfPlacedAt(nodes, new Place(parent, null));
        foreach (var child in current.ChildrenOf(parent))
        {
            nodes.Add(this.NodeOf(current.Get(child)));
            this.AddNewLineIfPlacedAt(nodes, new Place(parent, child));
        }

        return nodes;
    }

    private OutlineNode NodeOf(Item item)
    {
        var inside = new ItemCount(this.tree.Tree.ChildrenOf(item.Id).Count);
        var expansion = this.collapsed.ExpansionOf(item.Id);
        IReadOnlyList<OutlineNode> children = Marks.Of(inside, expansion) switch
        {
            Mark.Collapsed => [],
            Mark.Dot or Mark.Expanded => this.NodesUnder(item.Id),
        };
        if (this.edited is ExistingLine line && line.Item == item.Id)
        {
            return new OutlineNode(line.Key, line.Draft, NodeState.Editing, inside, expansion, children);
        }

        var state = this.ShowsSelected(item.Id) ? NodeState.Selected : NodeState.Plain;
        return new OutlineNode(KeyOf(item.Id), TitleText.From(item.Title), state, inside, expansion, children);
    }

    private void AddNewLineIfPlacedAt(List<OutlineNode> nodes, Place place)
    {
        if (this.edited is NewLine line && line.Place == place)
        {
            nodes.Add(new OutlineNode(line.Key, line.Draft, NodeState.Editing, ItemCount.None, Expansion.Expanded, []));
        }
    }

    private abstract record EditedLine(ItemId Item, TitleText Draft)
    {
        public int Moves { get; init; }

        public NodeKey Key => new($"{KeyOf(this.Item)}/{this.Moves}");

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
