using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

/// <summary>The outline screen of one tree held in memory, starting with the tutorial: selection, editing in place and the actions on lines (ADR-041, D-91, D-93 to D-95).</summary>
public sealed class OutlineScreen
{
    private readonly TreeInMemory tree;
    private ItemId? selected;
    private EditedLine? edited;

    /// <summary>Starts with the tutorial's items, written as ordinary events (D-69).</summary>
    public OutlineScreen(TimeProvider time, IIdGenerator ids, TutorialTree tutorial)
    {
        this.tree = new TreeInMemory(time, ids);
        this.tree.CreateAll(tutorial);
    }

    public ScreenMode Mode => this.edited is null ? ScreenMode.Browsing : ScreenMode.Editing;

    public IReadOnlyList<OutlineRow> Rows => this.RowsUnder(null);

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
            var title = TitleText.From(this.tree.Tree.Find(item)!.Title);
            this.edited = new ExistingLine(item, title, title);
        }
        else
        {
            this.selected = item;
        }
    }

    public void AddHere()
    {
        this.SaveEditedLine();
        this.edited = this.NewLineAt(this.PlaceForNewLine());
    }

    /// <summary>Takes the typed title; a space typed first in an empty title nests the line instead, where it can be nested (D-2).</summary>
    public void Type(TitleText draft)
    {
        if (this.edited is not { } line)
        {
            return;
        }

        var nests = line.Draft.IsEmpty() && draft == TitleText.Space && this.MovedPlace(line, Place.Indented) is not null;
        if (nests)
        {
            this.Indent();
        }
        else
        {
            this.edited = line with { Draft = draft };
        }
    }

    /// <summary>Backspace in an empty title moves the line one level up (D-3, D-76); at the top level it removes an empty new line.</summary>
    public void Backspace()
    {
        if (this.edited is not { } line || !line.Draft.IsEmpty())
        {
            return;
        }

        if (this.MovedPlace(line, Place.Outdented) is not null)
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
            this.edited = this.NewLineAt(new Place(this.tree.Tree.Find(saved)!.Parent, saved));
        }
    }

    /// <summary>Saves the line when its field loses the focus (D-94); a line no longer edited is left alone.</summary>
    public void Leave(RowKey row)
    {
        if (this.IsEdited(row))
        {
            this.SaveEditedLine();
        }
    }

    public void Cancel() => this.edited = null;

    public void Indent() => this.MoveEditedLine(Place.Indented);

    public void Outdent() => this.MoveEditedLine(Place.Outdented);

    public void MoveUp() => this.MoveEditedLine(Place.MovedUp);

    public void MoveDown() => this.MoveEditedLine(Place.MovedDown);

    private void MoveEditedLine(Place.Move move)
    {
        if (this.edited is not { } line || this.MovedPlace(line, move) is not { } place)
        {
            return;
        }

        switch (line)
        {
            case NewLine newLine:
                this.edited = newLine with { Place = place, Moves = line.Moves + 1 };
                break;
            case ExistingLine existing:
                this.tree.Move(existing.Item, place);
                this.edited = existing with { Moves = line.Moves + 1 };
                break;
        }
    }

    private Place? MovedPlace(EditedLine line, Place.Move move) => move(this.tree.Tree, line.PlaceIn(this.tree.Tree), line.Item);

    /// <summary>Ends the editing and saves the line (D-94), unless it is a new line left empty (D-100).</summary>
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

    private bool IsEdited(RowKey row) => this.edited is { } line && line.Key == row;

    private static RowKey KeyOf(ItemId item) => new(item.Value);

    private static ItemId ItemOf(RowKey row) => new(row.Value);

    private NewLine NewLineAt(Place place) => new(this.tree.NewItemId(), place, TitleText.Empty);

    private Place PlaceForNewLine()
    {
        var current = this.tree.Tree;
        if (this.selected is not { } item)
        {
            var topLevel = current.TopLevelOrder;
            return new Place(null, topLevel.Count > 0 ? topLevel[^1] : null);
        }

        return current.ChildrenOf(item).Count > 0 ? new Place(item, null) : new Place(current.Find(item)!.Parent, item);
    }

    private List<OutlineRow> RowsUnder(ItemId? parent)
    {
        var current = this.tree.Tree;
        var rows = new List<OutlineRow>();
        this.AddNewLineIfPlacedAt(rows, new Place(parent, null));
        foreach (var child in parent is { } parentId ? current.ChildrenOf(parentId) : current.TopLevelOrder)
        {
            rows.Add(this.RowOf(current.Find(child)!));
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

    /// <summary>The line being edited; its row key changes with every move, so the field it leaves behind cannot end the editing.</summary>
    private abstract record EditedLine(ItemId Item, TitleText Draft)
    {
        public int Moves { get; init; }

        public RowKey Key => new($"{KeyOf(this.Item)}/{this.Moves}");

        public abstract Place PlaceIn(Tree tree);
    }

    /// <summary>A line not saved yet; its item id is chosen when it opens (D-100).</summary>
    private sealed record NewLine(ItemId Item, Place Place, TitleText Draft) : EditedLine(Item, Draft)
    {
        public override Place PlaceIn(Tree tree) => this.Place;
    }

    private sealed record ExistingLine(ItemId Item, TitleText Original, TitleText Draft) : EditedLine(Item, Draft)
    {
        public override Place PlaceIn(Tree tree) => Place.Of(tree, this.Item);
    }
}
