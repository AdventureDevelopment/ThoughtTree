using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public sealed class OutlineScreen
{
    private readonly TreeInMemory tree;
    private ItemId? selected;
    private EditedLine? edited;
    private FieldExit nextFieldExit = FieldExit.EndsEditing;

    public OutlineScreen(TimeProvider time, IIdGenerator ids, TutorialTree tutorial)
    {
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateAll(tutorial);
        this.TreeName = tutorial.Name;
    }

    public TreeName TreeName { get; }

    public ScreenMode Mode => this.edited is null ? ScreenMode.Browsing : ScreenMode.Editing;

    public IReadOnlyList<OutlineRow> Rows => this.RowsUnder(null);

    public RowKey? FocusedRow => this.edited?.Key ?? (this.selected is { } item ? KeyOf(item) : null);

    public RowKey? TabStop => this.FocusedRow ?? (this.VisibleOrder() is [var first, ..] ? KeyOf(first) : null);

    public void Tap(RowKey row)
    {
        if (this.IsEdited(row))
        {
            return;
        }

        this.SaveEditedLine();
        var item = ItemOf(row);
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

    public void SelectBelow() => this.SelectInOrder(order => At(order, this.selected is { } item ? order.IndexOf(item) + 1 : 0));

    public void SelectAbove() => this.SelectInOrder(order => At(order, this.selected is { } item ? order.IndexOf(item) - 1 : order.Count - 1));

    public void SelectFirst() => this.SelectInOrder(order => At(order, 0));

    public void SelectLast() => this.SelectInOrder(order => At(order, order.Count - 1));

    public void SelectParent() => this.SelectInOrder(_ => this.selected is { } item ? this.tree.Tree.ParentOf(item) : null);

    public void SelectFirstChild() => this.SelectInOrder(_ => this.selected is { } item && this.tree.Tree.ChildrenOf(item) is [var first, ..] ? first : null);

    public void AddHere()
    {
        this.SaveEditedLine();
        this.edited = this.NewLineAt(OutlineCommands.AddHere(this.tree.Tree, this.selected));
    }

    public void Type(TitleText draft)
    {
        if (this.edited is not { } line)
        {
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

    public void Leave(RowKey row)
    {
        var exit = this.nextFieldExit;
        this.nextFieldExit = FieldExit.EndsEditing;
        if (exit == FieldExit.EndsEditing && this.IsEdited(row))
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

    private static RowKey KeyOf(ItemId item) => new(item.Value);

    private static ItemId? At(List<ItemId> order, int index) => index >= 0 && index < order.Count ? order[index] : null;

    private static ItemId ItemOf(RowKey row) => new(row.Value);

    private void MoveEditedLine(Place.Move move)
    {
        if (this.edited is not { } line || this.PlaceAfter(line, move) is not { } place)
        {
            return;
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

    private List<ItemId> VisibleOrder() => this.tree.Tree.VisibleOutline().Select(entry => entry.Item.Id).ToList();

    private bool IsEdited(RowKey row) => this.edited is { } line && line.Key == row;

    private NewLine NewLineAt(Place place) => new(this.tree.NewItemId(), place, TitleText.Empty);

    private List<OutlineRow> RowsUnder(ItemId? parent)
    {
        var current = this.tree.Tree;
        var rows = new List<OutlineRow>();
        this.AddNewLineIfPlacedAt(rows, new Place(parent, null));
        foreach (var child in current.ChildrenOf(parent))
        {
            rows.Add(this.RowOf(current.Get(child)));
            this.AddNewLineIfPlacedAt(rows, new Place(parent, child));
        }

        return rows;
    }

    private OutlineRow RowOf(Item item)
    {
        var children = this.RowsUnder(item.Id);
        if (this.edited is ExistingLine line && line.Item == item.Id)
        {
            return new OutlineRow(line.Key, line.Draft, RowState.Editing, children);
        }

        var state = this.selected == item.Id ? RowState.Selected : RowState.Plain;
        return new OutlineRow(KeyOf(item.Id), TitleText.From(item.Title), state, children);
    }

    private void AddNewLineIfPlacedAt(List<OutlineRow> rows, Place place)
    {
        if (this.edited is NewLine line && line.Place == place)
        {
            rows.Add(new OutlineRow(line.Key, line.Draft, RowState.Editing, []));
        }
    }

    private abstract record EditedLine(ItemId Item, TitleText Draft)
    {
        public int Moves { get; init; }

        public RowKey Key => new($"{KeyOf(this.Item)}/{this.Moves}");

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
