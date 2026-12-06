using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public sealed class OutlineScreen
{
    private readonly TreeInMemory tree;
    private ItemId? selected;
    private EditedLine? edited;
    private ItemId? enterPressedOn;
    private FieldExit nextFieldExit = FieldExit.EndsEditing;
    private ImmutableHashSet<ItemId> collapsed = [];

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TutorialTree tutorial)
    {
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateAll(tutorial);
    }

    public static IReadOnlyList<MoreEntry> MoreEntries { get; } = Enum.GetValues<MoreEntry>();

    public MoreMenu More { get; private set; } = MoreMenu.Closed;

    public MoreEntry FocusedMoreEntry { get; private set; }

    public TreeName TreeName => TreeName.From(this.tree.Tree.Name);

    public ScreenMode Mode => this.edited is null ? ScreenMode.Browsing : ScreenMode.Editing;

    public IReadOnlyList<OutlineNode> Nodes => this.NodesUnder(null);

    public NodeKey? FocusedNode => this.edited?.Key ?? (this.selected is { } item ? KeyOf(item) : null);

    public NodeKey? TabStop => this.FocusedNode ?? (this.VisibleOrder() is [var first, ..] ? KeyOf(first) : null);

    public void Tap(NodeKey node)
    {
        if (this.IsEdited(node))
        {
            return;
        }

        this.SaveEditedLine();
        var item = ItemOf(node);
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
        if (this.edited is null && this.selected is { } item)
        {
            var title = TitleText.From(this.tree.Tree.Get(item).Title);
            this.edited = new ExistingLine(item, title, title, []);
        }
    }

    public void PressEnterOnLine() => this.enterPressedOn = this.edited is null ? this.selected : null;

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
        if (this.edited is null && this.selected is { } item && this.BranchOf(item) is NodeBranch.Expanded)
        {
            this.Collapse(item);
            return;
        }

        this.SelectInOrder(_ => this.selected is { } child ? this.tree.Tree.ParentOf(child) : null);
    }

    public void ExpandOrSelectFirstChild()
    {
        if (this.edited is null && this.selected is { } item && this.BranchOf(item) is NodeBranch.Collapsed)
        {
            this.Expand(item);
            return;
        }

        this.SelectInOrder(_ => this.selected is { } parent && this.tree.Tree.ChildrenOf(parent) is [var first, ..] ? first : null);
    }

    public void Toggle(NodeKey node)
    {
        var item = this.ItemAt(node);
        this.SaveEditedLine();
        switch (this.BranchOf(item))
        {
            case NodeBranch.Expanded:
                this.Collapse(item);
                break;
            case NodeBranch.Collapsed:
                this.Expand(item);
                break;
            case NodeBranch.None:
                break;
        }
    }

    private void CollapseAll()
    {
        this.SaveEditedLine();
        foreach (var item in this.tree.Tree.VisibleOutline().Select(entry => entry.Item.Id))
        {
            if (this.BranchOf(item) is NodeBranch.Expanded)
            {
                this.Collapse(item);
            }
        }
    }

    private void ExpandAll()
    {
        this.SaveEditedLine();
        this.collapsed = [];
    }

    public void OpenMore()
    {
        this.SaveEditedLine();
        this.More = MoreMenu.Open;
        this.FocusedMoreEntry = MoreEntries[0];
    }

    public void CloseMore() => this.More = MoreMenu.Closed;

    public void FocusNextMoreEntry() => this.FocusMoreEntryAt(1);

    public void FocusPreviousMoreEntry() => this.FocusMoreEntryAt(-1);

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
        var place = this.selected is { } item && this.BranchOf(item) is NodeBranch.Collapsed
            ? OutlineCommands.Below(this.tree.Tree, item)
            : OutlineCommands.AddHere(this.tree.Tree, this.selected);
        this.edited = this.NewLineAt(place);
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

    private static ItemId ItemOf(NodeKey node) => new(node.Value);

    private void MoveEditedLine(Place.Move move)
    {
        if (this.edited is not { } line || this.PlaceAfter(line, move) is not { } place)
        {
            return;
        }

        if (place.Parent is { } parent)
        {
            this.Expand(parent);
        }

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

    private void SelectInOrder(Func<List<ItemId>, ItemId?> choose)
    {
        if (this.edited is null && choose(this.VisibleOrder()) is { } item)
        {
            this.selected = item;
        }
    }

    private List<ItemId> VisibleOrder() => AllNodes(this.Nodes).Select(node => ItemOf(node.Key)).ToList();

    private static IEnumerable<OutlineNode> AllNodes(IReadOnlyList<OutlineNode> nodes) =>
        nodes.SelectMany(node => AllNodes(node.Children).Prepend(node));

    private NodeBranch BranchOf(ItemId item)
    {
        if (this.tree.Tree.ChildrenOf(item).Count == 0)
        {
            return NodeBranch.None;
        }

        return this.collapsed.Contains(item) ? NodeBranch.Collapsed : NodeBranch.Expanded;
    }

    private void Collapse(ItemId item)
    {
        this.collapsed = this.collapsed.Add(item);
        if (this.selected is { } selection && this.IsInside(selection, item))
        {
            this.selected = item;
        }
    }

    private void FocusMoreEntryAt(int step)
    {
        var count = MoreEntries.Count;
        var index = MoreEntries.ToList().IndexOf(this.FocusedMoreEntry);
        this.FocusedMoreEntry = MoreEntries[(index + step + count) % count];
    }

    private void Expand(ItemId item) => this.collapsed = this.collapsed.Remove(item);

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

    private ItemId ItemAt(NodeKey node) => this.edited is { } line && line.Key == node ? line.Item : ItemOf(node);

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
        var branch = this.BranchOf(item.Id);
        var inside = new ItemCount(this.tree.Tree.ChildrenOf(item.Id).Count);
        IReadOnlyList<OutlineNode> children = branch switch
        {
            NodeBranch.Collapsed => [],
            NodeBranch.None or NodeBranch.Expanded => this.NodesUnder(item.Id),
        };
        if (this.edited is ExistingLine line && line.Item == item.Id)
        {
            return new OutlineNode(line.Key, line.Draft, NodeState.Editing, branch, inside, children);
        }

        var state = this.ShowsSelected(item.Id) ? NodeState.Selected : NodeState.Plain;
        return new OutlineNode(KeyOf(item.Id), TitleText.From(item.Title), state, branch, inside, children);
    }

    private void AddNewLineIfPlacedAt(List<OutlineNode> nodes, Place place)
    {
        if (this.edited is NewLine line && line.Place == place)
        {
            nodes.Add(new OutlineNode(line.Key, line.Draft, NodeState.Editing, NodeBranch.None, default, []));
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
